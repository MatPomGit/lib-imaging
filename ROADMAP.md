# ROADMAP

Pierwsze stabilne wydanie. Unity 6000.7.1f1, Cinematic 0.2.0, Sentis 2.4.1. Rozdzielamy rzeczywiste testy Unity od wyników strukturalnych. Oznacz [x] wyłącznie z dowodem PR/commit/CI.

## M0 Koncepcja
- [ ] M0.1 Odbierz granicę odpowiedzialności: Cinematic rejestruje, Imaging przetwarza, VFX tworzy efekty sceny.
- [ ] M0.2 Zatwierdź MVP: grade sekwencji i pojedynczy model bez sieci; zachowanie mastera, hash i wymiary wyjścia.
## M1 Architektura
- [ ] M1.1 Walidacja scaffold, dokumentacji i metadanych.
- [ ] M1.2 Czysty import exact SHA Cinematic/Imaging i Sentis w Studio.
## M2 MVP
- [ ] M2.1 Edytor uruchamia grade kompletu 24 PNG; master niezmieniony, nowy receipt. Odmowa przy uszkodzeniu lub anulowaniu.
- [ ] M2.2 CPU identity graph i błędne kształty/zakresy przechodzą rzeczywiste testy EditMode.
## M3 Implementacja
- [ ] M3.1 Wybierz jeden legalnie dostępny, lokalny model ONNX odszumiania albo upscale. Potwierdź operatorów, RGB NCHW, zakres, skalę i licencję.
- [ ] M3.2 Zmierz CPU i GPUCompute na 24 klatkach; porównaj z natywnym renderem bez AI, artefakty i migotanie. Bez obietnic jakości z samego grafu identity.
## M4 Walidacja
- [ ] M4.1 Próbka 1080p i 4K (jeśli w granicach kontraktu) na Andromedzie: czasy, VRAM, detale, ciągłość. Tiling tylko po wykazanej potrzebie.
- [ ] M4.2 Zweryfikuj zależności przechodnie, licencje i pochodzenie modelu, brak transferu danych.
## M5 Użyteczność
- [ ] M5.1 Panel używalny bez kodowania; prawidłowe błędy i anulowanie.
- [ ] M5.2 Opcjonalne kodowanie pochodnej przez istniejący encoder Studio.
## M6 Stabilizacja
- [ ] M6.1 Pełne testy exact SHA, zgodność z pinami i SemVer, migracja.
- [ ] M6.2 Niezależny review i bramki wydania, hash artefaktu.
## M7 Wydanie
- [ ] M7.1 Osobno autoryzowany artefakt z weryfikowalną sumą.
- [ ] M7.2 Czysta instalacja i odbiór docelowej sceny filmu.
