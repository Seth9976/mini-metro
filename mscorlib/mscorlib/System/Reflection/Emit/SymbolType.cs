using System;
using System.Globalization;
using System.Runtime.InteropServices;

namespace System.Reflection.Emit
{
	// Token: 0x02000648 RID: 1608
	[StructLayout(0)]
	internal abstract class SymbolType : TypeInfo
	{
		// Token: 0x17000714 RID: 1812
		// (get) Token: 0x060030EE RID: 12526 RVA: 0x000B716D File Offset: 0x000B536D
		public override Guid GUID
		{
			get
			{
				throw new NotSupportedException(Environment.GetResourceString("Not supported in a non-reflected type."));
			}
		}

		// Token: 0x060030EF RID: 12527 RVA: 0x000B716D File Offset: 0x000B536D
		public override object InvokeMember(string name, BindingFlags invokeAttr, Binder binder, object target, object[] args, ParameterModifier[] modifiers, CultureInfo culture, string[] namedParameters)
		{
			throw new NotSupportedException(Environment.GetResourceString("Not supported in a non-reflected type."));
		}

		// Token: 0x17000715 RID: 1813
		// (get) Token: 0x060030F0 RID: 12528 RVA: 0x000B7180 File Offset: 0x000B5380
		public override Module Module
		{
			get
			{
				Type type = this.m_baseType;
				while (type is SymbolType)
				{
					type = ((SymbolType)type).m_baseType;
				}
				return type.Module;
			}
		}

		// Token: 0x17000716 RID: 1814
		// (get) Token: 0x060030F1 RID: 12529 RVA: 0x000B71B0 File Offset: 0x000B53B0
		public override Assembly Assembly
		{
			get
			{
				Type type = this.m_baseType;
				while (type is SymbolType)
				{
					type = ((SymbolType)type).m_baseType;
				}
				return type.Assembly;
			}
		}

		// Token: 0x17000717 RID: 1815
		// (get) Token: 0x060030F2 RID: 12530 RVA: 0x000B716D File Offset: 0x000B536D
		public override RuntimeTypeHandle TypeHandle
		{
			get
			{
				throw new NotSupportedException(Environment.GetResourceString("Not supported in a non-reflected type."));
			}
		}

		// Token: 0x17000718 RID: 1816
		// (get) Token: 0x060030F3 RID: 12531 RVA: 0x000B71E0 File Offset: 0x000B53E0
		public override string Namespace
		{
			get
			{
				return this.m_baseType.Namespace;
			}
		}

		// Token: 0x17000719 RID: 1817
		// (get) Token: 0x060030F4 RID: 12532 RVA: 0x000B71ED File Offset: 0x000B53ED
		public override Type BaseType
		{
			get
			{
				return typeof(Array);
			}
		}

		// Token: 0x060030F5 RID: 12533 RVA: 0x000B716D File Offset: 0x000B536D
		protected override ConstructorInfo GetConstructorImpl(BindingFlags bindingAttr, Binder binder, CallingConventions callConvention, Type[] types, ParameterModifier[] modifiers)
		{
			throw new NotSupportedException(Environment.GetResourceString("Not supported in a non-reflected type."));
		}

		// Token: 0x060030F6 RID: 12534 RVA: 0x000B716D File Offset: 0x000B536D
		[ComVisible(true)]
		public override ConstructorInfo[] GetConstructors(BindingFlags bindingAttr)
		{
			throw new NotSupportedException(Environment.GetResourceString("Not supported in a non-reflected type."));
		}

		// Token: 0x060030F7 RID: 12535 RVA: 0x000B716D File Offset: 0x000B536D
		protected override MethodInfo GetMethodImpl(string name, BindingFlags bindingAttr, Binder binder, CallingConventions callConvention, Type[] types, ParameterModifier[] modifiers)
		{
			throw new NotSupportedException(Environment.GetResourceString("Not supported in a non-reflected type."));
		}

		// Token: 0x060030F8 RID: 12536 RVA: 0x000B716D File Offset: 0x000B536D
		public override MethodInfo[] GetMethods(BindingFlags bindingAttr)
		{
			throw new NotSupportedException(Environment.GetResourceString("Not supported in a non-reflected type."));
		}

		// Token: 0x060030F9 RID: 12537 RVA: 0x000B716D File Offset: 0x000B536D
		public override FieldInfo GetField(string name, BindingFlags bindingAttr)
		{
			throw new NotSupportedException(Environment.GetResourceString("Not supported in a non-reflected type."));
		}

