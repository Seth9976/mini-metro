using System;
using System.IO;

namespace System.Security.Cryptography
{
	// Token: 0x02000396 RID: 918
	internal sealed class TailStream : Stream
	{
		// Token: 0x06001F4E RID: 8014 RVA: 0x0007ACDB File Offset: 0x00078EDB
		public TailStream(int bufferSize)
		{
			this._Buffer = new byte[bufferSize];
			this._BufferSize = bufferSize;
		}

		// Token: 0x06001F4F RID: 8015 RVA: 0x00076FE1 File Offset: 0x000751E1
		public void Clear()
		{
			this.Close();
		}

		// Token: 0x06001F50 RID: 8016 RVA: 0x0007ACF8 File Offset: 0x00078EF8
		protected override void Dispose(bool disposing)
		{
			try
			{
				if (disposing)
				{
					if (this._Buffer != null)
					{
						Array.Clear(this._Buffer, 0, this._Buffer.Length);
					}
					this._Buffer = null;
				}
			}
			finally
			{
				base.Dispose(disposing);
			}
		}

		// Token: 0x17000387 RID: 903
		// (get) Token: 0x06001F51 RID: 8017 RVA: 0x0007AD48 File Offset: 0x00078F48
		public byte[] Buffer
		{
			get
			{
				return (byte[])this._Buffer.Clone();
			}
		}

		// Token: 0x17000388 RID: 904
		// (get) Token: 0x06001F52 RID: 8018 RVA: 0x0000C9D0 File Offset: 0x0000ABD0
		public override bool CanRead
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000389 RID: 905
		// (get) Token: 0x06001F53 RID: 8019 RVA: 0x0000C9D0 File Offset: 0x0000ABD0
		public override bool CanSeek
		{
			get
			{
				return false;
			}
		}

		// Token: 0x1700038A RID: 906
		// (get) Token: 0x06001F54 RID: 8020 RVA: 0x0007AD5A File Offset: 0x00078F5A
		public override bool CanWrite
		{
			get
			{
				return this._Buffer != null;
			}
		}

		// Token: 0x1700038B RID: 907
		// (get) Token: 0x06001F55 RID: 8021 RVA: 0x0007AD65 File Offset: 0x00078F65
		public override long Length
		{
			get
			{
				throw new NotSupportedException(Environment.GetResourceString("Stream does not support seeking."));
			}
		}

		// Token: 0x1700038C RID: 908
		// (get) Token: 0x06001F56 RID: 8022 RVA: 0x0007AD65 File Offset: 0x00078F65
		// (set) Token: 0x06001F57 RID: 8023 RVA: 0x0007AD65 File Offset: 0x00078F65
		public override long Position
		{
			get
			{
				throw new NotSupportedException(Environment.GetResourceString("Stream does not support seeking."));
			}
			set
			{
				throw new NotSupportedException(Environment.GetResourceString("Stream does not support seeking."));
			}
		}

		// Token: 0x06001F58 RID: 8024 RVA: 0x00002BF5 File Offset: 0x00000DF5
		public override void Flush()
		{
		}

		// Token: 0x06001F59 RID: 8025 RVA: 0x0007AD65 File Offset: 0x00078F65
		public override long Seek(long offset, SeekOrigin origin)
		{
			throw new NotSupportedException(Environment.GetResourceString("Stream does not support seeking."));
		}

		// Token: 0x06001F5A RID: 8026 RVA: 0x0007AD65 File Offset: 0x00078F65
		public override void SetLength(long value)
		{
			throw new NotSupportedException(Environment.GetResourceString("Stream does not support seeking."));
		}

		// Token: 0x06001F5B RID: 8027 RVA: 0x0007AD76 File Offset: 0x00078F76
		public override int Read(byte[] buffer, int offset, int count)
		{
			throw new NotSupportedException(Environment.GetResourceString("Stream does not support reading."));
		}

		// Token: 0x06001F5C RID: 8028 RVA: 0x0007AD88 File Offset: 0x00078F88
		public override void Write(byte[] buffer, int offset, int count)
		{
			if (this._Buffer == null)
			{
				throw new ObjectDisposedException("TailStream");
			}
			if (count == 0)
			{
				return;
			}
			if (this._BufferFull)
			{
				if (count > this._BufferSize)
				{
					global::System.Buffer.InternalBlockCopy(buffer, offset + count - this._BufferSize, this._Buffer, 0, this._BufferSize);
					return;
				}
				global::System.Buffer.InternalBlockCopy(this._Buffer, this._BufferSize - count, this._Buffer, 0, this._BufferSize - count);
				global::System.Buffer.InternalBlockCopy(buffer, offset, this._Buffer, this._BufferSize - count, count);
				return;
			}
			else
			{
				if (count > this._BufferSize)
				{
					global::System.Buffer.InternalBlockCopy(buffer, offset + count - this._BufferSize, this._Buffer, 0, this._BufferSize);
					this._BufferFull = true;
					return;
				}
				if (count + this._BufferIndex >= this._BufferSize)
				{
					global::System.Buffer.InternalBlockCopy(this._Buffer, this._BufferIndex + count - this._BufferSize, this._Buffer, 0, this._BufferSize - count);
					global::System.Buffer.InternalBlockCopy(buffer, offset, this._Buffer, this._BufferIndex, count);
					this._BufferFull = true;
					return;
				}
				global::System.Buffer.InternalBlockCopy(buffer, offset, this._Buffer, this._BufferIndex, count);
				this._BufferIndex += count;
				return;
			}
		}

		// Token: 0x04000F66 RID: 3942
		private byte[] _Buffer;

		// Token: 0x04000F67 RID: 3943
		private int _BufferSize;

		// Token: 0x04000F68 RID: 3944
		private int _BufferIndex;

		// Token: 0x04000F69 RID: 3945
		private bool _BufferFull;
	}
}
