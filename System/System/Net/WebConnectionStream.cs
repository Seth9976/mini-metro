using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;

namespace System.Net
{
	// Token: 0x02000547 RID: 1351
	internal abstract class WebConnectionStream : Stream
	{
		// Token: 0x0600249D RID: 9373 RVA: 0x000924E8 File Offset: 0x000906E8
		protected WebConnectionStream(WebConnection cnc, WebOperation operation)
		{
			this.Connection = cnc;
			this.Operation = operation;
			this.Request = operation.Request;
			this.read_timeout = this.Request.ReadWriteTimeout;
			this.write_timeout = this.read_timeout;
		}

		// Token: 0x170007FA RID: 2042
		// (get) Token: 0x0600249E RID: 9374 RVA: 0x0009253D File Offset: 0x0009073D
		internal HttpWebRequest Request { get; }

		// Token: 0x170007FB RID: 2043
		// (get) Token: 0x0600249F RID: 9375 RVA: 0x00092545 File Offset: 0x00090745
		internal WebConnection Connection { get; }

		// Token: 0x170007FC RID: 2044
		// (get) Token: 0x060024A0 RID: 9376 RVA: 0x0009254D File Offset: 0x0009074D
		internal WebOperation Operation { get; }

		// Token: 0x170007FD RID: 2045
		// (get) Token: 0x060024A1 RID: 9377 RVA: 0x00092555 File Offset: 0x00090755
		internal ServicePoint ServicePoint
		{
			get
			{
				return this.Connection.ServicePoint;
			}
		}

		// Token: 0x170007FE RID: 2046
		// (get) Token: 0x060024A2 RID: 9378 RVA: 0x00003C98 File Offset: 0x00001E98
		public override bool CanTimeout
		{
			get
			{
				return true;
			}
		}

		// Token: 0x170007FF RID: 2047
		// (get) Token: 0x060024A3 RID: 9379 RVA: 0x00092562 File Offset: 0x00090762
		// (set) Token: 0x060024A4 RID: 9380 RVA: 0x0009256A File Offset: 0x0009076A
		public override int ReadTimeout
		{
			get
			{
				return this.read_timeout;
			}
			set
			{
				if (value < -1)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				this.read_timeout = value;
			}
		}

		// Token: 0x17000800 RID: 2048
		// (get) Token: 0x060024A5 RID: 9381 RVA: 0x00092582 File Offset: 0x00090782
		// (set) Token: 0x060024A6 RID: 9382 RVA: 0x0009258A File Offset: 0x0009078A
		public override int WriteTimeout
		{
			get
			{
				return this.write_timeout;
			}
			set
			{
				if (value < -1)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				this.write_timeout = value;
			}
		}

		// Token: 0x060024A7 RID: 9383 RVA: 0x000925A2 File Offset: 0x000907A2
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

		// Token: 0x060024A8 RID: 9384
		protected abstract bool TryReadFromBufferedContent(byte[] buffer, int offset, int count, out int result);

		// Token: 0x060024A9 RID: 9385 RVA: 0x000925DC File Offset: 0x000907DC
		public override int Read(byte[] buffer, int offset, int count)
		{
			if (!this.CanRead)
			{
				throw new NotSupportedException("The stream does not support reading.");
			}
			if (buffer == null)
			{
				throw new ArgumentNullException("buffer");
			}
			int num = buffer.Length;
			if (offset < 0 || num < offset)
			{
				throw new ArgumentOutOfRangeException("offset");
			}
			if (count < 0 || num - offset < count)
			{
				throw new ArgumentOutOfRangeException("count");
			}
			int num2;
			if (this.TryReadFromBufferedContent(buffer, offset, count, out num2))
			{
				return num2;
			}
			this.Operation.ThrowIfClosedOrDisposed();
			int result;
			try
			{
				result = this.ReadAsync(buffer, offset, count, CancellationToken.None).Result;
			}
			catch (Exception ex)
			{
				throw this.GetException(ex);
			}
			return result;
		}

		// Token: 0x060024AA RID: 9386 RVA: 0x00092680 File Offset: 0x00090880
		public override IAsyncResult BeginRead(byte[] buffer, int offset, int count, AsyncCallback cb, object state)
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
			if (count < 0 || num - offset < count)
			{
				throw new ArgumentOutOfRangeException("count");
			}
			return TaskToApm.Begin(this.ReadAsync(buffer, offset, count, CancellationToken.None), cb, state);
		}

		// Token: 0x060024AB RID: 9387 RVA: 0x000926FC File Offset: 0x000908FC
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

