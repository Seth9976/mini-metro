using System;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;

namespace UnityEngine.UIElements.UIR
{
	// Token: 0x020003C1 RID: 961
	internal class JobManager : IDisposable
	{
		// Token: 0x0600198C RID: 6540 RVA: 0x0006DCEB File Offset: 0x0006BEEB
		public void Add(ref NudgeJobData job)
		{
			this.m_NudgeJobs.Add(ref job);
		}

		// Token: 0x0600198D RID: 6541 RVA: 0x0006DCFB File Offset: 0x0006BEFB
		public void Add(ref ConvertMeshJobData job)
		{
			this.m_ConvertMeshJobs.Add(ref job);
		}

		// Token: 0x0600198E RID: 6542 RVA: 0x0006DD0B File Offset: 0x0006BF0B
		public void Add(ref CopyClosingMeshJobData job)
		{
			this.m_CopyClosingMeshJobs.Add(ref job);
		}

		// Token: 0x0600198F RID: 6543 RVA: 0x0006DD1C File Offset: 0x0006BF1C
		public void CompleteNudgeJobs()
		{
			foreach (NativeSlice<NudgeJobData> nativeSlice in this.m_NudgeJobs.GetPages())
			{
				this.m_JobMerger.Add(JobProcessor.ScheduleNudgeJobs((IntPtr)nativeSlice.GetUnsafePtr<NudgeJobData>(), nativeSlice.Length));
			}
			this.m_JobMerger.MergeAndReset().Complete();
			this.m_NudgeJobs.Reset();
		}

		// Token: 0x06001990 RID: 6544 RVA: 0x0006DDB4 File Offset: 0x0006BFB4
		public void CompleteConvertMeshJobs()
		{
			foreach (NativeSlice<ConvertMeshJobData> nativeSlice in this.m_ConvertMeshJobs.GetPages())
			{
				this.m_JobMerger.Add(JobProcessor.ScheduleConvertMeshJobs((IntPtr)nativeSlice.GetUnsafePtr<ConvertMeshJobData>(), nativeSlice.Length));
			}
			this.m_JobMerger.MergeAndReset().Complete();
			this.m_ConvertMeshJobs.Reset();
		}

		// Token: 0x06001991 RID: 6545 RVA: 0x0006DE4C File Offset: 0x0006C04C
		public void CompleteClosingMeshJobs()
		{
			foreach (NativeSlice<CopyClosingMeshJobData> nativeSlice in this.m_CopyClosingMeshJobs.GetPages())
			{
				this.m_JobMerger.Add(JobProcessor.ScheduleCopyClosingMeshJobs((IntPtr)nativeSlice.GetUnsafePtr<CopyClosingMeshJobData>(), nativeSlice.Length));
			}
			this.m_JobMerger.MergeAndReset().Complete();
			this.m_CopyClosingMeshJobs.Reset();
		}

		// Token: 0x170005E3 RID: 1507
		// (get) Token: 0x06001992 RID: 6546 RVA: 0x0006DEE4 File Offset: 0x0006C0E4
		// (set) Token: 0x06001993 RID: 6547 RVA: 0x0006DEEC File Offset: 0x0006C0EC
		private protected bool disposed { protected get; private set; }

		// Token: 0x06001994 RID: 6548 RVA: 0x0006DEF5 File Offset: 0x0006C0F5
		public void Dispose()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
		}

		// Token: 0x06001995 RID: 6549 RVA: 0x0006DF08 File Offset: 0x0006C108
		protected void Dispose(bool disposing)
		{
			bool disposed = this.disposed;
			if (!disposed)
			{
				if (disposing)
				{
					this.m_NudgeJobs.Dispose();
					this.m_ConvertMeshJobs.Dispose();
					this.m_CopyClosingMeshJobs.Dispose();
					this.m_JobMerger.Dispose();
				}
				this.disposed = true;
			}
		}

		// Token: 0x04000D66 RID: 3430
		private NativePagedList<NudgeJobData> m_NudgeJobs = new NativePagedList<NudgeJobData>(64);

		// Token: 0x04000D67 RID: 3431
		private NativePagedList<ConvertMeshJobData> m_ConvertMeshJobs = new NativePagedList<ConvertMeshJobData>(64);

		// Token: 0x04000D68 RID: 3432
		private NativePagedList<CopyClosingMeshJobData> m_CopyClosingMeshJobs = new NativePagedList<CopyClosingMeshJobData>(64);

		// Token: 0x04000D69 RID: 3433
		private JobMerger m_JobMerger = new JobMerger(128);
	}
}
