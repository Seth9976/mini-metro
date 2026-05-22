using System;

namespace Mono.Net.Dns
{
	// Token: 0x02000097 RID: 151
	internal class DnsResourceRecord
	{
		// Token: 0x06000238 RID: 568 RVA: 0x000027B1 File Offset: 0x000009B1
		internal DnsResourceRecord()
		{
		}

		// Token: 0x06000239 RID: 569 RVA: 0x000088B0 File Offset: 0x00006AB0
		internal void CopyFrom(DnsResourceRecord rr)
		{
			this.name = rr.name;
			this.type = rr.type;
			this.klass = rr.klass;
			this.ttl = rr.ttl;
			this.rdlength = rr.rdlength;
			this.m_rdata = rr.m_rdata;
		}

		// Token: 0x0600023A RID: 570 RVA: 0x00008908 File Offset: 0x00006B08
		internal static DnsResourceRecord CreateFromBuffer(DnsPacket packet, int size, ref int offset)
		{
			string text = packet.ReadName(ref offset);
			DnsType dnsType = (DnsType)packet.ReadUInt16(ref offset);
			DnsClass dnsClass = (DnsClass)packet.ReadUInt16(ref offset);
			int num = packet.ReadInt32(ref offset);
			ushort num2 = packet.ReadUInt16(ref offset);
			DnsResourceRecord dnsResourceRecord = new DnsResourceRecord();
			dnsResourceRecord.name = text;
			dnsResourceRecord.type = dnsType;
			dnsResourceRecord.klass = dnsClass;
			dnsResourceRecord.ttl = num;
			dnsResourceRecord.rdlength = num2;
			dnsResourceRecord.m_rdata = new ArraySegment<byte>(packet.Packet, offset, (int)num2);
			offset += (int)num2;
			if (dnsClass == DnsClass.Internet)
			{
				if (dnsType <= DnsType.CNAME)
				{
					if (dnsType != DnsType.A)
					{
						if (dnsType == DnsType.CNAME)
						{
							dnsResourceRecord = new DnsResourceRecordCName(dnsResourceRecord);
						}
					}
					else
					{
						dnsResourceRecord = new DnsResourceRecordA(dnsResourceRecord);
					}
				}
				else if (dnsType != DnsType.PTR)
				{
					if (dnsType == DnsType.AAAA)
					{
						dnsResourceRecord = new DnsResourceRecordAAAA(dnsResourceRecord);
					}
				}
				else
				{
					dnsResourceRecord = new DnsResourceRecordPTR(dnsResourceRecord);
				}
			}
			return dnsResourceRecord;
		}

		// Token: 0x17000083 RID: 131
		// (get) Token: 0x0600023B RID: 571 RVA: 0x000089D5 File Offset: 0x00006BD5
		public DnsType Type
		{
			get
			{
				return this.type;
			}
		}

		// Token: 0x17000084 RID: 132
		// (get) Token: 0x0600023C RID: 572 RVA: 0x000089DD File Offset: 0x00006BDD
		public DnsClass Class
		{
			get
			{
				return this.klass;
			}
		}

		// Token: 0x17000085 RID: 133
		// (get) Token: 0x0600023D RID: 573 RVA: 0x000089E5 File Offset: 0x00006BE5
		public ArraySegment<byte> Data
		{
			get
			{
				return this.m_rdata;
			}
		}

		// Token: 0x0600023E RID: 574 RVA: 0x000089F0 File Offset: 0x00006BF0
		public override string ToString()
		{
			return string.Format("Name: {0}, Type: {1}, Class: {2}, Ttl: {3}, Data length: {4}", new object[]
			{
				this.name,
				this.type,
				this.klass,
				this.ttl,
				this.Data.Count
			});
		}

		// Token: 0x04000264 RID: 612
		private string name;

		// Token: 0x04000265 RID: 613
		private DnsType type;

		// Token: 0x04000266 RID: 614
		private DnsClass klass;

		// Token: 0x04000267 RID: 615
		private int ttl;

		// Token: 0x04000268 RID: 616
		private ushort rdlength;

		// Token: 0x04000269 RID: 617
		private ArraySegment<byte> m_rdata;
	}
}
