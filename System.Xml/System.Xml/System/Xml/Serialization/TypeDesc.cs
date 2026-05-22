using System;
using System.Xml.Schema;
using System.Xml.Serialization.Advanced;

namespace System.Xml.Serialization
{
	// Token: 0x02000142 RID: 322
	internal class TypeDesc
	{
		// Token: 0x06000FE6 RID: 4070 RVA: 0x0004868C File Offset: 0x0004688C
		internal TypeDesc(string name, string fullName, XmlSchemaType dataType, TypeKind kind, TypeDesc baseTypeDesc, TypeFlags flags, string formatterName)
		{
			this.name = name.Replace('+', '.');
			this.fullName = fullName.Replace('+', '.');
			this.kind = kind;
			this.baseTypeDesc = baseTypeDesc;
			this.flags = flags;
			this.isXsdType = kind == TypeKind.Primitive;
			if (this.isXsdType)
			{
				this.weight = 1;
			}
			else if (kind == TypeKind.Enum)
			{
				this.weight = 2;
			}
			else if (this.kind == TypeKind.Root)
			{
				this.weight = -1;
			}
			else
			{
				this.weight = ((baseTypeDesc == null) ? 0 : (baseTypeDesc.Weight + 1));
			}
			this.dataType = dataType;
			this.formatterName = formatterName;
		}

		// Token: 0x06000FE7 RID: 4071 RVA: 0x00048737 File Offset: 0x00046937
		internal TypeDesc(string name, string fullName, XmlSchemaType dataType, TypeKind kind, TypeDesc baseTypeDesc, TypeFlags flags)
			: this(name, fullName, dataType, kind, baseTypeDesc, flags, null)
		{
		}

		// Token: 0x06000FE8 RID: 4072 RVA: 0x00048749 File Offset: 0x00046949
		internal TypeDesc(string name, string fullName, TypeKind kind, TypeDesc baseTypeDesc, TypeFlags flags)
			: this(name, fullName, null, kind, baseTypeDesc, flags, null)
		{
		}

		// Token: 0x06000FE9 RID: 4073 RVA: 0x0004875A File Offset: 0x0004695A
		internal TypeDesc(Type type, bool isXsdType, XmlSchemaType dataType, string formatterName, TypeFlags flags)
			: this(type.Name, type.FullName, dataType, TypeKind.Primitive, null, flags, formatterName)
		{
			this.isXsdType = isXsdType;
			this.type = type;
		}

		// Token: 0x06000FEA RID: 4074 RVA: 0x00048783 File Offset: 0x00046983
		internal TypeDesc(Type type, string name, string fullName, TypeKind kind, TypeDesc baseTypeDesc, TypeFlags flags, TypeDesc arrayElementTypeDesc)
			: this(name, fullName, null, kind, baseTypeDesc, flags, null)
		{
			this.arrayElementTypeDesc = arrayElementTypeDesc;
			this.type = type;
		}

		// Token: 0x06000FEB RID: 4075 RVA: 0x000487A4 File Offset: 0x000469A4
		public override string ToString()
		{
			return this.fullName;
		}

		// Token: 0x17000406 RID: 1030
		// (get) Token: 0x06000FEC RID: 4076 RVA: 0x000487AC File Offset: 0x000469AC
		internal TypeFlags Flags
		{
			get
			{
				return this.flags;
			}
		}

		// Token: 0x17000407 RID: 1031
		// (get) Token: 0x06000FED RID: 4077 RVA: 0x000487B4 File Offset: 0x000469B4
		internal bool IsXsdType
		{
			get
			{
				return this.isXsdType;
			}
		}

		// Token: 0x17000408 RID: 1032
		// (get) Token: 0x06000FEE RID: 4078 RVA: 0x000487BC File Offset: 0x000469BC
		internal bool IsMappedType
		{
			get
			{
				return this.extendedType != null;
			}
		}

