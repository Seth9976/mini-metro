using System;

namespace Steamworks
{
	// Token: 0x020001E6 RID: 486
	[Serializable]
	public struct UGCQueryHandle_t : IEquatable<UGCQueryHandle_t>, IComparable<UGCQueryHandle_t>
	{
		// Token: 0x06000BBB RID: 3003 RVA: 0x0001069A File Offset: 0x0000E89A
		public UGCQueryHandle_t(ulong value)
		{
			this.m_UGCQueryHandle = value;
		}

		// Token: 0x06000BBC RID: 3004 RVA: 0x000106A3 File Offset: 0x0000E8A3
		public override string ToString()
		{
			return this.m_UGCQueryHandle.ToString();
		}

		// Token: 0x06000BBD RID: 3005 RVA: 0x000106B0 File Offset: 0x0000E8B0
		public override bool Equals(object other)
		{
			return other is UGCQueryHandle_t && this == (UGCQueryHandle_t)other;
		}

		// Token: 0x06000BBE RID: 3006 RVA: 0x000106CD File Offset: 0x0000E8CD
		public override int GetHashCode()
		{
			return this.m_UGCQueryHandle.GetHashCode();
		}

		// Token: 0x06000BBF RID: 3007 RVA: 0x000106DA File Offset: 0x0000E8DA
		public static bool operator ==(UGCQueryHandle_t x, UGCQueryHandle_t y)
		{
			return x.m_UGCQueryHandle == y.m_UGCQueryHandle;
		}

		// Token: 0x06000BC0 RID: 3008 RVA: 0x000106EA File Offset: 0x0000E8EA
		public static bool operator !=(UGCQueryHandle_t x, UGCQueryHandle_t y)
		{
			return !(x == y);
		}

		// Token: 0x06000BC1 RID: 3009 RVA: 0x000106F6 File Offset: 0x0000E8F6
		public static explicit operator UGCQueryHandle_t(ulong value)
		{
			return new UGCQueryHandle_t(value);
		}

		// Token: 0x06000BC2 RID: 3010 RVA: 0x000106FE File Offset: 0x0000E8FE
		public static explicit operator ulong(UGCQueryHandle_t that)
		{
			return that.m_UGCQueryHandle;
		}

		// Token: 0x06000BC3 RID: 3011 RVA: 0x000106DA File Offset: 0x0000E8DA
		public bool Equals(UGCQueryHandle_t other)
		{
			return this.m_UGCQueryHandle == other.m_UGCQueryHandle;
		}

		// Token: 0x06000BC4 RID: 3012 RVA: 0x00010706 File Offset: 0x0000E906
		public int CompareTo(UGCQueryHandle_t other)
		{
			return this.m_UGCQueryHandle.CompareTo(other.m_UGCQueryHandle);
		}

		// Token: 0x04000BA3 RID: 2979
		public static readonly UGCQueryHandle_t Invalid = new UGCQueryHandle_t(ulong.MaxValue);

		// Token: 0x04000BA4 RID: 2980
		public ulong m_UGCQueryHandle;
	}
}
