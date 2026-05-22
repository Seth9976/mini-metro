using System;

namespace System.Net.Security
{
	// Token: 0x020005F9 RID: 1529
	internal sealed class SafeFreeContextBufferChannelBinding_SECURITY : SafeFreeContextBufferChannelBinding
	{
		// Token: 0x060028BA RID: 10426 RVA: 0x000A0FF0 File Offset: 0x0009F1F0
		protected override bool ReleaseHandle()
		{
			return global::Interop.SspiCli.FreeContextBuffer(this.handle) == 0;
		}
	}
}
