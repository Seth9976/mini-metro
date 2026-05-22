using System;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;
using System.Security;
using System.Text;
using Mono;

namespace System.Reflection
{
	// Token: 0x0200063F RID: 1599
	[Serializable]
	[StructLayout(0)]
	internal class RuntimePropertyInfo : PropertyInfo, ISerializable
	{
		// Token: 0x060030B7 RID: 12471
		[MethodImpl(MethodImplOptions.InternalCall)]
		internal static extern void get_property_info(RuntimePropertyInfo prop, ref MonoPropertyInfo info, PInfo req_info);

		// Token: 0x17000703 RID: 1795
		// (get) Token: 0x060030B8 RID: 12472 RVA: 0x0000C9D0 File Offset: 0x0000ABD0
		internal BindingFlags BindingFlags
		{
			get
			{
				return BindingFlags.Default;
			}
		}

		// Token: 0x17000704 RID: 1796
		// (get) Token: 0x060030B9 RID: 12473 RVA: 0x000B6921 File Offset: 0x000B4B21
		public override Module Module
		{
			get
			{
				return this.GetRuntimeModule();
			}
		}

		// Token: 0x060030BA RID: 12474 RVA: 0x000B4FAE File Offset: 0x000B31AE
		internal RuntimeType GetDeclaringTypeInternal()
		{
			return (RuntimeType)this.DeclaringType;
		}

		// Token: 0x17000705 RID: 1797
		// (get) Token: 0x060030BB RID: 12475 RVA: 0x000B4FBB File Offset: 0x000B31BB
		private RuntimeType ReflectedTypeInternal
		{
			get
			{
				return (RuntimeType)this.ReflectedType;
			}
		}

		// Token: 0x060030BC RID: 12476 RVA: 0x000B6929 File Offset: 0x000B4B29
		internal RuntimeModule GetRuntimeModule()
		{
			return this.GetDeclaringTypeInternal().GetRuntimeModule();
		}

		// Token: 0x060030BD RID: 12477 RVA: 0x000B6936 File Offset: 0x000B4B36
		public override string ToString()
		{
			return this.FormatNameAndSig(false);
		}

		// Token: 0x060030BE RID: 12478 RVA: 0x000B6940 File Offset: 0x000B4B40
		private string FormatNameAndSig(bool serialization)
		{
			StringBuilder stringBuilder = new StringBuilder(this.PropertyType.FormatTypeName(serialization));
			stringBuilder.Append(" ");
			stringBuilder.Append(this.Name);
			ParameterInfo[] indexParameters = this.GetIndexParameters();
			if (indexParameters.Length != 0)
			{
				stringBuilder.Append(" [");
				RuntimeParameterInfo.FormatParameters(stringBuilder, indexParameters, (CallingConventions)0, serialization);
				stringBuilder.Append("]");
			}
			return stringBuilder.ToString();
		}

		// Token: 0x060030BF RID: 12479 RVA: 0x000B69AA File Offset: 0x000B4BAA
		public void GetObjectData(SerializationInfo info, StreamingContext context)
		{
			if (info == null)
			{
				throw new ArgumentNullException("info");
			}
			MemberInfoSerializationHolder.GetSerializationInfo(info, this.Name, this.ReflectedTypeInternal, this.ToString(), this.SerializationToString(), MemberTypes.Property, null);
		}

		// Token: 0x060030C0 RID: 12480 RVA: 0x000B69DB File Offset: 0x000B4BDB
		internal string SerializationToString()
		{
			return this.FormatNameAndSig(true);
		}

		// Token: 0x060030C1 RID: 12481 RVA: 0x000B69E4 File Offset: 0x000B4BE4
		private void CachePropertyInfo(PInfo flags)
		{
			if ((this.cached & flags) != flags)
			{
				RuntimePropertyInfo.get_property_info(this, ref this.info, flags);
				this.cached |= flags;
			}
		}

		// Token: 0x17000706 RID: 1798
		// (get) Token: 0x060030C2 RID: 12482 RVA: 0x000B6A0C File Offset: 0x000B4C0C
		public override bool CanRead
		{
			get
			{
				this.CachePropertyInfo(PInfo.GetMethod);
				return this.info.get_method != null;
			}
		}

		// Token: 0x17000707 RID: 1799
		// (get) Token: 0x060030C3 RID: 12483 RVA: 0x000B6A26 File Offset: 0x000B4C26
		public override bool CanWrite
		{
			get
			{
				this.CachePropertyInfo(PInfo.SetMethod);
				return this.info.set_method != null;
			}
		}

		// Token: 0x17000708 RID: 1800
		// (get) Token: 0x060030C4 RID: 12484 RVA: 0x000B6A40 File Offset: 0x000B4C40
		public override Type PropertyType
		{
			get
			{
				this.CachePropertyInfo(PInfo.GetMethod | PInfo.SetMethod);
				if (this.info.get_method != null)
				{
					return this.info.get_method.ReturnType;
				}
				ParameterInfo[] parametersInternal = this.info.set_method.GetParametersInternal();
				return parametersInternal[parametersInternal.Length - 1].ParameterType;
			}
		}

