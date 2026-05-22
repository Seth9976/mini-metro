using System;
using System.Xml.XPath;

namespace MS.Internal.Xml.XPath
{
	// Token: 0x020002DC RID: 732
	internal class Root : AstNode
	{
		// Token: 0x17000862 RID: 2146
		// (get) Token: 0x060021C3 RID: 8643 RVA: 0x00028454 File Offset: 0x00026654
		public override AstNode.AstType Type
		{
			get
			{
				return AstNode.AstType.Root;
			}
		}

		// Token: 0x17000863 RID: 2147
		// (get) Token: 0x060021C4 RID: 8644 RVA: 0x0002D927 File Offset: 0x0002BB27
		public override XPathResultType ReturnType
		{
			get
			{
				return XPathResultType.NodeSet;
			}
		}
	}
}
