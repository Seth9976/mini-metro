using System;

namespace Steamworks
{
	// Token: 0x020001E4 RID: 484
	[Serializable]
	public struct SteamAPICall_t : IEquatable<SteamAPICall_t>, IComparable<SteamAPICall_t>
	{
		// Token: 0x06000BAB RID: 2987 RVA: 0x0001042D File Offset: 0x0000E62D
		public SteamAPICall_t(ulong value)
		{
			this.m_SteamAPICall = value;
		}

		// Token: 0x06000BAC RID: 2988 RVA: 0x00010436 File Offset: 0x0000E636
		public override string ToString()
		{
			return this.m_SteamAPICall.ToString();
		}

		// Token: 0x06000BAD RID: 2989 RVA: 0x00010443 File Offset: 0x0000E643
		public override bool Equals(object other)
		{
			return other is SteamAPICall_t && this == (SteamAPICall_t)other;
		}

		// Token: 0x06000BAE RID: 2990 RVA: 0x00010460 File Offset: 0x0000E660
		public override int GetHashCode()
		{
			return this.m_SteamAPICall.GetHashCode();
		}

		// Token: 0x06000BAF RID: 2991 RVA: 0x0001046D File Offset: 0x0000E66D
		public static bool operator ==(SteamAPICall_t x, SteamAPICall_t y)
		{
			return x.m_SteamAPICall == y.m_SteamAPICall;
		}

		// Token: 0x06000BB0 RID: 2992 RVA: 0x0001047D File Offset: 0x0000E67D
		public static bool operator !=(SteamAPICall_t x, SteamAPICall_t y)
		{
			return !(x == y);
		}

		// Token: 0x06000BB1 RID: 2993 RVA: 0x00010489 File Offset: 0x0000E689
		public static explicit operator SteamAPICall_t(ulong value)
		{
			return new SteamAPICall_t(value);
		}

		// Token: 0x06000BB2 RID: 2994 RVA: 0x00010491 File Offset: 0x0000E691
		public static explicit operator ulong(SteamAPICall_t that)
		{
			return that.m_SteamAPICall;
		}

		// Token: 0x06000BB3 RID: 2995 RVA: 0x0001046D File Offset: 0x0000E66D
		public bool Equals(SteamAPICall_t other)
		{
			return this.m_SteamAPICall == other.m_SteamAPICall;
		}

		// Token: 0x06000BB4 RID: 2996 RVA: 0x00010499 File Offset: 0x0000E699
		public int CompareTo(SteamAPICall_t other)
		{
			return this.m_SteamAPICall.CompareTo(other.m_SteamAPICall);
		}

		// Token: 0x04000B9E RID: 2974
		public static readonly SteamAPICall_t Invalid = new SteamAPICall_t(0UL);

		// Token: 0x04000B9F RID: 2975
		public ulong m_SteamAPICall;
	}
}
