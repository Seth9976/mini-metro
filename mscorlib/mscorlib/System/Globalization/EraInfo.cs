using System;
using System.Runtime.Serialization;

namespace System.Globalization
{
	// Token: 0x020006B0 RID: 1712
	[Serializable]
	internal class EraInfo
	{
		// Token: 0x06003685 RID: 13957 RVA: 0x000D068C File Offset: 0x000CE88C
		internal EraInfo(int era, int startYear, int startMonth, int startDay, int yearOffset, int minEraYear, int maxEraYear)
		{
			this.era = era;
			this.yearOffset = yearOffset;
			this.minEraYear = minEraYear;
			this.maxEraYear = maxEraYear;
			this.ticks = new DateTime(startYear, startMonth, startDay).Ticks;
		}

		// Token: 0x06003686 RID: 13958 RVA: 0x000D06D8 File Offset: 0x000CE8D8
		internal EraInfo(int era, int startYear, int startMonth, int startDay, int yearOffset, int minEraYear, int maxEraYear, string eraName, string abbrevEraName, string englishEraName)
		{
			this.era = era;
			this.yearOffset = yearOffset;
			this.minEraYear = minEraYear;
			this.maxEraYear = maxEraYear;
			this.ticks = new DateTime(startYear, startMonth, startDay).Ticks;
			this.eraName = eraName;
			this.abbrevEraName = abbrevEraName;
			this.englishEraName = englishEraName;
		}

		// Token: 0x04001E05 RID: 7685
		internal int era;

		// Token: 0x04001E06 RID: 7686
		internal long ticks;

		// Token: 0x04001E07 RID: 7687
		internal int yearOffset;

		// Token: 0x04001E08 RID: 7688
		internal int minEraYear;

		// Token: 0x04001E09 RID: 7689
		internal int maxEraYear;

		// Token: 0x04001E0A RID: 7690
		[OptionalField(VersionAdded = 4)]
		internal string eraName;

		// Token: 0x04001E0B RID: 7691
		[OptionalField(VersionAdded = 4)]
		internal string abbrevEraName;

		// Token: 0x04001E0C RID: 7692
		[OptionalField(VersionAdded = 4)]
		internal string englishEraName;
	}
}
