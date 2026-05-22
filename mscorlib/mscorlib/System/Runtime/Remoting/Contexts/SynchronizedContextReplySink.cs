using System;
using System.Runtime.Remoting.Messaging;

namespace System.Runtime.Remoting.Contexts
{
	// Token: 0x0200045A RID: 1114
	internal class SynchronizedContextReplySink : IMessageSink
	{
		// Token: 0x060024E7 RID: 9447 RVA: 0x00094DE8 File Offset: 0x00092FE8
		public SynchronizedContextReplySink(IMessageSink next, SynchronizationAttribute att, bool newLock)
		{
			this._newLock = newLock;
			this._next = next;
			this._att = att;
		}

		// Token: 0x060024E8 RID: 9448 RVA: 0x00032BF0 File Offset: 0x00030DF0
		public IMessageCtrl AsyncProcessMessage(IMessage msg, IMessageSink replySink)
		{
			throw new NotSupportedException();
		}

		// Token: 0x060024E9 RID: 9449 RVA: 0x00094E08 File Offset: 0x00093008
		public IMessage SyncProcessMessage(IMessage msg)
		{
			if (this._newLock)
			{
				this._att.AcquireLock();
			}
			else
			{
				this._att.ReleaseLock();
			}
			IMessage message;
			try
			{
				message = this._next.SyncProcessMessage(msg);
			}
			finally
			{
				if (this._newLock)
				{
					this._att.ReleaseLock();
				}
			}
			return message;
		}

		// Token: 0x04001278 RID: 4728
		private IMessageSink _next;

		// Token: 0x04001279 RID: 4729
		private bool _newLock;

		// Token: 0x0400127A RID: 4730
		private SynchronizationAttribute _att;
	}
}
