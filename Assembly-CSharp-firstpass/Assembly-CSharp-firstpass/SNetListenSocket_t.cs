using System;

namespace Steamworks
{
	// Token: 0x020001C7 RID: 455
	[Serializable]
	public struct SNetListenSocket_t : IEquatable<SNetListenSocket_t>, IComparable<SNetListenSocket_t>
	{
		// Token: 0x06000AB1 RID: 2737 RVA: 0x0000F76E File Offset: 0x0000D96E
		public SNetListenSocket_t(uint value)
		{
			this.m_SNetListenSocket = value;
		}

		// Token: 0x06000AB2 RID: 2738 RVA: 0x0000F777 File Offset: 0x0000D977
		public override string ToString()
		{
			return this.m_SNetListenSocket.ToString();
		}

		// Token: 0x06000AB3 RID: 2739 RVA: 0x0000F784 File Offset: 0x0000D984
		public override bool Equals(object other)
		{
			return other is SNetListenSocket_t && this == (SNetListenSocket_t)other;
		}

		// Token: 0x06000AB4 RID: 2740 RVA: 0x0000F7A1 File Offset: 0x0000D9A1
		public override int GetHashCode()
		{
			return this.m_SNetListenSocket.GetHashCode();
		}

		// Token: 0x06000AB5 RID: 2741 RVA: 0x0000F7AE File Offset: 0x0000D9AE
		public static bool operator ==(SNetListenSocket_t x, SNetListenSocket_t y)
		{
			return x.m_SNetListenSocket == y.m_SNetListenSocket;
		}

		// Token: 0x06000AB6 RID: 2742 RVA: 0x0000F7BE File Offset: 0x0000D9BE
		public static bool operator !=(SNetListenSocket_t x, SNetListenSocket_t y)
		{
			return !(x == y);
		}

		// Token: 0x06000AB7 RID: 2743 RVA: 0x0000F7CA File Offset: 0x0000D9CA
		public static explicit operator SNetListenSocket_t(uint value)
		{
			return new SNetListenSocket_t(value);
		}

		// Token: 0x06000AB8 RID: 2744 RVA: 0x0000F7D2 File Offset: 0x0000D9D2
		public static explicit operator uint(SNetListenSocket_t that)
		{
			return that.m_SNetListenSocket;
		}

		// Token: 0x06000AB9 RID: 2745 RVA: 0x0000F7AE File Offset: 0x0000D9AE
		public bool Equals(SNetListenSocket_t other)
		{
			return this.m_SNetListenSocket == other.m_SNetListenSocket;
		}

		// Token: 0x06000ABA RID: 2746 RVA: 0x0000F7DA File Offset: 0x0000D9DA
		public int CompareTo(SNetListenSocket_t other)
		{
			return this.m_SNetListenSocket.CompareTo(other.m_SNetListenSocket);
		}

		// Token: 0x04000B5F RID: 2911
		public uint m_SNetListenSocket;
	}
}
