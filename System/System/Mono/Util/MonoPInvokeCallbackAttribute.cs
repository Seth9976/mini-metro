using System;
using System.Diagnostics;

namespace Mono.Util
{
	// Token: 0x02000024 RID: 36
	[AttributeUsage(AttributeTargets.Method)]
	[Conditional("FULL_AOT_RUNTIME")]
	[Conditional("UNITY")]
	[Conditional("MONOTOUCH")]
	internal sealed class MonoPInvokeCallbackAttribute : Attribute
	{
		// Token: 0x0600006D RID: 109 RVA: 0x00002AC5 File Offset: 0x00000CC5
		public MonoPInvokeCallbackAttribute(Type t)
		{
		}
	}
}
