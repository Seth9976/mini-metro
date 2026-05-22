using System;
using System.Threading;

namespace System.Net
{
	// Token: 0x02000524 RID: 1316
	internal class ListenerAsyncResult : IAsyncResult
	{
		// Token: 0x06002351 RID: 9041 RVA: 0x0008D08C File Offset: 0x0008B28C
		public ListenerAsyncResult(AsyncCallback cb, object state)
		{
			this.cb = cb;
			this.state = state;
		}

		// Token: 0x06002352 RID: 9042 RVA: 0x0008D0B0 File Offset: 0x0008B2B0
		internal void Complete(Exception exc)
		{
			if (this.forward != null)
			{
				this.forward.Complete(exc);
				return;
			}
			this.exception = exc;
			if (this.InGet && exc is ObjectDisposedException)
			{
				this.exception = new HttpListenerException(500, "Listener closed");
			}
			object obj = this.locker;
			lock (obj)
			{
				this.completed = true;
				if (this.handle != null)
				{
					this.handle.Set();
				}
				if (this.cb != null)
				{
					ThreadPool.UnsafeQueueUserWorkItem(ListenerAsyncResult.InvokeCB, this);
				}
			}
		}

		// Token: 0x06002353 RID: 9043 RVA: 0x0008D15C File Offset: 0x0008B35C
		private static void InvokeCallback(object o)
		{
			ListenerAsyncResult listenerAsyncResult = (ListenerAsyncResult)o;
			if (listenerAsyncResult.forward != null)
			{
				ListenerAsyncResult.InvokeCallback(listenerAsyncResult.forward);
				return;
			}
			try
			{
				listenerAsyncResult.cb(listenerAsyncResult);
			}
			catch
			{
			}
		}

		// Token: 0x06002354 RID: 9044 RVA: 0x0008D1A8 File Offset: 0x0008B3A8
		internal void Complete(HttpListenerContext context)
		{
			this.Complete(context, false);
		}

		// Token: 0x06002355 RID: 9045 RVA: 0x0008D1B4 File Offset: 0x0008B3B4
		internal void Complete(HttpListenerContext context, bool synch)
		{
			if (this.forward != null)
			{
				this.forward.Complete(context, synch);
				return;
			}
			this.synch = synch;
			this.context = context;
			object obj = this.locker;
			lock (obj)
			{
				AuthenticationSchemes authenticationSchemes = context.Listener.SelectAuthenticationScheme(context);
				if ((authenticationSchemes == AuthenticationSchemes.Basic || context.Listener.AuthenticationSchemes == AuthenticationSchemes.Negotiate) && context.Request.Headers["Authorization"] == null)
				{
					context.Response.StatusCode = 401;
					context.Response.Headers["WWW-Authenticate"] = authenticationSchemes.ToString() + " realm=\"" + context.Listener.Realm + "\"";
					context.Response.OutputStream.Close();
					IAsyncResult asyncResult = context.Listener.BeginGetContext(this.cb, this.state);
					this.forward = (ListenerAsyncResult)asyncResult;
					object obj2 = this.forward.locker;
					lock (obj2)
					{
						if (this.handle != null)
						{
							this.forward.handle = this.handle;
						}
					}
					ListenerAsyncResult listenerAsyncResult = this.forward;
					int num = 0;
					while (listenerAsyncResult.forward != null)
					{
						if (num > 20)
						{
							this.Complete(new HttpListenerException(400, "Too many authentication errors"));
						}
						listenerAsyncResult = listenerAsyncResult.forward;
						num++;
					}
				}
				else
				{
					this.completed = true;
					this.synch = false;
					if (this.handle != null)
					{
						this.handle.Set();
					}
					if (this.cb != null)
					{
						ThreadPool.UnsafeQueueUserWorkItem(ListenerAsyncResult.InvokeCB, this);
					}
				}
			}
		}

		// Token: 0x06002356 RID: 9046 RVA: 0x0008D3AC File Offset: 0x0008B5AC
		internal HttpListenerContext GetContext()
		{
			if (this.forward != null)
			{
				return this.forward.GetContext();
			}
			if (this.exception != null)
			{
				throw this.exception;
			}
			return this.context;
		}

		// Token: 0x17000799 RID: 1945
		// (get) Token: 0x06002357 RID: 9047 RVA: 0x0008D3D7 File Offset: 0x0008B5D7
		public object AsyncState
		{
			get
			{
				if (this.forward != null)
				{
					return this.forward.AsyncState;
				}
				return this.state;
			}
		}

		// Token: 0x1700079A RID: 1946
		// (get) Token: 0x06002358 RID: 9048 RVA: 0x0008D3F4 File Offset: 0x0008B5F4
		public WaitHandle AsyncWaitHandle
		{
			get
			{
				if (this.forward != null)
				{
					return this.forward.AsyncWaitHandle;
				}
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

		// Token: 0x1700079B RID: 1947
		// (get) Token: 0x06002359 RID: 9049 RVA: 0x0008D464 File Offset: 0x0008B664
		public bool CompletedSynchronously
		{
			get
			{
				if (this.forward != null)
				{
					return this.forward.CompletedSynchronously;
				}
				return this.synch;
			}
		}

		// Token: 0x1700079C RID: 1948
		// (get) Token: 0x0600235A RID: 9050 RVA: 0x0008D480 File Offset: 0x0008B680
		public bool IsCompleted
		{
			get
			{
				if (this.forward != null)
				{
					return this.forward.IsCompleted;
				}
				object obj = this.locker;
				bool flag2;
				lock (obj)
				{
					flag2 = this.completed;
				}
				return flag2;
			}
		}

		// Token: 0x04001630 RID: 5680
		private ManualResetEvent handle;

		// Token: 0x04001631 RID: 5681
		private bool synch;

		// Token: 0x04001632 RID: 5682
		private bool completed;

		// Token: 0x04001633 RID: 5683
		private AsyncCallback cb;

		// Token: 0x04001634 RID: 5684
		private object state;

		// Token: 0x04001635 RID: 5685
		private Exception exception;

		// Token: 0x04001636 RID: 5686
		private HttpListenerContext context;

		// Token: 0x04001637 RID: 5687
		private object locker = new object();

		// Token: 0x04001638 RID: 5688
		private ListenerAsyncResult forward;

		// Token: 0x04001639 RID: 5689
		internal bool EndCalled;

		// Token: 0x0400163A RID: 5690
		internal bool InGet;

		// Token: 0x0400163B RID: 5691
		private static WaitCallback InvokeCB = new WaitCallback(ListenerAsyncResult.InvokeCallback);
	}
}
