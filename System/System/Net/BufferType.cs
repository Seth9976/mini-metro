using System;

namespace System.Net
{
	// Token: 0x0200046C RID: 1132
	internal enum BufferType
	{
		// Token: 0x040011F6 RID: 4598
		Empty,
		// Token: 0x040011F7 RID: 4599
		Data,
		// Token: 0x040011F8 RID: 4600
		Token,
		// Token: 0x040011F9 RID: 4601
		Parameters,
		// Token: 0x040011FA RID: 4602
		Missing,
		// Token: 0x040011FB RID: 4603
		Extra,
		// Token: 0x040011FC RID: 4604
		Trailer,
		// Token: 0x040011FD RID: 4605
		Header,
		// Token: 0x040011FE RID: 4606
		Padding = 9,
		// Token: 0x040011FF RID: 4607
		Stream,
		// Token: 0x04001200 RID: 4608
		ChannelBindings = 14,
		// Token: 0x04001201 RID: 4609
		TargetHost = 16,
		// Token: 0x04001202 RID: 4610
		ReadOnlyFlag = -2147483648,
		// Token: 0x04001203 RID: 4611
		ReadOnlyWithChecksum = 268435456
	}
}