		// Token: 0x17000409 RID: 1033
		// (get) Token: 0x06000FEF RID: 4079 RVA: 0x000487C7 File Offset: 0x000469C7
		internal MappedTypeDesc ExtendedType
		{
			get
			{
				return this.extendedType;
			}
		}

		// Token: 0x1700040A RID: 1034
		// (get) Token: 0x06000FF0 RID: 4080 RVA: 0x000487CF File Offset: 0x000469CF
		internal string Name
		{
			get
			{
				return this.name;
			}
		}

		// Token: 0x1700040B RID: 1035
		// (get) Token: 0x06000FF1 RID: 4081 RVA: 0x000487A4 File Offset: 0x000469A4
		internal string FullName
		{
			get
			{
				return this.fullName;
			}
		}

		// Token: 0x1700040C RID: 1036
		// (get) Token: 0x06000FF2 RID: 4082 RVA: 0x000487D7 File Offset: 0x000469D7
		internal string CSharpName
		{
			get
			{
				if (this.cSharpName == null)
				{
					this.cSharpName = ((this.type == null) ? CodeIdentifier.GetCSharpName(this.fullName) : CodeIdentifier.GetCSharpName(this.type));
				}
				return this.cSharpName;
			}
		}

		// Token: 0x1700040D RID: 1037
		// (get) Token: 0x06000FF3 RID: 4083 RVA: 0x00048813 File Offset: 0x00046A13
		internal XmlSchemaType DataType
		{
			get
			{
				return this.dataType;
			}
		}

		// Token: 0x1700040E RID: 1038
		// (get) Token: 0x06000FF4 RID: 4084 RVA: 0x0004881B File Offset: 0x00046A1B
		internal Type Type
		{
			get
			{
				return this.type;
			}
		}

		// Token: 0x1700040F RID: 1039
		// (get) Token: 0x06000FF5 RID: 4085 RVA: 0x00048823 File Offset: 0x00046A23
		internal string FormatterName
		{
			get
			{
				return this.formatterName;
			}
		}

		// Token: 0x17000410 RID: 1040
		// (get) Token: 0x06000FF6 RID: 4086 RVA: 0x0004882B File Offset: 0x00046A2B
		internal TypeKind Kind
		{
			get
			{
				return this.kind;
			}
		}

		// Token: 0x17000411 RID: 1041
		// (get) Token: 0x06000FF7 RID: 4087 RVA: 0x00048833 File Offset: 0x00046A33
		internal bool IsValueType
		{
			get
			{
				return (this.flags & TypeFlags.Reference) == TypeFlags.None;
			}
		}

		// Token: 0x17000412 RID: 1042
		// (get) Token: 0x06000FF8 RID: 4088 RVA: 0x00048840 File Offset: 0x00046A40
		internal bool CanBeAttributeValue
		{
			get
			{
				return (this.flags & TypeFlags.CanBeAttributeValue) > TypeFlags.None;
			}
		}

		// Token: 0x17000413 RID: 1043
		// (get) Token: 0x06000FF9 RID: 4089 RVA: 0x0004884D File Offset: 0x00046A4D
		internal bool XmlEncodingNotRequired
		{
			get
			{
				return (this.flags & TypeFlags.XmlEncodingNotRequired) > TypeFlags.None;
			}
		}

		// Token: 0x17000414 RID: 1044
		// (get) Token: 0x06000FFA RID: 4090 RVA: 0x0004885E File Offset: 0x00046A5E
		internal bool CanBeElementValue
		{
			get
			{
				return (this.flags & TypeFlags.CanBeElementValue) > TypeFlags.None;
			}
		}

		// Token: 0x17000415 RID: 1045
		// (get) Token: 0x06000FFB RID: 4091 RVA: 0x0004886C File Offset: 0x00046A6C
		internal bool CanBeTextValue
		{
			get
			{
				return (this.flags & TypeFlags.CanBeTextValue) > TypeFlags.None;
			}
		}

