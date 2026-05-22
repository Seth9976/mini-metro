using System;
using UnityEngine.Bindings;
using UnityEngine.Scripting;

namespace UnityEngine
{
	// Token: 0x02000008 RID: 8
	[UsedByNativeCode]
	[NativeHeader("Runtime/Interfaces/IRaycast.h")]
	[NativeHeader("PhysicsScriptingClasses.h")]
	[NativeHeader("Modules/Physics/RaycastHit.h")]
	public struct RaycastHit
	{
		// Token: 0x17000005 RID: 5
		// (get) Token: 0x06000037 RID: 55 RVA: 0x0000298C File Offset: 0x00000B8C
		public Collider collider
		{
			get
			{
				return Object.FindObjectFromInstanceID(this.m_Collider) as Collider;
			}
		}

		// Token: 0x17000006 RID: 6
		// (get) Token: 0x06000038 RID: 56 RVA: 0x000029B0 File Offset: 0x00000BB0
		public Vector3 point
		{
			get
			{
				return this.m_Point;
			}
		}

		// Token: 0x17000007 RID: 7
		// (get) Token: 0x06000039 RID: 57 RVA: 0x000029C8 File Offset: 0x00000BC8
		public Vector3 normal
		{
			get
			{
				return this.m_Normal;
			}
		}

		// Token: 0x17000008 RID: 8
		// (get) Token: 0x0600003A RID: 58 RVA: 0x000029E0 File Offset: 0x00000BE0
		public float distance
		{
			get
			{
				return this.m_Distance;
			}
		}

		// Token: 0x17000009 RID: 9
		// (get) Token: 0x0600003B RID: 59 RVA: 0x000029F8 File Offset: 0x00000BF8
		public Transform transform
		{
			get
			{
				Rigidbody rigidbody = this.rigidbody;
				bool flag = rigidbody != null;
				Transform transform;
				if (flag)
				{
					transform = rigidbody.transform;
				}
				else
				{
					bool flag2 = this.collider != null;
					if (flag2)
					{
						transform = this.collider.transform;
					}
					else
					{
						transform = null;
					}
				}
				return transform;
			}
		}

		// Token: 0x1700000A RID: 10
		// (get) Token: 0x0600003C RID: 60 RVA: 0x00002A44 File Offset: 0x00000C44
		public Rigidbody rigidbody
		{
			get
			{
				return (this.collider != null) ? this.collider.attachedRigidbody : null;
			}
		}

		// Token: 0x0400001E RID: 30
		[NativeName("point")]
		internal Vector3 m_Point;

		// Token: 0x0400001F RID: 31
		[NativeName("normal")]
		internal Vector3 m_Normal;

		// Token: 0x04000020 RID: 32
		[NativeName("faceID")]
		internal uint m_FaceID;

		// Token: 0x04000021 RID: 33
		[NativeName("distance")]
		internal float m_Distance;

		// Token: 0x04000022 RID: 34
		[NativeName("uv")]
		internal Vector2 m_UV;

		// Token: 0x04000023 RID: 35
		[NativeName("collider")]
		internal int m_Collider;
	}
}
