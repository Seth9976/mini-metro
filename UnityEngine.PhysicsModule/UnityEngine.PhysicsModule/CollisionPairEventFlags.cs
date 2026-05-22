using System;

namespace UnityEngine
{
	// Token: 0x02000016 RID: 22
	internal enum CollisionPairEventFlags : ushort
	{
		// Token: 0x04000043 RID: 67
		SolveContacts = 1,
		// Token: 0x04000044 RID: 68
		ModifyContacts,
		// Token: 0x04000045 RID: 69
		NotifyTouchFound = 4,
		// Token: 0x04000046 RID: 70
		NotifyTouchPersists = 8,
		// Token: 0x04000047 RID: 71
		NotifyTouchLost = 16,
		// Token: 0x04000048 RID: 72
		NotifyTouchCCD = 32,
		// Token: 0x04000049 RID: 73
		NotifyThresholdForceFound = 64,
		// Token: 0x0400004A RID: 74
		NotifyThresholdForcePersists = 128,
		// Token: 0x0400004B RID: 75
		NotifyThresholdForceLost = 256,
		// Token: 0x0400004C RID: 76
		NotifyContactPoint = 512,
		// Token: 0x0400004D RID: 77
		DetectDiscreteContact = 1024,
		// Token: 0x0400004E RID: 78
		DetectCCDContact = 2048,
		// Token: 0x0400004F RID: 79
		PreSolverVelocity = 4096,
		// Token: 0x04000050 RID: 80
		PostSolverVelocity = 8192,
		// Token: 0x04000051 RID: 81
		ContactEventPose = 16384,
		// Token: 0x04000052 RID: 82
		NextFree = 32768,
		// Token: 0x04000053 RID: 83
		ContactDefault = 1025,
		// Token: 0x04000054 RID: 84
		TriggerDefault = 1044
	}
}
