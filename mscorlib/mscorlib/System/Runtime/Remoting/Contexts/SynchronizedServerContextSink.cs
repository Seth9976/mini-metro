using System;
using System.Runtime.Remoting.Messaging;

namespace System.Runtime.Remoting.Contexts
{
	// Token: 0x02000459 RID: 1113
	internal class SynchronizedServerContextSink : IMessageSink
	{
		// Token: 0x060024E4 RID: 9444 RVA: 0x00094D64 File Offset: 0x00092F64
		public SynchronizedServerContextSink(IMessageSink next, SynchronizationAttribute att)
		{
			this._att = att;
			this._next = next;
		}

		// Token: 0x060024E5 RID: 9445 RVA: 0x00094D7A File Offset: 0x00092F7A
		public IMessageCtrl AsyncProcessMessage(IMessage msg, IMessageSink replySink)
		{
			this._att.AcquireLock();
			replySink = new SynchronizedContextReplySink(replySink, this._att, false);
			return this._next.AsyncProcessMessage(msg, replySink);
		}

		// Token: 0x060024E6 RID: 9446 RVA: 0x00094DA4 File Offset: 0x00092FA4
		public IMessage SyncProcessMessage(IMessage msg)
		{
			this._att.AcquireLock();
			IMessage message;
			try
			{
				message = this._next.SyncProcessMessage(msg);
			}
			finally
			{
				this._att.ReleaseLock();
			}
			return message;
		}

		// Token: 0x04001276 RID: 4726
		private IMessageSink _next;

		// Token: 0x04001277 RID: 4727
		private SynchronizationAttribute _att;
	}
}
