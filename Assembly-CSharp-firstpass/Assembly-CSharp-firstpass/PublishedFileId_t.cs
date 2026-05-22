using System;

namespace Steamworks
{
	// Token: 0x020001D8 RID: 472
	[Serializable]
	public struct PublishedFileId_t : IEquatable<PublishedFileId_t>, IComparable<PublishedFileId_t>
	{
		// Token: 0x06000B29 RID: 2857 RVA: 0x0000FDB0 File Offset: 0x0000DFB0
		public PublishedFileId_t(ulong value)
		{
			this.m_PublishedFileId = value;
		}

		// Token: 0x06000B2A RID: 2858 RVA: 0x0000FDB9 File Offset: 0x0000DFB9
		public override string ToString()
		{
			return this.m_PublishedFileId.ToString();
		}

		// Token: 0x06000B2B RID: 2859 RVA: 0x0000FDC6 File Offset: 0x0000DFC6
		public override bool Equals(object other)
		{
			return other is PublishedFileId_t && this == (PublishedFileId_t)other;
		}

		// Token: 0x06000B2C RID: 2860 RVA: 0x0000FDE3 File Offset: 0x0000DFE3
		public override int GetHashCode()
		{
			return this.m_PublishedFileId.GetHashCode();
		}

		// Token: 0x06000B2D RID: 2861 RVA: 0x0000FDF0 File Offset: 0x0000DFF0
		public static bool operator ==(PublishedFileId_t x, PublishedFileId_t y)
		{
			return x.m_PublishedFileId == y.m_PublishedFileId;
		}

		// Token: 0x06000B2E RID: 2862 RVA: 0x0000FE00 File Offset: 0x0000E000
		public static bool operator !=(PublishedFileId_t x, PublishedFileId_t y)
		{
			return !(x == y);
		}

		// Token: 0x06000B2F RID: 2863 RVA: 0x0000FE0C File Offset: 0x0000E00C
		public static explicit operator PublishedFileId_t(ulong value)
		{
			return new PublishedFileId_t(value);
		}

		// Token: 0x06000B30 RID: 2864 RVA: 0x0000FE14 File Offset: 0x0000E014
		public static explicit operator ulong(PublishedFileId_t that)
		{
			return that.m_PublishedFileId;
		}

		// Token: 0x06000B31 RID: 2865 RVA: 0x0000FDF0 File Offset: 0x0000DFF0
		public bool Equals(PublishedFileId_t other)
		{
			return this.m_PublishedFileId == other.m_PublishedFileId;
		}

		// Token: 0x06000B32 RID: 2866 RVA: 0x0000FE1C File Offset: 0x0000E01C
		public int CompareTo(PublishedFileId_t other)
		{
			return this.m_PublishedFileId.CompareTo(other.m_PublishedFileId);
		}

		// Token: 0x04000B88 RID: 2952
		public static readonly PublishedFileId_t Invalid = new PublishedFileId_t(0UL);

		// Token: 0x04000B89 RID: 2953
		public ulong m_PublishedFileId;
	}
}
