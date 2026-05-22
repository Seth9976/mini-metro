using System;

namespace Steamworks
{
	// Token: 0x020001C1 RID: 449
	[Serializable]
	public struct SteamInventoryResult_t : IEquatable<SteamInventoryResult_t>, IComparable<SteamInventoryResult_t>
	{
		// Token: 0x06000A71 RID: 2673 RVA: 0x0000F43D File Offset: 0x0000D63D
		public SteamInventoryResult_t(int value)
		{
			this.m_SteamInventoryResult = value;
		}

		// Token: 0x06000A72 RID: 2674 RVA: 0x0000F446 File Offset: 0x0000D646
		public override string ToString()
		{
			return this.m_SteamInventoryResult.ToString();
		}

		// Token: 0x06000A73 RID: 2675 RVA: 0x0000F453 File Offset: 0x0000D653
		public override bool Equals(object other)
		{
			return other is SteamInventoryResult_t && this == (SteamInventoryResult_t)other;
		}

		// Token: 0x06000A74 RID: 2676 RVA: 0x0000F470 File Offset: 0x0000D670
		public override int GetHashCode()
		{
			return this.m_SteamInventoryResult.GetHashCode();
		}

		// Token: 0x06000A75 RID: 2677 RVA: 0x0000F47D File Offset: 0x0000D67D
		public static bool operator ==(SteamInventoryResult_t x, SteamInventoryResult_t y)
		{
			return x.m_SteamInventoryResult == y.m_SteamInventoryResult;
		}

		// Token: 0x06000A76 RID: 2678 RVA: 0x0000F48D File Offset: 0x0000D68D
		public static bool operator !=(SteamInventoryResult_t x, SteamInventoryResult_t y)
		{
			return !(x == y);
		}

		// Token: 0x06000A77 RID: 2679 RVA: 0x0000F499 File Offset: 0x0000D699
		public static explicit operator SteamInventoryResult_t(int value)
		{
			return new SteamInventoryResult_t(value);
		}

		// Token: 0x06000A78 RID: 2680 RVA: 0x0000F4A1 File Offset: 0x0000D6A1
		public static explicit operator int(SteamInventoryResult_t that)
		{
			return that.m_SteamInventoryResult;
		}

		// Token: 0x06000A79 RID: 2681 RVA: 0x0000F47D File Offset: 0x0000D67D
		public bool Equals(SteamInventoryResult_t other)
		{
			return this.m_SteamInventoryResult == other.m_SteamInventoryResult;
		}

		// Token: 0x06000A7A RID: 2682 RVA: 0x0000F4A9 File Offset: 0x0000D6A9
		public int CompareTo(SteamInventoryResult_t other)
		{
			return this.m_SteamInventoryResult.CompareTo(other.m_SteamInventoryResult);
		}

		// Token: 0x04000B54 RID: 2900
		public static readonly SteamInventoryResult_t Invalid = new SteamInventoryResult_t(-1);

		// Token: 0x04000B55 RID: 2901
		public int m_SteamInventoryResult;
	}
}
