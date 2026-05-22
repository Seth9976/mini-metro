using System;

namespace Steamworks
{
	// Token: 0x020001B2 RID: 434
	[Serializable]
	public struct ControllerDigitalActionHandle_t : IEquatable<ControllerDigitalActionHandle_t>, IComparable<ControllerDigitalActionHandle_t>
	{
		// Token: 0x06000A07 RID: 2567 RVA: 0x0000EEFA File Offset: 0x0000D0FA
		public ControllerDigitalActionHandle_t(ulong value)
		{
			this.m_ControllerDigitalActionHandle = value;
		}

		// Token: 0x06000A08 RID: 2568 RVA: 0x0000EF03 File Offset: 0x0000D103
		public override string ToString()
		{
			return this.m_ControllerDigitalActionHandle.ToString();
		}

		// Token: 0x06000A09 RID: 2569 RVA: 0x0000EF10 File Offset: 0x0000D110
		public override bool Equals(object other)
		{
			return other is ControllerDigitalActionHandle_t && this == (ControllerDigitalActionHandle_t)other;
		}

		// Token: 0x06000A0A RID: 2570 RVA: 0x0000EF2D File Offset: 0x0000D12D
		public override int GetHashCode()
		{
			return this.m_ControllerDigitalActionHandle.GetHashCode();
		}

		// Token: 0x06000A0B RID: 2571 RVA: 0x0000EF3A File Offset: 0x0000D13A
		public static bool operator ==(ControllerDigitalActionHandle_t x, ControllerDigitalActionHandle_t y)
		{
			return x.m_ControllerDigitalActionHandle == y.m_ControllerDigitalActionHandle;
		}

		// Token: 0x06000A0C RID: 2572 RVA: 0x0000EF4A File Offset: 0x0000D14A
		public static bool operator !=(ControllerDigitalActionHandle_t x, ControllerDigitalActionHandle_t y)
		{
			return !(x == y);
		}

		// Token: 0x06000A0D RID: 2573 RVA: 0x0000EF56 File Offset: 0x0000D156
		public static explicit operator ControllerDigitalActionHandle_t(ulong value)
		{
			return new ControllerDigitalActionHandle_t(value);
		}

		// Token: 0x06000A0E RID: 2574 RVA: 0x0000EF5E File Offset: 0x0000D15E
		public static explicit operator ulong(ControllerDigitalActionHandle_t that)
		{
			return that.m_ControllerDigitalActionHandle;
		}

		// Token: 0x06000A0F RID: 2575 RVA: 0x0000EF3A File Offset: 0x0000D13A
		public bool Equals(ControllerDigitalActionHandle_t other)
		{
			return this.m_ControllerDigitalActionHandle == other.m_ControllerDigitalActionHandle;
		}

		// Token: 0x06000A10 RID: 2576 RVA: 0x0000EF66 File Offset: 0x0000D166
		public int CompareTo(ControllerDigitalActionHandle_t other)
		{
			return this.m_ControllerDigitalActionHandle.CompareTo(other.m_ControllerDigitalActionHandle);
		}

		// Token: 0x04000B30 RID: 2864
		public ulong m_ControllerDigitalActionHandle;
	}
}
