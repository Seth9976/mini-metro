using System;

namespace Mono.Net.Dns
{
	// Token: 0x0200009C RID: 156
	internal class DnsResourceRecordPTR : DnsResourceRecord
	{
		// Token: 0x06000247 RID: 583 RVA: 0x00008B50 File Offset: 0x00006D50
		internal DnsResourceRecordPTR(DnsResourceRecord rr)
		{
			base.CopyFrom(rr);
			int offset = rr.Data.Offset;
			this.dname = DnsPacket.ReadName(rr.Data.Array, ref offset);
		}

		// Token: 0x17000088 RID: 136
		// (get) Token: 0x06000248 RID: 584 RVA: 0x00008B94 File Offset: 0x00006D94
		public string DName
		{
			get
			{
				return this.dname;
			}
		}

		// Token: 0x06000249 RID: 585 RVA: 0x00008B9C File Offset: 0x00006D9C
		public override string ToString()
		{
			return base.ToString() + " DNAME: " + this.dname.ToString();
		}

		// Token: 0x0400026C RID: 620
		private string dname;
	}
}
