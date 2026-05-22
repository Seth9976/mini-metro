using System;
using UnityEngine.Bindings;

namespace UnityEngine
{
	// Token: 0x0200000E RID: 14
	[NativeHeader("Modules/Animation/HumanDescription.h")]
	[NativeType(CodegenOptions.Custom, "MonoHumanLimit")]
	[NativeHeader("Modules/Animation/ScriptBindings/AvatarBuilder.bindings.h")]
	public struct HumanLimit
	{
		// Token: 0x04000029 RID: 41
		private Vector3 m_Min;

		// Token: 0x0400002A RID: 42
		private Vector3 m_Max;

		// Token: 0x0400002B RID: 43
		private Vector3 m_Center;

		// Token: 0x0400002C RID: 44
		private float m_AxisLength;

		// Token: 0x0400002D RID: 45
		private int m_UseDefaultValues;
	}
}
