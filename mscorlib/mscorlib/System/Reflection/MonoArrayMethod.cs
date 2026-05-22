using System;
using System.Globalization;
using System.Runtime.InteropServices;

namespace System.Reflection
{
	// Token: 0x02000628 RID: 1576
	[StructLayout(0)]
	internal class MonoArrayMethod : MethodInfo
	{
		// Token: 0x06002ED6 RID: 11990 RVA: 0x000B3043 File Offset: 0x000B1243
		internal MonoArrayMethod(Type arrayClass, string methodName, CallingConventions callingConvention, Type returnType, Type[] parameterTypes)
		{
			this.name = methodName;
			this.parent = arrayClass;
			this.ret = returnType;
			this.parameters = (Type[])parameterTypes.Clone();
			this.call_conv = callingConvention;
		}

		// Token: 0x17000690 RID: 1680
		// (get) Token: 0x06002ED7 RID: 11991 RVA: 0x000B307A File Offset: 0x000B127A
		public override Type ReturnType
		{
			get
			{
				return this.ret;
			}
		}

		// Token: 0x06002ED8 RID: 11992 RVA: 0x0000C9D0 File Offset: 0x0000ABD0
		[MonoTODO("Not implemented.  Always returns zero")]
		public override MethodImplAttributes GetMethodImplementationFlags()
		{
			return MethodImplAttributes.IL;
		}

		// Token: 0x06002ED9 RID: 11993 RVA: 0x000B3082 File Offset: 0x000B1282
		[MonoTODO("Not implemented.  Always returns an empty array")]
		public override ParameterInfo[] GetParameters()
		{
			return this.GetParametersInternal();
		}

		// Token: 0x06002EDA RID: 11994 RVA: 0x000B308A File Offset: 0x000B128A
		internal override ParameterInfo[] GetParametersInternal()
		{
			return EmptyArray<ParameterInfo>.Value;
		}

		// Token: 0x06002EDB RID: 11995 RVA: 0x0000C9D0 File Offset: 0x0000ABD0
		[MonoTODO("Not implemented.  Always returns 0")]
		internal override int GetParametersCount()
		{
			return 0;
		}

		// Token: 0x06002EDC RID: 11996 RVA: 0x000330C4 File Offset: 0x000312C4
		[MonoTODO("Not implemented")]
		public override object Invoke(object obj, BindingFlags invokeAttr, Binder binder, object[] parameters, CultureInfo culture)
		{
			throw new NotImplementedException();
		}

		// Token: 0x17000691 RID: 1681
		// (get) Token: 0x06002EDD RID: 11997 RVA: 0x000B3091 File Offset: 0x000B1291
		public override RuntimeMethodHandle MethodHandle
		{
			get
			{
				return this.mhandle;
			}
		}

		// Token: 0x17000692 RID: 1682
		// (get) Token: 0x06002EDE RID: 11998 RVA: 0x0000C9D0 File Offset: 0x0000ABD0
		[MonoTODO("Not implemented.  Always returns zero")]
		public override MethodAttributes Attributes
		{
			get
			{
				return MethodAttributes.PrivateScope;
			}
		}

		// Token: 0x17000693 RID: 1683
		// (get) Token: 0x06002EDF RID: 11999 RVA: 0x000B3099 File Offset: 0x000B1299
		public override Type ReflectedType
		{
			get
			{
				return this.parent;
			}
		}

		// Token: 0x17000694 RID: 1684
		// (get) Token: 0x06002EE0 RID: 12000 RVA: 0x000B3099 File Offset: 0x000B1299
		public override Type DeclaringType
		{
			get
			{
				return this.parent;
			}
		}

		// Token: 0x17000695 RID: 1685
		// (get) Token: 0x06002EE1 RID: 12001 RVA: 0x000B30A1 File Offset: 0x000B12A1
		public override string Name
		{
			get
			{
				return this.name;
			}
		}

		// Token: 0x06002EE2 RID: 12002 RVA: 0x0003B894 File Offset: 0x00039A94
		public override bool IsDefined(Type attributeType, bool inherit)
		{
			return MonoCustomAttrs.IsDefined(this, attributeType, inherit);
		}

		// Token: 0x06002EE3 RID: 12003 RVA: 0x000B30A9 File Offset: 0x000B12A9
		public override object[] GetCustomAttributes(bool inherit)
		{
			return MonoCustomAttrs.GetCustomAttributes(this, inherit);
		}

		// Token: 0x06002EE4 RID: 12004 RVA: 0x000B30B2 File Offset: 0x000B12B2
		public override object[] GetCustomAttributes(Type attributeType, bool inherit)
		{
			return MonoCustomAttrs.GetCustomAttributes(this, attributeType, inherit);
		}

		// Token: 0x06002EE5 RID: 12005 RVA: 0x000B30BC File Offset: 0x000B12BC
		public override string ToString()
		{
			string text = string.Empty;
			ParameterInfo[] array = this.GetParameters();
			for (int i = 0; i < array.Length; i++)
			{
				if (i > 0)
				{
					text += ", ";
				}
				text += array[i].ParameterType.Name;
			}
			if (this.ReturnType != null)
			{
				return string.Concat(new string[]
				{
					this.ReturnType.Name,
					" ",
					this.Name,
					"(",
					text,
					")"
				});
			}
			return string.Concat(new string[] { "void ", this.Name, "(", text, ")" });
		}

		// Token: 0x040018F0 RID: 6384
		internal RuntimeMethodHandle mhandle;

		// Token: 0x040018F1 RID: 6385
		internal Type parent;

		// Token: 0x040018F2 RID: 6386
		internal Type ret;

		// Token: 0x040018F3 RID: 6387
		internal Type[] parameters;

		// Token: 0x040018F4 RID: 6388
		internal string name;

		// Token: 0x040018F5 RID: 6389
		internal int table_idx;

		// Token: 0x040018F6 RID: 6390
		internal CallingConventions call_conv;
	}
}
