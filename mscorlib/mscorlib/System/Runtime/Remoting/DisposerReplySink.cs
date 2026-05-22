using System;
using System.Runtime.Remoting.Messaging;

namespace System.Runtime.Remoting
{
	// Token: 0x02000430 RID: 1072
	internal class DisposerReplySink : IMessageSink
	{
		// Token: 0x0600240E RID: 9230 RVA: 0x000923F5 File Offset: 0x000905F5
		public DisposerReplySink(IMessageSink next, IDisposable disposable)
		{
			this._next = next;
			this._disposable = disposable;
		}

		// Token: 0x0600240F RID: 9231 RVA: 0x0009240B File Offset: 0x0009060B
		public IMessage SyncProcessMessage(IMessage msg)
		{
			this._disposable.Dispose();
			return this._next.SyncProcessMessage(msg);
		}

		// Token: 0x06002410 RID: 9232 RVA: 0x00032BF0 File Offset: 0x00030DF0
		public IMessageCtrl AsyncProcessMessage(IMessage msg, IMessageSink replySink)
		{
			throw new NotSupportedException();
		}

		// Token: 0x0400121B RID: 4635
		private IMessageSink _next;

		// Token: 0x0400121C RID: 4636
		private IDisposable _disposable;
	}
}
