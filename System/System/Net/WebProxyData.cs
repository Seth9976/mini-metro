using System;
using System.Collections;

namespace System.Net
{
	// Token: 0x020004E0 RID: 1248
	internal class WebProxyData
	{
		// Token: 0x040014B1 RID: 5297
		internal bool bypassOnLocal;

		// Token: 0x040014B2 RID: 5298
		internal bool automaticallyDetectSettings;

		// Token: 0x040014B3 RID: 5299
		internal Uri proxyAddress;

		// Token: 0x040014B4 RID: 5300
		internal Hashtable proxyHostAddresses;

		// Token: 0x040014B5 RID: 5301
		internal Uri scriptLocation;

		// Token: 0x040014B6 RID: 5302
		internal ArrayList bypassList;
	}
}
