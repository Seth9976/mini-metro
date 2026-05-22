using System;
using System.IO;
using System.Runtime.ExceptionServices;
using System.Threading;
using System.Threading.Tasks;

namespace System.Net
{
	// Token: 0x0200054C RID: 1356
	internal class WebOperation
	{
		// Token: 0x1700080E RID: 2062
		// (get) Token: 0x060024D4 RID: 9428 RVA: 0x00093272 File Offset: 0x00091472
		public HttpWebRequest Request { get; }

		// Token: 0x1700080F RID: 2063
		// (get) Token: 0x060024D5 RID: 9429 RVA: 0x0009327A File Offset: 0x0009147A
		// (set) Token: 0x060024D6 RID: 9430 RVA: 0x00093282 File Offset: 0x00091482
		public WebConnection Connection { get; private set; }

		// Token: 0x17000810 RID: 2064
		// (get) Token: 0x060024D7 RID: 9431 RVA: 0x0009328B File Offset: 0x0009148B
		// (set) Token: 0x060024D8 RID: 9432 RVA: 0x00093293 File Offset: 0x00091493
		public ServicePoint ServicePoint { get; private set; }

		// Token: 0x17000811 RID: 2065
		// (get) Token: 0x060024D9 RID: 9433 RVA: 0x0009329C File Offset: 0x0009149C
		public BufferOffsetSize WriteBuffer { get; }

		// Token: 0x17000812 RID: 2066
		// (get) Token: 0x060024DA RID: 9434 RVA: 0x000932A4 File Offset: 0x000914A4
		public bool IsNtlmChallenge { get; }

		// Token: 0x17000813 RID: 2067
		// (get) Token: 0x060024DB RID: 9435 RVA: 0x00002882 File Offset: 0x00000A82
		internal string ME
		{
			get
			{
				return null;
			}
		}

		// Token: 0x060024DC RID: 9436 RVA: 0x000932AC File Offset: 0x000914AC
		public WebOperation(HttpWebRequest request, BufferOffsetSize writeBuffer, bool isNtlmChallenge, CancellationToken cancellationToken)
		{
			this.Request = request;
			this.WriteBuffer = writeBuffer;
			this.IsNtlmChallenge = isNtlmChallenge;
			this.cts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
			this.requestTask = new WebCompletionSource<WebRequestStream>(true);
			this.requestWrittenTask = new WebCompletionSource<WebRequestStream>(true);
			this.responseTask = new WebCompletionSource<WebResponseStream>(true);
			this.finishedTask = new WebCompletionSource<ValueTuple<bool, WebOperation>>(true);
		}

		// Token: 0x17000814 RID: 2068
		// (get) Token: 0x060024DD RID: 9437 RVA: 0x00093311 File Offset: 0x00091511
		public bool Aborted
		{
			get
			{
				return this.disposedInfo != null || this.Request.Aborted || (this.cts != null && this.cts.IsCancellationRequested);
			}
		}

		// Token: 0x17000815 RID: 2069
		// (get) Token: 0x060024DE RID: 9438 RVA: 0x00093342 File Offset: 0x00091542
		public bool Closed
		{
			get
			{
				return this.Aborted || this.closedInfo != null;
			}
		}

		// Token: 0x060024DF RID: 9439 RVA: 0x00093357 File Offset: 0x00091557
		public void Abort()
		{
			if (!this.SetDisposed(ref this.disposedInfo).Item2)
			{
				return;
			}
			CancellationTokenSource cancellationTokenSource = this.cts;
			if (cancellationTokenSource != null)
			{
				cancellationTokenSource.Cancel();
			}
			this.SetCanceled();
			this.Close();
		}

		// Token: 0x060024E0 RID: 9440 RVA: 0x0009338C File Offset: 0x0009158C
		public void Close()
		{
			if (!this.SetDisposed(ref this.closedInfo).Item2)
			{
				return;
			}
			WebRequestStream webRequestStream = Interlocked.Exchange<WebRequestStream>(ref this.writeStream, null);
			if (webRequestStream != null)
			{
				try
				{
					webRequestStream.Close();
				}
				catch
				{
				}
			}
		}

		// Token: 0x060024E1 RID: 9441 RVA: 0x000933D8 File Offset: 0x000915D8
		private void SetCanceled()
		{
			OperationCanceledException ex = new OperationCanceledException();
			this.requestTask.TrySetCanceled(ex);
			this.requestWrittenTask.TrySetCanceled(ex);
			this.responseTask.TrySetCanceled(ex);
			this.Finish(false, ex);
		}

		// Token: 0x060024E2 RID: 9442 RVA: 0x0009341A File Offset: 0x0009161A
		private void SetError(Exception error)
		{
			this.requestTask.TrySetException(error);
			this.requestWrittenTask.TrySetException(error);
			this.responseTask.TrySetException(error);
			this.Finish(false, error);
		}

