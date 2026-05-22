using System;
using System.Threading;
using System.Threading.Tasks;

namespace System.IO
{
	// Token: 0x02000391 RID: 913
	internal sealed class ChunkedMemoryStream : Stream
	{
		// Token: 0x060017AA RID: 6058 RVA: 0x0005FBC3 File Offset: 0x0005DDC3
		internal ChunkedMemoryStream()
		{
		}

		// Token: 0x060017AB RID: 6059 RVA: 0x0005FBCC File Offset: 0x0005DDCC
		public byte[] ToArray()
		{
			byte[] array = new byte[this._totalLength];
			int num = 0;
			for (ChunkedMemoryStream.MemoryChunk memoryChunk = this._headChunk; memoryChunk != null; memoryChunk = memoryChunk._next)
			{
				Buffer.BlockCopy(memoryChunk._buffer, 0, array, num, memoryChunk._freeOffset);
				num += memoryChunk._freeOffset;
			}
			return array;
		}

		// Token: 0x060017AC RID: 6060 RVA: 0x0005FC18 File Offset: 0x0005DE18
		public override void Write(byte[] buffer, int offset, int count)
		{
			while (count > 0)
			{
				if (this._currentChunk != null)
				{
					int num = this._currentChunk._buffer.Length - this._currentChunk._freeOffset;
					if (num > 0)
					{
						int num2 = Math.Min(num, count);
						Buffer.BlockCopy(buffer, offset, this._currentChunk._buffer, this._currentChunk._freeOffset, num2);
						count -= num2;
						offset += num2;
						this._totalLength += num2;
						this._currentChunk._freeOffset += num2;
						continue;
					}
				}
				this.AppendChunk((long)count);
			}
		}

		// Token: 0x060017AD RID: 6061 RVA: 0x0005FCB2 File Offset: 0x0005DEB2
		public override Task WriteAsync(byte[] buffer, int offset, int count, CancellationToken cancellationToken)
		{
			if (cancellationToken.IsCancellationRequested)
			{
				return Task.FromCanceled(cancellationToken);
			}
			this.Write(buffer, offset, count);
			return Task.CompletedTask;
		}

		// Token: 0x060017AE RID: 6062 RVA: 0x0005FCD4 File Offset: 0x0005DED4
		private void AppendChunk(long count)
		{
			int num = ((this._currentChunk != null) ? (this._currentChunk._buffer.Length * 2) : 1024);
			if (count > (long)num)
			{
				num = (int)Math.Min(count, 1048576L);
			}
			ChunkedMemoryStream.MemoryChunk memoryChunk = new ChunkedMemoryStream.MemoryChunk(num);
			if (this._currentChunk == null)
			{
				this._headChunk = (this._currentChunk = memoryChunk);
				return;
			}
			this._currentChunk._next = memoryChunk;
			this._currentChunk = memoryChunk;
		}

		// Token: 0x17000529 RID: 1321
		// (get) Token: 0x060017AF RID: 6063 RVA: 0x0000297A File Offset: 0x00000B7A
		public override bool CanRead
		{
			get
			{
				return false;
			}
		}

		// Token: 0x1700052A RID: 1322
		// (get) Token: 0x060017B0 RID: 6064 RVA: 0x0000297A File Offset: 0x00000B7A
		public override bool CanSeek
		{
			get
			{
				return false;
			}
		}

		// Token: 0x1700052B RID: 1323
		// (get) Token: 0x060017B1 RID: 6065 RVA: 0x00003C98 File Offset: 0x00001E98
		public override bool CanWrite
		{
			get
			{
				return true;
			}
		}

		// Token: 0x1700052C RID: 1324
		// (get) Token: 0x060017B2 RID: 6066 RVA: 0x0005FD46 File Offset: 0x0005DF46
		public override long Length
		{
			get
			{
				return (long)this._totalLength;
			}
		}

		// Token: 0x060017B3 RID: 6067 RVA: 0x0000306C File Offset: 0x0000126C
		public override void Flush()
		{
		}

		// Token: 0x060017B4 RID: 6068 RVA: 0x0005FD4F File Offset: 0x0005DF4F
		public override Task FlushAsync(CancellationToken cancellationToken)
		{
			return Task.CompletedTask;
		}

		// Token: 0x1700052D RID: 1325
		// (get) Token: 0x060017B5 RID: 6069 RVA: 0x000031FE File Offset: 0x000013FE
		// (set) Token: 0x060017B6 RID: 6070 RVA: 0x000031FE File Offset: 0x000013FE
		public override long Position
		{
			get
			{
				throw new NotSupportedException();
			}
			set
			{
				throw new NotSupportedException();
			}
		}

		// Token: 0x060017B7 RID: 6071 RVA: 0x000031FE File Offset: 0x000013FE
		public override int Read(byte[] buffer, int offset, int count)
		{
			throw new NotSupportedException();
		}

		// Token: 0x060017B8 RID: 6072 RVA: 0x000031FE File Offset: 0x000013FE
		public override long Seek(long offset, SeekOrigin origin)
		{
			throw new NotSupportedException();
		}

		// Token: 0x060017B9 RID: 6073 RVA: 0x0005FD56 File Offset: 0x0005DF56
		public override void SetLength(long value)
		{
			if (this._currentChunk != null)
			{
				throw new NotSupportedException();
			}
			this.AppendChunk(value);
		}

		// Token: 0x04000D1E RID: 3358
		private ChunkedMemoryStream.MemoryChunk _headChunk;

		// Token: 0x04000D1F RID: 3359
		private ChunkedMemoryStream.MemoryChunk _currentChunk;

		// Token: 0x04000D20 RID: 3360
		private int _totalLength;

		// Token: 0x02000392 RID: 914
		private sealed class MemoryChunk
		{
			// Token: 0x060017BA RID: 6074 RVA: 0x0005FD6D File Offset: 0x0005DF6D
			internal MemoryChunk(int bufferSize)
			{
				this._buffer = new byte[bufferSize];
			}

			// Token: 0x04000D21 RID: 3361
			internal readonly byte[] _buffer;

			// Token: 0x04000D22 RID: 3362
			internal int _freeOffset;

			// Token: 0x04000D23 RID: 3363
			internal ChunkedMemoryStream.MemoryChunk _next;
		}
	}
}
