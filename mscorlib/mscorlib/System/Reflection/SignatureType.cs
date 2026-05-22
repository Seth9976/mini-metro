using System;
using System.Globalization;

namespace System.Reflection
{
	// Token: 0x02000618 RID: 1560
	internal abstract class SignatureType : Type
	{
		// Token: 0x1700065C RID: 1628
		// (get) Token: 0x06002E1A RID: 11802 RVA: 0x0000C9CD File Offset: 0x0000ABCD
		public sealed override bool IsSignatureType
		{
			get
			{
				return true;
			}
		}

		// Token: 0x06002E1B RID: 11803
		protected abstract override bool HasElementTypeImpl();

		// Token: 0x06002E1C RID: 11804
		protected abstract override bool IsArrayImpl();

		// Token: 0x1700065D RID: 1629
		// (get) Token: 0x06002E1D RID: 11805
		public abstract override bool IsSZArray { get; }

		// Token: 0x1700065E RID: 1630
		// (get) Token: 0x06002E1E RID: 11806
		public abstract override bool IsVariableBoundArray { get; }

		// Token: 0x06002E1F RID: 11807
		protected abstract override bool IsByRefImpl();

		// Token: 0x06002E20 RID: 11808
		protected abstract override bool IsPointerImpl();

		// Token: 0x1700065F RID: 1631
		// (get) Token: 0x06002E21 RID: 11809 RVA: 0x000B1BDF File Offset: 0x000AFDDF
		public sealed override bool IsGenericType
		{
			get
			{
				return this.IsGenericTypeDefinition || this.IsConstructedGenericType;
			}
		}

		// Token: 0x17000660 RID: 1632
		// (get) Token: 0x06002E22 RID: 11810
		public abstract override bool IsGenericTypeDefinition { get; }

		// Token: 0x17000661 RID: 1633
		// (get) Token: 0x06002E23 RID: 11811
		public abstract override bool IsConstructedGenericType { get; }

		// Token: 0x17000662 RID: 1634
		// (get) Token: 0x06002E24 RID: 11812
		public abstract override bool IsGenericParameter { get; }

		// Token: 0x17000663 RID: 1635
		// (get) Token: 0x06002E25 RID: 11813
		public abstract override bool IsGenericMethodParameter { get; }

		// Token: 0x17000664 RID: 1636
		// (get) Token: 0x06002E26 RID: 11814
		public abstract override bool ContainsGenericParameters { get; }

		// Token: 0x17000665 RID: 1637
		// (get) Token: 0x06002E27 RID: 11815 RVA: 0x00032B4C File Offset: 0x00030D4C
		public sealed override MemberTypes MemberType
		{
			get
			{
				return MemberTypes.TypeInfo;
			}
		}

		// Token: 0x06002E28 RID: 11816 RVA: 0x000B1BF1 File Offset: 0x000AFDF1
		public sealed override Type MakeArrayType()
		{
			return new SignatureArrayType(this, 1, false);
		}

		// Token: 0x06002E29 RID: 11817 RVA: 0x000B1BFB File Offset: 0x000AFDFB
		public sealed override Type MakeArrayType(int rank)
		{
			if (rank <= 0)
			{
				throw new IndexOutOfRangeException();
			}
			return new SignatureArrayType(this, rank, true);
		}

		// Token: 0x06002E2A RID: 11818 RVA: 0x000B1C0F File Offset: 0x000AFE0F
		public sealed override Type MakeByRefType()
		{
			return new SignatureByRefType(this);
		}

		// Token: 0x06002E2B RID: 11819 RVA: 0x000B1C17 File Offset: 0x000AFE17
		public sealed override Type MakePointerType()
		{
			return new SignaturePointerType(this);
		}

		// Token: 0x06002E2C RID: 11820 RVA: 0x000B1C1F File Offset: 0x000AFE1F
		public sealed override Type MakeGenericType(params Type[] typeArguments)
		{
			throw new NotSupportedException("This method is not supported on signature types.");
		}

