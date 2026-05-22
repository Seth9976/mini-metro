using System;
using System.IO;

namespace System.Runtime.Serialization.Formatters.Binary
{
	// Token: 0x020004EA RID: 1258
	internal sealed class SerializationHeaderRecord
	{
		// Token: 0x060027C4 RID: 10180 RVA: 0x0009DB6F File Offset: 0x0009BD6F
		internal SerializationHeaderRecord()
		{
		}

		// Token: 0x060027C5 RID: 10181 RVA: 0x0009DB7E File Offset: 0x0009BD7E
		internal SerializationHeaderRecord(BinaryHeaderEnum binaryHeaderEnum, int topId, int headerId, int majorVersion, int minorVersion)
		{
			this.binaryHeaderEnum = binaryHeaderEnum;
			this.topId = topId;
			this.headerId = headerId;
			this.majorVersion = majorVersion;
			this.minorVersion = minorVersion;
		}

		// Token: 0x060027C6 RID: 10182 RVA: 0x0009DBB4 File Offset: 0x0009BDB4
		public void Write(__BinaryWriter sout)
		{
			this.majorVersion = this.binaryFormatterMajorVersion;
			this.minorVersion = this.binaryFormatterMinorVersion;
			sout.WriteByte((byte)this.binaryHeaderEnum);
			sout.WriteInt32(this.topId);
			sout.WriteInt32(this.headerId);
			sout.WriteInt32(this.binaryFormatterMajorVersion);
			sout.WriteInt32(this.binaryFormatterMinorVersion);
		}

		// Token: 0x060027C7 RID: 10183 RVA: 0x0008DC2B File Offset: 0x0008BE2B
		private static int GetInt32(byte[] buffer, int index)
		{
			return (int)buffer[index] | ((int)buffer[index + 1] << 8) | ((int)buffer[index + 2] << 16) | ((int)buffer[index + 3] << 24);
		}

		// Token: 0x060027C8 RID: 10184 RVA: 0x0009DC18 File Offset: 0x0009BE18
		public void Read(__BinaryParser input)
		{
			byte[] array = input.ReadBytes(17);
			if (array.Length < 17)
			{
				__Error.EndOfFile();
			}
			this.majorVersion = SerializationHeaderRecord.GetInt32(array, 9);
			if (this.majorVersion > this.binaryFormatterMajorVersion)
			{
				throw new SerializationException(Environment.GetResourceString("The input stream is not a valid binary format. The starting contents (in bytes) are: {0} ...", new object[] { BitConverter.ToString(array) }));
			}
			this.binaryHeaderEnum = (BinaryHeaderEnum)array[0];
			this.topId = SerializationHeaderRecord.GetInt32(array, 1);
			this.headerId = SerializationHeaderRecord.GetInt32(array, 5);
			this.minorVersion = SerializationHeaderRecord.GetInt32(array, 13);
		}

		// Token: 0x060027C9 RID: 10185 RVA: 0x00002BF5 File Offset: 0x00000DF5
		public void Dump()
		{
		}

		// Token: 0x04001423 RID: 5155
		internal int binaryFormatterMajorVersion = 1;

		// Token: 0x04001424 RID: 5156
		internal int binaryFormatterMinorVersion;

		// Token: 0x04001425 RID: 5157
		internal BinaryHeaderEnum binaryHeaderEnum;

		// Token: 0x04001426 RID: 5158
		internal int topId;

		// Token: 0x04001427 RID: 5159
		internal int headerId;

		// Token: 0x04001428 RID: 5160
		internal int majorVersion;

		// Token: 0x04001429 RID: 5161
		internal int minorVersion;
	}
}
