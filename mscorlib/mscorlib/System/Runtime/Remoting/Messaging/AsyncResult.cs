using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;

namespace System.Runtime.Remoting.Messaging
{
	/// <summary>Encapsulates the results of an asynchronous operation on a delegate.</summary>
	// Token: 0x02000482 RID: 1154
	[ComVisible(true)]
	[StructLayout(0)]
	public class AsyncResult : IAsyncResult, IMessageSink, IThreadPoolWorkItem
	{
		// Token: 0x0600257C RID: 9596 RVA: 0x00003C4D File Offset: 0x00001E4D
		internal AsyncResult()
		{
		}

		/// <summary>Gets the object provided as the last parameter of a BeginInvoke method call.</summary>
		/// <returns>The object provided as the last parameter of a BeginInvoke method call.</returns>
		// Token: 0x170004CC RID: 1228
		// (get) Token: 0x0600257D RID: 9597 RVA: 0x00096944 File Offset: 0x00094B44
		public virtual object AsyncState
		{
			get
			{
				return this.async_state;
			}
		}

		/// <summary>Gets a <see cref="T:System.Threading.WaitHandle" /> that encapsulates Win32 synchronization handles, and allows the implementation of various synchronization schemes.</summary>
		/// <returns>A <see cref="T:System.Threading.WaitHandle" /> that encapsulates Win32 synchronization handles, and allows the implementation of various synchronization schemes.</returns>
		// Token: 0x170004CD RID: 1229
		// (get) Token: 0x0600257E RID: 9598 RVA: 0x0009694C File Offset: 0x00094B4C
		public virtual WaitHandle AsyncWaitHandle
		{
			get
			{
				WaitHandle waitHandle;
				lock (this)
				{
					if (this.handle == null)
					{
						this.handle = new ManualResetEvent(this.completed);
					}
					waitHandle = this.handle;
				}
				return waitHandle;
			}
		}

		/// <summary>Gets a value indicating whether the BeginInvoke call completed synchronously.</summary>
		/// <returns>true if the BeginInvoke call completed synchronously; otherwise, false.</returns>
		// Token: 0x170004CE RID: 1230
		// (get) Token: 0x0600257F RID: 9599 RVA: 0x000969A4 File Offset: 0x00094BA4
		public virtual bool CompletedSynchronously
		{
			get
			{
				return this.sync_completed;
			}
		}

		/// <summary>Gets a value indicating whether the server has completed the call.</summary>
		/// <returns>true after the server has completed the call; otherwise, false.</returns>
		// Token: 0x170004CF RID: 1231
		// (get) Token: 0x06002580 RID: 9600 RVA: 0x000969AC File Offset: 0x00094BAC
		public virtual bool IsCompleted
		{
			get
			{
				return this.completed;
			}
		}

		/// <summary>Gets or sets a value indicating whether EndInvoke has been called on the current <see cref="T:System.Runtime.Remoting.Messaging.AsyncResult" />.</summary>
		/// <returns>true if EndInvoke has been called on the current <see cref="T:System.Runtime.Remoting.Messaging.AsyncResult" />; otherwise, false.</returns>
		// Token: 0x170004D0 RID: 1232
		// (get) Token: 0x06002581 RID: 9601 RVA: 0x000969B4 File Offset: 0x00094BB4
		// (set) Token: 0x06002582 RID: 9602 RVA: 0x000969BC File Offset: 0x00094BBC
		public bool EndInvokeCalled
		{
			get
			{
				return this.endinvoke_called;
			}
			set
			{
				this.endinvoke_called = value;
			}
		}

		/// <summary>Gets the delegate object on which the asynchronous call was invoked.</summary>
		/// <returns>The delegate object on which the asynchronous call was invoked.</returns>
		// Token: 0x170004D1 RID: 1233
		// (get) Token: 0x06002583 RID: 9603 RVA: 0x000969C5 File Offset: 0x00094BC5
		public virtual object AsyncDelegate
		{
			get
			{
				return this.async_delegate;
			}
		}

		/// <summary>Gets the next message sink in the sink chain.</summary>
		/// <returns>An <see cref="T:System.Runtime.Remoting.Messaging.IMessageSink" /> interface that represents the next message sink in the sink chain.</returns>
		// Token: 0x170004D2 RID: 1234
		// (get) Token: 0x06002584 RID: 9604 RVA: 0x0000823E File Offset: 0x0000643E
		public IMessageSink NextSink
		{
			get
			{
				return null;
			}
		}

		/// <summary>Implements the <see cref="T:System.Runtime.Remoting.Messaging.IMessageSink" /> interface.</summary>
		/// <returns>No value is returned.</returns>
		/// <param name="msg">The request <see cref="T:System.Runtime.Remoting.Messaging.IMessage" /> interface. </param>
		/// <param name="replySink">The response <see cref="T:System.Runtime.Remoting.Messaging.IMessageSink" /> interface. </param>
		// Token: 0x06002585 RID: 9605 RVA: 0x00032BF0 File Offset: 0x00030DF0
		public virtual IMessageCtrl AsyncProcessMessage(IMessage msg, IMessageSink replySink)
		{
			throw new NotSupportedException();
		}

