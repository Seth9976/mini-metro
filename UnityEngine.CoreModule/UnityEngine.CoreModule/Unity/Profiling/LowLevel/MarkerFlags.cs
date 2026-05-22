using System;

namespace Unity.Profiling.LowLevel
{
	// Token: 0x02000025 RID: 37
	[Flags]
	public enum MarkerFlags : ushort
	{
		// Token: 0x04000053 RID: 83
		Default = 0,
		// Token: 0x04000054 RID: 84
		Script = 2,
		// Token: 0x04000055 RID: 85
		ScriptInvoke = 32,
		// Token: 0x04000056 RID: 86
		ScriptDeepProfiler = 64,
		// Token: 0x04000057 RID: 87
		AvailabilityEditor = 4,
		// Token: 0x04000058 RID: 88
		AvailabilityNonDevelopment = 8,
		// Token: 0x04000059 RID: 89
		Warning = 16,
		// Token: 0x0400005A RID: 90
		Counter = 128,
		// Token: 0x0400005B RID: 91
		SampleGPU = 256
	}
}
