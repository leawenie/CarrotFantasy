using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using UnityEditor;
using UnityEngine;

public struct BitMillModule
{
    public string ModuleId;
    public List<string> ModelTypeNames;
    public string ViewModelTypeName;
    public List<string> ViewTypeNames;
}

public struct BitMillEditorConfig
{
    public string UIPath;
    public string OutputPath;
    public string instanceName;
}

public static class ModuleGenerator
{
    private static readonly BitMillEditorConfig[] configs =
    {
        new BitMillEditorConfig
        {
            UIPath = "Assets/Scripts/Lobby/UI",
            OutputPath = "Assets/Scripts/Game/BitMillUI/Generated/LobbyUI_GeneratedRegistry.cs",
            instanceName = "LobbyUI",
        },
        new BitMillEditorConfig
        {
            UIPath = "Assets/Scripts/Battle/UI",
            OutputPath = "Assets/Scripts/Game/BitMillUI/Generated/BattleUI_GeneratedRegistry.cs",
            instanceName = "BattleUI",
        },
    };

    [MenuItem("Tools/BitMillUI/Generate Registry")]
    public static void Generate()
    {
        foreach (BitMillEditorConfig config in configs)
        {
            if (!Directory.Exists(config.UIPath))
            {
                Debug.LogError(
                    $"BitMillUI '{config.instanceName}' 找不到 UI 目录：{config.UIPath}"
                );
                continue;
            }

            var modules = new List<BitMillModule>();
            string[] modulePaths = Directory.GetDirectories(config.UIPath);
            Array.Sort(modulePaths, StringComparer.Ordinal);

            foreach (string modulePath in modulePaths)
            {
                string moduleName = Path.GetFileName(modulePath);
                string viewModelTypeName = $"{moduleName}ViewModel";
                string viewModelPath = Path.Combine(modulePath, $"{viewModelTypeName}.cs");

                if (!File.Exists(viewModelPath))
                    continue;

                modules.Add(
                    new BitMillModule
                    {
                        ModuleId = moduleName,
                        ViewModelTypeName = viewModelTypeName,
                        ModelTypeNames = GetScriptTypeNames(Path.Combine(modulePath, "Model")),
                        ViewTypeNames = GetScriptTypeNames(Path.Combine(modulePath, "View")),
                    }
                );
            }

            string source = BuildRegistrySource(modules, config.instanceName);

            string outputDirectory = Path.GetDirectoryName(config.OutputPath);
            if (!string.IsNullOrEmpty(outputDirectory))
                Directory.CreateDirectory(outputDirectory);

            File.WriteAllText(config.OutputPath, source);
            AssetDatabase.ImportAsset(config.OutputPath);
        }
    }

    private static List<string> GetScriptTypeNames(string folderPath)
    {
        var typeNames = new List<string>();

        if (!Directory.Exists(folderPath))
            return typeNames;

        string[] scriptPaths = Directory.GetFiles(folderPath, "*.cs");
        Array.Sort(scriptPaths, StringComparer.Ordinal);

        foreach (string scriptPath in scriptPaths)
        {
            typeNames.Add(Path.GetFileNameWithoutExtension(scriptPath));
        }

        return typeNames;
    }

