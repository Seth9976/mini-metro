using System;
using System.Globalization;
using System.Runtime.InteropServices;
using Unity;

namespace System.Reflection.Emit
{
	/// <summary>Defines and creates generic type parameters for dynamically defined generic types and methods. This class cannot be inherited. </summary>
	// Token: 0x0200065E RID: 1630
	[ComVisible(true)]
	[StructLayout(0)]
	public sealed class GenericTypeParameterBuilder : TypeInfo
	{
		// Token: 0x0600324B RID: 12875 RVA: 0x000BA5D8 File Offset: 0x000B87D8
		internal override Type InternalResolve()
		{
			if (this.mbuilder != null)
			{
				return MethodBase.GetMethodFromHandle(this.mbuilder.MethodHandleInternal, this.mbuilder.TypeBuilder.InternalResolve().TypeHandle).GetGenericArguments()[this.index];
			}
			return this.tbuilder.InternalResolve().GetGenericArguments()[this.index];
		}

		// Token: 0x0600324C RID: 12876 RVA: 0x000BA63C File Offset: 0x000B883C
		internal override Type RuntimeResolve()
		{
			if (this.mbuilder != null)
			{
				return MethodBase.GetMethodFromHandle(this.mbuilder.MethodHandleInternal, this.mbuilder.TypeBuilder.RuntimeResolve().TypeHandle).GetGenericArguments()[this.index];
			}
			return this.tbuilder.RuntimeResolve().GetGenericArguments()[this.index];
		}

		/// <summary>Not supported for incomplete generic type parameters.</summary>
		/// <returns>Not supported for incomplete generic type parameters.</returns>
		/// <param name="c">Not supported.</param>
		/// <exception cref="T:System.NotSupportedException">In all cases.</exception>
		// Token: 0x0600324D RID: 12877 RVA: 0x000BA6A0 File Offset: 0x000B88A0
		[ComVisible(true)]
		public override bool IsSubclassOf(Type c)
		{
			throw this.not_supported();
		}

		// Token: 0x0600324E RID: 12878 RVA: 0x0000C9CD File Offset: 0x0000ABCD
		protected override TypeAttributes GetAttributeFlagsImpl()
		{
			return TypeAttributes.Public;
		}

		// Token: 0x0600324F RID: 12879 RVA: 0x000BA6A0 File Offset: 0x000B88A0
		protected override ConstructorInfo GetConstructorImpl(BindingFlags bindingAttr, Binder binder, CallingConventions callConvention, Type[] types, ParameterModifier[] modifiers)
		{
			throw this.not_supported();
		}

		/// <summary>Not supported for incomplete generic type parameters.</summary>
		/// <returns>Not supported for incomplete generic type parameters.</returns>
		/// <param name="bindingAttr">Not supported.</param>
		/// <exception cref="T:System.NotSupportedException">In all cases. </exception>
		// Token: 0x06003250 RID: 12880 RVA: 0x000BA6A0 File Offset: 0x000B88A0
		[ComVisible(true)]
		public override ConstructorInfo[] GetConstructors(BindingFlags bindingAttr)
		{
			throw this.not_supported();
		}

		/// <summary>Not supported for incomplete generic type parameters.</summary>
		/// <returns>Not supported for incomplete generic type parameters.</returns>
		/// <param name="name">Not supported.</param>
		/// <param name="bindingAttr">Not supported. </param>
		/// <exception cref="T:System.NotSupportedException">In all cases.</exception>
		// Token: 0x06003251 RID: 12881 RVA: 0x000BA6A0 File Offset: 0x000B88A0
		public override EventInfo GetEvent(string name, BindingFlags bindingAttr)
		{
			throw this.not_supported();
		}

		/// <summary>Not supported for incomplete generic type parameters.</summary>
		/// <returns>Not supported for incomplete generic type parameters.</returns>
		/// <param name="bindingAttr">Not supported.</param>
		/// <exception cref="T:System.NotSupportedException">In all cases.</exception>
		// Token: 0x06003252 RID: 12882 RVA: 0x000BA6A0 File Offset: 0x000B88A0
		public override EventInfo[] GetEvents(BindingFlags bindingAttr)
		{
			throw this.not_supported();
		}

