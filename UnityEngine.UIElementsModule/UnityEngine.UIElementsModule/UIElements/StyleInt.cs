using System;

namespace UnityEngine.UIElements
{
	// Token: 0x020002A8 RID: 680
	public struct StyleInt : IStyleValue<int>, IEquatable<StyleInt>
	{
		// Token: 0x170004DD RID: 1245
		// (get) Token: 0x060013A9 RID: 5033 RVA: 0x000568A4 File Offset: 0x00054AA4
		public int value
		{
			get
			{
				return (this.m_Keyword == StyleKeyword.Undefined) ? this.m_Value : 0;
			}
		}

		// Token: 0x170004DE RID: 1246
		// (get) Token: 0x060013AA RID: 5034 RVA: 0x000568C8 File Offset: 0x00054AC8
		public StyleKeyword keyword
		{
			get
			{
				return this.m_Keyword;
			}
		}

		// Token: 0x060013AB RID: 5035 RVA: 0x000568E0 File Offset: 0x00054AE0
		public StyleInt(StyleKeyword keyword)
		{
			this = new StyleInt(0, keyword);
		}

		// Token: 0x060013AC RID: 5036 RVA: 0x000568EC File Offset: 0x00054AEC
		internal StyleInt(int v, StyleKeyword keyword)
		{
			this.m_Keyword = keyword;
			this.m_Value = v;
		}

		// Token: 0x060013AD RID: 5037 RVA: 0x00056900 File Offset: 0x00054B00
		public static bool operator ==(StyleInt lhs, StyleInt rhs)
		{
			return lhs.m_Keyword == rhs.m_Keyword && lhs.m_Value == rhs.m_Value;
		}

		// Token: 0x060013AE RID: 5038 RVA: 0x00056934 File Offset: 0x00054B34
		public static implicit operator StyleInt(StyleKeyword keyword)
		{
			return new StyleInt(keyword);
		}

		// Token: 0x060013AF RID: 5039 RVA: 0x0005694C File Offset: 0x00054B4C
		public bool Equals(StyleInt other)
		{
			return other == this;
		}

		// Token: 0x060013B0 RID: 5040 RVA: 0x0005696C File Offset: 0x00054B6C
		public override bool Equals(object obj)
		{
			bool flag;
			if (obj is StyleInt)
			{
				StyleInt styleInt = (StyleInt)obj;
				flag = this.Equals(styleInt);
			}
			else
			{
				flag = false;
			}
			return flag;
		}

		// Token: 0x060013B1 RID: 5041 RVA: 0x00056998 File Offset: 0x00054B98
		public override int GetHashCode()
		{
			return (this.m_Value * 397) ^ (int)this.m_Keyword;
		}

		// Token: 0x060013B2 RID: 5042 RVA: 0x000569C0 File Offset: 0x00054BC0
		public override string ToString()
		{
			return this.DebugString<int>();
		}

		// Token: 0x040009A6 RID: 2470
		private int m_Value;

		// Token: 0x040009A7 RID: 2471
		private StyleKeyword m_Keyword;
	}
}
