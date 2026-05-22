using System;
using UnityEngine.Bindings;
using UnityEngine.Scripting;

namespace UnityEngine
{
	// Token: 0x02000009 RID: 9
	[NativeHeader("Modules/Animation/AnimatorInfo.h")]
	[RequiredByNativeCode]
	public struct AnimatorTransitionInfo
	{
		// Token: 0x0400001B RID: 27
		[NativeName("fullPathHash")]
		private int m_FullPath;

		// Token: 0x0400001C RID: 28
		[NativeName("userNameHash")]
		private int m_UserName;

		// Token: 0x0400001D RID: 29
		[NativeName("nameHash")]
		private int m_Name;

		// Token: 0x0400001E RID: 30
		[NativeName("hasFixedDuration")]
		private bool m_HasFixedDuration;

		// Token: 0x0400001F RID: 31
		[NativeName("duration")]
		private float m_Duration;

		// Token: 0x04000020 RID: 32
		[NativeName("normalizedTime")]
		private float m_NormalizedTime;

		// Token: 0x04000021 RID: 33
		[NativeName("anyState")]
		private bool m_AnyState;

		// Token: 0x04000022 RID: 34
		[NativeName("transitionType")]
		private int m_TransitionType;
	}
}
