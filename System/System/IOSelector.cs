using System;
using System.Runtime.CompilerServices;

namespace System
{
	// Token: 0x02000119 RID: 281
	internal static class IOSelector
	{
		// Token: 0x06000573 RID: 1395
		[MethodImpl(MethodImplOptions.InternalCall)]
		public static extern void Add(IntPtr handle, IOSelectorJob job);
	}
}
