using System;

namespace Microsoft.Win32.SafeHandles
{
	// Token: 0x02000087 RID: 135
	internal sealed class SafeLibraryHandle : SafeHandleZeroOrMinusOneIsInvalid
	{
		// Token: 0x060002A8 RID: 680 RVA: 0x00011027 File Offset: 0x0000F227
		internal SafeLibraryHandle()
			: base(true)
		{
		}

		// Token: 0x060002A9 RID: 681 RVA: 0x00011030 File Offset: 0x0000F230
		protected override bool ReleaseHandle()
		{
			return Interop.Kernel32.FreeLibrary(this.handle);
		}
	}
}
