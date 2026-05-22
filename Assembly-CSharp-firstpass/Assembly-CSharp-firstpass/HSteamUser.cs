using System;

namespace Steamworks
{
	// Token: 0x020001EB RID: 491
	[Serializable]
	public struct HSteamUser : IEquatable<HSteamUser>, IComparable<HSteamUser>
	{
		// Token: 0x06000BEF RID: 3055 RVA: 0x00010931 File Offset: 0x0000EB31
		public HSteamUser(int value)
		{
			this.m_HSteamUser = value;
		}

		// Token: 0x06000BF0 RID: 3056 RVA: 0x0001093A File Offset: 0x0000EB3A
		public override string ToString()
		{
			return this.m_HSteamUser.ToString();
		}

		// Token: 0x06000BF1 RID: 3057 RVA: 0x00010947 File Offset: 0x0000EB47
		public override bool Equals(object other)
		{
			return other is HSteamUser && this == (HSteamUser)other;
		}

		// Token: 0x06000BF2 RID: 3058 RVA: 0x00010964 File Offset: 0x0000EB64
		public override int GetHashCode()
		{
			return this.m_HSteamUser.GetHashCode();
		}

		// Token: 0x06000BF3 RID: 3059 RVA: 0x00010971 File Offset: 0x0000EB71
		public static bool operator ==(HSteamUser x, HSteamUser y)
		{
			return x.m_HSteamUser == y.m_HSteamUser;
		}

		// Token: 0x06000BF4 RID: 3060 RVA: 0x00010981 File Offset: 0x0000EB81
		public static bool operator !=(HSteamUser x, HSteamUser y)
		{
			return !(x == y);
		}

		// Token: 0x06000BF5 RID: 3061 RVA: 0x0001098D File Offset: 0x0000EB8D
		public static explicit operator HSteamUser(int value)
		{
			return new HSteamUser(value);
		}

		// Token: 0x06000BF6 RID: 3062 RVA: 0x00010995 File Offset: 0x0000EB95
		public static explicit operator int(HSteamUser that)
		{
			return that.m_HSteamUser;
		}

		// Token: 0x06000BF7 RID: 3063 RVA: 0x00010971 File Offset: 0x0000EB71
		public bool Equals(HSteamUser other)
		{
			return this.m_HSteamUser == other.m_HSteamUser;
		}

		// Token: 0x06000BF8 RID: 3064 RVA: 0x0001099D File Offset: 0x0000EB9D
		public int CompareTo(HSteamUser other)
		{
			return this.m_HSteamUser.CompareTo(other.m_HSteamUser);
		}

		// Token: 0x04000BAA RID: 2986
		public int m_HSteamUser;
	}
}
