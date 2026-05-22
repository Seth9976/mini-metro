using System;
using System.Diagnostics;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;

namespace System.Reflection
{
	// Token: 0x02000639 RID: 1593
	[Serializable]
	[StructLayout(0)]
	internal class RuntimeConstructorInfo : ConstructorInfo, ISerializable
	{
		// Token: 0x170006EF RID: 1775
		// (get) Token: 0x06003058 RID: 12376 RVA: 0x000B5CF8 File Offset: 0x000B3EF8
		public override Module Module
		{
			get
			{
				return this.GetRuntimeModule();
			}
		}

		// Token: 0x06003059 RID: 12377 RVA: 0x000B5D00 File Offset: 0x000B3F00
		internal RuntimeModule GetRuntimeModule()
		{
			return RuntimeTypeHandle.GetModule((RuntimeType)this.DeclaringType);
		}

		// Token: 0x170006F0 RID: 1776
		// (get) Token: 0x0600305A RID: 12378 RVA: 0x0000C9D0 File Offset: 0x0000ABD0
		internal BindingFlags BindingFlags
		{
			get
			{
				return BindingFlags.Default;
			}
		}

		// Token: 0x170006F1 RID: 1777
		// (get) Token: 0x0600305B RID: 12379 RVA: 0x000B4FBB File Offset: 0x000B31BB
		private RuntimeType ReflectedTypeInternal
		{
			get
			{
				return (RuntimeType)this.ReflectedType;
			}
		}

		// Token: 0x0600305C RID: 12380 RVA: 0x000B5D12 File Offset: 0x000B3F12
		public void GetObjectData(SerializationInfo info, StreamingContext context)
		{
			if (info == null)
			{
				throw new ArgumentNullException("info");
			}
			MemberInfoSerializationHolder.GetSerializationInfo(info, this.Name, this.ReflectedTypeInternal, this.ToString(), this.SerializationToString(), MemberTypes.Constructor, null);
		}

		// Token: 0x0600305D RID: 12381 RVA: 0x000B5D42 File Offset: 0x000B3F42
		internal string SerializationToString()
		{
			return this.FormatNameAndSig(true);
		}

		// Token: 0x0600305E RID: 12382 RVA: 0x000B5D4B File Offset: 0x000B3F4B
		internal void SerializationInvoke(object target, SerializationInfo info, StreamingContext context)
		{
			base.Invoke(target, new object[] { info, context });
		}

		// Token: 0x0600305F RID: 12383 RVA: 0x000B5D68 File Offset: 0x000B3F68
		public override MethodImplAttributes GetMethodImplementationFlags()
		{
			return MonoMethodInfo.GetMethodImplementationFlags(this.mhandle);
		}

		// Token: 0x06003060 RID: 12384 RVA: 0x000B5D75 File Offset: 0x000B3F75
		public override ParameterInfo[] GetParameters()
		{
			return MonoMethodInfo.GetParametersInfo(this.mhandle, this);
		}

		// Token: 0x06003061 RID: 12385 RVA: 0x000B5D75 File Offset: 0x000B3F75
		internal override ParameterInfo[] GetParametersInternal()
		{
			return MonoMethodInfo.GetParametersInfo(this.mhandle, this);
		}

		// Token: 0x06003062 RID: 12386 RVA: 0x000B5D84 File Offset: 0x000B3F84
		internal override int GetParametersCount()
		{
			ParameterInfo[] parametersInfo = MonoMethodInfo.GetParametersInfo(this.mhandle, this);
			if (parametersInfo != null)
			{
				return parametersInfo.Length;
			}
			return 0;
		}

		// Token: 0x06003063 RID: 12387
		[MethodImpl(MethodImplOptions.InternalCall)]
		internal extern object InternalInvoke(object obj, object[] parameters, out Exception exc);

		// Token: 0x06003064 RID: 12388 RVA: 0x000B5DA6 File Offset: 0x000B3FA6
		[DebuggerHidden]
		[DebuggerStepThrough]
		public override object Invoke(object obj, BindingFlags invokeAttr, Binder binder, object[] parameters, CultureInfo culture)
		{
			if (obj == null)
			{
				if (!base.IsStatic)
				{
					throw new TargetException("Instance constructor requires a target");
				}
			}
			else if (!this.DeclaringType.IsInstanceOfType(obj))
			{
				throw new TargetException("Constructor does not match target type");
			}
			return this.DoInvoke(obj, invokeAttr, binder, parameters, culture);
		}

		// Token: 0x06003065 RID: 12389 RVA: 0x000B5DE4 File Offset: 0x000B3FE4
		private object DoInvoke(object obj, BindingFlags invokeAttr, Binder binder, object[] parameters, CultureInfo culture)
		{
			if (binder == null)
			{
				binder = Type.DefaultBinder;
			}
			ParameterInfo[] parametersInfo = MonoMethodInfo.GetParametersInfo(this.mhandle, this);
			RuntimeMethodInfo.ConvertValues(binder, parameters, parametersInfo, culture, invokeAttr);
			if (obj == null && this.DeclaringType.ContainsGenericParameters)
			{
				string text = "Cannot create an instance of ";
				Type declaringType = this.DeclaringType;
				throw new MemberAccessException(text + ((declaringType != null) ? declaringType.ToString() : null) + " because Type.ContainsGenericParameters is true.");
			}
			if ((invokeAttr & BindingFlags.CreateInstance) != BindingFlags.Default && this.DeclaringType.IsAbstract)
			{
				throw new MemberAccessException(string.Format("Cannot create an instance of {0} because it is an abstract class", this.DeclaringType));
			}
			return this.InternalInvoke(obj, parameters, (invokeAttr & BindingFlags.DoNotWrapExceptions) == BindingFlags.Default);
		}

