using System;

namespace System.Reflection
{
	// Token: 0x02000633 RID: 1587
	internal struct MonoEventInfo
	{
		// Token: 0x0400192A RID: 6442
		public Type declaring_type;

		// Token: 0x0400192B RID: 6443
		public Type reflected_type;

		// Token: 0x0400192C RID: 6444
		public string name;

		// Token: 0x0400192D RID: 6445
		public MethodInfo add_method;

		// Token: 0x0400192E RID: 6446
		public MethodInfo remove_method;

		// Token: 0x0400192F RID: 6447
		public MethodInfo raise_method;

		// Token: 0x04001930 RID: 6448
		public EventAttributes attrs;

		// Token: 0x04001931 RID: 6449
		public MethodInfo[] other_methods;
	}
}