		/// <summary>Not supported for incomplete generic type parameters.</summary>
		/// <returns>Not supported for incomplete generic type parameters.</returns>
		/// <param name="name">Not supported.</param>
		/// <param name="bindingAttr">Not supported.</param>
		/// <exception cref="T:System.NotSupportedException">In all cases.</exception>
		// Token: 0x06003253 RID: 12883 RVA: 0x000BA6A0 File Offset: 0x000B88A0
		public override FieldInfo GetField(string name, BindingFlags bindingAttr)
		{
			throw this.not_supported();
		}

		/// <summary>Not supported for incomplete generic type parameters.</summary>
		/// <returns>Not supported for incomplete generic type parameters.</returns>
		/// <param name="bindingAttr">Not supported.</param>
		/// <exception cref="T:System.NotSupportedException">In all cases.</exception>
		// Token: 0x06003254 RID: 12884 RVA: 0x000BA6A0 File Offset: 0x000B88A0
		public override FieldInfo[] GetFields(BindingFlags bindingAttr)
		{
			throw this.not_supported();
		}

		/// <summary>Not supported for incomplete generic type parameters.</summary>
		/// <returns>Not supported for incomplete generic type parameters.</returns>
		/// <exception cref="T:System.NotSupportedException">In all cases.</exception>
		// Token: 0x06003255 RID: 12885 RVA: 0x000BA6A0 File Offset: 0x000B88A0
		public override Type[] GetInterfaces()
		{
			throw this.not_supported();
		}

		/// <summary>Not supported for incomplete generic type parameters.</summary>
		/// <returns>Not supported for incomplete generic type parameters.</returns>
		/// <param name="bindingAttr">Not supported.</param>
		/// <exception cref="T:System.NotSupportedException">In all cases.</exception>
		// Token: 0x06003256 RID: 12886 RVA: 0x000BA6A0 File Offset: 0x000B88A0
		public override MemberInfo[] GetMembers(BindingFlags bindingAttr)
		{
			throw this.not_supported();
		}

		/// <summary>Not supported for incomplete generic type parameters.</summary>
		/// <returns>Not supported for incomplete generic type parameters.</returns>
		/// <param name="name">Not supported.</param>
		/// <param name="type">Not supported.</param>
		/// <param name="bindingAttr">Not supported.</param>
		/// <exception cref="T:System.NotSupportedException">In all cases.</exception>
		// Token: 0x06003257 RID: 12887 RVA: 0x000BA6A0 File Offset: 0x000B88A0
		public override MemberInfo[] GetMember(string name, MemberTypes type, BindingFlags bindingAttr)
		{
			throw this.not_supported();
		}

		/// <summary>Not supported for incomplete generic type parameters.</summary>
		/// <returns>Not supported for incomplete generic type parameters.</returns>
		/// <param name="bindingAttr">Not supported.</param>
		/// <exception cref="T:System.NotSupportedException">In all cases.</exception>
		// Token: 0x06003258 RID: 12888 RVA: 0x000BA6A0 File Offset: 0x000B88A0
		public override MethodInfo[] GetMethods(BindingFlags bindingAttr)
		{
			throw this.not_supported();
		}

		// Token: 0x06003259 RID: 12889 RVA: 0x000BA6A0 File Offset: 0x000B88A0
		protected override MethodInfo GetMethodImpl(string name, BindingFlags bindingAttr, Binder binder, CallingConventions callConvention, Type[] types, ParameterModifier[] modifiers)
		{
			throw this.not_supported();
		}

		/// <summary>Not supported for incomplete generic type parameters.</summary>
		/// <returns>Not supported for incomplete generic type parameters.</returns>
		/// <param name="name">Not supported.</param>
		/// <param name="bindingAttr">Not supported.</param>
		/// <exception cref="T:System.NotSupportedException">In all cases.</exception>
		// Token: 0x0600325A RID: 12890 RVA: 0x000BA6A0 File Offset: 0x000B88A0
		public override Type GetNestedType(string name, BindingFlags bindingAttr)
		{
			throw this.not_supported();
		}

