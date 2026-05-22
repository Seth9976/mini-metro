using System;
using System.Threading;

namespace System.IO
{
	// Token: 0x020007B2 RID: 1970
	internal class FileStreamAsyncResult : IAsyncResult
	{
		// Token: 0x0600403A RID: 16442 RVA: 0x000F35E3 File Offset: 0x000F17E3
		public FileStreamAsyncResult(AsyncCallback cb, object state)
		{
			this.state = state;
			this.realcb = cb;
			if (this.realcb != null)
			{
				this.cb = new AsyncCallback(FileStreamAsyncResult.CBWrapper);
			}
			this.wh = new ManualResetEvent(false);
		}

		// Token: 0x0600403B RID: 16443 RVA: 0x000F361F File Offset: 0x000F181F
		private static void CBWrapper(IAsyncResult ares)
		{
			((FileStreamAsyncResult)ares).realcb.BeginInvoke(ares, null, null);
		}

		// Token: 0x17000A7D RID: 2685
		// (get) Token: 0x0600403C RID: 16444 RVA: 0x000F3635 File Offset: 0x000F1835
		public object AsyncState
		{
			get
			{
				return this.state;
			}
		}

		// Token: 0x17000A7E RID: 2686
		// (get) Token: 0x0600403D RID: 16445 RVA: 0x000F363D File Offset: 0x000F183D
		public bool CompletedSynchronously
		{
			get
			{
				return this.completedSynch;
			}
		}

		// Token: 0x17000A7F RID: 2687
		// (get) Token: 0x0600403E RID: 16446 RVA: 0x000F3645 File Offset: 0x000F1845
		public WaitHandle AsyncWaitHandle
		{
			get
			{
				return this.wh;
			}
		}

		// Token: 0x17000A80 RID: 2688
		// (get) Token: 0x0600403F RID: 16447 RVA: 0x000F364D File Offset: 0x000F184D
		public bool IsCompleted
		{
			get
			{
				return this.completed;
			}
		}

		// Token: 0x04002177 RID: 8567
		private object state;

		// Token: 0x04002178 RID: 8568
		private bool completed;

		// Token: 0x04002179 RID: 8569
		private ManualResetEvent wh;

		// Token: 0x0400217A RID: 8570
		private AsyncCallback cb;

		// Token: 0x0400217B RID: 8571
		private bool completedSynch;

		// Token: 0x0400217C RID: 8572
		public int Count;

		// Token: 0x0400217D RID: 8573
		public int OriginalCount;

		// Token: 0x0400217E RID: 8574
		public int BytesRead;

		// Token: 0x0400217F RID: 8575
		private AsyncCallback realcb;
	}
}
