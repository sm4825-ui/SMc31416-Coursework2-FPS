
using UnrealBuildTool;
using System.Collections.Generic;

public class AdventureGameEditorTarget : TargetRules
{
	public AdventureGameEditorTarget(TargetInfo Target) : base(Target)
	{
		Type = TargetType.Editor;
		DefaultBuildSettings = BuildSettingsVersion.V5;

		ExtraModuleNames.AddRange( new string[] { "AdventureGame" } );
	}
}