		// Token: 0x06002E2D RID: 11821 RVA: 0x000B1C2B File Offset: 0x000AFE2B
		public sealed override Type GetElementType()
		{
			return this.ElementType;
		}

		// Token: 0x06002E2E RID: 11822
		public abstract override int GetArrayRank();

		// Token: 0x06002E2F RID: 11823
		public abstract override Type GetGenericTypeDefinition();

		// Token: 0x17000666 RID: 1638
		// (get) Token: 0x06002E30 RID: 11824
		public abstract override Type[] GenericTypeArguments { get; }

		// Token: 0x06002E31 RID: 11825
		public abstract override Type[] GetGenericArguments();

		// Token: 0x17000667 RID: 1639
		// (get) Token: 0x06002E32 RID: 11826
		public abstract override int GenericParameterPosition { get; }

		// Token: 0x17000668 RID: 1640
		// (get) Token: 0x06002E33 RID: 11827
		internal abstract SignatureType ElementType { get; }

		// Token: 0x17000669 RID: 1641
		// (get) Token: 0x06002E34 RID: 11828 RVA: 0x000025B1 File Offset: 0x000007B1
		public sealed override Type UnderlyingSystemType
		{
			get
			{
				return this;
			}
		}

		// Token: 0x1700066A RID: 1642
		// (get) Token: 0x06002E35 RID: 11829
		public abstract override string Name { get; }

		// Token: 0x1700066B RID: 1643
		// (get) Token: 0x06002E36 RID: 11830
		public abstract override string Namespace { get; }

		// Token: 0x1700066C RID: 1644
		// (get) Token: 0x06002E37 RID: 11831 RVA: 0x0000823E File Offset: 0x0000643E
		public sealed override string FullName
		{
			get
			{
				return null;
			}
		}

		// Token: 0x1700066D RID: 1645
		// (get) Token: 0x06002E38 RID: 11832 RVA: 0x0000823E File Offset: 0x0000643E
		public sealed override string AssemblyQualifiedName
		{
			get
			{
				return null;
			}
		}

		// Token: 0x06002E39 RID: 11833
		public abstract override string ToString();

		// Token: 0x1700066E RID: 1646
		// (get) Token: 0x06002E3A RID: 11834 RVA: 0x000B1C1F File Offset: 0x000AFE1F
		public sealed override Assembly Assembly
		{
			get
			{
				throw new NotSupportedException("This method is not supported on signature types.");
			}
		}

		// Token: 0x1700066F RID: 1647
		// (get) Token: 0x06002E3B RID: 11835 RVA: 0x000B1C1F File Offset: 0x000AFE1F
		public sealed override Module Module
		{
			get
			{
				throw new NotSupportedException("This method is not supported on signature types.");
			}
		}

		// Token: 0x17000670 RID: 1648
		// (get) Token: 0x06002E3C RID: 11836 RVA: 0x000B1C1F File Offset: 0x000AFE1F
		public sealed override Type ReflectedType
		{
			get
			{
				throw new NotSupportedException("This method is not supported on signature types.");
			}
		}

		// Token: 0x17000671 RID: 1649
		// (get) Token: 0x06002E3D RID: 11837 RVA: 0x000B1C1F File Offset: 0x000AFE1F
		public sealed override Type BaseType
		{
			get
			{
				throw new NotSupportedException("This method is not supported on signature types.");
			}
		}

		// Token: 0x06002E3E RID: 11838 RVA: 0x000B1C1F File Offset: 0x000AFE1F
		public sealed override Type[] GetInterfaces()
		{
			throw new NotSupportedException("This method is not supported on signature types.");
		}

		// Token: 0x06002E3F RID: 11839 RVA: 0x000B1C1F File Offset: 0x000AFE1F
		public sealed override bool IsAssignableFrom(Type c)
		{
			throw new NotSupportedException("This method is not supported on signature types.");
		}

		// Token: 0x17000672 RID: 1650
		// (get) Token: 0x06002E40 RID: 11840 RVA: 0x000B1C1F File Offset: 0x000AFE1F
		public sealed override int MetadataToken
		{
			get
			{
				throw new NotSupportedException("This method is not supported on signature types.");
			}
		}

