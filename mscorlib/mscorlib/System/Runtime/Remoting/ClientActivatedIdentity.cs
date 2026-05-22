using System;
using System.Runtime.Remoting.Messaging;

namespace System.Runtime.Remoting
{
	// Token: 0x0200042D RID: 1069
	internal class ClientActivatedIdentity : ServerIdentity
	{
		// Token: 0x06002401 RID: 9217 RVA: 0x00092186 File Offset: 0x00090386
		public ClientActivatedIdentity(string objectUri, Type objectType)
			: base(objectUri, null, objectType)
		{
		}

		// Token: 0x06002402 RID: 9218 RVA: 0x00092191 File Offset: 0x00090391
		public MarshalByRefObject GetServerObject()
		{
			return this._serverObject;
		}

		// Token: 0x06002403 RID: 9219 RVA: 0x00092199 File Offset: 0x00090399
		public void SetClientProxy(MarshalByRefObject obj)
		{
			this._targetThis = obj;
		}

		// Token: 0x06002404 RID: 9220 RVA: 0x000921A2 File Offset: 0x000903A2
		public override void OnLifetimeExpired()
		{
			base.OnLifetimeExpired();
			RemotingServices.DisposeIdentity(this);
		}

		// Token: 0x06002405 RID: 9221 RVA: 0x000921B0 File Offset: 0x000903B0
		public override IMessage SyncObjectProcessMessage(IMessage msg)
		{
			if (this._serverSink == null)
			{
				bool flag = this._targetThis != null;
				this._serverSink = this._context.CreateServerObjectSinkChain(flag ? this._targetThis : this._serverObject, flag);
			}
			return this._serverSink.SyncProcessMessage(msg);
		}

		// Token: 0x06002406 RID: 9222 RVA: 0x00092200 File Offset: 0x00090400
		public override IMessageCtrl AsyncObjectProcessMessage(IMessage msg, IMessageSink replySink)
		{
			if (this._serverSink == null)
			{
				bool flag = this._targetThis != null;
				this._serverSink = this._context.CreateServerObjectSinkChain(flag ? this._targetThis : this._serverObject, flag);
			}
			return this._serverSink.AsyncProcessMessage(msg, replySink);
		}

		// Token: 0x0400121A RID: 4634
		private MarshalByRefObject _targetThis;
	}
}
