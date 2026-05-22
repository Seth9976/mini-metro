using System;
using UnityEngine.Bindings;
using UnityEngine.Scripting;

namespace UnityEngine
{
	// Token: 0x02000006 RID: 6
	[RequiredByNativeCode(Optional = false, GenerateProxy = true)]
	[NativeClass("ScriptingContactPoint2D", "struct ScriptingContactPoint2D;")]
	[NativeHeader("Modules/Physics2D/Public/PhysicsScripting2D.h")]
	public struct ContactPoint2D
	{
		// Token: 0x04000017 RID: 23
		[NativeName("point")]
		private Vector2 m_Point;

		// Token: 0x04000018 RID: 24
		[NativeName("normal")]
		private Vector2 m_Normal;

		// Token: 0x04000019 RID: 25
		[NativeName("relativeVelocity")]
		private Vector2 m_RelativeVelocity;

		// Token: 0x0400001A RID: 26
		[NativeName("separation")]
		private float m_Separation;

		// Token: 0x0400001B RID: 27
		[NativeName("normalImpulse")]
		private float m_NormalImpulse;

		// Token: 0x0400001C RID: 28
		[NativeName("tangentImpulse")]
		private float m_TangentImpulse;

		// Token: 0x0400001D RID: 29
		[NativeName("collider")]
		private int m_Collider;

		// Token: 0x0400001E RID: 30
		[NativeName("otherCollider")]
		private int m_OtherCollider;

		// Token: 0x0400001F RID: 31
		[NativeName("rigidbody")]
		private int m_Rigidbody;

		// Token: 0x04000020 RID: 32
		[NativeName("otherRigidbody")]
		private int m_OtherRigidbody;

		// Token: 0x04000021 RID: 33
		[NativeName("enabled")]
		private int m_Enabled;
	}
}
