using System;

namespace System.Xml.Schema
{
	// Token: 0x020002C8 RID: 712
	[Flags]
	internal enum XsdDateTimeFlags
	{
		// Token: 0x04000EE1 RID: 3809
		DateTime = 1,
		// Token: 0x04000EE2 RID: 3810
		Time = 2,
		// Token: 0x04000EE3 RID: 3811
		Date = 4,
		// Token: 0x04000EE4 RID: 3812
		GYearMonth = 8,
		// Token: 0x04000EE5 RID: 3813
		GYear = 16,
		// Token: 0x04000EE6 RID: 3814
		GMonthDay = 32,
		// Token: 0x04000EE7 RID: 3815
		GDay = 64,
		// Token: 0x04000EE8 RID: 3816
		GMonth = 128,
		// Token: 0x04000EE9 RID: 3817
		XdrDateTimeNoTz = 256,
		// Token: 0x04000EEA RID: 3818
		XdrDateTime = 512,
		// Token: 0x04000EEB RID: 3819
		XdrTimeNoTz = 1024,
		// Token: 0x04000EEC RID: 3820
		AllXsd = 255
	}
}
