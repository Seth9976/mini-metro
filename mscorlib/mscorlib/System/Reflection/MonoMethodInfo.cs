using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace System.Reflection
{
	// Token: 0x02000637 RID: 1591
	internal struct MonoMethodInfo
	{
		// Token: 0x06003017 RID: 12311
		[MethodImpl(MethodImplOptions.InternalCall)]
		private static extern void get_method_info(IntPtr handle, out MonoMethodInfo info);

		// Token: 0x06003018 RID: 12312
		[MethodImpl(MethodImplOptions.InternalCall)]
		private static extern int get_method_attributes(IntPtr handle);

		// Token: 0x06003019 RID: 12313 RVA: 0x000B5434 File Offset: 0x000B3634
		internal static MonoMethodInfo GetMethodInfo(IntPtr handle)
		{
			MonoMethodInfo monoMethodInfo;
			MonoMethodInfo.get_method_info(handle, out monoMethodInfo);
			return monoMethodInfo;
		}

		// Token: 0x0600301A RID: 12314 RVA: 0x000B544A File Offset: 0x000B364A
		internal static Type GetDeclaringType(IntPtr handle)
		{
			return MonoMethodInfo.GetMethodInfo(handle).parent;
		}

		// Token: 0x0600301B RID: 12315 RVA: 0x000B5457 File Offset: 0x000B3657
		internal static Type GetReturnType(IntPtr handle)
		{
			return MonoMethodInfo.GetMethodInfo(handle).ret;
		}

		// Token: 0x0600301C RID: 12316 RVA: 0x000B5464 File Offset: 0x000B3664
		internal static MethodAttributes GetAttributes(IntPtr handle)
		{
			return (MethodAttributes)MonoMethodInfo.get_method_attributes(handle);
		}

		// Token: 0x0600301D RID: 12317 RVA: 0x000B546C File Offset: 0x000B366C
		internal static CallingConventions GetCallingConvention(IntPtr handle)
		{
			return MonoMethodInfo.GetMethodInfo(handle).callconv;
		}

		// Token: 0x0600301E RID: 12318 RVA: 0x000B5479 File Offset: 0x000B3679
		internal static MethodImplAttributes GetMethodImplementationFlags(IntPtr handle)
		{
			return MonoMethodInfo.GetMethodInfo(handle).iattrs;
		}

		// Token: 0x0600301F RID: 12319
		[MethodImpl(MethodImplOptions.InternalCall)]
		private static extern ParameterInfo[] get_parameter_info(IntPtr handle, MemberInfo member);

		// Token: 0x06003020 RID: 12320 RVA: 0x000B5486 File Offset: 0x000B3686
		internal static ParameterInfo[] GetParametersInfo(IntPtr handle, MemberInfo member)
		{
			return MonoMethodInfo.get_parameter_info(handle, member);
		}

		// Token: 0x06003021 RID: 12321
		[MethodImpl(MethodImplOptions.InternalCall)]
		private static extern MarshalAsAttribute get_retval_marshal(IntPtr handle);

		// Token: 0x06003022 RID: 12322 RVA: 0x000B548F File Offset: 0x000B368F
		internal static ParameterInfo GetReturnParameterInfo(RuntimeMethodInfo method)
		{
			return RuntimeParameterInfo.New(MonoMethodInfo.GetReturnType(method.mhandle), method, MonoMethodInfo.get_retval_marshal(method.mhandle));
		}

		// Token: 0x04001939 RID: 6457
		private Type parent;

		// Token: 0x0400193A RID: 6458
		private Type ret;

		// Token: 0x0400193B RID: 6459
		internal MethodAttributes attrs;

		// Token: 0x0400193C RID: 6460
		internal MethodImplAttributes iattrs;

		// Token: 0x0400193D RID: 6461
		private CallingConventions callconv;
	}
}
