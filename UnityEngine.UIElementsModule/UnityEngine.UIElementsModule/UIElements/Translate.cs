using System;
using System.Globalization;

namespace UnityEngine.UIElements
{
	// Token: 0x020002B5 RID: 693
	public struct Translate : IEquatable<Translate>
	{
		// Token: 0x06001417 RID: 5143 RVA: 0x000579F7 File Offset: 0x00055BF7
		public Translate(Length x, Length y, float z)
		{
			this.m_X = x;
			this.m_Y = y;
			this.m_Z = z;
			this.m_isNone = false;
		}

		// Token: 0x06001418 RID: 5144 RVA: 0x00057A18 File Offset: 0x00055C18
		public static Translate None()
		{
			return new Translate
			{
				m_isNone = true
			};
		}

		// Token: 0x170004F2 RID: 1266
		// (get) Token: 0x06001419 RID: 5145 RVA: 0x00057A3B File Offset: 0x00055C3B
		// (set) Token: 0x0600141A RID: 5146 RVA: 0x00057A43 File Offset: 0x00055C43
		public Length x
		{
			get
			{
				return this.m_X;
			}
			set
			{
				this.m_X = value;
			}
		}

		// Token: 0x170004F3 RID: 1267
		// (get) Token: 0x0600141B RID: 5147 RVA: 0x00057A4C File Offset: 0x00055C4C
		// (set) Token: 0x0600141C RID: 5148 RVA: 0x00057A54 File Offset: 0x00055C54
		public Length y
		{
			get
			{
				return this.m_Y;
			}
			set
			{
				this.m_Y = value;
			}
		}

		// Token: 0x170004F4 RID: 1268
		// (get) Token: 0x0600141D RID: 5149 RVA: 0x00057A5D File Offset: 0x00055C5D
		public float z
		{
			get
			{
				return this.m_Z;
			}
		}

		// Token: 0x0600141E RID: 5150 RVA: 0x00057A68 File Offset: 0x00055C68
		public static bool operator ==(Translate lhs, Translate rhs)
		{
			return lhs.m_X == rhs.m_X && lhs.m_Y == rhs.m_Y && lhs.m_Z == rhs.m_Z && lhs.m_isNone == rhs.m_isNone;
		}

		// Token: 0x0600141F RID: 5151 RVA: 0x00057AC0 File Offset: 0x00055CC0
		public static bool operator !=(Translate lhs, Translate rhs)
		{
			return !(lhs == rhs);
		}

		// Token: 0x06001420 RID: 5152 RVA: 0x00057ADC File Offset: 0x00055CDC
		public bool Equals(Translate other)
		{
			return other == this;
		}

		// Token: 0x06001421 RID: 5153 RVA: 0x00057AFC File Offset: 0x00055CFC
		public override bool Equals(object obj)
		{
			bool flag;
			if (obj is Translate)
			{
				Translate translate = (Translate)obj;
				flag = this.Equals(translate);
			}
			else
			{
				flag = false;
			}
			return flag;
		}

		// Token: 0x06001422 RID: 5154 RVA: 0x00057B28 File Offset: 0x00055D28
		public override int GetHashCode()
		{
			return (this.m_X.GetHashCode() * 793) ^ (this.m_Y.GetHashCode() * 791) ^ (this.m_Z.GetHashCode() * 571);
		}

		// Token: 0x06001423 RID: 5155 RVA: 0x00057B7C File Offset: 0x00055D7C
		public override string ToString()
		{
			string text = this.m_Z.ToString(CultureInfo.InvariantCulture.NumberFormat);
			return string.Concat(new string[]
			{
				this.m_X.ToString(),
				" ",
				this.m_Y.ToString(),
				" ",
				text
			});
		}

		// Token: 0x040009C2 RID: 2498
		private Length m_X;

		// Token: 0x040009C3 RID: 2499
		private Length m_Y;

		// Token: 0x040009C4 RID: 2500
		private float m_Z;

		// Token: 0x040009C5 RID: 2501
		private bool m_isNone;
	}
}
