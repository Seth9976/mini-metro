using System;
using Unity.Burst;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Jobs.LowLevel.Unsafe;

namespace Unity.Jobs
{
	// Token: 0x0200000A RID: 10
	public static class IJobExtensions
	{
		// Token: 0x0600000A RID: 10 RVA: 0x000020D9 File Offset: 0x000002D9
		public static void EarlyJobInit<T>() where T : struct, IJob
		{
			IJobExtensions.JobStruct<T>.Initialize();
		}

		// Token: 0x0200000B RID: 11
		internal struct JobStruct<T> where T : struct, IJob
		{
			// Token: 0x0600000B RID: 11 RVA: 0x000020E4 File Offset: 0x000002E4
			[BurstDiscard]
			internal unsafe static void Initialize()
			{
				bool flag = *IJobExtensions.JobStruct<T>.jobReflectionData.Data == IntPtr.Zero;
				if (flag)
				{
					*IJobExtensions.JobStruct<T>.jobReflectionData.Data = JobsUtility.CreateJobReflectionData(typeof(T), new IJobExtensions.JobStruct<T>.ExecuteJobFunction(IJobExtensions.JobStruct<T>.Execute), null, null);
				}
			}

			// Token: 0x0600000C RID: 12 RVA: 0x00002133 File Offset: 0x00000333
			public static void Execute(ref T data, IntPtr additionalPtr, IntPtr bufferRangePatchData, ref JobRanges ranges, int jobIndex)
			{
				data.Execute();
			}

			// Token: 0x0400000A RID: 10
			internal static readonly BurstLike.SharedStatic<IntPtr> jobReflectionData = BurstLike.SharedStatic<IntPtr>.GetOrCreate<IJobExtensions.JobStruct<T>>(0U);

			// Token: 0x0200000C RID: 12
			// (Invoke) Token: 0x0600000F RID: 15
			internal delegate void ExecuteJobFunction(ref T data, IntPtr additionalPtr, IntPtr bufferRangePatchData, ref JobRanges ranges, int jobIndex);
		}
	}
}
