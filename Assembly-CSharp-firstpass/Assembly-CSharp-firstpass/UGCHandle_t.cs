using System;

namespace Steamworks
{
	// Token: 0x020001DB RID: 475
	[Serializable]
	public struct UGCHandle_t : IEquatable<UGCHandle_t>, IComparable<UGCHandle_t>
	{
		// Token: 0x06000B4A RID: 2890 RVA: 0x0000FF57 File Offset: 0x0000E157
		public UGCHandle_t(ulong value)
		{
			this.m_UGCHandle = value;
		}

		// Token: 0x06000B4B RID: 2891 RVA: 0x0000FF60 File Offset: 0x0000E160
		public override string ToString()
		{
			return this.m_UGCHandle.ToString();
		}

		// Token: 0x06000B4C RID: 2892 RVA: 0x0000FF6D File Offset: 0x0000E16D
		public override bool Equals(object other)
		{
			return other is UGCHandle_t && this == (UGCHandle_t)other;
		}

		// Token: 0x06000B4D RID: 2893 RVA: 0x0000FF8A File Offset: 0x0000E18A
		public override int GetHashCode()
		{
			return this.m_UGCHandle.GetHashCode();
		}

		// Token: 0x06000B4E RID: 2894 RVA: 0x0000FF97 File Offset: 0x0000E197
		public static bool operator ==(UGCHandle_t x, UGCHandle_t y)
		{
			return x.m_UGCHandle == y.m_UGCHandle;
		}

		// Token: 0x06000B4F RID: 2895 RVA: 0x0000FFA7 File Offset: 0x0000E1A7
		public static bool operator !=(UGCHandle_t x, UGCHandle_t y)
		{
			return !(x == y);
		}

		// Token: 0x06000B50 RID: 2896 RVA: 0x0000FFB3 File Offset: 0x0000E1B3
		public static explicit operator UGCHandle_t(ulong value)
		{
			return new UGCHandle_t(value);
		}

		// Token: 0x06000B51 RID: 2897 RVA: 0x0000FFBB File Offset: 0x0000E1BB
		public static explicit operator ulong(UGCHandle_t that)
		{
			return that.m_UGCHandle;
		}

		// Token: 0x06000B52 RID: 2898 RVA: 0x0000FF97 File Offset: 0x0000E197
		public bool Equals(UGCHandle_t other)
		{
			return this.m_UGCHandle == other.m_UGCHandle;
		}

		// Token: 0x06000B53 RID: 2899 RVA: 0x0000FFC3 File Offset: 0x0000E1C3
		public int CompareTo(UGCHandle_t other)
		{
			return this.m_UGCHandle.CompareTo(other.m_UGCHandle);
		}

		// Token: 0x04000B8E RID: 2958
		public static readonly UGCHandle_t Invalid = new UGCHandle_t(ulong.MaxValue);

		// Token: 0x04000B8F RID: 2959
		public ulong m_UGCHandle;
	}
}
