using System;

namespace Steamworks
{
	// Token: 0x020001AF RID: 431
	[Serializable]
	public struct HAuthTicket : IEquatable<HAuthTicket>, IComparable<HAuthTicket>
	{
		// Token: 0x060009E8 RID: 2536 RVA: 0x0000ED70 File Offset: 0x0000CF70
		public HAuthTicket(uint value)
		{
			this.m_HAuthTicket = value;
		}

		// Token: 0x060009E9 RID: 2537 RVA: 0x0000ED79 File Offset: 0x0000CF79
		public override string ToString()
		{
			return this.m_HAuthTicket.ToString();
		}

		// Token: 0x060009EA RID: 2538 RVA: 0x0000ED86 File Offset: 0x0000CF86
		public override bool Equals(object other)
		{
			return other is HAuthTicket && this == (HAuthTicket)other;
		}

		// Token: 0x060009EB RID: 2539 RVA: 0x0000EDA3 File Offset: 0x0000CFA3
		public override int GetHashCode()
		{
			return this.m_HAuthTicket.GetHashCode();
		}

		// Token: 0x060009EC RID: 2540 RVA: 0x0000EDB0 File Offset: 0x0000CFB0
		public static bool operator ==(HAuthTicket x, HAuthTicket y)
		{
			return x.m_HAuthTicket == y.m_HAuthTicket;
		}

		// Token: 0x060009ED RID: 2541 RVA: 0x0000EDC0 File Offset: 0x0000CFC0
		public static bool operator !=(HAuthTicket x, HAuthTicket y)
		{
			return !(x == y);
		}

		// Token: 0x060009EE RID: 2542 RVA: 0x0000EDCC File Offset: 0x0000CFCC
		public static explicit operator HAuthTicket(uint value)
		{
			return new HAuthTicket(value);
		}

		// Token: 0x060009EF RID: 2543 RVA: 0x0000EDD4 File Offset: 0x0000CFD4
		public static explicit operator uint(HAuthTicket that)
		{
			return that.m_HAuthTicket;
		}

		// Token: 0x060009F0 RID: 2544 RVA: 0x0000EDB0 File Offset: 0x0000CFB0
		public bool Equals(HAuthTicket other)
		{
			return this.m_HAuthTicket == other.m_HAuthTicket;
		}

		// Token: 0x060009F1 RID: 2545 RVA: 0x0000EDDC File Offset: 0x0000CFDC
		public int CompareTo(HAuthTicket other)
		{
			return this.m_HAuthTicket.CompareTo(other.m_HAuthTicket);
		}

		// Token: 0x04000B2C RID: 2860
		public static readonly HAuthTicket Invalid = new HAuthTicket(0U);

		// Token: 0x04000B2D RID: 2861
		public uint m_HAuthTicket;
	}
}
