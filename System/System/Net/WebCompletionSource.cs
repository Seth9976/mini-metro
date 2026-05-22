using System;
using System.Runtime.ExceptionServices;
using System.Threading;
using System.Threading.Tasks;

namespace System.Net
{
	// Token: 0x0200053C RID: 1340
	internal class WebCompletionSource<T>
	{
		// Token: 0x06002461 RID: 9313 RVA: 0x00091204 File Offset: 0x0008F404
		public WebCompletionSource(bool runAsync = true)
		{
			this.completion = new TaskCompletionSource<WebCompletionSource<T>.Result>(runAsync ? TaskCreationOptions.RunContinuationsAsynchronously : TaskCreationOptions.None);
		}

		// Token: 0x170007EC RID: 2028
		// (get) Token: 0x06002462 RID: 9314 RVA: 0x0009121F File Offset: 0x0008F41F
		internal WebCompletionSource<T>.Result CurrentResult
		{
			get
			{
				return this.currentResult;
			}
		}

		// Token: 0x170007ED RID: 2029
		// (get) Token: 0x06002463 RID: 9315 RVA: 0x00091227 File Offset: 0x0008F427
		internal WebCompletionSource<T>.Status CurrentStatus
		{
			get
			{
				WebCompletionSource<T>.Result result = this.currentResult;
				if (result == null)
				{
					return WebCompletionSource<T>.Status.Running;
				}
				return result.Status;
			}
		}

		// Token: 0x170007EE RID: 2030
		// (get) Token: 0x06002464 RID: 9316 RVA: 0x0009123A File Offset: 0x0008F43A
		internal Task Task
		{
			get
			{
				return this.completion.Task;
			}
		}

		// Token: 0x06002465 RID: 9317 RVA: 0x00091248 File Offset: 0x0008F448
		public bool TrySetCompleted(T argument)
		{
			WebCompletionSource<T>.Result result = new WebCompletionSource<T>.Result(argument);
			return Interlocked.CompareExchange<WebCompletionSource<T>.Result>(ref this.currentResult, result, null) == null && this.completion.TrySetResult(result);
		}

		// Token: 0x06002466 RID: 9318 RVA: 0x0009127C File Offset: 0x0008F47C
		public bool TrySetCompleted()
		{
			WebCompletionSource<T>.Result result = new WebCompletionSource<T>.Result(WebCompletionSource<T>.Status.Completed, null);
			return Interlocked.CompareExchange<WebCompletionSource<T>.Result>(ref this.currentResult, result, null) == null && this.completion.TrySetResult(result);
		}

		// Token: 0x06002467 RID: 9319 RVA: 0x000912AE File Offset: 0x0008F4AE
		public bool TrySetCanceled()
		{
			return this.TrySetCanceled(new OperationCanceledException());
		}

		// Token: 0x06002468 RID: 9320 RVA: 0x000912BC File Offset: 0x0008F4BC
		public bool TrySetCanceled(OperationCanceledException error)
		{
			WebCompletionSource<T>.Result result = new WebCompletionSource<T>.Result(WebCompletionSource<T>.Status.Canceled, ExceptionDispatchInfo.Capture(error));
			return Interlocked.CompareExchange<WebCompletionSource<T>.Result>(ref this.currentResult, result, null) == null && this.completion.TrySetResult(result);
		}

		// Token: 0x06002469 RID: 9321 RVA: 0x000912F4 File Offset: 0x0008F4F4
		public bool TrySetException(Exception error)
		{
			WebCompletionSource<T>.Result result = new WebCompletionSource<T>.Result(WebCompletionSource<T>.Status.Faulted, ExceptionDispatchInfo.Capture(error));
			return Interlocked.CompareExchange<WebCompletionSource<T>.Result>(ref this.currentResult, result, null) == null && this.completion.TrySetResult(result);
		}

		// Token: 0x0600246A RID: 9322 RVA: 0x0009132B File Offset: 0x0008F52B
		public void ThrowOnError()
		{
			if (!this.completion.Task.IsCompleted)
			{
				return;
			}
			ExceptionDispatchInfo error = this.completion.Task.Result.Error;
			if (error == null)
			{
				return;
			}
			error.Throw();
		}

		// Token: 0x0600246B RID: 9323 RVA: 0x00091360 File Offset: 0x0008F560
		public async Task<T> WaitForCompletion()
		{
			WebCompletionSource<T>.Result result = await this.completion.Task.ConfigureAwait(false);
			if (result.Status == WebCompletionSource<T>.Status.Completed)
			{
				return result.Argument;
			}
			result.Error.Throw();
			throw new InvalidOperationException("Should never happen.");
		}

		// Token: 0x040016D4 RID: 5844
		private TaskCompletionSource<WebCompletionSource<T>.Result> completion;

		// Token: 0x040016D5 RID: 5845
		private WebCompletionSource<T>.Result currentResult;

		// Token: 0x0200053D RID: 1341
		internal enum Status
		{
			// Token: 0x040016D7 RID: 5847
			Running,
			// Token: 0x040016D8 RID: 5848
			Completed,
			// Token: 0x040016D9 RID: 5849
			Canceled,
			// Token: 0x040016DA RID: 5850
			Faulted
		}

		// Token: 0x0200053E RID: 1342
		internal class Result
		{
			// Token: 0x170007EF RID: 2031
			// (get) Token: 0x0600246C RID: 9324 RVA: 0x000913A3 File Offset: 0x0008F5A3
			public WebCompletionSource<T>.Status Status { get; }

			// Token: 0x170007F0 RID: 2032
			// (get) Token: 0x0600246D RID: 9325 RVA: 0x000913AB File Offset: 0x0008F5AB
			public bool Success
			{
				get
				{
					return this.Status == WebCompletionSource<T>.Status.Completed;
				}
			}

			// Token: 0x170007F1 RID: 2033
			// (get) Token: 0x0600246E RID: 9326 RVA: 0x000913B6 File Offset: 0x0008F5B6
			public ExceptionDispatchInfo Error { get; }

			// Token: 0x170007F2 RID: 2034
			// (get) Token: 0x0600246F RID: 9327 RVA: 0x000913BE File Offset: 0x0008F5BE
			public T Argument { get; }

			// Token: 0x06002470 RID: 9328 RVA: 0x000913C6 File Offset: 0x0008F5C6
			public Result(T argument)
			{
				this.Status = WebCompletionSource<T>.Status.Completed;
				this.Argument = argument;
			}

			// Token: 0x06002471 RID: 9329 RVA: 0x000913DC File Offset: 0x0008F5DC
			public Result(WebCompletionSource<T>.Status state, ExceptionDispatchInfo error)
			{
				this.Status = state;
				this.Error = error;
			}
		}
	}
}
