using System;

namespace UnityEngine.UIElements
{
	// Token: 0x020002A9 RID: 681
	public struct StyleLength : IStyleValue<Length>, IEquatable<StyleLength>
	{
		// Token: 0x170004DF RID: 1247
		// (get) Token: 0x060013B3 RID: 5043 RVA: 0x000569E4 File Offset: 0x00054BE4
		public Length value
		{
			get
			{
				bool flag = this.m_Keyword == StyleKeyword.Auto || this.m_Keyword == StyleKeyword.None || this.m_Keyword == StyleKeyword.Undefined;
				Length length;
				if (flag)
				{
					length = this.m_Value;
				}
				else
				{
					length = default(Length);
				}
				return length;
			}
		}

		// Token: 0x170004E0 RID: 1248
		// (get) Token: 0x060013B4 RID: 5044 RVA: 0x00056A2C File Offset: 0x00054C2C
		public StyleKeyword keyword
		{
			get
			{
				return this.m_Keyword;
			}
		}

		// Token: 0x060013B5 RID: 5045 RVA: 0x00056A44 File Offset: 0x00054C44
		public StyleLength(float v)
		{
			this = new StyleLength(new Length(v, LengthUnit.Pixel), StyleKeyword.Undefined);
		}

		// Token: 0x060013B6 RID: 5046 RVA: 0x00056A56 File Offset: 0x00054C56
		public StyleLength(Length v)
		{
			this = new StyleLength(v, StyleKeyword.Undefined);
		}

		// Token: 0x060013B7 RID: 5047 RVA: 0x00056A64 File Offset: 0x00054C64
		public StyleLength(StyleKeyword keyword)
		{
			this = new StyleLength(default(Length), keyword);
		}

		// Token: 0x060013B8 RID: 5048 RVA: 0x00056A84 File Offset: 0x00054C84
		internal StyleLength(Length v, StyleKeyword keyword)
		{
			this.m_Keyword = keyword;
			this.m_Value = v;
			bool flag = v.IsAuto();
			if (flag)
			{
				this.m_Keyword = StyleKeyword.Auto;
			}
			else
			{
				bool flag2 = v.IsNone();
				if (flag2)
				{
					this.m_Keyword = StyleKeyword.None;
				}
			}
		}

		// Token: 0x060013B9 RID: 5049 RVA: 0x00056AC8 File Offset: 0x00054CC8
		public static bool operator ==(StyleLength lhs, StyleLength rhs)
		{
			return lhs.m_Keyword == rhs.m_Keyword && lhs.m_Value == rhs.m_Value;
		}

		// Token: 0x060013BA RID: 5050 RVA: 0x00056AFC File Offset: 0x00054CFC
		public static implicit operator StyleLength(StyleKeyword keyword)
		{
			return new StyleLength(keyword);
		}

		// Token: 0x060013BB RID: 5051 RVA: 0x00056B14 File Offset: 0x00054D14
		public static implicit operator StyleLength(float v)
		{
			return new StyleLength(v);
		}

		// Token: 0x060013BC RID: 5052 RVA: 0x00056B2C File Offset: 0x00054D2C
		public static implicit operator StyleLength(Length v)
		{
			return new StyleLength(v);
		}

		// Token: 0x060013BD RID: 5053 RVA: 0x00056B44 File Offset: 0x00054D44
		public bool Equals(StyleLength other)
		{
			return other == this;
		}

		// Token: 0x060013BE RID: 5054 RVA: 0x00056B64 File Offset: 0x00054D64
		public override bool Equals(object obj)
		{
			bool flag;
			if (obj is StyleLength)
			{
				StyleLength styleLength = (StyleLength)obj;
				flag = this.Equals(styleLength);
			}
			else
			{
				flag = false;
			}
			return flag;
		}

		// Token: 0x060013BF RID: 5055 RVA: 0x00056B90 File Offset: 0x00054D90
		public override int GetHashCode()
		{
			return (this.m_Value.GetHashCode() * 397) ^ (int)this.m_Keyword;
		}

		// Token: 0x060013C0 RID: 5056 RVA: 0x00056BC4 File Offset: 0x00054DC4
		public override string ToString()
		{
			return this.DebugString<Length>();
		}

		// Token: 0x040009A8 RID: 2472
		private Length m_Value;

		// Token: 0x040009A9 RID: 2473
		private StyleKeyword m_Keyword;
	}
}
