using System;

namespace Steamworks
{
	// Token: 0x020001C6 RID: 454
	[Serializable]
	public struct HServerQuery : IEquatable<HServerQuery>, IComparable<HServerQuery>
	{
		// Token: 0x06000AA6 RID: 2726 RVA: 0x0000F6E2 File Offset: 0x0000D8E2
		public HServerQuery(int value)
		{
			this.m_HServerQuery = value;
		}

		// Token: 0x06000AA7 RID: 2727 RVA: 0x0000F6EB File Offset: 0x0000D8EB
		public override string ToString()
		{
			return this.m_HServerQuery.ToString();
		}

		// Token: 0x06000AA8 RID: 2728 RVA: 0x0000F6F8 File Offset: 0x0000D8F8
		public override bool Equals(object other)
		{
			return other is HServerQuery && this == (HServerQuery)other;
		}

		// Token: 0x06000AA9 RID: 2729 RVA: 0x0000F715 File Offset: 0x0000D915
		public override int GetHashCode()
		{
			return this.m_HServerQuery.GetHashCode();
		}

		// Token: 0x06000AAA RID: 2730 RVA: 0x0000F722 File Offset: 0x0000D922
		public static bool operator ==(HServerQuery x, HServerQuery y)
		{
			return x.m_HServerQuery == y.m_HServerQuery;
		}

		// Token: 0x06000AAB RID: 2731 RVA: 0x0000F732 File Offset: 0x0000D932
		public static bool operator !=(HServerQuery x, HServerQuery y)
		{
			return !(x == y);
		}

		// Token: 0x06000AAC RID: 2732 RVA: 0x0000F73E File Offset: 0x0000D93E
		public static explicit operator HServerQuery(int value)
		{
			return new HServerQuery(value);
		}

		// Token: 0x06000AAD RID: 2733 RVA: 0x0000F746 File Offset: 0x0000D946
		public static explicit operator int(HServerQuery that)
		{
			return that.m_HServerQuery;
		}

		// Token: 0x06000AAE RID: 2734 RVA: 0x0000F722 File Offset: 0x0000D922
		public bool Equals(HServerQuery other)
		{
			return this.m_HServerQuery == other.m_HServerQuery;
		}

		// Token: 0x06000AAF RID: 2735 RVA: 0x0000F74E File Offset: 0x0000D94E
		public int CompareTo(HServerQuery other)
		{
			return this.m_HServerQuery.CompareTo(other.m_HServerQuery);
		}

		// Token: 0x04000B5D RID: 2909
		public static readonly HServerQuery Invalid = new HServerQuery(-1);

		// Token: 0x04000B5E RID: 2910
		public int m_HServerQuery;
	}
}
