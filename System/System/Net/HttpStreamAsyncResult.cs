using System;
using System.Threading;

namespace System.Net
{
	// Token: 0x02000517 RID: 1303
	internal class HttpStreamAsyncResult : IAsyncResult
	{
		// Token: 0x0600226F RID: 8815 RVA: 0x000897EA File Offset: 0x000879EA
		public void Complete(Exception e)
		{
			this.Error = e;
			this.Complete();
		}

		// Token: 0x06002270 RID: 8816 RVA: 0x000897FC File Offset: 0x000879FC
		public void Complete()
		{
			object obj = this.locker;
			lock (obj)
			{
				if (!this.completed)
				{
					this.completed = true;
					if (this.handle != null)
					{
						this.handle.Set();
					}
					if (this.Callback != null)
					{
						this.Callback.BeginInvoke(this, null, null);
					}
				}
			}
		}

		// Token: 0x17000747 RID: 1863
		// (get) Token: 0x06002271 RID: 8817 RVA: 0x00089874 File Offset: 0x00087A74
		public object AsyncState
		{
			get
			{
				return this.State;
			}
		}

		// Token: 0x17000748 RID: 1864
		// (get) Token: 0x06002272 RID: 8818 RVA: 0x0008987C File Offset: 0x00087A7C
		public WaitHandle AsyncWaitHandle
		{
			get
			{
				object obj = this.locker;
				lock (obj)
				{
					if (this.handle == null)
					{
						this.handle = new ManualResetEvent(this.completed);
					}
				}
				return this.handle;
			}
		}

		// Token: 0x17000749 RID: 1865
		// (get) Token: 0x06002273 RID: 8819 RVA: 0x000898D8 File Offset: 0x00087AD8
		public bool CompletedSynchronously
		{
			get
			{
				return this.SynchRead == this.Count;
			}
		}

		// Token: 0x1700074A RID: 1866
		// (get) Token: 0x06002274 RID: 8820 RVA: 0x000898E8 File Offset: 0x00087AE8
		public bool IsCompleted
		{
			get
			{
				object obj = this.locker;
				bool flag2;
				lock (obj)
				{
					flag2 = this.completed;
				}
				return flag2;
			}
		}

		// Token: 0x040015A8 RID: 5544
		private object locker = new object();

		// Token: 0x040015A9 RID: 5545
		private ManualResetEvent handle;

		// Token: 0x040015AA RID: 5546
		private bool completed;

		// Token: 0x040015AB RID: 5547
		internal byte[] Buffer;

		// Token: 0x040015AC RID: 5548
		internal int Offset;

		// Token: 0x040015AD RID: 5549
		internal int Count;

		// Token: 0x040015AE RID: 5550
		internal AsyncCallback Callback;

		// Token: 0x040015AF RID: 5551
		internal object State;

		// Token: 0x040015B0 RID: 5552
		internal int SynchRead;

		// Token: 0x040015B1 RID: 5553
		internal Exception Error;
	}
}
