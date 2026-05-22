using System;

namespace System.Xml.Schema
{
	// Token: 0x020001BB RID: 443
	internal class KSStruct
	{
		// Token: 0x0600170D RID: 5901 RVA: 0x00083D1F File Offset: 0x00081F1F
		public KSStruct(KeySequence ks, int dim)
		{
			this.ks = ks;
			this.fields = new LocatedActiveAxis[dim];
		}

		// Token: 0x040008EA RID: 2282
		public int depth;

		// Token: 0x040008EB RID: 2283
		public KeySequence ks;

		// Token: 0x040008EC RID: 2284
		public LocatedActiveAxis[] fields;
	}
}
