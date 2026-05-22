using System;
using System.Runtime.Remoting.Messaging;

namespace System.Runtime.Remoting.Lifetime
{
	// Token: 0x02000443 RID: 1091
	internal class LeaseSink : IMessageSink
	{
		// Token: 0x0600247C RID: 9340 RVA: 0x00093CAB File Offset: 0x00091EAB
		public LeaseSink(IMessageSink nextSink)
		{
			this._nextSink = nextSink;
		}

		// Token: 0x0600247D RID: 9341 RVA: 0x00093CBA File Offset: 0x00091EBA
		public IMessage SyncProcessMessage(IMessage msg)
		{
			this.RenewLease(msg);
			return this._nextSink.SyncProcessMessage(msg);
		}

		// Token: 0x0600247E RID: 9342 RVA: 0x00093CCF File Offset: 0x00091ECF
		public IMessageCtrl AsyncProcessMessage(IMessage msg, IMessageSink replySink)
		{
			this.RenewLease(msg);
			return this._nextSink.AsyncProcessMessage(msg, replySink);
		}

		// Token: 0x0600247F RID: 9343 RVA: 0x00093CE8 File Offset: 0x00091EE8
		private void RenewLease(IMessage msg)
		{
			ILease lease = ((ServerIdentity)RemotingServices.GetMessageTargetIdentity(msg)).Lease;
			if (lease != null && lease.CurrentLeaseTime < lease.RenewOnCallTime)
			{
				lease.Renew(lease.RenewOnCallTime);
			}
		}

		// Token: 0x0400124D RID: 4685
		private IMessageSink _nextSink;
	}
}
