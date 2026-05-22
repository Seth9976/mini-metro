using System;

namespace UnityEngine.UIElements.StyleSheets.Syntax
{
	// Token: 0x02000418 RID: 1048
	internal class Expression
	{
		// Token: 0x06001BED RID: 7149 RVA: 0x00083FE1 File Offset: 0x000821E1
		public Expression(ExpressionType type)
		{
			this.type = type;
			this.combinator = ExpressionCombinator.None;
			this.multiplier = new ExpressionMultiplier(ExpressionMultiplierType.None);
			this.subExpressions = null;
			this.keyword = null;
		}

		// Token: 0x04000FC9 RID: 4041
		public ExpressionType type;

		// Token: 0x04000FCA RID: 4042
		public ExpressionMultiplier multiplier;

		// Token: 0x04000FCB RID: 4043
		public DataType dataType;

		// Token: 0x04000FCC RID: 4044
		public ExpressionCombinator combinator;

		// Token: 0x04000FCD RID: 4045
		public Expression[] subExpressions;

		// Token: 0x04000FCE RID: 4046
		public string keyword;
	}
}
