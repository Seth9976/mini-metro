using System;
using System.Reflection;
using System.Runtime.InteropServices;

namespace System
{
	// Token: 0x020001AB RID: 427
	[StructLayout(0)]
	internal class MonoTypeInfo
	{
		// Token: 0x0400072A RID: 1834
		public string full_name;

		// Token: 0x0400072B RID: 1835
		public RuntimeConstructorInfo default_ctor;
	}
}
