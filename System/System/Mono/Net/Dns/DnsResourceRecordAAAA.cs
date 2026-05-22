using System;

namespace Mono.Net.Dns
{
	// Token: 0x02000099 RID: 153
	internal class DnsResourceRecordAAAA : DnsResourceRecordIPAddress
	{
		// Token: 0x06000240 RID: 576 RVA: 0x00008A60 File Offset: 0x00006C60
		internal DnsResourceRecordAAAA(DnsResourceRecord rr)
			: base(rr, 16)
		{
		}
	}
}
