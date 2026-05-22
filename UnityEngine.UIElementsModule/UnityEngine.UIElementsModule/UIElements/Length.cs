using System;
using System.Globalization;

namespace UnityEngine.UIElements
{
	// Token: 0x0200029B RID: 667
	[Serializable]
	public struct Length : IEquatable<Length>
	{
		// Token: 0x06001326 RID: 4902 RVA: 0x000556D4 File Offset: 0x000538D4
		public static Length Percent(float value)
		{
			return new Length(value, LengthUnit.Percent);
		}

		// Token: 0x06001327 RID: 4903 RVA: 0x000556F0 File Offset: 0x000538F0
		public static Length Auto()
		{
			return new Length(0f, Length.Unit.Auto);
		}

		// Token: 0x06001328 RID: 4904 RVA: 0x00055710 File Offset: 0x00053910
		public static Length None()
		{
			return new Length(0f, Length.Unit.None);
		}

		// Token: 0x170004C9 RID: 1225
		// (get) Token: 0x06001329 RID: 4905 RVA: 0x0005572D File Offset: 0x0005392D
		// (set) Token: 0x0600132A RID: 4906 RVA: 0x00055735 File Offset: 0x00053935
		public float value
		{
			get
			{
				return this.m_Value;
			}
			set
			{
				this.m_Value = Mathf.Clamp(value, -8388608f, 8388608f);
			}
		}

		// Token: 0x170004CA RID: 1226
		// (get) Token: 0x0600132B RID: 4907 RVA: 0x0005574D File Offset: 0x0005394D
		public LengthUnit unit
		{
			get
			{
				return (LengthUnit)this.m_Unit;
			}
		}

		// Token: 0x0600132C RID: 4908 RVA: 0x00055755 File Offset: 0x00053955
		public bool IsAuto()
		{
			return this.m_Unit == Length.Unit.Auto;
		}

		// Token: 0x0600132D RID: 4909 RVA: 0x00055760 File Offset: 0x00053960
		public bool IsNone()
		{
			return this.m_Unit == Length.Unit.None;
		}

		// Token: 0x0600132E RID: 4910 RVA: 0x0005576B File Offset: 0x0005396B
		public Length(float value)
		{
			this = new Length(value, Length.Unit.Pixel);
		}

		// Token: 0x0600132F RID: 4911 RVA: 0x00055777 File Offset: 0x00053977
		public Length(float value, LengthUnit unit)
		{
			this = new Length(value, (Length.Unit)unit);
		}

		// Token: 0x06001330 RID: 4912 RVA: 0x00055783 File Offset: 0x00053983
		private Length(float value, Length.Unit unit)
		{
			this = default(Length);
			this.value = value;
			this.m_Unit = unit;
		}

		// Token: 0x06001331 RID: 4913 RVA: 0x0005579C File Offset: 0x0005399C
		public static implicit operator Length(float value)
		{
			return new Length(value, LengthUnit.Pixel);
		}

		// Token: 0x06001332 RID: 4914 RVA: 0x000557B8 File Offset: 0x000539B8
		public static bool operator ==(Length lhs, Length rhs)
		{
			return lhs.m_Value == rhs.m_Value && lhs.m_Unit == rhs.m_Unit;
		}

		// Token: 0x06001333 RID: 4915 RVA: 0x000557EC File Offset: 0x000539EC
		public static bool operator !=(Length lhs, Length rhs)
		{
			return !(lhs == rhs);
		}

		// Token: 0x06001334 RID: 4916 RVA: 0x00055808 File Offset: 0x00053A08
		public bool Equals(Length other)
		{
			return other == this;
		}

		// Token: 0x06001335 RID: 4917 RVA: 0x00055828 File Offset: 0x00053A28
		public override bool Equals(object obj)
		{
			bool flag;
			if (obj is Length)
			{
				Length length = (Length)obj;
				flag = this.Equals(length);
			}
			else
			{
				flag = false;
			}
			return flag;
		}

		// Token: 0x06001336 RID: 4918 RVA: 0x00055854 File Offset: 0x00053A54
		public override int GetHashCode()
		{
			return (this.m_Value.GetHashCode() * 397) ^ (int)this.m_Unit;
		}

		// Token: 0x06001337 RID: 4919 RVA: 0x00055880 File Offset: 0x00053A80
		public override string ToString()
		{
			string text = this.value.ToString(CultureInfo.InvariantCulture.NumberFormat);
			string text2 = string.Empty;
			switch (this.m_Unit)
			{
			case Length.Unit.Pixel:
			{
				bool flag = !Mathf.Approximately(0f, this.value);
				if (flag)
				{
					text2 = "px";
				}
				break;
			}
			case Length.Unit.Percent:
				text2 = "%";
				break;
			case Length.Unit.Auto:
				text = "auto";
				break;
			case Length.Unit.None:
				text = "none";
				break;
			}
			return text + text2;
		}

		// Token: 0x04000986 RID: 2438
		internal const float k_MaxValue = 8388608f;

		// Token: 0x04000987 RID: 2439
		[SerializeField]
		private float m_Value;

		// Token: 0x04000988 RID: 2440
		[SerializeField]
		private Length.Unit m_Unit;

		// Token: 0x0200029C RID: 668
		private enum Unit
		{
			// Token: 0x0400098A RID: 2442
			Pixel,
			// Token: 0x0400098B RID: 2443
			Percent,
			// Token: 0x0400098C RID: 2444
			Auto,
			// Token: 0x0400098D RID: 2445
			None
		}
	}
}
