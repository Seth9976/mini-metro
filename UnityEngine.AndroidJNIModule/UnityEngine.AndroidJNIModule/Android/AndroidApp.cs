using System;
using System.Runtime.CompilerServices;
using UnityEngine.Bindings;

namespace UnityEngine.Android
{
	// Token: 0x0200000F RID: 15
	[NativeHeader("Modules/AndroidJNI/Public/AndroidApp.bindings.h")]
	[StaticAccessor("AndroidApp", StaticAccessorType.DoubleColon)]
	[NativeConditional("PLATFORM_ANDROID")]
	internal static class AndroidApp
	{
		// Token: 0x17000002 RID: 2
		// (get) Token: 0x060000F6 RID: 246
		public static extern IntPtr UnityPlayerRaw
		{
			[ThreadSafe]
			[MethodImpl(MethodImplOptions.InternalCall)]
			get;
		}
	}
}
