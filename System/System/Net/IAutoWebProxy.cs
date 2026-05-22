using System;

namespace System.Net
{
	// Token: 0x020004B6 RID: 1206
	internal interface IAutoWebProxy : IWebProxy
	{
		// Token: 0x06001F27 RID: 7975
		ProxyChain GetProxies(Uri destination);
	}
}