		/// <summary>Not supported for incomplete generic type parameters.</summary>
		/// <returns>Not supported for incomplete generic type parameters.</returns>
		/// <param name="bindingAttr">Not supported.</param>
		/// <exception cref="T:System.NotSupportedException">In all cases.</exception>
		// Token: 0x0600325B RID: 12891 RVA: 0x000BA6A0 File Offset: 0x000B88A0
		public override PropertyInfo[] GetProperties(BindingFlags bindingAttr)
		{
			throw this.not_supported();
		}

		// Token: 0x0600325C RID: 12892 RVA: 0x000BA6A0 File Offset: 0x000B88A0
		protected override PropertyInfo GetPropertyImpl(string name, BindingFlags bindingAttr, Binder binder, Type returnType, Type[] types, ParameterModifier[] modifiers)
		{
			throw this.not_supported();
		}

		// Token: 0x0600325D RID: 12893 RVA: 0x0000C9D0 File Offset: 0x0000ABD0
		protected override bool HasElementTypeImpl()
		{
			return false;
		}

		/// <summary>Throws a <see cref="T:System.NotSupportedException" /> exception in all cases.</summary>
		/// <returns>Throws a <see cref="T:System.NotSupportedException" /> exception in all cases.</returns>
		/// <param name="c">The object to test.</param>
		/// <exception cref="T:System.NotSupportedException">In all cases.</exception>
		// Token: 0x0600325E RID: 12894 RVA: 0x000BA6A0 File Offset: 0x000B88A0
		public override bool IsAssignableFrom(Type c)
		{
			throw this.not_supported();
		}

		// Token: 0x0600325F RID: 12895 RVA: 0x000BA6A0 File Offset: 0x000B88A0
		public override bool IsInstanceOfType(object o)
		{
			throw this.not_supported();
		}

		// Token: 0x06003260 RID: 12896 RVA: 0x0000C9D0 File Offset: 0x0000ABD0
		protected override bool IsArrayImpl()
		{
			return false;
		}

		// Token: 0x06003261 RID: 12897 RVA: 0x0000C9D0 File Offset: 0x0000ABD0
		protected override bool IsByRefImpl()
		{
			return false;
		}

		// Token: 0x06003262 RID: 12898 RVA: 0x0000C9D0 File Offset: 0x0000ABD0
		protected override bool IsCOMObjectImpl()
		{
			return false;
		}

		// Token: 0x06003263 RID: 12899 RVA: 0x0000C9D0 File Offset: 0x0000ABD0
		protected override bool IsPointerImpl()
		{
			return false;
		}

		// Token: 0x06003264 RID: 12900 RVA: 0x0000C9D0 File Offset: 0x0000ABD0
		protected override bool IsPrimitiveImpl()
		{
			return false;
		}

		// Token: 0x06003265 RID: 12901 RVA: 0x000BA6A8 File Offset: 0x000B88A8
		protected override bool IsValueTypeImpl()
		{
			return this.base_type != null && this.base_type.IsValueType;
		}

		/// <summary>Not supported for incomplete generic type parameters.</summary>
		/// <returns>Not supported for incomplete generic type parameters.</returns>
		/// <param name="name">Not supported. </param>
		/// <param name="invokeAttr">Not supported.</param>
		/// <param name="binder">Not supported.</param>
		/// <param name="target">Not supported.</param>
		/// <param name="args">Not supported.</param>
		/// <param name="modifiers">Not supported.</param>
		/// <param name="culture">Not supported.</param>
		/// <param name="namedParameters">Not supported.</param>
		/// <exception cref="T:System.NotSupportedException">In all cases.</exception>
		// Token: 0x06003266 RID: 12902 RVA: 0x000BA6A0 File Offset: 0x000B88A0
		public override object InvokeMember(string name, BindingFlags invokeAttr, Binder binder, object target, object[] args, ParameterModifier[] modifiers, CultureInfo culture, string[] namedParameters)
		{
			throw this.not_supported();
		}

		/// <summary>Throws a <see cref="T:System.NotSupportedException" /> in all cases. </summary>
		/// <returns>The type referred to by the current array type, pointer type, or ByRef type; or null if the current type is not an array type, is not a pointer type, and is not passed by reference.</returns>
		/// <exception cref="T:System.NotSupportedException">In all cases.</exception>
		// Token: 0x06003267 RID: 12903 RVA: 0x000BA6A0 File Offset: 0x000B88A0
		public override Type GetElementType()
		{
			throw this.not_supported();
		}

