"""Metadata and boundaries, not Unity runtime verification."""
import json
from pathlib import Path
import re
import unittest

ROOT = Path(__file__).resolve().parents[1]
PKG = ROOT / "Packages/com.matpom.imaging"


class ImagingContract(unittest.TestCase):
    def test_upm_identity_and_exact_dependencies(self):
        manifest = json.loads((PKG / "package.json").read_text())
        component = json.loads((ROOT / "config/component.json").read_text())
        api = json.loads((ROOT / "config/api.json").read_text())
        self.assertEqual(manifest["name"], component["package_identifier"])
        self.assertEqual(manifest["version"], api["api_version"])
        self.assertEqual(manifest["dependencies"], {d["name"]: d["version"] for d in component["dependencies"]})
        self.assertEqual(set(manifest["dependencies"]), {"com.matpom.cinematic", "com.unity.ai.inference"})

    def test_editor_assemblies_and_unique_meta(self):
        guids = set()
        for path in PKG.rglob("*"):
            if path.name.endswith(".meta"):
                guid = re.search(r"^guid: ([a-f0-9]{32})$", path.read_text(), re.M).group(1)
                self.assertNotIn(guid, guids)
                guids.add(guid)
            elif path.is_dir() or path.suffix in {".cs", ".asmdef", ".json", ".md"}:
                self.assertTrue(path.with_name(path.name + ".meta").is_file(), str(path))
        for path in PKG.rglob("*.asmdef"):
            self.assertEqual(json.loads(path.read_text())["includePlatforms"], ["Editor"])
        self.assertFalse((PKG / "Runtime").exists())

    def test_receipt_owner_and_no_distributed_model(self):
        source = (PKG / "Editor/FrameFinishing.cs").read_text()
        for name in ("ReadVerified", "Verify", "Seal"):
            self.assertIn("FrameSequence." + name, source)
        self.assertFalse(any(PKG.rglob("*.onnx")))
        self.assertFalse(any(PKG.rglob("*.sentis")))
        source = (PKG / "Editor/NeuralFinishing.cs").read_text()
        self.assertNotIn("UnityWebRequest", source)
        self.assertIn("ModelLoader.Load(modelAsset)", source)

    def test_actual_tests_are_not_placeholder(self):
        source = (PKG / "Tests/Editor/ImagingTests.cs").read_text()
        for name in ("GradeProducesVerifiedDerivative", "CpuIdentityGraph", "CpuOutOfRangeOutput"):
            self.assertIn(name, source)


if __name__ == "__main__":
    unittest.main()
