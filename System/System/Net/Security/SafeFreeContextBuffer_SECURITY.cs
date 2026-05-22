using System;

namespace System.Net.Security
{
	// Token: 0x020005F2 RID: 1522
	internal sealed class SafeFreeContextBuffer_SECURITY : SafeFreeContextBuffer
	{
		// Token: 0x060028A1 RID: 10401 RVA: 0x000A0FE8 File Offset: 0x0009F1E8
		internal SafeFreeContextBuffer_SECURITY()
		{
		}

		// Token: 0x060028A2 RID: 10402 RVA: 0x000A0FF0 File Offset: 0x0009F1F0
		protected override bool ReleaseHandle()
		{
			return global::Interop.SspiCli.FreeContextBuffer(this.handle) == 0;
		}
	}
}
