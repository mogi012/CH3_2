// Copyright Epic Games, Inc. All Rights Reserved.

using UnrealBuildTool;

public class CH3_2 : ModuleRules
{
	public CH3_2(ReadOnlyTargetRules Target) : base(Target)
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
			"CH3_2",
			"CH3_2/Variant_Platforming",
			"CH3_2/Variant_Platforming/Animation",
			"CH3_2/Variant_Combat",
			"CH3_2/Variant_Combat/AI",
			"CH3_2/Variant_Combat/Animation",
			"CH3_2/Variant_Combat/Gameplay",
			"CH3_2/Variant_Combat/Interfaces",
			"CH3_2/Variant_Combat/UI",
			"CH3_2/Variant_SideScrolling",
			"CH3_2/Variant_SideScrolling/AI",
			"CH3_2/Variant_SideScrolling/Gameplay",
			"CH3_2/Variant_SideScrolling/Interfaces",
			"CH3_2/Variant_SideScrolling/UI"
		});

		// Uncomment if you are using Slate UI
		// PrivateDependencyModuleNames.AddRange(new string[] { "Slate", "SlateCore" });

		// Uncomment if you are using online features
		// PrivateDependencyModuleNames.Add("OnlineSubsystem");

		// To include OnlineSubsystemSteam, add it to the plugins section in your uproject file with the Enabled attribute set to true
	}
}
