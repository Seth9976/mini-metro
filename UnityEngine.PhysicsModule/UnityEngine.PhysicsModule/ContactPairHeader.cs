using System;

namespace UnityEngine
{
	// Token: 0x02000012 RID: 18
	public readonly struct ContactPairHeader
	{
		// Token: 0x1700000C RID: 12
		// (get) Token: 0x0600004D RID: 77 RVA: 0x00002C4A File Offset: 0x00000E4A
		public Component Body
		{
			get
			{
				return Physics.GetBodyByInstanceID(this.m_BodyID);
			}
		}

		// Token: 0x1700000D RID: 13
		// (get) Token: 0x0600004E RID: 78 RVA: 0x00002C57 File Offset: 0x00000E57
		public Component OtherBody
		{
			get
			{
				return Physics.GetBodyByInstanceID(this.m_OtherBodyID);
			}
		}

		// Token: 0x1700000E RID: 14
		// (get) Token: 0x0600004F RID: 79 RVA: 0x00002C64 File Offset: 0x00000E64
		internal bool HasRemovedBody
		{
			get
			{
				return (this.m_Flags & CollisionPairHeaderFlags.RemovedActor) != (CollisionPairHeaderFlags)0 || (this.m_Flags & CollisionPairHeaderFlags.RemovedOtherActor) > (CollisionPairHeaderFlags)0;
			}
		}

		// Token: 0x06000050 RID: 80 RVA: 0x00002C80 File Offset: 0x00000E80
		public readonly ref ContactPair GetContactPair(int index)
		{
			return this.GetContactPair_Internal(index);
		}

		// Token: 0x06000051 RID: 81 RVA: 0x00002C9C File Offset: 0x00000E9C
		internal unsafe ContactPair* GetContactPair_Internal(int index)
		{
			bool flag = (long)index >= (long)((ulong)this.m_NbPairs);
			if (flag)
			{
				throw new IndexOutOfRangeException("Invalid ContactPair index. Index should be greater than 0 and less than ContactPairHeader.PairCount");
			}
			return this.m_StartPtr.ToInt64() / (long)sizeof(ContactPair) + index * sizeof(ContactPair);
		}

		// Token: 0x0400002B RID: 43
		internal readonly int m_BodyID;

		// Token: 0x0400002C RID: 44
		internal readonly int m_OtherBodyID;

		// Token: 0x0400002D RID: 45
		internal readonly IntPtr m_StartPtr;

		// Token: 0x0400002E RID: 46
		internal readonly uint m_NbPairs;

		// Token: 0x0400002F RID: 47
		internal readonly CollisionPairHeaderFlags m_Flags;

		// Token: 0x04000030 RID: 48
		internal readonly Vector3 m_RelativeVelocity;
	}
}
