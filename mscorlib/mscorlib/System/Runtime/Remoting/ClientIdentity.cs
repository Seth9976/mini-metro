using System;

namespace System.Runtime.Remoting
{
	// Token: 0x02000420 RID: 1056
	internal class ClientIdentity : Identity
	{
		// Token: 0x06002363 RID: 9059 RVA: 0x0008F084 File Offset: 0x0008D284
		public ClientIdentity(string objectUri, ObjRef objRef)
			: base(objectUri)
		{
			this._objRef = objRef;
			this._envoySink = ((this._objRef.EnvoyInfo != null) ? this._objRef.EnvoyInfo.EnvoySinks : null);
		}

		// Token: 0x1700045C RID: 1116
		// (get) Token: 0x06002364 RID: 9060 RVA: 0x0008F0BA File Offset: 0x0008D2BA
		// (set) Token: 0x06002365 RID: 9061 RVA: 0x0008F0D3 File Offset: 0x0008D2D3
		public MarshalByRefObject ClientProxy
		{
			get
			{
				WeakReference proxyReference = this._proxyReference;
				return (MarshalByRefObject)((proxyReference != null) ? proxyReference.Target : null);
			}
			set
			{
				this._proxyReference = new WeakReference(value);
			}
		}

		// Token: 0x06002366 RID: 9062 RVA: 0x0008F0E1 File Offset: 0x0008D2E1
		public override ObjRef CreateObjRef(Type requestedType)
		{
			return this._objRef;
		}

		// Token: 0x1700045D RID: 1117
		// (get) Token: 0x06002367 RID: 9063 RVA: 0x0008F0E9 File Offset: 0x0008D2E9
		public string TargetUri
		{
			get
			{
				return this._objRef.URI;
			}
		}

		// Token: 0x040011DE RID: 4574
		private WeakReference _proxyReference;
	}
}
