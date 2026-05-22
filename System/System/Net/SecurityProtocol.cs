using System;
using System.Security.Authentication;

namespace System.Net
{
	// Token: 0x020003EE RID: 1006
	internal static class SecurityProtocol
	{
		// Token: 0x04000ED5 RID: 3797
		public const SslProtocols DefaultSecurityProtocols = SslProtocols.Tls | SslProtocols.Tls11 | SslProtocols.Tls12;

		// Token: 0x04000ED6 RID: 3798
		public const SslProtocols SystemDefaultSecurityProtocols = SslProtocols.None;
	}
}
