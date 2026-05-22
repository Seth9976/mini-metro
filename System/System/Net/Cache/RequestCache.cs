using System;

namespace System.Net.Cache
{
	// Token: 0x020005B1 RID: 1457
	internal abstract class RequestCache
	{
		// Token: 0x040018EE RID: 6382
		internal static readonly char[] LineSplits = new char[] { '\r', '\n' };

		// Token: 0x040018EF RID: 6383
		private bool _IsPrivateCache;

		// Token: 0x040018F0 RID: 6384
		private bool _CanWrite;
	}
}
