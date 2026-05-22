using System;

namespace Steamworks
{
	// Token: 0x020001DC RID: 476
	[Serializable]
	public struct ScreenshotHandle : IEquatable<ScreenshotHandle>, IComparable<ScreenshotHandle>
	{
		// Token: 0x06000B55 RID: 2901 RVA: 0x0000FFE4 File Offset: 0x0000E1E4
		public ScreenshotHandle(uint value)
		{
			this.m_ScreenshotHandle = value;
		}

		// Token: 0x06000B56 RID: 2902 RVA: 0x0000FFED File Offset: 0x0000E1ED
		public override string ToString()
		{
			return this.m_ScreenshotHandle.ToString();
		}

		// Token: 0x06000B57 RID: 2903 RVA: 0x0000FFFA File Offset: 0x0000E1FA
		public override bool Equals(object other)
		{
			return other is ScreenshotHandle && this == (ScreenshotHandle)other;
		}

		// Token: 0x06000B58 RID: 2904 RVA: 0x00010017 File Offset: 0x0000E217
		public override int GetHashCode()
		{
			return this.m_ScreenshotHandle.GetHashCode();
		}

		// Token: 0x06000B59 RID: 2905 RVA: 0x00010024 File Offset: 0x0000E224
		public static bool operator ==(ScreenshotHandle x, ScreenshotHandle y)
		{
			return x.m_ScreenshotHandle == y.m_ScreenshotHandle;
		}

		// Token: 0x06000B5A RID: 2906 RVA: 0x00010034 File Offset: 0x0000E234
		public static bool operator !=(ScreenshotHandle x, ScreenshotHandle y)
		{
			return !(x == y);
		}

		// Token: 0x06000B5B RID: 2907 RVA: 0x00010040 File Offset: 0x0000E240
		public static explicit operator ScreenshotHandle(uint value)
		{
			return new ScreenshotHandle(value);
		}

		// Token: 0x06000B5C RID: 2908 RVA: 0x00010048 File Offset: 0x0000E248
		public static explicit operator uint(ScreenshotHandle that)
		{
			return that.m_ScreenshotHandle;
		}

		// Token: 0x06000B5D RID: 2909 RVA: 0x00010024 File Offset: 0x0000E224
		public bool Equals(ScreenshotHandle other)
		{
			return this.m_ScreenshotHandle == other.m_ScreenshotHandle;
		}

		// Token: 0x06000B5E RID: 2910 RVA: 0x00010050 File Offset: 0x0000E250
		public int CompareTo(ScreenshotHandle other)
		{
			return this.m_ScreenshotHandle.CompareTo(other.m_ScreenshotHandle);
		}

		// Token: 0x04000B90 RID: 2960
		public static readonly ScreenshotHandle Invalid = new ScreenshotHandle(0U);

		// Token: 0x04000B91 RID: 2961
		public uint m_ScreenshotHandle;
	}
}
