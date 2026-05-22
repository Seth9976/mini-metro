using System;
using System.Reflection;

namespace PlayFab
{
	// Token: 0x02000023 RID: 35
	public static class WsaReflectionExtensions
	{
		// Token: 0x06000344 RID: 836 RVA: 0x00012C24 File Offset: 0x00010E24
		public static Delegate CreateDelegate(this MethodInfo methodInfo, Type delegateType, object instance)
		{
			return Delegate.CreateDelegate(delegateType, instance, methodInfo);
		}

		// Token: 0x06000345 RID: 837 RVA: 0x00012C2E File Offset: 0x00010E2E
		public static Type GetTypeInfo(this Type type)
		{
			return type;
		}

		// Token: 0x06000346 RID: 838 RVA: 0x00012C2E File Offset: 0x00010E2E
		public static Type AsType(this Type type)
		{
			return type;
		}

		// Token: 0x06000347 RID: 839 RVA: 0x00012C31 File Offset: 0x00010E31
		public static string GetDelegateName(this Delegate delegateInstance)
		{
			return delegateInstance.Method.Name;
		}
	}
}
