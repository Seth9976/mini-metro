using System;

namespace UnityEngine.UIElements
{
	// Token: 0x020002A1 RID: 673
	public struct StyleCursor : IStyleValue<Cursor>, IEquatable<StyleCursor>
	{
		// Token: 0x170004D2 RID: 1234
		// (get) Token: 0x06001363 RID: 4963 RVA: 0x00055F28 File Offset: 0x00054128
		public Cursor value
		{
			get
			{
				return (this.m_Keyword == StyleKeyword.Undefined) ? this.m_Value : default(Cursor);
			}
		}

		// Token: 0x170004D3 RID: 1235
		// (get) Token: 0x06001364 RID: 4964 RVA: 0x00055F54 File Offset: 0x00054154
		public StyleKeyword keyword
		{
			get
			{
				return this.m_Keyword;
			}
		}

		// Token: 0x06001365 RID: 4965 RVA: 0x00055F6C File Offset: 0x0005416C
		public StyleCursor(StyleKeyword keyword)
		{
			this = new StyleCursor(default(Cursor), keyword);
		}

		// Token: 0x06001366 RID: 4966 RVA: 0x00055F8B File Offset: 0x0005418B
		internal StyleCursor(Cursor v, StyleKeyword keyword)
		{
			this.m_Keyword = keyword;
			this.m_Value = v;
		}

		// Token: 0x06001367 RID: 4967 RVA: 0x00055F9C File Offset: 0x0005419C
		public static bool operator ==(StyleCursor lhs, StyleCursor rhs)
		{
			return lhs.m_Keyword == rhs.m_Keyword && lhs.m_Value == rhs.m_Value;
		}

		// Token: 0x06001368 RID: 4968 RVA: 0x00055FD0 File Offset: 0x000541D0
		public static implicit operator StyleCursor(StyleKeyword keyword)
		{
			return new StyleCursor(keyword);
		}

		// Token: 0x06001369 RID: 4969 RVA: 0x00055FE8 File Offset: 0x000541E8
		public bool Equals(StyleCursor other)
		{
			return other == this;
		}

		// Token: 0x0600136A RID: 4970 RVA: 0x00056008 File Offset: 0x00054208
		public override bool Equals(object obj)
		{
			bool flag;
			if (obj is StyleCursor)
			{
				StyleCursor styleCursor = (StyleCursor)obj;
				flag = this.Equals(styleCursor);
			}
			else
			{
				flag = false;
			}
			return flag;
		}

		// Token: 0x0600136B RID: 4971 RVA: 0x00056034 File Offset: 0x00054234
		public override int GetHashCode()
		{
			return (this.m_Value.GetHashCode() * 397) ^ (int)this.m_Keyword;
		}

		// Token: 0x0600136C RID: 4972 RVA: 0x00056068 File Offset: 0x00054268
		public override string ToString()
		{
			return this.DebugString<Cursor>();
		}

		// Token: 0x04000997 RID: 2455
		private Cursor m_Value;

		// Token: 0x04000998 RID: 2456
		private StyleKeyword m_Keyword;
	}
}
