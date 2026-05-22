using System;
using System.Diagnostics;
using System.Threading;

namespace System.Net
{
	// Token: 0x020004B0 RID: 1200
	internal class LazyAsyncResult : IAsyncResult
	{
		// Token: 0x17000663 RID: 1635
		// (get) Token: 0x06001EDE RID: 7902 RVA: 0x0007BDF4 File Offset: 0x00079FF4
		private static LazyAsyncResult.ThreadContext CurrentThreadContext
		{
			get
			{
				LazyAsyncResult.ThreadContext threadContext = LazyAsyncResult.t_ThreadContext;
				if (threadContext == null)
				{
					threadContext = new LazyAsyncResult.ThreadContext();
					LazyAsyncResult.t_ThreadContext = threadContext;
				}
				return threadContext;
			}
		}

		// Token: 0x06001EDF RID: 7903 RVA: 0x0007BE17 File Offset: 0x0007A017
		internal LazyAsyncResult(object myObject, object myState, AsyncCallback myCallBack)
		{
			this.m_AsyncObject = myObject;
			this.m_AsyncState = myState;
			this.m_AsyncCallback = myCallBack;
			this.m_Result = DBNull.Value;
		}

		// Token: 0x06001EE0 RID: 7904 RVA: 0x0007BE3F File Offset: 0x0007A03F
		internal LazyAsyncResult(object myObject, object myState, AsyncCallback myCallBack, object result)
		{
			this.m_AsyncObject = myObject;
			this.m_AsyncState = myState;
			this.m_AsyncCallback = myCallBack;
			this.m_Result = result;
			this.m_IntCompleted = 1;
			if (this.m_AsyncCallback != null)
			{
				this.m_AsyncCallback(this);
			}
		}

		// Token: 0x17000664 RID: 1636
		// (get) Token: 0x06001EE1 RID: 7905 RVA: 0x0007BE7F File Offset: 0x0007A07F
		internal object AsyncObject
		{
			get
			{
				return this.m_AsyncObject;
			}
		}

		// Token: 0x17000665 RID: 1637
		// (get) Token: 0x06001EE2 RID: 7906 RVA: 0x0007BE87 File Offset: 0x0007A087
		public object AsyncState
		{
			get
			{
				return this.m_AsyncState;
			}
		}

		// Token: 0x17000666 RID: 1638
		// (get) Token: 0x06001EE3 RID: 7907 RVA: 0x0007BE8F File Offset: 0x0007A08F
		// (set) Token: 0x06001EE4 RID: 7908 RVA: 0x0007BE97 File Offset: 0x0007A097
		protected AsyncCallback AsyncCallback
		{
			get
			{
				return this.m_AsyncCallback;
			}
			set
			{
				this.m_AsyncCallback = value;
			}
		}

		// Token: 0x17000667 RID: 1639
		// (get) Token: 0x06001EE5 RID: 7909 RVA: 0x0007BEA0 File Offset: 0x0007A0A0
		public WaitHandle AsyncWaitHandle
		{
			get
			{
				this.m_UserEvent = true;
				if (this.m_IntCompleted == 0)
				{
					Interlocked.CompareExchange(ref this.m_IntCompleted, int.MinValue, 0);
				}
				ManualResetEvent manualResetEvent = (ManualResetEvent)this.m_Event;
				while (manualResetEvent == null)
				{
					this.LazilyCreateEvent(out manualResetEvent);
				}
				return manualResetEvent;
			}
		}

		// Token: 0x06001EE6 RID: 7910 RVA: 0x0007BEEC File Offset: 0x0007A0EC
		private bool LazilyCreateEvent(out ManualResetEvent waitHandle)
		{
			waitHandle = new ManualResetEvent(false);
			bool flag;
			try
			{
				if (Interlocked.CompareExchange(ref this.m_Event, waitHandle, null) == null)
				{
					if (this.InternalPeekCompleted)
					{
						waitHandle.Set();
					}
					flag = true;
				}
				else
				{
					waitHandle.Close();
					waitHandle = (ManualResetEvent)this.m_Event;
					flag = false;
				}
			}
			catch
			{
				this.m_Event = null;
				if (waitHandle != null)
				{
					waitHandle.Close();
				}
				throw;
			}
			return flag;
		}

