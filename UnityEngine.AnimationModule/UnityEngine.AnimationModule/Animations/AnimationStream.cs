using System;
using UnityEngine.Bindings;
using UnityEngine.Scripting;
using UnityEngine.Scripting.APIUpdating;

namespace UnityEngine.Animations
{
	// Token: 0x0200001D RID: 29
	[MovedFrom("UnityEngine.Experimental.Animations")]
	[RequiredByNativeCode]
	[NativeHeader("Modules/Animation/Director/AnimationStream.h")]
	[NativeHeader("Modules/Animation/ScriptBindings/AnimationStream.bindings.h")]
	public struct AnimationStream
	{
		// Token: 0x04000042 RID: 66
		private uint m_AnimatorBindingsVersion;

		// Token: 0x04000043 RID: 67
		private IntPtr constant;

		// Token: 0x04000044 RID: 68
		private IntPtr input;

		// Token: 0x04000045 RID: 69
		private IntPtr output;

		// Token: 0x04000046 RID: 70
		private IntPtr workspace;

		// Token: 0x04000047 RID: 71
		private IntPtr inputStreamAccessor;

		// Token: 0x04000048 RID: 72
		private IntPtr animationHandleBinder;
	}
}
