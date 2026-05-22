using System;

namespace Unity.Profiling
{
	// Token: 0x0200001F RID: 31
	[Flags]
	public enum ProfilerCounterOptions : ushort
	{
		// Token: 0x0400003A RID: 58
		None = 0,
		// Token: 0x0400003B RID: 59
		FlushOnEndOfFrame = 2,
		// Token: 0x0400003C RID: 60
		ResetToZeroOnFlush = 4
	}
}
