using System;

namespace Steamworks
{
	// Token: 0x020001E0 RID: 480
	[Serializable]
	public struct ManifestId_t : IEquatable<ManifestId_t>, IComparable<ManifestId_t>
	{
		// Token: 0x06000B80 RID: 2944 RVA: 0x00010207 File Offset: 0x0000E407
		public ManifestId_t(ulong value)
		{
			this.m_ManifestId = value;
		}

		// Token: 0x06000B81 RID: 2945 RVA: 0x00010210 File Offset: 0x0000E410
		public override string ToString()
		{
			return this.m_ManifestId.ToString();
		}

		// Token: 0x06000B82 RID: 2946 RVA: 0x0001021D File Offset: 0x0000E41D
		public override bool Equals(object other)
		{
			return other is ManifestId_t && this == (ManifestId_t)other;
		}

		// Token: 0x06000B83 RID: 2947 RVA: 0x0001023A File Offset: 0x0000E43A
		public override int GetHashCode()
		{
			return this.m_ManifestId.GetHashCode();
		}

		// Token: 0x06000B84 RID: 2948 RVA: 0x00010247 File Offset: 0x0000E447
		public static bool operator ==(ManifestId_t x, ManifestId_t y)
		{
			return x.m_ManifestId == y.m_ManifestId;
		}

		// Token: 0x06000B85 RID: 2949 RVA: 0x00010257 File Offset: 0x0000E457
		public static bool operator !=(ManifestId_t x, ManifestId_t y)
		{
			return !(x == y);
		}

		// Token: 0x06000B86 RID: 2950 RVA: 0x00010263 File Offset: 0x0000E463
		public static explicit operator ManifestId_t(ulong value)
		{
			return new ManifestId_t(value);
		}

		// Token: 0x06000B87 RID: 2951 RVA: 0x0001026B File Offset: 0x0000E46B
		public static explicit operator ulong(ManifestId_t that)
		{
			return that.m_ManifestId;
		}

		// Token: 0x06000B88 RID: 2952 RVA: 0x00010247 File Offset: 0x0000E447
		public bool Equals(ManifestId_t other)
		{
			return this.m_ManifestId == other.m_ManifestId;
		}

		// Token: 0x06000B89 RID: 2953 RVA: 0x00010273 File Offset: 0x0000E473
		public int CompareTo(ManifestId_t other)
		{
			return this.m_ManifestId.CompareTo(other.m_ManifestId);
		}

		// Token: 0x04000B97 RID: 2967
		public static readonly ManifestId_t Invalid = new ManifestId_t(0UL);

		// Token: 0x04000B98 RID: 2968
		public ulong m_ManifestId;
	}
}
