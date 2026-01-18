using UnrealBuildTool;
using System.IO;

public class ExtendedGraphicsProgramming : ModuleRules
{
	public ExtendedGraphicsProgramming(ReadOnlyTargetRules Target) : base(Target)
	{
		PCHUsage = ModuleRules.PCHUsageMode.UseExplicitOrSharedPCHs;

		PrivateIncludePaths.AddRange(
			new string[]
			{
				// … add other private include paths required here …
				Path.Combine(GetModuleDirectory("Renderer"), "Internal"),
				Path.Combine(GetModuleDirectory("Renderer"), "Private")
			}
		);

		PublicDependencyModuleNames.AddRange(new string[]
		{
			"Core", "Engine"
		});
		PrivateDependencyModuleNames.AddRange(new string[]
		{
			"CoreUObject",
			"Projects",
			"Engine",
			"Slate",
			"SlateCore",
			"Renderer", "RenderCore", "RHICore", "RHI"
		});
	}
}