# MatPom Imaging

Biblioteka UPM 0.1.0 do lokalnej postprodukcji filmowej Unity 6.7. Autor: Mateusz Pomianek. Jeden panel `Tools > Imaging > Finish PNG Sequence`. Korekta SDR: nasycenie i kontrast. Opcjonalna operacja modelu ONNX przez Sentis 2.4.1, CPU lub GPUCompute: jawna skala 1×/2×/4×, model obrazu RGB NCHW [0,1] dostarczony przez użytkownika. Nie dołączamy modelu ani nie pobieramy go automatycznie.

Czyta wyłącznie kompletną sekwencję PNG z receipt lib-cinematic 0.2.0 i zapisuje osobny `finish-*`, metadane pochodzenia i nowy receipt. Master pozostaje niezmieniony. Brak AI dla zwykłej korekty; brak inferencji w trakcie edycji scen. Optyka kamery w lib-cinematic; efekty sceny w lib-vfx.

[Instalacja](docs/installation.md) · [Obsługa](docs/runbook.md) · [API](docs/contracts.md) · [Roadmapa](ROADMAP.md).

Walidacja strukturalna: `python scripts/validate_repository.py --phase scaffold`, `python -m unittest discover -s tests -v`. Czysty import Unity, testy Sentis i odbiór Windows/GPU: NOT_RUN. Nie opublikowano wydania.
