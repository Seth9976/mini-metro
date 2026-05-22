using System;

namespace Steamworks
{
	// Token: 0x020001EA RID: 490
	[Serializable]
	public struct HSteamPipe : IEquatable<HSteamPipe>, IComparable<HSteamPipe>
	{
		// Token: 0x06000BE5 RID: 3045 RVA: 0x000108B2 File Offset: 0x0000EAB2
		public HSteamPipe(int value)
		{
			this.m_HSteamPipe = value;
		}

		// Token: 0x06000BE6 RID: 3046 RVA: 0x000108BB File Offset: 0x0000EABB
		public override string ToString()
		{
			return this.m_HSteamPipe.ToString();
		}

		// Token: 0x06000BE7 RID: 3047 RVA: 0x000108C8 File Offset: 0x0000EAC8
		public override bool Equals(object other)
		{
			return other is HSteamPipe && this == (HSteamPipe)other;
		}

		// Token: 0x06000BE8 RID: 3048 RVA: 0x000108E5 File Offset: 0x0000EAE5
		public override int GetHashCode()
		{
			return this.m_HSteamPipe.GetHashCode();
		}

		// Token: 0x06000BE9 RID: 3049 RVA: 0x000108F2 File Offset: 0x0000EAF2
		public static bool operator ==(HSteamPipe x, HSteamPipe y)
		{
			return x.m_HSteamPipe == y.m_HSteamPipe;
		}

		// Token: 0x06000BEA RID: 3050 RVA: 0x00010902 File Offset: 0x0000EB02
		public static bool operator !=(HSteamPipe x, HSteamPipe y)
		{
			return !(x == y);
		}

		// Token: 0x06000BEB RID: 3051 RVA: 0x0001090E File Offset: 0x0000EB0E
		public static explicit operator HSteamPipe(int value)
		{
			return new HSteamPipe(value);
		}

		// Token: 0x06000BEC RID: 3052 RVA: 0x00010916 File Offset: 0x0000EB16
		public static explicit operator int(HSteamPipe that)
		{
			return that.m_HSteamPipe;
		}

		// Token: 0x06000BED RID: 3053 RVA: 0x000108F2 File Offset: 0x0000EAF2
		public bool Equals(HSteamPipe other)
		{
			return this.m_HSteamPipe == other.m_HSteamPipe;
		}

		// Token: 0x06000BEE RID: 3054 RVA: 0x0001091E File Offset: 0x0000EB1E
		public int CompareTo(HSteamPipe other)
		{
			return this.m_HSteamPipe.CompareTo(other.m_HSteamPipe);
		}

		// Token: 0x04000BA9 RID: 2985
		public int m_HSteamPipe;
	}
}
