using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;

public static class Terbit
{
    [MenuItem("Rumah/Bangun Windows")]
    public static void Bangun()
    {
        const string lokasi = "Assets/Rumah.unity";
        var adegan = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        new GameObject("The Last Knock").AddComponent<Permainan>();
        EditorSceneManager.SaveScene(adegan, lokasi);
        EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(lokasi,true) };
        PlayerSettings.productName = "The Last Knock";
        PlayerSettings.companyName = "Hairift";
        PlayerSettings.bundleVersion = "0.5.0";
        PlayerSettings.fullScreenMode = FullScreenMode.FullScreenWindow;
        PlayerSettings.defaultScreenWidth = 1280;
        PlayerSettings.defaultScreenHeight = 720;
        PlayerSettings.defaultIsNativeResolution = true;
        PlayerSettings.resizableWindow = true;
        var ikon = AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Resources/Ikon.png");
        if (!ikon) throw new BuildFailedException("Ikon hilang");
        var ukuran = PlayerSettings.GetIconSizes(NamedBuildTarget.Standalone, IconKind.Application);
        var daftar = System.Array.ConvertAll(ukuran, _ => ikon);
        PlayerSettings.SetIcons(NamedBuildTarget.Standalone, daftar, IconKind.Application);
        AssetDatabase.SaveAssets();
        var laporan = BuildPipeline.BuildPlayer(new[]{lokasi},"Hasil/Knock/TheLastKnock.exe",BuildTarget.StandaloneWindows64,BuildOptions.None);
        if (laporan.summary.result != BuildResult.Succeeded)
            throw new BuildFailedException(laporan.summary.result.ToString());
        Debug.Log("RILIS BERHASIL");
    }
}
