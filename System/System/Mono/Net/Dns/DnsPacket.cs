using System;

namespace Mono.Net.Dns
{
	// Token: 0x02000091 RID: 145
	internal abstract class DnsPacket
	{
		// Token: 0x06000224 RID: 548 RVA: 0x000027B1 File Offset: 0x000009B1
		protected DnsPacket()
		{
		}

		// Token: 0x06000225 RID: 549 RVA: 0x00008538 File Offset: 0x00006738
		protected DnsPacket(byte[] buffer, int length)
		{
			if (buffer == null)
			{
				throw new ArgumentNullException("buffer");
			}
			if (length <= 0)
			{
				throw new ArgumentOutOfRangeException("length", "Must be greater than zero.");
			}
			this.packet = buffer;
			this.position = length;
			this.header = new DnsHeader(new ArraySegment<byte>(this.packet, 0, 12));
		}

		// Token: 0x1700007D RID: 125
		// (get) Token: 0x06000226 RID: 550 RVA: 0x00008594 File Offset: 0x00006794
		public byte[] Packet
		{
			get
			{
				return this.packet;
			}
		}

		// Token: 0x1700007E RID: 126
		// (get) Token: 0x06000227 RID: 551 RVA: 0x0000859C File Offset: 0x0000679C
		public int Length
		{
			get
			{
				return this.position;
			}
		}

		// Token: 0x1700007F RID: 127
		// (get) Token: 0x06000228 RID: 552 RVA: 0x000085A4 File Offset: 0x000067A4
		public DnsHeader Header
		{
			get
			{
				return this.header;
			}
		}

		// Token: 0x06000229 RID: 553 RVA: 0x000085AC File Offset: 0x000067AC
		protected void WriteUInt16(ushort v)
		{
			byte[] array = this.packet;
			int num = this.position;
			this.position = num + 1;
			array[num] = (byte)((v & 65280) >> 8);
			byte[] array2 = this.packet;
			num = this.position;
			this.position = num + 1;
			array2[num] = (byte)(v & 255);
		}

		// Token: 0x0600022A RID: 554 RVA: 0x000085FC File Offset: 0x000067FC
		protected void WriteStringBytes(string str, int offset, int count)
		{
			int num = offset;
			int i = 0;
			while (i < count)
			{
				byte[] array = this.packet;
				int num2 = this.position;
				this.position = num2 + 1;
				array[num2] = (byte)str[num];
				i++;
				num++;
			}
		}

		// Token: 0x0600022B RID: 555 RVA: 0x0000863C File Offset: 0x0000683C
		protected void WriteLabel(string str, int offset, int count)
		{
			byte[] array = this.packet;
			int num = this.position;
			this.position = num + 1;
			array[num] = (byte)count;
			this.WriteStringBytes(str, offset, count);
		}

		// Token: 0x0600022C RID: 556 RVA: 0x0000866C File Offset: 0x0000686C
		protected void WriteDnsName(string name)
		{
			if (!DnsUtil.IsValidDnsName(name))
			{
				throw new ArgumentException("Invalid DNS name");
			}
			if (!string.IsNullOrEmpty(name))
			{
				int length = name.Length;
				int num = 0;
				int num2 = 0;
				for (int i = 0; i < length; i++)
				{
					if (name[i] != '.')
					{
						num2++;
					}
					else
					{
						if (i == 0)
						{
							break;
						}
						this.WriteLabel(name, num, num2);
						num += num2 + 1;
						num2 = 0;
					}
				}
				if (num2 > 0)
				{
					this.WriteLabel(name, num, num2);
				}
			}
			byte[] array = this.packet;
			int num3 = this.position;
			this.position = num3 + 1;
			array[num3] = 0;
		}

		// Token: 0x0600022D RID: 557 RVA: 0x000086F9 File Offset: 0x000068F9
		protected internal string ReadName(ref int offset)
		{
			return DnsUtil.ReadName(this.packet, ref offset);
		}

		// Token: 0x0600022E RID: 558 RVA: 0x00008707 File Offset: 0x00006907
		protected internal static string ReadName(byte[] buffer, ref int offset)
		{
			return DnsUtil.ReadName(buffer, ref offset);
		}

		// Token: 0x0600022F RID: 559 RVA: 0x00008710 File Offset: 0x00006910
		protected internal ushort ReadUInt16(ref int offset)
		{
			byte[] array = this.packet;
			int num = offset;
			offset = num + 1;
			ushort num2 = array[num] << 8;
			byte[] array2 = this.packet;
			num = offset;
			offset = num + 1;
			return num2 + array2[num];
		}

		// Token: 0x06000230 RID: 560 RVA: 0x00008744 File Offset: 0x00006944
		protected internal int ReadInt32(ref int offset)
		{
			byte[] array = this.packet;
			int num = offset;
			offset = num + 1;
			int num2 = array[num] << 24;
			byte[] array2 = this.packet;
			num = offset;
			offset = num + 1;
			int num3 = num2 + (array2[num] << 16);
			byte[] array3 = this.packet;
			num = offset;
			offset = num + 1;
			int num4 = num3 + (array3[num] << 8);
			byte[] array4 = this.packet;
			num = offset;
			offset = num + 1;
			return num4 + array4[num];
		}

		// Token: 0x040001F8 RID: 504
		protected byte[] packet;

		// Token: 0x040001F9 RID: 505
		protected int position;

		// Token: 0x040001FA RID: 506
		protected DnsHeader header;
	}
}
