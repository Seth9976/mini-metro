using System;
using System.Runtime.InteropServices;
using System.Threading;

namespace System
{
	// Token: 0x02000118 RID: 280
	[StructLayout(0)]
	internal class IOSelectorJob : IThreadPoolWorkItem
	{
		// Token: 0x0600056F RID: 1391 RVA: 0x0001C3FC File Offset: 0x0001A5FC
		public IOSelectorJob(IOOperation operation, IOAsyncCallback callback, IOAsyncResult state)
		{
			this.operation = operation;
			this.callback = callback;
			this.state = state;
		}

		// Token: 0x06000570 RID: 1392 RVA: 0x0001C419 File Offset: 0x0001A619
		void IThreadPoolWorkItem.ExecuteWorkItem()
		{
			this.callback(this.state);
		}

		// Token: 0x06000571 RID: 1393 RVA: 0x0000306C File Offset: 0x0000126C
		void IThreadPoolWorkItem.MarkAborted(ThreadAbortException tae)
		{
		}

		// Token: 0x06000572 RID: 1394 RVA: 0x0001C42C File Offset: 0x0001A62C
		public void MarkDisposed()
		{
			this.state.CompleteDisposed();
		}

		// Token: 0x0400050B RID: 1291
		private IOOperation operation;

		// Token: 0x0400050C RID: 1292
		private IOAsyncCallback callback;

		// Token: 0x0400050D RID: 1293
		private IOAsyncResult state;
	}
}
