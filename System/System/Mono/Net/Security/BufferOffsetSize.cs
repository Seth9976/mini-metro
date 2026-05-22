using System;

namespace Mono.Net.Security
{
	// Token: 0x0200006B RID: 107
	internal class BufferOffsetSize
	{
		// Token: 0x17000029 RID: 41
		// (get) Token: 0x0600012C RID: 300 RVA: 0x00004DEB File Offset: 0x00002FEB
		public int EndOffset
		{
			get
			{
				return this.Offset + this.Size;
			}
		}

		// Token: 0x1700002A RID: 42
		// (get) Token: 0x0600012D RID: 301 RVA: 0x00004DFA File Offset: 0x00002FFA
		public int Remaining
		{
			get
			{
				return this.Buffer.Length - this.Offset - this.Size;
			}
		}

		// Token: 0x0600012E RID: 302 RVA: 0x00004E14 File Offset: 0x00003014
		public BufferOffsetSize(byte[] buffer, int offset, int size)
		{
			if (buffer == null)
			{
				throw new ArgumentNullException("buffer");
			}
			if (offset < 0)
			{
				throw new ArgumentOutOfRangeException("offset");
			}
			if (size < 0 || offset + size > buffer.Length)
			{
				throw new ArgumentOutOfRangeException("size");
			}
			this.Buffer = buffer;
			this.Offset = offset;
			this.Size = size;
			this.Complete = false;
		}

		// Token: 0x0600012F RID: 303 RVA: 0x00004E77 File Offset: 0x00003077
		public override string ToString()
		{
			return string.Format("[BufferOffsetSize: {0} {1}]", this.Offset, this.Size);
		}

		// Token: 0x04000150 RID: 336
		public byte[] Buffer;

		// Token: 0x04000151 RID: 337
		public int Offset;

		// Token: 0x04000152 RID: 338
		public int Size;

		// Token: 0x04000153 RID: 339
		public int TotalBytes;

		// Token: 0x04000154 RID: 340
		public bool Complete;
	}
}
