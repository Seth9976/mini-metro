using System;
using System.Collections.Generic;
using Unity.Collections;

namespace UnityEngine.UIElements.UIR
{
	// Token: 0x020003CD RID: 973
	internal class NativePagedList<T> : IDisposable where T : struct
	{
		// Token: 0x060019B1 RID: 6577 RVA: 0x0006E538 File Offset: 0x0006C738
		public NativePagedList(int poolCapacity)
		{
			Debug.Assert(poolCapacity > 0);
			this.k_PoolCapacity = Mathf.NextPowerOfTwo(poolCapacity);
		}

		// Token: 0x060019B2 RID: 6578 RVA: 0x0006E570 File Offset: 0x0006C770
		public void Add(ref T data)
		{
			bool flag = this.m_CurrentPageCount < this.m_CurrentPage.Length;
			if (flag)
			{
				int currentPageCount = this.m_CurrentPageCount;
				this.m_CurrentPageCount = currentPageCount + 1;
				this.m_CurrentPage[currentPageCount] = data;
			}
			else
			{
				int num = ((this.m_Pages.Count > 0) ? (this.m_CurrentPage.Length << 1) : this.k_PoolCapacity);
				this.m_CurrentPage = new NativeArray<T>(num, Allocator.Persistent, NativeArrayOptions.UninitializedMemory);
				this.m_Pages.Add(this.m_CurrentPage);
				this.m_CurrentPage[0] = data;
				this.m_CurrentPageCount = 1;
			}
		}

		// Token: 0x060019B3 RID: 6579 RVA: 0x0006E61C File Offset: 0x0006C81C
		public List<NativeSlice<T>> GetPages()
		{
			this.m_Enumerator.Clear();
			bool flag = this.m_Pages.Count > 0;
			if (flag)
			{
				int num = this.m_Pages.Count - 1;
				for (int i = 0; i < num; i++)
				{
					this.m_Enumerator.Add(this.m_Pages[i]);
				}
				bool flag2 = this.m_CurrentPageCount > 0;
				if (flag2)
				{
					this.m_Enumerator.Add(this.m_CurrentPage.Slice(0, this.m_CurrentPageCount));
				}
			}
			return this.m_Enumerator;
		}

		// Token: 0x060019B4 RID: 6580 RVA: 0x0006E6C0 File Offset: 0x0006C8C0
		public void Reset()
		{
			bool flag = this.m_Pages.Count > 1;
			if (flag)
			{
				this.m_CurrentPage = this.m_Pages[0];
				for (int i = 1; i < this.m_Pages.Count; i++)
				{
					this.m_Pages[i].Dispose();
				}
				this.m_Pages.Clear();
				this.m_Pages.Add(this.m_CurrentPage);
			}
			this.m_CurrentPageCount = 0;
		}

		// Token: 0x170005E6 RID: 1510
		// (get) Token: 0x060019B5 RID: 6581 RVA: 0x0006E748 File Offset: 0x0006C948
		// (set) Token: 0x060019B6 RID: 6582 RVA: 0x0006E750 File Offset: 0x0006C950
		private protected bool disposed { protected get; private set; }

		// Token: 0x060019B7 RID: 6583 RVA: 0x0006E759 File Offset: 0x0006C959
		public void Dispose()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
		}

		// Token: 0x060019B8 RID: 6584 RVA: 0x0006E76C File Offset: 0x0006C96C
		protected void Dispose(bool disposing)
		{
			bool disposed = this.disposed;
			if (!disposed)
			{
				if (disposing)
				{
					for (int i = 0; i < this.m_Pages.Count; i++)
					{
						this.m_Pages[i].Dispose();
					}
					this.m_Pages.Clear();
					this.m_CurrentPageCount = 0;
				}
				this.disposed = true;
			}
		}

		// Token: 0x04000DA2 RID: 3490
		private readonly int k_PoolCapacity;

		// Token: 0x04000DA3 RID: 3491
		private List<NativeArray<T>> m_Pages = new List<NativeArray<T>>(8);

		// Token: 0x04000DA4 RID: 3492
		private NativeArray<T> m_CurrentPage;

		// Token: 0x04000DA5 RID: 3493
		private int m_CurrentPageCount;

		// Token: 0x04000DA6 RID: 3494
		private List<NativeSlice<T>> m_Enumerator = new List<NativeSlice<T>>(8);
	}
}
