using System;
using System.IO;
using System.Threading;

namespace NVorbis
{
	// Token: 0x02000491 RID: 1169
	internal class BufferedReadStream : Stream
	{
		// Token: 0x06002E72 RID: 11890 RVA: 0x0010B0D2 File Offset: 0x001092D2
		public BufferedReadStream(Stream baseStream)
			: this(baseStream, 32768, 262144, false)
		{
		}

		// Token: 0x06002E73 RID: 11891 RVA: 0x0010B0E6 File Offset: 0x001092E6
		public BufferedReadStream(Stream baseStream, bool minimalRead)
			: this(baseStream, 32768, 262144, minimalRead)
		{
		}

		// Token: 0x06002E74 RID: 11892 RVA: 0x0010B0FA File Offset: 0x001092FA
		public BufferedReadStream(Stream baseStream, int initialSize, int maxSize)
			: this(baseStream, initialSize, maxSize, false)
		{
		}

		// Token: 0x06002E75 RID: 11893 RVA: 0x0010B108 File Offset: 0x00109308
		public BufferedReadStream(Stream baseStream, int initialSize, int maxBufferSize, bool minimalRead)
		{
			if (baseStream == null)
			{
				throw new ArgumentNullException("baseStream");
			}
			if (!baseStream.CanRead)
			{
				throw new ArgumentException("baseStream");
			}
			if (maxBufferSize < 1)
			{
				maxBufferSize = 1;
			}
			if (initialSize < 1)
			{
				initialSize = 1;
			}
			if (initialSize > maxBufferSize)
			{
				initialSize = maxBufferSize;
			}
			this._baseStream = baseStream;
			this._buffer = new StreamReadBuffer(baseStream, initialSize, maxBufferSize, minimalRead);
			this._buffer.MaxSize = maxBufferSize;
			this._buffer.MinimalRead = minimalRead;
		}

		// Token: 0x06002E76 RID: 11894 RVA: 0x0010B18C File Offset: 0x0010938C
		protected override void Dispose(bool disposing)
		{
			base.Dispose(disposing);
			if (disposing)
			{
				if (this._buffer != null)
				{
					this._buffer.Dispose();
					this._buffer = null;
				}
				if (this.CloseBaseStream)
				{
					this._baseStream.Close();
				}
			}
		}

		// Token: 0x06002E77 RID: 11895 RVA: 0x0010B1C8 File Offset: 0x001093C8
		public void TakeLock()
		{
			Monitor.Enter(this._localLock);
			int num = this._lockCount + 1;
			this._lockCount = num;
			if (num == 1)
			{
				this._owningThread = Thread.CurrentThread;
			}
		}

		// Token: 0x06002E78 RID: 11896 RVA: 0x0010B1FF File Offset: 0x001093FF
		private void CheckLock()
		{
			if (this._owningThread != Thread.CurrentThread)
			{
				throw new SynchronizationLockException();
			}
		}

		// Token: 0x06002E79 RID: 11897 RVA: 0x0010B214 File Offset: 0x00109414
		public void ReleaseLock()
		{
			this.CheckLock();
			int num = this._lockCount - 1;
			this._lockCount = num;
			if (num == 0)
			{
				this._owningThread = null;
			}
			Monitor.Exit(this._localLock);
		}

		// Token: 0x17000B55 RID: 2901
		// (get) Token: 0x06002E7A RID: 11898 RVA: 0x0010B24C File Offset: 0x0010944C
		// (set) Token: 0x06002E7B RID: 11899 RVA: 0x0010B254 File Offset: 0x00109454
		public bool CloseBaseStream { get; set; }

		// Token: 0x17000B56 RID: 2902
		// (get) Token: 0x06002E7C RID: 11900 RVA: 0x0010B25D File Offset: 0x0010945D
		// (set) Token: 0x06002E7D RID: 11901 RVA: 0x0010B26A File Offset: 0x0010946A
		public bool MinimalRead
		{
			get
			{
				return this._buffer.MinimalRead;
			}
			set
			{
				this._buffer.MinimalRead = value;
			}
		}

		// Token: 0x17000B57 RID: 2903
		// (get) Token: 0x06002E7E RID: 11902 RVA: 0x0010B278 File Offset: 0x00109478
		// (set) Token: 0x06002E7F RID: 11903 RVA: 0x0010B285 File Offset: 0x00109485
		public int MaxBufferSize
		{
			get
			{
				return this._buffer.MaxSize;
			}
			set
			{
				this.CheckLock();
				this._buffer.MaxSize = value;
			}
		}

		// Token: 0x17000B58 RID: 2904
		// (get) Token: 0x06002E80 RID: 11904 RVA: 0x0010B299 File Offset: 0x00109499
		public long BufferBaseOffset
		{
			get
			{
				return this._buffer.BaseOffset;
			}
		}

