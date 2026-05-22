using System;

namespace System.Reflection
{
	// Token: 0x0200063D RID: 1597
	internal struct MonoPropertyInfo
	{
		// Token: 0x04001950 RID: 6480
		public Type parent;

		// Token: 0x04001951 RID: 6481
		public Type declaring_type;

		// Token: 0x04001952 RID: 6482
		public string name;

		// Token: 0x04001953 RID: 6483
		public MethodInfo get_method;

		// Token: 0x04001954 RID: 6484
		public MethodInfo set_method;

		// Token: 0x04001955 RID: 6485
		public PropertyAttributes attrs;
	}
}
