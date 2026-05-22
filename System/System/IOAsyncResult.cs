using System;
using System.Runtime.InteropServices;
using System.Threading;

namespace System
{
	// Token: 0x02000117 RID: 279
	[StructLayout(0)]
	internal abstract class IOAsyncResult : IAsyncResult
	{
		// Token: 0x06000564 RID: 1380 RVA: 0x000027B1 File Offset: 0x000009B1
		protected IOAsyncResult()
		{
		}

		// Token: 0x06000565 RID: 1381 RVA: 0x0001C2DB File Offset: 0x0001A4DB
		protected void Init(AsyncCallback async_callback, object async_state)
		{
			this.async_callback = async_callback;
			this.async_state = async_state;
			this.completed = false;
			this.completed_synchronously = false;
			if (this.wait_handle != null)
			{
				this.wait_handle.Reset();
			}
		}

		// Token: 0x06000566 RID: 1382 RVA: 0x0001C30D File Offset: 0x0001A50D
		protected IOAsyncResult(AsyncCallback async_callback, object async_state)
		{
			this.async_callback = async_callback;
			this.async_state = async_state;
		}

		// Token: 0x170000EA RID: 234
		// (get) Token: 0x06000567 RID: 1383 RVA: 0x0001C323 File Offset: 0x0001A523
		public AsyncCallback AsyncCallback
		{
			get
			{
				return this.async_callback;
			}
		}

		// Token: 0x170000EB RID: 235
		// (get) Token: 0x06000568 RID: 1384 RVA: 0x0001C32B File Offset: 0x0001A52B
		public object AsyncState
		{
			get
			{
				return this.async_state;
			}
		}

		// Token: 0x170000EC RID: 236
		// (get) Token: 0x06000569 RID: 1385 RVA: 0x0001C334 File Offset: 0x0001A534
		public WaitHandle AsyncWaitHandle
		{
			get
			{
				WaitHandle waitHandle;
				lock (this)
				{
					if (this.wait_handle == null)
					{
						this.wait_handle = new ManualResetEvent(this.completed);
					}
					waitHandle = this.wait_handle;
				}
				return waitHandle;
			}
		}

		// Token: 0x170000ED RID: 237
		// (get) Token: 0x0600056A RID: 1386 RVA: 0x0001C38C File Offset: 0x0001A58C
		// (set) Token: 0x0600056B RID: 1387 RVA: 0x0001C394 File Offset: 0x0001A594
		public bool CompletedSynchronously
		{
			get
			{
				return this.completed_synchronously;
			}
			protected set
			{
				this.completed_synchronously = value;
			}
		}

		// Token: 0x170000EE RID: 238
		// (get) Token: 0x0600056C RID: 1388 RVA: 0x0001C39D File Offset: 0x0001A59D
		// (set) Token: 0x0600056D RID: 1389 RVA: 0x0001C3A8 File Offset: 0x0001A5A8
		public bool IsCompleted
		{
			get
			{
				return this.completed;
			}
			protected set
			{
				this.completed = value;
				lock (this)
				{
					if (value && this.wait_handle != null)
					{
						this.wait_handle.Set();
					}
				}
			}
		}

		// Token: 0x0600056E RID: 1390
		internal abstract void CompleteDisposed();

		// Token: 0x04000506 RID: 1286
		private AsyncCallback async_callback;

		// Token: 0x04000507 RID: 1287
		private object async_state;

		// Token: 0x04000508 RID: 1288
		private ManualResetEvent wait_handle;

		// Token: 0x04000509 RID: 1289
		private bool completed_synchronously;

		// Token: 0x0400050A RID: 1290
		private bool completed;
	}
}
