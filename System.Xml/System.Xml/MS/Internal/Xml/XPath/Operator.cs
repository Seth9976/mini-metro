using System;
using System.Xml.XPath;

namespace MS.Internal.Xml.XPath
{
	// Token: 0x020002DA RID: 730
	internal class Operator : AstNode
	{
		// Token: 0x060021BE RID: 8638 RVA: 0x000BA3C8 File Offset: 0x000B85C8
		public Operator(Operator.Op op, AstNode opnd1, AstNode opnd2)
		{
			this._opType = op;
			this._opnd1 = opnd1;
			this._opnd2 = opnd2;
		}

		// Token: 0x17000860 RID: 2144
		// (get) Token: 0x060021BF RID: 8639 RVA: 0x000075BF File Offset: 0x000057BF
		public override AstNode.AstType Type
		{
			get
			{
				return AstNode.AstType.Operator;
			}
		}

		// Token: 0x17000861 RID: 2145
		// (get) Token: 0x060021C0 RID: 8640 RVA: 0x000BA3E5 File Offset: 0x000B85E5
		public override XPathResultType ReturnType
		{
			get
			{
				if (this._opType <= Operator.Op.GE)
				{
					return XPathResultType.Boolean;
				}
				if (this._opType <= Operator.Op.MOD)
				{
					return XPathResultType.Number;
				}
				return XPathResultType.NodeSet;
			}
		}

		// Token: 0x04000F91 RID: 3985
		private static Operator.Op[] s_invertOp = new Operator.Op[]
		{
			Operator.Op.INVALID,
			Operator.Op.INVALID,
			Operator.Op.INVALID,
			Operator.Op.EQ,
			Operator.Op.NE,
			Operator.Op.GT,
			Operator.Op.GE,
			Operator.Op.LT,
			Operator.Op.LE
		};

		// Token: 0x04000F92 RID: 3986
		private Operator.Op _opType;

		// Token: 0x04000F93 RID: 3987
		private AstNode _opnd1;

		// Token: 0x04000F94 RID: 3988
		private AstNode _opnd2;

		// Token: 0x020002DB RID: 731
		public enum Op
		{
			// Token: 0x04000F96 RID: 3990
			INVALID,
			// Token: 0x04000F97 RID: 3991
			OR,
			// Token: 0x04000F98 RID: 3992
			AND,
			// Token: 0x04000F99 RID: 3993
			EQ,
			// Token: 0x04000F9A RID: 3994
			NE,
			// Token: 0x04000F9B RID: 3995
			LT,
			// Token: 0x04000F9C RID: 3996
			LE,
			// Token: 0x04000F9D RID: 3997
			GT,
			// Token: 0x04000F9E RID: 3998
			GE,
			// Token: 0x04000F9F RID: 3999
			PLUS,
			// Token: 0x04000FA0 RID: 4000
			MINUS,
			// Token: 0x04000FA1 RID: 4001
			MUL,
			// Token: 0x04000FA2 RID: 4002
			DIV,
			// Token: 0x04000FA3 RID: 4003
			MOD,
			// Token: 0x04000FA4 RID: 4004
			UNION
		}
	}
}