    public static string BuildRegistrySource(List<BitMillModule> modules, string instanceName)
    {
        string registryTypeName = $"{instanceName}_GeneratedRegistry";

        if (
            string.IsNullOrWhiteSpace(instanceName)
            || !System.Text.RegularExpressions.Regex.IsMatch(
                registryTypeName,
                @"\A[A-Za-z_][A-Za-z0-9_]*\z"
            )
        )
        {
            throw new ArgumentException(
                "实例名必须以英文字母或下划线开头，并且只能包含英文字母、数字和下划线。",
                nameof(instanceName)
            );
        }

        var source = new StringBuilder();

        source.AppendLine("using System;");
        source.AppendLine("using System.Collections.Generic;");
        source.AppendLine();
        source.AppendLine($"public sealed class {registryTypeName} : IBitMillRegistry");
        source.AppendLine("{");
        source.AppendLine("    private readonly PanelManager panelManager;");
        source.AppendLine("    private readonly Func<IViewTick, IDisposable> registerTick;");
        source.AppendLine();
        source.AppendLine(
            $"    public {registryTypeName}(PanelManager panelManager, Func<IViewTick, IDisposable> registerTick = null)"
        );
        source.AppendLine("    {");
        source.AppendLine(
            "        this.panelManager = panelManager"
                + " ?? throw new ArgumentNullException(nameof(panelManager));"
        );
        source.AppendLine("        this.registerTick = registerTick;");
        source.AppendLine("    }");
        source.AppendLine();
        source.AppendLine(
            "    private void RegisterViewTick(object view, List<Action> unbindActions)"
        );
        source.AppendLine("    {");
        source.AppendLine("        if (registerTick != null && view is IViewTick tickable)");
        source.AppendLine("            unbindActions.Add(registerTick(tickable).Dispose);");
        source.AppendLine("    }");
        source.AppendLine();
        source.AppendLine("    public BitMillModuleInstance Create(string moduleId)");
        source.AppendLine("    {");
        source.AppendLine("        switch (moduleId)");
        source.AppendLine("        {");

        for (int moduleIndex = 0; moduleIndex < modules.Count; moduleIndex++)
        {
            string moduleId = modules[moduleIndex]
                .ModuleId.Replace("\\", "\\\\")
                .Replace("\"", "\\\"")
                .Replace("\r", "\\r")
                .Replace("\n", "\\n");

            source.AppendLine($"            case \"{moduleId}\":");
            source.AppendLine($"                return CreateModule{moduleIndex}();");
        }

        source.AppendLine("            default:");
        source.AppendLine(
            "                throw new ArgumentException("
                + "$\"BitMillUI 未注册模块 '{moduleId}'。\", nameof(moduleId));"
        );
        source.AppendLine("        }");
        source.AppendLine("    }");

        for (int moduleIndex = 0; moduleIndex < modules.Count; moduleIndex++)
        {
            BitMillModule module = modules[moduleIndex];
            int viewCount = module.ViewTypeNames.Count;
            int unbindCapacity = viewCount > 0 ? viewCount * 2 + 1 : 0;

            source.AppendLine();
            source.AppendLine($"    private BitMillModuleInstance CreateModule{moduleIndex}()");
            source.AppendLine("    {");
            source.AppendLine($"        var unbindActions = new List<Action>({unbindCapacity});");
            source.AppendLine();
            source.AppendLine("        try");
            source.AppendLine("        {");

            var modelVariables = new List<string>();

            for (int modelIndex = 0; modelIndex < module.ModelTypeNames.Count; modelIndex++)
            {
                string variableName = $"model{modelIndex}";
                string typeName = module.ModelTypeNames[modelIndex];

                source.AppendLine($"            var {variableName} = new {typeName}();");
                modelVariables.Add(variableName);
            }

            string modelArguments = string.Join(", ", modelVariables);

            source.AppendLine($"            var viewModel = new {module.ViewModelTypeName}();");
            source.AppendLine($"            viewModel.BindModels({modelArguments});");

            if (viewCount > 0)
            {
                source.AppendLine();
                source.AppendLine("            var panelLifecycle = new ModulePanelLifecycle();");

                // 所有 View 先接入模块面板通知，再执行各自的 OnBound。
                for (int viewIndex = 0; viewIndex < viewCount; viewIndex++)
                {
                    string variableName = $"view{viewIndex}";
                    string typeName = module.ViewTypeNames[viewIndex];

                    source.AppendLine($"            var {variableName} = new {typeName}();");
                    source.AppendLine(
                        $"            {variableName}.SetPanelLifecycle(panelLifecycle);"
                    );
                    source.AppendLine($"            unbindActions.Add({variableName}.UnBind);");
                }

                // 清理倒序执行，因此面板会先于所有 View 注销。
                source.AppendLine(
                    "            unbindActions.Add(panelLifecycle.UnregisterPanels);"
                );
                source.AppendLine();

                for (int viewIndex = 0; viewIndex < viewCount; viewIndex++)
                {
                    source.AppendLine(
                        $"            view{viewIndex}.Bind(viewModel, panelManager);"
                    );
                    source.AppendLine(
                        $"            RegisterViewTick(view{viewIndex}, unbindActions);"
                    );
                }
            }

            source.AppendLine();
            source.AppendLine(
                "            return new BitMillModuleInstance(unbindActions.ToArray());"
            );
            source.AppendLine("        }");
            source.AppendLine("        catch");
            source.AppendLine("        {");
            source.AppendLine(
                "            new BitMillModuleInstance(unbindActions.ToArray()).Unbind();"
            );
            source.AppendLine("            throw;");
            source.AppendLine("        }");
            source.AppendLine("    }");
        }

        source.AppendLine("}");
        return source.ToString();
    }
}
