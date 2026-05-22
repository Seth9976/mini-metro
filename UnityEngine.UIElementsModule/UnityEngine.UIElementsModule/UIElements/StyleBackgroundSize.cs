using System;

namespace UnityEngine.UIElements
{
	// Token: 0x0200029F RID: 671
	public struct StyleBackgroundSize : IStyleValue<BackgroundSize>, IEquatable<StyleBackgroundSize>
	{
		// Token: 0x170004CE RID: 1230
		// (get) Token: 0x0600134F RID: 4943 RVA: 0x00055C74 File Offset: 0x00053E74
		public BackgroundSize value
		{
			get
			{
				return (this.m_Keyword == StyleKeyword.Undefined) ? this.m_Value : default(BackgroundSize);
			}
		}

		// Token: 0x170004CF RID: 1231
		// (get) Token: 0x06001350 RID: 4944 RVA: 0x00055CA0 File Offset: 0x00053EA0
		public StyleKeyword keyword
		{
			get
			{
				return this.m_Keyword;
			}
		}

		// Token: 0x06001351 RID: 4945 RVA: 0x00055CB8 File Offset: 0x00053EB8
		public StyleBackgroundSize(StyleKeyword keyword)
		{
			this = new StyleBackgroundSize(default(BackgroundSize), keyword);
		}

		// Token: 0x06001352 RID: 4946 RVA: 0x00055CD7 File Offset: 0x00053ED7
		internal StyleBackgroundSize(BackgroundSize v, StyleKeyword keyword)
		{
			this.m_Keyword = keyword;
			this.m_Value = v;
		}

		// Token: 0x06001353 RID: 4947 RVA: 0x00055CE8 File Offset: 0x00053EE8
		public static bool operator ==(StyleBackgroundSize lhs, StyleBackgroundSize rhs)
		{
			return lhs.m_Keyword == rhs.m_Keyword && lhs.m_Value == rhs.m_Value;
		}

		// Token: 0x06001354 RID: 4948 RVA: 0x00055D1C File Offset: 0x00053F1C
		public static implicit operator StyleBackgroundSize(StyleKeyword keyword)
		{
			return new StyleBackgroundSize(keyword);
		}

		// Token: 0x06001355 RID: 4949 RVA: 0x00055D34 File Offset: 0x00053F34
		public bool Equals(StyleBackgroundSize other)
		{
			return other == this;
		}

		// Token: 0x06001356 RID: 4950 RVA: 0x00055D54 File Offset: 0x00053F54
		public override bool Equals(object obj)
		{
			bool flag;
			if (obj is StyleBackgroundSize)
			{
				StyleBackgroundSize styleBackgroundSize = (StyleBackgroundSize)obj;
				flag = this.Equals(styleBackgroundSize);
			}
			else
			{
				flag = false;
			}
			return flag;
		}

		// Token: 0x06001357 RID: 4951 RVA: 0x00055D80 File Offset: 0x00053F80
		public override int GetHashCode()
		{
			return (this.m_Value.GetHashCode() * 397) ^ (int)this.m_Keyword;
		}

		// Token: 0x06001358 RID: 4952 RVA: 0x00055DB4 File Offset: 0x00053FB4
		public override string ToString()
		{
			return this.DebugString<BackgroundSize>();
		}

		// Token: 0x04000993 RID: 2451
		private BackgroundSize m_Value;

		// Token: 0x04000994 RID: 2452
		private StyleKeyword m_Keyword;
	}
}
