using System;
using System.Collections.Generic;
using System.Xml.XPath;

namespace MS.Internal.Xml.XPath
{
	// Token: 0x020002D6 RID: 726
	internal class Function : AstNode
	{
		// Token: 0x060021B1 RID: 8625 RVA: 0x000BA2EE File Offset: 0x000B84EE
		public Function(Function.FunctionType ftype, List<AstNode> argumentList)
		{
			this._functionType = ftype;
			this._argumentList = new List<AstNode>(argumentList);
		}

		// Token: 0x060021B2 RID: 8626 RVA: 0x000BA309 File Offset: 0x000B8509
		public Function(string prefix, string name, List<AstNode> argumentList)
		{
			this._functionType = Function.FunctionType.FuncUserDefined;
			this._prefix = prefix;
			this._name = name;
			this._argumentList = new List<AstNode>(argumentList);
		}

		// Token: 0x060021B3 RID: 8627 RVA: 0x000BA333 File Offset: 0x000B8533
		public Function(Function.FunctionType ftype, AstNode arg)
		{
			this._functionType = ftype;
			this._argumentList = new List<AstNode>();
			this._argumentList.Add(arg);
		}

		// Token: 0x1700085A RID: 2138
		// (get) Token: 0x060021B4 RID: 8628 RVA: 0x000261BF File Offset: 0x000243BF
		public override AstNode.AstType Type
		{
			get
			{
				return AstNode.AstType.Function;
			}
		}

		// Token: 0x1700085B RID: 2139
		// (get) Token: 0x060021B5 RID: 8629 RVA: 0x000BA359 File Offset: 0x000B8559
		public override XPathResultType ReturnType
		{
			get
			{
				return Function.ReturnTypes[(int)this._functionType];
			}
		}

		// Token: 0x04000F6C RID: 3948
		private Function.FunctionType _functionType;

		// Token: 0x04000F6D RID: 3949
		private List<AstNode> _argumentList;

		// Token: 0x04000F6E RID: 3950
		private string _name;

		// Token: 0x04000F6F RID: 3951
		private string _prefix;

		// Token: 0x04000F70 RID: 3952
		internal static XPathResultType[] ReturnTypes = new XPathResultType[]
		{
			XPathResultType.Number,
			XPathResultType.Number,
			XPathResultType.Number,
			XPathResultType.NodeSet,
			XPathResultType.String,
			XPathResultType.String,
			XPathResultType.String,
			XPathResultType.String,
			XPathResultType.Boolean,
			XPathResultType.Number,
			XPathResultType.Boolean,
			XPathResultType.Boolean,
			XPathResultType.Boolean,
			XPathResultType.String,
			XPathResultType.Boolean,
			XPathResultType.Boolean,
			XPathResultType.String,
			XPathResultType.String,
			XPathResultType.String,
			XPathResultType.Number,
			XPathResultType.String,
			XPathResultType.String,
			XPathResultType.Boolean,
			XPathResultType.Number,
			XPathResultType.Number,
			XPathResultType.Number,
			XPathResultType.Number,
			XPathResultType.Any
		};

		// Token: 0x020002D7 RID: 727
		public enum FunctionType
		{
			// Token: 0x04000F72 RID: 3954
			FuncLast,
			// Token: 0x04000F73 RID: 3955
			FuncPosition,
			// Token: 0x04000F74 RID: 3956
			FuncCount,
			// Token: 0x04000F75 RID: 3957
			FuncID,
			// Token: 0x04000F76 RID: 3958
			FuncLocalName,
			// Token: 0x04000F77 RID: 3959
			FuncNameSpaceUri,
			// Token: 0x04000F78 RID: 3960
			FuncName,
			// Token: 0x04000F79 RID: 3961
			FuncString,
			// Token: 0x04000F7A RID: 3962
			FuncBoolean,
			// Token: 0x04000F7B RID: 3963
			FuncNumber,
			// Token: 0x04000F7C RID: 3964
			FuncTrue,
			// Token: 0x04000F7D RID: 3965
			FuncFalse,
			// Token: 0x04000F7E RID: 3966
			FuncNot,
			// Token: 0x04000F7F RID: 3967
			FuncConcat,
			// Token: 0x04000F80 RID: 3968
			FuncStartsWith,
			// Token: 0x04000F81 RID: 3969
			FuncContains,
			// Token: 0x04000F82 RID: 3970
			FuncSubstringBefore,
			// Token: 0x04000F83 RID: 3971
			FuncSubstringAfter,
			// Token: 0x04000F84 RID: 3972
			FuncSubstring,
			// Token: 0x04000F85 RID: 3973
			FuncStringLength,
			// Token: 0x04000F86 RID: 3974
			FuncNormalize,
			// Token: 0x04000F87 RID: 3975
			FuncTranslate,
			// Token: 0x04000F88 RID: 3976
			FuncLang,
			// Token: 0x04000F89 RID: 3977
			FuncSum,
			// Token: 0x04000F8A RID: 3978
			FuncFloor,
			// Token: 0x04000F8B RID: 3979
			FuncCeiling,
			// Token: 0x04000F8C RID: 3980
			FuncRound,
			// Token: 0x04000F8D RID: 3981
			FuncUserDefined
		}
	}
}
