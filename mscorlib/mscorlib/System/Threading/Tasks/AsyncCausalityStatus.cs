using System;
using System.Runtime.CompilerServices;

namespace System.Threading.Tasks
{
	// Token: 0x020002C0 RID: 704
	[FriendAccessAllowed]
	internal enum AsyncCausalityStatus
	{
		// Token: 0x04000C61 RID: 3169
		Started,
		// Token: 0x04000C62 RID: 3170
		Completed,
		// Token: 0x04000C63 RID: 3171
		Canceled,
		// Token: 0x04000C64 RID: 3172
		Error
	}
}
