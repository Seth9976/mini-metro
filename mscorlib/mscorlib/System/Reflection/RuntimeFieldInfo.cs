using System;
using System.Diagnostics;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;

namespace System.Reflection
{
	// Token: 0x02000636 RID: 1590
	[Serializable]
	[StructLayout(0)]
	internal class RuntimeFieldInfo : RtFieldInfo, ISerializable
	{
		// Token: 0x170006D5 RID: 1749
		// (get) Token: 0x06002FF7 RID: 12279 RVA: 0x0000C9D0 File Offset: 0x0000ABD0
		internal BindingFlags BindingFlags
		{
			get
			{
				return BindingFlags.Default;
			}
		}

		// Token: 0x170006D6 RID: 1750
		// (get) Token: 0x06002FF8 RID: 12280 RVA: 0x000B5189 File Offset: 0x000B3389
		public override Module Module
		{
			get
			{
				return this.GetRuntimeModule();
			}
		}

		// Token: 0x06002FF9 RID: 12281 RVA: 0x000B4FAE File Offset: 0x000B31AE
		internal RuntimeType GetDeclaringTypeInternal()
		{
			return (RuntimeType)this.DeclaringType;
		}

		// Token: 0x170006D7 RID: 1751
		// (get) Token: 0x06002FFA RID: 12282 RVA: 0x000B4FBB File Offset: 0x000B31BB
		private RuntimeType ReflectedTypeInternal
		{
			get
			{
				return (RuntimeType)this.ReflectedType;
			}
		}

		// Token: 0x06002FFB RID: 12283 RVA: 0x000B5191 File Offset: 0x000B3391
		internal RuntimeModule GetRuntimeModule()
		{
			return this.GetDeclaringTypeInternal().GetRuntimeModule();
		}

		// Token: 0x06002FFC RID: 12284 RVA: 0x000B519E File Offset: 0x000B339E
		public void GetObjectData(SerializationInfo info, StreamingContext context)
		{
			if (info == null)
			{
				throw new ArgumentNullException("info");
			}
			MemberInfoSerializationHolder.GetSerializationInfo(info, this.Name, this.ReflectedTypeInternal, this.ToString(), MemberTypes.Field);
		}

		// Token: 0x06002FFD RID: 12285
		[MethodImpl(MethodImplOptions.InternalCall)]
		internal override extern object UnsafeGetValue(object obj);

		// Token: 0x06002FFE RID: 12286 RVA: 0x000B51C8 File Offset: 0x000B33C8
		internal override void CheckConsistency(object target)
		{
			if ((this.Attributes & FieldAttributes.Static) == FieldAttributes.Static || this.DeclaringType.IsInstanceOfType(target))
			{
				return;
			}
			if (target == null)
			{
				throw new TargetException(Environment.GetResourceString("Non-static field requires a target."));
			}
			throw new ArgumentException(string.Format(CultureInfo.CurrentUICulture, Environment.GetResourceString("Field '{0}' defined on type '{1}' is not a field on the target object which is of type '{2}'."), this.Name, this.DeclaringType, target.GetType()));
		}

		// Token: 0x06002FFF RID: 12287 RVA: 0x000B5230 File Offset: 0x000B3430
		[DebuggerStepThrough]
		[DebuggerHidden]
		internal override void UnsafeSetValue(object obj, object value, BindingFlags invokeAttr, Binder binder, CultureInfo culture)
		{
			bool flag = false;
			RuntimeFieldHandle.SetValue(this, obj, value, null, this.Attributes, null, ref flag);
		}

		// Token: 0x06003000 RID: 12288 RVA: 0x000B5251 File Offset: 0x000B3451
		[DebuggerStepThrough]
		[DebuggerHidden]
		public unsafe override void SetValueDirect(TypedReference obj, object value)
		{
			if (obj.IsNull)
			{
				throw new ArgumentException(Environment.GetResourceString("The TypedReference must be initialized."));
			}
			RuntimeFieldHandle.SetValueDirect(this, (RuntimeType)this.FieldType, (void*)(&obj), value, (RuntimeType)this.DeclaringType);
		}

		// Token: 0x170006D8 RID: 1752
		// (get) Token: 0x06003001 RID: 12289 RVA: 0x000B528C File Offset: 0x000B348C
		public override FieldAttributes Attributes
		{
			get
			{
				return this.attrs;
			}
		}

		// Token: 0x170006D9 RID: 1753
		// (get) Token: 0x06003002 RID: 12290 RVA: 0x000B5294 File Offset: 0x000B3494
		public override RuntimeFieldHandle FieldHandle
		{
			get
			{
				return this.fhandle;
			}
		}

		// Token: 0x06003003 RID: 12291
		[MethodImpl(MethodImplOptions.InternalCall)]
		private extern Type ResolveType();

		// Token: 0x170006DA RID: 1754
		// (get) Token: 0x06003004 RID: 12292 RVA: 0x000B529C File Offset: 0x000B349C
		public override Type FieldType
		{
			get
			{
				if (this.type == null)
				{
					this.type = this.ResolveType();
				}
				return this.type;
			}
		}

		// Token: 0x06003005 RID: 12293
		[MethodImpl(MethodImplOptions.InternalCall)]
		private extern Type GetParentType(bool declaring);

