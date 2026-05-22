using System;
using System.Xml.XPath;

namespace MS.Internal.Xml.XPath
{
	// Token: 0x020002D5 RID: 725
	internal class Filter : AstNode
	{
		// Token: 0x060021AE RID: 8622 RVA: 0x000BA2D8 File Offset: 0x000B84D8
		public Filter(AstNode input, AstNode condition)
		{
			this._input = input;
			this._condition = condition;
		}

		// Token: 0x17000858 RID: 2136
		// (get) Token: 0x060021AF RID: 8623 RVA: 0x000258B1 File Offset: 0x00023AB1
		public override AstNode.AstType Type
		{
			get
			{
				return AstNode.AstType.Filter;
			}
		}

		// Token: 0x17000859 RID: 2137
		// (get) Token: 0x060021B0 RID: 8624 RVA: 0x0002D927 File Offset: 0x0002BB27
		public override XPathResultType ReturnType
		{
			get
			{
				return XPathResultType.NodeSet;
			}
		}

		// Token: 0x04000F6A RID: 3946
		private AstNode _input;

		// Token: 0x04000F6B RID: 3947
		private AstNode _condition;
	}
}
