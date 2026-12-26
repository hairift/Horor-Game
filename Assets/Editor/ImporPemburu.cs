using UnityEditor;
using UnityEngine;

public sealed class ImporPemburu : AssetPostprocessor
{
    void OnPreprocessModel()
    {
        if(assetPath!="Assets/Resources/Pemburu.fbx") return;
        var pengimpor=(ModelImporter)assetImporter;
        pengimpor.animationType=ModelImporterAnimationType.Legacy;
        pengimpor.importAnimation=true;
        pengimpor.materialImportMode=ModelImporterMaterialImportMode.None;
        pengimpor.generateAnimations=ModelImporterGenerateAnimations.InRoot;
    }
}
