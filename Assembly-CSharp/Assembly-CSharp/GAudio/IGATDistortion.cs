using System;

namespace GAudio
{
	// Token: 0x0200041A RID: 1050
	public interface IGATDistortion
	{
		// Token: 0x17000A4F RID: 2639
		// (get) Token: 0x06002A8A RID: 10890
		// (set) Token: 0x06002A8B RID: 10891
		[FloatPropertyRange(0.001f, 1f)]
		float Threshold { get; set; }

		// Token: 0x17000A50 RID: 2640
		// (get) Token: 0x06002A8C RID: 10892
		// (set) Token: 0x06002A8D RID: 10893
		[FloatPropertyRange(0f, 1f)]
		float Mix { get; set; }
	}
}
