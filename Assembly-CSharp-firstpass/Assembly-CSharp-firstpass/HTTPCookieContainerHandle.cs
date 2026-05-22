using System;

namespace Steamworks
{
	// Token: 0x020001BB RID: 443
	[Serializable]
	public struct HTTPCookieContainerHandle : IEquatable<HTTPCookieContainerHandle>, IComparable<HTTPCookieContainerHandle>
	{
		// Token: 0x06000A33 RID: 2611 RVA: 0x0000F129 File Offset: 0x0000D329
		public HTTPCookieContainerHandle(uint value)
		{
			this.m_HTTPCookieContainerHandle = value;
		}

		// Token: 0x06000A34 RID: 2612 RVA: 0x0000F132 File Offset: 0x0000D332
		public override string ToString()
		{
			return this.m_HTTPCookieContainerHandle.ToString();
		}

		// Token: 0x06000A35 RID: 2613 RVA: 0x0000F13F File Offset: 0x0000D33F
		public override bool Equals(object other)
		{
			return other is HTTPCookieContainerHandle && this == (HTTPCookieContainerHandle)other;
		}

		// Token: 0x06000A36 RID: 2614 RVA: 0x0000F15C File Offset: 0x0000D35C
		public override int GetHashCode()
		{
			return this.m_HTTPCookieContainerHandle.GetHashCode();
		}

		// Token: 0x06000A37 RID: 2615 RVA: 0x0000F169 File Offset: 0x0000D369
		public static bool operator ==(HTTPCookieContainerHandle x, HTTPCookieContainerHandle y)
		{
			return x.m_HTTPCookieContainerHandle == y.m_HTTPCookieContainerHandle;
		}

		// Token: 0x06000A38 RID: 2616 RVA: 0x0000F179 File Offset: 0x0000D379
		public static bool operator !=(HTTPCookieContainerHandle x, HTTPCookieContainerHandle y)
		{
			return !(x == y);
		}

		// Token: 0x06000A39 RID: 2617 RVA: 0x0000F185 File Offset: 0x0000D385
		public static explicit operator HTTPCookieContainerHandle(uint value)
		{
			return new HTTPCookieContainerHandle(value);
		}

		// Token: 0x06000A3A RID: 2618 RVA: 0x0000F18D File Offset: 0x0000D38D
		public static explicit operator uint(HTTPCookieContainerHandle that)
		{
			return that.m_HTTPCookieContainerHandle;
		}

		// Token: 0x06000A3B RID: 2619 RVA: 0x0000F169 File Offset: 0x0000D369
		public bool Equals(HTTPCookieContainerHandle other)
		{
			return this.m_HTTPCookieContainerHandle == other.m_HTTPCookieContainerHandle;
		}

		// Token: 0x06000A3C RID: 2620 RVA: 0x0000F195 File Offset: 0x0000D395
		public int CompareTo(HTTPCookieContainerHandle other)
		{
			return this.m_HTTPCookieContainerHandle.CompareTo(other.m_HTTPCookieContainerHandle);
		}

		// Token: 0x04000B4C RID: 2892
		public static readonly HTTPCookieContainerHandle Invalid = new HTTPCookieContainerHandle(0U);

		// Token: 0x04000B4D RID: 2893
		public uint m_HTTPCookieContainerHandle;
	}
}
