using System;

namespace System.Runtime.InteropServices
{
	// Token: 0x0200051F RID: 1311
	[AttributeUsage(AttributeTargets.Method)]
	internal sealed class NativeCallableAttribute : Attribute
	{
		// Token: 0x040015E2 RID: 5602
		public CallingConvention CallingConvention;
	}
}
