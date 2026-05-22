using System;
using System.IO.MemoryMappedFiles;

namespace Microsoft.Win32.SafeHandles
{
	/// <summary>Provides a safe handle that represents a memory-mapped file for sequential access.</summary>
	// Token: 0x02000003 RID: 3
	public sealed class SafeMemoryMappedFileHandle : SafeHandleZeroOrMinusOneIsInvalid
	{
		// Token: 0x06000002 RID: 2 RVA: 0x00002053 File Offset: 0x00000253
		public SafeMemoryMappedFileHandle(IntPtr preexistingHandle, bool ownsHandle)
			: base(ownsHandle)
		{
			this.handle = preexistingHandle;
		}

		// Token: 0x06000003 RID: 3 RVA: 0x00002063 File Offset: 0x00000263
		protected override bool ReleaseHandle()
		{
			MemoryMapImpl.CloseMapping(this.handle);
			this.handle = IntPtr.Zero;
			return true;
		}
	}
}
