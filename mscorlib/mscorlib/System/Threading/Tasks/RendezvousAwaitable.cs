using System;
using System.Runtime.CompilerServices;
using System.Runtime.ExceptionServices;

namespace System.Threading.Tasks
{
	// Token: 0x02000293 RID: 659
	internal class RendezvousAwaitable<TResult> : ICriticalNotifyCompletion
	{
		// Token: 0x17000279 RID: 633
		// (get) Token: 0x060017AB RID: 6059 RVA: 0x0005A8C2 File Offset: 0x00058AC2
		// (set) Token: 0x060017AC RID: 6060 RVA: 0x0005A8CA File Offset: 0x00058ACA
		public bool RunContinuationsAsynchronously { get; set; } = true;

		// Token: 0x060017AD RID: 6061 RVA: 0x000025B1 File Offset: 0x000007B1
		public RendezvousAwaitable<TResult> GetAwaiter()
		{
			return this;
		}

		// Token: 0x1700027A RID: 634
		// (get) Token: 0x060017AE RID: 6062 RVA: 0x0005A8D3 File Offset: 0x00058AD3
		public bool IsCompleted
		{
			get
			{
				return Volatile.Read<Action>(ref this._continuation) != null;
			}
		}

		// Token: 0x060017AF RID: 6063 RVA: 0x0005A8E4 File Offset: 0x00058AE4
		public TResult GetResult()
		{
			this._continuation = null;
			ExceptionDispatchInfo error = this._error;
			if (error != null)
			{
				this._error = null;
				error.Throw();
			}
			TResult result = this._result;
			this._result = default(TResult);
			return result;
		}

		// Token: 0x060017B0 RID: 6064 RVA: 0x0005A921 File Offset: 0x00058B21
		public void SetResult(TResult result)
		{
			this._result = result;
			this.NotifyAwaiter();
		}

		// Token: 0x060017B1 RID: 6065 RVA: 0x0005A930 File Offset: 0x00058B30
		private void NotifyAwaiter()
		{
			Action action = this._continuation ?? Interlocked.CompareExchange<Action>(ref this._continuation, RendezvousAwaitable<TResult>.s_completionSentinel, null);
			if (action != null)
			{
				if (this.RunContinuationsAsynchronously)
				{
					Task.Run(action);
					return;
				}
				action();
			}
		}

		// Token: 0x060017B2 RID: 6066 RVA: 0x0005A972 File Offset: 0x00058B72
		public void OnCompleted(Action continuation)
		{
			if ((this._continuation ?? Interlocked.CompareExchange<Action>(ref this._continuation, continuation, null)) != null)
			{
				Task.Run(continuation);
			}
		}

		// Token: 0x060017B3 RID: 6067 RVA: 0x0005A994 File Offset: 0x00058B94
		public void UnsafeOnCompleted(Action continuation)
		{
			this.OnCompleted(continuation);
		}

		// Token: 0x04000BB9 RID: 3001
		private static readonly Action s_completionSentinel = delegate
		{
		};

		// Token: 0x04000BBA RID: 3002
		private Action _continuation;

		// Token: 0x04000BBB RID: 3003
		private ExceptionDispatchInfo _error;

		// Token: 0x04000BBC RID: 3004
		private TResult _result;
	}
}
