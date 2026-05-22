using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Runtime.Serialization;

namespace System.Reflection
{
	// Token: 0x02000634 RID: 1588
	[Serializable]
	[StructLayout(0)]
	internal sealed class RuntimeEventInfo : EventInfo, ISerializable
	{
		// Token: 0x06002FDD RID: 12253
		[MethodImpl(MethodImplOptions.InternalCall)]
		private static extern void get_event_info(RuntimeEventInfo ev, out MonoEventInfo info);

		// Token: 0x06002FDE RID: 12254 RVA: 0x000B4F88 File Offset: 0x000B3188
		internal static MonoEventInfo GetEventInfo(RuntimeEventInfo ev)
		{
			MonoEventInfo monoEventInfo;
			RuntimeEventInfo.get_event_info(ev, out monoEventInfo);
			return monoEventInfo;
		}

		// Token: 0x170006CE RID: 1742
		// (get) Token: 0x06002FDF RID: 12255 RVA: 0x000B4F9E File Offset: 0x000B319E
		public override Module Module
		{
			get
			{
				return this.GetRuntimeModule();
			}
		}

		// Token: 0x170006CF RID: 1743
		// (get) Token: 0x06002FE0 RID: 12256 RVA: 0x000B4FA6 File Offset: 0x000B31A6
		internal BindingFlags BindingFlags
		{
			get
			{
				return this.GetBindingFlags();
			}
		}

		// Token: 0x06002FE1 RID: 12257 RVA: 0x000B4FAE File Offset: 0x000B31AE
		internal RuntimeType GetDeclaringTypeInternal()
		{
			return (RuntimeType)this.DeclaringType;
		}

		// Token: 0x170006D0 RID: 1744
		// (get) Token: 0x06002FE2 RID: 12258 RVA: 0x000B4FBB File Offset: 0x000B31BB
		private RuntimeType ReflectedTypeInternal
		{
			get
			{
				return (RuntimeType)this.ReflectedType;
			}
		}

		// Token: 0x06002FE3 RID: 12259 RVA: 0x000B4FC8 File Offset: 0x000B31C8
		internal RuntimeModule GetRuntimeModule()
		{
			return this.GetDeclaringTypeInternal().GetRuntimeModule();
		}

		// Token: 0x06002FE4 RID: 12260 RVA: 0x000B4FD5 File Offset: 0x000B31D5
		public void GetObjectData(SerializationInfo info, StreamingContext context)
		{
			if (info == null)
			{
				throw new ArgumentNullException("info");
			}
			MemberInfoSerializationHolder.GetSerializationInfo(info, this.Name, this.ReflectedTypeInternal, null, MemberTypes.Event);
		}

		// Token: 0x06002FE5 RID: 12261 RVA: 0x000B4FFC File Offset: 0x000B31FC
		internal BindingFlags GetBindingFlags()
		{
			MonoEventInfo eventInfo = RuntimeEventInfo.GetEventInfo(this);
			MethodInfo methodInfo = eventInfo.add_method;
			if (methodInfo == null)
			{
				methodInfo = eventInfo.remove_method;
			}
			if (methodInfo == null)
			{
				methodInfo = eventInfo.raise_method;
			}
			return RuntimeType.FilterPreCalculate(methodInfo != null && methodInfo.IsPublic, this.GetDeclaringTypeInternal() != this.ReflectedType, methodInfo != null && methodInfo.IsStatic);
		}

		// Token: 0x06002FE6 RID: 12262 RVA: 0x000B5074 File Offset: 0x000B3274
		public override MethodInfo GetAddMethod(bool nonPublic)
		{
			MonoEventInfo eventInfo = RuntimeEventInfo.GetEventInfo(this);
			if (nonPublic || (eventInfo.add_method != null && eventInfo.add_method.IsPublic))
			{
				return eventInfo.add_method;
			}
			return null;
		}

		// Token: 0x06002FE7 RID: 12263 RVA: 0x000B50B0 File Offset: 0x000B32B0
		public override MethodInfo GetRaiseMethod(bool nonPublic)
		{
			MonoEventInfo eventInfo = RuntimeEventInfo.GetEventInfo(this);
			if (nonPublic || (eventInfo.raise_method != null && eventInfo.raise_method.IsPublic))
			{
				return eventInfo.raise_method;
			}
			return null;
		}

		// Token: 0x06002FE8 RID: 12264 RVA: 0x000B50EC File Offset: 0x000B32EC
		public override MethodInfo GetRemoveMethod(bool nonPublic)
		{
			MonoEventInfo eventInfo = RuntimeEventInfo.GetEventInfo(this);
			if (nonPublic || (eventInfo.remove_method != null && eventInfo.remove_method.IsPublic))
			{
				return eventInfo.remove_method;
			}
			return null;
		}

		// Token: 0x170006D1 RID: 1745
		// (get) Token: 0x06002FE9 RID: 12265 RVA: 0x000B5126 File Offset: 0x000B3326
		public override Type DeclaringType
		{
			get
			{
				return RuntimeEventInfo.GetEventInfo(this).declaring_type;
			}
		}

		// Token: 0x170006D2 RID: 1746
		// (get) Token: 0x06002FEA RID: 12266 RVA: 0x000B5133 File Offset: 0x000B3333
		public override Type ReflectedType
		{
			get
			{
				return RuntimeEventInfo.GetEventInfo(this).reflected_type;
			}
		}

		// Token: 0x170006D3 RID: 1747
		// (get) Token: 0x06002FEB RID: 12267 RVA: 0x000B5140 File Offset: 0x000B3340
		public override string Name
		{
			get
			{
				return RuntimeEventInfo.GetEventInfo(this).name;
			}
		}

		// Token: 0x06002FEC RID: 12268 RVA: 0x000B514D File Offset: 0x000B334D
		public override string ToString()
		{
			Type eventHandlerType = this.EventHandlerType;
			return ((eventHandlerType != null) ? eventHandlerType.ToString() : null) + " " + this.Name;
		}

		// Token: 0x06002FED RID: 12269 RVA: 0x0003B894 File Offset: 0x00039A94
		public override bool IsDefined(Type attributeType, bool inherit)
		{
			return MonoCustomAttrs.IsDefined(this, attributeType, inherit);
		}

		// Token: 0x06002FEE RID: 12270 RVA: 0x000B30A9 File Offset: 0x000B12A9
		public override object[] GetCustomAttributes(bool inherit)
		{
			return MonoCustomAttrs.GetCustomAttributes(this, inherit);
		}

		// Token: 0x06002FEF RID: 12271 RVA: 0x000B30B2 File Offset: 0x000B12B2
		public override object[] GetCustomAttributes(Type attributeType, bool inherit)
		{
			return MonoCustomAttrs.GetCustomAttributes(this, attributeType, inherit);
		}

		// Token: 0x170006D4 RID: 1748
		// (get) Token: 0x06002FF0 RID: 12272 RVA: 0x000B5171 File Offset: 0x000B3371
		public override int MetadataToken
		{
			get
			{
				return RuntimeEventInfo.get_metadata_token(this);
			}
		}

		// Token: 0x06002FF1 RID: 12273
		[MethodImpl(MethodImplOptions.InternalCall)]
		internal static extern int get_metadata_token(RuntimeEventInfo monoEvent);

		// Token: 0x04001932 RID: 6450
		private IntPtr klass;

		// Token: 0x04001933 RID: 6451
		private IntPtr handle;
	}
}