		// Token: 0x17000709 RID: 1801
		// (get) Token: 0x060030C5 RID: 12485 RVA: 0x000B6A93 File Offset: 0x000B4C93
		public override Type ReflectedType
		{
			get
			{
				this.CachePropertyInfo(PInfo.ReflectedType);
				return this.info.parent;
			}
		}

		// Token: 0x1700070A RID: 1802
		// (get) Token: 0x060030C6 RID: 12486 RVA: 0x000B6AA7 File Offset: 0x000B4CA7
		public override Type DeclaringType
		{
			get
			{
				this.CachePropertyInfo(PInfo.DeclaringType);
				return this.info.declaring_type;
			}
		}

		// Token: 0x1700070B RID: 1803
		// (get) Token: 0x060030C7 RID: 12487 RVA: 0x000B6ABC File Offset: 0x000B4CBC
		public override string Name
		{
			get
			{
				this.CachePropertyInfo(PInfo.Name);
				return this.info.name;
			}
		}

		// Token: 0x060030C8 RID: 12488 RVA: 0x000B6AD1 File Offset: 0x000B4CD1
		public override MethodInfo GetGetMethod(bool nonPublic)
		{
			this.CachePropertyInfo(PInfo.GetMethod);
			if (this.info.get_method != null && (nonPublic || this.info.get_method.IsPublic))
			{
				return this.info.get_method;
			}
			return null;
		}

		// Token: 0x060030C9 RID: 12489 RVA: 0x000B6B10 File Offset: 0x000B4D10
		public override ParameterInfo[] GetIndexParameters()
		{
			this.CachePropertyInfo(PInfo.GetMethod | PInfo.SetMethod);
			ParameterInfo[] array;
			int num;
			if (this.info.get_method != null)
			{
				array = this.info.get_method.GetParametersInternal();
				num = array.Length;
			}
			else
			{
				if (!(this.info.set_method != null))
				{
					return EmptyArray<ParameterInfo>.Value;
				}
				array = this.info.set_method.GetParametersInternal();
				num = array.Length - 1;
			}
			ParameterInfo[] array2 = new ParameterInfo[num];
			for (int i = 0; i < num; i++)
			{
				array2[i] = RuntimeParameterInfo.New(array[i], this);
			}
			return array2;
		}

		// Token: 0x060030CA RID: 12490 RVA: 0x000B6BA0 File Offset: 0x000B4DA0
		public override MethodInfo GetSetMethod(bool nonPublic)
		{
			this.CachePropertyInfo(PInfo.SetMethod);
			if (this.info.set_method != null && (nonPublic || this.info.set_method.IsPublic))
			{
				return this.info.set_method;
			}
			return null;
		}

		// Token: 0x060030CB RID: 12491 RVA: 0x000B6BDE File Offset: 0x000B4DDE
		public override bool IsDefined(Type attributeType, bool inherit)
		{
			return MonoCustomAttrs.IsDefined(this, attributeType, false);
		}

		// Token: 0x060030CC RID: 12492 RVA: 0x000B66FC File Offset: 0x000B48FC
		public override object[] GetCustomAttributes(bool inherit)
		{
			return MonoCustomAttrs.GetCustomAttributes(this, false);
		}

		// Token: 0x060030CD RID: 12493 RVA: 0x000B6705 File Offset: 0x000B4905
		public override object[] GetCustomAttributes(Type attributeType, bool inherit)
		{
			return MonoCustomAttrs.GetCustomAttributes(this, attributeType, false);
		}

		// Token: 0x060030CE RID: 12494 RVA: 0x000B6BE8 File Offset: 0x000B4DE8
		private static object GetterAdapterFrame<T, R>(RuntimePropertyInfo.Getter<T, R> getter, object obj)
		{
			return getter((T)((object)obj));
		}

		// Token: 0x060030CF RID: 12495 RVA: 0x000B6BFB File Offset: 0x000B4DFB
		private static object StaticGetterAdapterFrame<R>(RuntimePropertyInfo.StaticGetter<R> getter, object obj)
		{
			return getter();
		}

		// Token: 0x060030D0 RID: 12496 RVA: 0x000B6C08 File Offset: 0x000B4E08
		private static RuntimePropertyInfo.GetterAdapter CreateGetterDelegate(MethodInfo method)
		{
			Type[] array;
			Type type;
			string text;
			if (method.IsStatic)
			{
				array = new Type[] { method.ReturnType };
				type = typeof(RuntimePropertyInfo.StaticGetter<>);
				text = "StaticGetterAdapterFrame";
			}
			else
			{
				array = new Type[] { method.DeclaringType, method.ReturnType };
				type = typeof(RuntimePropertyInfo.Getter<, >);
				text = "GetterAdapterFrame";
			}
			object obj = Delegate.CreateDelegate(type.MakeGenericType(array), method);
			MethodInfo methodInfo = typeof(RuntimePropertyInfo).GetMethod(text, BindingFlags.Static | BindingFlags.NonPublic);
			methodInfo = methodInfo.MakeGenericMethod(array);
			return (RuntimePropertyInfo.GetterAdapter)Delegate.CreateDelegate(typeof(RuntimePropertyInfo.GetterAdapter), obj, methodInfo, true);
		}

