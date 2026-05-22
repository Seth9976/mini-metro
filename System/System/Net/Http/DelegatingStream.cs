using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;

namespace System.Net.Http
{
	// Token: 0x020005EC RID: 1516
	internal abstract class DelegatingStream : Stream
	{
		// Token: 0x170008F7 RID: 2295
		// (get) Token: 0x06002870 RID: 10352 RVA: 0x0009FDA5 File Offset: 0x0009DFA5
		public override bool CanRead
		{
			get
			{
				return this._innerStream.CanRead;
			}
		}

		// Token: 0x170008F8 RID: 2296
		// (get) Token: 0x06002871 RID: 10353 RVA: 0x0009FDB2 File Offset: 0x0009DFB2
		public override bool CanSeek
		{
			get
			{
				return this._innerStream.CanSeek;
			}
		}

		// Token: 0x170008F9 RID: 2297
		// (get) Token: 0x06002872 RID: 10354 RVA: 0x0009FDBF File Offset: 0x0009DFBF
		public override bool CanWrite
		{
			get
			{
				return this._innerStream.CanWrite;
			}
		}

		// Token: 0x170008FA RID: 2298
		// (get) Token: 0x06002873 RID: 10355 RVA: 0x0009FDCC File Offset: 0x0009DFCC
		public override long Length
		{
			get
			{
				return this._innerStream.Length;
			}
		}

		// Token: 0x170008FB RID: 2299
		// (get) Token: 0x06002874 RID: 10356 RVA: 0x0009FDD9 File Offset: 0x0009DFD9
		// (set) Token: 0x06002875 RID: 10357 RVA: 0x0009FDE6 File Offset: 0x0009DFE6
		public override long Position
		{
			get
			{
				return this._innerStream.Position;
			}
			set
			{
				this._innerStream.Position = value;
			}
		}

		// Token: 0x170008FC RID: 2300
		// (get) Token: 0x06002876 RID: 10358 RVA: 0x0009FDF4 File Offset: 0x0009DFF4
		// (set) Token: 0x06002877 RID: 10359 RVA: 0x0009FE01 File Offset: 0x0009E001
		public override int ReadTimeout
		{
			get
			{
				return this._innerStream.ReadTimeout;
			}
			set
			{
				this._innerStream.ReadTimeout = value;
			}
		}

		// Token: 0x170008FD RID: 2301
		// (get) Token: 0x06002878 RID: 10360 RVA: 0x0009FE0F File Offset: 0x0009E00F
		public override bool CanTimeout
		{
			get
			{
				return this._innerStream.CanTimeout;
			}
		}

		// Token: 0x170008FE RID: 2302
		// (get) Token: 0x06002879 RID: 10361 RVA: 0x0009FE1C File Offset: 0x0009E01C
		// (set) Token: 0x0600287A RID: 10362 RVA: 0x0009FE29 File Offset: 0x0009E029
		public override int WriteTimeout
		{
			get
			{
				return this._innerStream.WriteTimeout;
			}
			set
			{
				this._innerStream.WriteTimeout = value;
			}
		}

		// Token: 0x0600287B RID: 10363 RVA: 0x0009FE37 File Offset: 0x0009E037
		protected DelegatingStream(Stream innerStream)
		{
			this._innerStream = innerStream;
		}

		// Token: 0x0600287C RID: 10364 RVA: 0x0009FE46 File Offset: 0x0009E046
		protected override void Dispose(bool disposing)
		{
			if (disposing)
			{
				this._innerStream.Dispose();
			}
			base.Dispose(disposing);
		}

		// Token: 0x0600287D RID: 10365 RVA: 0x0009FE5D File Offset: 0x0009E05D
		public override long Seek(long offset, SeekOrigin origin)
		{
			return this._innerStream.Seek(offset, origin);
		}

		// Token: 0x0600287E RID: 10366 RVA: 0x0009FE6C File Offset: 0x0009E06C
		public override int Read(byte[] buffer, int offset, int count)
		{
			return this._innerStream.Read(buffer, offset, count);
		}

		// Token: 0x0600287F RID: 10367 RVA: 0x0009FE7C File Offset: 0x0009E07C
		public override int Read(Span<byte> buffer)
		{
			return this._innerStream.Read(buffer);
		}

