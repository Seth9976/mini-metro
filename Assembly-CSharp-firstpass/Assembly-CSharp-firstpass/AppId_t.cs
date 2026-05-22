using System;

namespace Steamworks
{
	// Token: 0x020001DE RID: 478
	[Serializable]
	public struct AppId_t : IEquatable<AppId_t>, IComparable<AppId_t>
	{
		// Token: 0x06000B6A RID: 2922 RVA: 0x000100EF File Offset: 0x0000E2EF
		public AppId_t(uint value)
		{
			this.m_AppId = value;
		}

		// Token: 0x06000B6B RID: 2923 RVA: 0x000100F8 File Offset: 0x0000E2F8
		public override string ToString()
		{
			return this.m_AppId.ToString();
		}

		// Token: 0x06000B6C RID: 2924 RVA: 0x00010105 File Offset: 0x0000E305
		public override bool Equals(object other)
		{
			return other is AppId_t && this == (AppId_t)other;
		}

		// Token: 0x06000B6D RID: 2925 RVA: 0x00010122 File Offset: 0x0000E322
		public override int GetHashCode()
		{
			return this.m_AppId.GetHashCode();
		}

		// Token: 0x06000B6E RID: 2926 RVA: 0x0001012F File Offset: 0x0000E32F
		public static bool operator ==(AppId_t x, AppId_t y)
		{
			return x.m_AppId == y.m_AppId;
		}

		// Token: 0x06000B6F RID: 2927 RVA: 0x0001013F File Offset: 0x0000E33F
		public static bool operator !=(AppId_t x, AppId_t y)
		{
			return !(x == y);
		}

		// Token: 0x06000B70 RID: 2928 RVA: 0x0001014B File Offset: 0x0000E34B
		public static explicit operator AppId_t(uint value)
		{
			return new AppId_t(value);
		}

		// Token: 0x06000B71 RID: 2929 RVA: 0x00010153 File Offset: 0x0000E353
		public static explicit operator uint(AppId_t that)
		{
			return that.m_AppId;
		}

		// Token: 0x06000B72 RID: 2930 RVA: 0x0001012F File Offset: 0x0000E32F
		public bool Equals(AppId_t other)
		{
			return this.m_AppId == other.m_AppId;
		}

		// Token: 0x06000B73 RID: 2931 RVA: 0x0001015B File Offset: 0x0000E35B
		public int CompareTo(AppId_t other)
		{
			return this.m_AppId.CompareTo(other.m_AppId);
		}

		// Token: 0x04000B93 RID: 2963
		public static readonly AppId_t Invalid = new AppId_t(0U);

		// Token: 0x04000B94 RID: 2964
		public uint m_AppId;
	}
}