		// Token: 0x060030D1 RID: 12497 RVA: 0x000B6CB0 File Offset: 0x000B4EB0
		public override object GetValue(object obj, object[] index)
		{
			if (index == null || index.Length == 0)
			{
				if (this.cached_getter == null)
				{
					MethodInfo getMethod = this.GetGetMethod(true);
					if (getMethod == null)
					{
						throw new ArgumentException("Get Method not found for '" + this.Name + "'");
					}
					if (this.DeclaringType.IsValueType || this.PropertyType.IsByRef || getMethod.ContainsGenericParameters)
					{
						goto IL_0097;
					}
					this.cached_getter = RuntimePropertyInfo.CreateGetterDelegate(getMethod);
					try
					{
						return this.cached_getter(obj);
					}
					catch (Exception ex)
					{
						throw new TargetInvocationException(ex);
					}
				}
				try
				{
					return this.cached_getter(obj);
				}
				catch (Exception ex2)
				{
					throw new TargetInvocationException(ex2);
				}
			}
			IL_0097:
			return this.GetValue(obj, BindingFlags.Default, null, index, null);
		}

		// Token: 0x060030D2 RID: 12498 RVA: 0x000B6D80 File Offset: 0x000B4F80
		public override object GetValue(object obj, BindingFlags invokeAttr, Binder binder, object[] index, CultureInfo culture)
		{
			object obj2 = null;
			MethodInfo getMethod = this.GetGetMethod(true);
			if (getMethod == null)
			{
				throw new ArgumentException("Get Method not found for '" + this.Name + "'");
			}
			try
			{
				if (index == null || index.Length == 0)
				{
					obj2 = getMethod.Invoke(obj, invokeAttr, binder, null, culture);
				}
				else
				{
					obj2 = getMethod.Invoke(obj, invokeAttr, binder, index, culture);
				}
			}
			catch (SecurityException ex)
			{
				throw new TargetInvocationException(ex);
			}
			return obj2;
		}

		// Token: 0x060030D3 RID: 12499 RVA: 0x000B6DFC File Offset: 0x000B4FFC
		public override void SetValue(object obj, object value, BindingFlags invokeAttr, Binder binder, object[] index, CultureInfo culture)
		{
			MethodInfo setMethod = this.GetSetMethod(true);
			if (setMethod == null)
			{
				throw new ArgumentException("Set Method not found for '" + this.Name + "'");
			}
			object[] array;
			if (index == null || index.Length == 0)
			{
				array = new object[] { value };
			}
			else
			{
				int num = index.Length;
				array = new object[num + 1];
				index.CopyTo(array, 0);
				array[num] = value;
			}
			setMethod.Invoke(obj, invokeAttr, binder, array, culture);
		}

		// Token: 0x1700070C RID: 1804
		// (get) Token: 0x060030D4 RID: 12500 RVA: 0x000B6E74 File Offset: 0x000B5074
		public override int MetadataToken
		{
			get
			{
				return RuntimePropertyInfo.get_metadata_token(this);
			}
		}

		// Token: 0x060030D5 RID: 12501
		[MethodImpl(MethodImplOptions.InternalCall)]
		internal static extern int get_metadata_token(RuntimePropertyInfo monoProperty);

		// Token: 0x060030D6 RID: 12502
		[MethodImpl(MethodImplOptions.InternalCall)]
		private static extern PropertyInfo internal_from_handle_type(IntPtr event_handle, IntPtr type_handle);

		// Token: 0x060030D7 RID: 12503 RVA: 0x000B6E7C File Offset: 0x000B507C
		internal static PropertyInfo GetPropertyFromHandle(RuntimePropertyHandle handle, RuntimeTypeHandle reflectedType)
		{
			if (handle.Value == IntPtr.Zero)
			{
				throw new ArgumentException("The handle is invalid.");
			}
			PropertyInfo propertyInfo = RuntimePropertyInfo.internal_from_handle_type(handle.Value, reflectedType.Value);
			if (propertyInfo == null)
			{
				throw new ArgumentException("The property handle and the type handle are incompatible.");
			}
			return propertyInfo;
		}

		// Token: 0x0400195D RID: 6493
		internal IntPtr klass;

		// Token: 0x0400195E RID: 6494
		internal IntPtr prop;

		// Token: 0x0400195F RID: 6495
		private MonoPropertyInfo info;

		// Token: 0x04001960 RID: 6496
		private PInfo cached;

		// Token: 0x04001961 RID: 6497
		private RuntimePropertyInfo.GetterAdapter cached_getter;

		// Token: 0x02000640 RID: 1600
		// (Invoke) Token: 0x060030DA RID: 12506
		private delegate object GetterAdapter(object _this);

		// Token: 0x02000641 RID: 1601
		// (Invoke) Token: 0x060030DC RID: 12508
		private delegate R Getter<T, R>(T _this);

		// Token: 0x02000642 RID: 1602
		// (Invoke) Token: 0x060030DE RID: 12510
		private delegate R StaticGetter<R>();
	}
}
