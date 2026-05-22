using System;
using System.Runtime.CompilerServices;
using UnityEngine.Bindings;
using UnityEngine.Scripting;

namespace UnityEngine
{
	// Token: 0x02000013 RID: 19
	[UsedByNativeCode]
	public readonly struct ContactPair
	{
		// Token: 0x1700000F RID: 15
		// (get) Token: 0x06000052 RID: 82 RVA: 0x00002CE1 File Offset: 0x00000EE1
		public Collider Collider
		{
			get
			{
				return (this.m_ColliderID == 0) ? null : Physics.GetColliderByInstanceID(this.m_ColliderID);
			}
		}

		// Token: 0x17000010 RID: 16
		// (get) Token: 0x06000053 RID: 83 RVA: 0x00002CF9 File Offset: 0x00000EF9
		public Collider OtherCollider
		{
			get
			{
				return (this.m_OtherColliderID == 0) ? null : Physics.GetColliderByInstanceID(this.m_OtherColliderID);
			}
		}

		// Token: 0x17000011 RID: 17
		// (get) Token: 0x06000054 RID: 84 RVA: 0x00002D11 File Offset: 0x00000F11
		public bool IsCollisionEnter
		{
			get
			{
				return (this.m_Events & CollisionPairEventFlags.NotifyTouchFound) > (CollisionPairEventFlags)0;
			}
		}

		// Token: 0x17000012 RID: 18
		// (get) Token: 0x06000055 RID: 85 RVA: 0x00002D1E File Offset: 0x00000F1E
		public bool IsCollisionExit
		{
			get
			{
				return (this.m_Events & CollisionPairEventFlags.NotifyTouchLost) > (CollisionPairEventFlags)0;
			}
		}

		// Token: 0x17000013 RID: 19
		// (get) Token: 0x06000056 RID: 86 RVA: 0x00002D2C File Offset: 0x00000F2C
		public bool IsCollisionStay
		{
			get
			{
				return (this.m_Events & CollisionPairEventFlags.NotifyTouchPersists) > (CollisionPairEventFlags)0;
			}
		}

		// Token: 0x17000014 RID: 20
		// (get) Token: 0x06000057 RID: 87 RVA: 0x00002D39 File Offset: 0x00000F39
		internal bool HasRemovedCollider
		{
			get
			{
				return (this.m_Flags & CollisionPairFlags.RemovedShape) != (CollisionPairFlags)0 || (this.m_Flags & CollisionPairFlags.RemovedOtherShape) > (CollisionPairFlags)0;
			}
		}

		// Token: 0x06000058 RID: 88 RVA: 0x00002D53 File Offset: 0x00000F53
		internal int ExtractContactsArray([Unmarshalled] ContactPoint[] managedContainer, bool flipped)
		{
			return ContactPair.ExtractContactsArray_Injected(ref this, managedContainer, flipped);
		}

		// Token: 0x06000059 RID: 89
		[MethodImpl(MethodImplOptions.InternalCall)]
		private static extern int ExtractContactsArray_Injected(ref ContactPair _unity_self, ContactPoint[] managedContainer, bool flipped);

		// Token: 0x04000031 RID: 49
		internal readonly int m_ColliderID;

		// Token: 0x04000032 RID: 50
		internal readonly int m_OtherColliderID;

		// Token: 0x04000033 RID: 51
		internal readonly IntPtr m_StartPtr;

		// Token: 0x04000034 RID: 52
		internal readonly uint m_NbPoints;

		// Token: 0x04000035 RID: 53
		internal readonly CollisionPairFlags m_Flags;

		// Token: 0x04000036 RID: 54
		internal readonly CollisionPairEventFlags m_Events;

		// Token: 0x04000037 RID: 55
		internal readonly Vector3 m_ImpulseSum;
	}
}