		/// <summary>Gets the current generic type parameter.</summary>
		/// <returns>The current <see cref="T:System.Reflection.Emit.GenericTypeParameterBuilder" /> object.</returns>
		// Token: 0x1700076C RID: 1900
		// (get) Token: 0x06003268 RID: 12904 RVA: 0x000025B1 File Offset: 0x000007B1
		public override Type UnderlyingSystemType
		{
			get
			{
				return this;
			}
		}

		/// <summary>Gets an <see cref="T:System.Reflection.Assembly" /> object representing the dynamic assembly that contains the generic type definition the current type parameter belongs to.</summary>
		/// <returns>An <see cref="T:System.Reflection.Assembly" /> object representing the dynamic assembly that contains the generic type definition the current type parameter belongs to.</returns>
		// Token: 0x1700076D RID: 1901
		// (get) Token: 0x06003269 RID: 12905 RVA: 0x000BA6C5 File Offset: 0x000B88C5
		public override Assembly Assembly
		{
			get
			{
				return this.tbuilder.Assembly;
			}
		}

		/// <summary>Gets null in all cases.</summary>
		/// <returns>A null reference (Nothing in Visual Basic) in all cases.</returns>
		// Token: 0x1700076E RID: 1902
		// (get) Token: 0x0600326A RID: 12906 RVA: 0x0000823E File Offset: 0x0000643E
		public override string AssemblyQualifiedName
		{
			get
			{
				return null;
			}
		}

		/// <summary>Gets the base type constraint of the current generic type parameter.</summary>
		/// <returns>A <see cref="T:System.Type" /> object that represents the base type constraint of the generic type parameter, or null if the type parameter has no base type constraint.</returns>
		// Token: 0x1700076F RID: 1903
		// (get) Token: 0x0600326B RID: 12907 RVA: 0x000BA6D2 File Offset: 0x000B88D2
		public override Type BaseType
		{
			get
			{
				return this.base_type;
			}
		}

		/// <summary>Gets null in all cases.</summary>
		/// <returns>A null reference (Nothing in Visual Basic) in all cases.</returns>
		// Token: 0x17000770 RID: 1904
		// (get) Token: 0x0600326C RID: 12908 RVA: 0x0000823E File Offset: 0x0000643E
		public override string FullName
		{
			get
			{
				return null;
			}
		}

		/// <summary>Not supported for incomplete generic type parameters.</summary>
		/// <returns>Not supported for incomplete generic type parameters.</returns>
		/// <exception cref="T:System.NotSupportedException">In all cases. </exception>
		// Token: 0x17000771 RID: 1905
		// (get) Token: 0x0600326D RID: 12909 RVA: 0x000BA6A0 File Offset: 0x000B88A0
		public override Guid GUID
		{
			get
			{
				throw this.not_supported();
			}
		}

		/// <summary>Not supported for incomplete generic type parameters.</summary>
		/// <returns>Not supported for incomplete generic type parameters.</returns>
		/// <param name="attributeType">Not supported.</param>
		/// <param name="inherit">Not supported.</param>
		/// <exception cref="T:System.NotSupportedException">In all cases.</exception>
		// Token: 0x0600326E RID: 12910 RVA: 0x000BA6A0 File Offset: 0x000B88A0
		public override bool IsDefined(Type attributeType, bool inherit)
		{
			throw this.not_supported();
		}

		/// <summary>Not supported for incomplete generic type parameters.</summary>
		/// <returns>Not supported for incomplete generic type parameters.</returns>
		/// <param name="inherit">Specifies whether to search this member's inheritance chain to find the attributes.</param>
		/// <exception cref="T:System.NotSupportedException">In all cases.</exception>
		// Token: 0x0600326F RID: 12911 RVA: 0x000BA6A0 File Offset: 0x000B88A0
		public override object[] GetCustomAttributes(bool inherit)
		{
			throw this.not_supported();
		}

