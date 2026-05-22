using System;

namespace System.Runtime.Serialization.Formatters.Binary
{
	// Token: 0x020004F9 RID: 1273
	internal sealed class ObjectNull
	{
		// Token: 0x0600280F RID: 10255 RVA: 0x00003C4D File Offset: 0x00001E4D
		internal ObjectNull()
		{
		}

		// Token: 0x06002810 RID: 10256 RVA: 0x0009F0F5 File Offset: 0x0009D2F5
		internal void SetNullCount(int nullCount)
		{
			this.nullCount = nullCount;
		}

		// Token: 0x06002811 RID: 10257 RVA: 0x0009F100 File Offset: 0x0009D300
		public void Write(__BinaryWriter sout)
		{
			if (this.nullCount == 1)
			{
				sout.WriteByte(10);
				return;
			}
			if (this.nullCount < 256)
			{
				sout.WriteByte(13);
				sout.WriteByte((byte)this.nullCount);
				return;
			}
			sout.WriteByte(14);
			sout.WriteInt32(this.nullCount);
		}

		// Token: 0x06002812 RID: 10258 RVA: 0x0009F158 File Offset: 0x0009D358
		public void Read(__BinaryParser input, BinaryHeaderEnum binaryHeaderEnum)
		{
			switch (binaryHeaderEnum)
			{
			case BinaryHeaderEnum.ObjectNull:
				this.nullCount = 1;
				return;
			case BinaryHeaderEnum.MessageEnd:
			case BinaryHeaderEnum.Assembly:
				break;
			case BinaryHeaderEnum.ObjectNullMultiple256:
				this.nullCount = (int)input.ReadByte();
				return;
			case BinaryHeaderEnum.ObjectNullMultiple:
				this.nullCount = input.ReadInt32();
				break;
			default:
				return;
			}
		}

		// Token: 0x06002813 RID: 10259 RVA: 0x00002BF5 File Offset: 0x00000DF5
		public void Dump()
		{
		}

		// Token: 0x0400146B RID: 5227
		internal int nullCount;
	}
}
