using System;

namespace System.Net
{
	// Token: 0x020003E5 RID: 997
	[Flags]
	internal enum ContextFlagsPal
	{
		// Token: 0x04000E94 RID: 3732
		None = 0,
		// Token: 0x04000E95 RID: 3733
		Delegate = 1,
		// Token: 0x04000E96 RID: 3734
		MutualAuth = 2,
		// Token: 0x04000E97 RID: 3735
		ReplayDetect = 4,
		// Token: 0x04000E98 RID: 3736
		SequenceDetect = 8,
		// Token: 0x04000E99 RID: 3737
		Confidentiality = 16,
		// Token: 0x04000E9A RID: 3738
		UseSessionKey = 32,
		// Token: 0x04000E9B RID: 3739
		AllocateMemory = 256,
		// Token: 0x04000E9C RID: 3740
		Connection = 2048,
		// Token: 0x04000E9D RID: 3741
		InitExtendedError = 16384,
		// Token: 0x04000E9E RID: 3742
		AcceptExtendedError = 32768,
		// Token: 0x04000E9F RID: 3743
		InitStream = 32768,
		// Token: 0x04000EA0 RID: 3744
		AcceptStream = 65536,
		// Token: 0x04000EA1 RID: 3745
		InitIntegrity = 65536,
		// Token: 0x04000EA2 RID: 3746
		AcceptIntegrity = 131072,
		// Token: 0x04000EA3 RID: 3747
		InitManualCredValidation = 524288,
		// Token: 0x04000EA4 RID: 3748
		InitUseSuppliedCreds = 128,
		// Token: 0x04000EA5 RID: 3749
		InitIdentify = 131072,
		// Token: 0x04000EA6 RID: 3750
		AcceptIdentify = 524288,
		// Token: 0x04000EA7 RID: 3751
		ProxyBindings = 67108864,
		// Token: 0x04000EA8 RID: 3752
		AllowMissingBindings = 268435456,
		// Token: 0x04000EA9 RID: 3753
		UnverifiedTargetName = 536870912
	}
}
