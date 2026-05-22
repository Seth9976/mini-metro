using System;
using System.Collections;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Text;

namespace System.Reflection.Emit
{
	// Token: 0x0200067A RID: 1658
	[StructLayout(0)]
	internal sealed class TypeBuilderInstantiation : TypeInfo
	{
		// Token: 0x06003457 RID: 13399 RVA: 0x000C2E2C File Offset: 0x000C102C
		internal TypeBuilderInstantiation(Type tb, Type[] args)
		{
			this.generic_type = tb;
			this.type_arguments = args;
		}

		// Token: 0x06003458 RID: 13400 RVA: 0x000C2E44 File Offset: 0x000C1044
		internal override Type InternalResolve()
		{
			Type type = this.generic_type.InternalResolve();
			Type[] array = new Type[this.type_arguments.Length];
			for (int i = 0; i < this.type_arguments.Length; i++)
			{
				array[i] = this.type_arguments[i].InternalResolve();
			}
			return type.MakeGenericType(array);
		}

		// Token: 0x06003459 RID: 13401 RVA: 0x000C2E98 File Offset: 0x000C1098
		internal override Type RuntimeResolve()
		{
			TypeBuilder typeBuilder = this.generic_type as TypeBuilder;
			if (typeBuilder != null && !typeBuilder.IsCreated())
			{
				AppDomain.CurrentDomain.DoTypeBuilderResolve(typeBuilder);
			}
			for (int i = 0; i < this.type_arguments.Length; i++)
			{
				TypeBuilder typeBuilder2 = this.type_arguments[i] as TypeBuilder;
				if (typeBuilder2 != null && !typeBuilder2.IsCreated())
				{
					AppDomain.CurrentDomain.DoTypeBuilderResolve(typeBuilder2);
				}
			}
			return this.InternalResolve();
		}

		// Token: 0x170007D8 RID: 2008
		// (get) Token: 0x0600345A RID: 13402 RVA: 0x000C2F08 File Offset: 0x000C1108
		internal bool IsCreated
		{
			get
			{
				TypeBuilder typeBuilder = this.generic_type as TypeBuilder;
				return !(typeBuilder != null) || typeBuilder.is_created;
			}
		}

		// Token: 0x0600345B RID: 13403 RVA: 0x000C2F32 File Offset: 0x000C1132
		internal Type InflateType(Type type)
		{
			return TypeBuilderInstantiation.InflateType(type, this.type_arguments, null);
		}

		// Token: 0x0600345C RID: 13404 RVA: 0x000C2F44 File Offset: 0x000C1144
		internal static Type InflateType(Type type, Type[] type_args, Type[] method_args)
		{
			if (type == null)
			{
				return null;
			}
			if (!type.IsGenericParameter && !type.ContainsGenericParameters)
			{
				return type;
			}
			if (type.IsGenericParameter)
			{
				if (type.DeclaringMethod == null)
				{
					if (type_args != null)
					{
						return type_args[type.GenericParameterPosition];
					}
					return type;
				}
				else
				{
					if (method_args != null)
					{
						return method_args[type.GenericParameterPosition];
					}
					return type;
				}
			}
			else
			{
				if (type.IsPointer)
				{
					return TypeBuilderInstantiation.InflateType(type.GetElementType(), type_args, method_args).MakePointerType();
				}
				if (type.IsByRef)
				{
					return TypeBuilderInstantiation.InflateType(type.GetElementType(), type_args, method_args).MakeByRefType();
				}
				if (!type.IsArray)
				{
					Type[] genericArguments = type.GetGenericArguments();
					for (int i = 0; i < genericArguments.Length; i++)
					{
						genericArguments[i] = TypeBuilderInstantiation.InflateType(genericArguments[i], type_args, method_args);
					}
					return (type.IsGenericTypeDefinition ? type : type.GetGenericTypeDefinition()).MakeGenericType(genericArguments);
				}
				if (type.GetArrayRank() > 1)
				{
					return TypeBuilderInstantiation.InflateType(type.GetElementType(), type_args, method_args).MakeArrayType(type.GetArrayRank());
				}
				if (type.ToString().EndsWith("[*]", StringComparison.Ordinal))
				{
					return TypeBuilderInstantiation.InflateType(type.GetElementType(), type_args, method_args).MakeArrayType(1);
				}
				return TypeBuilderInstantiation.InflateType(type.GetElementType(), type_args, method_args).MakeArrayType();
			}
		}

