using System;

namespace UnityEngine
{
	// Token: 0x02000004 RID: 4
	[Flags]
	public enum EventModifiers
	{
		// Token: 0x0400002C RID: 44
		None = 0,
		// Token: 0x0400002D RID: 45
		Shift = 1,
		// Token: 0x0400002E RID: 46
		Control = 2,
		// Token: 0x0400002F RID: 47
		Alt = 4,
		// Token: 0x04000030 RID: 48
		Command = 8,
		// Token: 0x04000031 RID: 49
		Numeric = 16,
		// Token: 0x04000032 RID: 50
		CapsLock = 32,
		// Token: 0x04000033 RID: 51
		FunctionKey = 64
	}
}