		// Token: 0x17000673 RID: 1651
		// (get) Token: 0x06002E41 RID: 11841 RVA: 0x000B1C1F File Offset: 0x000AFE1F
		public sealed override Type DeclaringType
		{
			get
			{
				throw new NotSupportedException("This method is not supported on signature types.");
			}
		}

		// Token: 0x17000674 RID: 1652
		// (get) Token: 0x06002E42 RID: 11842 RVA: 0x000B1C1F File Offset: 0x000AFE1F
		public sealed override MethodBase DeclaringMethod
		{
			get
			{
				throw new NotSupportedException("This method is not supported on signature types.");
			}
		}

		// Token: 0x06002E43 RID: 11843 RVA: 0x000B1C1F File Offset: 0x000AFE1F
		public sealed override Type[] GetGenericParameterConstraints()
		{
			throw new NotSupportedException("This method is not supported on signature types.");
		}

		// Token: 0x17000675 RID: 1653
		// (get) Token: 0x06002E44 RID: 11844 RVA: 0x000B1C1F File Offset: 0x000AFE1F
		public sealed override GenericParameterAttributes GenericParameterAttributes
		{
			get
			{
				throw new NotSupportedException("This method is not supported on signature types.");
			}
		}

		// Token: 0x06002E45 RID: 11845 RVA: 0x000B1C1F File Offset: 0x000AFE1F
		public sealed override bool IsEnumDefined(object value)
		{
			throw new NotSupportedException("This method is not supported on signature types.");
		}

		// Token: 0x06002E46 RID: 11846 RVA: 0x000B1C1F File Offset: 0x000AFE1F
		public sealed override string GetEnumName(object value)
		{
			throw new NotSupportedException("This method is not supported on signature types.");
		}

		// Token: 0x06002E47 RID: 11847 RVA: 0x000B1C1F File Offset: 0x000AFE1F
		public sealed override string[] GetEnumNames()
		{
			throw new NotSupportedException("This method is not supported on signature types.");
		}

		// Token: 0x06002E48 RID: 11848 RVA: 0x000B1C1F File Offset: 0x000AFE1F
		public sealed override Type GetEnumUnderlyingType()
		{
			throw new NotSupportedException("This method is not supported on signature types.");
		}

		// Token: 0x06002E49 RID: 11849 RVA: 0x000B1C1F File Offset: 0x000AFE1F
		public sealed override Array GetEnumValues()
		{
			throw new NotSupportedException("This method is not supported on signature types.");
		}

		// Token: 0x17000676 RID: 1654
		// (get) Token: 0x06002E4A RID: 11850 RVA: 0x000B1C34 File Offset: 0x000AFE34
		public sealed override Guid GUID
		{
			get
			{
				throw new NotSupportedException("This method is not supported on signature types.");
			}
		}

		// Token: 0x06002E4B RID: 11851 RVA: 0x000B1C1F File Offset: 0x000AFE1F
		protected sealed override TypeCode GetTypeCodeImpl()
		{
			throw new NotSupportedException("This method is not supported on signature types.");
		}

		// Token: 0x06002E4C RID: 11852 RVA: 0x000B1C1F File Offset: 0x000AFE1F
		protected sealed override TypeAttributes GetAttributeFlagsImpl()
		{
			throw new NotSupportedException("This method is not supported on signature types.");
		}

		// Token: 0x06002E4D RID: 11853 RVA: 0x000B1C1F File Offset: 0x000AFE1F
		public sealed override ConstructorInfo[] GetConstructors(BindingFlags bindingAttr)
		{
			throw new NotSupportedException("This method is not supported on signature types.");
		}

		// Token: 0x06002E4E RID: 11854 RVA: 0x000B1C1F File Offset: 0x000AFE1F
		public sealed override EventInfo GetEvent(string name, BindingFlags bindingAttr)
		{
			throw new NotSupportedException("This method is not supported on signature types.");
		}