		/// <summary>Not supported for incomplete generic type parameters.</summary>
		/// <returns>Not supported for incomplete generic type parameters.</returns>
		/// <param name="attributeType">The type of attribute to search for. Only attributes that are assignable to this type are returned.</param>
		/// <param name="inherit">Specifies whether to search this member's inheritance chain to find the attributes.</param>
		/// <exception cref="T:System.NotSupportedException">In all cases.</exception>
		// Token: 0x06003270 RID: 12912 RVA: 0x000BA6A0 File Offset: 0x000B88A0
		public override object[] GetCustomAttributes(Type attributeType, bool inherit)
		{
			throw this.not_supported();
		}

		/// <summary>Gets the name of the generic type parameter.</summary>
		/// <returns>The name of the generic type parameter.</returns>
		// Token: 0x17000772 RID: 1906
		// (get) Token: 0x06003271 RID: 12913 RVA: 0x000BA6DA File Offset: 0x000B88DA
		public override string Name
		{
			get
			{
				return this.name;
			}
		}

		/// <summary>Gets null in all cases.</summary>
		/// <returns>A null reference (Nothing in Visual Basic) in all cases.</returns>
		// Token: 0x17000773 RID: 1907
		// (get) Token: 0x06003272 RID: 12914 RVA: 0x0000823E File Offset: 0x0000643E
		public override string Namespace
		{
			get
			{
				return null;
			}
		}

		/// <summary>Gets the dynamic module that contains the generic type parameter.</summary>
		/// <returns>A <see cref="T:System.Reflection.Module" /> object that represents the dynamic module that contains the generic type parameter.</returns>
		// Token: 0x17000774 RID: 1908
		// (get) Token: 0x06003273 RID: 12915 RVA: 0x000BA6E2 File Offset: 0x000B88E2
		public override Module Module
		{
			get
			{
				return this.tbuilder.Module;
			}
		}

		/// <summary>Gets the generic type definition or generic method definition to which the generic type parameter belongs.</summary>
		/// <returns>If the type parameter belongs to a generic type, a <see cref="T:System.Type" /> object representing that generic type; if the type parameter belongs to a generic method, a <see cref="T:System.Type" /> object representing that type that declared that generic method.</returns>
		// Token: 0x17000775 RID: 1909
		// (get) Token: 0x06003274 RID: 12916 RVA: 0x000BA6EF File Offset: 0x000B88EF
		public override Type DeclaringType
		{
			get
			{
				if (!(this.mbuilder != null))
				{
					return this.tbuilder;
				}
				return this.mbuilder.DeclaringType;
			}
		}

		/// <summary>Gets the <see cref="T:System.Type" /> object that was used to obtain the <see cref="T:System.Reflection.Emit.GenericTypeParameterBuilder" />.</summary>
		/// <returns>The <see cref="T:System.Type" /> object that was used to obtain the <see cref="T:System.Reflection.Emit.GenericTypeParameterBuilder" />.</returns>
		// Token: 0x17000776 RID: 1910
		// (get) Token: 0x06003275 RID: 12917 RVA: 0x00041091 File Offset: 0x0003F291
		public override Type ReflectedType
		{
			get
			{
				return this.DeclaringType;
			}
		}

		/// <summary>Not supported for incomplete generic type parameters.</summary>
		/// <returns>Not supported for incomplete generic type parameters.</returns>
		/// <exception cref="T:System.NotSupportedException">In all cases.</exception>
		// Token: 0x17000777 RID: 1911
		// (get) Token: 0x06003276 RID: 12918 RVA: 0x000BA6A0 File Offset: 0x000B88A0
		public override RuntimeTypeHandle TypeHandle
		{
			get
			{
				throw this.not_supported();
			}
		}

		/// <summary>Not valid for generic type parameters.</summary>
		/// <returns>Not valid for generic type parameters.</returns>
		/// <exception cref="T:System.InvalidOperationException">In all cases.</exception>
		// Token: 0x06003277 RID: 12919 RVA: 0x000B1041 File Offset: 0x000AF241
		public override Type[] GetGenericArguments()
		{
			throw new InvalidOperationException();
		}

		/// <summary>Not valid for generic type parameters.</summary>
		/// <returns>Not valid for generic type parameters.</returns>
		/// <exception cref="T:System.InvalidOperationException">In all cases.</exception>
		// Token: 0x06003278 RID: 12920 RVA: 0x000B1041 File Offset: 0x000AF241
		public override Type GetGenericTypeDefinition()
		{
			throw new InvalidOperationException();
		}

