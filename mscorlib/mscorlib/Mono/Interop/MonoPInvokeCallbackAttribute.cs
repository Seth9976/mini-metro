using System;

namespace Mono.Interop
{
	// Token: 0x02000050 RID: 80
	[AttributeUsage(AttributeTargets.Method)]
	internal sealed class MonoPInvokeCallbackAttribute : Attribute
	{
		// Token: 0x060000CC RID: 204 RVA: 0x00003A21 File Offset: 0x00001C21
		public MonoPInvokeCallbackAttribute(Type t)
		{
		}
	}
}
