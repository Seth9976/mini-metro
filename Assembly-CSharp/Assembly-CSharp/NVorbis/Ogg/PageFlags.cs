using System;

namespace NVorbis.Ogg
{
	// Token: 0x020004BE RID: 1214
	[Flags]
	internal enum PageFlags
	{
		// Token: 0x04001FCF RID: 8143
		None = 0,
		// Token: 0x04001FD0 RID: 8144
		ContinuesPacket = 1,
		// Token: 0x04001FD1 RID: 8145
		BeginningOfStream = 2,
		// Token: 0x04001FD2 RID: 8146
		EndOfStream = 4
	}
}
