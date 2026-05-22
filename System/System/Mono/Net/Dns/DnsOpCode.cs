using System;

namespace Mono.Net.Dns
{
	// Token: 0x02000090 RID: 144
	internal enum DnsOpCode : byte
	{
		// Token: 0x040001F3 RID: 499
		Query,
		// Token: 0x040001F4 RID: 500
		[Obsolete]
		IQuery,
		// Token: 0x040001F5 RID: 501
		Status,
		// Token: 0x040001F6 RID: 502
		Notify = 4,
		// Token: 0x040001F7 RID: 503
		Update
	}
}
