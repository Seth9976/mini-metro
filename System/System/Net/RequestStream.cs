using System;
using System.IO;
using System.Runtime.InteropServices;

namespace System.Net
{
	// Token: 0x0200052F RID: 1327
	internal class RequestStream : Stream
	{
		// Token: 0x0600238F RID: 9103 RVA: 0x0008E433 File Offset: 0x0008C633
		internal RequestStream(Stream stream, byte[] buffer, int offset, int length)
			: this(stream, buffer, offset, length, -1L)
		{
		}

		// Token: 0x06002390 RID: 9104 RVA: 0x0008E442 File Offset: 0x0008C642
		internal RequestStream(Stream stream, byte[] buffer, int offset, int length, long contentlength)
		{
			this.stream = stream;
			this.buffer = buffer;
			this.offset = offset;
			this.length = length;
			this.remaining_body = contentlength;
		}

		// Token: 0x170007AA RID: 1962
		// (get) Token: 0x06002391 RID: 9105 RVA: 0x00003C98 File Offset: 0x00001E98
		public override bool CanRead
		{
			get
			{
				return true;
			}
		}

		// Token: 0x170007AB RID: 1963
		// (get) Token: 0x06002392 RID: 9106 RVA: 0x0000297A File Offset: 0x00000B7A
		public override bool CanSeek
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170007AC RID: 1964
		// (get) Token: 0x06002393 RID: 9107 RVA: 0x0000297A File Offset: 0x00000B7A
		public override bool CanWrite
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170007AD RID: 1965
		// (get) Token: 0x06002394 RID: 9108 RVA: 0x000031FE File Offset: 0x000013FE
		public override long Length
		{
			get
			{
				throw new NotSupportedException();
			}
		}

		// Token: 0x170007AE RID: 1966
		// (get) Token: 0x06002395 RID: 9109 RVA: 0x000031FE File Offset: 0x000013FE
		// (set) Token: 0x06002396 RID: 9110 RVA: 0x000031FE File Offset: 0x000013FE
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

		// Token: 0x06002397 RID: 9111 RVA: 0x0008E46F File Offset: 0x0008C66F
		public override void Close()
		{
			this.disposed = true;
		}

		// Token: 0x06002398 RID: 9112 RVA: 0x0000306C File Offset: 0x0000126C
		public override void Flush()
		{
		}

		// Token: 0x06002399 RID: 9113 RVA: 0x0008E478 File Offset: 0x0008C678
		private int FillFromBuffer(byte[] buffer, int off, int count)
		{
			if (buffer == null)
			{
				throw new ArgumentNullException("buffer");
			}
			if (off < 0)
			{
				throw new ArgumentOutOfRangeException("offset", "< 0");
			}
			if (count < 0)
			{
				throw new ArgumentOutOfRangeException("count", "< 0");
			}
			int num = buffer.Length;
			if (off > num)
			{
				throw new ArgumentException("destination offset is beyond array size");
			}
			if (off > num - count)
			{
				throw new ArgumentException("Reading would overrun buffer");
			}
			if (this.remaining_body == 0L)
			{
				return -1;
			}
			if (this.length == 0)
			{
				return 0;
			}
			int num2 = Math.Min(this.length, count);
			if (this.remaining_body > 0L)
			{
				num2 = (int)Math.Min((long)num2, this.remaining_body);
			}
			if (this.offset > this.buffer.Length - num2)
			{
				num2 = Math.Min(num2, this.buffer.Length - this.offset);
			}
			if (num2 == 0)
			{
				return 0;
			}
			Buffer.BlockCopy(this.buffer, this.offset, buffer, off, num2);
			this.offset += num2;
			this.length -= num2;
			if (this.remaining_body > 0L)
			{
				this.remaining_body -= (long)num2;
			}
			return num2;
		}

