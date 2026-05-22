using System;
using Unity.Burst;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Jobs.LowLevel.Unsafe;

namespace Unity.Jobs
{
	// Token: 0x0200000E RID: 14
	public static class IJobParallelForExtensions
	{
		// Token: 0x06000011 RID: 17 RVA: 0x00002150 File Offset: 0x00000350
		private unsafe static IntPtr GetReflectionData<T>() where T : struct, IJobParallelFor
		{
			IJobParallelForExtensions.ParallelForJobStruct<T>.Initialize();
			return *IJobParallelForExtensions.ParallelForJobStruct<T>.jobReflectionData.Data;
		}

		// Token: 0x06000012 RID: 18 RVA: 0x00002178 File Offset: 0x00000378
		public static JobHandle Schedule<T>(this T jobData, int arrayLength, int innerloopBatchCount, JobHandle dependsOn = default(JobHandle)) where T : struct, IJobParallelFor
		{
			JobsUtility.JobScheduleParameters jobScheduleParameters = new JobsUtility.JobScheduleParameters(UnsafeUtility.AddressOf<T>(ref jobData), IJobParallelForExtensions.GetReflectionData<T>(), dependsOn, ScheduleMode.Batched);
			return JobsUtility.ScheduleParallelFor(ref jobScheduleParameters, arrayLength, innerloopBatchCount);
		}

		// Token: 0x0200000F RID: 15
		internal struct ParallelForJobStruct<T> where T : struct, IJobParallelFor
		{
			// Token: 0x06000013 RID: 19 RVA: 0x000021A8 File Offset: 0x000003A8
			[BurstDiscard]
			internal unsafe static void Initialize()
			{
				bool flag = *IJobParallelForExtensions.ParallelForJobStruct<T>.jobReflectionData.Data == IntPtr.Zero;
				if (flag)
				{
					*IJobParallelForExtensions.ParallelForJobStruct<T>.jobReflectionData.Data = JobsUtility.CreateJobReflectionData(typeof(T), new IJobParallelForExtensions.ParallelForJobStruct<T>.ExecuteJobFunction(IJobParallelForExtensions.ParallelForJobStruct<T>.Execute), null, null);
				}
			}

			// Token: 0x06000014 RID: 20 RVA: 0x000021F8 File Offset: 0x000003F8
			public static void Execute(ref T jobData, IntPtr additionalPtr, IntPtr bufferRangePatchData, ref JobRanges ranges, int jobIndex)
			{
				for (;;)
				{
					int num;
					int num2;
					bool flag = !JobsUtility.GetWorkStealingRange(ref ranges, jobIndex, out num, out num2);
					if (flag)
					{
						break;
					}
					int num3 = num2;
					for (int i = num; i < num3; i++)
					{
						jobData.Execute(i);
					}
				}
			}

			// Token: 0x0400000B RID: 11
			internal static readonly BurstLike.SharedStatic<IntPtr> jobReflectionData = BurstLike.SharedStatic<IntPtr>.GetOrCreate<IJobParallelForExtensions.ParallelForJobStruct<T>>(0U);

			// Token: 0x02000010 RID: 16
			// (Invoke) Token: 0x06000017 RID: 23
			public delegate void ExecuteJobFunction(ref T data, IntPtr additionalPtr, IntPtr bufferRangePatchData, ref JobRanges ranges, int jobIndex);
		}
	}
}
