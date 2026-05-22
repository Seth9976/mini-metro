using System;

namespace UnityEngine.UIElements.StyleSheets.Syntax
{
	// Token: 0x0200041D RID: 1053
	internal struct ExpressionMultiplier
	{
		// Token: 0x1700066E RID: 1646
		// (get) Token: 0x06001BEE RID: 7150 RVA: 0x00084014 File Offset: 0x00082214
		// (set) Token: 0x06001BEF RID: 7151 RVA: 0x0008402C File Offset: 0x0008222C
		public ExpressionMultiplierType type
		{
			get
			{
				return this.m_Type;
			}
			set
			{
				this.SetType(value);
			}
		}

		// Token: 0x06001BF0 RID: 7152 RVA: 0x00084038 File Offset: 0x00082238
		public ExpressionMultiplier(ExpressionMultiplierType type = ExpressionMultiplierType.None)
		{
			this.m_Type = type;
			this.min = (this.max = 1);
			this.SetType(type);
		}

		// Token: 0x06001BF1 RID: 7153 RVA: 0x00084068 File Offset: 0x00082268
		private void SetType(ExpressionMultiplierType value)
		{
			this.m_Type = value;
			switch (value)
			{
			case ExpressionMultiplierType.ZeroOrMore:
				this.min = 0;
				this.max = 100;
				return;
			case ExpressionMultiplierType.OneOrMore:
			case ExpressionMultiplierType.OneOrMoreComma:
			case ExpressionMultiplierType.GroupAtLeastOne:
				this.min = 1;
				this.max = 100;
				return;
			case ExpressionMultiplierType.ZeroOrOne:
				this.min = 0;
				this.max = 1;
				return;
			}
			this.min = (this.max = 1);
		}

		// Token: 0x04000FEF RID: 4079
		public const int Infinity = 100;

		// Token: 0x04000FF0 RID: 4080
		private ExpressionMultiplierType m_Type;

		// Token: 0x04000FF1 RID: 4081
		public int min;

		// Token: 0x04000FF2 RID: 4082
		public int max;
	}
}
