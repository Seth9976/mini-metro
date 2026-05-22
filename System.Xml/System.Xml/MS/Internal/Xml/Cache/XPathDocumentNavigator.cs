using System;
using System.Text;
using System.Xml;
using System.Xml.XPath;

namespace MS.Internal.Xml.Cache
{
	// Token: 0x020002E2 RID: 738
	internal sealed class XPathDocumentNavigator : XPathNavigator, IXmlLineInfo
	{
		// Token: 0x060021FD RID: 8701 RVA: 0x000BBA31 File Offset: 0x000B9C31
		public XPathDocumentNavigator(XPathNode[] pageCurrent, int idxCurrent, XPathNode[] pageParent, int idxParent)
		{
			this._pageCurrent = pageCurrent;
			this._pageParent = pageParent;
			this._idxCurrent = idxCurrent;
			this._idxParent = idxParent;
		}

		// Token: 0x17000872 RID: 2162
		// (get) Token: 0x060021FE RID: 8702 RVA: 0x000BBA58 File Offset: 0x000B9C58
		public override string Value
		{
			get
			{
				string value = this._pageCurrent[this._idxCurrent].Value;
				if (value != null)
				{
					return value;
				}
				if (this._idxParent != 0)
				{
					return this._pageParent[this._idxParent].Value;
				}
				string text = string.Empty;
				StringBuilder stringBuilder = null;
				XPathNode[] pageCurrent;
				XPathNode[] array = (pageCurrent = this._pageCurrent);
				int idxCurrent;
				int num = (idxCurrent = this._idxCurrent);
				if (!XPathNodeHelper.GetNonDescendant(ref array, ref num))
				{
					array = null;
					num = 0;
				}
				while (XPathNodeHelper.GetTextFollowing(ref pageCurrent, ref idxCurrent, array, num))
				{
					if (text.Length == 0)
					{
						text = pageCurrent[idxCurrent].Value;
					}
					else
					{
						if (stringBuilder == null)
						{
							stringBuilder = new StringBuilder();
							stringBuilder.Append(text);
						}
						stringBuilder.Append(pageCurrent[idxCurrent].Value);
					}
				}
				if (stringBuilder == null)
				{
					return text;
				}
				return stringBuilder.ToString();
			}
		}

		// Token: 0x060021FF RID: 8703 RVA: 0x000BBB2D File Offset: 0x000B9D2D
		public override XPathNavigator Clone()
		{
			return new XPathDocumentNavigator(this._pageCurrent, this._idxCurrent, this._pageParent, this._idxParent);
		}

		// Token: 0x17000873 RID: 2163
		// (get) Token: 0x06002200 RID: 8704 RVA: 0x000BBB4C File Offset: 0x000B9D4C
		public override XPathNodeType NodeType
		{
			get
			{
				return this._pageCurrent[this._idxCurrent].NodeType;
			}
		}

		// Token: 0x17000874 RID: 2164
		// (get) Token: 0x06002201 RID: 8705 RVA: 0x000BBB64 File Offset: 0x000B9D64
		public override string LocalName
		{
			get
			{
				return this._pageCurrent[this._idxCurrent].LocalName;
			}
		}

		// Token: 0x17000875 RID: 2165
		// (get) Token: 0x06002202 RID: 8706 RVA: 0x000BBB7C File Offset: 0x000B9D7C
		public override string NamespaceURI
		{
			get
			{
				return this._pageCurrent[this._idxCurrent].NamespaceUri;
			}
		}

		// Token: 0x17000876 RID: 2166
		// (get) Token: 0x06002203 RID: 8707 RVA: 0x000BBB94 File Offset: 0x000B9D94
		public override string Prefix
		{
			get
			{
				return this._pageCurrent[this._idxCurrent].Prefix;
			}
		}

		// Token: 0x17000877 RID: 2167
		// (get) Token: 0x06002204 RID: 8708 RVA: 0x000BBBAC File Offset: 0x000B9DAC
		public override XmlNameTable NameTable
		{
			get
			{
				return this._pageCurrent[this._idxCurrent].Document.NameTable;
			}
		}

		// Token: 0x06002205 RID: 8709 RVA: 0x000BBBCC File Offset: 0x000B9DCC
		public override bool MoveToFirstNamespace(XPathNamespaceScope namespaceScope)
		{
			XPathNode[] array;
			int num;
			if (namespaceScope == XPathNamespaceScope.Local)
			{
				num = XPathNodeHelper.GetLocalNamespaces(this._pageCurrent, this._idxCurrent, out array);
			}
			else
			{
				num = XPathNodeHelper.GetInScopeNamespaces(this._pageCurrent, this._idxCurrent, out array);
			}
			while (num != 0)
			{
				if (namespaceScope != XPathNamespaceScope.ExcludeXml || !array[num].IsXmlNamespaceNode)
				{
					this._pageParent = this._pageCurrent;
					this._idxParent = this._idxCurrent;
					this._pageCurrent = array;
					this._idxCurrent = num;
					return true;
				}
				num = array[num].GetSibling(out array);
			}
			return false;
		}