		// Token: 0x06002880 RID: 10368 RVA: 0x0009FE8A File Offset: 0x0009E08A
		public override int ReadByte()
		{
			return this._innerStream.ReadByte();
		}

		// Token: 0x06002881 RID: 10369 RVA: 0x0009FE97 File Offset: 0x0009E097
		public override Task<int> ReadAsync(byte[] buffer, int offset, int count, CancellationToken cancellationToken)
		{
			return this._innerStream.ReadAsync(buffer, offset, count, cancellationToken);
		}

		// Token: 0x06002882 RID: 10370 RVA: 0x0009FEA9 File Offset: 0x0009E0A9
		public override ValueTask<int> ReadAsync(Memory<byte> buffer, CancellationToken cancellationToken = default(CancellationToken))
		{
			return this._innerStream.ReadAsync(buffer, cancellationToken);
		}

		// Token: 0x06002883 RID: 10371 RVA: 0x0009FEB8 File Offset: 0x0009E0B8
		public override IAsyncResult BeginRead(byte[] buffer, int offset, int count, AsyncCallback callback, object state)
		{
			return this._innerStream.BeginRead(buffer, offset, count, callback, state);
		}

		// Token: 0x06002884 RID: 10372 RVA: 0x0009FECC File Offset: 0x0009E0CC
		public override int EndRead(IAsyncResult asyncResult)
		{
			return this._innerStream.EndRead(asyncResult);
		}

		// Token: 0x06002885 RID: 10373 RVA: 0x0009FEDA File Offset: 0x0009E0DA
		public override void Flush()
		{
			this._innerStream.Flush();
		}

		// Token: 0x06002886 RID: 10374 RVA: 0x0009FEE7 File Offset: 0x0009E0E7
		public override Task FlushAsync(CancellationToken cancellationToken)
		{
			return this._innerStream.FlushAsync(cancellationToken);
		}

		// Token: 0x06002887 RID: 10375 RVA: 0x0009FEF5 File Offset: 0x0009E0F5
		public override void SetLength(long value)
		{
			this._innerStream.SetLength(value);
		}

		// Token: 0x06002888 RID: 10376 RVA: 0x0009FF03 File Offset: 0x0009E103
		public override void Write(byte[] buffer, int offset, int count)
		{
			this._innerStream.Write(buffer, offset, count);
		}

		// Token: 0x06002889 RID: 10377 RVA: 0x0009FF13 File Offset: 0x0009E113
		public override void Write(ReadOnlySpan<byte> buffer)
		{
			this._innerStream.Write(buffer);
		}

		// Token: 0x0600288A RID: 10378 RVA: 0x0009FF21 File Offset: 0x0009E121
		public override void WriteByte(byte value)
		{
			this._innerStream.WriteByte(value);
		}

		// Token: 0x0600288B RID: 10379 RVA: 0x0009FF2F File Offset: 0x0009E12F
		public override Task WriteAsync(byte[] buffer, int offset, int count, CancellationToken cancellationToken)
		{
			return this._innerStream.WriteAsync(buffer, offset, count, cancellationToken);
		}

		// Token: 0x0600288C RID: 10380 RVA: 0x0009FF41 File Offset: 0x0009E141
		public override ValueTask WriteAsync(ReadOnlyMemory<byte> buffer, CancellationToken cancellationToken = default(CancellationToken))
		{
			return this._innerStream.WriteAsync(buffer, cancellationToken);
		}

		// Token: 0x0600288D RID: 10381 RVA: 0x0009FF50 File Offset: 0x0009E150
		public override IAsyncResult BeginWrite(byte[] buffer, int offset, int count, AsyncCallback callback, object state)
		{
			return this._innerStream.BeginWrite(buffer, offset, count, callback, state);
		}

		// Token: 0x0600288E RID: 10382 RVA: 0x0009FF64 File Offset: 0x0009E164
		public override void EndWrite(IAsyncResult asyncResult)
		{
			this._innerStream.EndWrite(asyncResult);
		}

		// Token: 0x04001AD8 RID: 6872
		private readonly Stream _innerStream;
	}
}
