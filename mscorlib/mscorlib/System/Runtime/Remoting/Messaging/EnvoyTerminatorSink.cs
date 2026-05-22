using System;
using System.Threading;

namespace System.Runtime.Remoting.Messaging
{
	// Token: 0x0200048E RID: 1166
	[Serializable]
	internal class EnvoyTerminatorSink : IMessageSink
	{
		// Token: 0x060025CD RID: 9677 RVA: 0x00097BAB File Offset: 0x00095DAB
		public IMessage SyncProcessMessage(IMessage msg)
		{
			return Thread.CurrentContext.GetClientContextSinkChain().SyncProcessMessage(msg);
		}

		// Token: 0x060025CE RID: 9678 RVA: 0x00097BBD File Offset: 0x00095DBD
		public IMessageCtrl AsyncProcessMessage(IMessage msg, IMessageSink replySink)
		{
			return Thread.CurrentContext.GetClientContextSinkChain().AsyncProcessMessage(msg, replySink);
		}

		// Token: 0x040012E8 RID: 4840
		public static EnvoyTerminatorSink Instance = new EnvoyTerminatorSink();
	}
}
