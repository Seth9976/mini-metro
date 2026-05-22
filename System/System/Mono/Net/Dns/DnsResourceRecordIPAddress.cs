using System;
using System.Net;

namespace Mono.Net.Dns
{
	// Token: 0x0200009B RID: 155
	internal abstract class DnsResourceRecordIPAddress : DnsResourceRecord
	{
		// Token: 0x06000244 RID: 580 RVA: 0x00008AD8 File Offset: 0x00006CD8
		internal DnsResourceRecordIPAddress(DnsResourceRecord rr, int address_size)
		{
			base.CopyFrom(rr);
			ArraySegment<byte> data = rr.Data;
			byte[] array = new byte[address_size];
			Buffer.BlockCopy(data.Array, data.Offset, array, 0, address_size);
			this.address = new IPAddress(array);
		}

		// Token: 0x06000245 RID: 581 RVA: 0x00008B22 File Offset: 0x00006D22
		public override string ToString()
		{
			string text = base.ToString();
			string text2 = " Address: ";
			IPAddress ipaddress = this.address;
			return text + text2 + ((ipaddress != null) ? ipaddress.ToString() : null);
		}

		// Token: 0x17000087 RID: 135
		// (get) Token: 0x06000246 RID: 582 RVA: 0x00008B46 File Offset: 0x00006D46
		public IPAddress Address
		{
			get
			{
				return this.address;
			}
		}

		// Token: 0x0400026B RID: 619
		private IPAddress address;
	}
}
