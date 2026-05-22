using System;
using UnityEngine.Bindings;
using UnityEngine.Scripting;

namespace UnityEngine
{
	// Token: 0x02000010 RID: 16
	[UsedByNativeCode]
	[NativeHeader("Modules/Physics/MessageParameters.h")]
	public struct ContactPoint
	{
		// Token: 0x04000024 RID: 36
		internal Vector3 m_Point;

		// Token: 0x04000025 RID: 37
		internal Vector3 m_Normal;

		// Token: 0x04000026 RID: 38
		internal Vector3 m_Impulse;

		// Token: 0x04000027 RID: 39
		internal int m_ThisColliderInstanceID;

		// Token: 0x04000028 RID: 40
		internal int m_OtherColliderInstanceID;

		// Token: 0x04000029 RID: 41
		internal float m_Separation;
	}
}
