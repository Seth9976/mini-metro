using System;
using System.Runtime.Remoting.Messaging;

namespace System.Runtime.Remoting.Contexts
{
	// Token: 0x02000458 RID: 1112
	internal class SynchronizedClientContextSink : IMessageSink
	{
		// Token: 0x060024E1 RID: 9441 RVA: 0x00094CB6 File Offset: 0x00092EB6
		public SynchronizedClientContextSink(IMessageSink next, SynchronizationAttribute att)
		{
			this._att = att;
			this._next = next;
		}

		// Token: 0x060024E2 RID: 9442 RVA: 0x00094CCC File Offset: 0x00092ECC
		public IMessageCtrl AsyncProcessMessage(IMessage msg, IMessageSink replySink)
		{
			if (this._att.IsReEntrant)
			{
				this._att.ReleaseLock();
				replySink = new SynchronizedContextReplySink(replySink, this._att, true);
			}
			return this._next.AsyncProcessMessage(msg, replySink);
		}

		// Token: 0x060024E3 RID: 9443 RVA: 0x00094D04 File Offset: 0x00092F04
		public IMessage SyncProcessMessage(IMessage msg)
		{
			if (this._att.IsReEntrant)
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
				if (this._att.IsReEntrant)
				{
					this._att.AcquireLock();
				}
			}
			return message;
		}

		// Token: 0x04001274 RID: 4724
		private IMessageSink _next;

		// Token: 0x04001275 RID: 4725
		private SynchronizationAttribute _att;
	}
}
