using System;
using System.Text;

namespace Mono.Net.Dns
{
	// Token: 0x0200008F RID: 143
	internal class DnsHeader
	{
		// Token: 0x0600020F RID: 527 RVA: 0x00008154 File Offset: 0x00006354
		public DnsHeader(byte[] bytes, int offset)
			: this(new ArraySegment<byte>(bytes, offset, 12))
		{
		}

		// Token: 0x06000210 RID: 528 RVA: 0x00008165 File Offset: 0x00006365
		public DnsHeader(ArraySegment<byte> segment)
		{
			if (segment.Count != 12)
			{
				throw new ArgumentException("Count must be 12", "segment");
			}
			this.bytes = segment;
		}

		// Token: 0x17000071 RID: 113
		// (get) Token: 0x06000211 RID: 529 RVA: 0x0000818F File Offset: 0x0000638F
		// (set) Token: 0x06000212 RID: 530 RVA: 0x000081CC File Offset: 0x000063CC
		public ushort ID
		{
			get
			{
				return (ushort)((int)this.bytes.Array[this.bytes.Offset] * 256 + (int)this.bytes.Array[this.bytes.Offset + 1]);
			}
			set
			{
				this.bytes.Array[this.bytes.Offset] = (byte)((value & 65280) >> 8);
				this.bytes.Array[this.bytes.Offset + 1] = (byte)(value & 255);
			}
		}

		// Token: 0x17000072 RID: 114
		// (get) Token: 0x06000213 RID: 531 RVA: 0x0000821B File Offset: 0x0000641B
		// (set) Token: 0x06000214 RID: 532 RVA: 0x00008240 File Offset: 0x00006440
		public bool IsQuery
		{
			get
			{
				return (this.bytes.Array[2 + this.bytes.Offset] & 128) > 0;
			}
			set
			{
				if (!value)
				{
					byte[] array = this.bytes.Array;
					int num = 2 + this.bytes.Offset;
					array[num] |= 128;
					return;
				}
				byte[] array2 = this.bytes.Array;
				int num2 = 2 + this.bytes.Offset;
				array2[num2] &= 127;
			}
		}

		// Token: 0x17000073 RID: 115
		// (get) Token: 0x06000215 RID: 533 RVA: 0x0000829C File Offset: 0x0000649C
		public DnsOpCode OpCode
		{
			get
			{
				return (DnsOpCode)((this.bytes.Array[2 + this.bytes.Offset] & 120) >> 3);
			}
		}

		// Token: 0x17000074 RID: 116
		// (get) Token: 0x06000216 RID: 534 RVA: 0x000082BD File Offset: 0x000064BD
		public bool AuthoritativeAnswer
		{
			get
			{
				return (this.bytes.Array[2 + this.bytes.Offset] & 4) > 0;
			}
		}

		// Token: 0x17000075 RID: 117
		// (get) Token: 0x06000217 RID: 535 RVA: 0x000082DD File Offset: 0x000064DD
		public bool Truncation
		{
			get
			{
				return (this.bytes.Array[2 + this.bytes.Offset] & 2) > 0;
			}
		}

		// Token: 0x17000076 RID: 118
		// (get) Token: 0x06000218 RID: 536 RVA: 0x000082FD File Offset: 0x000064FD
		// (set) Token: 0x06000219 RID: 537 RVA: 0x00008320 File Offset: 0x00006520
		public bool RecursionDesired
		{
			get
			{
				return (this.bytes.Array[2 + this.bytes.Offset] & 1) > 0;
			}
			set
			{
				if (value)
				{
					byte[] array = this.bytes.Array;
					int num = 2 + this.bytes.Offset;
					array[num] |= 1;
					return;
				}
				byte[] array2 = this.bytes.Array;
				int num2 = 2 + this.bytes.Offset;
				array2[num2] &= 254;
			}
		}

		// Token: 0x17000077 RID: 119
		// (get) Token: 0x0600021A RID: 538 RVA: 0x0000837B File Offset: 0x0000657B
		public bool RecursionAvailable
		{
			get
			{
				return (this.bytes.Array[3 + this.bytes.Offset] & 128) > 0;
			}
		}

		// Token: 0x17000078 RID: 120
		// (get) Token: 0x0600021B RID: 539 RVA: 0x0000839F File Offset: 0x0000659F
		public DnsRCode RCode
		{
			get
			{
				return (DnsRCode)(this.bytes.Array[3 + this.bytes.Offset] & 15);
			}
		}

		// Token: 0x0600021C RID: 540 RVA: 0x000083BE File Offset: 0x000065BE
		private static ushort GetUInt16(byte[] bytes, int offset)
		{
			return (ushort)((int)bytes[offset] * 256 + (int)bytes[offset + 1]);
		}

		// Token: 0x0600021D RID: 541 RVA: 0x000083D0 File Offset: 0x000065D0
		private static void SetUInt16(byte[] bytes, int offset, ushort val)
		{
			bytes[offset] = (byte)((val & 65280) >> 8);
			bytes[offset + 1] = (byte)(val & 255);
		}

		// Token: 0x17000079 RID: 121
		// (get) Token: 0x0600021E RID: 542 RVA: 0x000083EC File Offset: 0x000065EC
		// (set) Token: 0x0600021F RID: 543 RVA: 0x000083FF File Offset: 0x000065FF
		public ushort QuestionCount
		{
			get
			{
				return DnsHeader.GetUInt16(this.bytes.Array, 4);
			}
			set
			{
				DnsHeader.SetUInt16(this.bytes.Array, 4, value);
			}
		}

		// Token: 0x1700007A RID: 122
		// (get) Token: 0x06000220 RID: 544 RVA: 0x00008413 File Offset: 0x00006613
		public ushort AnswerCount
		{
			get
			{
				return DnsHeader.GetUInt16(this.bytes.Array, 6);
			}
		}

		// Token: 0x1700007B RID: 123
		// (get) Token: 0x06000221 RID: 545 RVA: 0x00008426 File Offset: 0x00006626
		public ushort AuthorityCount
		{
			get
			{
				return DnsHeader.GetUInt16(this.bytes.Array, 8);
			}
		}

		// Token: 0x1700007C RID: 124
		// (get) Token: 0x06000222 RID: 546 RVA: 0x00008439 File Offset: 0x00006639
		public ushort AdditionalCount
		{
			get
			{
				return DnsHeader.GetUInt16(this.bytes.Array, 10);
			}
		}

		// Token: 0x06000223 RID: 547 RVA: 0x00008450 File Offset: 0x00006650
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.AppendFormat("ID: {0} QR: {1} Opcode: {2} AA: {3} TC: {4} RD: {5} RA: {6} \r\nRCode: {7} ", new object[] { this.ID, this.IsQuery, this.OpCode, this.AuthoritativeAnswer, this.Truncation, this.RecursionDesired, this.RecursionAvailable, this.RCode });
			stringBuilder.AppendFormat("Q: {0} A: {1} NS: {2} AR: {3}\r\n", new object[] { this.QuestionCount, this.AnswerCount, this.AuthorityCount, this.AdditionalCount });
			return stringBuilder.ToString();
		}

		// Token: 0x040001F1 RID: 497
		private ArraySegment<byte> bytes;
	}
}
