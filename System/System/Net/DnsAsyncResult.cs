using System;
using System.Threading;

namespace System.Net
{
	// Token: 0x02000501 RID: 1281
	internal class DnsAsyncResult : IAsyncResult
	{
		// Token: 0x06002150 RID: 8528 RVA: 0x00084FB2 File Offset: 0x000831B2
		public DnsAsyncResult(AsyncCallback cb, object state)
		{
			this.callback = cb;
			this.state = state;
		}

		// Token: 0x06002151 RID: 8529 RVA: 0x00084FC8 File Offset: 0x000831C8
		public void SetCompleted(bool synch, IPHostEntry entry, Exception e)
		{
			this.synch = synch;
			this.entry = entry;
			this.exc = e;
			lock (this)
			{
				if (this.is_completed)
				{
					return;
				}
				this.is_completed = true;
				if (this.handle != null)
				{
					this.handle.Set();
				}
			}
			if (this.callback != null)
			{
				ThreadPool.QueueUserWorkItem(DnsAsyncResult.internal_cb, this);
			}
		}

		// Token: 0x06002152 RID: 8530 RVA: 0x0008504C File Offset: 0x0008324C
		public void SetCompleted(bool synch, Exception e)
		{
			this.SetCompleted(synch, null, e);
		}

		// Token: 0x06002153 RID: 8531 RVA: 0x00085057 File Offset: 0x00083257
		public void SetCompleted(bool synch, IPHostEntry entry)
		{
			this.SetCompleted(synch, entry, null);
		}

		// Token: 0x06002154 RID: 8532 RVA: 0x00085064 File Offset: 0x00083264
		private static void CB(object _this)
		{
			DnsAsyncResult dnsAsyncResult = (DnsAsyncResult)_this;
			dnsAsyncResult.callback(dnsAsyncResult);
		}

		// Token: 0x170006EC RID: 1772
		// (get) Token: 0x06002155 RID: 8533 RVA: 0x00085084 File Offset: 0x00083284
		public object AsyncState
		{
			get
			{
				return this.state;
			}
		}

		// Token: 0x170006ED RID: 1773
		// (get) Token: 0x06002156 RID: 8534 RVA: 0x0008508C File Offset: 0x0008328C
		public WaitHandle AsyncWaitHandle
		{
			get
			{
				lock (this)
				{
					if (this.handle == null)
					{
						this.handle = new ManualResetEvent(this.is_completed);
					}
				}
				return this.handle;
			}
		}

		// Token: 0x170006EE RID: 1774
		// (get) Token: 0x06002157 RID: 8535 RVA: 0x000850E0 File Offset: 0x000832E0
		public Exception Exception
		{
			get
			{
				return this.exc;
			}
		}

		// Token: 0x170006EF RID: 1775
		// (get) Token: 0x06002158 RID: 8536 RVA: 0x000850E8 File Offset: 0x000832E8
		public IPHostEntry HostEntry
		{
			get
			{
				return this.entry;
			}
		}

		// Token: 0x170006F0 RID: 1776
		// (get) Token: 0x06002159 RID: 8537 RVA: 0x000850F0 File Offset: 0x000832F0
		public bool CompletedSynchronously
		{
			get
			{
				return this.synch;
			}
		}

		// Token: 0x170006F1 RID: 1777
		// (get) Token: 0x0600215A RID: 8538 RVA: 0x000850F8 File Offset: 0x000832F8
		public bool IsCompleted
		{
			get
			{
				bool flag2;
				lock (this)
				{
					flag2 = this.is_completed;
				}
				return flag2;
			}
		}

		// Token: 0x0400151C RID: 5404
		private static WaitCallback internal_cb = new WaitCallback(DnsAsyncResult.CB);

		// Token: 0x0400151D RID: 5405
		private ManualResetEvent handle;

		// Token: 0x0400151E RID: 5406
		private bool synch;

		// Token: 0x0400151F RID: 5407
		private bool is_completed;

		// Token: 0x04001520 RID: 5408
		private AsyncCallback callback;

		// Token: 0x04001521 RID: 5409
		private object state;

		// Token: 0x04001522 RID: 5410
		private IPHostEntry entry;

		// Token: 0x04001523 RID: 5411
		private Exception exc;
	}
}
