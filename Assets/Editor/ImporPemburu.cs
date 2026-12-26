using UnityEditor;
using UnityEngine;

public sealed class ImporPemburu : AssetPostprocessor
{
    void OnPreprocessModel()
    {
        if(!System.IO.File.Exists(System.IO.Path.ChangeExtension(assetPath,null)+"_atlas.png")) return;
        var pengimpor=(ModelImporter)assetImporter;
        pengimpor.animationType=ModelImporterAnimationType.Legacy;
        pengimpor.importAnimation=true;
        pengimpor.materialImportMode=ModelImporterMaterialImportMode.None;
        pengimpor.generateAnimations=ModelImporterGenerateAnimations.InRoot;
    }
}