		// Token: 0x06003066 RID: 12390 RVA: 0x000B5E8C File Offset: 0x000B408C
		public object InternalInvoke(object obj, object[] parameters, bool wrapExceptions)
		{
			object obj2 = null;
			Exception ex;
			if (wrapExceptions)
			{
				try
				{
					obj2 = this.InternalInvoke(obj, parameters, out ex);
					goto IL_0026;
				}
				catch (OverflowException)
				{
					throw;
				}
				catch (Exception ex2)
				{
					throw new TargetInvocationException(ex2);
				}
			}
			obj2 = this.InternalInvoke(obj, parameters, out ex);
			IL_0026:
			if (ex != null)
			{
				throw ex;
			}
			if (obj != null)
			{
				return null;
			}
			return obj2;
		}

		// Token: 0x06003067 RID: 12391 RVA: 0x000B5EE8 File Offset: 0x000B40E8
		[DebuggerHidden]
		[DebuggerStepThrough]
		public override object Invoke(BindingFlags invokeAttr, Binder binder, object[] parameters, CultureInfo culture)
		{
			return this.DoInvoke(null, invokeAttr, binder, parameters, culture);
		}

		// Token: 0x170006F2 RID: 1778
		// (get) Token: 0x06003068 RID: 12392 RVA: 0x000B5EF6 File Offset: 0x000B40F6
		public override RuntimeMethodHandle MethodHandle
		{
			get
			{
				return new RuntimeMethodHandle(this.mhandle);
			}
		}

		// Token: 0x170006F3 RID: 1779
		// (get) Token: 0x06003069 RID: 12393 RVA: 0x000B5F03 File Offset: 0x000B4103
		public override MethodAttributes Attributes
		{
			get
			{
				return MonoMethodInfo.GetAttributes(this.mhandle);
			}
		}

		// Token: 0x170006F4 RID: 1780
		// (get) Token: 0x0600306A RID: 12394 RVA: 0x000B5F10 File Offset: 0x000B4110
		public override CallingConventions CallingConvention
		{
			get
			{
				return MonoMethodInfo.GetCallingConvention(this.mhandle);
			}
		}

		// Token: 0x170006F5 RID: 1781
		// (get) Token: 0x0600306B RID: 12395 RVA: 0x000B5F1D File Offset: 0x000B411D
		public override bool ContainsGenericParameters
		{
			get
			{
				return this.DeclaringType.ContainsGenericParameters;
			}
		}

		// Token: 0x170006F6 RID: 1782
		// (get) Token: 0x0600306C RID: 12396 RVA: 0x000B5F2A File Offset: 0x000B412A
		public override Type ReflectedType
		{
			get
			{
				return this.reftype;
			}
		}

		// Token: 0x170006F7 RID: 1783
		// (get) Token: 0x0600306D RID: 12397 RVA: 0x000B5F32 File Offset: 0x000B4132
		public override Type DeclaringType
		{
			get
			{
				return MonoMethodInfo.GetDeclaringType(this.mhandle);
			}
		}

		// Token: 0x170006F8 RID: 1784
		// (get) Token: 0x0600306E RID: 12398 RVA: 0x000B5F3F File Offset: 0x000B413F
		public override string Name
		{
			get
			{
				if (this.name != null)
				{
					return this.name;
				}
				return RuntimeMethodInfo.get_name(this);
			}
		}

		// Token: 0x0600306F RID: 12399 RVA: 0x0003B894 File Offset: 0x00039A94
		public override bool IsDefined(Type attributeType, bool inherit)
		{
			return MonoCustomAttrs.IsDefined(this, attributeType, inherit);
		}

		// Token: 0x06003070 RID: 12400 RVA: 0x000B30A9 File Offset: 0x000B12A9
		public override object[] GetCustomAttributes(bool inherit)
		{
			return MonoCustomAttrs.GetCustomAttributes(this, inherit);
		}

		// Token: 0x06003071 RID: 12401 RVA: 0x000B30B2 File Offset: 0x000B12B2
		public override object[] GetCustomAttributes(Type attributeType, bool inherit)
		{
			return MonoCustomAttrs.GetCustomAttributes(this, attributeType, inherit);
		}

		// Token: 0x06003072 RID: 12402 RVA: 0x000B5F56 File Offset: 0x000B4156
		public override string ToString()
		{
			return "Void " + this.FormatNameAndSig(false);
		}

		// Token: 0x06003073 RID: 12403
		[MethodImpl(MethodImplOptions.InternalCall)]
		public extern int get_core_clr_security_level();

		// Token: 0x170006F9 RID: 1785
		// (get) Token: 0x06003074 RID: 12404 RVA: 0x000B5F69 File Offset: 0x000B4169
		public override bool IsSecurityCritical
		{
			get
			{
				return this.get_core_clr_security_level() > 0;
			}
		}

		// Token: 0x170006FA RID: 1786
		// (get) Token: 0x06003075 RID: 12405 RVA: 0x000B5F74 File Offset: 0x000B4174
		public override int MetadataToken
		{
			get
			{
				return RuntimeConstructorInfo.get_metadata_token(this);
			}
		}

		// Token: 0x06003076 RID: 12406
		[MethodImpl(MethodImplOptions.InternalCall)]
		internal static extern int get_metadata_token(RuntimeConstructorInfo method);

		// Token: 0x04001941 RID: 6465
		internal IntPtr mhandle;

		// Token: 0x04001942 RID: 6466
		private string name;

		// Token: 0x04001943 RID: 6467
		private Type reftype;
	}
}
