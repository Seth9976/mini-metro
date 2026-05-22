using System;

namespace Steamworks
{
	// Token: 0x020001B9 RID: 441
	[Serializable]
	public struct FriendsGroupID_t : IEquatable<FriendsGroupID_t>, IComparable<FriendsGroupID_t>
	{
		// Token: 0x06000A1D RID: 2589 RVA: 0x0000F011 File Offset: 0x0000D211
		public FriendsGroupID_t(short value)
		{
			this.m_FriendsGroupID = value;
		}

		// Token: 0x06000A1E RID: 2590 RVA: 0x0000F01A File Offset: 0x0000D21A
		public override string ToString()
		{
			return this.m_FriendsGroupID.ToString();
		}

		// Token: 0x06000A1F RID: 2591 RVA: 0x0000F027 File Offset: 0x0000D227
		public override bool Equals(object other)
		{
			return other is FriendsGroupID_t && this == (FriendsGroupID_t)other;
		}

		// Token: 0x06000A20 RID: 2592 RVA: 0x0000F044 File Offset: 0x0000D244
		public override int GetHashCode()
		{
			return this.m_FriendsGroupID.GetHashCode();
		}

		// Token: 0x06000A21 RID: 2593 RVA: 0x0000F051 File Offset: 0x0000D251
		public static bool operator ==(FriendsGroupID_t x, FriendsGroupID_t y)
		{
			return x.m_FriendsGroupID == y.m_FriendsGroupID;
		}

		// Token: 0x06000A22 RID: 2594 RVA: 0x0000F061 File Offset: 0x0000D261
		public static bool operator !=(FriendsGroupID_t x, FriendsGroupID_t y)
		{
			return !(x == y);
		}

		// Token: 0x06000A23 RID: 2595 RVA: 0x0000F06D File Offset: 0x0000D26D
		public static explicit operator FriendsGroupID_t(short value)
		{
			return new FriendsGroupID_t(value);
		}

		// Token: 0x06000A24 RID: 2596 RVA: 0x0000F075 File Offset: 0x0000D275
		public static explicit operator short(FriendsGroupID_t that)
		{
			return that.m_FriendsGroupID;
		}

		// Token: 0x06000A25 RID: 2597 RVA: 0x0000F051 File Offset: 0x0000D251
		public bool Equals(FriendsGroupID_t other)
		{
			return this.m_FriendsGroupID == other.m_FriendsGroupID;
		}

		// Token: 0x06000A26 RID: 2598 RVA: 0x0000F07D File Offset: 0x0000D27D
		public int CompareTo(FriendsGroupID_t other)
		{
			return this.m_FriendsGroupID.CompareTo(other.m_FriendsGroupID);
		}

		// Token: 0x04000B48 RID: 2888
		public static readonly FriendsGroupID_t Invalid = new FriendsGroupID_t(-1);

		// Token: 0x04000B49 RID: 2889
		public short m_FriendsGroupID;
	}
}
