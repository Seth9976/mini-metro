using System;

namespace UnityEngine.UIElements
{
	// Token: 0x020002A6 RID: 678
	public struct StyleFont : IStyleValue<Font>, IEquatable<StyleFont>
	{
		// Token: 0x170004D9 RID: 1241
		// (get) Token: 0x06001397 RID: 5015 RVA: 0x00056640 File Offset: 0x00054840
		public Font value
		{
			get
			{
				return (this.m_Keyword == StyleKeyword.Undefined) ? this.m_Value : null;
			}
		}

		// Token: 0x170004DA RID: 1242
		// (get) Token: 0x06001398 RID: 5016 RVA: 0x00056664 File Offset: 0x00054864
		public StyleKeyword keyword
		{
			get
			{
				return this.m_Keyword;
			}
		}

		// Token: 0x06001399 RID: 5017 RVA: 0x0005667C File Offset: 0x0005487C
		public StyleFont(Font v)
		{
			this = new StyleFont(v, StyleKeyword.Undefined);
		}

		// Token: 0x0600139A RID: 5018 RVA: 0x00056688 File Offset: 0x00054888
		internal StyleFont(Font v, StyleKeyword keyword)
		{
			this.m_Keyword = keyword;
			this.m_Value = v;
		}

		// Token: 0x0600139B RID: 5019 RVA: 0x0005669C File Offset: 0x0005489C
		public static bool operator ==(StyleFont lhs, StyleFont rhs)
		{
			return lhs.m_Keyword == rhs.m_Keyword && lhs.m_Value == rhs.m_Value;
		}

		// Token: 0x0600139C RID: 5020 RVA: 0x000566D0 File Offset: 0x000548D0
		public static implicit operator StyleFont(Font v)
		{
			return new StyleFont(v);
		}

		// Token: 0x0600139D RID: 5021 RVA: 0x000566E8 File Offset: 0x000548E8
		public bool Equals(StyleFont other)
		{
			return other == this;
		}

		// Token: 0x0600139E RID: 5022 RVA: 0x00056708 File Offset: 0x00054908
		public override bool Equals(object obj)
		{
			bool flag;
			if (obj is StyleFont)
			{
				StyleFont styleFont = (StyleFont)obj;
				flag = this.Equals(styleFont);
			}
			else
			{
				flag = false;
			}
			return flag;
		}

		// Token: 0x0600139F RID: 5023 RVA: 0x00056734 File Offset: 0x00054934
		public override int GetHashCode()
		{
			return (((this.m_Value != null) ? this.m_Value.GetHashCode() : 0) * 397) ^ (int)this.m_Keyword;
		}

		// Token: 0x060013A0 RID: 5024 RVA: 0x00056770 File Offset: 0x00054970
		public override string ToString()
		{
			return this.DebugString<Font>();
		}

		// Token: 0x040009A2 RID: 2466
		private Font m_Value;

		// Token: 0x040009A3 RID: 2467
		private StyleKeyword m_Keyword;
	}
}
