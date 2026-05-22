using System;

namespace Steamworks
{
	// Token: 0x020001D9 RID: 473
	[Serializable]
	public struct PublishedFileUpdateHandle_t : IEquatable<PublishedFileUpdateHandle_t>, IComparable<PublishedFileUpdateHandle_t>
	{
		// Token: 0x06000B34 RID: 2868 RVA: 0x0000FE3D File Offset: 0x0000E03D
		public PublishedFileUpdateHandle_t(ulong value)
		{
			this.m_PublishedFileUpdateHandle = value;
		}

		// Token: 0x06000B35 RID: 2869 RVA: 0x0000FE46 File Offset: 0x0000E046
		public override string ToString()
		{
			return this.m_PublishedFileUpdateHandle.ToString();
		}

		// Token: 0x06000B36 RID: 2870 RVA: 0x0000FE53 File Offset: 0x0000E053
		public override bool Equals(object other)
		{
			return other is PublishedFileUpdateHandle_t && this == (PublishedFileUpdateHandle_t)other;
		}

		// Token: 0x06000B37 RID: 2871 RVA: 0x0000FE70 File Offset: 0x0000E070
		public override int GetHashCode()
		{
			return this.m_PublishedFileUpdateHandle.GetHashCode();
		}

		// Token: 0x06000B38 RID: 2872 RVA: 0x0000FE7D File Offset: 0x0000E07D
		public static bool operator ==(PublishedFileUpdateHandle_t x, PublishedFileUpdateHandle_t y)
		{
			return x.m_PublishedFileUpdateHandle == y.m_PublishedFileUpdateHandle;
		}

		// Token: 0x06000B39 RID: 2873 RVA: 0x0000FE8D File Offset: 0x0000E08D
		public static bool operator !=(PublishedFileUpdateHandle_t x, PublishedFileUpdateHandle_t y)
		{
			return !(x == y);
		}

		// Token: 0x06000B3A RID: 2874 RVA: 0x0000FE99 File Offset: 0x0000E099
		public static explicit operator PublishedFileUpdateHandle_t(ulong value)
		{
			return new PublishedFileUpdateHandle_t(value);
		}

		// Token: 0x06000B3B RID: 2875 RVA: 0x0000FEA1 File Offset: 0x0000E0A1
		public static explicit operator ulong(PublishedFileUpdateHandle_t that)
		{
			return that.m_PublishedFileUpdateHandle;
		}

		// Token: 0x06000B3C RID: 2876 RVA: 0x0000FE7D File Offset: 0x0000E07D
		public bool Equals(PublishedFileUpdateHandle_t other)
		{
			return this.m_PublishedFileUpdateHandle == other.m_PublishedFileUpdateHandle;
		}

		// Token: 0x06000B3D RID: 2877 RVA: 0x0000FEA9 File Offset: 0x0000E0A9
		public int CompareTo(PublishedFileUpdateHandle_t other)
		{
			return this.m_PublishedFileUpdateHandle.CompareTo(other.m_PublishedFileUpdateHandle);
		}

		// Token: 0x04000B8A RID: 2954
		public static readonly PublishedFileUpdateHandle_t Invalid = new PublishedFileUpdateHandle_t(ulong.MaxValue);

		// Token: 0x04000B8B RID: 2955
		public ulong m_PublishedFileUpdateHandle;
	}
}
