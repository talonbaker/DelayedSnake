using System;
using System.IO;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

public static class BuildScript
{
    [MenuItem("Build/WebGL to talonbaker.github.io snake")]
    public static void BuildWebGL()
    {
        string outDir = Environment.GetEnvironmentVariable("WEBGL_OUT_DIR");
        if (string.IsNullOrEmpty(outDir))
            outDir = @"C:\repos\talonbaker.github.io\snake";

        if (Directory.Exists(outDir))
        {
            foreach (var entry in Directory.GetFileSystemEntries(outDir))
            {
                if (Directory.Exists(entry)) Directory.Delete(entry, true);
                else File.Delete(entry);
            }
        }
        else
        {
            Directory.CreateDirectory(outDir);
        }

        var options = new BuildPlayerOptions
        {
            scenes = new[] { "Assets/Scenes/DelayedSnakeGame.unity" },
            locationPathName = outDir,
            target = BuildTarget.WebGL,
            options = BuildOptions.None,
        };

        PlayerSettings.WebGL.compressionFormat = WebGLCompressionFormat.Disabled;
        PlayerSettings.SetScriptingBackend(NamedBuildTarget.WebGL, ScriptingImplementation.IL2CPP);

        var report = BuildPipeline.BuildPlayer(options);
        var summary = report.summary;
        Debug.Log($"[BuildScript] WebGL build result: {summary.result} ({summary.totalSize} bytes) -> {outDir}");

        if (summary.result != BuildResult.Succeeded && Application.isBatchMode)
            EditorApplication.Exit(1);
    }
}
