using System;

namespace UnityEngine.UIElements.UIR
{
	// Token: 0x020003EB RID: 1003
	internal class GradientRemapPool : LinkedPool<GradientRemap>
	{
		// Token: 0x06001A54 RID: 6740 RVA: 0x000720BC File Offset: 0x000702BC
		public GradientRemapPool()
			: base(() => new GradientRemap(), delegate(GradientRemap gradientRemap)
			{
				gradientRemap.Reset();
			}, 10000)
		{
		}
	}
}
