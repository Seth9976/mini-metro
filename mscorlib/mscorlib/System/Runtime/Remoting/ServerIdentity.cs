using System;
using System.Runtime.Remoting.Contexts;
using System.Runtime.Remoting.Lifetime;
using System.Runtime.Remoting.Messaging;
using System.Runtime.Remoting.Proxies;
using System.Runtime.Remoting.Services;

namespace System.Runtime.Remoting
{
	// Token: 0x0200042C RID: 1068
	internal abstract class ServerIdentity : Identity
	{
		// Token: 0x060023F5 RID: 9205 RVA: 0x00091FE5 File Offset: 0x000901E5
		public ServerIdentity(string objectUri, Context context, Type objectType)
			: base(objectUri)
		{
			this._objectType = objectType;
			this._context = context;
		}

		// Token: 0x17000469 RID: 1129
		// (get) Token: 0x060023F6 RID: 9206 RVA: 0x00091FFC File Offset: 0x000901FC
		public Type ObjectType
		{
			get
			{
				return this._objectType;
			}
		}

		// Token: 0x060023F7 RID: 9207 RVA: 0x00092004 File Offset: 0x00090204
		public void StartTrackingLifetime(ILease lease)
		{
			if (lease != null && lease.CurrentState == LeaseState.Null)
			{
				lease = null;
			}
			if (lease != null)
			{
				if (!(lease is Lease))
				{
					lease = new Lease();
				}
				this._lease = (Lease)lease;
				LifetimeServices.TrackLifetime(this);
			}
		}

		// Token: 0x060023F8 RID: 9208 RVA: 0x00092038 File Offset: 0x00090238
		public virtual void OnLifetimeExpired()
		{
			this.DisposeServerObject();
		}

		// Token: 0x060023F9 RID: 9209 RVA: 0x00092040 File Offset: 0x00090240
		public override ObjRef CreateObjRef(Type requestedType)
		{
			if (this._objRef != null)
			{
				this._objRef.UpdateChannelInfo();
				return this._objRef;
			}
			if (requestedType == null)
			{
				requestedType = this._objectType;
			}
			this._objRef = new ObjRef();
			this._objRef.TypeInfo = new TypeInfo(requestedType);
			this._objRef.URI = this._objectUri;
			if (this._envoySink != null && !(this._envoySink is EnvoyTerminatorSink))
			{
				this._objRef.EnvoyInfo = new EnvoyInfo(this._envoySink);
			}
			return this._objRef;
		}

		// Token: 0x060023FA RID: 9210 RVA: 0x000920D8 File Offset: 0x000902D8
		public void AttachServerObject(MarshalByRefObject serverObject, Context context)
		{
			this.DisposeServerObject();
			this._context = context;
			this._serverObject = serverObject;
			if (RemotingServices.IsTransparentProxy(serverObject))
			{
				RealProxy realProxy = RemotingServices.GetRealProxy(serverObject);
				if (realProxy.ObjectIdentity == null)
				{
					realProxy.ObjectIdentity = this;
					return;
				}
			}
			else
			{
				if (this._objectType.IsContextful)
				{
					this._envoySink = context.CreateEnvoySink(serverObject);
				}
				this._serverObject.ObjectIdentity = this;
			}
		}

		// Token: 0x1700046A RID: 1130
		// (get) Token: 0x060023FB RID: 9211 RVA: 0x0009213E File Offset: 0x0009033E
		public Lease Lease
		{
			get
			{
				return this._lease;
			}
		}

		// Token: 0x1700046B RID: 1131
		// (get) Token: 0x060023FC RID: 9212 RVA: 0x00092146 File Offset: 0x00090346
		// (set) Token: 0x060023FD RID: 9213 RVA: 0x0009214E File Offset: 0x0009034E
		public Context Context
		{
			get
			{
				return this._context;
			}
			set
			{
				this._context = value;
			}
		}

		// Token: 0x060023FE RID: 9214
		public abstract IMessage SyncObjectProcessMessage(IMessage msg);

		// Token: 0x060023FF RID: 9215
		public abstract IMessageCtrl AsyncObjectProcessMessage(IMessage msg, IMessageSink replySink);

		// Token: 0x06002400 RID: 9216 RVA: 0x00092157 File Offset: 0x00090357
		protected void DisposeServerObject()
		{
			if (this._serverObject != null)
			{
				object serverObject = this._serverObject;
				this._serverObject.ObjectIdentity = null;
				this._serverObject = null;
				this._serverSink = null;
				TrackingServices.NotifyDisconnectedObject(serverObject);
			}
		}

		// Token: 0x04001215 RID: 4629
		protected Type _objectType;

		// Token: 0x04001216 RID: 4630
		protected MarshalByRefObject _serverObject;

		// Token: 0x04001217 RID: 4631
		protected IMessageSink _serverSink;

		// Token: 0x04001218 RID: 4632
		protected Context _context;

		// Token: 0x04001219 RID: 4633
		protected Lease _lease;
	}
}
