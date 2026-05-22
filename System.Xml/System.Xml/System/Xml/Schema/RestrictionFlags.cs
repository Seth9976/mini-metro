using System;

namespace System.Xml.Schema
{
	// Token: 0x020001D7 RID: 471
	[Flags]
	internal enum RestrictionFlags
	{
		// Token: 0x0400093B RID: 2363
		Length = 1,
		// Token: 0x0400093C RID: 2364
		MinLength = 2,
		// Token: 0x0400093D RID: 2365
		MaxLength = 4,
		// Token: 0x0400093E RID: 2366
		Pattern = 8,
		// Token: 0x0400093F RID: 2367
		Enumeration = 16,
		// Token: 0x04000940 RID: 2368
		WhiteSpace = 32,
		// Token: 0x04000941 RID: 2369
		MaxInclusive = 64,
		// Token: 0x04000942 RID: 2370
		MaxExclusive = 128,
		// Token: 0x04000943 RID: 2371
		MinInclusive = 256,
		// Token: 0x04000944 RID: 2372
		MinExclusive = 512,
		// Token: 0x04000945 RID: 2373
		TotalDigits = 1024,
		// Token: 0x04000946 RID: 2374
		FractionDigits = 2048
	}
}
