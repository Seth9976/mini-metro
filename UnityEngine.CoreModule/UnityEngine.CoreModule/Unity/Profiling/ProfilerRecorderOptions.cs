using System;

namespace Unity.Profiling
{
	// Token: 0x02000020 RID: 32
	[Flags]
	public enum ProfilerRecorderOptions
	{
		// Token: 0x0400003E RID: 62
		None = 0,
		// Token: 0x0400003F RID: 63
		StartImmediately = 1,
		// Token: 0x04000040 RID: 64
		KeepAliveDuringDomainReload = 2,
		// Token: 0x04000041 RID: 65
		CollectOnlyOnCurrentThread = 4,
		// Token: 0x04000042 RID: 66
		WrapAroundWhenCapacityReached = 8,
		// Token: 0x04000043 RID: 67
		SumAllSamplesInFrame = 16,
		// Token: 0x04000044 RID: 68
		GpuRecorder = 64,
		// Token: 0x04000045 RID: 69
		Default = 24
	}
}