		// Token: 0x17000416 RID: 1046
		// (get) Token: 0x06000FFC RID: 4092 RVA: 0x0004887A File Offset: 0x00046A7A
		// (set) Token: 0x06000FFD RID: 4093 RVA: 0x0004888C File Offset: 0x00046A8C
		internal bool IsMixed
		{
			get
			{
				return this.isMixed || this.CanBeTextValue;
			}
			set
			{
				this.isMixed = value;
			}
		}

		// Token: 0x17000417 RID: 1047
		// (get) Token: 0x06000FFE RID: 4094 RVA: 0x00048895 File Offset: 0x00046A95
		internal bool IsSpecial
		{
			get
			{
				return (this.flags & TypeFlags.Special) > TypeFlags.None;
			}
		}

		// Token: 0x17000418 RID: 1048
		// (get) Token: 0x06000FFF RID: 4095 RVA: 0x000488A2 File Offset: 0x00046AA2
		internal bool IsAmbiguousDataType
		{
			get
			{
				return (this.flags & TypeFlags.AmbiguousDataType) > TypeFlags.None;
			}
		}

		// Token: 0x17000419 RID: 1049
		// (get) Token: 0x06001000 RID: 4096 RVA: 0x000488B3 File Offset: 0x00046AB3
		internal bool HasCustomFormatter
		{
			get
			{
				return (this.flags & TypeFlags.HasCustomFormatter) > TypeFlags.None;
			}
		}

		// Token: 0x1700041A RID: 1050
		// (get) Token: 0x06001001 RID: 4097 RVA: 0x000488C1 File Offset: 0x00046AC1
		internal bool HasDefaultSupport
		{
			get
			{
				return (this.flags & TypeFlags.IgnoreDefault) == TypeFlags.None;
			}
		}

		// Token: 0x1700041B RID: 1051
		// (get) Token: 0x06001002 RID: 4098 RVA: 0x000488D2 File Offset: 0x00046AD2
		internal bool HasIsEmpty
		{
			get
			{
				return (this.flags & TypeFlags.HasIsEmpty) > TypeFlags.None;
			}
		}

		// Token: 0x1700041C RID: 1052
		// (get) Token: 0x06001003 RID: 4099 RVA: 0x000488E3 File Offset: 0x00046AE3
		internal bool CollapseWhitespace
		{
			get
			{
				return (this.flags & TypeFlags.CollapseWhitespace) > TypeFlags.None;
			}
		}

		// Token: 0x1700041D RID: 1053
		// (get) Token: 0x06001004 RID: 4100 RVA: 0x000488F4 File Offset: 0x00046AF4
		internal bool HasDefaultConstructor
		{
			get
			{
				return (this.flags & TypeFlags.HasDefaultConstructor) > TypeFlags.None;
			}
		}

		// Token: 0x1700041E RID: 1054
		// (get) Token: 0x06001005 RID: 4101 RVA: 0x00048905 File Offset: 0x00046B05
		internal bool IsUnsupported
		{
			get
			{
				return (this.flags & TypeFlags.Unsupported) > TypeFlags.None;
			}
		}

		// Token: 0x1700041F RID: 1055
		// (get) Token: 0x06001006 RID: 4102 RVA: 0x00048916 File Offset: 0x00046B16
		internal bool IsGenericInterface
		{
			get
			{
				return (this.flags & TypeFlags.GenericInterface) > TypeFlags.None;
			}
		}

		// Token: 0x17000420 RID: 1056
		// (get) Token: 0x06001007 RID: 4103 RVA: 0x00048927 File Offset: 0x00046B27
		internal bool IsPrivateImplementation
		{
			get
			{
				return (this.flags & TypeFlags.UsePrivateImplementation) > TypeFlags.None;
			}
		}

		// Token: 0x17000421 RID: 1057
		// (get) Token: 0x06001008 RID: 4104 RVA: 0x00048938 File Offset: 0x00046B38
		internal bool CannotNew
		{
			get
			{
				return !this.HasDefaultConstructor || this.ConstructorInaccessible;
			}
		}