		// Token: 0x060024AC RID: 9388 RVA: 0x0009273C File Offset: 0x0009093C
		public override IAsyncResult BeginWrite(byte[] buffer, int offset, int count, AsyncCallback cb, object state)
		{
			if (buffer == null)
			{
				throw new ArgumentNullException("buffer");
			}
			int num = buffer.Length;
			if (offset < 0 || num < offset)
			{
				throw new ArgumentOutOfRangeException("offset");
			}
			if (count < 0 || num - offset < count)
			{
				throw new ArgumentOutOfRangeException("count");
			}
			if (!this.CanWrite)
			{
				throw new NotSupportedException("The stream does not support writing.");
			}
			this.Operation.ThrowIfClosedOrDisposed();
			return TaskToApm.Begin(this.WriteAsync(buffer, offset, count, CancellationToken.None), cb, state);
		}

		// Token: 0x060024AD RID: 9389 RVA: 0x000927B8 File Offset: 0x000909B8
		public override void EndWrite(IAsyncResult r)
		{
			if (r == null)
			{
				throw new ArgumentNullException("r");
			}
			try
			{
				TaskToApm.End(r);
			}
			catch (Exception ex)
			{
				throw this.GetException(ex);
			}
		}

		// Token: 0x060024AE RID: 9390 RVA: 0x000927F8 File Offset: 0x000909F8
		public override void Write(byte[] buffer, int offset, int count)
		{
			if (buffer == null)
			{
				throw new ArgumentNullException("buffer");
			}
			int num = buffer.Length;
			if (offset < 0 || num < offset)
			{
				throw new ArgumentOutOfRangeException("offset");
			}
			if (count < 0 || num - offset < count)
			{
				throw new ArgumentOutOfRangeException("count");
			}
			if (!this.CanWrite)
			{
				throw new NotSupportedException("The stream does not support writing.");
			}
			this.Operation.ThrowIfClosedOrDisposed();
			try
			{
				base.WriteAsync(buffer, offset, count).Wait();
			}
			catch (Exception ex)
			{
				throw this.GetException(ex);
			}
		}

		// Token: 0x060024AF RID: 9391 RVA: 0x0000306C File Offset: 0x0000126C
		public override void Flush()
		{
		}

		// Token: 0x060024B0 RID: 9392 RVA: 0x00092888 File Offset: 0x00090A88
		public override Task FlushAsync(CancellationToken cancellationToken)
		{
			if (!cancellationToken.IsCancellationRequested)
			{
				return Task.CompletedTask;
			}
			return Task.FromCancellation(cancellationToken);
		}

		// Token: 0x060024B1 RID: 9393 RVA: 0x0009289F File Offset: 0x00090A9F
		internal void InternalClose()
		{
			this.disposed = true;
		}

		// Token: 0x060024B2 RID: 9394
		protected abstract void Close_internal(ref bool disposed);

		// Token: 0x060024B3 RID: 9395 RVA: 0x000928A8 File Offset: 0x00090AA8
		public override void Close()
		{
			this.Close_internal(ref this.disposed);
		}

		// Token: 0x060024B4 RID: 9396 RVA: 0x000928B6 File Offset: 0x00090AB6
		public override long Seek(long a, SeekOrigin b)
		{
			throw new NotSupportedException("This stream does not support seek operations.");
		}

		// Token: 0x060024B5 RID: 9397 RVA: 0x000928B6 File Offset: 0x00090AB6
		public override void SetLength(long a)
		{
			throw new NotSupportedException("This stream does not support seek operations.");
		}

		// Token: 0x17000801 RID: 2049
		// (get) Token: 0x060024B6 RID: 9398 RVA: 0x0000297A File Offset: 0x00000B7A
		public override bool CanSeek
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000802 RID: 2050
		// (get) Token: 0x060024B7 RID: 9399 RVA: 0x000928B6 File Offset: 0x00090AB6
		public override long Length
		{
			get
			{
				throw new NotSupportedException("This stream does not support seek operations.");
			}
		}

		// Token: 0x17000803 RID: 2051
		// (get) Token: 0x060024B8 RID: 9400 RVA: 0x000928B6 File Offset: 0x00090AB6
		// (set) Token: 0x060024B9 RID: 9401 RVA: 0x000928B6 File Offset: 0x00090AB6
		public override long Position
		{
			get
			{
				throw new NotSupportedException("This stream does not support seek operations.");
			}
			set
			{
				throw new NotSupportedException("This stream does not support seek operations.");
			}
		}

		// Token: 0x04001711 RID: 5905
		protected bool closed;

		// Token: 0x04001712 RID: 5906
		private bool disposed;

		// Token: 0x04001713 RID: 5907
		private object locker = new object();

		// Token: 0x04001714 RID: 5908
		private int read_timeout;

		// Token: 0x04001715 RID: 5909
		private int write_timeout;

		// Token: 0x04001716 RID: 5910
		internal bool IgnoreIOErrors;
	}
}
