# Architektura

Jeden pakiet UPM Editor. `ImagingWindow` wybiera istniejącą sekwencję i operację. `FrameFinishing` korzysta z kanonicznego `FrameSequence` lib-cinematic: weryfikacja mastera, hashe pojedynczych klatek, przetwarzanie po jednej klatce, zapieczętowanie pochodnej. `NeuralFinishing` ładuje jeden lokalny model ONNX przez Sentis; jawnie przekształca SDR RGB do tensorów NCHW FLOAT i z powrotem. Nie zmienia scen ani kamery. Bez własnego protokołu receipt, automatycznego pobierania modeli lub serwera.

Przepływ: master PNG/receipt → grade albo lokalny ONNX → nowa sekwencja `finish-*` + `finish.json` + receipt → opcjonalne kodowanie MP4 w Studio. Przerwanie nie tworzy receipt. Biblioteka zależy od Cinematic, nigdy odwrotnie. Sentis jest zależnością tylko opcjonalnego pakietu Imaging, nie Cinema.

[Komponenty](docs/architecture/components.md) · [Kontrakt](docs/contracts.md) · [Zależności](docs/dependencies.md).