		// Token: 0x17000422 RID: 1058
		// (get) Token: 0x06001009 RID: 4105 RVA: 0x0004894A File Offset: 0x00046B4A
		internal bool IsAbstract
		{
			get
			{
				return (this.flags & TypeFlags.Abstract) > TypeFlags.None;
			}
		}

		// Token: 0x17000423 RID: 1059
		// (get) Token: 0x0600100A RID: 4106 RVA: 0x00048957 File Offset: 0x00046B57
		internal bool IsOptionalValue
		{
			get
			{
				return (this.flags & TypeFlags.OptionalValue) > TypeFlags.None;
			}
		}

		// Token: 0x17000424 RID: 1060
		// (get) Token: 0x0600100B RID: 4107 RVA: 0x00048968 File Offset: 0x00046B68
		internal bool UseReflection
		{
			get
			{
				return (this.flags & TypeFlags.UseReflection) > TypeFlags.None;
			}
		}

		// Token: 0x17000425 RID: 1061
		// (get) Token: 0x0600100C RID: 4108 RVA: 0x00048979 File Offset: 0x00046B79
		internal bool IsVoid
		{
			get
			{
				return this.kind == TypeKind.Void;
			}
		}

		// Token: 0x17000426 RID: 1062
		// (get) Token: 0x0600100D RID: 4109 RVA: 0x00048984 File Offset: 0x00046B84
		internal bool IsClass
		{
			get
			{
				return this.kind == TypeKind.Class;
			}
		}

		// Token: 0x17000427 RID: 1063
		// (get) Token: 0x0600100E RID: 4110 RVA: 0x0004898F File Offset: 0x00046B8F
		internal bool IsStructLike
		{
			get
			{
				return this.kind == TypeKind.Struct || this.kind == TypeKind.Class;
			}
		}

		// Token: 0x17000428 RID: 1064
		// (get) Token: 0x0600100F RID: 4111 RVA: 0x000489A5 File Offset: 0x00046BA5
		internal bool IsArrayLike
		{
			get
			{
				return this.kind == TypeKind.Array || this.kind == TypeKind.Collection || this.kind == TypeKind.Enumerable;
			}
		}

		// Token: 0x17000429 RID: 1065
		// (get) Token: 0x06001010 RID: 4112 RVA: 0x000489C4 File Offset: 0x00046BC4
		internal bool IsCollection
		{
			get
			{
				return this.kind == TypeKind.Collection;
			}
		}

		// Token: 0x1700042A RID: 1066
		// (get) Token: 0x06001011 RID: 4113 RVA: 0x000489CF File Offset: 0x00046BCF
		internal bool IsEnumerable
		{
			get
			{
				return this.kind == TypeKind.Enumerable;
			}
		}

		// Token: 0x1700042B RID: 1067
		// (get) Token: 0x06001012 RID: 4114 RVA: 0x000489DA File Offset: 0x00046BDA
		internal bool IsArray
		{
			get
			{
				return this.kind == TypeKind.Array;
			}
		}

		// Token: 0x1700042C RID: 1068
		// (get) Token: 0x06001013 RID: 4115 RVA: 0x000489E5 File Offset: 0x00046BE5
		internal bool IsPrimitive
		{
			get
			{
				return this.kind == TypeKind.Primitive;
			}
		}

		// Token: 0x1700042D RID: 1069
		// (get) Token: 0x06001014 RID: 4116 RVA: 0x000489F0 File Offset: 0x00046BF0
		internal bool IsEnum
		{
			get
			{
				return this.kind == TypeKind.Enum;
			}
		}

		// Token: 0x1700042E RID: 1070
		// (get) Token: 0x06001015 RID: 4117 RVA: 0x000489FB File Offset: 0x00046BFB
		internal bool IsNullable
		{
			get
			{
				return !this.IsValueType;
			}
		}

		// Token: 0x1700042F RID: 1071
		// (get) Token: 0x06001016 RID: 4118 RVA: 0x00048A06 File Offset: 0x00046C06
		internal bool IsRoot
		{
			get
			{
				return this.kind == TypeKind.Root;
			}
		}

