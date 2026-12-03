using System;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

public static class CiPalaceMacBuild
{
    [MenuItem("Ci Palace/Build macOS player")]
    public static void Build()
    {
        const string scene = "Assets/InkAndEmber/Ci Palace 词宫.unity";
        string destination = Environment.GetEnvironmentVariable("CIPALACE_OUTPUT");
        if (string.IsNullOrEmpty(destination))
            destination = EditorUtility.SaveFilePanel("Build Ci Palace", "", "Ci Palace", "app");
        if (string.IsNullOrEmpty(destination)) return;

        string architecture = EditorUserBuildSettings.GetPlatformSettings("Standalone","OSXUniversal","Architecture");
        try
        {
            EditorUserBuildSettings.SetPlatformSettings("Standalone","OSXUniversal","Architecture","x64ARM64");
            var report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
            {
                scenes = new[] { scene },
                locationPathName = destination,
                target = BuildTarget.StandaloneOSX
            });
            if (report.summary.result != BuildResult.Succeeded)
                throw new InvalidOperationException($"Ci Palace build failed: {report.summary.result}");
            Debug.Log($"CI_PALACE_MAC_OK {report.summary.totalSize} bytes.");
        }
        finally
        {
            if (!string.IsNullOrEmpty(architecture))
                EditorUserBuildSettings.SetPlatformSettings("Standalone","OSXUniversal","Architecture",architecture);
        }
    }
}
