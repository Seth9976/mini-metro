using System;

namespace Steamworks
{
	// Token: 0x020001B1 RID: 433
	[Serializable]
	public struct ControllerAnalogActionHandle_t : IEquatable<ControllerAnalogActionHandle_t>, IComparable<ControllerAnalogActionHandle_t>
	{
		// Token: 0x060009FD RID: 2557 RVA: 0x0000EE7B File Offset: 0x0000D07B
		public ControllerAnalogActionHandle_t(ulong value)
		{
			this.m_ControllerAnalogActionHandle = value;
		}

		// Token: 0x060009FE RID: 2558 RVA: 0x0000EE84 File Offset: 0x0000D084
		public override string ToString()
		{
			return this.m_ControllerAnalogActionHandle.ToString();
		}

		// Token: 0x060009FF RID: 2559 RVA: 0x0000EE91 File Offset: 0x0000D091
		public override bool Equals(object other)
		{
			return other is ControllerAnalogActionHandle_t && this == (ControllerAnalogActionHandle_t)other;
		}

		// Token: 0x06000A00 RID: 2560 RVA: 0x0000EEAE File Offset: 0x0000D0AE
		public override int GetHashCode()
		{
			return this.m_ControllerAnalogActionHandle.GetHashCode();
		}

		// Token: 0x06000A01 RID: 2561 RVA: 0x0000EEBB File Offset: 0x0000D0BB
		public static bool operator ==(ControllerAnalogActionHandle_t x, ControllerAnalogActionHandle_t y)
		{
			return x.m_ControllerAnalogActionHandle == y.m_ControllerAnalogActionHandle;
		}

		// Token: 0x06000A02 RID: 2562 RVA: 0x0000EECB File Offset: 0x0000D0CB
		public static bool operator !=(ControllerAnalogActionHandle_t x, ControllerAnalogActionHandle_t y)
		{
			return !(x == y);
		}

		// Token: 0x06000A03 RID: 2563 RVA: 0x0000EED7 File Offset: 0x0000D0D7
		public static explicit operator ControllerAnalogActionHandle_t(ulong value)
		{
			return new ControllerAnalogActionHandle_t(value);
		}

		// Token: 0x06000A04 RID: 2564 RVA: 0x0000EEDF File Offset: 0x0000D0DF
		public static explicit operator ulong(ControllerAnalogActionHandle_t that)
		{
			return that.m_ControllerAnalogActionHandle;
		}

		// Token: 0x06000A05 RID: 2565 RVA: 0x0000EEBB File Offset: 0x0000D0BB
		public bool Equals(ControllerAnalogActionHandle_t other)
		{
			return this.m_ControllerAnalogActionHandle == other.m_ControllerAnalogActionHandle;
		}

		// Token: 0x06000A06 RID: 2566 RVA: 0x0000EEE7 File Offset: 0x0000D0E7
		public int CompareTo(ControllerAnalogActionHandle_t other)
		{
			return this.m_ControllerAnalogActionHandle.CompareTo(other.m_ControllerAnalogActionHandle);
		}

		// Token: 0x04000B2F RID: 2863
		public ulong m_ControllerAnalogActionHandle;
	}
}