		// Token: 0x17000430 RID: 1072
		// (get) Token: 0x06001017 RID: 4119 RVA: 0x00048A11 File Offset: 0x00046C11
		internal bool ConstructorInaccessible
		{
			get
			{
				return (this.flags & TypeFlags.CtorInaccessible) > TypeFlags.None;
			}
		}

		// Token: 0x17000431 RID: 1073
		// (get) Token: 0x06001018 RID: 4120 RVA: 0x00048A22 File Offset: 0x00046C22
		// (set) Token: 0x06001019 RID: 4121 RVA: 0x00048A2A File Offset: 0x00046C2A
		internal Exception Exception
		{
			get
			{
				return this.exception;
			}
			set
			{
				this.exception = value;
			}
		}

		// Token: 0x0600101A RID: 4122 RVA: 0x00048A34 File Offset: 0x00046C34
		internal TypeDesc GetNullableTypeDesc(Type type)
		{
			if (this.IsOptionalValue)
			{
				return this;
			}
			if (this.nullableTypeDesc == null)
			{
				this.nullableTypeDesc = new TypeDesc("NullableOf" + this.name, "System.Nullable`1[" + this.fullName + "]", null, TypeKind.Struct, this, this.flags | TypeFlags.OptionalValue, this.formatterName);
				this.nullableTypeDesc.type = type;
			}
			return this.nullableTypeDesc;
		}

		// Token: 0x0600101B RID: 4123 RVA: 0x00048AAC File Offset: 0x00046CAC
		internal void CheckSupported()
		{
			if (!this.IsUnsupported)
			{
				if (this.baseTypeDesc != null)
				{
					this.baseTypeDesc.CheckSupported();
				}
				if (this.arrayElementTypeDesc != null)
				{
					this.arrayElementTypeDesc.CheckSupported();
				}
				return;
			}
			if (this.Exception != null)
			{
				throw this.Exception;
			}
			throw new NotSupportedException(Res.GetString("{0} is an unsupported type. Please use [XmlIgnore] attribute to exclude members of this type from serialization graph.", new object[] { this.FullName }));
		}

		// Token: 0x0600101C RID: 4124 RVA: 0x00048B18 File Offset: 0x00046D18
		internal void CheckNeedConstructor()
		{
			if (!this.IsValueType && !this.IsAbstract && !this.HasDefaultConstructor)
			{
				this.flags |= TypeFlags.Unsupported;
				this.exception = new InvalidOperationException(Res.GetString("{0} cannot be serialized because it does not have a parameterless constructor.", new object[] { this.FullName }));
			}
		}

		// Token: 0x17000432 RID: 1074
		// (get) Token: 0x0600101D RID: 4125 RVA: 0x00048B73 File Offset: 0x00046D73
		internal string ArrayLengthName
		{
			get
			{
				if (this.kind != TypeKind.Array)
				{
					return "Count";
				}
				return "Length";
			}
		}

		// Token: 0x17000433 RID: 1075
		// (get) Token: 0x0600101E RID: 4126 RVA: 0x00048B89 File Offset: 0x00046D89
		// (set) Token: 0x0600101F RID: 4127 RVA: 0x00048B91 File Offset: 0x00046D91
		internal TypeDesc ArrayElementTypeDesc
		{
			get
			{
				return this.arrayElementTypeDesc;
			}
			set
			{
				this.arrayElementTypeDesc = value;
			}
		}

		// Token: 0x17000434 RID: 1076
		// (get) Token: 0x06001020 RID: 4128 RVA: 0x00048B9A File Offset: 0x00046D9A
		internal int Weight
		{
			get
			{
				return this.weight;
			}
		}

		// Token: 0x06001021 RID: 4129 RVA: 0x00048BA4 File Offset: 0x00046DA4
		internal TypeDesc CreateArrayTypeDesc()
		{
			if (this.arrayTypeDesc == null)
			{
				this.arrayTypeDesc = new TypeDesc(null, this.name + "[]", this.fullName + "[]", TypeKind.Array, null, TypeFlags.Reference | (this.flags & TypeFlags.UseReflection), this);
			}
			return this.arrayTypeDesc;
		}

