"""Jedno lokalne zadanie na wiersz JSON. Proces istnieje tylko podczas pracy lub retencji."""
import json
import os
from pathlib import Path
import sys
import time

os.environ.update(
    HF_HUB_OFFLINE="1", HF_HUB_DISABLE_TELEMETRY="1", DO_NOT_TRACK="1",
    HF_HUB_DISABLE_IMPLICIT_TOKEN="1", TRANSFORMERS_OFFLINE="1",
    TOKENIZERS_PARALLELISM="false", OMP_NUM_THREADS="2", OPENBLAS_NUM_THREADS="1",
)
english_ui = False


# Nie przekazuj żądań sieciowych nawet w razie zmiany zachowania biblioteki.
def offline(event, args):
    if event in ("socket.connect", "socket.getaddrinfo", "socket.sendto", "socket.bind"):
        raise PermissionError("Dyktuj works offline only." if english_ui else "Dyktuj działa wyłącznie lokalnie.")


sys.addaudithook(offline)
sys.stdin.reconfigure(encoding="utf-8")
sys.stdout.reconfigure(encoding="utf-8")
site = Path(sys.executable).parent / "Lib" / "site-packages"
bins = list((site / "nvidia").glob("*/bin")) + [site / "ctranslate2"]
dll_dirs = [os.add_dll_directory(str(d)) for d in bins if d.is_dir()]
os.environ["PATH"] = os.pathsep.join(map(str, bins)) + os.pathsep + os.environ["PATH"]
model = None
current = None


def transcribe(job):
    global model, current, english_ui
    english_ui = job.get("uiLanguage") == "en"
    started = time.monotonic()
    folder = Path(job["model"])
    audio = Path(job["wav"])
    for path in (audio, folder / "model.bin", folder / "config.json", folder / "tokenizer.json"):
        if not path.is_file() or not path.stat().st_size:
            raise FileNotFoundError(
                f"Missing file: {path.name}. Check the model settings and recording." if english_ui else
                f"Brak pliku: {path.name}. Sprawdź ustawienia modelu i nagranie."
            )
    if job["language"] not in ("pl", "en") or audio.suffix.lower() != ".wav":
        raise ValueError("Invalid audio or language." if english_ui else "Nieprawidłowe nagranie lub język.")
    if model is None or current != folder:
        import onnxruntime
        onnxruntime.disable_telemetry_events()
        import ctranslate2
        from faster_whisper import WhisperModel

        if not ctranslate2.get_cuda_device_count():
            raise RuntimeError("No CUDA device available." if english_ui else "Brak dostępnego urządzenia CUDA.")
        model = None
        model = WhisperModel(str(folder), device="cuda", device_index=0, compute_type="float16",
                             local_files_only=True, cpu_threads=2)
        current = folder
    if model.model.device != "cuda":
        raise RuntimeError("The engine is not using CUDA." if english_ui else "Silnik nie używa CUDA.")
    loaded = time.monotonic()
    # Rejestrator WASAPI zapisuje dokładnie format wejściowy Whispera.
    import wave
    import numpy as np
    with wave.open(str(audio), "rb") as source:
        if (source.getframerate(), source.getnchannels(), source.getsampwidth()) != (16000, 1, 2):
            raise ValueError("Expected 16 kHz mono 16-bit PCM WAV." if english_ui else
                             "Oczekiwano WAV PCM 16 kHz, mono, 16 bitów.")
        samples = np.frombuffer(source.readframes(source.getnframes()), dtype="<i2").astype(np.float32)
    samples *= 1 / 32768
    segments, info = model.transcribe(
        samples, language=job["language"], task="transcribe", beam_size=5,
        initial_prompt=job.get("prompt", "").strip() or None,
        vad_filter=True, vad_parameters={"min_silence_duration_ms": 850, "speech_pad_ms": 350},
        condition_on_previous_text=False, temperature=(0.0, 0.2, 0.4),
    )
    text = " ".join(" ".join(s.text.strip() for s in segments).split())
    return dict(text=text, device=model.model.device, precision=model.model.compute_type,
                pid=os.getpid(), audio=round(info.duration, 2), load=round(loaded-started, 3),
                inference=round(time.monotonic()-loaded, 3))


for line in sys.stdin:
    try:
        result = transcribe(json.loads(line))
    except Exception as exc:
        result = {"error": f"{type(exc).__name__}: {exc}"[:700]}
    print(json.dumps(result), flush=True)
    del line, result