		// Token: 0x170006DB RID: 1755
		// (get) Token: 0x06003006 RID: 12294 RVA: 0x000B52BE File Offset: 0x000B34BE
		public override Type ReflectedType
		{
			get
			{
				return this.GetParentType(false);
			}
		}

		// Token: 0x170006DC RID: 1756
		// (get) Token: 0x06003007 RID: 12295 RVA: 0x000B52C7 File Offset: 0x000B34C7
		public override Type DeclaringType
		{
			get
			{
				return this.GetParentType(true);
			}
		}

		// Token: 0x170006DD RID: 1757
		// (get) Token: 0x06003008 RID: 12296 RVA: 0x000B52D0 File Offset: 0x000B34D0
		public override string Name
		{
			get
			{
				return this.name;
			}
		}

		// Token: 0x06003009 RID: 12297 RVA: 0x0003B894 File Offset: 0x00039A94
		public override bool IsDefined(Type attributeType, bool inherit)
		{
			return MonoCustomAttrs.IsDefined(this, attributeType, inherit);
		}

		// Token: 0x0600300A RID: 12298 RVA: 0x000B30A9 File Offset: 0x000B12A9
		public override object[] GetCustomAttributes(bool inherit)
		{
			return MonoCustomAttrs.GetCustomAttributes(this, inherit);
		}

		// Token: 0x0600300B RID: 12299 RVA: 0x000B30B2 File Offset: 0x000B12B2
		public override object[] GetCustomAttributes(Type attributeType, bool inherit)
		{
			return MonoCustomAttrs.GetCustomAttributes(this, attributeType, inherit);
		}

		// Token: 0x0600300C RID: 12300
		[MethodImpl(MethodImplOptions.InternalCall)]
		internal override extern int GetFieldOffset();

		// Token: 0x0600300D RID: 12301
		[MethodImpl(MethodImplOptions.InternalCall)]
		private extern object GetValueInternal(object obj);

		// Token: 0x0600300E RID: 12302 RVA: 0x000B52D8 File Offset: 0x000B34D8
		public override object GetValue(object obj)
		{
			if (!base.IsStatic)
			{
				if (obj == null)
				{
					throw new TargetException("Non-static field requires a target");
				}
				if (!this.DeclaringType.IsAssignableFrom(obj.GetType()))
				{
					throw new ArgumentException(string.Format("Field {0} defined on type {1} is not a field on the target object which is of type {2}.", this.Name, this.DeclaringType, obj.GetType()), "obj");
				}
			}
			if (!base.IsLiteral)
			{
				this.CheckGeneric();
			}
			return this.GetValueInternal(obj);
		}

		// Token: 0x0600300F RID: 12303 RVA: 0x000B534A File Offset: 0x000B354A
		public override string ToString()
		{
			return string.Format("{0} {1}", this.FieldType, this.name);
		}

		// Token: 0x06003010 RID: 12304
		[MethodImpl(MethodImplOptions.InternalCall)]
		private static extern void SetValueInternal(FieldInfo fi, object obj, object value);

		// Token: 0x06003011 RID: 12305 RVA: 0x000B5364 File Offset: 0x000B3564
		public override void SetValue(object obj, object val, BindingFlags invokeAttr, Binder binder, CultureInfo culture)
		{
			if (!base.IsStatic)
			{
				if (obj == null)
				{
					throw new TargetException("Non-static field requires a target");
				}
				if (!this.DeclaringType.IsAssignableFrom(obj.GetType()))
				{
					throw new ArgumentException(string.Format("Field {0} defined on type {1} is not a field on the target object which is of type {2}.", this.Name, this.DeclaringType, obj.GetType()), "obj");
				}
			}
			if (base.IsLiteral)
			{
				throw new FieldAccessException("Cannot set a constant field");
			}
			if (binder == null)
			{
				binder = Type.DefaultBinder;
			}
			this.CheckGeneric();
			if (val != null)
			{
				val = ((RuntimeType)this.FieldType).CheckValue(val, binder, culture, invokeAttr);
			}
			RuntimeFieldInfo.SetValueInternal(this, obj, val);
		}

		// Token: 0x06003012 RID: 12306
		[MethodImpl(MethodImplOptions.InternalCall)]
		public override extern object GetRawConstantValue();

		// Token: 0x06003013 RID: 12307 RVA: 0x000B5408 File Offset: 0x000B3608
		private void CheckGeneric()
		{
			if (this.DeclaringType.ContainsGenericParameters)
			{
				throw new InvalidOperationException("Late bound operations cannot be performed on fields with types for which Type.ContainsGenericParameters is true.");
			}
		}

		// Token: 0x170006DE RID: 1758
		// (get) Token: 0x06003014 RID: 12308 RVA: 0x000B5422 File Offset: 0x000B3622
		public override int MetadataToken
		{
			get
			{
				return RuntimeFieldInfo.get_metadata_token(this);
			}
		}

		// Token: 0x06003015 RID: 12309
		[MethodImpl(MethodImplOptions.InternalCall)]
		internal static extern int get_metadata_token(RuntimeFieldInfo monoField);

		// Token: 0x04001934 RID: 6452
		internal IntPtr klass;

		// Token: 0x04001935 RID: 6453
		internal RuntimeFieldHandle fhandle;

		// Token: 0x04001936 RID: 6454
		private string name;

		// Token: 0x04001937 RID: 6455
		private Type type;

		// Token: 0x04001938 RID: 6456
		private FieldAttributes attrs;
	}
}
