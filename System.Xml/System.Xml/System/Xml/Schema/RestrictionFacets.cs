using System;
using System.Collections;

namespace System.Xml.Schema
{
	// Token: 0x020001D9 RID: 473
	internal class RestrictionFacets
	{
		// Token: 0x0400094B RID: 2379
		internal int Length;

		// Token: 0x0400094C RID: 2380
		internal int MinLength;

		// Token: 0x0400094D RID: 2381
		internal int MaxLength;

		// Token: 0x0400094E RID: 2382
		internal ArrayList Patterns;

		// Token: 0x0400094F RID: 2383
		internal ArrayList Enumeration;

		// Token: 0x04000950 RID: 2384
		internal XmlSchemaWhiteSpace WhiteSpace;

		// Token: 0x04000951 RID: 2385
		internal object MaxInclusive;

		// Token: 0x04000952 RID: 2386
		internal object MaxExclusive;

		// Token: 0x04000953 RID: 2387
		internal object MinInclusive;

		// Token: 0x04000954 RID: 2388
		internal object MinExclusive;

		// Token: 0x04000955 RID: 2389
		internal int TotalDigits;

		// Token: 0x04000956 RID: 2390
		internal int FractionDigits;

		// Token: 0x04000957 RID: 2391
		internal RestrictionFlags Flags;

		// Token: 0x04000958 RID: 2392
		internal RestrictionFlags FixedFlags;
	}
}
