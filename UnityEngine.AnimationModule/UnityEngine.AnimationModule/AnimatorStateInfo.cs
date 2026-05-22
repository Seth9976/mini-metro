using System;
using UnityEngine.Bindings;
using UnityEngine.Scripting;

namespace UnityEngine
{
	// Token: 0x02000008 RID: 8
	[RequiredByNativeCode]
	[NativeHeader("Modules/Animation/AnimatorInfo.h")]
	public struct AnimatorStateInfo
	{
		// Token: 0x04000012 RID: 18
		private int m_Name;

		// Token: 0x04000013 RID: 19
		private int m_Path;

		// Token: 0x04000014 RID: 20
		private int m_FullPath;

		// Token: 0x04000015 RID: 21
		private float m_NormalizedTime;

		// Token: 0x04000016 RID: 22
		private float m_Length;

		// Token: 0x04000017 RID: 23
		private float m_Speed;

		// Token: 0x04000018 RID: 24
		private float m_SpeedMultiplier;

		// Token: 0x04000019 RID: 25
		private int m_Tag;

		// Token: 0x0400001A RID: 26
		private int m_Loop;
	}
}
