using System.IO;
using System.Text;
using UnityEditor;
using UnityEngine;

public struct Module
{
    public string ModuleId;
    public System.Collections.Generic.List<string> ModelTypeNames;
    public string ViewModelTypeName;
    public System.Collections.Generic.List<string> ViewTypeNames;
}

public static class ModuleGenerator
{
    public static string BuildRegistrySource(System.Collections.Generic.List<Module> list)
    {
        var source = new StringBuilder();

        source.AppendLine("using System;");
        source.AppendLine("using System.Collections.Generic;");
        source.AppendLine();
        source.AppendLine("public sealed class GeneratedRegistry");
        source.AppendLine("{");
        source.AppendLine("    private readonly PanelManager panelManager;");
        source.AppendLine();
        source.AppendLine("    public GeneratedRegistry(PanelManager panelManager)");
        source.AppendLine("    {");
        source.AppendLine(
            "        this.panelManager = panelManager"
                + " ?? throw new ArgumentNullException(nameof(panelManager));"
        );
        source.AppendLine("    }");
        source.AppendLine();
        source.AppendLine("    public ModuleInstance Create(string moduleId)");
        source.AppendLine("    {");
        source.AppendLine("        switch (moduleId)");
        source.AppendLine("        {");

        for (int moduleIndex = 0; moduleIndex < list.Count; moduleIndex++)
        {
            string moduleId = list[moduleIndex]
                .ModuleId.Replace("\\", "\\\\")
                .Replace("\"", "\\\"");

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

        for (int moduleIndex = 0; moduleIndex < list.Count; moduleIndex++)
        {
            Module module = list[moduleIndex];

            source.AppendLine();
            source.AppendLine($"    private ModuleInstance CreateModule{moduleIndex}()");
            source.AppendLine("    {");
            source.AppendLine(
                $"        var unbindActions = new List<Action>({module.ViewTypeNames.Count});"
            );
            source.AppendLine();
            source.AppendLine("        try");
            source.AppendLine("        {");

            var modelVariables = new System.Collections.Generic.List<string>();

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

            for (int viewIndex = 0; viewIndex < module.ViewTypeNames.Count; viewIndex++)
            {
                string variableName = $"view{viewIndex}";
                string typeName = module.ViewTypeNames[viewIndex];

                source.AppendLine();
                source.AppendLine($"            var {variableName} = new {typeName}();");
                source.AppendLine($"            unbindActions.Add({variableName}.UnBind);");
                source.AppendLine($"            {variableName}.Bind(viewModel, panelManager);");
            }

            source.AppendLine();
            source.AppendLine("            return new ModuleInstance(unbindActions.ToArray());");
            source.AppendLine("        }");
            source.AppendLine("        catch");
            source.AppendLine("        {");
            source.AppendLine("            new ModuleInstance(unbindActions.ToArray()).Unbind();");
            source.AppendLine("            throw;");
            source.AppendLine("        }");
            source.AppendLine("    }");
        }

        source.AppendLine("}");
        return source.ToString();
    }

    private const string outputPath =
        "Assets/Scripts/Game/BitMillUI/Generated/GeneratedRegistry.cs";

    private const string uiPath = "Assets/Scripts/UI";

    [MenuItem("Tools/BitMillUI/Generate Registry")]
    public static void Generate()
    {
        if (!Directory.Exists(uiPath))
        {
            Debug.LogError($"BitMillUI 找不到 UI 目录：{uiPath}");
            return;
        }

        System.Collections.Generic.List<Module> moduleList = new();

        foreach (string modulePath in Directory.GetDirectories("Assets/Scripts/UI"))
        {
            string moduleName = Path.GetFileName(modulePath);
            string viewModelTypeName = $"{moduleName}ViewModel";
            string viewModelPath = Path.Combine(modulePath, $"{viewModelTypeName}.cs");
            if (!File.Exists(viewModelPath))
                continue;

            string modelFolderPath = Path.Combine(modulePath, "Model");
            string viewFolderPath = Path.Combine(modulePath, "View");

            Module module = new Module
            {
                ModuleId = moduleName,
                ViewModelTypeName = viewModelTypeName,
                ModelTypeNames = new(),
                ViewTypeNames = new(),
            };

            if (Directory.Exists(modelFolderPath))
            {
                foreach (string path in Directory.GetFiles(modelFolderPath, "*.cs"))
                    module.ModelTypeNames.Add(Path.GetFileNameWithoutExtension(path));
            }

            if (Directory.Exists(viewFolderPath))
            {
                string[] viewPaths = Directory.GetFiles(viewFolderPath, "*.cs");
                System.Array.Sort(viewPaths, System.StringComparer.Ordinal);

                foreach (string path in viewPaths)
                    module.ViewTypeNames.Add(Path.GetFileNameWithoutExtension(path));
            }
            if (module.ViewTypeNames.Count <= 0)
                continue;
            moduleList.Add(module);
        }
        string source = BuildRegistrySource(moduleList);
        System.IO.File.WriteAllText(outputPath, source);
        AssetDatabase.ImportAsset(outputPath);
    }
}
