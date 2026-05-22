using System;

namespace Steamworks
{
	// Token: 0x020001BC RID: 444
	[Serializable]
	public struct HTTPRequestHandle : IEquatable<HTTPRequestHandle>, IComparable<HTTPRequestHandle>
	{
		// Token: 0x06000A3E RID: 2622 RVA: 0x0000F1B5 File Offset: 0x0000D3B5
		public HTTPRequestHandle(uint value)
		{
			this.m_HTTPRequestHandle = value;
		}

		// Token: 0x06000A3F RID: 2623 RVA: 0x0000F1BE File Offset: 0x0000D3BE
		public override string ToString()
		{
			return this.m_HTTPRequestHandle.ToString();
		}

		// Token: 0x06000A40 RID: 2624 RVA: 0x0000F1CB File Offset: 0x0000D3CB
		public override bool Equals(object other)
		{
			return other is HTTPRequestHandle && this == (HTTPRequestHandle)other;
		}

		// Token: 0x06000A41 RID: 2625 RVA: 0x0000F1E8 File Offset: 0x0000D3E8
		public override int GetHashCode()
		{
			return this.m_HTTPRequestHandle.GetHashCode();
		}

		// Token: 0x06000A42 RID: 2626 RVA: 0x0000F1F5 File Offset: 0x0000D3F5
		public static bool operator ==(HTTPRequestHandle x, HTTPRequestHandle y)
		{
			return x.m_HTTPRequestHandle == y.m_HTTPRequestHandle;
		}

		// Token: 0x06000A43 RID: 2627 RVA: 0x0000F205 File Offset: 0x0000D405
		public static bool operator !=(HTTPRequestHandle x, HTTPRequestHandle y)
		{
			return !(x == y);
		}

		// Token: 0x06000A44 RID: 2628 RVA: 0x0000F211 File Offset: 0x0000D411
		public static explicit operator HTTPRequestHandle(uint value)
		{
			return new HTTPRequestHandle(value);
		}

		// Token: 0x06000A45 RID: 2629 RVA: 0x0000F219 File Offset: 0x0000D419
		public static explicit operator uint(HTTPRequestHandle that)
		{
			return that.m_HTTPRequestHandle;
		}

		// Token: 0x06000A46 RID: 2630 RVA: 0x0000F1F5 File Offset: 0x0000D3F5
		public bool Equals(HTTPRequestHandle other)
		{
			return this.m_HTTPRequestHandle == other.m_HTTPRequestHandle;
		}

		// Token: 0x06000A47 RID: 2631 RVA: 0x0000F221 File Offset: 0x0000D421
		public int CompareTo(HTTPRequestHandle other)
		{
			return this.m_HTTPRequestHandle.CompareTo(other.m_HTTPRequestHandle);
		}

		// Token: 0x04000B4E RID: 2894
		public static readonly HTTPRequestHandle Invalid = new HTTPRequestHandle(0U);

		// Token: 0x04000B4F RID: 2895
		public uint m_HTTPRequestHandle;
	}
}
