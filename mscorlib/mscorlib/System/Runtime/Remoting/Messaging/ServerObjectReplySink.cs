using System;

namespace System.Runtime.Remoting.Messaging
{
	// Token: 0x020004A8 RID: 1192
	internal class ServerObjectReplySink : IMessageSink
	{
		// Token: 0x06002696 RID: 9878 RVA: 0x00099DAD File Offset: 0x00097FAD
		public ServerObjectReplySink(ServerIdentity identity, IMessageSink replySink)
		{
			this._replySink = replySink;
			this._identity = identity;
		}

		// Token: 0x06002697 RID: 9879 RVA: 0x00099DC3 File Offset: 0x00097FC3
		public IMessage SyncProcessMessage(IMessage msg)
		{
			this._identity.NotifyServerDynamicSinks(false, msg, true, true);
			return this._replySink.SyncProcessMessage(msg);
		}

		// Token: 0x06002698 RID: 9880 RVA: 0x00032BF0 File Offset: 0x00030DF0
		public IMessageCtrl AsyncProcessMessage(IMessage msg, IMessageSink replySink)
		{
			throw new NotSupportedException();
		}

		// Token: 0x04001336 RID: 4918
		private IMessageSink _replySink;

		// Token: 0x04001337 RID: 4919
		private ServerIdentity _identity;
	}
}
