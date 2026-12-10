// Copyright Epic Games, Inc. All Rights Reserved.
// Use of this file is governed by the Unreal Engine End User License Agreement in LICENSE.txt (https://www.unrealengine.com/eula), unless a custom license from Epic governs your use.

using UnrealBuildTool;

public class OPD_Lab4 : ModuleRules
{
	public OPD_Lab4(ReadOnlyTargetRules Target) : base(Target)
	{
		PCHUsage = PCHUsageMode.UseExplicitOrSharedPCHs;

		PublicDependencyModuleNames.AddRange(new string[] {
			"Core",
			"CoreUObject",
			"Engine",
			"InputCore",
			"EnhancedInput",
			"AIModule",
			"StateTreeModule",
			"GameplayStateTreeModule",
			"UMG",
			"Slate"
		});

		PrivateDependencyModuleNames.AddRange(new string[] { });

		PublicIncludePaths.AddRange(new string[] {
			"OPD_Lab4",
			"OPD_Lab4/Variant_Platforming",
			"OPD_Lab4/Variant_Platforming/Animation",
			"OPD_Lab4/Variant_Combat",
			"OPD_Lab4/Variant_Combat/AI",
			"OPD_Lab4/Variant_Combat/Animation",
			"OPD_Lab4/Variant_Combat/Gameplay",
			"OPD_Lab4/Variant_Combat/Interfaces",
			"OPD_Lab4/Variant_Combat/UI",
			"OPD_Lab4/Variant_SideScrolling",
			"OPD_Lab4/Variant_SideScrolling/AI",
			"OPD_Lab4/Variant_SideScrolling/Gameplay",
			"OPD_Lab4/Variant_SideScrolling/Interfaces",
			"OPD_Lab4/Variant_SideScrolling/UI"
		});

		// Uncomment if you are using Slate UI
		// PrivateDependencyModuleNames.AddRange(new string[] { "Slate", "SlateCore" });

		// Uncomment if you are using online features
		// PrivateDependencyModuleNames.Add("OnlineSubsystem");

		// To include OnlineSubsystemSteam, add it to the plugins section in your uproject file with the Enabled attribute set to true
	}
}