		/// <summary>Gets true in all cases.</summary>
		/// <returns>true in all cases.</returns>
		// Token: 0x17000778 RID: 1912
		// (get) Token: 0x06003279 RID: 12921 RVA: 0x0000C9CD File Offset: 0x0000ABCD
		public override bool ContainsGenericParameters
		{
			get
			{
				return true;
			}
		}

		/// <summary>Gets true in all cases.</summary>
		/// <returns>true in all cases.</returns>
		// Token: 0x17000779 RID: 1913
		// (get) Token: 0x0600327A RID: 12922 RVA: 0x0000C9CD File Offset: 0x0000ABCD
		public override bool IsGenericParameter
		{
			get
			{
				return true;
			}
		}

		/// <summary>Returns false in all cases.</summary>
		/// <returns>false in all cases.</returns>
		// Token: 0x1700077A RID: 1914
		// (get) Token: 0x0600327B RID: 12923 RVA: 0x0000C9D0 File Offset: 0x0000ABD0
		public override bool IsGenericType
		{
			get
			{
				return false;
			}
		}

		/// <summary>Gets false in all cases.</summary>
		/// <returns>false in all cases.</returns>
		// Token: 0x1700077B RID: 1915
		// (get) Token: 0x0600327C RID: 12924 RVA: 0x0000C9D0 File Offset: 0x0000ABD0
		public override bool IsGenericTypeDefinition
		{
			get
			{
				return false;
			}
		}

		// Token: 0x1700077C RID: 1916
		// (get) Token: 0x0600327D RID: 12925 RVA: 0x00032BF0 File Offset: 0x00030DF0
		public override GenericParameterAttributes GenericParameterAttributes
		{
			get
			{
				throw new NotSupportedException();
			}
		}

		/// <summary>Gets the position of the type parameter in the type parameter list of the generic type or method that declared the parameter.</summary>
		/// <returns>The position of the type parameter in the type parameter list of the generic type or method that declared the parameter.</returns>
		// Token: 0x1700077D RID: 1917
		// (get) Token: 0x0600327E RID: 12926 RVA: 0x000BA711 File Offset: 0x000B8911
		public override int GenericParameterPosition
		{
			get
			{
				return this.index;
			}
		}

		// Token: 0x0600327F RID: 12927 RVA: 0x000B1041 File Offset: 0x000AF241
		public override Type[] GetGenericParameterConstraints()
		{
			throw new InvalidOperationException();
		}

		/// <summary>Gets a <see cref="T:System.Reflection.MethodInfo" /> that represents the declaring method, if the current <see cref="T:System.Reflection.Emit.GenericTypeParameterBuilder" /> represents a type parameter of a generic method.</summary>
		/// <returns>A <see cref="T:System.Reflection.MethodInfo" /> that represents the declaring method, if the current <see cref="T:System.Reflection.Emit.GenericTypeParameterBuilder" /> represents a type parameter of a generic method; otherwise, null.</returns>
		// Token: 0x1700077E RID: 1918
		// (get) Token: 0x06003280 RID: 12928 RVA: 0x000BA719 File Offset: 0x000B8919
		public override MethodBase DeclaringMethod
		{
			get
			{
				return this.mbuilder;
			}
		}

		// Token: 0x06003281 RID: 12929 RVA: 0x00037611 File Offset: 0x00035811
		private Exception not_supported()
		{
			return new NotSupportedException();
		}

		/// <summary>Returns a string representation of the current generic type parameter.</summary>
		/// <returns>A string that contains the name of the generic type parameter.</returns>
		// Token: 0x06003282 RID: 12930 RVA: 0x000BA6DA File Offset: 0x000B88DA
		public override string ToString()
		{
			return this.name;
		}

		/// <summary>Tests whether the given object is an instance of EventToken and is equal to the current instance.</summary>
		/// <returns>Returns true if <paramref name="o" /> is an instance of EventToken and equals the current instance; otherwise, false.</returns>
		/// <param name="o">The object to be compared with the current instance.</param>
		// Token: 0x06003283 RID: 12931 RVA: 0x000BA721 File Offset: 0x000B8921
		[MonoTODO]
		public override bool Equals(object o)
		{
			return base.Equals(o);
		}

