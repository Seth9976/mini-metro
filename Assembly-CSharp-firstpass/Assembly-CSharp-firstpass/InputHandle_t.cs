using System;

namespace Steamworks
{
	// Token: 0x020001C0 RID: 448
	[Serializable]
	public struct InputHandle_t : IEquatable<InputHandle_t>, IComparable<InputHandle_t>
	{
		// Token: 0x06000A67 RID: 2663 RVA: 0x0000F3BE File Offset: 0x0000D5BE
		public InputHandle_t(ulong value)
		{
			this.m_InputHandle = value;
		}

		// Token: 0x06000A68 RID: 2664 RVA: 0x0000F3C7 File Offset: 0x0000D5C7
		public override string ToString()
		{
			return this.m_InputHandle.ToString();
		}

		// Token: 0x06000A69 RID: 2665 RVA: 0x0000F3D4 File Offset: 0x0000D5D4
		public override bool Equals(object other)
		{
			return other is InputHandle_t && this == (InputHandle_t)other;
		}

		// Token: 0x06000A6A RID: 2666 RVA: 0x0000F3F1 File Offset: 0x0000D5F1
		public override int GetHashCode()
		{
			return this.m_InputHandle.GetHashCode();
		}

		// Token: 0x06000A6B RID: 2667 RVA: 0x0000F3FE File Offset: 0x0000D5FE
		public static bool operator ==(InputHandle_t x, InputHandle_t y)
		{
			return x.m_InputHandle == y.m_InputHandle;
		}

		// Token: 0x06000A6C RID: 2668 RVA: 0x0000F40E File Offset: 0x0000D60E
		public static bool operator !=(InputHandle_t x, InputHandle_t y)
		{
			return !(x == y);
		}

		// Token: 0x06000A6D RID: 2669 RVA: 0x0000F41A File Offset: 0x0000D61A
		public static explicit operator InputHandle_t(ulong value)
		{
			return new InputHandle_t(value);
		}

		// Token: 0x06000A6E RID: 2670 RVA: 0x0000F422 File Offset: 0x0000D622
		public static explicit operator ulong(InputHandle_t that)
		{
			return that.m_InputHandle;
		}

		// Token: 0x06000A6F RID: 2671 RVA: 0x0000F3FE File Offset: 0x0000D5FE
		public bool Equals(InputHandle_t other)
		{
			return this.m_InputHandle == other.m_InputHandle;
		}

		// Token: 0x06000A70 RID: 2672 RVA: 0x0000F42A File Offset: 0x0000D62A
		public int CompareTo(InputHandle_t other)
		{
			return this.m_InputHandle.CompareTo(other.m_InputHandle);
		}

		// Token: 0x04000B53 RID: 2899
		public ulong m_InputHandle;
	}
}
