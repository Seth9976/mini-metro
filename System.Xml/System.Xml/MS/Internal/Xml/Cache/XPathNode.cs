using System;
using System.Xml.XPath;

namespace MS.Internal.Xml.Cache
{
	// Token: 0x020002E3 RID: 739
	internal struct XPathNode
	{
		// Token: 0x1700087B RID: 2171
		// (get) Token: 0x0600220E RID: 8718 RVA: 0x000BBE2F File Offset: 0x000BA02F
		public XPathNodeType NodeType
		{
			get
			{
				return (XPathNodeType)(this._props & 15U);
			}
		}

		// Token: 0x1700087C RID: 2172
		// (get) Token: 0x0600220F RID: 8719 RVA: 0x000BBE3A File Offset: 0x000BA03A
		public string Prefix
		{
			get
			{
				return this._info.Prefix;
			}
		}

		// Token: 0x1700087D RID: 2173
		// (get) Token: 0x06002210 RID: 8720 RVA: 0x000BBE47 File Offset: 0x000BA047
		public string LocalName
		{
			get
			{
				return this._info.LocalName;
			}
		}

		// Token: 0x1700087E RID: 2174
		// (get) Token: 0x06002211 RID: 8721 RVA: 0x000BBE54 File Offset: 0x000BA054
		public string NamespaceUri
		{
			get
			{
				return this._info.NamespaceUri;
			}
		}

		// Token: 0x1700087F RID: 2175
		// (get) Token: 0x06002212 RID: 8722 RVA: 0x000BBE61 File Offset: 0x000BA061
		public XPathDocument Document
		{
			get
			{
				return this._info.Document;
			}
		}

		// Token: 0x17000880 RID: 2176
		// (get) Token: 0x06002213 RID: 8723 RVA: 0x000BBE6E File Offset: 0x000BA06E
		public int LineNumber
		{
			get
			{
				return this._info.LineNumberBase + (int)((this._props & 16776192U) >> 10);
			}
		}

		// Token: 0x17000881 RID: 2177
		// (get) Token: 0x06002214 RID: 8724 RVA: 0x000BBE8B File Offset: 0x000BA08B
		public int LinePosition
		{
			get
			{
				return this._info.LinePositionBase + (int)this._posOffset;
			}
		}

		// Token: 0x17000882 RID: 2178
		// (get) Token: 0x06002215 RID: 8725 RVA: 0x000BBE9F File Offset: 0x000BA09F
		public int CollapsedLinePosition
		{
			get
			{
				return this.LinePosition + (int)(this._props >> 24);
			}
		}

		// Token: 0x17000883 RID: 2179
		// (get) Token: 0x06002216 RID: 8726 RVA: 0x000BBEB1 File Offset: 0x000BA0B1
		public XPathNodePageInfo PageInfo
		{
			get
			{
				return this._info.PageInfo;
			}
		}

		// Token: 0x06002217 RID: 8727 RVA: 0x000BBEBE File Offset: 0x000BA0BE
		public int GetParent(out XPathNode[] pageNode)
		{
			pageNode = this._info.ParentPage;
			return (int)this._idxParent;
		}

		// Token: 0x06002218 RID: 8728 RVA: 0x000BBED3 File Offset: 0x000BA0D3
		public int GetSibling(out XPathNode[] pageNode)
		{
			pageNode = this._info.SiblingPage;
			return (int)this._idxSibling;
		}

		// Token: 0x17000884 RID: 2180
		// (get) Token: 0x06002219 RID: 8729 RVA: 0x000BBEE8 File Offset: 0x000BA0E8
		public bool IsXmlNamespaceNode
		{
			get
			{
				string localName = this._info.LocalName;
				return this.NodeType == XPathNodeType.Namespace && localName.Length == 3 && localName == "xml";
			}
		}

		// Token: 0x17000885 RID: 2181
		// (get) Token: 0x0600221A RID: 8730 RVA: 0x000BBF20 File Offset: 0x000BA120
		public bool HasSibling
		{
			get
			{
				return this._idxSibling > 0;
			}
		}

		// Token: 0x17000886 RID: 2182
		// (get) Token: 0x0600221B RID: 8731 RVA: 0x000BBF2B File Offset: 0x000BA12B
		public bool HasCollapsedText
		{
			get
			{
				return (this._props & 128U) > 0U;
			}
		}

		// Token: 0x17000887 RID: 2183
		// (get) Token: 0x0600221C RID: 8732 RVA: 0x000BBF3C File Offset: 0x000BA13C
		public bool IsText
		{
			get
			{
				return XPathNavigator.IsText(this.NodeType);
			}
		}

		// Token: 0x17000888 RID: 2184
		// (get) Token: 0x0600221D RID: 8733 RVA: 0x000BBF49 File Offset: 0x000BA149
		public bool HasNamespaceDecls
		{
			get
			{
				return (this._props & 512U) > 0U;
			}
		}

		// Token: 0x17000889 RID: 2185
		// (get) Token: 0x0600221E RID: 8734 RVA: 0x000BBF5A File Offset: 0x000BA15A
		public string Value
		{
			get
			{
				return this._value;
			}
		}

		// Token: 0x04000FE6 RID: 4070
		private XPathNodeInfoAtom _info;

		// Token: 0x04000FE7 RID: 4071
		private ushort _idxSibling;

		// Token: 0x04000FE8 RID: 4072
		private ushort _idxParent;

		// Token: 0x04000FE9 RID: 4073
		private ushort _idxSimilar;

		// Token: 0x04000FEA RID: 4074
		private ushort _posOffset;

		// Token: 0x04000FEB RID: 4075
		private uint _props;

		// Token: 0x04000FEC RID: 4076
		private string _value;
	}
}
