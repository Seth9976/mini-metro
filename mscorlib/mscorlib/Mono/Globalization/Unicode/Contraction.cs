using System;

namespace Mono.Globalization.Unicode
{
	// Token: 0x02000054 RID: 84
	internal class Contraction
	{
		// Token: 0x060000D1 RID: 209 RVA: 0x00003BC1 File Offset: 0x00001DC1
		public Contraction(int index, char[] source, string replacement, byte[] sortkey)
		{
			this.Index = index;
			this.Source = source;
			this.Replacement = replacement;
			this.SortKey = sortkey;
		}

		// Token: 0x0400014B RID: 331
		public int Index;

		// Token: 0x0400014C RID: 332
		public readonly char[] Source;

		// Token: 0x0400014D RID: 333
		public readonly string Replacement;

		// Token: 0x0400014E RID: 334
		public readonly byte[] SortKey;
	}
}
