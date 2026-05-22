using System;

namespace Mono.Net.Security
{
	// Token: 0x0200006C RID: 108
	internal class BufferOffsetSize2 : BufferOffsetSize
	{
		// Token: 0x06000130 RID: 304 RVA: 0x00004E99 File Offset: 0x00003099
		public BufferOffsetSize2(int size)
			: base(new byte[size], 0, 0)
		{
			this.InitialSize = size;
		}

		// Token: 0x06000131 RID: 305 RVA: 0x00004EB0 File Offset: 0x000030B0
		public void Reset()
		{
			this.Offset = (this.Size = 0);
			this.TotalBytes = 0;
			this.Buffer = new byte[this.InitialSize];
			this.Complete = false;
		}

		// Token: 0x06000132 RID: 306 RVA: 0x00004EEC File Offset: 0x000030EC
		public void MakeRoom(int size)
		{
			if (base.Remaining >= size)
			{
				return;
			}
			int num = size - base.Remaining;
			if (this.Offset == 0 && this.Size == 0)
			{
				this.Buffer = new byte[size];
				return;
			}
			byte[] array = new byte[this.Buffer.Length + num];
			this.Buffer.CopyTo(array, 0);
			this.Buffer = array;
		}

		// Token: 0x06000133 RID: 307 RVA: 0x00004F4D File Offset: 0x0000314D
		public void AppendData(byte[] buffer, int offset, int size)
		{
			this.MakeRoom(size);
			global::System.Buffer.BlockCopy(buffer, offset, this.Buffer, base.EndOffset, size);
			this.Size += size;
		}

		// Token: 0x04000155 RID: 341
		public readonly int InitialSize;
	}
}