		/// <summary>Gets the response message for the asynchronous call.</summary>
		/// <returns>A remoting message that should represent a response to a method call on a remote object.</returns>
		// Token: 0x06002586 RID: 9606 RVA: 0x000969CD File Offset: 0x00094BCD
		public virtual IMessage GetReplyMessage()
		{
			return this.reply_message;
		}

		/// <summary>Sets an <see cref="T:System.Runtime.Remoting.Messaging.IMessageCtrl" /> for the current remote method call, which provides a way to control asynchronous messages after they have been dispatched.</summary>
		/// <param name="mc">The <see cref="T:System.Runtime.Remoting.Messaging.IMessageCtrl" /> for the current remote method call. </param>
		// Token: 0x06002587 RID: 9607 RVA: 0x000969D5 File Offset: 0x00094BD5
		public virtual void SetMessageCtrl(IMessageCtrl mc)
		{
			this.message_ctrl = mc;
		}

		// Token: 0x06002588 RID: 9608 RVA: 0x000969DE File Offset: 0x00094BDE
		internal void SetCompletedSynchronously(bool completed)
		{
			this.sync_completed = completed;
		}

		// Token: 0x06002589 RID: 9609 RVA: 0x000969E8 File Offset: 0x00094BE8
		internal IMessage EndInvoke()
		{
			lock (this)
			{
				if (this.completed)
				{
					return this.reply_message;
				}
			}
			this.AsyncWaitHandle.WaitOne();
			return this.reply_message;
		}

		/// <summary>Synchronously processes a response message returned by a method call on a remote object.</summary>
		/// <returns>Returns null.</returns>
		/// <param name="msg">A response message to a method call on a remote object.</param>
		// Token: 0x0600258A RID: 9610 RVA: 0x00096A44 File Offset: 0x00094C44
		public virtual IMessage SyncProcessMessage(IMessage msg)
		{
			this.reply_message = msg;
			lock (this)
			{
				this.completed = true;
				if (this.handle != null)
				{
					((ManualResetEvent)this.AsyncWaitHandle).Set();
				}
			}
			if (this.async_callback != null)
			{
				((AsyncCallback)this.async_callback)(this);
			}
			return null;
		}

		// Token: 0x170004D3 RID: 1235
		// (get) Token: 0x0600258B RID: 9611 RVA: 0x00096ABC File Offset: 0x00094CBC
		// (set) Token: 0x0600258C RID: 9612 RVA: 0x00096AC4 File Offset: 0x00094CC4
		internal MonoMethodMessage CallMessage
		{
			get
			{
				return this.call_message;
			}
			set
			{
				this.call_message = value;
			}
		}

		// Token: 0x0600258D RID: 9613 RVA: 0x00096ACD File Offset: 0x00094CCD
		void IThreadPoolWorkItem.ExecuteWorkItem()
		{
			this.Invoke();
		}

		// Token: 0x0600258E RID: 9614 RVA: 0x00002BF5 File Offset: 0x00000DF5
		void IThreadPoolWorkItem.MarkAborted(ThreadAbortException tae)
		{
		}

		// Token: 0x0600258F RID: 9615
		[MethodImpl(MethodImplOptions.InternalCall)]
		internal extern object Invoke();

		// Token: 0x040012BB RID: 4795
		private object async_state;

		// Token: 0x040012BC RID: 4796
		private WaitHandle handle;

		// Token: 0x040012BD RID: 4797
		private object async_delegate;

		// Token: 0x040012BE RID: 4798
		private IntPtr data;

		// Token: 0x040012BF RID: 4799
		private object object_data;

		// Token: 0x040012C0 RID: 4800
		private bool sync_completed;

		// Token: 0x040012C1 RID: 4801
		private bool completed;

		// Token: 0x040012C2 RID: 4802
		private bool endinvoke_called;

		// Token: 0x040012C3 RID: 4803
		private object async_callback;

		// Token: 0x040012C4 RID: 4804
		private ExecutionContext current;

		// Token: 0x040012C5 RID: 4805
		private ExecutionContext original;

		// Token: 0x040012C6 RID: 4806
		private long add_time;

		// Token: 0x040012C7 RID: 4807
		private MonoMethodMessage call_message;

		// Token: 0x040012C8 RID: 4808
		private IMessageCtrl message_ctrl;

		// Token: 0x040012C9 RID: 4809
		private IMessage reply_message;

		// Token: 0x040012CA RID: 4810
		private WaitCallback orig_cb;
	}
}
