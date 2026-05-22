using System;

namespace System.Reflection
{
	// Token: 0x0200063E RID: 1598
	[Flags]
	internal enum PInfo
	{
		// Token: 0x04001957 RID: 6487
		Attributes = 1,
		// Token: 0x04001958 RID: 6488
		GetMethod = 2,
		// Token: 0x04001959 RID: 6489
		SetMethod = 4,
		// Token: 0x0400195A RID: 6490
		ReflectedType = 8,
		// Token: 0x0400195B RID: 6491
		DeclaringType = 16,
		// Token: 0x0400195C RID: 6492
		Name = 32
	}
}
