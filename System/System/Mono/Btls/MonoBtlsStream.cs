using System;
using System.IO;
using System.Net.Security;
using Mono.Net.Security;
using Mono.Security.Interface;

namespace Mono.Btls
{
	// Token: 0x020000C8 RID: 200
	internal class MonoBtlsStream : MobileAuthenticatedStream
	{
		// Token: 0x0600037B RID: 891 RVA: 0x00003FE4 File Offset: 0x000021E4
		public MonoBtlsStream(Stream innerStream, bool leaveInnerStreamOpen, SslStream owner, MonoTlsSettings settings, MobileTlsProvider provider)
			: base(innerStream, leaveInnerStreamOpen, owner, settings, provider)
		{
		}

		// Token: 0x0600037C RID: 892 RVA: 0x0000C4C5 File Offset: 0x0000A6C5
		protected override MobileTlsContext CreateContext(MonoSslAuthenticationOptions options)
		{
			return new MonoBtlsContext(this, options);
		}
	}
}
