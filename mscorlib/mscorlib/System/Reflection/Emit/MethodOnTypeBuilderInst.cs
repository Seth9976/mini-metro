using System;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Text;

namespace System.Reflection.Emit
{
	// Token: 0x0200066B RID: 1643
	[StructLayout(0)]
	internal class MethodOnTypeBuilderInst : MethodInfo
	{
		// Token: 0x06003324 RID: 13092 RVA: 0x000BD494 File Offset: 0x000BB694
		public MethodOnTypeBuilderInst(TypeBuilderInstantiation instantiation, MethodInfo base_method)
		{
			this.instantiation = instantiation;
			this.base_method = base_method;
		}

		// Token: 0x06003325 RID: 13093 RVA: 0x000BD4AC File Offset: 0x000BB6AC
		internal MethodOnTypeBuilderInst(MethodOnTypeBuilderInst gmd, Type[] typeArguments)
		{
			this.instantiation = gmd.instantiation;
			this.base_method = gmd.base_method;
			this.method_arguments = new Type[typeArguments.Length];
			typeArguments.CopyTo(this.method_arguments, 0);
			this.generic_method_definition = gmd;
		}

		// Token: 0x06003326 RID: 13094 RVA: 0x000BD4FC File Offset: 0x000BB6FC
		internal MethodOnTypeBuilderInst(MethodInfo method, Type[] typeArguments)
		{
			this.instantiation = method.DeclaringType;
			this.base_method = MethodOnTypeBuilderInst.ExtractBaseMethod(method);
			this.method_arguments = new Type[typeArguments.Length];
			typeArguments.CopyTo(this.method_arguments, 0);
			if (this.base_method != method)
			{
				this.generic_method_definition = method;
			}
		}

		// Token: 0x06003327 RID: 13095 RVA: 0x000BD558 File Offset: 0x000BB758
		private static MethodInfo ExtractBaseMethod(MethodInfo info)
		{
			if (info is MethodBuilder)
			{
				return info;
			}
			if (info is MethodOnTypeBuilderInst)
			{
				return ((MethodOnTypeBuilderInst)info).base_method;
			}
			if (info.IsGenericMethod)
			{
				info = info.GetGenericMethodDefinition();
			}
			Type declaringType = info.DeclaringType;
			if (!declaringType.IsGenericType || declaringType.IsGenericTypeDefinition)
			{
				return info;
			}
			return (MethodInfo)declaringType.Module.ResolveMethod(info.MetadataToken);
		}

		// Token: 0x06003328 RID: 13096 RVA: 0x000BD5C4 File Offset: 0x000BB7C4
		internal MethodInfo RuntimeResolve()
		{
			MethodInfo methodInfo = this.instantiation.InternalResolve().GetMethod(this.base_method);
			if (this.method_arguments != null)
			{
				Type[] array = new Type[this.method_arguments.Length];
				for (int i = 0; i < this.method_arguments.Length; i++)
				{
					array[i] = this.method_arguments[i].InternalResolve();
				}
				methodInfo = methodInfo.MakeGenericMethod(array);
			}
			return methodInfo;
		}

		// Token: 0x1700079C RID: 1948
		// (get) Token: 0x06003329 RID: 13097 RVA: 0x000BD62A File Offset: 0x000BB82A
		public override Type DeclaringType
		{
			get
			{
				return this.instantiation;
			}
		}

		// Token: 0x1700079D RID: 1949
		// (get) Token: 0x0600332A RID: 13098 RVA: 0x000BD632 File Offset: 0x000BB832
		public override string Name
		{
			get
			{
				return this.base_method.Name;
			}
		}

		// Token: 0x1700079E RID: 1950
		// (get) Token: 0x0600332B RID: 13099 RVA: 0x000BD62A File Offset: 0x000BB82A
		public override Type ReflectedType
		{
			get
			{
				return this.instantiation;
			}
		}

		// Token: 0x1700079F RID: 1951
		// (get) Token: 0x0600332C RID: 13100 RVA: 0x000BD63F File Offset: 0x000BB83F
		public override Type ReturnType
		{
			get
			{
				return this.base_method.ReturnType;
			}
		}

		// Token: 0x170007A0 RID: 1952
		// (get) Token: 0x0600332D RID: 13101 RVA: 0x000BD64C File Offset: 0x000BB84C
		public override Module Module
		{
			get
			{
				return this.base_method.Module;
			}
		}

		// Token: 0x0600332E RID: 13102 RVA: 0x00032BF0 File Offset: 0x00030DF0
		public override bool IsDefined(Type attributeType, bool inherit)
		{
			throw new NotSupportedException();
		}

		// Token: 0x0600332F RID: 13103 RVA: 0x00032BF0 File Offset: 0x00030DF0
		public override object[] GetCustomAttributes(bool inherit)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06003330 RID: 13104 RVA: 0x00032BF0 File Offset: 0x00030DF0
		public override object[] GetCustomAttributes(Type attributeType, bool inherit)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06003331 RID: 13105 RVA: 0x000BD65C File Offset: 0x000BB85C
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder(this.ReturnType.ToString());
			stringBuilder.Append(" ");
			stringBuilder.Append(this.base_method.Name);
			stringBuilder.Append("(");
			stringBuilder.Append(")");
			return stringBuilder.ToString();
		}

		// Token: 0x06003332 RID: 13106 RVA: 0x000BD6B4 File Offset: 0x000BB8B4
		public override MethodImplAttributes GetMethodImplementationFlags()
		{
			return this.base_method.GetMethodImplementationFlags();
		}

