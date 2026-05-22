using System;

namespace Steamworks
{
	// Token: 0x020001C3 RID: 451
	[Serializable]
	public struct SteamItemDef_t : IEquatable<SteamItemDef_t>, IComparable<SteamItemDef_t>
	{
		// Token: 0x06000A87 RID: 2695 RVA: 0x0000F556 File Offset: 0x0000D756
		public SteamItemDef_t(int value)
		{
			this.m_SteamItemDef = value;
		}

		// Token: 0x06000A88 RID: 2696 RVA: 0x0000F55F File Offset: 0x0000D75F
		public override string ToString()
		{
			return this.m_SteamItemDef.ToString();
		}

		// Token: 0x06000A89 RID: 2697 RVA: 0x0000F56C File Offset: 0x0000D76C
		public override bool Equals(object other)
		{
			return other is SteamItemDef_t && this == (SteamItemDef_t)other;
		}

		// Token: 0x06000A8A RID: 2698 RVA: 0x0000F589 File Offset: 0x0000D789
		public override int GetHashCode()
		{
			return this.m_SteamItemDef.GetHashCode();
		}

		// Token: 0x06000A8B RID: 2699 RVA: 0x0000F596 File Offset: 0x0000D796
		public static bool operator ==(SteamItemDef_t x, SteamItemDef_t y)
		{
			return x.m_SteamItemDef == y.m_SteamItemDef;
		}

		// Token: 0x06000A8C RID: 2700 RVA: 0x0000F5A6 File Offset: 0x0000D7A6
		public static bool operator !=(SteamItemDef_t x, SteamItemDef_t y)
		{
			return !(x == y);
		}

		// Token: 0x06000A8D RID: 2701 RVA: 0x0000F5B2 File Offset: 0x0000D7B2
		public static explicit operator SteamItemDef_t(int value)
		{
			return new SteamItemDef_t(value);
		}

		// Token: 0x06000A8E RID: 2702 RVA: 0x0000F5BA File Offset: 0x0000D7BA
		public static explicit operator int(SteamItemDef_t that)
		{
			return that.m_SteamItemDef;
		}

		// Token: 0x06000A8F RID: 2703 RVA: 0x0000F596 File Offset: 0x0000D796
		public bool Equals(SteamItemDef_t other)
		{
			return this.m_SteamItemDef == other.m_SteamItemDef;
		}

		// Token: 0x06000A90 RID: 2704 RVA: 0x0000F5C2 File Offset: 0x0000D7C2
		public int CompareTo(SteamItemDef_t other)
		{
			return this.m_SteamItemDef.CompareTo(other.m_SteamItemDef);
		}

		// Token: 0x04000B58 RID: 2904
		public int m_SteamItemDef;
	}
}
