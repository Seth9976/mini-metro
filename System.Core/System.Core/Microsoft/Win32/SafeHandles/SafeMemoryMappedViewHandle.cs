using System;
using System.IO.MemoryMappedFiles;
using System.Runtime.InteropServices;

namespace Microsoft.Win32.SafeHandles
{
	/// <summary>Provides a safe handle that represents a view of a block of unmanaged memory for random access. </summary>
	// Token: 0x02000004 RID: 4
	public sealed class SafeMemoryMappedViewHandle : SafeBuffer
	{
		// Token: 0x06000004 RID: 4 RVA: 0x0000207C File Offset: 0x0000027C
		internal SafeMemoryMappedViewHandle(IntPtr mmap_handle, IntPtr base_address, long size)
			: base(true)
		{
			this.mmap_handle = mmap_handle;
			this.handle = base_address;
			base.Initialize((ulong)size);
		}

		// Token: 0x06000005 RID: 5 RVA: 0x0000209A File Offset: 0x0000029A
		internal void Flush()
		{
			MemoryMapImpl.Flush(this.mmap_handle);
		}

		// Token: 0x06000006 RID: 6 RVA: 0x000020A7 File Offset: 0x000002A7
		protected override bool ReleaseHandle()
		{
			if (this.handle != (IntPtr)(-1))
			{
				return MemoryMapImpl.Unmap(this.mmap_handle);
			}
			throw new NotImplementedException();
		}

		// Token: 0x04000001 RID: 1
		private IntPtr mmap_handle;
	}
}