		// Token: 0x170007D9 RID: 2009
		// (get) Token: 0x0600345D RID: 13405 RVA: 0x000C3073 File Offset: 0x000C1273
		public override Type BaseType
		{
			get
			{
				return this.generic_type.BaseType;
			}
		}

		// Token: 0x0600345E RID: 13406 RVA: 0x00032BF0 File Offset: 0x00030DF0
		public override Type[] GetInterfaces()
		{
			throw new NotSupportedException();
		}

		// Token: 0x0600345F RID: 13407 RVA: 0x000C3080 File Offset: 0x000C1280
		protected override bool IsValueTypeImpl()
		{
			return this.generic_type.IsValueType;
		}

		// Token: 0x06003460 RID: 13408 RVA: 0x000C3090 File Offset: 0x000C1290
		internal override MethodInfo GetMethod(MethodInfo fromNoninstanciated)
		{
			if (this.methods == null)
			{
				this.methods = new Hashtable();
			}
			if (!this.methods.ContainsKey(fromNoninstanciated))
			{
				this.methods[fromNoninstanciated] = new MethodOnTypeBuilderInst(this, fromNoninstanciated);
			}
			return (MethodInfo)this.methods[fromNoninstanciated];
		}

		// Token: 0x06003461 RID: 13409 RVA: 0x000C30E4 File Offset: 0x000C12E4
		internal override ConstructorInfo GetConstructor(ConstructorInfo fromNoninstanciated)
		{
			if (this.ctors == null)
			{
				this.ctors = new Hashtable();
			}
			if (!this.ctors.ContainsKey(fromNoninstanciated))
			{
				this.ctors[fromNoninstanciated] = new ConstructorOnTypeBuilderInst(this, fromNoninstanciated);
			}
			return (ConstructorInfo)this.ctors[fromNoninstanciated];
		}

		// Token: 0x06003462 RID: 13410 RVA: 0x000C3138 File Offset: 0x000C1338
		internal override FieldInfo GetField(FieldInfo fromNoninstanciated)
		{
			if (this.fields == null)
			{
				this.fields = new Hashtable();
			}
			if (!this.fields.ContainsKey(fromNoninstanciated))
			{
				this.fields[fromNoninstanciated] = new FieldOnTypeBuilderInst(this, fromNoninstanciated);
			}
			return (FieldInfo)this.fields[fromNoninstanciated];
		}

		// Token: 0x06003463 RID: 13411 RVA: 0x00032BF0 File Offset: 0x00030DF0
		public override MethodInfo[] GetMethods(BindingFlags bf)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06003464 RID: 13412 RVA: 0x00032BF0 File Offset: 0x00030DF0
		public override ConstructorInfo[] GetConstructors(BindingFlags bf)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06003465 RID: 13413 RVA: 0x00032BF0 File Offset: 0x00030DF0
		public override FieldInfo[] GetFields(BindingFlags bf)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06003466 RID: 13414 RVA: 0x00032BF0 File Offset: 0x00030DF0
		public override PropertyInfo[] GetProperties(BindingFlags bf)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06003467 RID: 13415 RVA: 0x00032BF0 File Offset: 0x00030DF0
		public override EventInfo[] GetEvents(BindingFlags bf)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06003468 RID: 13416 RVA: 0x00032BF0 File Offset: 0x00030DF0
		public override bool IsAssignableFrom(Type c)
		{
			throw new NotSupportedException();
		}

		// Token: 0x170007DA RID: 2010
		// (get) Token: 0x06003469 RID: 13417 RVA: 0x000025B1 File Offset: 0x000007B1
		public override Type UnderlyingSystemType
		{
			get
			{
				return this;
			}
		}

