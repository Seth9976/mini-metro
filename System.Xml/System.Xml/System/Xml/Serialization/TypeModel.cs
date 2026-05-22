using System;

namespace System.Xml.Serialization
{
	// Token: 0x0200011B RID: 283
	internal abstract class TypeModel
	{
		// Token: 0x06000E7D RID: 3709 RVA: 0x0003F813 File Offset: 0x0003DA13
		protected TypeModel(Type type, TypeDesc typeDesc, ModelScope scope)
		{
			this.scope = scope;
			this.type = type;
			this.typeDesc = typeDesc;
		}

		// Token: 0x170003CD RID: 973
		// (get) Token: 0x06000E7E RID: 3710 RVA: 0x0003F830 File Offset: 0x0003DA30
		internal Type Type
		{
			get
			{
				return this.type;
			}
		}

		// Token: 0x170003CE RID: 974
		// (get) Token: 0x06000E7F RID: 3711 RVA: 0x0003F838 File Offset: 0x0003DA38
		internal ModelScope ModelScope
		{
			get
			{
				return this.scope;
			}
		}

		// Token: 0x170003CF RID: 975
		// (get) Token: 0x06000E80 RID: 3712 RVA: 0x0003F840 File Offset: 0x0003DA40
		internal TypeDesc TypeDesc
		{
			get
			{
				return this.typeDesc;
			}
		}

		// Token: 0x04000622 RID: 1570
		private TypeDesc typeDesc;

		// Token: 0x04000623 RID: 1571
		private Type type;

		// Token: 0x04000624 RID: 1572
		private ModelScope scope;
	}
}
