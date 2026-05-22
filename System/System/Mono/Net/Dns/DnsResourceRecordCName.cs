using System;

namespace Mono.Net.Dns
{
	// Token: 0x0200009A RID: 154
	internal class DnsResourceRecordCName : DnsResourceRecord
	{
		// Token: 0x06000241 RID: 577 RVA: 0x00008A6C File Offset: 0x00006C6C
		internal DnsResourceRecordCName(DnsResourceRecord rr)
		{
			base.CopyFrom(rr);
			int offset = rr.Data.Offset;
			this.cname = DnsPacket.ReadName(rr.Data.Array, ref offset);
		}

		// Token: 0x17000086 RID: 134
		// (get) Token: 0x06000242 RID: 578 RVA: 0x00008AB0 File Offset: 0x00006CB0
		public string CName
		{
			get
			{
				return this.cname;
			}
		}

		// Token: 0x06000243 RID: 579 RVA: 0x00008AB8 File Offset: 0x00006CB8
		public override string ToString()
		{
			return base.ToString() + " CNAME: " + this.cname.ToString();
		}

		// Token: 0x0400026A RID: 618
		private string cname;
	}
}
