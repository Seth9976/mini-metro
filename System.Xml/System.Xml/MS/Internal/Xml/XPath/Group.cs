using System;
using System.Xml.XPath;

namespace MS.Internal.Xml.XPath
{
	// Token: 0x020002D8 RID: 728
	internal class Group : AstNode
	{
		// Token: 0x060021B7 RID: 8631 RVA: 0x000BA380 File Offset: 0x000B8580
		public Group(AstNode groupNode)
		{
			this._groupNode = groupNode;
		}

		// Token: 0x1700085C RID: 2140
		// (get) Token: 0x060021B8 RID: 8632 RVA: 0x000284F6 File Offset: 0x000266F6
		public override AstNode.AstType Type
		{
			get
			{
				return AstNode.AstType.Group;
			}
		}

		// Token: 0x1700085D RID: 2141
		// (get) Token: 0x060021B9 RID: 8633 RVA: 0x0002D927 File Offset: 0x0002BB27
		public override XPathResultType ReturnType
		{
			get
			{
				return XPathResultType.NodeSet;
			}
		}

		// Token: 0x04000F8E RID: 3982
		private AstNode _groupNode;
	}
}