		// Token: 0x06001EE7 RID: 7911 RVA: 0x0000306C File Offset: 0x0000126C
		[Conditional("DEBUG")]
		protected void DebugProtectState(bool protect)
		{
		}

		// Token: 0x17000668 RID: 1640
		// (get) Token: 0x06001EE8 RID: 7912 RVA: 0x0007BF64 File Offset: 0x0007A164
		public bool CompletedSynchronously
		{
			get
			{
				int num = this.m_IntCompleted;
				if (num == 0)
				{
					num = Interlocked.CompareExchange(ref this.m_IntCompleted, int.MinValue, 0);
				}
				return num > 0;
			}
		}

		// Token: 0x17000669 RID: 1641
		// (get) Token: 0x06001EE9 RID: 7913 RVA: 0x0007BF94 File Offset: 0x0007A194
		public bool IsCompleted
		{
			get
			{
				int num = this.m_IntCompleted;
				if (num == 0)
				{
					num = Interlocked.CompareExchange(ref this.m_IntCompleted, int.MinValue, 0);
				}
				return (num & int.MaxValue) != 0;
			}
		}

		// Token: 0x1700066A RID: 1642
		// (get) Token: 0x06001EEA RID: 7914 RVA: 0x0007BFC7 File Offset: 0x0007A1C7
		internal bool InternalPeekCompleted
		{
			get
			{
				return (this.m_IntCompleted & int.MaxValue) != 0;
			}
		}

		// Token: 0x1700066B RID: 1643
		// (get) Token: 0x06001EEB RID: 7915 RVA: 0x0007BFD8 File Offset: 0x0007A1D8
		// (set) Token: 0x06001EEC RID: 7916 RVA: 0x0007BFEF File Offset: 0x0007A1EF
		internal object Result
		{
			get
			{
				if (this.m_Result != DBNull.Value)
				{
					return this.m_Result;
				}
				return null;
			}
			set
			{
				this.m_Result = value;
			}
		}

		// Token: 0x1700066C RID: 1644
		// (get) Token: 0x06001EED RID: 7917 RVA: 0x0007BFF8 File Offset: 0x0007A1F8
		// (set) Token: 0x06001EEE RID: 7918 RVA: 0x0007C000 File Offset: 0x0007A200
		internal bool EndCalled
		{
			get
			{
				return this.m_EndCalled;
			}
			set
			{
				this.m_EndCalled = value;
			}
		}

		// Token: 0x1700066D RID: 1645
		// (get) Token: 0x06001EEF RID: 7919 RVA: 0x0007C009 File Offset: 0x0007A209
		// (set) Token: 0x06001EF0 RID: 7920 RVA: 0x0007C011 File Offset: 0x0007A211
		internal int ErrorCode
		{
			get
			{
				return this.m_ErrorCode;
			}
			set
			{
				this.m_ErrorCode = value;
			}
		}

		// Token: 0x06001EF1 RID: 7921 RVA: 0x0007C01C File Offset: 0x0007A21C
		protected void ProtectedInvokeCallback(object result, IntPtr userToken)
		{
			if (result == DBNull.Value)
			{
				throw new ArgumentNullException("result");
			}
			if ((this.m_IntCompleted & 2147483647) == 0 && (Interlocked.Increment(ref this.m_IntCompleted) & 2147483647) == 1)
			{
				if (this.m_Result == DBNull.Value)
				{
					this.m_Result = result;
				}
				ManualResetEvent manualResetEvent = (ManualResetEvent)this.m_Event;
				if (manualResetEvent != null)
				{
					try
					{
						manualResetEvent.Set();
					}
					catch (ObjectDisposedException)
					{
					}
				}
				this.Complete(userToken);
			}
		}

		// Token: 0x06001EF2 RID: 7922 RVA: 0x0007C0A4 File Offset: 0x0007A2A4
		internal void InvokeCallback(object result)
		{
			this.ProtectedInvokeCallback(result, IntPtr.Zero);
		}

		// Token: 0x06001EF3 RID: 7923 RVA: 0x0007C0B2 File Offset: 0x0007A2B2
		internal void InvokeCallback()
		{
			this.ProtectedInvokeCallback(null, IntPtr.Zero);
		}

