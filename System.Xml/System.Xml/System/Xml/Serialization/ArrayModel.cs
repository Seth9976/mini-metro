using System;

namespace System.Xml.Serialization
{
	// Token: 0x0200011C RID: 284
	internal class ArrayModel : TypeModel
	{
		// Token: 0x06000E81 RID: 3713 RVA: 0x0003F848 File Offset: 0x0003DA48
		internal ArrayModel(Type type, TypeDesc typeDesc, ModelScope scope)
			: base(type, typeDesc, scope)
		{
		}

		// Token: 0x170003D0 RID: 976
		// (get) Token: 0x06000E82 RID: 3714 RVA: 0x0003F853 File Offset: 0x0003DA53
		internal TypeModel Element
		{
			get
			{
				return base.ModelScope.GetTypeModel(TypeScope.GetArrayElementType(base.Type, null));
			}
		}
	}
}
