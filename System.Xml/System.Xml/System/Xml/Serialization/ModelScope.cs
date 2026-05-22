using System;
using System.Collections;

namespace System.Xml.Serialization
{
	// Token: 0x0200011A RID: 282
	internal class ModelScope
	{
		// Token: 0x06000E78 RID: 3704 RVA: 0x0003F6B5 File Offset: 0x0003D8B5
		internal ModelScope(TypeScope typeScope)
		{
			this.typeScope = typeScope;
		}

		// Token: 0x170003CC RID: 972
		// (get) Token: 0x06000E79 RID: 3705 RVA: 0x0003F6DA File Offset: 0x0003D8DA
		internal TypeScope TypeScope
		{
			get
			{
				return this.typeScope;
			}
		}

		// Token: 0x06000E7A RID: 3706 RVA: 0x0003F6E2 File Offset: 0x0003D8E2
		internal TypeModel GetTypeModel(Type type)
		{
			return this.GetTypeModel(type, true);
		}

		// Token: 0x06000E7B RID: 3707 RVA: 0x0003F6EC File Offset: 0x0003D8EC
		internal TypeModel GetTypeModel(Type type, bool directReference)
		{
			TypeModel typeModel = (TypeModel)this.models[type];
			if (typeModel != null)
			{
				return typeModel;
			}
			TypeDesc typeDesc = this.typeScope.GetTypeDesc(type, null, directReference);
			switch (typeDesc.Kind)
			{
			case TypeKind.Root:
			case TypeKind.Struct:
			case TypeKind.Class:
				typeModel = new StructModel(type, typeDesc, this);
				break;
			case TypeKind.Primitive:
				typeModel = new PrimitiveModel(type, typeDesc, this);
				break;
			case TypeKind.Enum:
				typeModel = new EnumModel(type, typeDesc, this);
				break;
			case TypeKind.Array:
			case TypeKind.Collection:
			case TypeKind.Enumerable:
				typeModel = new ArrayModel(type, typeDesc, this);
				break;
			default:
				if (!typeDesc.IsSpecial)
				{
					throw new NotSupportedException(Res.GetString("The type {0} may not be serialized.", new object[] { type.FullName }));
				}
				typeModel = new SpecialModel(type, typeDesc, this);
				break;
			}
			this.models.Add(type, typeModel);
			return typeModel;
		}

		// Token: 0x06000E7C RID: 3708 RVA: 0x0003F7B8 File Offset: 0x0003D9B8
		internal ArrayModel GetArrayModel(Type type)
		{
			TypeModel typeModel = (TypeModel)this.arrayModels[type];
			if (typeModel == null)
			{
				typeModel = this.GetTypeModel(type);
				if (!(typeModel is ArrayModel))
				{
					TypeDesc arrayTypeDesc = this.typeScope.GetArrayTypeDesc(type);
					typeModel = new ArrayModel(type, arrayTypeDesc, this);
				}
				this.arrayModels.Add(type, typeModel);
			}
			return (ArrayModel)typeModel;
		}

		// Token: 0x0400061F RID: 1567
		private TypeScope typeScope;

		// Token: 0x04000620 RID: 1568
		private Hashtable models = new Hashtable();

		// Token: 0x04000621 RID: 1569
		private Hashtable arrayModels = new Hashtable();
	}
}
