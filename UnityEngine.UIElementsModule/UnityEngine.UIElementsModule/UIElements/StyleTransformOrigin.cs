using System;

namespace UnityEngine.UIElements
{
	// Token: 0x020002AE RID: 686
	public struct StyleTransformOrigin : IStyleValue<TransformOrigin>, IEquatable<StyleTransformOrigin>
	{
		// Token: 0x170004E9 RID: 1257
		// (get) Token: 0x060013EB RID: 5099 RVA: 0x0005727C File Offset: 0x0005547C
		public TransformOrigin value
		{
			get
			{
				StyleKeyword keyword = this.m_Keyword;
				if (!true)
				{
				}
				TransformOrigin transformOrigin;
				switch (keyword)
				{
				case StyleKeyword.Undefined:
					transformOrigin = this.m_Value;
					goto IL_004F;
				case StyleKeyword.Null:
					transformOrigin = TransformOrigin.Initial();
					goto IL_004F;
				case StyleKeyword.None:
					transformOrigin = TransformOrigin.Initial();
					goto IL_004F;
				case StyleKeyword.Initial:
					transformOrigin = TransformOrigin.Initial();
					goto IL_004F;
				}
				throw new NotImplementedException();
				IL_004F:
				if (!true)
				{
				}
				return transformOrigin;
			}
		}

		// Token: 0x170004EA RID: 1258
		// (get) Token: 0x060013EC RID: 5100 RVA: 0x000572E4 File Offset: 0x000554E4
		public StyleKeyword keyword
		{
			get
			{
				return this.m_Keyword;
			}
		}

		// Token: 0x060013ED RID: 5101 RVA: 0x000572FC File Offset: 0x000554FC
		public StyleTransformOrigin(StyleKeyword keyword)
		{
			this = new StyleTransformOrigin(default(TransformOrigin), keyword);
		}

		// Token: 0x060013EE RID: 5102 RVA: 0x0005731B File Offset: 0x0005551B
		internal StyleTransformOrigin(TransformOrigin v, StyleKeyword keyword)
		{
			this.m_Keyword = keyword;
			this.m_Value = v;
		}

		// Token: 0x060013EF RID: 5103 RVA: 0x0005732C File Offset: 0x0005552C
		public static bool operator ==(StyleTransformOrigin lhs, StyleTransformOrigin rhs)
		{
			return lhs.m_Keyword == rhs.m_Keyword && lhs.m_Value == rhs.m_Value;
		}

		// Token: 0x060013F0 RID: 5104 RVA: 0x00057360 File Offset: 0x00055560
		public static implicit operator StyleTransformOrigin(StyleKeyword keyword)
		{
			return new StyleTransformOrigin(keyword);
		}

		// Token: 0x060013F1 RID: 5105 RVA: 0x00057378 File Offset: 0x00055578
		public bool Equals(StyleTransformOrigin other)
		{
			return other == this;
		}

		// Token: 0x060013F2 RID: 5106 RVA: 0x00057398 File Offset: 0x00055598
		public override bool Equals(object obj)
		{
			bool flag;
			if (obj is StyleTransformOrigin)
			{
				StyleTransformOrigin styleTransformOrigin = (StyleTransformOrigin)obj;
				flag = this.Equals(styleTransformOrigin);
			}
			else
			{
				flag = false;
			}
			return flag;
		}

		// Token: 0x060013F3 RID: 5107 RVA: 0x000573C4 File Offset: 0x000555C4
		public override int GetHashCode()
		{
			return (this.m_Value.GetHashCode() * 397) ^ (int)this.m_Keyword;
		}

		// Token: 0x060013F4 RID: 5108 RVA: 0x000573F8 File Offset: 0x000555F8
		public override string ToString()
		{
			return this.DebugString<TransformOrigin>();
		}

		// Token: 0x040009B2 RID: 2482
		private TransformOrigin m_Value;

		// Token: 0x040009B3 RID: 2483
		private StyleKeyword m_Keyword;
	}
}
