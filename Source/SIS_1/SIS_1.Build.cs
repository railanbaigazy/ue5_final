// Copyright Epic Games, Inc. All Rights Reserved.

using UnrealBuildTool;

public class SIS_1 : ModuleRules
{
	public SIS_1(ReadOnlyTargetRules Target) : base(Target)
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
			"SIS_1",
			"SIS_1/Variant_Platforming",
			"SIS_1/Variant_Platforming/Animation",
			"SIS_1/Variant_Combat",
			"SIS_1/Variant_Combat/AI",
			"SIS_1/Variant_Combat/Animation",
			"SIS_1/Variant_Combat/Gameplay",
			"SIS_1/Variant_Combat/Interfaces",
			"SIS_1/Variant_Combat/UI",
			"SIS_1/Variant_SideScrolling",
			"SIS_1/Variant_SideScrolling/AI",
			"SIS_1/Variant_SideScrolling/Gameplay",
			"SIS_1/Variant_SideScrolling/Interfaces",
			"SIS_1/Variant_SideScrolling/UI"
		});

		// Uncomment if you are using Slate UI
		// PrivateDependencyModuleNames.AddRange(new string[] { "Slate", "SlateCore" });

		// Uncomment if you are using online features
		// PrivateDependencyModuleNames.Add("OnlineSubsystem");

		// To include OnlineSubsystemSteam, add it to the plugins section in your uproject file with the Enabled attribute set to true
	}
}
