using System;

namespace System.Threading
{
	// Token: 0x02000228 RID: 552
	internal class CancellationCallbackInfo
	{
		// Token: 0x06001436 RID: 5174 RVA: 0x00051B3C File Offset: 0x0004FD3C
		internal CancellationCallbackInfo(Action<object> callback, object stateForCallback, ExecutionContext targetExecutionContext, CancellationTokenSource cancellationTokenSource)
		{
			this.Callback = callback;
			this.StateForCallback = stateForCallback;
			this.TargetExecutionContext = targetExecutionContext;
			this.CancellationTokenSource = cancellationTokenSource;
		}

		// Token: 0x06001437 RID: 5175 RVA: 0x00051B64 File Offset: 0x0004FD64
		internal void ExecuteCallback()
		{
			if (this.TargetExecutionContext != null)
			{
				ContextCallback contextCallback = CancellationCallbackInfo.s_executionContextCallback;
				if (contextCallback == null)
				{
					contextCallback = (CancellationCallbackInfo.s_executionContextCallback = new ContextCallback(CancellationCallbackInfo.ExecutionContextCallback));
				}
				ExecutionContext.Run(this.TargetExecutionContext, contextCallback, this);
				return;
			}
			CancellationCallbackInfo.ExecutionContextCallback(this);
		}

		// Token: 0x06001438 RID: 5176 RVA: 0x00051BAC File Offset: 0x0004FDAC
		private static void ExecutionContextCallback(object obj)
		{
			CancellationCallbackInfo cancellationCallbackInfo = obj as CancellationCallbackInfo;
			cancellationCallbackInfo.Callback(cancellationCallbackInfo.StateForCallback);
		}

		// Token: 0x04000A67 RID: 2663
		internal readonly Action<object> Callback;

		// Token: 0x04000A68 RID: 2664
		internal readonly object StateForCallback;

		// Token: 0x04000A69 RID: 2665
		internal readonly ExecutionContext TargetExecutionContext;

		// Token: 0x04000A6A RID: 2666
		internal readonly CancellationTokenSource CancellationTokenSource;

		// Token: 0x04000A6B RID: 2667
		private static ContextCallback s_executionContextCallback;

		// Token: 0x02000229 RID: 553
		internal sealed class WithSyncContext : CancellationCallbackInfo
		{
			// Token: 0x06001439 RID: 5177 RVA: 0x00051BD1 File Offset: 0x0004FDD1
			internal WithSyncContext(Action<object> callback, object stateForCallback, ExecutionContext targetExecutionContext, CancellationTokenSource cancellationTokenSource, SynchronizationContext targetSyncContext)
				: base(callback, stateForCallback, targetExecutionContext, cancellationTokenSource)
			{
				this.TargetSyncContext = targetSyncContext;
			}

			// Token: 0x04000A6C RID: 2668
			internal readonly SynchronizationContext TargetSyncContext;
		}
	}
}
