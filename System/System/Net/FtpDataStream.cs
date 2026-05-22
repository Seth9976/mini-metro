using System;
using System.IO;
using System.Net.Sockets;
using System.Runtime.CompilerServices;
using System.Runtime.ExceptionServices;

namespace System.Net
{
	// Token: 0x0200040E RID: 1038
	internal class FtpDataStream : Stream, ICloseEx
	{
		// Token: 0x06001AF1 RID: 6897 RVA: 0x0006D1B0 File Offset: 0x0006B3B0
		internal FtpDataStream(NetworkStream networkStream, FtpWebRequest request, TriState writeOnly)
		{
			if (NetEventSource.IsEnabled)
			{
				NetEventSource.Info(this, null, ".ctor");
			}
			this._readable = true;
			this._writeable = true;
			if (writeOnly == TriState.True)
			{
				this._readable = false;
			}
			else if (writeOnly == TriState.False)
			{
				this._writeable = false;
			}
			this._networkStream = networkStream;
			this._request = request;
		}

		// Token: 0x06001AF2 RID: 6898 RVA: 0x0006D20C File Offset: 0x0006B40C
		protected override void Dispose(bool disposing)
		{
			try
			{
				if (disposing)
				{
					((ICloseEx)this).CloseEx(CloseExState.Normal);
				}
				else
				{
					((ICloseEx)this).CloseEx(CloseExState.Abort | CloseExState.Silent);
				}
			}
			finally
			{
				base.Dispose(disposing);
			}
		}

		// Token: 0x06001AF3 RID: 6899 RVA: 0x0006D248 File Offset: 0x0006B448
		void ICloseEx.CloseEx(CloseExState closeState)
		{
			if (NetEventSource.IsEnabled)
			{
				NetEventSource.Info(this, FormattableStringFactory.Create("state = {0}", new object[] { closeState }), "CloseEx");
			}
			lock (this)
			{
				if (this._closing)
				{
					return;
				}
				this._closing = true;
				this._writeable = false;
				this._readable = false;
			}
			try
			{
				try
				{
					if ((closeState & CloseExState.Abort) == CloseExState.Normal)
					{
						this._networkStream.Close(-1);
					}
					else
					{
						this._networkStream.Close(0);
					}
				}
				finally
				{
					this._request.DataStreamClosed(closeState);
				}
			}
			catch (Exception ex)
			{
				bool flag2 = true;
				WebException ex2 = ex as WebException;
				if (ex2 != null)
				{
					FtpWebResponse ftpWebResponse = ex2.Response as FtpWebResponse;
					if (ftpWebResponse != null && !this._isFullyRead && ftpWebResponse.StatusCode == FtpStatusCode.ConnectionClosed)
					{
						flag2 = false;
					}
				}
				if (flag2 && (closeState & CloseExState.Silent) == CloseExState.Normal)
				{
					throw;
				}
			}
		}

		// Token: 0x06001AF4 RID: 6900 RVA: 0x0006D354 File Offset: 0x0006B554
		private void CheckError()
		{
			if (this._request.Aborted)
			{
				throw ExceptionHelper.RequestAbortedException;
			}
		}

		// Token: 0x17000598 RID: 1432
		// (get) Token: 0x06001AF5 RID: 6901 RVA: 0x0006D369 File Offset: 0x0006B569
		public override bool CanRead
		{
			get
			{
				return this._readable;
			}
		}

		// Token: 0x17000599 RID: 1433
		// (get) Token: 0x06001AF6 RID: 6902 RVA: 0x0006D371 File Offset: 0x0006B571
		public override bool CanSeek
		{
			get
			{
				return this._networkStream.CanSeek;
			}
		}

		// Token: 0x1700059A RID: 1434
		// (get) Token: 0x06001AF7 RID: 6903 RVA: 0x0006D37E File Offset: 0x0006B57E
		public override bool CanWrite
		{
			get
			{
				return this._writeable;
			}
		}

		// Token: 0x1700059B RID: 1435
		// (get) Token: 0x06001AF8 RID: 6904 RVA: 0x0006D386 File Offset: 0x0006B586
		public override long Length
		{
			get
			{
				return this._networkStream.Length;
			}
		}

		// Token: 0x1700059C RID: 1436
		// (get) Token: 0x06001AF9 RID: 6905 RVA: 0x0006D393 File Offset: 0x0006B593
		// (set) Token: 0x06001AFA RID: 6906 RVA: 0x0006D3A0 File Offset: 0x0006B5A0
		public override long Position
		{
			get
			{
				return this._networkStream.Position;
			}
			set
			{
				this._networkStream.Position = value;
			}
		}

		// Token: 0x06001AFB RID: 6907 RVA: 0x0006D3B0 File Offset: 0x0006B5B0
		public override long Seek(long offset, SeekOrigin origin)
		{
			this.CheckError();
			long num;
			try
			{
				num = this._networkStream.Seek(offset, origin);
			}
			catch
			{
				this.CheckError();
				throw;
			}
			return num;
		}

		// Token: 0x06001AFC RID: 6908 RVA: 0x0006D3F0 File Offset: 0x0006B5F0
		public override int Read(byte[] buffer, int offset, int size)
		{
			this.CheckError();
			int num;
			try
			{
				num = this._networkStream.Read(buffer, offset, size);
			}
			catch
			{
				this.CheckError();
				throw;
			}
			if (num == 0)
			{
				this._isFullyRead = true;
				this.Close();
			}
			return num;
		}

