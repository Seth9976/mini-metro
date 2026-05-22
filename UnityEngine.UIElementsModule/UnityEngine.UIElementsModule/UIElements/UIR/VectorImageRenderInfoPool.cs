using System;

namespace UnityEngine.UIElements.UIR
{
	// Token: 0x020003E8 RID: 1000
	internal class VectorImageRenderInfoPool : LinkedPool<VectorImageRenderInfo>
	{
		// Token: 0x06001A4D RID: 6733 RVA: 0x00072020 File Offset: 0x00070220
		public VectorImageRenderInfoPool()
			: base(() => new VectorImageRenderInfo(), delegate(VectorImageRenderInfo vectorImageInfo)
			{
				vectorImageInfo.Reset();
			}, 10000)
		{
		}
	}
}
