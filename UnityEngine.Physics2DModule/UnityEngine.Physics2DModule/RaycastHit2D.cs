using System;
using UnityEngine.Bindings;
using UnityEngine.Scripting;

namespace UnityEngine
{
	// Token: 0x02000007 RID: 7
	[NativeHeader("Runtime/Interfaces/IPhysics2D.h")]
	[NativeClass("RaycastHit2D", "struct RaycastHit2D;")]
	[RequiredByNativeCode(Optional = true, GenerateProxy = true)]
	public struct RaycastHit2D
	{
		// Token: 0x17000003 RID: 3
		// (get) Token: 0x0600002A RID: 42 RVA: 0x0000252C File Offset: 0x0000072C
		public Vector2 point
		{
			get
			{
				return this.m_Point;
			}
		}

		// Token: 0x17000004 RID: 4
		// (get) Token: 0x0600002B RID: 43 RVA: 0x00002544 File Offset: 0x00000744
		public Vector2 normal
		{
			get
			{
				return this.m_Normal;
			}
		}

		// Token: 0x17000005 RID: 5
		// (get) Token: 0x0600002C RID: 44 RVA: 0x0000255C File Offset: 0x0000075C
		public float distance
		{
			get
			{
				return this.m_Distance;
			}
		}

		// Token: 0x17000006 RID: 6
		// (get) Token: 0x0600002D RID: 45 RVA: 0x00002574 File Offset: 0x00000774
		public Collider2D collider
		{
			get
			{
				return Object.FindObjectFromInstanceID(this.m_Collider) as Collider2D;
			}
		}

		// Token: 0x04000022 RID: 34
		[NativeName("centroid")]
		private Vector2 m_Centroid;

		// Token: 0x04000023 RID: 35
		[NativeName("point")]
		private Vector2 m_Point;

		// Token: 0x04000024 RID: 36
		[NativeName("normal")]
		private Vector2 m_Normal;

		// Token: 0x04000025 RID: 37
		[NativeName("distance")]
		private float m_Distance;

		// Token: 0x04000026 RID: 38
		[NativeName("fraction")]
		private float m_Fraction;

		// Token: 0x04000027 RID: 39
		[NativeName("collider")]
		private int m_Collider;
	}
}
