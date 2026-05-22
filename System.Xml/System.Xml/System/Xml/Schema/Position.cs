using System;

namespace System.Xml.Schema
{
	// Token: 0x020001C1 RID: 449
	internal struct Position
	{
		// Token: 0x06001736 RID: 5942 RVA: 0x000847B4 File Offset: 0x000829B4
		public Position(int symbol, object particle)
		{
			this.symbol = symbol;
			this.particle = particle;
		}

		// Token: 0x04000902 RID: 2306
		public int symbol;

		// Token: 0x04000903 RID: 2307
		public object particle;
	}
}
