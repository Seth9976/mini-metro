using System;
using System.Runtime.Remoting.Contexts;

namespace System.Runtime.Remoting.Messaging
{
	// Token: 0x0200048A RID: 1162
	internal class ClientContextReplySink : IMessageSink
	{
		// Token: 0x060025B1 RID: 9649 RVA: 0x0009779B File Offset: 0x0009599B
		public ClientContextReplySink(Context ctx, IMessageSink replySink)
		{
			this._replySink = replySink;
			this._context = ctx;
		}

		// Token: 0x060025B2 RID: 9650 RVA: 0x000977B1 File Offset: 0x000959B1
		public IMessage SyncProcessMessage(IMessage msg)
		{
			Context.NotifyGlobalDynamicSinks(false, msg, true, true);
			this._context.NotifyDynamicSinks(false, msg, true, true);
			return this._replySink.SyncProcessMessage(msg);
		}

		// Token: 0x060025B3 RID: 9651 RVA: 0x00032BF0 File Offset: 0x00030DF0
		public IMessageCtrl AsyncProcessMessage(IMessage msg, IMessageSink replySink)
		{
			throw new NotSupportedException();
		}

		// Token: 0x040012DE RID: 4830
		private IMessageSink _replySink;

		// Token: 0x040012DF RID: 4831
		private Context _context;
	}
}
