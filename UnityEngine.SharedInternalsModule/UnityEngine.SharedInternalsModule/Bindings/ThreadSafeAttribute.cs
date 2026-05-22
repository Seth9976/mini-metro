using System;

namespace UnityEngine.Bindings
{
	// Token: 0x02000017 RID: 23
	[VisibleToOtherModules]
	[AttributeUsage(AttributeTargets.Method)]
	internal class ThreadSafeAttribute : NativeMethodAttribute
	{
		// Token: 0x06000032 RID: 50 RVA: 0x000023C4 File Offset: 0x000005C4
		public ThreadSafeAttribute()
		{
			base.IsThreadSafe = true;
		}
	}
}