		// Token: 0x06001EF4 RID: 7924 RVA: 0x0007C0C0 File Offset: 0x0007A2C0
		protected virtual void Complete(IntPtr userToken)
		{
			bool flag = false;
			LazyAsyncResult.ThreadContext currentThreadContext = LazyAsyncResult.CurrentThreadContext;
			try
			{
				currentThreadContext.m_NestedIOCount++;
				if (this.m_AsyncCallback != null)
				{
					if (currentThreadContext.m_NestedIOCount >= 50)
					{
						ThreadPool.QueueUserWorkItem(new WaitCallback(this.WorkerThreadComplete));
						flag = true;
					}
					else
					{
						this.m_AsyncCallback(this);
					}
				}
			}
			finally
			{
				currentThreadContext.m_NestedIOCount--;
				if (!flag)
				{
					this.Cleanup();
				}
			}
		}

		// Token: 0x06001EF5 RID: 7925 RVA: 0x0007C144 File Offset: 0x0007A344
		private void WorkerThreadComplete(object state)
		{
			try
			{
				this.m_AsyncCallback(this);
			}
			finally
			{
				this.Cleanup();
			}
		}

		// Token: 0x06001EF6 RID: 7926 RVA: 0x0000306C File Offset: 0x0000126C
		protected virtual void Cleanup()
		{
		}

		// Token: 0x06001EF7 RID: 7927 RVA: 0x0007C178 File Offset: 0x0007A378
		internal object InternalWaitForCompletion()
		{
			return this.WaitForCompletion(true);
		}

		// Token: 0x06001EF8 RID: 7928 RVA: 0x0007C184 File Offset: 0x0007A384
		private object WaitForCompletion(bool snap)
		{
			ManualResetEvent manualResetEvent = null;
			bool flag = false;
			if (!(snap ? this.IsCompleted : this.InternalPeekCompleted))
			{
				manualResetEvent = (ManualResetEvent)this.m_Event;
				if (manualResetEvent == null)
				{
					flag = this.LazilyCreateEvent(out manualResetEvent);
				}
			}
			if (manualResetEvent == null)
			{
				goto IL_0073;
			}
			try
			{
				manualResetEvent.WaitOne(-1, false);
				goto IL_0073;
			}
			catch (ObjectDisposedException)
			{
				goto IL_0073;
			}
			finally
			{
				if (flag && !this.m_UserEvent)
				{
					ManualResetEvent manualResetEvent2 = (ManualResetEvent)this.m_Event;
					this.m_Event = null;
					if (!this.m_UserEvent)
					{
						manualResetEvent2.Close();
					}
				}
			}
			IL_006D:
			Thread.SpinWait(1);
			IL_0073:
			if (this.m_Result != DBNull.Value)
			{
				return this.m_Result;
			}
			goto IL_006D;
		}

		// Token: 0x06001EF9 RID: 7929 RVA: 0x0007C234 File Offset: 0x0007A434
		internal void InternalCleanup()
		{
			if ((this.m_IntCompleted & 2147483647) == 0 && (Interlocked.Increment(ref this.m_IntCompleted) & 2147483647) == 1)
			{
				this.m_Result = null;
				this.Cleanup();
			}
		}

		// Token: 0x040013C5 RID: 5061
		private const int c_HighBit = -2147483648;

		// Token: 0x040013C6 RID: 5062
		private const int c_ForceAsyncCount = 50;

		// Token: 0x040013C7 RID: 5063
		[ThreadStatic]
		private static LazyAsyncResult.ThreadContext t_ThreadContext;

		// Token: 0x040013C8 RID: 5064
		private object m_AsyncObject;

		// Token: 0x040013C9 RID: 5065
		private object m_AsyncState;

		// Token: 0x040013CA RID: 5066
		private AsyncCallback m_AsyncCallback;

		// Token: 0x040013CB RID: 5067
		private object m_Result;

		// Token: 0x040013CC RID: 5068
		private int m_ErrorCode;

		// Token: 0x040013CD RID: 5069
		private int m_IntCompleted;

		// Token: 0x040013CE RID: 5070
		private bool m_EndCalled;

		// Token: 0x040013CF RID: 5071
		private bool m_UserEvent;

		// Token: 0x040013D0 RID: 5072
		private object m_Event;

		// Token: 0x020004B1 RID: 1201
		private class ThreadContext
		{
			// Token: 0x040013D1 RID: 5073
			internal int m_NestedIOCount;
		}
	}
}
