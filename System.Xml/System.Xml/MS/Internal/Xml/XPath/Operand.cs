using System;
using System.Xml.XPath;

namespace MS.Internal.Xml.XPath
{
	// Token: 0x020002D9 RID: 729
	internal class Operand : AstNode
	{
		// Token: 0x060021BA RID: 8634 RVA: 0x000BA38F File Offset: 0x000B858F
		public Operand(string val)
		{
			this._type = XPathResultType.String;
			this._val = val;
		}

		// Token: 0x060021BB RID: 8635 RVA: 0x000BA3A5 File Offset: 0x000B85A5
		public Operand(double val)
		{
			this._type = XPathResultType.Number;
			this._val = val;
		}

		// Token: 0x1700085E RID: 2142
		// (get) Token: 0x060021BC RID: 8636 RVA: 0x0002D927 File Offset: 0x0002BB27
		public override AstNode.AstType Type
		{
			get
			{
				return AstNode.AstType.ConstantOperand;
			}
		}

		// Token: 0x1700085F RID: 2143
		// (get) Token: 0x060021BD RID: 8637 RVA: 0x000BA3C0 File Offset: 0x000B85C0
		public override XPathResultType ReturnType
		{
			get
			{
				return this._type;
			}
		}

		// Token: 0x04000F8F RID: 3983
		private XPathResultType _type;

		// Token: 0x04000F90 RID: 3984
		private object _val;
	}
}
