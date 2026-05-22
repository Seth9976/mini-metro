using System;
using System.IO;

namespace Microsoft.Win32.SafeHandles
{
	// Token: 0x0200008C RID: 140
	internal class SafeFindHandle : SafeHandleZeroOrMinusOneIsInvalid
	{
		// Token: 0x060002BB RID: 699 RVA: 0x00011027 File Offset: 0x0000F227
		internal SafeFindHandle()
			: base(true)
		{
		}

		// Token: 0x060002BC RID: 700 RVA: 0x0001114B File Offset: 0x0000F34B
		protected override bool ReleaseHandle()
		{
			return MonoIO.FindCloseFile(this.handle);
		}
	}
}