		// Token: 0x060024E3 RID: 9443 RVA: 0x0009344C File Offset: 0x0009164C
		private ValueTuple<ExceptionDispatchInfo, bool> SetDisposed(ref ExceptionDispatchInfo field)
		{
			ExceptionDispatchInfo exceptionDispatchInfo = ExceptionDispatchInfo.Capture(new WebException(SR.GetString("The request was canceled"), WebExceptionStatus.RequestCanceled));
			ExceptionDispatchInfo exceptionDispatchInfo2 = Interlocked.CompareExchange<ExceptionDispatchInfo>(ref field, exceptionDispatchInfo, null);
			return new ValueTuple<ExceptionDispatchInfo, bool>(exceptionDispatchInfo2 ?? exceptionDispatchInfo, exceptionDispatchInfo2 == null);
		}

		// Token: 0x060024E4 RID: 9444 RVA: 0x00093487 File Offset: 0x00091687
		internal ExceptionDispatchInfo CheckDisposed(CancellationToken cancellationToken)
		{
			if (this.Aborted || cancellationToken.IsCancellationRequested)
			{
				return this.CheckThrowDisposed(false, ref this.disposedInfo);
			}
			return null;
		}

		// Token: 0x060024E5 RID: 9445 RVA: 0x000934A9 File Offset: 0x000916A9
		internal void ThrowIfDisposed()
		{
			this.ThrowIfDisposed(CancellationToken.None);
		}

		// Token: 0x060024E6 RID: 9446 RVA: 0x000934B6 File Offset: 0x000916B6
		internal void ThrowIfDisposed(CancellationToken cancellationToken)
		{
			if (this.Aborted || cancellationToken.IsCancellationRequested)
			{
				this.CheckThrowDisposed(true, ref this.disposedInfo);
			}
		}

		// Token: 0x060024E7 RID: 9447 RVA: 0x000934D7 File Offset: 0x000916D7
		internal void ThrowIfClosedOrDisposed()
		{
			this.ThrowIfClosedOrDisposed(CancellationToken.None);
		}

		// Token: 0x060024E8 RID: 9448 RVA: 0x000934E4 File Offset: 0x000916E4
		internal void ThrowIfClosedOrDisposed(CancellationToken cancellationToken)
		{
			if (this.Closed || cancellationToken.IsCancellationRequested)
			{
				this.CheckThrowDisposed(true, ref this.closedInfo);
			}
		}

		// Token: 0x060024E9 RID: 9449 RVA: 0x00093508 File Offset: 0x00091708
		private ExceptionDispatchInfo CheckThrowDisposed(bool throwIt, ref ExceptionDispatchInfo field)
		{
			ValueTuple<ExceptionDispatchInfo, bool> valueTuple = this.SetDisposed(ref field);
			ExceptionDispatchInfo item = valueTuple.Item1;
			if (valueTuple.Item2)
			{
				CancellationTokenSource cancellationTokenSource = this.cts;
				if (cancellationTokenSource != null)
				{
					cancellationTokenSource.Cancel();
				}
			}
			if (throwIt)
			{
				item.Throw();
			}
			return item;
		}

		// Token: 0x060024EA RID: 9450 RVA: 0x00093548 File Offset: 0x00091748
		internal void RegisterRequest(ServicePoint servicePoint, WebConnection connection)
		{
			if (servicePoint == null)
			{
				throw new ArgumentNullException("servicePoint");
			}
			if (connection == null)
			{
				throw new ArgumentNullException("connection");
			}
			lock (this)
			{
				if (Interlocked.CompareExchange(ref this.requestSent, 1, 0) != 0)
				{
					throw new InvalidOperationException("Invalid nested call.");
				}
				this.ServicePoint = servicePoint;
				this.Connection = connection;
			}
			this.cts.Token.Register(delegate
			{
				this.Request.FinishedReading = true;
				this.SetDisposed(ref this.disposedInfo);
			});
		}

		// Token: 0x060024EB RID: 9451 RVA: 0x000935E4 File Offset: 0x000917E4
		public void SetPriorityRequest(WebOperation operation)
		{
			lock (this)
			{
				if (this.requestSent != 1 || this.ServicePoint == null || this.finished != 0)
				{
					throw new InvalidOperationException("Should never happen.");
				}
				if (Interlocked.CompareExchange<WebOperation>(ref this.priorityRequest, operation, null) != null)
				{
					throw new InvalidOperationException("Invalid nested request.");
				}
			}
		}

		// Token: 0x060024EC RID: 9452 RVA: 0x00093658 File Offset: 0x00091858
		public async Task<Stream> GetRequestStream()
		{
			return await this.requestTask.WaitForCompletion().ConfigureAwait(false);
		}

		// Token: 0x060024ED RID: 9453 RVA: 0x0009369B File Offset: 0x0009189B
		internal Task<WebRequestStream> GetRequestStreamInternal()
		{
			return this.requestTask.WaitForCompletion();
		}

