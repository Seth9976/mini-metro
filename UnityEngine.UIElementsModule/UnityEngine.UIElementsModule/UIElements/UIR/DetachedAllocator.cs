using System;
using System.Collections.Generic;

namespace UnityEngine.UIElements.UIR
{
	// Token: 0x020003A9 RID: 937
	internal class DetachedAllocator : IDisposable
	{
		// Token: 0x06001919 RID: 6425 RVA: 0x000698EC File Offset: 0x00067AEC
		public DetachedAllocator()
		{
			this.m_MeshWriteDataPool = new List<MeshWriteData>(16);
			this.m_MeshWriteDataCount = 0;
			this.m_VertsPool = new TempAllocator<Vertex>(8192, 2048, 65536);
			this.m_IndexPool = new TempAllocator<ushort>(16384, 4096, 131072);
		}

		// Token: 0x0600191A RID: 6426 RVA: 0x00069949 File Offset: 0x00067B49
		public void Dispose()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
		}

		// Token: 0x0600191B RID: 6427 RVA: 0x0006995C File Offset: 0x00067B5C
		protected void Dispose(bool disposing)
		{
			bool disposed = this.m_Disposed;
			if (!disposed)
			{
				if (disposing)
				{
					this.m_VertsPool.Dispose();
					this.m_IndexPool.Dispose();
				}
				this.m_Disposed = true;
			}
		}

		// Token: 0x04000CB8 RID: 3256
		private TempAllocator<Vertex> m_VertsPool;

		// Token: 0x04000CB9 RID: 3257
		private TempAllocator<ushort> m_IndexPool;

		// Token: 0x04000CBA RID: 3258
		private List<MeshWriteData> m_MeshWriteDataPool;

		// Token: 0x04000CBB RID: 3259
		private int m_MeshWriteDataCount;

		// Token: 0x04000CBC RID: 3260
		private bool m_Disposed;
	}
}
