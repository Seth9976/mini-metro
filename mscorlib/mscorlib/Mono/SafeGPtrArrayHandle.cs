using System;

namespace Mono
{
	// Token: 0x02000045 RID: 69
	internal struct SafeGPtrArrayHandle : IDisposable
	{
		// Token: 0x0600007E RID: 126 RVA: 0x00002B09 File Offset: 0x00000D09
		internal SafeGPtrArrayHandle(IntPtr ptr)
		{
			this.handle = new RuntimeGPtrArrayHandle(ptr);
		}

		// Token: 0x0600007F RID: 127 RVA: 0x00002B17 File Offset: 0x00000D17
		public void Dispose()
		{
			RuntimeGPtrArrayHandle.DestroyAndFree(ref this.handle);
		}

		// Token: 0x1700000C RID: 12
		// (get) Token: 0x06000080 RID: 128 RVA: 0x00002B24 File Offset: 0x00000D24
		internal int Length
		{
			get
			{
				return this.handle.Length;
			}
		}

		// Token: 0x1700000D RID: 13
		internal IntPtr this[int i]
		{
			get
			{
				return this.handle[i];
			}
		}

		// Token: 0x04000125 RID: 293
		private RuntimeGPtrArrayHandle handle;
	}
}
