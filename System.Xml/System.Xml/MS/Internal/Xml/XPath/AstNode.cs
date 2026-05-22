using System;
using System.Xml.XPath;

namespace MS.Internal.Xml.XPath
{
	// Token: 0x020002D1 RID: 721
	internal abstract class AstNode
	{
		// Token: 0x1700084D RID: 2125
		// (get) Token: 0x0600219E RID: 8606
		public abstract AstNode.AstType Type { get; }

		// Token: 0x1700084E RID: 2126
		// (get) Token: 0x0600219F RID: 8607
		public abstract XPathResultType ReturnType { get; }

		// Token: 0x020002D2 RID: 722
		public enum AstType
		{
			// Token: 0x04000F4B RID: 3915
			Axis,
			// Token: 0x04000F4C RID: 3916
			Operator,
			// Token: 0x04000F4D RID: 3917
			Filter,
			// Token: 0x04000F4E RID: 3918
			ConstantOperand,
			// Token: 0x04000F4F RID: 3919
			Function,
			// Token: 0x04000F50 RID: 3920
			Group,
			// Token: 0x04000F51 RID: 3921
			Root,
			// Token: 0x04000F52 RID: 3922
			Variable,
			// Token: 0x04000F53 RID: 3923
			Error
		}
	}
}
