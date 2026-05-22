using System;

namespace Steamworks
{
	// Token: 0x020001DA RID: 474
	[Serializable]
	public struct UGCFileWriteStreamHandle_t : IEquatable<UGCFileWriteStreamHandle_t>, IComparable<UGCFileWriteStreamHandle_t>
	{
		// Token: 0x06000B3F RID: 2879 RVA: 0x0000FECA File Offset: 0x0000E0CA
		public UGCFileWriteStreamHandle_t(ulong value)
		{
			this.m_UGCFileWriteStreamHandle = value;
		}

		// Token: 0x06000B40 RID: 2880 RVA: 0x0000FED3 File Offset: 0x0000E0D3
		public override string ToString()
		{
			return this.m_UGCFileWriteStreamHandle.ToString();
		}

		// Token: 0x06000B41 RID: 2881 RVA: 0x0000FEE0 File Offset: 0x0000E0E0
		public override bool Equals(object other)
		{
			return other is UGCFileWriteStreamHandle_t && this == (UGCFileWriteStreamHandle_t)other;
		}

		// Token: 0x06000B42 RID: 2882 RVA: 0x0000FEFD File Offset: 0x0000E0FD
		public override int GetHashCode()
		{
			return this.m_UGCFileWriteStreamHandle.GetHashCode();
		}

		// Token: 0x06000B43 RID: 2883 RVA: 0x0000FF0A File Offset: 0x0000E10A
		public static bool operator ==(UGCFileWriteStreamHandle_t x, UGCFileWriteStreamHandle_t y)
		{
			return x.m_UGCFileWriteStreamHandle == y.m_UGCFileWriteStreamHandle;
		}

		// Token: 0x06000B44 RID: 2884 RVA: 0x0000FF1A File Offset: 0x0000E11A
		public static bool operator !=(UGCFileWriteStreamHandle_t x, UGCFileWriteStreamHandle_t y)
		{
			return !(x == y);
		}

		// Token: 0x06000B45 RID: 2885 RVA: 0x0000FF26 File Offset: 0x0000E126
		public static explicit operator UGCFileWriteStreamHandle_t(ulong value)
		{
			return new UGCFileWriteStreamHandle_t(value);
		}

		// Token: 0x06000B46 RID: 2886 RVA: 0x0000FF2E File Offset: 0x0000E12E
		public static explicit operator ulong(UGCFileWriteStreamHandle_t that)
		{
			return that.m_UGCFileWriteStreamHandle;
		}

		// Token: 0x06000B47 RID: 2887 RVA: 0x0000FF0A File Offset: 0x0000E10A
		public bool Equals(UGCFileWriteStreamHandle_t other)
		{
			return this.m_UGCFileWriteStreamHandle == other.m_UGCFileWriteStreamHandle;
		}

		// Token: 0x06000B48 RID: 2888 RVA: 0x0000FF36 File Offset: 0x0000E136
		public int CompareTo(UGCFileWriteStreamHandle_t other)
		{
			return this.m_UGCFileWriteStreamHandle.CompareTo(other.m_UGCFileWriteStreamHandle);
		}

		// Token: 0x04000B8C RID: 2956
		public static readonly UGCFileWriteStreamHandle_t Invalid = new UGCFileWriteStreamHandle_t(ulong.MaxValue);

		// Token: 0x04000B8D RID: 2957
		public ulong m_UGCFileWriteStreamHandle;
	}
}