		// Token: 0x060024EE RID: 9454 RVA: 0x000936A8 File Offset: 0x000918A8
		public Task WaitUntilRequestWritten()
		{
			return this.requestWrittenTask.WaitForCompletion();
		}

		// Token: 0x17000816 RID: 2070
		// (get) Token: 0x060024EF RID: 9455 RVA: 0x000936B5 File Offset: 0x000918B5
		public WebRequestStream WriteStream
		{
			get
			{
				this.ThrowIfDisposed();
				return this.writeStream;
			}
		}

		// Token: 0x060024F0 RID: 9456 RVA: 0x000936C3 File Offset: 0x000918C3
		public Task<WebResponseStream> GetResponseStream()
		{
			return this.responseTask.WaitForCompletion();
		}

		// Token: 0x17000817 RID: 2071
		// (get) Token: 0x060024F1 RID: 9457 RVA: 0x000936D0 File Offset: 0x000918D0
		internal WebCompletionSource<ValueTuple<bool, WebOperation>> Finished
		{
			get
			{
				return this.finishedTask;
			}
		}

		// Token: 0x060024F2 RID: 9458 RVA: 0x000936D8 File Offset: 0x000918D8
		internal async void Run()
		{
			try
			{
				this.ThrowIfClosedOrDisposed();
				WebRequestStream webRequestStream = await this.Connection.InitConnection(this, this.cts.Token).ConfigureAwait(false);
				WebRequestStream requestStream = webRequestStream;
				this.ThrowIfClosedOrDisposed();
				this.writeStream = requestStream;
				await requestStream.Initialize(this.cts.Token).ConfigureAwait(false);
				this.ThrowIfClosedOrDisposed();
				this.requestTask.TrySetCompleted(requestStream);
				WebResponseStream stream = new WebResponseStream(requestStream);
				this.responseStream = stream;
				await stream.InitReadAsync(this.cts.Token).ConfigureAwait(false);
				this.responseTask.TrySetCompleted(stream);
				requestStream = null;
				stream = null;
			}
			catch (OperationCanceledException)
			{
				this.SetCanceled();
			}
			catch (Exception ex)
			{
				this.SetError(ex);
			}
		}

		// Token: 0x060024F3 RID: 9459 RVA: 0x0009370F File Offset: 0x0009190F
		internal void CompleteRequestWritten(WebRequestStream stream, Exception error = null)
		{
			if (error != null)
			{
				this.SetError(error);
				return;
			}
			this.requestWrittenTask.TrySetCompleted(stream);
		}

		// Token: 0x060024F4 RID: 9460 RVA: 0x0009372C File Offset: 0x0009192C
		internal void Finish(bool ok, Exception error = null)
		{
			if (Interlocked.CompareExchange(ref this.finished, 1, 0) != 0)
			{
				return;
			}
			WebResponseStream webResponseStream;
			WebOperation webOperation;
			lock (this)
			{
				webResponseStream = Interlocked.Exchange<WebResponseStream>(ref this.responseStream, null);
				webOperation = Interlocked.Exchange<WebOperation>(ref this.priorityRequest, null);
				this.Request.FinishedReading = true;
			}
			if (error != null)
			{
				if (webOperation != null)
				{
					webOperation.SetError(error);
				}
				this.finishedTask.TrySetException(error);
				return;
			}
			bool flag2 = !this.Aborted && ok && webResponseStream != null && webResponseStream.KeepAlive;
			if (webOperation != null && webOperation.Aborted)
			{
				webOperation = null;
				flag2 = false;
			}
			this.finishedTask.TrySetCompleted(new ValueTuple<bool, WebOperation>(flag2, webOperation));
		}

		// Token: 0x04001741 RID: 5953
		internal readonly int ID;

		// Token: 0x04001742 RID: 5954
		private CancellationTokenSource cts;

		// Token: 0x04001743 RID: 5955
		private WebCompletionSource<WebRequestStream> requestTask;

		// Token: 0x04001744 RID: 5956
		private WebCompletionSource<WebRequestStream> requestWrittenTask;

		// Token: 0x04001745 RID: 5957
		private WebCompletionSource<WebResponseStream> responseTask;

		// Token: 0x04001746 RID: 5958
		private WebCompletionSource<ValueTuple<bool, WebOperation>> finishedTask;

		// Token: 0x04001747 RID: 5959
		private WebRequestStream writeStream;

		// Token: 0x04001748 RID: 5960
		private WebResponseStream responseStream;

		// Token: 0x04001749 RID: 5961
		private ExceptionDispatchInfo disposedInfo;

		// Token: 0x0400174A RID: 5962
		private ExceptionDispatchInfo closedInfo;

		// Token: 0x0400174B RID: 5963
		private WebOperation priorityRequest;

		// Token: 0x0400174C RID: 5964
		private int requestSent;

		// Token: 0x0400174D RID: 5965
		private int finished;
	}
}
