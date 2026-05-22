using System;

namespace System.Globalization
{
	// Token: 0x02000693 RID: 1683
	internal enum HebrewNumberParsingState
	{
		// Token: 0x04001D07 RID: 7431
		InvalidHebrewNumber,
		// Token: 0x04001D08 RID: 7432
		NotHebrewDigit,
		// Token: 0x04001D09 RID: 7433
		FoundEndOfHebrewNumber,
		// Token: 0x04001D0A RID: 7434
		ContinueParsing
	}
}
