using System;

namespace UnityEngine.Yoga
{
	// Token: 0x02000016 RID: 22
	internal struct YogaValue
	{
		// Token: 0x1700003F RID: 63
		// (get) Token: 0x060000A4 RID: 164 RVA: 0x00002D24 File Offset: 0x00000F24
		public YogaUnit Unit
		{
			get
			{
				return this.unit;
			}
		}

		// Token: 0x17000040 RID: 64
		// (get) Token: 0x060000A5 RID: 165 RVA: 0x00002D3C File Offset: 0x00000F3C
		public float Value
		{
			get
			{
				return this.value;
			}
		}

		// Token: 0x060000A6 RID: 166 RVA: 0x00002D54 File Offset: 0x00000F54
		public static YogaValue Point(float value)
		{
			return new YogaValue
			{
				value = value,
				unit = (YogaConstants.IsUndefined(value) ? YogaUnit.Undefined : YogaUnit.Point)
			};
		}

		// Token: 0x060000A7 RID: 167 RVA: 0x00002D8C File Offset: 0x00000F8C
		public bool Equals(YogaValue other)
		{
			return this.Unit == other.Unit && (this.Value.Equals(other.Value) || this.Unit == YogaUnit.Undefined);
		}

		// Token: 0x060000A8 RID: 168 RVA: 0x00002DD4 File Offset: 0x00000FD4
		public override bool Equals(object obj)
		{
			bool flag = obj == null;
			return !flag && obj is YogaValue && this.Equals((YogaValue)obj);
		}

		// Token: 0x060000A9 RID: 169 RVA: 0x00002E0C File Offset: 0x0000100C
		public override int GetHashCode()
		{
			return (this.Value.GetHashCode() * 397) ^ (int)this.Unit;
		}

		// Token: 0x060000AA RID: 170 RVA: 0x00002E3C File Offset: 0x0000103C
		public static YogaValue Auto()
		{
			return new YogaValue
			{
				value = float.NaN,
				unit = YogaUnit.Auto
			};
		}

		// Token: 0x060000AB RID: 171 RVA: 0x00002E6C File Offset: 0x0000106C
		public static YogaValue Percent(float value)
		{
			return new YogaValue
			{
				value = value,
				unit = (YogaConstants.IsUndefined(value) ? YogaUnit.Undefined : YogaUnit.Percent)
			};
		}

		// Token: 0x060000AC RID: 172 RVA: 0x00002EA4 File Offset: 0x000010A4
		public static implicit operator YogaValue(float pointValue)
		{
			return YogaValue.Point(pointValue);
		}

		// Token: 0x04000049 RID: 73
		private float value;

		// Token: 0x0400004A RID: 74
		private YogaUnit unit;
	}
}
