using System;
using System.Globalization;
using System.Runtime.InteropServices;

namespace System.Reflection.Emit
{
	// Token: 0x02000650 RID: 1616
	[StructLayout(0)]
	internal class ConstructorOnTypeBuilderInst : ConstructorInfo
	{
		// Token: 0x06003192 RID: 12690 RVA: 0x000B8E08 File Offset: 0x000B7008
		public ConstructorOnTypeBuilderInst(TypeBuilderInstantiation instantiation, ConstructorInfo cb)
		{
			this.instantiation = instantiation;
			this.cb = cb;
		}

		// Token: 0x17000738 RID: 1848
		// (get) Token: 0x06003193 RID: 12691 RVA: 0x000B8E1E File Offset: 0x000B701E
		public override Type DeclaringType
		{
			get
			{
				return this.instantiation;
			}
		}

		// Token: 0x17000739 RID: 1849
		// (get) Token: 0x06003194 RID: 12692 RVA: 0x000B8E26 File Offset: 0x000B7026
		public override string Name
		{
			get
			{
				return this.cb.Name;
			}
		}

		// Token: 0x1700073A RID: 1850
		// (get) Token: 0x06003195 RID: 12693 RVA: 0x000B8E1E File Offset: 0x000B701E
		public override Type ReflectedType
		{
			get
			{
				return this.instantiation;
			}
		}

		// Token: 0x1700073B RID: 1851
		// (get) Token: 0x06003196 RID: 12694 RVA: 0x000B8E33 File Offset: 0x000B7033
		public override Module Module
		{
			get
			{
				return this.cb.Module;
			}
		}

		// Token: 0x06003197 RID: 12695 RVA: 0x000B8E40 File Offset: 0x000B7040
		public override bool IsDefined(Type attributeType, bool inherit)
		{
			return this.cb.IsDefined(attributeType, inherit);
		}

		// Token: 0x06003198 RID: 12696 RVA: 0x000B8E4F File Offset: 0x000B704F
		public override object[] GetCustomAttributes(bool inherit)
		{
			return this.cb.GetCustomAttributes(inherit);
		}

		// Token: 0x06003199 RID: 12697 RVA: 0x000B8E5D File Offset: 0x000B705D
		public override object[] GetCustomAttributes(Type attributeType, bool inherit)
		{
			return this.cb.GetCustomAttributes(attributeType, inherit);
		}

		// Token: 0x0600319A RID: 12698 RVA: 0x000B8E6C File Offset: 0x000B706C
		public override MethodImplAttributes GetMethodImplementationFlags()
		{
			return this.cb.GetMethodImplementationFlags();
		}

		// Token: 0x0600319B RID: 12699 RVA: 0x000B8E79 File Offset: 0x000B7079
		public override ParameterInfo[] GetParameters()
		{
			if (!this.instantiation.IsCreated)
			{
				throw new NotSupportedException();
			}
			return this.GetParametersInternal();
		}

		// Token: 0x0600319C RID: 12700 RVA: 0x000B8E94 File Offset: 0x000B7094
		internal override ParameterInfo[] GetParametersInternal()
		{
			ParameterInfo[] array;
			if (this.cb is ConstructorBuilder)
			{
				ConstructorBuilder constructorBuilder = (ConstructorBuilder)this.cb;
				array = new ParameterInfo[constructorBuilder.parameters.Length];
				for (int i = 0; i < constructorBuilder.parameters.Length; i++)
				{
					Type type = this.instantiation.InflateType(constructorBuilder.parameters[i]);
					ParameterInfo[] array2 = array;
					int num = i;
					ParameterBuilder[] pinfo = constructorBuilder.pinfo;
					array2[num] = RuntimeParameterInfo.New((pinfo != null) ? pinfo[i] : null, type, this, i + 1);
				}
			}
			else
			{
				ParameterInfo[] parameters = this.cb.GetParameters();
				array = new ParameterInfo[parameters.Length];
				for (int j = 0; j < parameters.Length; j++)
				{
					Type type2 = this.instantiation.InflateType(parameters[j].ParameterType);
					array[j] = RuntimeParameterInfo.New(parameters[j], type2, this, j + 1);
				}
			}
			return array;
		}

