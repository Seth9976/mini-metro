using System;

namespace UnityEngine.Bindings
{
	// Token: 0x02000016 RID: 22
	[AttributeUsage(AttributeTargets.Method)]
	[VisibleToOtherModules]
	internal class FreeFunctionAttribute : NativeMethodAttribute
	{
		// Token: 0x0600002F RID: 47 RVA: 0x00002399 File Offset: 0x00000599
		public FreeFunctionAttribute()
		{
			base.IsFreeFunction = true;
		}

		// Token: 0x06000030 RID: 48 RVA: 0x000023AB File Offset: 0x000005AB
		public FreeFunctionAttribute(string name)
			: base(name, true)
		{
		}

		// Token: 0x06000031 RID: 49 RVA: 0x000023B7 File Offset: 0x000005B7
		public FreeFunctionAttribute(string name, bool isThreadSafe)
			: base(name, true, isThreadSafe)
		{
		}
	}
}
