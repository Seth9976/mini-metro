using System;
using System.Globalization;

namespace UnityEngine.UIElements.StyleSheets
{
	// Token: 0x02000402 RID: 1026
	[Serializable]
	internal struct Dimension : IEquatable<Dimension>
	{
		// Token: 0x06001B5E RID: 7006 RVA: 0x0007F77D File Offset: 0x0007D97D
		public Dimension(float value, Dimension.Unit unit)
		{
			this.unit = unit;
			this.value = value;
		}

		// Token: 0x06001B5F RID: 7007 RVA: 0x0007F790 File Offset: 0x0007D990
		public Length ToLength()
		{
			LengthUnit lengthUnit = ((this.unit == Dimension.Unit.Percent) ? LengthUnit.Percent : LengthUnit.Pixel);
			return new Length(this.value, lengthUnit);
		}

		// Token: 0x06001B60 RID: 7008 RVA: 0x0007F7BC File Offset: 0x0007D9BC
		public TimeValue ToTime()
		{
			TimeUnit timeUnit = ((this.unit == Dimension.Unit.Millisecond) ? TimeUnit.Millisecond : TimeUnit.Second);
			return new TimeValue(this.value, timeUnit);
		}

		// Token: 0x06001B61 RID: 7009 RVA: 0x0007F7E8 File Offset: 0x0007D9E8
		public Angle ToAngle()
		{
			Angle angle;
			switch (this.unit)
			{
			case Dimension.Unit.Degree:
				angle = new Angle(this.value, AngleUnit.Degree);
				break;
			case Dimension.Unit.Gradian:
				angle = new Angle(this.value, AngleUnit.Gradian);
				break;
			case Dimension.Unit.Radian:
				angle = new Angle(this.value, AngleUnit.Radian);
				break;
			case Dimension.Unit.Turn:
				angle = new Angle(this.value, AngleUnit.Turn);
				break;
			default:
				angle = new Angle(this.value, AngleUnit.Degree);
				break;
			}
			return angle;
		}

		// Token: 0x06001B62 RID: 7010 RVA: 0x0007F868 File Offset: 0x0007DA68
		public static bool operator ==(Dimension lhs, Dimension rhs)
		{
			return lhs.value == rhs.value && lhs.unit == rhs.unit;
		}

		// Token: 0x06001B63 RID: 7011 RVA: 0x0007F89C File Offset: 0x0007DA9C
		public bool Equals(Dimension other)
		{
			return other == this;
		}

		// Token: 0x06001B64 RID: 7012 RVA: 0x0007F8BC File Offset: 0x0007DABC
		public override bool Equals(object obj)
		{
			bool flag = !(obj is Dimension);
			bool flag2;
			if (flag)
			{
				flag2 = false;
			}
			else
			{
				Dimension dimension = (Dimension)obj;
				flag2 = dimension == this;
			}
			return flag2;
		}

		// Token: 0x06001B65 RID: 7013 RVA: 0x0007F8F8 File Offset: 0x0007DAF8
		public override int GetHashCode()
		{
			int num = -799583767;
			num = num * -1521134295 + this.unit.GetHashCode();
			return num * -1521134295 + this.value.GetHashCode();
		}

		// Token: 0x06001B66 RID: 7014 RVA: 0x0007F940 File Offset: 0x0007DB40
		public override string ToString()
		{
			string text = string.Empty;
			switch (this.unit)
			{
			case Dimension.Unit.Unitless:
				text = string.Empty;
				break;
			case Dimension.Unit.Pixel:
				text = "px";
				break;
			case Dimension.Unit.Percent:
				text = "%";
				break;
			case Dimension.Unit.Second:
				text = "s";
				break;
			case Dimension.Unit.Millisecond:
				text = "ms";
				break;
			case Dimension.Unit.Degree:
				text = "deg";
				break;
			case Dimension.Unit.Gradian:
				text = "grad";
				break;
			case Dimension.Unit.Radian:
				text = "rad";
				break;
			case Dimension.Unit.Turn:
				text = "turn";
				break;
			}
			return this.value.ToString(CultureInfo.InvariantCulture.NumberFormat) + text;
		}

		// Token: 0x04000F85 RID: 3973
		public Dimension.Unit unit;

		// Token: 0x04000F86 RID: 3974
		public float value;

		// Token: 0x02000403 RID: 1027
		public enum Unit
		{
			// Token: 0x04000F88 RID: 3976
			Unitless,
			// Token: 0x04000F89 RID: 3977
			Pixel,
			// Token: 0x04000F8A RID: 3978
			Percent,
			// Token: 0x04000F8B RID: 3979
			Second,
			// Token: 0x04000F8C RID: 3980
			Millisecond,
			// Token: 0x04000F8D RID: 3981
			Degree,
			// Token: 0x04000F8E RID: 3982
			Gradian,
			// Token: 0x04000F8F RID: 3983
			Radian,
			// Token: 0x04000F90 RID: 3984
			Turn
		}
	}
}
