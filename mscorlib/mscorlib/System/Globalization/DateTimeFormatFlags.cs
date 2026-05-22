using System;

namespace System.Globalization
{
	// Token: 0x02000689 RID: 1673
	[Flags]
	internal enum DateTimeFormatFlags
	{
		// Token: 0x04001C6E RID: 7278
		None = 0,
		// Token: 0x04001C6F RID: 7279
		UseGenitiveMonth = 1,
		// Token: 0x04001C70 RID: 7280
		UseLeapYearMonth = 2,
		// Token: 0x04001C71 RID: 7281
		UseSpacesInMonthNames = 4,
		// Token: 0x04001C72 RID: 7282
		UseHebrewRule = 8,
		// Token: 0x04001C73 RID: 7283
		UseSpacesInDayNames = 16,
		// Token: 0x04001C74 RID: 7284
		UseDigitPrefixInTokens = 32,
		// Token: 0x04001C75 RID: 7285
		NotInitialized = -1
	}
}
