using System;

namespace Unity.Jobs.LowLevel.Unsafe
{
	// Token: 0x02000014 RID: 20
	public enum ScheduleMode
	{
		// Token: 0x04000014 RID: 20
		Run,
		// Token: 0x04000015 RID: 21
		[Obsolete("Batched is obsolete, use Parallel or Single depending on job type. (UnityUpgradable) -> Parallel", false)]
		Batched,
		// Token: 0x04000016 RID: 22
		Parallel = 1,
		// Token: 0x04000017 RID: 23
		Single
	}
}
