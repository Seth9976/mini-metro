using System;
using System.Runtime.InteropServices;
using System.Threading.Tasks;

namespace System.Runtime.CompilerServices
{
	// Token: 0x02000578 RID: 1400
	[StructLayout(3)]
	public struct AsyncValueTaskMethodBuilder<TResult>
	{
		// Token: 0x06002B3E RID: 11070 RVA: 0x000AA144 File Offset: 0x000A8344
		public static AsyncValueTaskMethodBuilder<TResult> Create()
		{
			return default(AsyncValueTaskMethodBuilder<TResult>);
		}

		// Token: 0x06002B3F RID: 11071 RVA: 0x000AA15A File Offset: 0x000A835A
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public void Start<TStateMachine>(ref TStateMachine stateMachine) where TStateMachine : IAsyncStateMachine
		{
			this._methodBuilder.Start<TStateMachine>(ref stateMachine);
		}

		// Token: 0x06002B40 RID: 11072 RVA: 0x000AA168 File Offset: 0x000A8368
		public void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			this._methodBuilder.SetStateMachine(stateMachine);
		}

		// Token: 0x06002B41 RID: 11073 RVA: 0x000AA176 File Offset: 0x000A8376
		public void SetResult(TResult result)
		{
			if (this._useBuilder)
			{
				this._methodBuilder.SetResult(result);
				return;
			}
			this._result = result;
			this._haveResult = true;
		}

		// Token: 0x06002B42 RID: 11074 RVA: 0x000AA19B File Offset: 0x000A839B
		public void SetException(Exception exception)
		{
			this._methodBuilder.SetException(exception);
		}

		// Token: 0x170005AF RID: 1455
		// (get) Token: 0x06002B43 RID: 11075 RVA: 0x000AA1A9 File Offset: 0x000A83A9
		public ValueTask<TResult> Task
		{
			get
			{
				if (this._haveResult)
				{
					return new ValueTask<TResult>(this._result);
				}
				this._useBuilder = true;
				return new ValueTask<TResult>(this._methodBuilder.Task);
			}
		}

		// Token: 0x06002B44 RID: 11076 RVA: 0x000AA1D6 File Offset: 0x000A83D6
		public void AwaitUnsafeOnCompleted<TAwaiter, TStateMachine>(ref TAwaiter awaiter, ref TStateMachine stateMachine) where TAwaiter : ICriticalNotifyCompletion where TStateMachine : IAsyncStateMachine
		{
			this._useBuilder = true;
			this._methodBuilder.AwaitUnsafeOnCompleted<TAwaiter, TStateMachine>(ref awaiter, ref stateMachine);
		}

		// Token: 0x0400169B RID: 5787
		private AsyncTaskMethodBuilder<TResult> _methodBuilder;

		// Token: 0x0400169C RID: 5788
		private TResult _result;

		// Token: 0x0400169D RID: 5789
		private bool _haveResult;

		// Token: 0x0400169E RID: 5790
		private bool _useBuilder;
	}
}
