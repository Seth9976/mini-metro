using System;

namespace System
{
	// Token: 0x020000EB RID: 235
	internal enum ParseFailureKind
	{
		// Token: 0x0400039D RID: 925
		None,
		// Token: 0x0400039E RID: 926
		ArgumentNull,
		// Token: 0x0400039F RID: 927
		Format,
		// Token: 0x040003A0 RID: 928
		FormatWithParameter,
		// Token: 0x040003A1 RID: 929
		FormatWithOriginalDateTime,
		// Token: 0x040003A2 RID: 930
		FormatWithFormatSpecifier,
		// Token: 0x040003A3 RID: 931
		FormatWithOriginalDateTimeAndParameter,
		// Token: 0x040003A4 RID: 932
		FormatBadDateTimeCalendar
	}
}