		// Token: 0x06002E4F RID: 11855 RVA: 0x000B1C1F File Offset: 0x000AFE1F
		public sealed override EventInfo[] GetEvents(BindingFlags bindingAttr)
		{
			throw new NotSupportedException("This method is not supported on signature types.");
		}

		// Token: 0x06002E50 RID: 11856 RVA: 0x000B1C1F File Offset: 0x000AFE1F
		public sealed override FieldInfo GetField(string name, BindingFlags bindingAttr)
		{
			throw new NotSupportedException("This method is not supported on signature types.");
		}

		// Token: 0x06002E51 RID: 11857 RVA: 0x000B1C1F File Offset: 0x000AFE1F
		public sealed override FieldInfo[] GetFields(BindingFlags bindingAttr)
		{
			throw new NotSupportedException("This method is not supported on signature types.");
		}

		// Token: 0x06002E52 RID: 11858 RVA: 0x000B1C1F File Offset: 0x000AFE1F
		public sealed override MemberInfo[] GetMembers(BindingFlags bindingAttr)
		{
			throw new NotSupportedException("This method is not supported on signature types.");
		}

		// Token: 0x06002E53 RID: 11859 RVA: 0x000B1C1F File Offset: 0x000AFE1F
		public sealed override MethodInfo[] GetMethods(BindingFlags bindingAttr)
		{
			throw new NotSupportedException("This method is not supported on signature types.");
		}

		// Token: 0x06002E54 RID: 11860 RVA: 0x000B1C1F File Offset: 0x000AFE1F
		public sealed override Type GetNestedType(string name, BindingFlags bindingAttr)
		{
			throw new NotSupportedException("This method is not supported on signature types.");
		}

		// Token: 0x06002E55 RID: 11861 RVA: 0x000B1C1F File Offset: 0x000AFE1F
		public sealed override PropertyInfo[] GetProperties(BindingFlags bindingAttr)
		{
			throw new NotSupportedException("This method is not supported on signature types.");
		}

		// Token: 0x06002E56 RID: 11862 RVA: 0x000B1C1F File Offset: 0x000AFE1F
		public sealed override object InvokeMember(string name, BindingFlags invokeAttr, Binder binder, object target, object[] args, ParameterModifier[] modifiers, CultureInfo culture, string[] namedParameters)
		{
			throw new NotSupportedException("This method is not supported on signature types.");
		}

		// Token: 0x06002E57 RID: 11863 RVA: 0x000B1C1F File Offset: 0x000AFE1F
		protected sealed override MethodInfo GetMethodImpl(string name, BindingFlags bindingAttr, Binder binder, CallingConventions callConvention, Type[] types, ParameterModifier[] modifiers)
		{
			throw new NotSupportedException("This method is not supported on signature types.");
		}

		// Token: 0x06002E58 RID: 11864 RVA: 0x000B1C1F File Offset: 0x000AFE1F
		protected sealed override PropertyInfo GetPropertyImpl(string name, BindingFlags bindingAttr, Binder binder, Type returnType, Type[] types, ParameterModifier[] modifiers)
		{
			throw new NotSupportedException("This method is not supported on signature types.");
		}

		// Token: 0x06002E59 RID: 11865 RVA: 0x000B1C1F File Offset: 0x000AFE1F
		public sealed override MemberInfo[] GetMember(string name, BindingFlags bindingAttr)
		{
			throw new NotSupportedException("This method is not supported on signature types.");
		}

		// Token: 0x06002E5A RID: 11866 RVA: 0x000B1C1F File Offset: 0x000AFE1F
		public sealed override MemberInfo[] GetMember(string name, MemberTypes type, BindingFlags bindingAttr)
		{
			throw new NotSupportedException("This method is not supported on signature types.");
		}

		// Token: 0x06002E5B RID: 11867 RVA: 0x000B1C1F File Offset: 0x000AFE1F
		public sealed override MemberInfo[] GetDefaultMembers()
		{
			throw new NotSupportedException("This method is not supported on signature types.");
		}

		// Token: 0x06002E5C RID: 11868 RVA: 0x000B1C1F File Offset: 0x000AFE1F
		public sealed override object[] GetCustomAttributes(bool inherit)
		{
			throw new NotSupportedException("This method is not supported on signature types.");
		}