		// Token: 0x170007DB RID: 2011
		// (get) Token: 0x0600346A RID: 13418 RVA: 0x000C318A File Offset: 0x000C138A
		public override Assembly Assembly
		{
			get
			{
				return this.generic_type.Assembly;
			}
		}

		// Token: 0x170007DC RID: 2012
		// (get) Token: 0x0600346B RID: 13419 RVA: 0x000C3197 File Offset: 0x000C1397
		public override Module Module
		{
			get
			{
				return this.generic_type.Module;
			}
		}

		// Token: 0x170007DD RID: 2013
		// (get) Token: 0x0600346C RID: 13420 RVA: 0x000C31A4 File Offset: 0x000C13A4
		public override string Name
		{
			get
			{
				return this.generic_type.Name;
			}
		}

		// Token: 0x170007DE RID: 2014
		// (get) Token: 0x0600346D RID: 13421 RVA: 0x000C31B1 File Offset: 0x000C13B1
		public override string Namespace
		{
			get
			{
				return this.generic_type.Namespace;
			}
		}

		// Token: 0x170007DF RID: 2015
		// (get) Token: 0x0600346E RID: 13422 RVA: 0x000C31BE File Offset: 0x000C13BE
		public override string FullName
		{
			get
			{
				return this.format_name(true, false);
			}
		}

		// Token: 0x170007E0 RID: 2016
		// (get) Token: 0x0600346F RID: 13423 RVA: 0x000C31C8 File Offset: 0x000C13C8
		public override string AssemblyQualifiedName
		{
			get
			{
				return this.format_name(true, true);
			}
		}

		// Token: 0x170007E1 RID: 2017
		// (get) Token: 0x06003470 RID: 13424 RVA: 0x00032BF0 File Offset: 0x00030DF0
		public override Guid GUID
		{
			get
			{
				throw new NotSupportedException();
			}
		}

