using System;
using System.Globalization;

namespace UnityEngine.UIElements
{
	// Token: 0x02000275 RID: 629
	public struct Angle : IEquatable<Angle>
	{
		// Token: 0x06000FDC RID: 4060 RVA: 0x0003F40C File Offset: 0x0003D60C
		internal static Angle None()
		{
			return new Angle(0f, Angle.Unit.None);
		}

		// Token: 0x17000349 RID: 841
		// (get) Token: 0x06000FDD RID: 4061 RVA: 0x0003F429 File Offset: 0x0003D629
		public float value
		{
			get
			{
				return this.m_Value;
			}
		}

		// Token: 0x06000FDE RID: 4062 RVA: 0x0003F431 File Offset: 0x0003D631
		public Angle(float value, AngleUnit unit)
		{
			this = new Angle(value, (Angle.Unit)unit);
		}

		// Token: 0x06000FDF RID: 4063 RVA: 0x0003F43D File Offset: 0x0003D63D
		private Angle(float value, Angle.Unit unit)
		{
			this.m_Value = value;
			this.m_Unit = unit;
		}

		// Token: 0x06000FE0 RID: 4064 RVA: 0x0003F450 File Offset: 0x0003D650
		public float ToDegrees()
		{
			float num;
			switch (this.m_Unit)
			{
			case Angle.Unit.Degree:
				num = this.m_Value;
				break;
			case Angle.Unit.Gradian:
				num = this.m_Value * 360f / 400f;
				break;
			case Angle.Unit.Radian:
				num = this.m_Value * 180f / 3.1415927f;
				break;
			case Angle.Unit.Turn:
				num = this.m_Value * 360f;
				break;
			case Angle.Unit.None:
				num = 0f;
				break;
			default:
				num = 0f;
				break;
			}
			return num;
		}

		// Token: 0x06000FE1 RID: 4065 RVA: 0x0003F4D8 File Offset: 0x0003D6D8
		public static implicit operator Angle(float value)
		{
			return new Angle(value, AngleUnit.Degree);
		}

		// Token: 0x06000FE2 RID: 4066 RVA: 0x0003F4F4 File Offset: 0x0003D6F4
		public static bool operator ==(Angle lhs, Angle rhs)
		{
			return lhs.m_Value == rhs.m_Value && lhs.m_Unit == rhs.m_Unit;
		}

		// Token: 0x06000FE3 RID: 4067 RVA: 0x0003F528 File Offset: 0x0003D728
		public bool Equals(Angle other)
		{
			return other == this;
		}

		// Token: 0x06000FE4 RID: 4068 RVA: 0x0003F548 File Offset: 0x0003D748
		public override bool Equals(object obj)
		{
			bool flag;
			if (obj is Angle)
			{
				Angle angle = (Angle)obj;
				flag = this.Equals(angle);
			}
			else
			{
				flag = false;
			}
			return flag;
		}

		// Token: 0x06000FE5 RID: 4069 RVA: 0x0003F574 File Offset: 0x0003D774
		public override int GetHashCode()
		{
			return (this.m_Value.GetHashCode() * 397) ^ (int)this.m_Unit;
		}

		// Token: 0x06000FE6 RID: 4070 RVA: 0x0003F5A0 File Offset: 0x0003D7A0
		public override string ToString()
		{
			string text = this.value.ToString(CultureInfo.InvariantCulture.NumberFormat);
			string text2 = string.Empty;
			switch (this.m_Unit)
			{
			case Angle.Unit.Degree:
			{
				bool flag = !Mathf.Approximately(0f, this.value);
				if (flag)
				{
					text2 = "deg";
				}
				break;
			}
			case Angle.Unit.Gradian:
				text2 = "grad";
				break;
			case Angle.Unit.Radian:
				text2 = "rad";
				break;
			case Angle.Unit.Turn:
				text2 = "turn";
				break;
			case Angle.Unit.None:
				text = "";
				break;
			}
			return text + text2;
		}

		// Token: 0x04000863 RID: 2147
		private float m_Value;

		// Token: 0x04000864 RID: 2148
		private Angle.Unit m_Unit;

		// Token: 0x02000276 RID: 630
		private enum Unit
		{
			// Token: 0x04000866 RID: 2150
			Degree,
			// Token: 0x04000867 RID: 2151
			Gradian,
			// Token: 0x04000868 RID: 2152
			Radian,
			// Token: 0x04000869 RID: 2153
			Turn,
			// Token: 0x0400086A RID: 2154
			None
		}
	}
}
