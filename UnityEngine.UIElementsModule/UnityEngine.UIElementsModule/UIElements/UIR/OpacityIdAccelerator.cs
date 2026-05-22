using System;
using Unity.Collections;
using Unity.Collections.LowLevel.Unsafe;
using Unity.Jobs;

namespace UnityEngine.UIElements.UIR
{
	// Token: 0x020003CE RID: 974
	internal class OpacityIdAccelerator : IDisposable
	{
		// Token: 0x060019B9 RID: 6585 RVA: 0x0006E7DC File Offset: 0x0006C9DC
		public void CreateJob(NativeSlice<Vertex> oldVerts, NativeSlice<Vertex> newVerts, Color32 opacityData, int vertexCount)
		{
			JobHandle jobHandle = new OpacityIdAccelerator.OpacityIdUpdateJob
			{
				oldVerts = oldVerts,
				newVerts = newVerts,
				opacityData = opacityData
			}.Schedule(vertexCount, 128, default(JobHandle));
			bool flag = this.m_NextJobIndex == this.m_Jobs.Length;
			if (flag)
			{
				this.m_Jobs[0] = JobHandle.CombineDependencies(this.m_Jobs);
				this.m_NextJobIndex = 1;
				JobHandle.ScheduleBatchedJobs();
			}
			int nextJobIndex = this.m_NextJobIndex;
			this.m_NextJobIndex = nextJobIndex + 1;
			this.m_Jobs[nextJobIndex] = jobHandle;
		}

		// Token: 0x060019BA RID: 6586 RVA: 0x0006E880 File Offset: 0x0006CA80
		public void CompleteJobs()
		{
			bool flag = this.m_NextJobIndex > 0;
			if (flag)
			{
				bool flag2 = this.m_NextJobIndex > 1;
				if (flag2)
				{
					JobHandle.CombineDependencies(this.m_Jobs.Slice(0, this.m_NextJobIndex)).Complete();
				}
				else
				{
					this.m_Jobs[0].Complete();
				}
			}
			this.m_NextJobIndex = 0;
		}

		// Token: 0x170005E7 RID: 1511
		// (get) Token: 0x060019BB RID: 6587 RVA: 0x0006E8E8 File Offset: 0x0006CAE8
		// (set) Token: 0x060019BC RID: 6588 RVA: 0x0006E8F0 File Offset: 0x0006CAF0
		private protected bool disposed { protected get; private set; }

		// Token: 0x060019BD RID: 6589 RVA: 0x0006E8F9 File Offset: 0x0006CAF9
		public void Dispose()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
		}

		// Token: 0x060019BE RID: 6590 RVA: 0x0006E90C File Offset: 0x0006CB0C
		protected virtual void Dispose(bool disposing)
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

		// Token: 0x04000DA8 RID: 3496
		private NativeArray<JobHandle> m_Jobs = new NativeArray<JobHandle>(256, Allocator.Persistent, NativeArrayOptions.UninitializedMemory);

		// Token: 0x04000DA9 RID: 3497
		private int m_NextJobIndex;

		// Token: 0x020003CF RID: 975
		private struct OpacityIdUpdateJob : IJobParallelFor
		{
			// Token: 0x060019C0 RID: 6592 RVA: 0x0006E95C File Offset: 0x0006CB5C
			public void Execute(int i)
			{
				Vertex vertex = this.oldVerts[i];
				vertex.opacityColorPages.r = this.opacityData.r;
				vertex.opacityColorPages.g = this.opacityData.g;
				vertex.ids.b = this.opacityData.b;
				this.newVerts[i] = vertex;
			}

			// Token: 0x04000DAB RID: 3499
			[NativeDisableContainerSafetyRestriction]
			public NativeSlice<Vertex> oldVerts;

			// Token: 0x04000DAC RID: 3500
			[NativeDisableContainerSafetyRestriction]
			public NativeSlice<Vertex> newVerts;

			// Token: 0x04000DAD RID: 3501
			public Color32 opacityData;
		}
	}
}
