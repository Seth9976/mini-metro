using System;

namespace Unity.Jobs.LowLevel.Unsafe
{
	// Token: 0x02000013 RID: 19
	public struct JobRanges
	{
		// Token: 0x0400000F RID: 15
		internal int BatchSize;

		// Token: 0x04000010 RID: 16
		internal int NumJobs;

		// Token: 0x04000011 RID: 17
		public int TotalIterationCount;

		// Token: 0x04000012 RID: 18
		internal IntPtr StartEndIndex;
	}
}
