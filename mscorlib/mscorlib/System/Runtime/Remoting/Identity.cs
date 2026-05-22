using System;
using System.Runtime.Remoting.Contexts;
using System.Runtime.Remoting.Messaging;

namespace System.Runtime.Remoting
{
	// Token: 0x0200041F RID: 1055
	internal abstract class Identity
	{
		// Token: 0x06002354 RID: 9044 RVA: 0x0008EF94 File Offset: 0x0008D194
		public Identity(string objectUri)
		{
			this._objectUri = objectUri;
		}

		// Token: 0x06002355 RID: 9045
		public abstract ObjRef CreateObjRef(Type requestedType);

		// Token: 0x17000454 RID: 1108
		// (get) Token: 0x06002356 RID: 9046 RVA: 0x0008EFA3 File Offset: 0x0008D1A3
		// (set) Token: 0x06002357 RID: 9047 RVA: 0x0008EFAB File Offset: 0x0008D1AB
		public IMessageSink ChannelSink
		{
			get
			{
				return this._channelSink;
			}
			set
			{
				this._channelSink = value;
			}
		}

		// Token: 0x17000455 RID: 1109
		// (get) Token: 0x06002358 RID: 9048 RVA: 0x0008EFB4 File Offset: 0x0008D1B4
		public IMessageSink EnvoySink
		{
			get
			{
				return this._envoySink;
			}
		}

		// Token: 0x17000456 RID: 1110
		// (get) Token: 0x06002359 RID: 9049 RVA: 0x0008EFBC File Offset: 0x0008D1BC
		// (set) Token: 0x0600235A RID: 9050 RVA: 0x0008EFC4 File Offset: 0x0008D1C4
		public string ObjectUri
		{
			get
			{
				return this._objectUri;
			}
			set
			{
				this._objectUri = value;
			}
		}

		// Token: 0x17000457 RID: 1111
		// (get) Token: 0x0600235B RID: 9051 RVA: 0x0008EFCD File Offset: 0x0008D1CD
		public bool IsConnected
		{
			get
			{
				return this._objectUri != null;
			}
		}

		// Token: 0x17000458 RID: 1112
		// (get) Token: 0x0600235C RID: 9052 RVA: 0x0008EFD8 File Offset: 0x0008D1D8
		// (set) Token: 0x0600235D RID: 9053 RVA: 0x0008EFE0 File Offset: 0x0008D1E0
		public bool Disposed
		{
			get
			{
				return this._disposed;
			}
			set
			{
				this._disposed = value;
			}
		}

		// Token: 0x17000459 RID: 1113
		// (get) Token: 0x0600235E RID: 9054 RVA: 0x0008EFE9 File Offset: 0x0008D1E9
		public DynamicPropertyCollection ClientDynamicProperties
		{
			get
			{
				if (this._clientDynamicProperties == null)
				{
					this._clientDynamicProperties = new DynamicPropertyCollection();
				}
				return this._clientDynamicProperties;
			}
		}

		// Token: 0x1700045A RID: 1114
		// (get) Token: 0x0600235F RID: 9055 RVA: 0x0008F004 File Offset: 0x0008D204
		public DynamicPropertyCollection ServerDynamicProperties
		{
			get
			{
				if (this._serverDynamicProperties == null)
				{
					this._serverDynamicProperties = new DynamicPropertyCollection();
				}
				return this._serverDynamicProperties;
			}
		}

		// Token: 0x1700045B RID: 1115
		// (get) Token: 0x06002360 RID: 9056 RVA: 0x0008F01F File Offset: 0x0008D21F
		public bool HasServerDynamicSinks
		{
			get
			{
				return this._serverDynamicProperties != null && this._serverDynamicProperties.HasProperties;
			}
		}

		// Token: 0x06002361 RID: 9057 RVA: 0x0008F036 File Offset: 0x0008D236
		public void NotifyClientDynamicSinks(bool start, IMessage req_msg, bool client_site, bool async)
		{
			if (this._clientDynamicProperties != null && this._clientDynamicProperties.HasProperties)
			{
				this._clientDynamicProperties.NotifyMessage(start, req_msg, client_site, async);
			}
		}

		// Token: 0x06002362 RID: 9058 RVA: 0x0008F05D File Offset: 0x0008D25D
		public void NotifyServerDynamicSinks(bool start, IMessage req_msg, bool client_site, bool async)
		{
			if (this._serverDynamicProperties != null && this._serverDynamicProperties.HasProperties)
			{
				this._serverDynamicProperties.NotifyMessage(start, req_msg, client_site, async);
			}
		}

		// Token: 0x040011D7 RID: 4567
		protected string _objectUri;

		// Token: 0x040011D8 RID: 4568
		protected IMessageSink _channelSink;

		// Token: 0x040011D9 RID: 4569
		protected IMessageSink _envoySink;

		// Token: 0x040011DA RID: 4570
		private DynamicPropertyCollection _clientDynamicProperties;

		// Token: 0x040011DB RID: 4571
		private DynamicPropertyCollection _serverDynamicProperties;

		// Token: 0x040011DC RID: 4572
		protected ObjRef _objRef;

		// Token: 0x040011DD RID: 4573
		private bool _disposed;
	}
}
