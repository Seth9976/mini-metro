using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;

namespace System.Net
{
	// Token: 0x0200054F RID: 1359
	internal abstract class WebReadStream : Stream
	{
		// Token: 0x17000818 RID: 2072
		// (get) Token: 0x060024FA RID: 9466 RVA: 0x00093B96 File Offset: 0x00091D96
		public WebOperation Operation { get; }

		// Token: 0x17000819 RID: 2073
		// (get) Token: 0x060024FB RID: 9467 RVA: 0x00093B9E File Offset: 0x00091D9E
		protected Stream InnerStream { get; }

		// Token: 0x1700081A RID: 2074
		// (get) Token: 0x060024FC RID: 9468 RVA: 0x00002882 File Offset: 0x00000A82
		internal string ME
		{
			get
			{
				return null;
			}
		}

		// Token: 0x060024FD RID: 9469 RVA: 0x00093BA6 File Offset: 0x00091DA6
		public WebReadStream(WebOperation operation, Stream innerStream)
		{
			this.Operation = operation;
			this.InnerStream = innerStream;
		}

		// Token: 0x1700081B RID: 2075
		// (get) Token: 0x060024FE RID: 9470 RVA: 0x000031FE File Offset: 0x000013FE
		public override long Length
		{
			get
			{
				throw new NotSupportedException();
			}
		}

		// Token: 0x1700081C RID: 2076
		// (get) Token: 0x060024FF RID: 9471 RVA: 0x000031FE File Offset: 0x000013FE
		// (set) Token: 0x06002500 RID: 9472 RVA: 0x000031FE File Offset: 0x000013FE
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

		// Token: 0x1700081D RID: 2077
		// (get) Token: 0x06002501 RID: 9473 RVA: 0x0000297A File Offset: 0x00000B7A
		public override bool CanSeek
		{
			get
			{
				return false;
			}
		}

		// Token: 0x1700081E RID: 2078
		// (get) Token: 0x06002502 RID: 9474 RVA: 0x00003C98 File Offset: 0x00001E98
		public override bool CanRead
		{
			get
			{
				return true;
			}
		}

		// Token: 0x1700081F RID: 2079
		// (get) Token: 0x06002503 RID: 9475 RVA: 0x0000297A File Offset: 0x00000B7A
		public override bool CanWrite
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06002504 RID: 9476 RVA: 0x000031FE File Offset: 0x000013FE
		public override void SetLength(long value)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06002505 RID: 9477 RVA: 0x000031FE File Offset: 0x000013FE
		public override long Seek(long offset, SeekOrigin origin)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06002506 RID: 9478 RVA: 0x000031FE File Offset: 0x000013FE
		public override void Write(byte[] buffer, int offset, int count)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06002507 RID: 9479 RVA: 0x000031FE File Offset: 0x000013FE
		public override void Flush()
		{
			throw new NotSupportedException();
		}

		// Token: 0x06002508 RID: 9480 RVA: 0x00093BBC File Offset: 0x00091DBC
		protected Exception GetException(Exception e)
		{
			e = HttpWebRequest.FlattenException(e);
			if (e is WebException)
			{
				return e;
			}
			if (this.Operation.Aborted || e is OperationCanceledException || e is ObjectDisposedException)
			{
				return HttpWebRequest.CreateRequestAbortedException();
			}
			return e;
		}

		// Token: 0x06002509 RID: 9481 RVA: 0x00093BF4 File Offset: 0x00091DF4
		public override int Read(byte[] buffer, int offset, int size)
		{
			if (!this.CanRead)
			{
				throw new NotSupportedException("The stream does not support reading.");
			}
			this.Operation.ThrowIfClosedOrDisposed();
			if (buffer == null)
			{
				throw new ArgumentNullException("buffer");
			}
			int num = buffer.Length;
			if (offset < 0 || num < offset)
			{
				throw new ArgumentOutOfRangeException("offset");
			}
			if (size < 0 || num - offset < size)
			{
				throw new ArgumentOutOfRangeException("size");
			}
			int result;
			try
			{
				result = this.ReadAsync(buffer, offset, size, CancellationToken.None).Result;
			}
			catch (Exception ex)
			{
				throw this.GetException(ex);
			}
			return result;
		}

