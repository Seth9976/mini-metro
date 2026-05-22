using System;

namespace System
{
	// Token: 0x020000EC RID: 236
	[Flags]
	internal enum ParseFlags
	{
		// Token: 0x040003A6 RID: 934
		HaveYear = 1,
		// Token: 0x040003A7 RID: 935
		HaveMonth = 2,
		// Token: 0x040003A8 RID: 936
		HaveDay = 4,
		// Token: 0x040003A9 RID: 937
		HaveHour = 8,
		// Token: 0x040003AA RID: 938
		HaveMinute = 16,
		// Token: 0x040003AB RID: 939
		HaveSecond = 32,
		// Token: 0x040003AC RID: 940
		HaveTime = 64,
		// Token: 0x040003AD RID: 941
		HaveDate = 128,
		// Token: 0x040003AE RID: 942
		TimeZoneUsed = 256,
		// Token: 0x040003AF RID: 943
		TimeZoneUtc = 512,
		// Token: 0x040003B0 RID: 944
		ParsedMonthName = 1024,
		// Token: 0x040003B1 RID: 945
		CaptureOffset = 2048,
		// Token: 0x040003B2 RID: 946
		YearDefault = 4096,
		// Token: 0x040003B3 RID: 947
		Rfc1123Pattern = 8192,
		// Token: 0x040003B4 RID: 948
		UtcSortPattern = 16384
	}
}
