using System;
using System.Xml.XPath;

namespace MS.Internal.Xml.XPath
{
	// Token: 0x020002DD RID: 733
	internal class Variable : AstNode
	{
		// Token: 0x060021C5 RID: 8645 RVA: 0x000BA420 File Offset: 0x000B8620
		public Variable(string name, string prefix)
		{
			this._localname = name;
			this._prefix = prefix;
		}

		// Token: 0x17000864 RID: 2148
		// (get) Token: 0x060021C6 RID: 8646 RVA: 0x0002D805 File Offset: 0x0002BA05
		public override AstNode.AstType Type
		{
			get
			{
				return AstNode.AstType.Variable;
			}
		}

		// Token: 0x17000865 RID: 2149
		// (get) Token: 0x060021C7 RID: 8647 RVA: 0x000284F6 File Offset: 0x000266F6
		public override XPathResultType ReturnType
		{
			get
			{
				return XPathResultType.Any;
			}
		}

		// Token: 0x04000FA5 RID: 4005
		private string _localname;

		// Token: 0x04000FA6 RID: 4006
		private string _prefix;
	}
}