		// Token: 0x06003471 RID: 13425 RVA: 0x000C31D4 File Offset: 0x000C13D4
		private string format_name(bool full_name, bool assembly_qualified)
		{
			StringBuilder stringBuilder = new StringBuilder(this.generic_type.FullName);
			stringBuilder.Append("[");
			for (int i = 0; i < this.type_arguments.Length; i++)
			{
				if (i > 0)
				{
					stringBuilder.Append(",");
				}
				string text;
				if (full_name)
				{
					string fullName = this.type_arguments[i].Assembly.FullName;
					text = this.type_arguments[i].FullName;
					if (text != null && fullName != null)
					{
						text = text + ", " + fullName;
					}
				}
				else
				{
					text = this.type_arguments[i].ToString();
				}
				if (text == null)
				{
					return null;
				}
				if (full_name)
				{
					stringBuilder.Append("[");
				}
				stringBuilder.Append(text);
				if (full_name)
				{
					stringBuilder.Append("]");
				}
			}
			stringBuilder.Append("]");
			if (assembly_qualified)
			{
				stringBuilder.Append(", ");
				stringBuilder.Append(this.generic_type.Assembly.FullName);
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06003472 RID: 13426 RVA: 0x000C32D1 File Offset: 0x000C14D1
		public override string ToString()
		{
			return this.format_name(false, false);
		}

		// Token: 0x06003473 RID: 13427 RVA: 0x000C32DB File Offset: 0x000C14DB
		public override Type GetGenericTypeDefinition()
		{
			return this.generic_type;
		}

		// Token: 0x06003474 RID: 13428 RVA: 0x000C32E4 File Offset: 0x000C14E4
		public override Type[] GetGenericArguments()
		{
			Type[] array = new Type[this.type_arguments.Length];
			this.type_arguments.CopyTo(array, 0);
			return array;
		}

		// Token: 0x170007E2 RID: 2018
		// (get) Token: 0x06003475 RID: 13429 RVA: 0x000C3310 File Offset: 0x000C1510
		public override bool ContainsGenericParameters
		{
			get
			{
				Type[] array = this.type_arguments;
				for (int i = 0; i < array.Length; i++)
				{
					if (array[i].ContainsGenericParameters)
					{
						return true;
					}
				}
				return false;
			}
		}

		// Token: 0x170007E3 RID: 2019
		// (get) Token: 0x06003476 RID: 13430 RVA: 0x0000C9D0 File Offset: 0x0000ABD0
		public override bool IsGenericTypeDefinition
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170007E4 RID: 2020
		// (get) Token: 0x06003477 RID: 13431 RVA: 0x0000C9CD File Offset: 0x0000ABCD
		public override bool IsGenericType
		{
			get
			{
				return true;
			}
		}

		// Token: 0x170007E5 RID: 2021
		// (get) Token: 0x06003478 RID: 13432 RVA: 0x000C333F File Offset: 0x000C153F
		public override Type DeclaringType
		{
			get
			{
				return this.generic_type.DeclaringType;
			}
		}

		// Token: 0x170007E6 RID: 2022
		// (get) Token: 0x06003479 RID: 13433 RVA: 0x00032BF0 File Offset: 0x00030DF0
		public override RuntimeTypeHandle TypeHandle
		{
			get
			{
				throw new NotSupportedException();
			}
		}

		// Token: 0x0600347A RID: 13434 RVA: 0x000B7251 File Offset: 0x000B5451
		public override Type MakeArrayType()
		{
			return new ArrayType(this, 0);
		}

		// Token: 0x0600347B RID: 13435 RVA: 0x000B725A File Offset: 0x000B545A
		public override Type MakeArrayType(int rank)
		{
			if (rank < 1)
			{
				throw new IndexOutOfRangeException();
			}
			return new ArrayType(this, rank);
		}

		// Token: 0x0600347C RID: 13436 RVA: 0x000B726D File Offset: 0x000B546D
		public override Type MakeByRefType()
		{
			return new ByRefType(this);
		}

		// Token: 0x0600347D RID: 13437 RVA: 0x000B7275 File Offset: 0x000B5475
		public override Type MakePointerType()
		{
			return new PointerType(this);
		}

		// Token: 0x0600347E RID: 13438 RVA: 0x00032BF0 File Offset: 0x00030DF0
		public override Type GetElementType()
		{
			throw new NotSupportedException();
		}

		// Token: 0x0600347F RID: 13439 RVA: 0x0000C9D0 File Offset: 0x0000ABD0
		protected override bool HasElementTypeImpl()
		{
			return false;
		}

		// Token: 0x06003480 RID: 13440 RVA: 0x0000C9D0 File Offset: 0x0000ABD0
		protected override bool IsCOMObjectImpl()
		{
			return false;
		}

		// Token: 0x06003481 RID: 13441 RVA: 0x0000C9D0 File Offset: 0x0000ABD0
		protected override bool IsPrimitiveImpl()
		{
			return false;
		}

		// Token: 0x06003482 RID: 13442 RVA: 0x0000C9D0 File Offset: 0x0000ABD0
		protected override bool IsArrayImpl()
		{
			return false;
		}

		// Token: 0x06003483 RID: 13443 RVA: 0x0000C9D0 File Offset: 0x0000ABD0
		protected override bool IsByRefImpl()
		{
			return false;
		}

		// Token: 0x06003484 RID: 13444 RVA: 0x0000C9D0 File Offset: 0x0000ABD0
		protected override bool IsPointerImpl()
		{
			return false;
		}

		// Token: 0x06003485 RID: 13445 RVA: 0x000C334C File Offset: 0x000C154C
		protected override TypeAttributes GetAttributeFlagsImpl()
		{
			return this.generic_type.Attributes;
		}

		// Token: 0x06003486 RID: 13446 RVA: 0x00032BF0 File Offset: 0x00030DF0
		public override EventInfo GetEvent(string name, BindingFlags bindingAttr)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06003487 RID: 13447 RVA: 0x00032BF0 File Offset: 0x00030DF0
		public override FieldInfo GetField(string name, BindingFlags bindingAttr)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06003488 RID: 13448 RVA: 0x00032BF0 File Offset: 0x00030DF0
		public override MemberInfo[] GetMembers(BindingFlags bindingAttr)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06003489 RID: 13449 RVA: 0x00032BF0 File Offset: 0x00030DF0
		public override Type GetNestedType(string name, BindingFlags bindingAttr)
		{
			throw new NotSupportedException();
		}

		// Token: 0x0600348A RID: 13450 RVA: 0x00032BF0 File Offset: 0x00030DF0
		public override object InvokeMember(string name, BindingFlags invokeAttr, Binder binder, object target, object[] args, ParameterModifier[] modifiers, CultureInfo culture, string[] namedParameters)
		{
			throw new NotSupportedException();
		}

		// Token: 0x0600348B RID: 13451 RVA: 0x00032BF0 File Offset: 0x00030DF0
		protected override MethodInfo GetMethodImpl(string name, BindingFlags bindingAttr, Binder binder, CallingConventions callConvention, Type[] types, ParameterModifier[] modifiers)
		{
			throw new NotSupportedException();
		}

		// Token: 0x0600348C RID: 13452 RVA: 0x00032BF0 File Offset: 0x00030DF0
		protected override PropertyInfo GetPropertyImpl(string name, BindingFlags bindingAttr, Binder binder, Type returnType, Type[] types, ParameterModifier[] modifiers)
		{
			throw new NotSupportedException();
		}

		// Token: 0x0600348D RID: 13453 RVA: 0x00032BF0 File Offset: 0x00030DF0
		protected override ConstructorInfo GetConstructorImpl(BindingFlags bindingAttr, Binder binder, CallingConventions callConvention, Type[] types, ParameterModifier[] modifiers)
		{
			throw new NotSupportedException();
		}

		// Token: 0x0600348E RID: 13454 RVA: 0x00032BF0 File Offset: 0x00030DF0
		public override bool IsDefined(Type attributeType, bool inherit)
		{
			throw new NotSupportedException();
		}

		// Token: 0x0600348F RID: 13455 RVA: 0x000C3359 File Offset: 0x000C1559
		public override object[] GetCustomAttributes(bool inherit)
		{
			if (this.IsCreated)
			{
				return this.generic_type.GetCustomAttributes(inherit);
			}
			throw new NotSupportedException();
		}

		// Token: 0x06003490 RID: 13456 RVA: 0x000C3375 File Offset: 0x000C1575
		public override object[] GetCustomAttributes(Type attributeType, bool inherit)
		{
			if (this.IsCreated)
			{
				return this.generic_type.GetCustomAttributes(attributeType, inherit);
			}
			throw new NotSupportedException();
		}

		// Token: 0x170007E7 RID: 2023
		// (get) Token: 0x06003491 RID: 13457 RVA: 0x000C3394 File Offset: 0x000C1594
		internal override bool IsUserType
		{
			get
			{
				Type[] array = this.type_arguments;
				for (int i = 0; i < array.Length; i++)
				{
					if (array[i].IsUserType)
					{
						return true;
					}
				}
				return false;
			}
		}

		// Token: 0x06003492 RID: 13458 RVA: 0x000C33C3 File Offset: 0x000C15C3
		internal static Type MakeGenericType(Type type, Type[] typeArguments)
		{
			return new TypeBuilderInstantiation(type, typeArguments);
		}

		// Token: 0x170007E8 RID: 2024
		// (get) Token: 0x06003493 RID: 13459 RVA: 0x0000C9CD File Offset: 0x0000ABCD
		public override bool IsConstructedGenericType
		{
			get
			{
				return true;
			}
		}

		// Token: 0x04001BEE RID: 7150
		internal Type generic_type;

		// Token: 0x04001BEF RID: 7151
		private Type[] type_arguments;

		// Token: 0x04001BF0 RID: 7152
		private Hashtable fields;

		// Token: 0x04001BF1 RID: 7153
		private Hashtable ctors;

		// Token: 0x04001BF2 RID: 7154
		private Hashtable methods;
	}
}
