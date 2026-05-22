using System;

namespace Mono.Globalization.Unicode
{
	// Token: 0x02000053 RID: 83
	internal class TailoringInfo
	{
		// Token: 0x060000D0 RID: 208 RVA: 0x00003B9C File Offset: 0x00001D9C
		public TailoringInfo(int lcid, int tailoringIndex, int tailoringCount, bool frenchSort)
		{
			this.LCID = lcid;
			this.TailoringIndex = tailoringIndex;
			this.TailoringCount = tailoringCount;
			this.FrenchSort = frenchSort;
		}

		// Token: 0x04000147 RID: 327
		public readonly int LCID;

		// Token: 0x04000148 RID: 328
		public readonly int TailoringIndex;

		// Token: 0x04000149 RID: 329
		public readonly int TailoringCount;

		// Token: 0x0400014A RID: 330
		public readonly bool FrenchSort;
	}
}
