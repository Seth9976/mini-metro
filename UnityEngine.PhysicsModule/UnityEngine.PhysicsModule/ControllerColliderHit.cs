using System;
using System.Runtime.InteropServices;
using UnityEngine.Scripting;

namespace UnityEngine
{
	// Token: 0x02000002 RID: 2
	[RequiredByNativeCode]
	[StructLayout(0)]
	public class ControllerColliderHit
	{
		// Token: 0x04000001 RID: 1
		internal CharacterController m_Controller;

		// Token: 0x04000002 RID: 2
		internal Collider m_Collider;

		// Token: 0x04000003 RID: 3
		internal Vector3 m_Point;

		// Token: 0x04000004 RID: 4
		internal Vector3 m_Normal;

		// Token: 0x04000005 RID: 5
		internal Vector3 m_MoveDirection;

		// Token: 0x04000006 RID: 6
		internal float m_MoveLength;

		// Token: 0x04000007 RID: 7
		internal int m_Push;
	}
}