		// Token: 0x060030FA RID: 12538 RVA: 0x000B716D File Offset: 0x000B536D
		public override FieldInfo[] GetFields(BindingFlags bindingAttr)
		{
			throw new NotSupportedException(Environment.GetResourceString("Not supported in a non-reflected type."));
		}

		// Token: 0x060030FB RID: 12539 RVA: 0x000B716D File Offset: 0x000B536D
		public override Type[] GetInterfaces()
		{
			throw new NotSupportedException(Environment.GetResourceString("Not supported in a non-reflected type."));
		}

		// Token: 0x060030FC RID: 12540 RVA: 0x000B716D File Offset: 0x000B536D
		public override EventInfo GetEvent(string name, BindingFlags bindingAttr)
		{
			throw new NotSupportedException(Environment.GetResourceString("Not supported in a non-reflected type."));
		}

		// Token: 0x060030FD RID: 12541 RVA: 0x000B716D File Offset: 0x000B536D
		protected override PropertyInfo GetPropertyImpl(string name, BindingFlags bindingAttr, Binder binder, Type returnType, Type[] types, ParameterModifier[] modifiers)
		{
			throw new NotSupportedException(Environment.GetResourceString("Not supported in a non-reflected type."));
		}

		// Token: 0x060030FE RID: 12542 RVA: 0x000B716D File Offset: 0x000B536D
		public override PropertyInfo[] GetProperties(BindingFlags bindingAttr)
		{
			throw new NotSupportedException(Environment.GetResourceString("Not supported in a non-reflected type."));
		}

		// Token: 0x060030FF RID: 12543 RVA: 0x000B716D File Offset: 0x000B536D
		public override Type GetNestedType(string name, BindingFlags bindingAttr)
		{
			throw new NotSupportedException(Environment.GetResourceString("Not supported in a non-reflected type."));
		}

		// Token: 0x06003100 RID: 12544 RVA: 0x000B716D File Offset: 0x000B536D
		public override MemberInfo[] GetMember(string name, MemberTypes type, BindingFlags bindingAttr)
		{
			throw new NotSupportedException(Environment.GetResourceString("Not supported in a non-reflected type."));
		}

		// Token: 0x06003101 RID: 12545 RVA: 0x000B716D File Offset: 0x000B536D
		public override MemberInfo[] GetMembers(BindingFlags bindingAttr)
		{
			throw new NotSupportedException(Environment.GetResourceString("Not supported in a non-reflected type."));
		}

		// Token: 0x06003102 RID: 12546 RVA: 0x000B716D File Offset: 0x000B536D
		public override EventInfo[] GetEvents(BindingFlags bindingAttr)
		{
			throw new NotSupportedException(Environment.GetResourceString("Not supported in a non-reflected type."));
		}

		// Token: 0x06003103 RID: 12547 RVA: 0x000B71FC File Offset: 0x000B53FC
		protected override TypeAttributes GetAttributeFlagsImpl()
		{
			Type type = this.m_baseType;
			while (type is SymbolType)
			{
				type = ((SymbolType)type).m_baseType;
			}
			return type.Attributes;
		}

		// Token: 0x06003104 RID: 12548 RVA: 0x0000C9D0 File Offset: 0x0000ABD0
		protected override bool IsPrimitiveImpl()
		{
			return false;
		}

		// Token: 0x06003105 RID: 12549 RVA: 0x0000C9D0 File Offset: 0x0000ABD0
		protected override bool IsValueTypeImpl()
		{
			return false;
		}

		// Token: 0x06003106 RID: 12550 RVA: 0x0000C9D0 File Offset: 0x0000ABD0
		protected override bool IsCOMObjectImpl()
		{
			return false;
		}

		// Token: 0x1700071A RID: 1818
		// (get) Token: 0x06003107 RID: 12551 RVA: 0x0000C9D0 File Offset: 0x0000ABD0
		public override bool IsConstructedGenericType
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06003108 RID: 12552 RVA: 0x000B722C File Offset: 0x000B542C
		public override Type GetElementType()
		{
			return this.m_baseType;
		}

		// Token: 0x06003109 RID: 12553 RVA: 0x000B7234 File Offset: 0x000B5434
		protected override bool HasElementTypeImpl()
		{
			return this.m_baseType != null;
		}

