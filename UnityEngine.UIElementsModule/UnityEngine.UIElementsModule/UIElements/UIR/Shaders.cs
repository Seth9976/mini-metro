using System;

namespace UnityEngine.UIElements.UIR
{
	// Token: 0x020003E1 RID: 993
	internal static class Shaders
	{
		// Token: 0x06001A2A RID: 6698 RVA: 0x000711B8 File Offset: 0x0006F3B8
		static Shaders()
		{
			bool isUIEPackageLoaded = UIElementsPackageUtility.IsUIEPackageLoaded;
			if (isUIEPackageLoaded)
			{
				Shaders.k_AtlasBlit = "Hidden/UIE-AtlasBlit";
				Shaders.k_Editor = "Hidden/UIE-Editor";
				Shaders.k_Runtime = "Hidden/UIE-Runtime";
				Shaders.k_RuntimeWorld = "Hidden/UIE-RuntimeWorld";
				Shaders.k_GraphView = "Hidden/UIE-GraphView";
				Shaders.k_ColorConversionBlit = "Hidden/UIE-ColorConversionBlit";
			}
			else
			{
				Shaders.k_AtlasBlit = "Hidden/Internal-UIRAtlasBlitCopy";
				Shaders.k_Editor = "Hidden/UIElements/EditorUIE";
				Shaders.k_Runtime = "Hidden/Internal-UIRDefault";
				Shaders.k_RuntimeWorld = "Hidden/Internal-UIRDefaultWorld";
				Shaders.k_GraphView = "Hidden/GraphView/GraphViewUIE";
				Shaders.k_ColorConversionBlit = "Hidden/Internal-UIE-ColorConversionBlit";
			}
		}

		// Token: 0x04000E53 RID: 3667
		public static readonly string k_AtlasBlit;

		// Token: 0x04000E54 RID: 3668
		public static readonly string k_Editor;

		// Token: 0x04000E55 RID: 3669
		public static readonly string k_Runtime;

		// Token: 0x04000E56 RID: 3670
		public static readonly string k_RuntimeWorld;

		// Token: 0x04000E57 RID: 3671
		public static readonly string k_GraphView;

		// Token: 0x04000E58 RID: 3672
		public static readonly string k_ColorConversionBlit;
	}
}
