using System;
using System.Runtime.InteropServices;

namespace System.Buffers
{
	// Token: 0x0200076F RID: 1903
	public struct MemoryHandle : IDisposable
	{
		// Token: 0x06003D61 RID: 15713 RVA: 0x000E9D6C File Offset: 0x000E7F6C
		[CLSCompliant(false)]
		public unsafe MemoryHandle(void* pointer, GCHandle handle = default(GCHandle), IPinnable pinnable = null)
		{
			this._pointer = pointer;
			this._handle = handle;
			this._pinnable = pinnable;
		}

		// Token: 0x17000A29 RID: 2601
		// (get) Token: 0x06003D62 RID: 15714 RVA: 0x000E9D83 File Offset: 0x000E7F83
		[CLSCompliant(false)]
		public unsafe void* Pointer
		{
			get
			{
				return this._pointer;
			}
		}

		// Token: 0x06003D63 RID: 15715 RVA: 0x000E9D8B File Offset: 0x000E7F8B
		public void Dispose()
		{
			if (this._handle.IsAllocated)
			{
				this._handle.Free();
			}
			if (this._pinnable != null)
			{
				this._pinnable.Unpin();
				this._pinnable = null;
			}
			this._pointer = null;
		}

		// Token: 0x04002079 RID: 8313
		private unsafe void* _pointer;

		// Token: 0x0400207A RID: 8314
		private GCHandle _handle;

		// Token: 0x0400207B RID: 8315
		private IPinnable _pinnable;
	}
}
