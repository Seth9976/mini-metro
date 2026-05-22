using System;
using System.Globalization;

namespace UnityEngine.UIElements
{
	// Token: 0x020002B3 RID: 691
	public struct TimeValue : IEquatable<TimeValue>
	{
		// Token: 0x170004ED RID: 1261
		// (get) Token: 0x060013FF RID: 5119 RVA: 0x00057698 File Offset: 0x00055898
		public float value
		{
			get
			{
				return this.m_Value;
			}
		}

		// Token: 0x170004EE RID: 1262
		// (get) Token: 0x06001400 RID: 5120 RVA: 0x000576A0 File Offset: 0x000558A0
		public TimeUnit unit
		{
			get
			{
				return this.m_Unit;
			}
		}

		// Token: 0x06001401 RID: 5121 RVA: 0x000576A8 File Offset: 0x000558A8
		public TimeValue(float value)
		{
			this = new TimeValue(value, TimeUnit.Second);
		}

		// Token: 0x06001402 RID: 5122 RVA: 0x000576B4 File Offset: 0x000558B4
		public TimeValue(float value, TimeUnit unit)
		{
			this.m_Value = value;
			this.m_Unit = unit;
		}

		// Token: 0x06001403 RID: 5123 RVA: 0x000576C8 File Offset: 0x000558C8
		public static implicit operator TimeValue(float value)
		{
			return new TimeValue(value, TimeUnit.Second);
		}

		// Token: 0x06001404 RID: 5124 RVA: 0x000576E4 File Offset: 0x000558E4
		public static bool operator ==(TimeValue lhs, TimeValue rhs)
		{
			return lhs.m_Value == rhs.m_Value && lhs.m_Unit == rhs.m_Unit;
		}

		// Token: 0x06001405 RID: 5125 RVA: 0x00057718 File Offset: 0x00055918
		public static bool operator !=(TimeValue lhs, TimeValue rhs)
		{
			return !(lhs == rhs);
		}

		// Token: 0x06001406 RID: 5126 RVA: 0x00057734 File Offset: 0x00055934
		public bool Equals(TimeValue other)
		{
			return other == this;
		}

		// Token: 0x06001407 RID: 5127 RVA: 0x00057754 File Offset: 0x00055954
		public override bool Equals(object obj)
		{
			bool flag;
			if (obj is TimeValue)
			{
				TimeValue timeValue = (TimeValue)obj;
				flag = this.Equals(timeValue);
			}
			else
			{
				flag = false;
			}
			return flag;
		}

		// Token: 0x06001408 RID: 5128 RVA: 0x00057780 File Offset: 0x00055980
		public override int GetHashCode()
		{
			return (this.m_Value.GetHashCode() * 397) ^ (int)this.m_Unit;
		}

		// Token: 0x06001409 RID: 5129 RVA: 0x000577AC File Offset: 0x000559AC
		public override string ToString()
		{
			string text = this.value.ToString(CultureInfo.InvariantCulture.NumberFormat);
			string text2 = string.Empty;
			TimeUnit unit = this.unit;
			TimeUnit timeUnit = unit;
			if (timeUnit != TimeUnit.Second)
			{
				if (timeUnit == TimeUnit.Millisecond)
				{
					text2 = "ms";
				}
			}
			else
			{
				text2 = "s";
			}
			return text + text2;
		}

		// Token: 0x040009BD RID: 2493
		private float m_Value;

		// Token: 0x040009BE RID: 2494
		private TimeUnit m_Unit;
	}
}
