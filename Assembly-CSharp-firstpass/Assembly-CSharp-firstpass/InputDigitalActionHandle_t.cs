using System;

namespace Steamworks
{
	// Token: 0x020001BF RID: 447
	[Serializable]
	public struct InputDigitalActionHandle_t : IEquatable<InputDigitalActionHandle_t>, IComparable<InputDigitalActionHandle_t>
	{
		// Token: 0x06000A5D RID: 2653 RVA: 0x0000F33F File Offset: 0x0000D53F
		public InputDigitalActionHandle_t(ulong value)
		{
			this.m_InputDigitalActionHandle = value;
		}

		// Token: 0x06000A5E RID: 2654 RVA: 0x0000F348 File Offset: 0x0000D548
		public override string ToString()
		{
			return this.m_InputDigitalActionHandle.ToString();
		}

		// Token: 0x06000A5F RID: 2655 RVA: 0x0000F355 File Offset: 0x0000D555
		public override bool Equals(object other)
		{
			return other is InputDigitalActionHandle_t && this == (InputDigitalActionHandle_t)other;
		}

		// Token: 0x06000A60 RID: 2656 RVA: 0x0000F372 File Offset: 0x0000D572
		public override int GetHashCode()
		{
			return this.m_InputDigitalActionHandle.GetHashCode();
		}

		// Token: 0x06000A61 RID: 2657 RVA: 0x0000F37F File Offset: 0x0000D57F
		public static bool operator ==(InputDigitalActionHandle_t x, InputDigitalActionHandle_t y)
		{
			return x.m_InputDigitalActionHandle == y.m_InputDigitalActionHandle;
		}

		// Token: 0x06000A62 RID: 2658 RVA: 0x0000F38F File Offset: 0x0000D58F
		public static bool operator !=(InputDigitalActionHandle_t x, InputDigitalActionHandle_t y)
		{
			return !(x == y);
		}

		// Token: 0x06000A63 RID: 2659 RVA: 0x0000F39B File Offset: 0x0000D59B
		public static explicit operator InputDigitalActionHandle_t(ulong value)
		{
			return new InputDigitalActionHandle_t(value);
		}

		// Token: 0x06000A64 RID: 2660 RVA: 0x0000F3A3 File Offset: 0x0000D5A3
		public static explicit operator ulong(InputDigitalActionHandle_t that)
		{
			return that.m_InputDigitalActionHandle;
		}

		// Token: 0x06000A65 RID: 2661 RVA: 0x0000F37F File Offset: 0x0000D57F
		public bool Equals(InputDigitalActionHandle_t other)
		{
			return this.m_InputDigitalActionHandle == other.m_InputDigitalActionHandle;
		}

		// Token: 0x06000A66 RID: 2662 RVA: 0x0000F3AB File Offset: 0x0000D5AB
		public int CompareTo(InputDigitalActionHandle_t other)
		{
			return this.m_InputDigitalActionHandle.CompareTo(other.m_InputDigitalActionHandle);
		}

		// Token: 0x04000B52 RID: 2898
		public ulong m_InputDigitalActionHandle;
	}
}
