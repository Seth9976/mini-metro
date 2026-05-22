using System;

namespace Mono.Net.Dns
{
	// Token: 0x02000098 RID: 152
	internal class DnsResourceRecordA : DnsResourceRecordIPAddress
	{
		// Token: 0x0600023F RID: 575 RVA: 0x00008A56 File Offset: 0x00006C56
		internal DnsResourceRecordA(DnsResourceRecord rr)
			: base(rr, 4)
		{
		}
	}
}
