using System;

namespace System.Threading
{
	// Token: 0x0200025E RID: 606
	internal sealed class QueueUserWorkItemCallback : IThreadPoolWorkItem
	{
		// Token: 0x06001620 RID: 5664 RVA: 0x00056F73 File Offset: 0x00055173
		internal QueueUserWorkItemCallback(WaitCallback waitCallback, object stateObj, bool compressStack, ref StackCrawlMark stackMark)
		{
			this.callback = waitCallback;
			this.state = stateObj;
			if (compressStack && !ExecutionContext.IsFlowSuppressed())
			{
				this.context = ExecutionContext.Capture(ref stackMark, ExecutionContext.CaptureOptions.IgnoreSyncCtx | ExecutionContext.CaptureOptions.OptimizeDefaultCase);
			}
		}

		// Token: 0x06001621 RID: 5665 RVA: 0x00056FA1 File Offset: 0x000551A1
		internal QueueUserWorkItemCallback(WaitCallback waitCallback, object stateObj, ExecutionContext ec)
		{
			this.callback = waitCallback;
			this.state = stateObj;
			this.context = ec;
		}

		// Token: 0x06001622 RID: 5666 RVA: 0x00056FBE File Offset: 0x000551BE
		void IThreadPoolWorkItem.ExecuteWorkItem()
		{
			if (this.context == null)
			{
				WaitCallback waitCallback = this.callback;
				this.callback = null;
				waitCallback(this.state);
				return;
			}
			ExecutionContext.Run(this.context, QueueUserWorkItemCallback.ccb, this, true);
		}

		// Token: 0x06001623 RID: 5667 RVA: 0x00002BF5 File Offset: 0x00000DF5
		void IThreadPoolWorkItem.MarkAborted(ThreadAbortException tae)
		{
		}

		// Token: 0x06001624 RID: 5668 RVA: 0x00056FF4 File Offset: 0x000551F4
		private static void WaitCallback_Context(object state)
		{
			QueueUserWorkItemCallback queueUserWorkItemCallback = (QueueUserWorkItemCallback)state;
			queueUserWorkItemCallback.callback(queueUserWorkItemCallback.state);
		}

		// Token: 0x04000B1A RID: 2842
		private WaitCallback callback;

		// Token: 0x04000B1B RID: 2843
		private ExecutionContext context;

		// Token: 0x04000B1C RID: 2844
		private object state;

		// Token: 0x04000B1D RID: 2845
		internal static ContextCallback ccb = new ContextCallback(QueueUserWorkItemCallback.WaitCallback_Context);
	}
}