		// Token: 0x0600250A RID: 9482 RVA: 0x00093C8C File Offset: 0x00091E8C
		public override IAsyncResult BeginRead(byte[] buffer, int offset, int size, AsyncCallback cb, object state)
		{
			if (!this.CanRead)
			{
				throw new NotSupportedException("The stream does not support reading.");
			}
			this.Operation.ThrowIfClosedOrDisposed();
			if (buffer == null)
			{
				throw new ArgumentNullException("buffer");
			}
			int num = buffer.Length;
			if (offset < 0 || num < offset)
			{
				throw new ArgumentOutOfRangeException("offset");
			}
			if (size < 0 || num - offset < size)
			{
				throw new ArgumentOutOfRangeException("size");
			}
			return TaskToApm.Begin(this.ReadAsync(buffer, offset, size, CancellationToken.None), cb, state);
		}

		// Token: 0x0600250B RID: 9483 RVA: 0x00093D08 File Offset: 0x00091F08
		public override int EndRead(IAsyncResult r)
		{
			if (r == null)
			{
				throw new ArgumentNullException("r");
			}
			int num;
			try
			{
				num = TaskToApm.End<int>(r);
			}
			catch (Exception ex)
			{
				throw this.GetException(ex);
			}
			return num;
		}

		// Token: 0x0600250C RID: 9484 RVA: 0x00093D48 File Offset: 0x00091F48
		public sealed override async Task<int> ReadAsync(byte[] buffer, int offset, int size, CancellationToken cancellationToken)
		{
			this.Operation.ThrowIfDisposed(cancellationToken);
			if (buffer == null)
			{
				throw new ArgumentNullException("buffer");
			}
			int num = buffer.Length;
			if (offset < 0 || num < offset)
			{
				throw new ArgumentOutOfRangeException("offset");
			}
			if (size < 0 || num - offset < size)
			{
				throw new ArgumentOutOfRangeException("size");
			}
			int num3;
			try
			{
				int num2 = await this.ProcessReadAsync(buffer, offset, size, cancellationToken).ConfigureAwait(false);
				if (num2 != 0)
				{
					num3 = num2;
				}
				else
				{
					await this.FinishReading(cancellationToken).ConfigureAwait(false);
					num3 = 0;
				}
			}
			catch (OperationCanceledException)
			{
				throw;
			}
			catch (Exception)
			{
				throw;
			}
			finally
			{
			}
			return num3;
		}

		// Token: 0x0600250D RID: 9485
		protected abstract Task<int> ProcessReadAsync(byte[] buffer, int offset, int size, CancellationToken cancellationToken);

		// Token: 0x0600250E RID: 9486 RVA: 0x00093DAC File Offset: 0x00091FAC
		internal virtual Task FinishReading(CancellationToken cancellationToken)
		{
			this.Operation.ThrowIfDisposed(cancellationToken);
			WebReadStream webReadStream = this.InnerStream as WebReadStream;
			if (webReadStream != null)
			{
				return webReadStream.FinishReading(cancellationToken);
			}
			return Task.CompletedTask;
		}

		// Token: 0x0600250F RID: 9487 RVA: 0x00093DE1 File Offset: 0x00091FE1
		protected override void Dispose(bool disposing)
		{
			if (disposing && !this.disposed)
			{
				this.disposed = true;
				if (this.InnerStream != null)
				{
					this.InnerStream.Dispose();
				}
			}
			base.Dispose(disposing);
		}

		// Token: 0x0400175B RID: 5979
		private bool disposed;
	}
}
