// Copyright Epic Games, Inc. All Rights Reserved.

using UnrealBuildTool;

public class VarvaraStudy : ModuleRules
{
	public VarvaraStudy(ReadOnlyTargetRules Target) : base(Target)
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
			"VarvaraStudy",
			"VarvaraStudy/Variant_Platforming",
			"VarvaraStudy/Variant_Platforming/Animation",
			"VarvaraStudy/Variant_Combat",
			"VarvaraStudy/Variant_Combat/AI",
			"VarvaraStudy/Variant_Combat/Animation",
			"VarvaraStudy/Variant_Combat/Gameplay",
			"VarvaraStudy/Variant_Combat/Interfaces",
			"VarvaraStudy/Variant_Combat/UI",
			"VarvaraStudy/Variant_SideScrolling",
			"VarvaraStudy/Variant_SideScrolling/AI",
			"VarvaraStudy/Variant_SideScrolling/Gameplay",
			"VarvaraStudy/Variant_SideScrolling/Interfaces",
			"VarvaraStudy/Variant_SideScrolling/UI"
		});

		// Uncomment if you are using Slate UI
		// PrivateDependencyModuleNames.AddRange(new string[] { "Slate", "SlateCore" });

		// Uncomment if you are using online features
		// PrivateDependencyModuleNames.Add("OnlineSubsystem");

		// To include OnlineSubsystemSteam, add it to the plugins section in your uproject file with the Enabled attribute set to true
	}
}
