using System;

namespace UnityEngine.UIElements
{
	// Token: 0x020002AB RID: 683
	public struct StyleScale : IStyleValue<Scale>, IEquatable<StyleScale>
	{
		// Token: 0x170004E3 RID: 1251
		// (get) Token: 0x060013CB RID: 5067 RVA: 0x00056D88 File Offset: 0x00054F88
		public Scale value
		{
			get
			{
				StyleKeyword keyword = this.m_Keyword;
				if (!true)
				{
				}
				Scale scale;
				switch (keyword)
				{
				case StyleKeyword.Undefined:
					scale = this.m_Value;
					goto IL_004F;
				case StyleKeyword.Null:
					scale = Scale.None();
					goto IL_004F;
				case StyleKeyword.None:
					scale = Scale.None();
					goto IL_004F;
				case StyleKeyword.Initial:
					scale = Scale.Initial();
					goto IL_004F;
				}
				throw new NotImplementedException();
				IL_004F:
				if (!true)
				{
				}
				return scale;
			}
		}

		// Token: 0x170004E4 RID: 1252
		// (get) Token: 0x060013CC RID: 5068 RVA: 0x00056DF0 File Offset: 0x00054FF0
		public StyleKeyword keyword
		{
			get
			{
				return this.m_Keyword;
			}
		}

		// Token: 0x060013CD RID: 5069 RVA: 0x00056E08 File Offset: 0x00055008
		public StyleScale(StyleKeyword keyword)
		{
			this = new StyleScale(default(Scale), keyword);
		}

		// Token: 0x060013CE RID: 5070 RVA: 0x00056E27 File Offset: 0x00055027
		internal StyleScale(Scale v, StyleKeyword keyword)
		{
			this.m_Keyword = keyword;
			this.m_Value = v;
		}

		// Token: 0x060013CF RID: 5071 RVA: 0x00056E38 File Offset: 0x00055038
		public static bool operator ==(StyleScale lhs, StyleScale rhs)
		{
			return lhs.m_Keyword == rhs.m_Keyword && lhs.m_Value == rhs.m_Value;
		}

		// Token: 0x060013D0 RID: 5072 RVA: 0x00056E6C File Offset: 0x0005506C
		public static implicit operator StyleScale(StyleKeyword keyword)
		{
			return new StyleScale(keyword);
		}

		// Token: 0x060013D1 RID: 5073 RVA: 0x00056E84 File Offset: 0x00055084
		public bool Equals(StyleScale other)
		{
			return other == this;
		}

		// Token: 0x060013D2 RID: 5074 RVA: 0x00056EA4 File Offset: 0x000550A4
		public override bool Equals(object obj)
		{
			bool flag;
			if (obj is StyleScale)
			{
				StyleScale styleScale = (StyleScale)obj;
				flag = this.Equals(styleScale);
			}
			else
			{
				flag = false;
			}
			return flag;
		}

		// Token: 0x060013D3 RID: 5075 RVA: 0x00056ED0 File Offset: 0x000550D0
		public override int GetHashCode()
		{
			return (this.m_Value.GetHashCode() * 397) ^ (int)this.m_Keyword;
		}

		// Token: 0x060013D4 RID: 5076 RVA: 0x00056F04 File Offset: 0x00055104
		public override string ToString()
		{
			return this.DebugString<Scale>();
		}

		// Token: 0x040009AC RID: 2476
		private Scale m_Value;

		// Token: 0x040009AD RID: 2477
		private StyleKeyword m_Keyword;
	}
}
