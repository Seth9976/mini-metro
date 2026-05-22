using System;
using System.Collections;
using System.Reflection;

namespace System.Xml.Serialization
{
	// Token: 0x02000123 RID: 291
	internal class EnumModel : TypeModel
	{
		// Token: 0x06000E9D RID: 3741 RVA: 0x0003F848 File Offset: 0x0003DA48
		internal EnumModel(Type type, TypeDesc typeDesc, ModelScope scope)
			: base(type, typeDesc, scope)
		{
		}

		// Token: 0x170003DE RID: 990
		// (get) Token: 0x06000E9E RID: 3742 RVA: 0x0003FDDC File Offset: 0x0003DFDC
		internal ConstantModel[] Constants
		{
			get
			{
				if (this.constants == null)
				{
					ArrayList arrayList = new ArrayList();
					foreach (FieldInfo fieldInfo in base.Type.GetFields())
					{
						ConstantModel constantModel = this.GetConstantModel(fieldInfo);
						if (constantModel != null)
						{
							arrayList.Add(constantModel);
						}
					}
					this.constants = (ConstantModel[])arrayList.ToArray(typeof(ConstantModel));
				}
				return this.constants;
			}
		}

		// Token: 0x06000E9F RID: 3743 RVA: 0x0003FE4C File Offset: 0x0003E04C
		private ConstantModel GetConstantModel(FieldInfo fieldInfo)
		{
			if (fieldInfo.IsSpecialName)
			{
				return null;
			}
			return new ConstantModel(fieldInfo, ((IConvertible)fieldInfo.GetValue(null)).ToInt64(null));
		}

		// Token: 0x04000635 RID: 1589
		private ConstantModel[] constants;
	}
}
