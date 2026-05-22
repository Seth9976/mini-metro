using System;
using System.Runtime.Remoting.Messaging;

namespace System.Runtime.Remoting.Channels
{
	// Token: 0x02000461 RID: 1121
	internal class AsyncRequest
	{
		// Token: 0x06002510 RID: 9488 RVA: 0x00095AAB File Offset: 0x00093CAB
		public AsyncRequest(IMessage msgRequest, IMessageSink replySink)
		{
			this.ReplySink = replySink;
			this.MsgRequest = msgRequest;
		}

		// Token: 0x04001289 RID: 4745
		internal IMessageSink ReplySink;

		// Token: 0x0400128A RID: 4746
		internal IMessage MsgRequest;
	}
}
