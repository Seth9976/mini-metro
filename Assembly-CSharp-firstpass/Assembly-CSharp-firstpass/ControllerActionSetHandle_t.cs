using System;

namespace Steamworks
{
	// Token: 0x020001B0 RID: 432
	[Serializable]
	public struct ControllerActionSetHandle_t : IEquatable<ControllerActionSetHandle_t>, IComparable<ControllerActionSetHandle_t>
	{
		// Token: 0x060009F3 RID: 2547 RVA: 0x0000EDFC File Offset: 0x0000CFFC
		public ControllerActionSetHandle_t(ulong value)
		{
			this.m_ControllerActionSetHandle = value;
		}

		// Token: 0x060009F4 RID: 2548 RVA: 0x0000EE05 File Offset: 0x0000D005
		public override string ToString()
		{
			return this.m_ControllerActionSetHandle.ToString();
		}

		// Token: 0x060009F5 RID: 2549 RVA: 0x0000EE12 File Offset: 0x0000D012
		public override bool Equals(object other)
		{
			return other is ControllerActionSetHandle_t && this == (ControllerActionSetHandle_t)other;
		}

		// Token: 0x060009F6 RID: 2550 RVA: 0x0000EE2F File Offset: 0x0000D02F
		public override int GetHashCode()
		{
			return this.m_ControllerActionSetHandle.GetHashCode();
		}

		// Token: 0x060009F7 RID: 2551 RVA: 0x0000EE3C File Offset: 0x0000D03C
		public static bool operator ==(ControllerActionSetHandle_t x, ControllerActionSetHandle_t y)
		{
			return x.m_ControllerActionSetHandle == y.m_ControllerActionSetHandle;
		}

		// Token: 0x060009F8 RID: 2552 RVA: 0x0000EE4C File Offset: 0x0000D04C
		public static bool operator !=(ControllerActionSetHandle_t x, ControllerActionSetHandle_t y)
		{
			return !(x == y);
		}

		// Token: 0x060009F9 RID: 2553 RVA: 0x0000EE58 File Offset: 0x0000D058
		public static explicit operator ControllerActionSetHandle_t(ulong value)
		{
			return new ControllerActionSetHandle_t(value);
		}

		// Token: 0x060009FA RID: 2554 RVA: 0x0000EE60 File Offset: 0x0000D060
		public static explicit operator ulong(ControllerActionSetHandle_t that)
		{
			return that.m_ControllerActionSetHandle;
		}

		// Token: 0x060009FB RID: 2555 RVA: 0x0000EE3C File Offset: 0x0000D03C
		public bool Equals(ControllerActionSetHandle_t other)
		{
			return this.m_ControllerActionSetHandle == other.m_ControllerActionSetHandle;
		}

		// Token: 0x060009FC RID: 2556 RVA: 0x0000EE68 File Offset: 0x0000D068
		public int CompareTo(ControllerActionSetHandle_t other)
		{
			return this.m_ControllerActionSetHandle.CompareTo(other.m_ControllerActionSetHandle);
		}

		// Token: 0x04000B2E RID: 2862
		public ulong m_ControllerActionSetHandle;
	}
}
