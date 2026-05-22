using System;
using System.Collections.Generic;
using Unity.Collections;

namespace UnityEngine.UIElements.UIR
{
	// Token: 0x020003E2 RID: 994
	internal class TempAllocator<T> : IDisposable where T : struct
	{
		// Token: 0x06001A2B RID: 6699 RVA: 0x00071250 File Offset: 0x0006F450
		public TempAllocator(int poolCapacity, int excessMinCapacity, int excessMaxCapacity)
		{
			Debug.Assert(poolCapacity >= 1);
			Debug.Assert(excessMinCapacity >= 1);
			Debug.Assert(excessMinCapacity <= excessMaxCapacity);
			this.m_ExcessMinCapacity = excessMinCapacity;
			this.m_ExcessMaxCapacity = excessMaxCapacity;
			this.m_NextExcessSize = this.m_ExcessMinCapacity;
			this.m_Pool = default(TempAllocator<T>.Page);
			this.m_Pool.array = new NativeArray<T>(poolCapacity, Allocator.Persistent, NativeArrayOptions.UninitializedMemory);
			this.m_Excess = new List<TempAllocator<T>.Page>(8);
		}

		// Token: 0x170005FB RID: 1531
		// (get) Token: 0x06001A2C RID: 6700 RVA: 0x000712D1 File Offset: 0x0006F4D1
		// (set) Token: 0x06001A2D RID: 6701 RVA: 0x000712D9 File Offset: 0x0006F4D9
		private protected bool disposed { protected get; private set; }

		// Token: 0x06001A2E RID: 6702 RVA: 0x000712E2 File Offset: 0x0006F4E2
		public void Dispose()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
		}

		// Token: 0x06001A2F RID: 6703 RVA: 0x000712F4 File Offset: 0x0006F4F4
		protected void Dispose(bool disposing)
		{
			bool disposed = this.disposed;
			if (!disposed)
			{
				if (disposing)
				{
					this.ReleaseExcess();
					this.m_Pool.array.Dispose();
					this.m_Pool.used = 0;
				}
				this.disposed = true;
			}
		}

		// Token: 0x06001A30 RID: 6704 RVA: 0x00071344 File Offset: 0x0006F544
		public NativeSlice<T> Alloc(int count)
		{
			Debug.Assert(!this.disposed);
			int num = this.m_Pool.used + count;
			bool flag = num <= this.m_Pool.array.Length;
			NativeSlice<T> nativeSlice2;
			if (flag)
			{
				NativeSlice<T> nativeSlice = this.m_Pool.array.Slice(this.m_Pool.used, count);
				this.m_Pool.used = num;
				nativeSlice2 = nativeSlice;
			}
			else
			{
				bool flag2 = count > this.m_ExcessMaxCapacity;
				if (flag2)
				{
					TempAllocator<T>.Page page = new TempAllocator<T>.Page
					{
						array = new NativeArray<T>(count, Allocator.Persistent, NativeArrayOptions.UninitializedMemory),
						used = count
					};
					this.m_Excess.Add(page);
					nativeSlice2 = page.array.Slice(0, count);
				}
				else
				{
					for (int i = this.m_Excess.Count - 1; i >= 0; i--)
					{
						TempAllocator<T>.Page page2 = this.m_Excess[i];
						num = page2.used + count;
						bool flag3 = num <= page2.array.Length;
						if (flag3)
						{
							NativeSlice<T> nativeSlice3 = page2.array.Slice(page2.used, count);
							page2.used = num;
							this.m_Excess[i] = page2;
							return nativeSlice3;
						}
					}
					while (count > this.m_NextExcessSize)
					{
						this.m_NextExcessSize <<= 1;
					}
					TempAllocator<T>.Page page3 = new TempAllocator<T>.Page
					{
						array = new NativeArray<T>(this.m_NextExcessSize, Allocator.Persistent, NativeArrayOptions.UninitializedMemory),
						used = count
					};
					this.m_Excess.Add(page3);
					this.m_NextExcessSize = Mathf.Min(this.m_NextExcessSize << 1, this.m_ExcessMaxCapacity);
					nativeSlice2 = page3.array.Slice(0, count);
				}
			}
			return nativeSlice2;
		}

		// Token: 0x06001A31 RID: 6705 RVA: 0x0007151F File Offset: 0x0006F71F
		public void Reset()
		{
			this.ReleaseExcess();
			this.m_Pool.used = 0;
			this.m_NextExcessSize = this.m_ExcessMinCapacity;
		}

		// Token: 0x06001A32 RID: 6706 RVA: 0x00071544 File Offset: 0x0006F744
		private void ReleaseExcess()
		{
			foreach (TempAllocator<T>.Page page in this.m_Excess)
			{
				NativeArray<T> array = page.array;
				array.Dispose();
			}
			this.m_Excess.Clear();
		}

		// Token: 0x04000E59 RID: 3673
		private readonly int m_ExcessMinCapacity;

		// Token: 0x04000E5A RID: 3674
		private readonly int m_ExcessMaxCapacity;

		// Token: 0x04000E5B RID: 3675
		private TempAllocator<T>.Page m_Pool;

		// Token: 0x04000E5C RID: 3676
		private List<TempAllocator<T>.Page> m_Excess;

		// Token: 0x04000E5D RID: 3677
		private int m_NextExcessSize;

		// Token: 0x020003E3 RID: 995
		private struct Page
		{
			// Token: 0x04000E5F RID: 3679
			public NativeArray<T> array;

			// Token: 0x04000E60 RID: 3680
			public int used;
		}
	}
}
