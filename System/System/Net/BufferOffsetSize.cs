using System;

namespace System.Net
{
	// Token: 0x020004A4 RID: 1188
	internal class BufferOffsetSize
	{
		// Token: 0x06001ECE RID: 7886 RVA: 0x0007B3DC File Offset: 0x000795DC
		internal BufferOffsetSize(byte[] buffer, int offset, int size, bool copyBuffer)
		{
			if (copyBuffer)
			{
				byte[] array = new byte[size];
				global::System.Buffer.BlockCopy(buffer, offset, array, 0, size);
				offset = 0;
				buffer = array;
			}
			this.Buffer = buffer;
			this.Offset = offset;
			this.Size = size;
		}

		// Token: 0x06001ECF RID: 7887 RVA: 0x0007B41F File Offset: 0x0007961F
		internal BufferOffsetSize(byte[] buffer, bool copyBuffer)
			: this(buffer, 0, buffer.Length, copyBuffer)
		{
		}

		// Token: 0x04001372 RID: 4978
		internal byte[] Buffer;

		// Token: 0x04001373 RID: 4979
		internal int Offset;

		// Token: 0x04001374 RID: 4980
		internal int Size;
	}
}
