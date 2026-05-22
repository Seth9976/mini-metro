using System;

namespace UnityEngine.UIElements
{
	// Token: 0x020002AC RID: 684
	public struct StyleTranslate : IStyleValue<Translate>, IEquatable<StyleTranslate>
	{
		// Token: 0x170004E5 RID: 1253
		// (get) Token: 0x060013D5 RID: 5077 RVA: 0x00056F28 File Offset: 0x00055128
		public Translate value
		{
			get
			{
				StyleKeyword keyword = this.m_Keyword;
				if (!true)
				{
				}
				Translate translate;
				switch (keyword)
				{
				case StyleKeyword.Undefined:
					translate = this.m_Value;
					goto IL_004F;
				case StyleKeyword.Null:
					translate = Translate.None();
					goto IL_004F;
				case StyleKeyword.None:
					translate = Translate.None();
					goto IL_004F;
				case StyleKeyword.Initial:
					translate = Translate.None();
					goto IL_004F;
				}
				throw new NotImplementedException();
				IL_004F:
				if (!true)
				{
				}
				return translate;
			}
		}

		// Token: 0x170004E6 RID: 1254
		// (get) Token: 0x060013D6 RID: 5078 RVA: 0x00056F90 File Offset: 0x00055190
		public StyleKeyword keyword
		{
			get
			{
				return this.m_Keyword;
			}
		}

		// Token: 0x060013D7 RID: 5079 RVA: 0x00056FA8 File Offset: 0x000551A8
		public StyleTranslate(Translate v)
		{
			this = new StyleTranslate(v, StyleKeyword.Undefined);
		}

		// Token: 0x060013D8 RID: 5080 RVA: 0x00056FB4 File Offset: 0x000551B4
		public StyleTranslate(StyleKeyword keyword)
		{
			this = new StyleTranslate(default(Translate), keyword);
		}

		// Token: 0x060013D9 RID: 5081 RVA: 0x00056FD3 File Offset: 0x000551D3
		internal StyleTranslate(Translate v, StyleKeyword keyword)
		{
			this.m_Keyword = keyword;
			this.m_Value = v;
		}

		// Token: 0x060013DA RID: 5082 RVA: 0x00056FE4 File Offset: 0x000551E4
		public static bool operator ==(StyleTranslate lhs, StyleTranslate rhs)
		{
			return lhs.m_Keyword == rhs.m_Keyword && lhs.m_Value == rhs.m_Value;
		}

		// Token: 0x060013DB RID: 5083 RVA: 0x00057018 File Offset: 0x00055218
		public static implicit operator StyleTranslate(StyleKeyword keyword)
		{
			return new StyleTranslate(keyword);
		}

		// Token: 0x060013DC RID: 5084 RVA: 0x00057030 File Offset: 0x00055230
		public static implicit operator StyleTranslate(Translate v)
		{
			return new StyleTranslate(v);
		}

		// Token: 0x060013DD RID: 5085 RVA: 0x00057048 File Offset: 0x00055248
		public bool Equals(StyleTranslate other)
		{
			return other == this;
		}

		// Token: 0x060013DE RID: 5086 RVA: 0x00057068 File Offset: 0x00055268
		public override bool Equals(object obj)
		{
			bool flag;
			if (obj is StyleTranslate)
			{
				StyleTranslate styleTranslate = (StyleTranslate)obj;
				flag = this.Equals(styleTranslate);
			}
			else
			{
				flag = false;
			}
			return flag;
		}

		// Token: 0x060013DF RID: 5087 RVA: 0x00057094 File Offset: 0x00055294
		public override int GetHashCode()
		{
			return (this.m_Value.GetHashCode() * 397) ^ (int)this.m_Keyword;
		}

		// Token: 0x060013E0 RID: 5088 RVA: 0x000570C8 File Offset: 0x000552C8
		public override string ToString()
		{
			return this.DebugString<Translate>();
		}

		// Token: 0x040009AE RID: 2478
		private Translate m_Value;

		// Token: 0x040009AF RID: 2479
		private StyleKeyword m_Keyword;
	}
}
