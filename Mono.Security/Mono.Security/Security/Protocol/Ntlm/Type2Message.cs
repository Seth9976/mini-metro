using System;
using System.Text;

namespace Mono.Security.Protocol.Ntlm
{
	// Token: 0x02000048 RID: 72
	public class Type2Message : MessageBase
	{
		// Token: 0x06000200 RID: 512 RVA: 0x0000D02D File Offset: 0x0000B22D
		public Type2Message(byte[] message)
			: base(2)
		{
			this._nonce = new byte[8];
			this.Decode(message);
		}

		// Token: 0x06000201 RID: 513 RVA: 0x0000D04C File Offset: 0x0000B24C
		~Type2Message()
		{
			if (this._nonce != null)
			{
				Array.Clear(this._nonce, 0, this._nonce.Length);
			}
		}

		// Token: 0x1700008A RID: 138
		// (get) Token: 0x06000202 RID: 514 RVA: 0x0000D090 File Offset: 0x0000B290
		public byte[] Nonce
		{
			get
			{
				return (byte[])this._nonce.Clone();
			}
		}

		// Token: 0x1700008B RID: 139
		// (get) Token: 0x06000203 RID: 515 RVA: 0x0000D0A2 File Offset: 0x0000B2A2
		public string TargetName
		{
			get
			{
				return this._targetName;
			}
		}

		// Token: 0x1700008C RID: 140
		// (get) Token: 0x06000204 RID: 516 RVA: 0x0000D0AA File Offset: 0x0000B2AA
		public byte[] TargetInfo
		{
			get
			{
				return (byte[])this._targetInfo.Clone();
			}
		}

		// Token: 0x06000205 RID: 517 RVA: 0x0000D0BC File Offset: 0x0000B2BC
		protected override void Decode(byte[] message)
		{
			base.Decode(message);
			base.Flags = (NtlmFlags)BitConverterLE.ToUInt32(message, 20);
			Buffer.BlockCopy(message, 24, this._nonce, 0, 8);
			ushort num = BitConverterLE.ToUInt16(message, 12);
			ushort num2 = BitConverterLE.ToUInt16(message, 16);
			if (num > 0)
			{
				if ((base.Flags & NtlmFlags.NegotiateOem) != (NtlmFlags)0)
				{
					this._targetName = Encoding.ASCII.GetString(message, (int)num2, (int)num);
				}
				else
				{
					this._targetName = Encoding.Unicode.GetString(message, (int)num2, (int)num);
				}
			}
			if (message.Length >= 48)
			{
				ushort num3 = BitConverterLE.ToUInt16(message, 40);
				ushort num4 = BitConverterLE.ToUInt16(message, 44);
				if (num3 > 0)
				{
					this._targetInfo = new byte[(int)num3];
					Buffer.BlockCopy(message, (int)num4, this._targetInfo, 0, (int)num3);
				}
			}
		}

		// Token: 0x06000206 RID: 518 RVA: 0x0000D170 File Offset: 0x0000B370
		public override byte[] GetBytes()
		{
			byte[] array = base.PrepareMessage(40);
			short num = (short)array.Length;
			array[16] = (byte)num;
			array[17] = (byte)(num >> 8);
			array[20] = (byte)base.Flags;
			array[21] = (byte)(base.Flags >> 8);
			array[22] = (byte)(base.Flags >> 16);
			array[23] = (byte)(base.Flags >> 24);
			Buffer.BlockCopy(this._nonce, 0, array, 24, this._nonce.Length);
			return array;
		}

		// Token: 0x040000FC RID: 252
		private byte[] _nonce;

		// Token: 0x040000FD RID: 253
		private string _targetName;

		// Token: 0x040000FE RID: 254
		private byte[] _targetInfo;
	}
}
