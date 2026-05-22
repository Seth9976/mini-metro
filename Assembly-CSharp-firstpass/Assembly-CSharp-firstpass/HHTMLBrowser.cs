using System;

namespace Steamworks
{
	// Token: 0x020001BA RID: 442
	[Serializable]
	public struct HHTMLBrowser : IEquatable<HHTMLBrowser>, IComparable<HHTMLBrowser>
	{
		// Token: 0x06000A28 RID: 2600 RVA: 0x0000F09D File Offset: 0x0000D29D
		public HHTMLBrowser(uint value)
		{
			this.m_HHTMLBrowser = value;
		}

		// Token: 0x06000A29 RID: 2601 RVA: 0x0000F0A6 File Offset: 0x0000D2A6
		public override string ToString()
		{
			return this.m_HHTMLBrowser.ToString();
		}

		// Token: 0x06000A2A RID: 2602 RVA: 0x0000F0B3 File Offset: 0x0000D2B3
		public override bool Equals(object other)
		{
			return other is HHTMLBrowser && this == (HHTMLBrowser)other;
		}

		// Token: 0x06000A2B RID: 2603 RVA: 0x0000F0D0 File Offset: 0x0000D2D0
		public override int GetHashCode()
		{
			return this.m_HHTMLBrowser.GetHashCode();
		}

		// Token: 0x06000A2C RID: 2604 RVA: 0x0000F0DD File Offset: 0x0000D2DD
		public static bool operator ==(HHTMLBrowser x, HHTMLBrowser y)
		{
			return x.m_HHTMLBrowser == y.m_HHTMLBrowser;
		}

		// Token: 0x06000A2D RID: 2605 RVA: 0x0000F0ED File Offset: 0x0000D2ED
		public static bool operator !=(HHTMLBrowser x, HHTMLBrowser y)
		{
			return !(x == y);
		}

		// Token: 0x06000A2E RID: 2606 RVA: 0x0000F0F9 File Offset: 0x0000D2F9
		public static explicit operator HHTMLBrowser(uint value)
		{
			return new HHTMLBrowser(value);
		}

		// Token: 0x06000A2F RID: 2607 RVA: 0x0000F101 File Offset: 0x0000D301
		public static explicit operator uint(HHTMLBrowser that)
		{
			return that.m_HHTMLBrowser;
		}

		// Token: 0x06000A30 RID: 2608 RVA: 0x0000F0DD File Offset: 0x0000D2DD
		public bool Equals(HHTMLBrowser other)
		{
			return this.m_HHTMLBrowser == other.m_HHTMLBrowser;
		}

		// Token: 0x06000A31 RID: 2609 RVA: 0x0000F109 File Offset: 0x0000D309
		public int CompareTo(HHTMLBrowser other)
		{
			return this.m_HHTMLBrowser.CompareTo(other.m_HHTMLBrowser);
		}

		// Token: 0x04000B4A RID: 2890
		public static readonly HHTMLBrowser Invalid = new HHTMLBrowser(0U);

		// Token: 0x04000B4B RID: 2891
		public uint m_HHTMLBrowser;
	}
}
