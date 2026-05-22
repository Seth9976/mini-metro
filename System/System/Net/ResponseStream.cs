using System;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;

namespace System.Net
{
	// Token: 0x02000530 RID: 1328
	internal class ResponseStream : Stream
	{
		// Token: 0x060023A2 RID: 9122 RVA: 0x0008E73F File Offset: 0x0008C93F
		internal ResponseStream(Stream stream, HttpListenerResponse response, bool ignore_errors)
		{
			this.response = response;
			this.ignore_errors = ignore_errors;
			this.stream = stream;
		}

		// Token: 0x170007AF RID: 1967
		// (get) Token: 0x060023A3 RID: 9123 RVA: 0x0000297A File Offset: 0x00000B7A
		public override bool CanRead
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170007B0 RID: 1968
		// (get) Token: 0x060023A4 RID: 9124 RVA: 0x0000297A File Offset: 0x00000B7A
		public override bool CanSeek
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170007B1 RID: 1969
		// (get) Token: 0x060023A5 RID: 9125 RVA: 0x00003C98 File Offset: 0x00001E98
		public override bool CanWrite
		{
			get
			{
				return true;
			}
		}

		// Token: 0x170007B2 RID: 1970
		// (get) Token: 0x060023A6 RID: 9126 RVA: 0x000031FE File Offset: 0x000013FE
		public override long Length
		{
			get
			{
				throw new NotSupportedException();
			}
		}

		// Token: 0x170007B3 RID: 1971
		// (get) Token: 0x060023A7 RID: 9127 RVA: 0x000031FE File Offset: 0x000013FE
		// (set) Token: 0x060023A8 RID: 9128 RVA: 0x000031FE File Offset: 0x000013FE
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

		// Token: 0x060023A9 RID: 9129 RVA: 0x0008E75C File Offset: 0x0008C95C
		public override void Close()
		{
			if (!this.disposed)
			{
				this.disposed = true;
				MemoryStream headers = this.GetHeaders(true);
				bool sendChunked = this.response.SendChunked;
				if (this.stream.CanWrite)
				{
					try
					{
						if (headers != null)
						{
							long position = headers.Position;
							if (sendChunked && !this.trailer_sent)
							{
								byte[] array = ResponseStream.GetChunkSizeBytes(0, true);
								headers.Position = headers.Length;
								headers.Write(array, 0, array.Length);
							}
							this.InternalWrite(headers.GetBuffer(), (int)position, (int)(headers.Length - position));
							this.trailer_sent = true;
						}
						else if (sendChunked && !this.trailer_sent)
						{
							byte[] array = ResponseStream.GetChunkSizeBytes(0, true);
							this.InternalWrite(array, 0, array.Length);
							this.trailer_sent = true;
						}
					}
					catch (IOException)
					{
					}
				}
				this.response.Close();
			}
		}

		// Token: 0x060023AA RID: 9130 RVA: 0x0008E838 File Offset: 0x0008CA38
		private MemoryStream GetHeaders(bool closing)
		{
			object headers_lock = this.response.headers_lock;
			MemoryStream memoryStream;
			lock (headers_lock)
			{
				if (this.response.HeadersSent)
				{
					memoryStream = null;
				}
				else
				{
					MemoryStream memoryStream2 = new MemoryStream();
					this.response.SendHeaders(closing, memoryStream2);
					memoryStream = memoryStream2;
				}
			}
			return memoryStream;
		}

		// Token: 0x060023AB RID: 9131 RVA: 0x0000306C File Offset: 0x0000126C
		public override void Flush()
		{
		}

		// Token: 0x060023AC RID: 9132 RVA: 0x0008E8A0 File Offset: 0x0008CAA0
		private static byte[] GetChunkSizeBytes(int size, bool final)
		{
			string text = string.Format("{0:x}\r\n{1}", size, final ? "\r\n" : "");
			return Encoding.ASCII.GetBytes(text);
		}

		// Token: 0x060023AD RID: 9133 RVA: 0x0008E8D8 File Offset: 0x0008CAD8
		internal void InternalWrite(byte[] buffer, int offset, int count)
		{
			if (this.ignore_errors)
			{
				try
				{
					this.stream.Write(buffer, offset, count);
					return;
				}
				catch
				{
					return;
				}
			}
			this.stream.Write(buffer, offset, count);
		}

