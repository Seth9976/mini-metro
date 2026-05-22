using System;

namespace UnityEngine.UIElements
{
	// Token: 0x020002A0 RID: 672
	public struct StyleColor : IStyleValue<Color>, IEquatable<StyleColor>
	{
		// Token: 0x170004D0 RID: 1232
		// (get) Token: 0x06001359 RID: 4953 RVA: 0x00055DD8 File Offset: 0x00053FD8
		public Color value
		{
			get
			{
				return (this.m_Keyword == StyleKeyword.Undefined) ? this.m_Value : Color.clear;
			}
		}

		// Token: 0x170004D1 RID: 1233
		// (get) Token: 0x0600135A RID: 4954 RVA: 0x00055E00 File Offset: 0x00054000
		public StyleKeyword keyword
		{
			get
			{
				return this.m_Keyword;
			}
		}

		// Token: 0x0600135B RID: 4955 RVA: 0x00055E18 File Offset: 0x00054018
		public StyleColor(Color v)
		{
			this = new StyleColor(v, StyleKeyword.Undefined);
		}

		// Token: 0x0600135C RID: 4956 RVA: 0x00055E24 File Offset: 0x00054024
		internal StyleColor(Color v, StyleKeyword keyword)
		{
			this.m_Keyword = keyword;
			this.m_Value = v;
		}

		// Token: 0x0600135D RID: 4957 RVA: 0x00055E38 File Offset: 0x00054038
		public static bool operator ==(StyleColor lhs, StyleColor rhs)
		{
			return lhs.m_Keyword == rhs.m_Keyword && lhs.m_Value == rhs.m_Value;
		}

		// Token: 0x0600135E RID: 4958 RVA: 0x00055E6C File Offset: 0x0005406C
		public static implicit operator StyleColor(Color v)
		{
			return new StyleColor(v);
		}

		// Token: 0x0600135F RID: 4959 RVA: 0x00055E84 File Offset: 0x00054084
		public bool Equals(StyleColor other)
		{
			return other == this;
		}

		// Token: 0x06001360 RID: 4960 RVA: 0x00055EA4 File Offset: 0x000540A4
		public override bool Equals(object obj)
		{
			bool flag;
			if (obj is StyleColor)
			{
				StyleColor styleColor = (StyleColor)obj;
				flag = this.Equals(styleColor);
			}
			else
			{
				flag = false;
			}
			return flag;
		}

		// Token: 0x06001361 RID: 4961 RVA: 0x00055ED0 File Offset: 0x000540D0
		public override int GetHashCode()
		{
			return (this.m_Value.GetHashCode() * 397) ^ (int)this.m_Keyword;
		}

		// Token: 0x06001362 RID: 4962 RVA: 0x00055F04 File Offset: 0x00054104
		public override string ToString()
		{
			return this.DebugString<Color>();
		}

		// Token: 0x04000995 RID: 2453
		private Color m_Value;

		// Token: 0x04000996 RID: 2454
		private StyleKeyword m_Keyword;
	}
}
