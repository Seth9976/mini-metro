using System;
using System.Collections.Generic;

namespace System.Net
{
	// Token: 0x0200045D RID: 1117
	internal interface IWebProxyFinder : IDisposable
	{
		// Token: 0x06001D38 RID: 7480
		bool GetProxies(Uri destination, out IList<string> proxyList);

		// Token: 0x06001D39 RID: 7481
		void Abort();

		// Token: 0x06001D3A RID: 7482
		void Reset();

		// Token: 0x17000604 RID: 1540
		// (get) Token: 0x06001D3B RID: 7483
		bool IsValid { get; }
	}
}