		// Token: 0x06002E5D RID: 11869 RVA: 0x000B1C1F File Offset: 0x000AFE1F
		public sealed override object[] GetCustomAttributes(Type attributeType, bool inherit)
		{
			throw new NotSupportedException("This method is not supported on signature types.");
		}

		// Token: 0x06002E5E RID: 11870 RVA: 0x000B1C1F File Offset: 0x000AFE1F
		public sealed override bool IsDefined(Type attributeType, bool inherit)
		{
			throw new NotSupportedException("This method is not supported on signature types.");
		}

		// Token: 0x06002E5F RID: 11871 RVA: 0x000B1C1F File Offset: 0x000AFE1F
		protected sealed override ConstructorInfo GetConstructorImpl(BindingFlags bindingAttr, Binder binder, CallingConventions callConvention, Type[] types, ParameterModifier[] modifiers)
		{
			throw new NotSupportedException("This method is not supported on signature types.");
		}

		// Token: 0x06002E60 RID: 11872 RVA: 0x000B1C1F File Offset: 0x000AFE1F
		protected sealed override bool IsCOMObjectImpl()
		{
			throw new NotSupportedException("This method is not supported on signature types.");
		}

		// Token: 0x06002E61 RID: 11873 RVA: 0x000B1C1F File Offset: 0x000AFE1F
		protected sealed override bool IsPrimitiveImpl()
		{
			throw new NotSupportedException("This method is not supported on signature types.");
		}

		// Token: 0x06002E62 RID: 11874 RVA: 0x000B1C1F File Offset: 0x000AFE1F
		protected sealed override bool IsContextfulImpl()
		{
			throw new NotSupportedException("This method is not supported on signature types.");
		}

		// Token: 0x17000677 RID: 1655
		// (get) Token: 0x06002E63 RID: 11875 RVA: 0x000B1C1F File Offset: 0x000AFE1F
		public sealed override bool IsEnum
		{
			get
			{
				throw new NotSupportedException("This method is not supported on signature types.");
			}
		}

		// Token: 0x06002E64 RID: 11876 RVA: 0x000B1C1F File Offset: 0x000AFE1F
		public sealed override bool IsEquivalentTo(Type other)
		{
			throw new NotSupportedException("This method is not supported on signature types.");
		}

		// Token: 0x06002E65 RID: 11877 RVA: 0x000B1C1F File Offset: 0x000AFE1F
		public sealed override bool IsInstanceOfType(object o)
		{
			throw new NotSupportedException("This method is not supported on signature types.");
		}

		// Token: 0x06002E66 RID: 11878 RVA: 0x000B1C1F File Offset: 0x000AFE1F
		protected sealed override bool IsMarshalByRefImpl()
		{
			throw new NotSupportedException("This method is not supported on signature types.");
		}

		// Token: 0x17000678 RID: 1656
		// (get) Token: 0x06002E67 RID: 11879 RVA: 0x000B1C1F File Offset: 0x000AFE1F
		public sealed override bool IsSerializable
		{
			get
			{
				throw new NotSupportedException("This method is not supported on signature types.");
			}
		}

		// Token: 0x06002E68 RID: 11880 RVA: 0x000B1C1F File Offset: 0x000AFE1F
		public sealed override bool IsSubclassOf(Type c)
		{
			throw new NotSupportedException("This method is not supported on signature types.");
		}

		// Token: 0x06002E69 RID: 11881 RVA: 0x000B1C1F File Offset: 0x000AFE1F
		protected sealed override bool IsValueTypeImpl()
		{
			throw new NotSupportedException("This method is not supported on signature types.");
		}

		// Token: 0x17000679 RID: 1657
		// (get) Token: 0x06002E6A RID: 11882 RVA: 0x000B1C4C File Offset: 0x000AFE4C
		public sealed override RuntimeTypeHandle TypeHandle
		{
			get
			{
				throw new NotSupportedException("This method is not supported on signature types.");
			}
		}
	}
}
