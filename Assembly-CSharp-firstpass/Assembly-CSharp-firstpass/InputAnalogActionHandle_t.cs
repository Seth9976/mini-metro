using System;

namespace Steamworks
{
	// Token: 0x020001BE RID: 446
	[Serializable]
	public struct InputAnalogActionHandle_t : IEquatable<InputAnalogActionHandle_t>, IComparable<InputAnalogActionHandle_t>
	{
		// Token: 0x06000A53 RID: 2643 RVA: 0x0000F2C0 File Offset: 0x0000D4C0
		public InputAnalogActionHandle_t(ulong value)
		{
			this.m_InputAnalogActionHandle = value;
		}

		// Token: 0x06000A54 RID: 2644 RVA: 0x0000F2C9 File Offset: 0x0000D4C9
		public override string ToString()
		{
			return this.m_InputAnalogActionHandle.ToString();
		}

		// Token: 0x06000A55 RID: 2645 RVA: 0x0000F2D6 File Offset: 0x0000D4D6
		public override bool Equals(object other)
		{
			return other is InputAnalogActionHandle_t && this == (InputAnalogActionHandle_t)other;
		}

		// Token: 0x06000A56 RID: 2646 RVA: 0x0000F2F3 File Offset: 0x0000D4F3
		public override int GetHashCode()
		{
			return this.m_InputAnalogActionHandle.GetHashCode();
		}

		// Token: 0x06000A57 RID: 2647 RVA: 0x0000F300 File Offset: 0x0000D500
		public static bool operator ==(InputAnalogActionHandle_t x, InputAnalogActionHandle_t y)
		{
			return x.m_InputAnalogActionHandle == y.m_InputAnalogActionHandle;
		}

		// Token: 0x06000A58 RID: 2648 RVA: 0x0000F310 File Offset: 0x0000D510
		public static bool operator !=(InputAnalogActionHandle_t x, InputAnalogActionHandle_t y)
		{
			return !(x == y);
		}

		// Token: 0x06000A59 RID: 2649 RVA: 0x0000F31C File Offset: 0x0000D51C
		public static explicit operator InputAnalogActionHandle_t(ulong value)
		{
			return new InputAnalogActionHandle_t(value);
		}

		// Token: 0x06000A5A RID: 2650 RVA: 0x0000F324 File Offset: 0x0000D524
		public static explicit operator ulong(InputAnalogActionHandle_t that)
		{
			return that.m_InputAnalogActionHandle;
		}

		// Token: 0x06000A5B RID: 2651 RVA: 0x0000F300 File Offset: 0x0000D500
		public bool Equals(InputAnalogActionHandle_t other)
		{
			return this.m_InputAnalogActionHandle == other.m_InputAnalogActionHandle;
		}

		// Token: 0x06000A5C RID: 2652 RVA: 0x0000F32C File Offset: 0x0000D52C
		public int CompareTo(InputAnalogActionHandle_t other)
		{
			return this.m_InputAnalogActionHandle.CompareTo(other.m_InputAnalogActionHandle);
		}

		// Token: 0x04000B51 RID: 2897
		public ulong m_InputAnalogActionHandle;
	}
}
