using System;
using System.IO;
using System.Net.Sockets;
using System.Threading;
using System.Threading.Tasks;

namespace System.Net
{
	// Token: 0x020003FA RID: 1018
	internal class DelegatedStream : Stream
	{
		// Token: 0x06001A2C RID: 6700 RVA: 0x00069A75 File Offset: 0x00067C75
		protected DelegatedStream(Stream stream)
		{
			if (stream == null)
			{
				throw new ArgumentNullException("stream");
			}
			this._stream = stream;
			this._netStream = stream as NetworkStream;
		}

		// Token: 0x17000571 RID: 1393
		// (get) Token: 0x06001A2D RID: 6701 RVA: 0x00069A9E File Offset: 0x00067C9E
		protected Stream BaseStream
		{
			get
			{
				return this._stream;
			}
		}

		// Token: 0x17000572 RID: 1394
		// (get) Token: 0x06001A2E RID: 6702 RVA: 0x00069AA6 File Offset: 0x00067CA6
		public override bool CanRead
		{
			get
			{
				return this._stream.CanRead;
			}
		}

		// Token: 0x17000573 RID: 1395
		// (get) Token: 0x06001A2F RID: 6703 RVA: 0x00069AB3 File Offset: 0x00067CB3
		public override bool CanSeek
		{
			get
			{
				return this._stream.CanSeek;
			}
		}

		// Token: 0x17000574 RID: 1396
		// (get) Token: 0x06001A30 RID: 6704 RVA: 0x00069AC0 File Offset: 0x00067CC0
		public override bool CanWrite
		{
			get
			{
				return this._stream.CanWrite;
			}
		}

		// Token: 0x17000575 RID: 1397
		// (get) Token: 0x06001A31 RID: 6705 RVA: 0x00069ACD File Offset: 0x00067CCD
		public override long Length
		{
			get
			{
				if (!this.CanSeek)
				{
					throw new NotSupportedException("Seeking is not supported on this stream.");
				}
				return this._stream.Length;
			}
		}

		// Token: 0x17000576 RID: 1398
		// (get) Token: 0x06001A32 RID: 6706 RVA: 0x00069AED File Offset: 0x00067CED
		// (set) Token: 0x06001A33 RID: 6707 RVA: 0x00069B0D File Offset: 0x00067D0D
		public override long Position
		{
			get
			{
				if (!this.CanSeek)
				{
					throw new NotSupportedException("Seeking is not supported on this stream.");
				}
				return this._stream.Position;
			}
			set
			{
				if (!this.CanSeek)
				{
					throw new NotSupportedException("Seeking is not supported on this stream.");
				}
				this._stream.Position = value;
			}
		}

		// Token: 0x06001A34 RID: 6708 RVA: 0x00069B30 File Offset: 0x00067D30
		public override IAsyncResult BeginRead(byte[] buffer, int offset, int count, AsyncCallback callback, object state)
		{
			if (!this.CanRead)
			{
				throw new NotSupportedException("Reading is not supported on this stream.");
			}
			IAsyncResult asyncResult;
			if (this._netStream != null)
			{
				asyncResult = this._netStream.BeginRead(buffer, offset, count, callback, state);
			}
			else
			{
				asyncResult = this._stream.BeginRead(buffer, offset, count, callback, state);
			}
			return asyncResult;
		}

		// Token: 0x06001A35 RID: 6709 RVA: 0x00069B84 File Offset: 0x00067D84
		public override IAsyncResult BeginWrite(byte[] buffer, int offset, int count, AsyncCallback callback, object state)
		{
			if (!this.CanWrite)
			{
				throw new NotSupportedException("Writing is not supported on this stream.");
			}
			IAsyncResult asyncResult;
			if (this._netStream != null)
			{
				asyncResult = this._netStream.BeginWrite(buffer, offset, count, callback, state);
			}
			else
			{
				asyncResult = this._stream.BeginWrite(buffer, offset, count, callback, state);
			}
			return asyncResult;
		}

		// Token: 0x06001A36 RID: 6710 RVA: 0x00069BD7 File Offset: 0x00067DD7
		public override void Close()
		{
			this._stream.Close();
		}

		// Token: 0x06001A37 RID: 6711 RVA: 0x00069BE4 File Offset: 0x00067DE4
		public override int EndRead(IAsyncResult asyncResult)
		{
			if (!this.CanRead)
			{
				throw new NotSupportedException("Reading is not supported on this stream.");
			}
			return this._stream.EndRead(asyncResult);
		}

		// Token: 0x06001A38 RID: 6712 RVA: 0x00069C05 File Offset: 0x00067E05
		public override void EndWrite(IAsyncResult asyncResult)
		{
			if (!this.CanWrite)
			{
				throw new NotSupportedException("Writing is not supported on this stream.");
			}
			this._stream.EndWrite(asyncResult);
		}

		// Token: 0x06001A39 RID: 6713 RVA: 0x00069C26 File Offset: 0x00067E26
		public override void Flush()
		{
			this._stream.Flush();
		}

		// Token: 0x06001A3A RID: 6714 RVA: 0x00069C33 File Offset: 0x00067E33
		public override Task FlushAsync(CancellationToken cancellationToken)
		{
			return this._stream.FlushAsync(cancellationToken);
		}

		// Token: 0x06001A3B RID: 6715 RVA: 0x00069C41 File Offset: 0x00067E41
		public override int Read(byte[] buffer, int offset, int count)
		{
			if (!this.CanRead)
			{
				throw new NotSupportedException("Reading is not supported on this stream.");
			}
			return this._stream.Read(buffer, offset, count);
		}

		// Token: 0x06001A3C RID: 6716 RVA: 0x00069C64 File Offset: 0x00067E64
		public override Task<int> ReadAsync(byte[] buffer, int offset, int count, CancellationToken cancellationToken)
		{
			if (!this.CanRead)
			{
				throw new NotSupportedException("Reading is not supported on this stream.");
			}
			return this._stream.ReadAsync(buffer, offset, count, cancellationToken);
		}

		// Token: 0x06001A3D RID: 6717 RVA: 0x00069C89 File Offset: 0x00067E89
		public override long Seek(long offset, SeekOrigin origin)
		{
			if (!this.CanSeek)
			{
				throw new NotSupportedException("Seeking is not supported on this stream.");
			}
			return this._stream.Seek(offset, origin);
		}

		// Token: 0x06001A3E RID: 6718 RVA: 0x00069CAB File Offset: 0x00067EAB
		public override void SetLength(long value)
		{
			if (!this.CanSeek)
			{
				throw new NotSupportedException("Seeking is not supported on this stream.");
			}
			this._stream.SetLength(value);
		}

		// Token: 0x06001A3F RID: 6719 RVA: 0x00069CCC File Offset: 0x00067ECC
		public override void Write(byte[] buffer, int offset, int count)
		{
			if (!this.CanWrite)
			{
				throw new NotSupportedException("Writing is not supported on this stream.");
			}
			this._stream.Write(buffer, offset, count);
		}

		// Token: 0x06001A40 RID: 6720 RVA: 0x00069CEF File Offset: 0x00067EEF
		public override Task WriteAsync(byte[] buffer, int offset, int count, CancellationToken cancellationToken)
		{
			if (!this.CanWrite)
			{
				throw new NotSupportedException("Writing is not supported on this stream.");
			}
			return this._stream.WriteAsync(buffer, offset, count, cancellationToken);
		}

		// Token: 0x04000F2D RID: 3885
		private readonly Stream _stream;

		// Token: 0x04000F2E RID: 3886
		private readonly NetworkStream _netStream;
	}
}
