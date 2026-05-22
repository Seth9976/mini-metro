using System;

namespace Mono.Net.Dns
{
	// Token: 0x02000095 RID: 149
	internal class DnsQuestion
	{
		// Token: 0x06000232 RID: 562 RVA: 0x000027B1 File Offset: 0x000009B1
		internal DnsQuestion()
		{
		}

		// Token: 0x06000233 RID: 563 RVA: 0x00008841 File Offset: 0x00006A41
		internal int Init(DnsPacket packet, int offset)
		{
			this.name = packet.ReadName(ref offset);
			this.type = (DnsQType)packet.ReadUInt16(ref offset);
			this._class = (DnsQClass)packet.ReadUInt16(ref offset);
			return offset;
		}

		// Token: 0x17000080 RID: 128
		// (get) Token: 0x06000234 RID: 564 RVA: 0x0000886E File Offset: 0x00006A6E
		public string Name
		{
			get
			{
				return this.name;
			}
		}

		// Token: 0x17000081 RID: 129
		// (get) Token: 0x06000235 RID: 565 RVA: 0x00008876 File Offset: 0x00006A76
		public DnsQType Type
		{
			get
			{
				return this.type;
			}
		}

		// Token: 0x17000082 RID: 130
		// (get) Token: 0x06000236 RID: 566 RVA: 0x0000887E File Offset: 0x00006A7E
		public DnsQClass Class
		{
			get
			{
				return this._class;
			}
		}

		// Token: 0x06000237 RID: 567 RVA: 0x00008886 File Offset: 0x00006A86
		public override string ToString()
		{
			return string.Format("Name: {0} Type: {1} Class: {2}", this.Name, this.Type, this.Class);
		}

		// Token: 0x0400024D RID: 589
		private string name;

		// Token: 0x0400024E RID: 590
		private DnsQType type;

		// Token: 0x0400024F RID: 591
		private DnsQClass _class;
	}
}
