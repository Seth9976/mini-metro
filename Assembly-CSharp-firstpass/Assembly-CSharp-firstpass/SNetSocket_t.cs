using System;

namespace Steamworks
{
	// Token: 0x020001C8 RID: 456
	[Serializable]
	public struct SNetSocket_t : IEquatable<SNetSocket_t>, IComparable<SNetSocket_t>
	{
		// Token: 0x06000ABB RID: 2747 RVA: 0x0000F7ED File Offset: 0x0000D9ED
		public SNetSocket_t(uint value)
		{
			this.m_SNetSocket = value;
		}

		// Token: 0x06000ABC RID: 2748 RVA: 0x0000F7F6 File Offset: 0x0000D9F6
		public override string ToString()
		{
			return this.m_SNetSocket.ToString();
		}

		// Token: 0x06000ABD RID: 2749 RVA: 0x0000F803 File Offset: 0x0000DA03
		public override bool Equals(object other)
		{
			return other is SNetSocket_t && this == (SNetSocket_t)other;
		}

		// Token: 0x06000ABE RID: 2750 RVA: 0x0000F820 File Offset: 0x0000DA20
		public override int GetHashCode()
		{
			return this.m_SNetSocket.GetHashCode();
		}

		// Token: 0x06000ABF RID: 2751 RVA: 0x0000F82D File Offset: 0x0000DA2D
		public static bool operator ==(SNetSocket_t x, SNetSocket_t y)
		{
			return x.m_SNetSocket == y.m_SNetSocket;
		}

		// Token: 0x06000AC0 RID: 2752 RVA: 0x0000F83D File Offset: 0x0000DA3D
		public static bool operator !=(SNetSocket_t x, SNetSocket_t y)
		{
			return !(x == y);
		}

		// Token: 0x06000AC1 RID: 2753 RVA: 0x0000F849 File Offset: 0x0000DA49
		public static explicit operator SNetSocket_t(uint value)
		{
			return new SNetSocket_t(value);
		}

		// Token: 0x06000AC2 RID: 2754 RVA: 0x0000F851 File Offset: 0x0000DA51
		public static explicit operator uint(SNetSocket_t that)
		{
			return that.m_SNetSocket;
		}

		// Token: 0x06000AC3 RID: 2755 RVA: 0x0000F82D File Offset: 0x0000DA2D
		public bool Equals(SNetSocket_t other)
		{
			return this.m_SNetSocket == other.m_SNetSocket;
		}

		// Token: 0x06000AC4 RID: 2756 RVA: 0x0000F859 File Offset: 0x0000DA59
		public int CompareTo(SNetSocket_t other)
		{
			return this.m_SNetSocket.CompareTo(other.m_SNetSocket);
		}

		// Token: 0x04000B60 RID: 2912
		public uint m_SNetSocket;
	}
}
