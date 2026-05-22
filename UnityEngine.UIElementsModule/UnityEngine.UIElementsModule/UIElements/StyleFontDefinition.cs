using System;

namespace UnityEngine.UIElements
{
	// Token: 0x020002A7 RID: 679
	public struct StyleFontDefinition : IStyleValue<FontDefinition>, IEquatable<StyleFontDefinition>
	{
		// Token: 0x170004DB RID: 1243
		// (get) Token: 0x060013A1 RID: 5025 RVA: 0x00056794 File Offset: 0x00054994
		public FontDefinition value
		{
			get
			{
				return (this.m_Keyword == StyleKeyword.Undefined) ? this.m_Value : default(FontDefinition);
			}
		}

		// Token: 0x170004DC RID: 1244
		// (get) Token: 0x060013A2 RID: 5026 RVA: 0x000567C0 File Offset: 0x000549C0
		public StyleKeyword keyword
		{
			get
			{
				return this.m_Keyword;
			}
		}

		// Token: 0x060013A3 RID: 5027 RVA: 0x000567D8 File Offset: 0x000549D8
		public StyleFontDefinition(FontDefinition f)
		{
			this = new StyleFontDefinition(f, StyleKeyword.Undefined);
		}

		// Token: 0x060013A4 RID: 5028 RVA: 0x000567E4 File Offset: 0x000549E4
		internal StyleFontDefinition(FontDefinition f, StyleKeyword keyword)
		{
			this.m_Keyword = keyword;
			this.m_Value = f;
		}

		// Token: 0x060013A5 RID: 5029 RVA: 0x000567F8 File Offset: 0x000549F8
		public static implicit operator StyleFontDefinition(FontDefinition f)
		{
			return new StyleFontDefinition(f);
		}

		// Token: 0x060013A6 RID: 5030 RVA: 0x00056810 File Offset: 0x00054A10
		public bool Equals(StyleFontDefinition other)
		{
			return this.m_Keyword == other.m_Keyword && this.m_Value.Equals(other.m_Value);
		}

		// Token: 0x060013A7 RID: 5031 RVA: 0x00056844 File Offset: 0x00054A44
		public override bool Equals(object obj)
		{
			bool flag;
			if (obj is StyleFontDefinition)
			{
				StyleFontDefinition styleFontDefinition = (StyleFontDefinition)obj;
				flag = this.Equals(styleFontDefinition);
			}
			else
			{
				flag = false;
			}
			return flag;
		}

		// Token: 0x060013A8 RID: 5032 RVA: 0x00056870 File Offset: 0x00054A70
		public override int GetHashCode()
		{
			return (int)((this.m_Keyword * (StyleKeyword)397) ^ (StyleKeyword)this.m_Value.GetHashCode());
		}

		// Token: 0x040009A4 RID: 2468
		private StyleKeyword m_Keyword;

		// Token: 0x040009A5 RID: 2469
		private FontDefinition m_Value;
	}
}
