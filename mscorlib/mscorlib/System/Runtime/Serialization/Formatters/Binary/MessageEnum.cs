using System;

namespace System.Runtime.Serialization.Formatters.Binary
{
	// Token: 0x02000516 RID: 1302
	[Flags]
	[Serializable]
	internal enum MessageEnum
	{
		// Token: 0x040015BE RID: 5566
		NoArgs = 1,
		// Token: 0x040015BF RID: 5567
		ArgsInline = 2,
		// Token: 0x040015C0 RID: 5568
		ArgsIsArray = 4,
		// Token: 0x040015C1 RID: 5569
		ArgsInArray = 8,
		// Token: 0x040015C2 RID: 5570
		NoContext = 16,
		// Token: 0x040015C3 RID: 5571
		ContextInline = 32,
		// Token: 0x040015C4 RID: 5572
		ContextInArray = 64,
		// Token: 0x040015C5 RID: 5573
		MethodSignatureInArray = 128,
		// Token: 0x040015C6 RID: 5574
		PropertyInArray = 256,
		// Token: 0x040015C7 RID: 5575
		NoReturnValue = 512,
		// Token: 0x040015C8 RID: 5576
		ReturnValueVoid = 1024,
		// Token: 0x040015C9 RID: 5577
		ReturnValueInline = 2048,
		// Token: 0x040015CA RID: 5578
		ReturnValueInArray = 4096,
		// Token: 0x040015CB RID: 5579
		ExceptionInArray = 8192,
		// Token: 0x040015CC RID: 5580
		GenericMethod = 32768
	}
}