		// Token: 0x06001022 RID: 4130 RVA: 0x00048BFC File Offset: 0x00046DFC
		internal TypeDesc CreateMappedTypeDesc(MappedTypeDesc extension)
		{
			return new TypeDesc(extension.Name, extension.Name, null, this.kind, this.baseTypeDesc, this.flags, null)
			{
				isXsdType = this.isXsdType,
				isMixed = this.isMixed,
				extendedType = extension,
				dataType = this.dataType
			};
		}

		// Token: 0x17000435 RID: 1077
		// (get) Token: 0x06001023 RID: 4131 RVA: 0x00048C59 File Offset: 0x00046E59
		// (set) Token: 0x06001024 RID: 4132 RVA: 0x00048C61 File Offset: 0x00046E61
		internal TypeDesc BaseTypeDesc
		{
			get
			{
				return this.baseTypeDesc;
			}
			set
			{
				this.baseTypeDesc = value;
				this.weight = ((this.baseTypeDesc == null) ? 0 : (this.baseTypeDesc.Weight + 1));
			}
		}

		// Token: 0x06001025 RID: 4133 RVA: 0x00048C88 File Offset: 0x00046E88
		internal bool IsDerivedFrom(TypeDesc baseTypeDesc)
		{
			for (TypeDesc typeDesc = this; typeDesc != null; typeDesc = typeDesc.BaseTypeDesc)
			{
				if (typeDesc == baseTypeDesc)
				{
					return true;
				}
			}
			return baseTypeDesc.IsRoot;
		}

		// Token: 0x06001026 RID: 4134 RVA: 0x00048CB0 File Offset: 0x00046EB0
		internal static TypeDesc FindCommonBaseTypeDesc(TypeDesc[] typeDescs)
		{
			if (typeDescs.Length == 0)
			{
				return null;
			}
			TypeDesc typeDesc = null;
			int num = int.MaxValue;
			for (int i = 0; i < typeDescs.Length; i++)
			{
				int num2 = typeDescs[i].Weight;
				if (num2 < num)
				{
					num = num2;
					typeDesc = typeDescs[i];
				}
			}
			while (typeDesc != null)
			{
				int num3 = 0;
				while (num3 < typeDescs.Length && typeDescs[num3].IsDerivedFrom(typeDesc))
				{
					num3++;
				}
				if (num3 == typeDescs.Length)
				{
					break;
				}
				typeDesc = typeDesc.BaseTypeDesc;
			}
			return typeDesc;
		}

		// Token: 0x040006AE RID: 1710
		private string name;

		// Token: 0x040006AF RID: 1711
		private string fullName;

		// Token: 0x040006B0 RID: 1712
		private string cSharpName;

		// Token: 0x040006B1 RID: 1713
		private TypeDesc arrayElementTypeDesc;

		// Token: 0x040006B2 RID: 1714
		private TypeDesc arrayTypeDesc;

		// Token: 0x040006B3 RID: 1715
		private TypeDesc nullableTypeDesc;

		// Token: 0x040006B4 RID: 1716
		private TypeKind kind;

		// Token: 0x040006B5 RID: 1717
		private XmlSchemaType dataType;

		// Token: 0x040006B6 RID: 1718
		private Type type;

		// Token: 0x040006B7 RID: 1719
		private TypeDesc baseTypeDesc;

		// Token: 0x040006B8 RID: 1720
		private TypeFlags flags;

		// Token: 0x040006B9 RID: 1721
		private string formatterName;

		// Token: 0x040006BA RID: 1722
		private bool isXsdType;

		// Token: 0x040006BB RID: 1723
		private bool isMixed;

		// Token: 0x040006BC RID: 1724
		private MappedTypeDesc extendedType;

		// Token: 0x040006BD RID: 1725
		private int weight;

		// Token: 0x040006BE RID: 1726
		private Exception exception;
	}
}
