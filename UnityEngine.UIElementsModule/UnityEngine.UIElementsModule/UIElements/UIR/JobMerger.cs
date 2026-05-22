using System;
using Unity.Collections;
using Unity.Jobs;

namespace UnityEngine.UIElements.UIR
{
	// Token: 0x020003C5 RID: 965
	internal class JobMerger : IDisposable
	{
		// Token: 0x06001997 RID: 6551 RVA: 0x0006DFA3 File Offset: 0x0006C1A3
		public JobMerger(int capacity)
		{
			Debug.Assert(capacity > 1);
			this.m_Jobs = new NativeArray<JobHandle>(capacity, Allocator.Persistent, NativeArrayOptions.UninitializedMemory);
		}

		// Token: 0x06001998 RID: 6552 RVA: 0x0006DFC8 File Offset: 0x0006C1C8
		public void Add(JobHandle job)
		{
			bool flag = this.m_JobCount < this.m_Jobs.Length;
			if (flag)
			{
				int jobCount = this.m_JobCount;
				this.m_JobCount = jobCount + 1;
				this.m_Jobs[jobCount] = job;
			}
			else
			{
				this.m_Jobs[0] = JobHandle.CombineDependencies(this.m_Jobs);
				this.m_Jobs[1] = job;
				this.m_JobCount = 2;
			}
		}

		// Token: 0x06001999 RID: 6553 RVA: 0x0006E03C File Offset: 0x0006C23C
		public JobHandle MergeAndReset()
		{
			JobHandle jobHandle = default(JobHandle);
			bool flag = this.m_JobCount > 1;
			if (flag)
			{
				jobHandle = JobHandle.CombineDependencies(this.m_Jobs.Slice(0, this.m_JobCount));
			}
			else
			{
				bool flag2 = this.m_JobCount == 1;
				if (flag2)
				{
					jobHandle = this.m_Jobs[0];
				}
			}
			this.m_JobCount = 0;
			return jobHandle;
		}

		// Token: 0x170005E4 RID: 1508
		// (get) Token: 0x0600199A RID: 6554 RVA: 0x0006E09F File Offset: 0x0006C29F
		// (set) Token: 0x0600199B RID: 6555 RVA: 0x0006E0A7 File Offset: 0x0006C2A7
		private protected bool disposed { protected get; private set; }

		// Token: 0x0600199C RID: 6556 RVA: 0x0006E0B0 File Offset: 0x0006C2B0
		public void Dispose()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
		}

		// Token: 0x0600199D RID: 6557 RVA: 0x0006E0C4 File Offset: 0x0006C2C4
		protected void Dispose(bool disposing)
		{
			bool disposed = this.disposed;
			if (!disposed)
			{
				if (disposing)
				{
					this.m_Jobs.Dispose();
				}
				this.disposed = true;
			}
		}

		// Token: 0x04000D8C RID: 3468
		private NativeArray<JobHandle> m_Jobs;

		// Token: 0x04000D8D RID: 3469
		private int m_JobCount;
	}
}