		// Token: 0x17000B59 RID: 2905
		// (get) Token: 0x06002E81 RID: 11905 RVA: 0x0010B2A6 File Offset: 0x001094A6
		public int BufferBytesFilled
		{
			get
			{
				return this._buffer.BytesFilled;
			}
		}

		// Token: 0x06002E82 RID: 11906 RVA: 0x0010B2B3 File Offset: 0x001094B3
		public void Discard(int bytes)
		{
			this.CheckLock();
			this._buffer.DiscardThrough(this._buffer.BaseOffset + (long)bytes);
		}

		// Token: 0x06002E83 RID: 11907 RVA: 0x0010B2D4 File Offset: 0x001094D4
		public void DiscardThrough(long offset)
		{
			this.CheckLock();
			this._buffer.DiscardThrough(offset);
		}

		// Token: 0x17000B5A RID: 2906
		// (get) Token: 0x06002E84 RID: 11908 RVA: 0x0000F230 File Offset: 0x0000D430
		public override bool CanRead
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17000B5B RID: 2907
		// (get) Token: 0x06002E85 RID: 11909 RVA: 0x0000F230 File Offset: 0x0000D430
		public override bool CanSeek
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17000B5C RID: 2908
		// (get) Token: 0x06002E86 RID: 11910 RVA: 0x00003D18 File Offset: 0x00001F18
		public override bool CanWrite
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06002E87 RID: 11911 RVA: 0x00004B87 File Offset: 0x00002D87
		public override void Flush()
		{
		}

		// Token: 0x17000B5D RID: 2909
		// (get) Token: 0x06002E88 RID: 11912 RVA: 0x0010B2E8 File Offset: 0x001094E8
		public override long Length
		{
			get
			{
				return this._baseStream.Length;
			}
		}

		// Token: 0x17000B5E RID: 2910
		// (get) Token: 0x06002E89 RID: 11913 RVA: 0x0010B2F5 File Offset: 0x001094F5
		// (set) Token: 0x06002E8A RID: 11914 RVA: 0x0010B2FD File Offset: 0x001094FD
		public override long Position
		{
			get
			{
				return this._readPosition;
			}
			set
			{
				this.Seek(value, SeekOrigin.Begin);
			}
		}

		// Token: 0x06002E8B RID: 11915 RVA: 0x0010B308 File Offset: 0x00109508
		public override int ReadByte()
		{
			this.CheckLock();
			int num = this._buffer.ReadByte(this.Position);
			if (num > -1)
			{
				this.Seek(1L, SeekOrigin.Current);
			}
			return num;
		}

		// Token: 0x06002E8C RID: 11916 RVA: 0x0010B330 File Offset: 0x00109530
		public override int Read(byte[] buffer, int offset, int count)
		{
			this.CheckLock();
			int num = this._buffer.Read(this.Position, buffer, offset, count);
			this.Seek((long)num, SeekOrigin.Current);
			return num;
		}

		// Token: 0x06002E8D RID: 11917 RVA: 0x0010B364 File Offset: 0x00109564
		public override long Seek(long offset, SeekOrigin origin)
		{
			this.CheckLock();
			switch (origin)
			{
			case SeekOrigin.Current:
				offset += this.Position;
				break;
			case SeekOrigin.End:
				offset += this._baseStream.Length;
				break;
			}
			if (!this._baseStream.CanSeek)
			{
				if (offset < this._buffer.BaseOffset)
				{
					throw new InvalidOperationException("Cannot seek to before the start of the buffer!");
				}
				if (offset >= this._buffer.BufferEndOffset)
				{
					throw new InvalidOperationException("Cannot seek to beyond the end of the buffer!  Discard some bytes.");
				}
			}
			return this._readPosition = offset;
		}

		// Token: 0x06002E8E RID: 11918 RVA: 0x0000EF47 File Offset: 0x0000D147
		public override void SetLength(long value)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06002E8F RID: 11919 RVA: 0x0000EF47 File Offset: 0x0000D147
		public override void Write(byte[] buffer, int offset, int count)
		{
			throw new NotSupportedException();
		}

		// Token: 0x04001ECC RID: 7884
		private const int DEFAULT_INITIAL_SIZE = 32768;

		// Token: 0x04001ECD RID: 7885
		private const int DEFAULT_MAX_SIZE = 262144;

		// Token: 0x04001ECE RID: 7886
		private Stream _baseStream;

		// Token: 0x04001ECF RID: 7887
		private StreamReadBuffer _buffer;

		// Token: 0x04001ED0 RID: 7888
		private long _readPosition;

		// Token: 0x04001ED1 RID: 7889
		private object _localLock = new object();

		// Token: 0x04001ED2 RID: 7890
		private Thread _owningThread;

		// Token: 0x04001ED3 RID: 7891
		private int _lockCount;
	}
}
