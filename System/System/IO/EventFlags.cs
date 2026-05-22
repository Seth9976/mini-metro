using System;

namespace System.IO
{
	// Token: 0x020003B6 RID: 950
	[Flags]
	internal enum EventFlags : ushort
	{
		// Token: 0x04000DA6 RID: 3494
		Add = 1,
		// Token: 0x04000DA7 RID: 3495
		Delete = 2,
		// Token: 0x04000DA8 RID: 3496
		Enable = 4,
		// Token: 0x04000DA9 RID: 3497
		Disable = 8,
		// Token: 0x04000DAA RID: 3498
		OneShot = 16,
		// Token: 0x04000DAB RID: 3499
		Clear = 32,
		// Token: 0x04000DAC RID: 3500
		Receipt = 64,
		// Token: 0x04000DAD RID: 3501
		Dispatch = 128,
		// Token: 0x04000DAE RID: 3502
		Flag0 = 4096,
		// Token: 0x04000DAF RID: 3503
		Flag1 = 8192,
		// Token: 0x04000DB0 RID: 3504
		SystemFlags = 61440,
		// Token: 0x04000DB1 RID: 3505
		EOF = 32768,
		// Token: 0x04000DB2 RID: 3506
		Error = 16384
	}
}
