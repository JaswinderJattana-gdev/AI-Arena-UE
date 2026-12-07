using UnrealBuildTool;
using System.Collections.Generic;

public class UnrealAIArenaDemoEditorTarget : TargetRules
{
    public UnrealAIArenaDemoEditorTarget(TargetInfo Target) : base(Target)
    {
        Type = TargetType.Editor;

        DefaultBuildSettings = BuildSettingsVersion.V7;
        IncludeOrderVersion = EngineIncludeOrderVersion.Unreal5_8;

        ExtraModuleNames.Add("UnrealAIArenaDemo");
    }
}