		// Token: 0x06002206 RID: 8710 RVA: 0x000BBC58 File Offset: 0x000B9E58
		public override bool MoveToNextNamespace(XPathNamespaceScope scope)
		{
			XPathNode[] pageCurrent = this._pageCurrent;
			int num = this._idxCurrent;
			if (pageCurrent[num].NodeType != XPathNodeType.Namespace)
			{
				return false;
			}
			for (;;)
			{
				num = pageCurrent[num].GetSibling(out pageCurrent);
				if (num == 0)
				{
					break;
				}
				if (scope != XPathNamespaceScope.ExcludeXml)
				{
					goto Block_3;
				}
				if (!pageCurrent[num].IsXmlNamespaceNode)
				{
					goto IL_006A;
				}
			}
			return false;
			Block_3:
			XPathNode[] array;
			if (scope == XPathNamespaceScope.Local && (pageCurrent[num].GetParent(out array) != this._idxParent || array != this._pageParent))
			{
				return false;
			}
			IL_006A:
			this._pageCurrent = pageCurrent;
			this._idxCurrent = num;
			return true;
		}

		// Token: 0x06002207 RID: 8711 RVA: 0x000BBCE0 File Offset: 0x000B9EE0
		public override bool MoveToParent()
		{
			if (this._idxParent != 0)
			{
				this._pageCurrent = this._pageParent;
				this._idxCurrent = this._idxParent;
				this._pageParent = null;
				this._idxParent = 0;
				return true;
			}
			return XPathNodeHelper.GetParent(ref this._pageCurrent, ref this._idxCurrent);
		}

		// Token: 0x06002208 RID: 8712 RVA: 0x000BBD30 File Offset: 0x000B9F30
		public override bool IsSamePosition(XPathNavigator other)
		{
			XPathDocumentNavigator xpathDocumentNavigator = other as XPathDocumentNavigator;
			return xpathDocumentNavigator != null && (this._idxCurrent == xpathDocumentNavigator._idxCurrent && this._pageCurrent == xpathDocumentNavigator._pageCurrent && this._idxParent == xpathDocumentNavigator._idxParent) && this._pageParent == xpathDocumentNavigator._pageParent;
		}

		// Token: 0x17000878 RID: 2168
		// (get) Token: 0x06002209 RID: 8713 RVA: 0x00037B81 File Offset: 0x00035D81
		public override object UnderlyingObject
		{
			get
			{
				return this.Clone();
			}
		}

		// Token: 0x0600220A RID: 8714 RVA: 0x000BBD83 File Offset: 0x000B9F83
		public bool HasLineInfo()
		{
			return this._pageCurrent[this._idxCurrent].Document.HasLineInfo;
		}

		// Token: 0x17000879 RID: 2169
		// (get) Token: 0x0600220B RID: 8715 RVA: 0x000BBDA0 File Offset: 0x000B9FA0
		public int LineNumber
		{
			get
			{
				if (this._idxParent != 0 && this.NodeType == XPathNodeType.Text)
				{
					return this._pageParent[this._idxParent].LineNumber;
				}
				return this._pageCurrent[this._idxCurrent].LineNumber;
			}
		}

		// Token: 0x1700087A RID: 2170
		// (get) Token: 0x0600220C RID: 8716 RVA: 0x000BBDE0 File Offset: 0x000B9FE0
		public int LinePosition
		{
			get
			{
				if (this._idxParent != 0 && this.NodeType == XPathNodeType.Text)
				{
					return this._pageParent[this._idxParent].CollapsedLinePosition;
				}
				return this._pageCurrent[this._idxCurrent].LinePosition;
			}
		}

		// Token: 0x0600220D RID: 8717 RVA: 0x000BBE20 File Offset: 0x000BA020
		public int GetPositionHashCode()
		{
			return this._idxCurrent ^ this._idxParent;
		}

		// Token: 0x04000FE2 RID: 4066
		private XPathNode[] _pageCurrent;

		// Token: 0x04000FE3 RID: 4067
		private XPathNode[] _pageParent;

		// Token: 0x04000FE4 RID: 4068
		private int _idxCurrent;

		// Token: 0x04000FE5 RID: 4069
		private int _idxParent;
	}
}
