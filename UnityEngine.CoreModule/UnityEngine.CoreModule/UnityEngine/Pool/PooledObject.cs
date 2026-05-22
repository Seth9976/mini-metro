using System;

namespace UnityEngine.Pool
{
	// Token: 0x0200023E RID: 574
	public struct PooledObject<T> : IDisposable where T : class
	{
		// Token: 0x0600089C RID: 2204 RVA: 0x000141D2 File Offset: 0x000123D2
		public PooledObject(T value, IObjectPool<T> pool)
		{
			this.m_ToReturn = value;
			this.m_Pool = pool;
		}

		// Token: 0x0600089D RID: 2205 RVA: 0x000141E3 File Offset: 0x000123E3
		void IDisposable.Dispose()
		{
			this.m_Pool.Release(this.m_ToReturn);
		}

		// Token: 0x040005FC RID: 1532
		private readonly T m_ToReturn;

		// Token: 0x040005FD RID: 1533
		private readonly IObjectPool<T> m_Pool;
	}
}