		// Token: 0x060023AE RID: 9134 RVA: 0x0008E920 File Offset: 0x0008CB20
		public override void Write(byte[] buffer, int offset, int count)
		{
			if (this.disposed)
			{
				throw new ObjectDisposedException(base.GetType().ToString());
			}
			if (count == 0)
			{
				return;
			}
			MemoryStream headers = this.GetHeaders(false);
			bool sendChunked = this.response.SendChunked;
			if (headers != null)
			{
				long position = headers.Position;
				headers.Position = headers.Length;
				if (sendChunked)
				{
					byte[] array = ResponseStream.GetChunkSizeBytes(count, false);
					headers.Write(array, 0, array.Length);
				}
				int num = Math.Min(count, 16384 - (int)headers.Position + (int)position);
				headers.Write(buffer, offset, num);
				count -= num;
				offset += num;
				this.InternalWrite(headers.GetBuffer(), (int)position, (int)(headers.Length - position));
				headers.SetLength(0L);
				headers.Capacity = 0;
			}
			else if (sendChunked)
			{
				byte[] array = ResponseStream.GetChunkSizeBytes(count, false);
				this.InternalWrite(array, 0, array.Length);
			}
			if (count > 0)
			{
				this.InternalWrite(buffer, offset, count);
			}
			if (sendChunked)
			{
				this.InternalWrite(ResponseStream.crlf, 0, 2);
			}
		}

		// Token: 0x060023AF RID: 9135 RVA: 0x0008EA18 File Offset: 0x0008CC18
		public override IAsyncResult BeginWrite(byte[] buffer, int offset, int count, AsyncCallback cback, object state)
		{
			if (this.disposed)
			{
				throw new ObjectDisposedException(base.GetType().ToString());
			}
			MemoryStream headers = this.GetHeaders(false);
			bool sendChunked = this.response.SendChunked;
			if (headers != null)
			{
				long position = headers.Position;
				headers.Position = headers.Length;
				if (sendChunked)
				{
					byte[] array = ResponseStream.GetChunkSizeBytes(count, false);
					headers.Write(array, 0, array.Length);
				}
				headers.Write(buffer, offset, count);
				buffer = headers.GetBuffer();
				offset = (int)position;
				count = (int)(headers.Position - position);
			}
			else if (sendChunked)
			{
				byte[] array = ResponseStream.GetChunkSizeBytes(count, false);
				this.InternalWrite(array, 0, array.Length);
			}
			return this.stream.BeginWrite(buffer, offset, count, cback, state);
		}

		// Token: 0x060023B0 RID: 9136 RVA: 0x0008EACC File Offset: 0x0008CCCC
		public override void EndWrite(IAsyncResult ares)
		{
			if (this.disposed)
			{
				throw new ObjectDisposedException(base.GetType().ToString());
			}
			if (this.ignore_errors)
			{
				try
				{
					this.stream.EndWrite(ares);
					if (this.response.SendChunked)
					{
						this.stream.Write(ResponseStream.crlf, 0, 2);
					}
					return;
				}
				catch
				{
					return;
				}
			}
			this.stream.EndWrite(ares);
			if (this.response.SendChunked)
			{
				this.stream.Write(ResponseStream.crlf, 0, 2);
			}
		}

		// Token: 0x060023B1 RID: 9137 RVA: 0x000031FE File Offset: 0x000013FE
		public override int Read([In] [Out] byte[] buffer, int offset, int count)
		{
			throw new NotSupportedException();
		}

		// Token: 0x060023B2 RID: 9138 RVA: 0x000031FE File Offset: 0x000013FE
		public override IAsyncResult BeginRead(byte[] buffer, int offset, int count, AsyncCallback cback, object state)
		{
			throw new NotSupportedException();
		}

		// Token: 0x060023B3 RID: 9139 RVA: 0x000031FE File Offset: 0x000013FE
		public override int EndRead(IAsyncResult ares)
		{
			throw new NotSupportedException();
		}

		// Token: 0x060023B4 RID: 9140 RVA: 0x000031FE File Offset: 0x000013FE
		public override long Seek(long offset, SeekOrigin origin)
		{
			throw new NotSupportedException();
		}

		// Token: 0x060023B5 RID: 9141 RVA: 0x000031FE File Offset: 0x000013FE
		public override void SetLength(long value)
		{
			throw new NotSupportedException();
		}

		// Token: 0x04001674 RID: 5748
		private HttpListenerResponse response;

		// Token: 0x04001675 RID: 5749
		private bool ignore_errors;

		// Token: 0x04001676 RID: 5750
		private bool disposed;

		// Token: 0x04001677 RID: 5751
		private bool trailer_sent;

		// Token: 0x04001678 RID: 5752
		private Stream stream;

		// Token: 0x04001679 RID: 5753
		private static byte[] crlf = new byte[] { 13, 10 };
	}
}