		/// <summary>Returns a 32-bit integer hash code for the current instance.</summary>
		/// <returns>A 32-bit integer hash code.</returns>
		// Token: 0x06003284 RID: 12932 RVA: 0x000BA72A File Offset: 0x000B892A
		[MonoTODO]
		public override int GetHashCode()
		{
			return base.GetHashCode();
		}

		/// <summary>Returns the type of a one-dimensional array whose element type is the generic type parameter.</summary>
		/// <returns>A <see cref="T:System.Type" /> object that represents the type of a one-dimensional array whose element type is the generic type parameter.</returns>
		// Token: 0x06003285 RID: 12933 RVA: 0x000B7251 File Offset: 0x000B5451
		public override Type MakeArrayType()
		{
			return new ArrayType(this, 0);
		}

		/// <summary>Returns the type of an array whose element type is the generic type parameter, with the specified number of dimensions.</summary>
		/// <returns>A <see cref="T:System.Type" /> object that represents the type of an array whose element type is the generic type parameter, with the specified number of dimensions.</returns>
		/// <param name="rank">The number of dimensions for the array.</param>
		/// <exception cref="T:System.IndexOutOfRangeException">
		///   <paramref name="rank" /> is not a valid number of dimensions. For example, its value is less than 1.</exception>
		// Token: 0x06003286 RID: 12934 RVA: 0x000B725A File Offset: 0x000B545A
		public override Type MakeArrayType(int rank)
		{
			if (rank < 1)
			{
				throw new IndexOutOfRangeException();
			}
			return new ArrayType(this, rank);
		}

		/// <summary>Returns a <see cref="T:System.Type" /> object that represents the current generic type parameter when passed as a reference parameter.</summary>
		/// <returns>A <see cref="T:System.Type" /> object that represents the current generic type parameter when passed as a reference parameter.</returns>
		// Token: 0x06003287 RID: 12935 RVA: 0x000B726D File Offset: 0x000B546D
		public override Type MakeByRefType()
		{
			return new ByRefType(this);
		}

		/// <summary>Not valid for incomplete generic type parameters.</summary>
		/// <returns>This method is invalid for incomplete generic type parameters.</returns>
		/// <param name="typeArguments">An array of type arguments.</param>
		/// <exception cref="T:System.InvalidOperationException">In all cases.</exception>
		// Token: 0x06003288 RID: 12936 RVA: 0x000BA732 File Offset: 0x000B8932
		public override Type MakeGenericType(params Type[] typeArguments)
		{
			throw new InvalidOperationException(Environment.GetResourceString("{0} is not a GenericTypeDefinition. MakeGenericType may only be called on a type for which Type.IsGenericTypeDefinition is true."));
		}

		/// <summary>Returns a <see cref="T:System.Type" /> object that represents a pointer to the current generic type parameter.</summary>
		/// <returns>A <see cref="T:System.Type" /> object that represents a pointer to the current generic type parameter.</returns>
		// Token: 0x06003289 RID: 12937 RVA: 0x000B7275 File Offset: 0x000B5475
		public override Type MakePointerType()
		{
			return new PointerType(this);
		}

		// Token: 0x1700077F RID: 1919
		// (get) Token: 0x0600328A RID: 12938 RVA: 0x0000C9D0 File Offset: 0x0000ABD0
		internal override bool IsUserType
		{
			get
			{
				return false;
			}
		}

		// Token: 0x0600328B RID: 12939 RVA: 0x00017FA9 File Offset: 0x000161A9
		internal GenericTypeParameterBuilder()
		{
			ThrowStub.ThrowNotSupportedException();
		}

		// Token: 0x04001A38 RID: 6712
		private TypeBuilder tbuilder;

		// Token: 0x04001A39 RID: 6713
		private MethodBuilder mbuilder;

		// Token: 0x04001A3A RID: 6714
		private string name;

		// Token: 0x04001A3B RID: 6715
		private int index;

		// Token: 0x04001A3C RID: 6716
		private Type base_type;

		// Token: 0x04001A3D RID: 6717
		private Type[] iface_constraints;

		// Token: 0x04001A3E RID: 6718
		private CustomAttributeBuilder[] cattrs;

		// Token: 0x04001A3F RID: 6719
		private GenericParameterAttributes attrs;
	}
}
