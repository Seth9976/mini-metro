using System;
using System.Runtime.InteropServices;
using UnityEngine.Scripting;

namespace UnityEngine
{
	// Token: 0x02000005 RID: 5
	[RequiredByNativeCode]
	[StructLayout(0)]
	public class Collision2D
	{
		// Token: 0x0400000E RID: 14
		internal int m_Collider;

		// Token: 0x0400000F RID: 15
		internal int m_OtherCollider;

		// Token: 0x04000010 RID: 16
		internal int m_Rigidbody;

		// Token: 0x04000011 RID: 17
		internal int m_OtherRigidbody;

		// Token: 0x04000012 RID: 18
		internal Vector2 m_RelativeVelocity;

		// Token: 0x04000013 RID: 19
		internal int m_Enabled;

		// Token: 0x04000014 RID: 20
		internal int m_ContactCount;

		// Token: 0x04000015 RID: 21
		internal ContactPoint2D[] m_ReusedContacts;

		// Token: 0x04000016 RID: 22
		internal ContactPoint2D[] m_LegacyContacts;
	}
}