		// Token: 0x0600310A RID: 12554 RVA: 0x000B716D File Offset: 0x000B536D
		public override object[] GetCustomAttributes(bool inherit)
		{
			throw new NotSupportedException(Environment.GetResourceString("Not supported in a non-reflected type."));
		}

		// Token: 0x0600310B RID: 12555 RVA: 0x000B716D File Offset: 0x000B536D
		public override object[] GetCustomAttributes(Type attributeType, bool inherit)
		{
			throw new NotSupportedException(Environment.GetResourceString("Not supported in a non-reflected type."));
		}

		// Token: 0x0600310C RID: 12556 RVA: 0x000B716D File Offset: 0x000B536D
		public override bool IsDefined(Type attributeType, bool inherit)
		{
			throw new NotSupportedException(Environment.GetResourceString("Not supported in a non-reflected type."));
		}

		// Token: 0x0600310D RID: 12557 RVA: 0x000B7242 File Offset: 0x000B5442
		internal SymbolType(Type elementType)
		{
			this.m_baseType = elementType;
		}

		// Token: 0x0600310E RID: 12558
		internal abstract string FormatName(string elementName);

		// Token: 0x0600310F RID: 12559 RVA: 0x0000C9D0 File Offset: 0x0000ABD0
		protected override bool IsArrayImpl()
		{
			return false;
		}

		// Token: 0x06003110 RID: 12560 RVA: 0x0000C9D0 File Offset: 0x0000ABD0
		protected override bool IsByRefImpl()
		{
			return false;
		}

		// Token: 0x06003111 RID: 12561 RVA: 0x0000C9D0 File Offset: 0x0000ABD0
		protected override bool IsPointerImpl()
		{
			return false;
		}

		// Token: 0x06003112 RID: 12562 RVA: 0x000B7251 File Offset: 0x000B5451
		public override Type MakeArrayType()
		{
			return new ArrayType(this, 0);
		}

		// Token: 0x06003113 RID: 12563 RVA: 0x000B725A File Offset: 0x000B545A
		public override Type MakeArrayType(int rank)
		{
			if (rank < 1)
			{
				throw new IndexOutOfRangeException();
			}
			return new ArrayType(this, rank);
		}

		// Token: 0x06003114 RID: 12564 RVA: 0x000B726D File Offset: 0x000B546D
		public override Type MakeByRefType()
		{
			return new ByRefType(this);
		}

		// Token: 0x06003115 RID: 12565 RVA: 0x000B7275 File Offset: 0x000B5475
		public override Type MakePointerType()
		{
			return new PointerType(this);
		}

		// Token: 0x06003116 RID: 12566 RVA: 0x000B727D File Offset: 0x000B547D
		public override string ToString()
		{
			return this.FormatName(this.m_baseType.ToString());
		}

		// Token: 0x1700071B RID: 1819
		// (get) Token: 0x06003117 RID: 12567 RVA: 0x000B7290 File Offset: 0x000B5490
		public override string AssemblyQualifiedName
		{
			get
			{
				string text = this.FormatName(this.m_baseType.FullName);
				if (text == null)
				{
					return null;
				}
				return text + ", " + this.m_baseType.Assembly.FullName;
			}
		}

		// Token: 0x1700071C RID: 1820
		// (get) Token: 0x06003118 RID: 12568 RVA: 0x000B72CF File Offset: 0x000B54CF
		public override string FullName
		{
			get
			{
				return this.FormatName(this.m_baseType.FullName);
			}
		}

		// Token: 0x1700071D RID: 1821
		// (get) Token: 0x06003119 RID: 12569 RVA: 0x000B72E2 File Offset: 0x000B54E2
		public override string Name
		{
			get
			{
				return this.FormatName(this.m_baseType.Name);
			}
		}

		// Token: 0x1700071E RID: 1822
		// (get) Token: 0x0600311A RID: 12570 RVA: 0x000025B1 File Offset: 0x000007B1
		public override Type UnderlyingSystemType
		{
			get
			{
				return this;
			}
		}

		// Token: 0x1700071F RID: 1823
		// (get) Token: 0x0600311B RID: 12571 RVA: 0x000B72F5 File Offset: 0x000B54F5
		internal override bool IsUserType
		{
			get
			{
				return this.m_baseType.IsUserType;
			}
		}

		// Token: 0x0600311C RID: 12572 RVA: 0x000B7302 File Offset: 0x000B5502
		internal override Type RuntimeResolve()
		{
			return this.InternalResolve();
		}

		// Token: 0x040019A9 RID: 6569
		internal Type m_baseType;
	}
}