		// Token: 0x06003333 RID: 13107 RVA: 0x000B3082 File Offset: 0x000B1282
		public override ParameterInfo[] GetParameters()
		{
			return this.GetParametersInternal();
		}

		// Token: 0x06003334 RID: 13108 RVA: 0x00032BF0 File Offset: 0x00030DF0
		internal override ParameterInfo[] GetParametersInternal()
		{
			throw new NotSupportedException();
		}

		// Token: 0x170007A1 RID: 1953
		// (get) Token: 0x06003335 RID: 13109 RVA: 0x000B8FD6 File Offset: 0x000B71D6
		public override int MetadataToken
		{
			get
			{
				return base.MetadataToken;
			}
		}

		// Token: 0x06003336 RID: 13110 RVA: 0x000BD6C1 File Offset: 0x000BB8C1
		internal override int GetParametersCount()
		{
			return this.base_method.GetParametersCount();
		}

		// Token: 0x06003337 RID: 13111 RVA: 0x00032BF0 File Offset: 0x00030DF0
		public override object Invoke(object obj, BindingFlags invokeAttr, Binder binder, object[] parameters, CultureInfo culture)
		{
			throw new NotSupportedException();
		}

		// Token: 0x170007A2 RID: 1954
		// (get) Token: 0x06003338 RID: 13112 RVA: 0x00032BF0 File Offset: 0x00030DF0
		public override RuntimeMethodHandle MethodHandle
		{
			get
			{
				throw new NotSupportedException();
			}
		}

		// Token: 0x170007A3 RID: 1955
		// (get) Token: 0x06003339 RID: 13113 RVA: 0x000BD6CE File Offset: 0x000BB8CE
		public override MethodAttributes Attributes
		{
			get
			{
				return this.base_method.Attributes;
			}
		}

		// Token: 0x170007A4 RID: 1956
		// (get) Token: 0x0600333A RID: 13114 RVA: 0x000BD6DB File Offset: 0x000BB8DB
		public override CallingConventions CallingConvention
		{
			get
			{
				return this.base_method.CallingConvention;
			}
		}

		// Token: 0x0600333B RID: 13115 RVA: 0x000BD6E8 File Offset: 0x000BB8E8
		public override MethodInfo MakeGenericMethod(params Type[] methodInstantiation)
		{
			if (!this.base_method.IsGenericMethodDefinition || this.method_arguments != null)
			{
				throw new InvalidOperationException("Method is not a generic method definition");
			}
			if (methodInstantiation == null)
			{
				throw new ArgumentNullException("methodInstantiation");
			}
			if (this.base_method.GetGenericArguments().Length != methodInstantiation.Length)
			{
				throw new ArgumentException("Incorrect length", "methodInstantiation");
			}
			for (int i = 0; i < methodInstantiation.Length; i++)
			{
				if (methodInstantiation[i] == null)
				{
					throw new ArgumentNullException("methodInstantiation");
				}
			}
			return new MethodOnTypeBuilderInst(this, methodInstantiation);
		}

		// Token: 0x0600333C RID: 13116 RVA: 0x000BD774 File Offset: 0x000BB974
		public override Type[] GetGenericArguments()
		{
			if (!this.base_method.IsGenericMethodDefinition)
			{
				return null;
			}
			Type[] array = this.method_arguments ?? this.base_method.GetGenericArguments();
			Type[] array2 = new Type[array.Length];
			array.CopyTo(array2, 0);
			return array2;
		}

		// Token: 0x0600333D RID: 13117 RVA: 0x000BD7B6 File Offset: 0x000BB9B6
		public override MethodInfo GetGenericMethodDefinition()
		{
			return this.generic_method_definition ?? this.base_method;
		}

		// Token: 0x170007A5 RID: 1957
		// (get) Token: 0x0600333E RID: 13118 RVA: 0x000BD7C8 File Offset: 0x000BB9C8
		public override bool ContainsGenericParameters
		{
			get
			{
				if (this.base_method.ContainsGenericParameters)
				{
					return true;
				}
				if (!this.base_method.IsGenericMethodDefinition)
				{
					throw new NotSupportedException();
				}
				if (this.method_arguments == null)
				{
					return true;
				}
				Type[] array = this.method_arguments;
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

		// Token: 0x170007A6 RID: 1958
		// (get) Token: 0x0600333F RID: 13119 RVA: 0x000BD823 File Offset: 0x000BBA23
		public override bool IsGenericMethodDefinition
		{
			get
			{
				return this.base_method.IsGenericMethodDefinition && this.method_arguments == null;
			}
		}

		// Token: 0x170007A7 RID: 1959
		// (get) Token: 0x06003340 RID: 13120 RVA: 0x000BD83D File Offset: 0x000BBA3D
		public override bool IsGenericMethod
		{
			get
			{
				return this.base_method.IsGenericMethodDefinition;
			}
		}

		// Token: 0x170007A8 RID: 1960
		// (get) Token: 0x06003341 RID: 13121 RVA: 0x00032BF0 File Offset: 0x00030DF0
		public override ParameterInfo ReturnParameter
		{
			get
			{
				throw new NotSupportedException();
			}
		}

		// Token: 0x04001A93 RID: 6803
		private Type instantiation;

		// Token: 0x04001A94 RID: 6804
		private MethodInfo base_method;

		// Token: 0x04001A95 RID: 6805
		private Type[] method_arguments;

		// Token: 0x04001A96 RID: 6806
		private MethodInfo generic_method_definition;
	}
}
