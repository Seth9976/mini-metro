using System;

namespace Steamworks
{
	// Token: 0x020001E1 RID: 481
	[Serializable]
	public struct PartyBeaconID_t : IEquatable<PartyBeaconID_t>, IComparable<PartyBeaconID_t>
	{
		// Token: 0x06000B8B RID: 2955 RVA: 0x00010294 File Offset: 0x0000E494
		public PartyBeaconID_t(ulong value)
		{
			this.m_PartyBeaconID = value;
		}

		// Token: 0x06000B8C RID: 2956 RVA: 0x0001029D File Offset: 0x0000E49D
		public override string ToString()
		{
			return this.m_PartyBeaconID.ToString();
		}

		// Token: 0x06000B8D RID: 2957 RVA: 0x000102AA File Offset: 0x0000E4AA
		public override bool Equals(object other)
		{
			return other is PartyBeaconID_t && this == (PartyBeaconID_t)other;
		}

		// Token: 0x06000B8E RID: 2958 RVA: 0x000102C7 File Offset: 0x0000E4C7
		public override int GetHashCode()
		{
			return this.m_PartyBeaconID.GetHashCode();
		}

		// Token: 0x06000B8F RID: 2959 RVA: 0x000102D4 File Offset: 0x0000E4D4
		public static bool operator ==(PartyBeaconID_t x, PartyBeaconID_t y)
		{
			return x.m_PartyBeaconID == y.m_PartyBeaconID;
		}

		// Token: 0x06000B90 RID: 2960 RVA: 0x000102E4 File Offset: 0x0000E4E4
		public static bool operator !=(PartyBeaconID_t x, PartyBeaconID_t y)
		{
			return !(x == y);
		}

		// Token: 0x06000B91 RID: 2961 RVA: 0x000102F0 File Offset: 0x0000E4F0
		public static explicit operator PartyBeaconID_t(ulong value)
		{
			return new PartyBeaconID_t(value);
		}

		// Token: 0x06000B92 RID: 2962 RVA: 0x000102F8 File Offset: 0x0000E4F8
		public static explicit operator ulong(PartyBeaconID_t that)
		{
			return that.m_PartyBeaconID;
		}

		// Token: 0x06000B93 RID: 2963 RVA: 0x000102D4 File Offset: 0x0000E4D4
		public bool Equals(PartyBeaconID_t other)
		{
			return this.m_PartyBeaconID == other.m_PartyBeaconID;
		}

		// Token: 0x06000B94 RID: 2964 RVA: 0x00010300 File Offset: 0x0000E500
		public int CompareTo(PartyBeaconID_t other)
		{
			return this.m_PartyBeaconID.CompareTo(other.m_PartyBeaconID);
		}

		// Token: 0x04000B99 RID: 2969
		public static readonly PartyBeaconID_t Invalid = new PartyBeaconID_t(0UL);

		// Token: 0x04000B9A RID: 2970
		public ulong m_PartyBeaconID;
	}
}
