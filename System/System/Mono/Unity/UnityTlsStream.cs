using System;
using System.IO;
using System.Net.Security;
using Mono.Net.Security;
using Mono.Security.Interface;

namespace Mono.Unity
{
	// Token: 0x0200005E RID: 94
	internal class UnityTlsStream : MobileAuthenticatedStream
	{
		// Token: 0x060000E6 RID: 230 RVA: 0x00003FE4 File Offset: 0x000021E4
		public UnityTlsStream(Stream innerStream, bool leaveInnerStreamOpen, SslStream owner, MonoTlsSettings settings, MobileTlsProvider provider)
			: base(innerStream, leaveInnerStreamOpen, owner, settings, provider)
		{
		}

		// Token: 0x060000E7 RID: 231 RVA: 0x00003FF3 File Offset: 0x000021F3
		protected override MobileTlsContext CreateContext(MonoSslAuthenticationOptions options)
		{
			return new UnityTlsContext(this, options);
		}
	}
}
