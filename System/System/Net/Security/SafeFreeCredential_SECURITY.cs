using System;

namespace System.Net.Security
{
	// Token: 0x020005F6 RID: 1526
	internal sealed class SafeFreeCredential_SECURITY : SafeFreeCredentials
	{
		// Token: 0x060028B0 RID: 10416 RVA: 0x000A1245 File Offset: 0x0009F445
		protected override bool ReleaseHandle()
		{
			return global::Interop.SspiCli.FreeCredentialsHandle(ref this._handle) == 0;
		}
	}
}
