using System;

namespace System.Net.Security
{
	// Token: 0x020005F7 RID: 1527
	internal sealed class SafeDeleteContext_SECURITY : SafeDeleteContext
	{
		// Token: 0x060028B1 RID: 10417 RVA: 0x000A1255 File Offset: 0x0009F455
		internal SafeDeleteContext_SECURITY()
		{
		}

		// Token: 0x060028B2 RID: 10418 RVA: 0x000A125D File Offset: 0x0009F45D
		protected override bool ReleaseHandle()
		{
			if (this._EffectiveCredential != null)
			{
				this._EffectiveCredential.DangerousRelease();
			}
			return global::Interop.SspiCli.DeleteSecurityContext(ref this._handle) == 0;
		}
	}
}
