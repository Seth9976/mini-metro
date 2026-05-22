using System;
using UnityEngine.Bindings;

namespace UnityEngine
{
	// Token: 0x020000AA RID: 170
	[NativeHeader("Runtime/Camera/SharedLightData.h")]
	public struct LightBakingOutput
	{
		// Token: 0x040001E2 RID: 482
		public int probeOcclusionLightIndex;

		// Token: 0x040001E3 RID: 483
		public int occlusionMaskChannel;

		// Token: 0x040001E4 RID: 484
		[NativeName("lightmapBakeMode.lightmapBakeType")]
		public LightmapBakeType lightmapBakeType;

		// Token: 0x040001E5 RID: 485
		[NativeName("lightmapBakeMode.mixedLightingMode")]
		public MixedLightingMode mixedLightingMode;

		// Token: 0x040001E6 RID: 486
		public bool isBaked;
	}
}
