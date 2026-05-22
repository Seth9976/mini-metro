using System;

namespace System.Runtime.Remoting.Messaging
{
	// Token: 0x02000484 RID: 1156
	internal class CADObjRef
	{
		// Token: 0x06002591 RID: 9617 RVA: 0x00096AE5 File Offset: 0x00094CE5
		public CADObjRef(ObjRef o, int sourceDomain)
		{
			this.objref = o;
			this.TypeInfo = o.SerializeType();
			this.SourceDomain = sourceDomain;
		}

		// Token: 0x040012CC RID: 4812
		internal ObjRef objref;

		// Token: 0x040012CD RID: 4813
		internal int SourceDomain;

		// Token: 0x040012CE RID: 4814
		internal byte[] TypeInfo;
	}
}
