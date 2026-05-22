using System;

namespace System.IO
{
	// Token: 0x020003B7 RID: 951
	internal enum EventFilter : short
	{
		// Token: 0x04000DB4 RID: 3508
		Read = -1,
		// Token: 0x04000DB5 RID: 3509
		Write = -2,
		// Token: 0x04000DB6 RID: 3510
		Aio = -3,
		// Token: 0x04000DB7 RID: 3511
		Vnode = -4,
		// Token: 0x04000DB8 RID: 3512
		Proc = -5,
		// Token: 0x04000DB9 RID: 3513
		Signal = -6,
		// Token: 0x04000DBA RID: 3514
		Timer = -7,
		// Token: 0x04000DBB RID: 3515
		MachPort = -8,
		// Token: 0x04000DBC RID: 3516
		FS = -9,
		// Token: 0x04000DBD RID: 3517
		User = -10,
		// Token: 0x04000DBE RID: 3518
		VM = -11
	}
}
