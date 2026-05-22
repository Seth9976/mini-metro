using System;

namespace Mono.Net.Security
{
	// Token: 0x02000073 RID: 115
	internal class AsyncHandshakeRequest : AsyncProtocolRequest
	{
		// Token: 0x0600014B RID: 331 RVA: 0x0000564A File Offset: 0x0000384A
		public AsyncHandshakeRequest(MobileAuthenticatedStream parent, bool sync)
			: base(parent, sync)
		{
		}

		// Token: 0x0600014C RID: 332 RVA: 0x00005654 File Offset: 0x00003854
		protected override AsyncOperationStatus Run(AsyncOperationStatus status)
		{
			return base.Parent.ProcessHandshake(status, false);
		}
	}
}
