using System;

namespace Steamworks
{
	// Token: 0x020001B3 RID: 435
	[Serializable]
	public struct ControllerHandle_t : IEquatable<ControllerHandle_t>, IComparable<ControllerHandle_t>
	{
		// Token: 0x06000A11 RID: 2577 RVA: 0x0000EF79 File Offset: 0x0000D179
		public ControllerHandle_t(ulong value)
		{
			this.m_ControllerHandle = value;
		}

		// Token: 0x06000A12 RID: 2578 RVA: 0x0000EF82 File Offset: 0x0000D182
		public override string ToString()
		{
			return this.m_ControllerHandle.ToString();
		}

		// Token: 0x06000A13 RID: 2579 RVA: 0x0000EF8F File Offset: 0x0000D18F
		public override bool Equals(object other)
		{
			return other is ControllerHandle_t && this == (ControllerHandle_t)other;
		}

		// Token: 0x06000A14 RID: 2580 RVA: 0x0000EFAC File Offset: 0x0000D1AC
		public override int GetHashCode()
		{
			return this.m_ControllerHandle.GetHashCode();
		}

		// Token: 0x06000A15 RID: 2581 RVA: 0x0000EFB9 File Offset: 0x0000D1B9
		public static bool operator ==(ControllerHandle_t x, ControllerHandle_t y)
		{
			return x.m_ControllerHandle == y.m_ControllerHandle;
		}

		// Token: 0x06000A16 RID: 2582 RVA: 0x0000EFC9 File Offset: 0x0000D1C9
		public static bool operator !=(ControllerHandle_t x, ControllerHandle_t y)
		{
			return !(x == y);
		}

		// Token: 0x06000A17 RID: 2583 RVA: 0x0000EFD5 File Offset: 0x0000D1D5
		public static explicit operator ControllerHandle_t(ulong value)
		{
			return new ControllerHandle_t(value);
		}

		// Token: 0x06000A18 RID: 2584 RVA: 0x0000EFDD File Offset: 0x0000D1DD
		public static explicit operator ulong(ControllerHandle_t that)
		{
			return that.m_ControllerHandle;
		}

		// Token: 0x06000A19 RID: 2585 RVA: 0x0000EFB9 File Offset: 0x0000D1B9
		public bool Equals(ControllerHandle_t other)
		{
			return this.m_ControllerHandle == other.m_ControllerHandle;
		}

		// Token: 0x06000A1A RID: 2586 RVA: 0x0000EFE5 File Offset: 0x0000D1E5
		public int CompareTo(ControllerHandle_t other)
		{
			return this.m_ControllerHandle.CompareTo(other.m_ControllerHandle);
		}

		// Token: 0x04000B31 RID: 2865
		public ulong m_ControllerHandle;
	}
}
