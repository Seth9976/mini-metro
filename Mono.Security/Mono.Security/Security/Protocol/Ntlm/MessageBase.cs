using System;

namespace Mono.Security.Protocol.Ntlm
{
	// Token: 0x02000043 RID: 67
	public abstract class MessageBase
	{
		// Token: 0x060001F0 RID: 496 RVA: 0x0000CC88 File Offset: 0x0000AE88
		protected MessageBase(int messageType)
		{
			this._type = messageType;
		}

		// Token: 0x17000085 RID: 133
		// (get) Token: 0x060001F1 RID: 497 RVA: 0x0000CC97 File Offset: 0x0000AE97
		// (set) Token: 0x060001F2 RID: 498 RVA: 0x0000CC9F File Offset: 0x0000AE9F
		public NtlmFlags Flags
		{
			get
			{
				return this._flags;
			}
			set
			{
				this._flags = value;
			}
		}

		// Token: 0x17000086 RID: 134
		// (get) Token: 0x060001F3 RID: 499 RVA: 0x0000CCA8 File Offset: 0x0000AEA8
		public int Type
		{
			get
			{
				return this._type;
			}
		}

		// Token: 0x060001F4 RID: 500 RVA: 0x0000CCB0 File Offset: 0x0000AEB0
		protected byte[] PrepareMessage(int messageSize)
		{
			byte[] array = new byte[messageSize];
			Buffer.BlockCopy(MessageBase.header, 0, array, 0, 8);
			array[8] = (byte)this._type;
			array[9] = (byte)(this._type >> 8);
			array[10] = (byte)(this._type >> 16);
			array[11] = (byte)(this._type >> 24);
			return array;
		}

		// Token: 0x060001F5 RID: 501 RVA: 0x0000CD08 File Offset: 0x0000AF08
		protected virtual void Decode(byte[] message)
		{
			if (message == null)
			{
				throw new ArgumentNullException("message");
			}
			if (message.Length < 12)
			{
				string text = Locale.GetText("Minimum message length is 12 bytes.");
				throw new ArgumentOutOfRangeException("message", message.Length, text);
			}
			if (!this.CheckHeader(message))
			{
				throw new ArgumentException(string.Format(Locale.GetText("Invalid Type{0} message."), this._type), "message");
			}
		}

		// Token: 0x060001F6 RID: 502 RVA: 0x0000CD78 File Offset: 0x0000AF78
		protected bool CheckHeader(byte[] message)
		{
			for (int i = 0; i < MessageBase.header.Length; i++)
			{
				if (message[i] != MessageBase.header[i])
				{
					return false;
				}
			}
			return (ulong)BitConverterLE.ToUInt32(message, 8) == (ulong)((long)this._type);
		}

		// Token: 0x060001F7 RID: 503
		public abstract byte[] GetBytes();

		// Token: 0x040000E6 RID: 230
		private static byte[] header = new byte[] { 78, 84, 76, 77, 83, 83, 80, 0 };

		// Token: 0x040000E7 RID: 231
		private int _type;

		// Token: 0x040000E8 RID: 232
		private NtlmFlags _flags;
	}
}
