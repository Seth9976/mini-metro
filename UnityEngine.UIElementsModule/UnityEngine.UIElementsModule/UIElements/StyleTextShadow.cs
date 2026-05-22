using System;

namespace UnityEngine.UIElements
{
	// Token: 0x020002AD RID: 685
	public struct StyleTextShadow : IStyleValue<TextShadow>, IEquatable<StyleTextShadow>
	{
		// Token: 0x170004E7 RID: 1255
		// (get) Token: 0x060013E1 RID: 5089 RVA: 0x000570EC File Offset: 0x000552EC
		public TextShadow value
		{
			get
			{
				return (this.m_Keyword == StyleKeyword.Undefined) ? this.m_Value : default(TextShadow);
			}
		}

		// Token: 0x170004E8 RID: 1256
		// (get) Token: 0x060013E2 RID: 5090 RVA: 0x00057118 File Offset: 0x00055318
		public StyleKeyword keyword
		{
			get
			{
				return this.m_Keyword;
			}
		}

		// Token: 0x060013E3 RID: 5091 RVA: 0x00057130 File Offset: 0x00055330
		public StyleTextShadow(StyleKeyword keyword)
		{
			this = new StyleTextShadow(default(TextShadow), keyword);
		}

		// Token: 0x060013E4 RID: 5092 RVA: 0x0005714F File Offset: 0x0005534F
		internal StyleTextShadow(TextShadow v, StyleKeyword keyword)
		{
			this.m_Keyword = keyword;
			this.m_Value = v;
		}

		// Token: 0x060013E5 RID: 5093 RVA: 0x00057160 File Offset: 0x00055360
		public static bool operator ==(StyleTextShadow lhs, StyleTextShadow rhs)
		{
			return lhs.m_Keyword == rhs.m_Keyword && lhs.m_Value == rhs.m_Value;
		}

		// Token: 0x060013E6 RID: 5094 RVA: 0x00057194 File Offset: 0x00055394
		public static implicit operator StyleTextShadow(StyleKeyword keyword)
		{
			return new StyleTextShadow(keyword);
		}

		// Token: 0x060013E7 RID: 5095 RVA: 0x000571AC File Offset: 0x000553AC
		public bool Equals(StyleTextShadow other)
		{
			return other == this;
		}

		// Token: 0x060013E8 RID: 5096 RVA: 0x000571CC File Offset: 0x000553CC
		public override bool Equals(object obj)
		{
			bool flag = !(obj is StyleTextShadow);
			bool flag2;
			if (flag)
			{
				flag2 = false;
			}
			else
			{
				StyleTextShadow styleTextShadow = (StyleTextShadow)obj;
				flag2 = styleTextShadow == this;
			}
			return flag2;
		}

		// Token: 0x060013E9 RID: 5097 RVA: 0x00057208 File Offset: 0x00055408
		public override int GetHashCode()
		{
			int num = 917506989;
			num = num * -1521134295 + this.m_Keyword.GetHashCode();
			return num * -1521134295 + this.m_Value.GetHashCode();
		}

		// Token: 0x060013EA RID: 5098 RVA: 0x00057258 File Offset: 0x00055458
		public override string ToString()
		{
			return this.DebugString<TextShadow>();
		}

		// Token: 0x040009B0 RID: 2480
		private StyleKeyword m_Keyword;

		// Token: 0x040009B1 RID: 2481
		private TextShadow m_Value;
	}
}
