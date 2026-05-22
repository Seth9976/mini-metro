using System;

namespace Steamworks
{
	// Token: 0x020001BD RID: 445
	[Serializable]
	public struct InputActionSetHandle_t : IEquatable<InputActionSetHandle_t>, IComparable<InputActionSetHandle_t>
	{
		// Token: 0x06000A49 RID: 2633 RVA: 0x0000F241 File Offset: 0x0000D441
		public InputActionSetHandle_t(ulong value)
		{
			this.m_InputActionSetHandle = value;
		}

		// Token: 0x06000A4A RID: 2634 RVA: 0x0000F24A File Offset: 0x0000D44A
		public override string ToString()
		{
			return this.m_InputActionSetHandle.ToString();
		}

		// Token: 0x06000A4B RID: 2635 RVA: 0x0000F257 File Offset: 0x0000D457
		public override bool Equals(object other)
		{
			return other is InputActionSetHandle_t && this == (InputActionSetHandle_t)other;
		}

		// Token: 0x06000A4C RID: 2636 RVA: 0x0000F274 File Offset: 0x0000D474
		public override int GetHashCode()
		{
			return this.m_InputActionSetHandle.GetHashCode();
		}

		// Token: 0x06000A4D RID: 2637 RVA: 0x0000F281 File Offset: 0x0000D481
		public static bool operator ==(InputActionSetHandle_t x, InputActionSetHandle_t y)
		{
			return x.m_InputActionSetHandle == y.m_InputActionSetHandle;
		}

		// Token: 0x06000A4E RID: 2638 RVA: 0x0000F291 File Offset: 0x0000D491
		public static bool operator !=(InputActionSetHandle_t x, InputActionSetHandle_t y)
		{
			return !(x == y);
		}

		// Token: 0x06000A4F RID: 2639 RVA: 0x0000F29D File Offset: 0x0000D49D
		public static explicit operator InputActionSetHandle_t(ulong value)
		{
			return new InputActionSetHandle_t(value);
		}

		// Token: 0x06000A50 RID: 2640 RVA: 0x0000F2A5 File Offset: 0x0000D4A5
		public static explicit operator ulong(InputActionSetHandle_t that)
		{
			return that.m_InputActionSetHandle;
		}

		// Token: 0x06000A51 RID: 2641 RVA: 0x0000F281 File Offset: 0x0000D481
		public bool Equals(InputActionSetHandle_t other)
		{
			return this.m_InputActionSetHandle == other.m_InputActionSetHandle;
		}

		// Token: 0x06000A52 RID: 2642 RVA: 0x0000F2AD File Offset: 0x0000D4AD
		public int CompareTo(InputActionSetHandle_t other)
		{
			return this.m_InputActionSetHandle.CompareTo(other.m_InputActionSetHandle);
		}

		// Token: 0x04000B50 RID: 2896
		public ulong m_InputActionSetHandle;
	}
}
