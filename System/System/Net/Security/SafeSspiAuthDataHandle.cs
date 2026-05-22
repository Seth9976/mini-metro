using System;
using Microsoft.Win32.SafeHandles;

namespace System.Net.Security
{
	// Token: 0x020005F0 RID: 1520
	internal sealed class SafeSspiAuthDataHandle : SafeHandleZeroOrMinusOneIsInvalid
	{
		// Token: 0x06002899 RID: 10393 RVA: 0x0009E5BE File Offset: 0x0009C7BE
		public SafeSspiAuthDataHandle()
			: base(true)
		{
		}

		// Token: 0x0600289A RID: 10394 RVA: 0x000A0EDF File Offset: 0x0009F0DF
		protected override bool ReleaseHandle()
		{
			return global::Interop.SspiCli.SspiFreeAuthIdentity(this.handle) == global::Interop.SECURITY_STATUS.OK;
		}
	}
}
