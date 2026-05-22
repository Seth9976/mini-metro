using System;
using System.Reflection;
using UnityEngine.Bindings;
using UnityEngine.Scripting;

namespace UnityEngine
{
	// Token: 0x0200000B RID: 11
	[NativeHeader("Modules/Animation/AnimatorOverrideController.h")]
	[UsedByNativeCode]
	[NativeHeader("Modules/Animation/ScriptBindings/Animation.bindings.h")]
	[DefaultMember("Item")]
	public class AnimatorOverrideController : RuntimeAnimatorController
	{
		// Token: 0x06000016 RID: 22 RVA: 0x000020D8 File Offset: 0x000002D8
		[RequiredByNativeCode]
		[NativeConditional("UNITY_EDITOR")]
		internal static void OnInvalidateOverrideController(AnimatorOverrideController controller)
		{
			bool flag = controller.OnOverrideControllerDirty != null;
			if (flag)
			{
				controller.OnOverrideControllerDirty();
			}
		}

		// Token: 0x04000023 RID: 35
		internal AnimatorOverrideController.OnOverrideControllerDirtyCallback OnOverrideControllerDirty;

		// Token: 0x0200000C RID: 12
		// (Invoke) Token: 0x06000018 RID: 24
		internal delegate void OnOverrideControllerDirtyCallback();
	}
}
