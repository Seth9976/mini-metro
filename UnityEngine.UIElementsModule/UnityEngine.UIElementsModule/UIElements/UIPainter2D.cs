using System;
using System.Runtime.CompilerServices;
using UnityEngine.Bindings;

namespace UnityEngine.UIElements
{
	// Token: 0x0200023B RID: 571
	[NativeHeader("ModuleOverrides/com.unity.ui/Core/Native/Renderer/UIPainter2D.bindings.h")]
	internal static class UIPainter2D
	{
		// Token: 0x06000E2A RID: 3626
		[MethodImpl(MethodImplOptions.InternalCall)]
		public static extern IntPtr Create(bool computeBBox = false);

		// Token: 0x06000E2B RID: 3627
		[MethodImpl(MethodImplOptions.InternalCall)]
		public static extern void Destroy(IntPtr handle);

		// Token: 0x06000E2C RID: 3628
		[MethodImpl(MethodImplOptions.InternalCall)]
		public static extern void Reset(IntPtr handle);
	}
}