		// Token: 0x06001AFD RID: 6909 RVA: 0x0006D440 File Offset: 0x0006B640
		public override void Write(byte[] buffer, int offset, int size)
		{
			this.CheckError();
			try
			{
				this._networkStream.Write(buffer, offset, size);
			}
			catch
			{
				this.CheckError();
				throw;
			}
		}

		// Token: 0x06001AFE RID: 6910 RVA: 0x0006D47C File Offset: 0x0006B67C
		private void AsyncReadCallback(IAsyncResult ar)
		{
			LazyAsyncResult lazyAsyncResult = (LazyAsyncResult)ar.AsyncState;
			try
			{
				try
				{
					int num = this._networkStream.EndRead(ar);
					if (num == 0)
					{
						this._isFullyRead = true;
						this.Close();
					}
					lazyAsyncResult.InvokeCallback(num);
				}
				catch (Exception ex)
				{
					if (!lazyAsyncResult.IsCompleted)
					{
						lazyAsyncResult.InvokeCallback(ex);
					}
				}
			}
			catch
			{
			}
		}

		// Token: 0x06001AFF RID: 6911 RVA: 0x0006D4F4 File Offset: 0x0006B6F4
		public override IAsyncResult BeginRead(byte[] buffer, int offset, int size, AsyncCallback callback, object state)
		{
			this.CheckError();
			LazyAsyncResult lazyAsyncResult = new LazyAsyncResult(this, state, callback);
			try
			{
				this._networkStream.BeginRead(buffer, offset, size, new AsyncCallback(this.AsyncReadCallback), lazyAsyncResult);
			}
			catch
			{
				this.CheckError();
				throw;
			}
			return lazyAsyncResult;
		}

		// Token: 0x06001B00 RID: 6912 RVA: 0x0006D54C File Offset: 0x0006B74C
		public override int EndRead(IAsyncResult ar)
		{
			int num;
			try
			{
				object obj = ((LazyAsyncResult)ar).InternalWaitForCompletion();
				Exception ex = obj as Exception;
				if (ex != null)
				{
					ExceptionDispatchInfo.Throw(ex);
				}
				num = (int)obj;
			}
			finally
			{
				this.CheckError();
			}
			return num;
		}

		// Token: 0x06001B01 RID: 6913 RVA: 0x0006D594 File Offset: 0x0006B794
		public override IAsyncResult BeginWrite(byte[] buffer, int offset, int size, AsyncCallback callback, object state)
		{
			this.CheckError();
			IAsyncResult asyncResult;
			try
			{
				asyncResult = this._networkStream.BeginWrite(buffer, offset, size, callback, state);
			}
			catch
			{
				this.CheckError();
				throw;
			}
			return asyncResult;
		}

		// Token: 0x06001B02 RID: 6914 RVA: 0x0006D5D8 File Offset: 0x0006B7D8
		public override void EndWrite(IAsyncResult asyncResult)
		{
			try
			{
				this._networkStream.EndWrite(asyncResult);
			}
			finally
			{
				this.CheckError();
			}
		}

		// Token: 0x06001B03 RID: 6915 RVA: 0x0006D60C File Offset: 0x0006B80C
		public override void Flush()
		{
			this._networkStream.Flush();
		}

		// Token: 0x06001B04 RID: 6916 RVA: 0x0006D619 File Offset: 0x0006B819
		public override void SetLength(long value)
		{
			this._networkStream.SetLength(value);
		}

		// Token: 0x1700059D RID: 1437
		// (get) Token: 0x06001B05 RID: 6917 RVA: 0x0006D627 File Offset: 0x0006B827
		public override bool CanTimeout
		{
			get
			{
				return this._networkStream.CanTimeout;
			}
		}

		// Token: 0x1700059E RID: 1438
		// (get) Token: 0x06001B06 RID: 6918 RVA: 0x0006D634 File Offset: 0x0006B834
		// (set) Token: 0x06001B07 RID: 6919 RVA: 0x0006D641 File Offset: 0x0006B841
		public override int ReadTimeout
		{
			get
			{
				return this._networkStream.ReadTimeout;
			}
			set
			{
				this._networkStream.ReadTimeout = value;
			}
		}

		// Token: 0x1700059F RID: 1439
		// (get) Token: 0x06001B08 RID: 6920 RVA: 0x0006D64F File Offset: 0x0006B84F
		// (set) Token: 0x06001B09 RID: 6921 RVA: 0x0006D65C File Offset: 0x0006B85C
		public override int WriteTimeout
		{
			get
			{
				return this._networkStream.WriteTimeout;
			}
			set
			{
				this._networkStream.WriteTimeout = value;
			}
		}

		// Token: 0x06001B0A RID: 6922 RVA: 0x0006D66A File Offset: 0x0006B86A
		internal void SetSocketTimeoutOption(int timeout)
		{
			this._networkStream.ReadTimeout = timeout;
			this._networkStream.WriteTimeout = timeout;
		}

		// Token: 0x04000FD9 RID: 4057
		private FtpWebRequest _request;

		// Token: 0x04000FDA RID: 4058
		private NetworkStream _networkStream;

		// Token: 0x04000FDB RID: 4059
		private bool _writeable;

		// Token: 0x04000FDC RID: 4060
		private bool _readable;

		// Token: 0x04000FDD RID: 4061
		private bool _isFullyRead;

		// Token: 0x04000FDE RID: 4062
		private bool _closing;

		// Token: 0x04000FDF RID: 4063
		private const int DefaultCloseTimeout = -1;
	}
}
