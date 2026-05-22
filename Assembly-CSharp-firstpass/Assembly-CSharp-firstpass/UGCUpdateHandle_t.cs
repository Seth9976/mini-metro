using System;

namespace Steamworks
{
	// Token: 0x020001E7 RID: 487
	[Serializable]
	public struct UGCUpdateHandle_t : IEquatable<UGCUpdateHandle_t>, IComparable<UGCUpdateHandle_t>
	{
		// Token: 0x06000BC6 RID: 3014 RVA: 0x00010727 File Offset: 0x0000E927
		public UGCUpdateHandle_t(ulong value)
		{
			this.m_UGCUpdateHandle = value;
		}

		// Token: 0x06000BC7 RID: 3015 RVA: 0x00010730 File Offset: 0x0000E930
		public override string ToString()
		{
			return this.m_UGCUpdateHandle.ToString();
		}

		// Token: 0x06000BC8 RID: 3016 RVA: 0x0001073D File Offset: 0x0000E93D
		public override bool Equals(object other)
		{
			return other is UGCUpdateHandle_t && this == (UGCUpdateHandle_t)other;
		}

		// Token: 0x06000BC9 RID: 3017 RVA: 0x0001075A File Offset: 0x0000E95A
		public override int GetHashCode()
		{
			return this.m_UGCUpdateHandle.GetHashCode();
		}

		// Token: 0x06000BCA RID: 3018 RVA: 0x00010767 File Offset: 0x0000E967
		public static bool operator ==(UGCUpdateHandle_t x, UGCUpdateHandle_t y)
		{
			return x.m_UGCUpdateHandle == y.m_UGCUpdateHandle;
		}

		// Token: 0x06000BCB RID: 3019 RVA: 0x00010777 File Offset: 0x0000E977
		public static bool operator !=(UGCUpdateHandle_t x, UGCUpdateHandle_t y)
		{
			return !(x == y);
		}

		// Token: 0x06000BCC RID: 3020 RVA: 0x00010783 File Offset: 0x0000E983
		public static explicit operator UGCUpdateHandle_t(ulong value)
		{
			return new UGCUpdateHandle_t(value);
		}

		// Token: 0x06000BCD RID: 3021 RVA: 0x0001078B File Offset: 0x0000E98B
		public static explicit operator ulong(UGCUpdateHandle_t that)
		{
			return that.m_UGCUpdateHandle;
		}

		// Token: 0x06000BCE RID: 3022 RVA: 0x00010767 File Offset: 0x0000E967
		public bool Equals(UGCUpdateHandle_t other)
		{
			return this.m_UGCUpdateHandle == other.m_UGCUpdateHandle;
		}

		// Token: 0x06000BCF RID: 3023 RVA: 0x00010793 File Offset: 0x0000E993
		public int CompareTo(UGCUpdateHandle_t other)
		{
			return this.m_UGCUpdateHandle.CompareTo(other.m_UGCUpdateHandle);
		}

		// Token: 0x04000BA5 RID: 2981
		public static readonly UGCUpdateHandle_t Invalid = new UGCUpdateHandle_t(ulong.MaxValue);

		// Token: 0x04000BA6 RID: 2982
		public ulong m_UGCUpdateHandle;
	}
}