		// Token: 0x0600319D RID: 12701 RVA: 0x000B8F64 File Offset: 0x000B7164
		internal override Type[] GetParameterTypes()
		{
			if (this.cb is ConstructorBuilder)
			{
				return (this.cb as ConstructorBuilder).parameters;
			}
			ParameterInfo[] parameters = this.cb.GetParameters();
			Type[] array = new Type[parameters.Length];
			for (int i = 0; i < parameters.Length; i++)
			{
				array[i] = parameters[i].ParameterType;
			}
			return array;
		}

		// Token: 0x0600319E RID: 12702 RVA: 0x000B8FBE File Offset: 0x000B71BE
		internal ConstructorInfo RuntimeResolve()
		{
			return this.instantiation.InternalResolve().GetConstructor(this.cb);
		}

		// Token: 0x1700073C RID: 1852
		// (get) Token: 0x0600319F RID: 12703 RVA: 0x000B8FD6 File Offset: 0x000B71D6
		public override int MetadataToken
		{
			get
			{
				return base.MetadataToken;
			}
		}

		// Token: 0x060031A0 RID: 12704 RVA: 0x000B8FDE File Offset: 0x000B71DE
		internal override int GetParametersCount()
		{
			return this.cb.GetParametersCount();
		}

		// Token: 0x060031A1 RID: 12705 RVA: 0x000B8FEB File Offset: 0x000B71EB
		public override object Invoke(object obj, BindingFlags invokeAttr, Binder binder, object[] parameters, CultureInfo culture)
		{
			return this.cb.Invoke(obj, invokeAttr, binder, parameters, culture);
		}

		// Token: 0x1700073D RID: 1853
		// (get) Token: 0x060031A2 RID: 12706 RVA: 0x000B8FFF File Offset: 0x000B71FF
		public override RuntimeMethodHandle MethodHandle
		{
			get
			{
				return this.cb.MethodHandle;
			}
		}

		// Token: 0x1700073E RID: 1854
		// (get) Token: 0x060031A3 RID: 12707 RVA: 0x000B900C File Offset: 0x000B720C
		public override MethodAttributes Attributes
		{
			get
			{
				return this.cb.Attributes;
			}
		}

		// Token: 0x1700073F RID: 1855
		// (get) Token: 0x060031A4 RID: 12708 RVA: 0x000B9019 File Offset: 0x000B7219
		public override CallingConventions CallingConvention
		{
			get
			{
				return this.cb.CallingConvention;
			}
		}

		// Token: 0x060031A5 RID: 12709 RVA: 0x000B9026 File Offset: 0x000B7226
		public override Type[] GetGenericArguments()
		{
			return this.cb.GetGenericArguments();
		}

		// Token: 0x17000740 RID: 1856
		// (get) Token: 0x060031A6 RID: 12710 RVA: 0x0000C9D0 File Offset: 0x0000ABD0
		public override bool ContainsGenericParameters
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000741 RID: 1857
		// (get) Token: 0x060031A7 RID: 12711 RVA: 0x0000C9D0 File Offset: 0x0000ABD0
		public override bool IsGenericMethodDefinition
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000742 RID: 1858
		// (get) Token: 0x060031A8 RID: 12712 RVA: 0x0000C9D0 File Offset: 0x0000ABD0
		public override bool IsGenericMethod
		{
			get
			{
				return false;
			}
		}

		// Token: 0x060031A9 RID: 12713 RVA: 0x000B1041 File Offset: 0x000AF241
		public override object Invoke(BindingFlags invokeAttr, Binder binder, object[] parameters, CultureInfo culture)
		{
			throw new InvalidOperationException();
		}

		// Token: 0x040019FD RID: 6653
		internal TypeBuilderInstantiation instantiation;

		// Token: 0x040019FE RID: 6654
		internal ConstructorInfo cb;
	}
}