		// Token: 0x0600239A RID: 9114 RVA: 0x0008E590 File Offset: 0x0008C790
		public override int Read([In] [Out] byte[] buffer, int offset, int count)
		{
			if (this.disposed)
			{
				throw new ObjectDisposedException(typeof(RequestStream).ToString());
			}
			int num = this.FillFromBuffer(buffer, offset, count);
			if (num == -1)
			{
				return 0;
			}
			if (num > 0)
			{
				return num;
			}
			num = this.stream.Read(buffer, offset, count);
			if (num > 0 && this.remaining_body > 0L)
			{
				this.remaining_body -= (long)num;
			}
			return num;
		}

		// Token: 0x0600239B RID: 9115 RVA: 0x0008E600 File Offset: 0x0008C800
		public override IAsyncResult BeginRead(byte[] buffer, int offset, int count, AsyncCallback cback, object state)
		{
			if (this.disposed)
			{
				throw new ObjectDisposedException(typeof(RequestStream).ToString());
			}
			int num = this.FillFromBuffer(buffer, offset, count);
			if (num > 0 || num == -1)
			{
				HttpStreamAsyncResult httpStreamAsyncResult = new HttpStreamAsyncResult();
				httpStreamAsyncResult.Buffer = buffer;
				httpStreamAsyncResult.Offset = offset;
				httpStreamAsyncResult.Count = count;
				httpStreamAsyncResult.Callback = cback;
				httpStreamAsyncResult.State = state;
				httpStreamAsyncResult.SynchRead = Math.Max(0, num);
				httpStreamAsyncResult.Complete();
				return httpStreamAsyncResult;
			}
			if (this.remaining_body >= 0L && (long)count > this.remaining_body)
			{
				count = (int)Math.Min(2147483647L, this.remaining_body);
			}
			return this.stream.BeginRead(buffer, offset, count, cback, state);
		}

		// Token: 0x0600239C RID: 9116 RVA: 0x0008E6B4 File Offset: 0x0008C8B4
		public override int EndRead(IAsyncResult ares)
		{
			if (this.disposed)
			{
				throw new ObjectDisposedException(typeof(RequestStream).ToString());
			}
			if (ares == null)
			{
				throw new ArgumentNullException("async_result");
			}
			if (ares is HttpStreamAsyncResult)
			{
				HttpStreamAsyncResult httpStreamAsyncResult = (HttpStreamAsyncResult)ares;
				if (!ares.IsCompleted)
				{
					ares.AsyncWaitHandle.WaitOne();
				}
				return httpStreamAsyncResult.SynchRead;
			}
			int num = this.stream.EndRead(ares);
			if (this.remaining_body > 0L && num > 0)
			{
				this.remaining_body -= (long)num;
			}
			return num;
		}

		// Token: 0x0600239D RID: 9117 RVA: 0x000031FE File Offset: 0x000013FE
		public override long Seek(long offset, SeekOrigin origin)
		{
			throw new NotSupportedException();
		}

		// Token: 0x0600239E RID: 9118 RVA: 0x000031FE File Offset: 0x000013FE
		public override void SetLength(long value)
		{
			throw new NotSupportedException();
		}

		// Token: 0x0600239F RID: 9119 RVA: 0x000031FE File Offset: 0x000013FE
		public override void Write(byte[] buffer, int offset, int count)
		{
			throw new NotSupportedException();
		}

		// Token: 0x060023A0 RID: 9120 RVA: 0x000031FE File Offset: 0x000013FE
		public override IAsyncResult BeginWrite(byte[] buffer, int offset, int count, AsyncCallback cback, object state)
		{
			throw new NotSupportedException();
		}

		// Token: 0x060023A1 RID: 9121 RVA: 0x000031FE File Offset: 0x000013FE
		public override void EndWrite(IAsyncResult async_result)
		{
			throw new NotSupportedException();
		}

		// Token: 0x0400166E RID: 5742
		private byte[] buffer;

		// Token: 0x0400166F RID: 5743
		private int offset;

		// Token: 0x04001670 RID: 5744
		private int length;

		// Token: 0x04001671 RID: 5745
		private long remaining_body;

		// Token: 0x04001672 RID: 5746
		private bool disposed;

		// Token: 0x04001673 RID: 5747
		private Stream stream;
	}
}
