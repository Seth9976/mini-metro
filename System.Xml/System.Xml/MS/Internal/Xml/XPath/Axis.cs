using System;
using System.Xml.XPath;

namespace MS.Internal.Xml.XPath
{
	// Token: 0x020002D3 RID: 723
	internal class Axis : AstNode
	{
		// Token: 0x060021A1 RID: 8609 RVA: 0x000BA239 File Offset: 0x000B8439
		public Axis(Axis.AxisType axisType, AstNode input, string prefix, string name, XPathNodeType nodetype)
		{
			this._axisType = axisType;
			this._input = input;
			this._prefix = prefix;
			this._name = name;
			this._nodeType = nodetype;
		}

		// Token: 0x060021A2 RID: 8610 RVA: 0x000BA271 File Offset: 0x000B8471
		public Axis(Axis.AxisType axisType, AstNode input)
			: this(axisType, input, string.Empty, string.Empty, XPathNodeType.All)
		{
			this.abbrAxis = true;
		}

		// Token: 0x1700084F RID: 2127
		// (get) Token: 0x060021A3 RID: 8611 RVA: 0x00004CFD File Offset: 0x00002EFD
		public override AstNode.AstType Type
		{
			get
			{
				return AstNode.AstType.Axis;
			}
		}

		// Token: 0x17000850 RID: 2128
		// (get) Token: 0x060021A4 RID: 8612 RVA: 0x0002D927 File Offset: 0x0002BB27
		public override XPathResultType ReturnType
		{
			get
			{
				return XPathResultType.NodeSet;
			}
		}

		// Token: 0x17000851 RID: 2129
		// (get) Token: 0x060021A5 RID: 8613 RVA: 0x000BA28E File Offset: 0x000B848E
		// (set) Token: 0x060021A6 RID: 8614 RVA: 0x000BA296 File Offset: 0x000B8496
		public AstNode Input
		{
			get
			{
				return this._input;
			}
			set
			{
				this._input = value;
			}
		}

		// Token: 0x17000852 RID: 2130
		// (get) Token: 0x060021A7 RID: 8615 RVA: 0x000BA29F File Offset: 0x000B849F
		public string Prefix
		{
			get
			{
				return this._prefix;
			}
		}

		// Token: 0x17000853 RID: 2131
		// (get) Token: 0x060021A8 RID: 8616 RVA: 0x000BA2A7 File Offset: 0x000B84A7
		public string Name
		{
			get
			{
				return this._name;
			}
		}

		// Token: 0x17000854 RID: 2132
		// (get) Token: 0x060021A9 RID: 8617 RVA: 0x000BA2AF File Offset: 0x000B84AF
		public XPathNodeType NodeType
		{
			get
			{
				return this._nodeType;
			}
		}

		// Token: 0x17000855 RID: 2133
		// (get) Token: 0x060021AA RID: 8618 RVA: 0x000BA2B7 File Offset: 0x000B84B7
		public Axis.AxisType TypeOfAxis
		{
			get
			{
				return this._axisType;
			}
		}

		// Token: 0x17000856 RID: 2134
		// (get) Token: 0x060021AB RID: 8619 RVA: 0x000BA2BF File Offset: 0x000B84BF
		public bool AbbrAxis
		{
			get
			{
				return this.abbrAxis;
			}
		}

		// Token: 0x17000857 RID: 2135
		// (get) Token: 0x060021AC RID: 8620 RVA: 0x000BA2C7 File Offset: 0x000B84C7
		// (set) Token: 0x060021AD RID: 8621 RVA: 0x000BA2CF File Offset: 0x000B84CF
		public string Urn
		{
			get
			{
				return this._urn;
			}
			set
			{
				this._urn = value;
			}
		}

		// Token: 0x04000F54 RID: 3924
		private Axis.AxisType _axisType;

		// Token: 0x04000F55 RID: 3925
		private AstNode _input;

		// Token: 0x04000F56 RID: 3926
		private string _prefix;

		// Token: 0x04000F57 RID: 3927
		private string _name;

		// Token: 0x04000F58 RID: 3928
		private XPathNodeType _nodeType;

		// Token: 0x04000F59 RID: 3929
		protected bool abbrAxis;

		// Token: 0x04000F5A RID: 3930
		private string _urn = string.Empty;

		// Token: 0x020002D4 RID: 724
		public enum AxisType
		{
			// Token: 0x04000F5C RID: 3932
			Ancestor,
			// Token: 0x04000F5D RID: 3933
			AncestorOrSelf,
			// Token: 0x04000F5E RID: 3934
			Attribute,
			// Token: 0x04000F5F RID: 3935
			Child,
			// Token: 0x04000F60 RID: 3936
			Descendant,
			// Token: 0x04000F61 RID: 3937
			DescendantOrSelf,
			// Token: 0x04000F62 RID: 3938
			Following,
			// Token: 0x04000F63 RID: 3939
			FollowingSibling,
			// Token: 0x04000F64 RID: 3940
			Namespace,
			// Token: 0x04000F65 RID: 3941
			Parent,
			// Token: 0x04000F66 RID: 3942
			Preceding,
			// Token: 0x04000F67 RID: 3943
			PrecedingSibling,
			// Token: 0x04000F68 RID: 3944
			Self,
			// Token: 0x04000F69 RID: 3945
			None
		}
	}
}
