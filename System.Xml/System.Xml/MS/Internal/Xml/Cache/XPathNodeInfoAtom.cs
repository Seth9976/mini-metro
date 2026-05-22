using System;
using System.Xml.XPath;

namespace MS.Internal.Xml.Cache
{
	// Token: 0x020002E7 RID: 743
	internal sealed class XPathNodeInfoAtom
	{
		// Token: 0x1700088F RID: 2191
		// (get) Token: 0x0600222C RID: 8748 RVA: 0x000BC18C File Offset: 0x000BA38C
		public XPathNodePageInfo PageInfo
		{
			get
			{
				return this._pageInfo;
			}
		}

		// Token: 0x17000890 RID: 2192
		// (get) Token: 0x0600222D RID: 8749 RVA: 0x000BC194 File Offset: 0x000BA394
		public string LocalName
		{
			get
			{
				return this._localName;
			}
		}

		// Token: 0x17000891 RID: 2193
		// (get) Token: 0x0600222E RID: 8750 RVA: 0x000BC19C File Offset: 0x000BA39C
		public string NamespaceUri
		{
			get
			{
				return this._namespaceUri;
			}
		}

		// Token: 0x17000892 RID: 2194
		// (get) Token: 0x0600222F RID: 8751 RVA: 0x000BC1A4 File Offset: 0x000BA3A4
		public string Prefix
		{
			get
			{
				return this._prefix;
			}
		}

		// Token: 0x17000893 RID: 2195
		// (get) Token: 0x06002230 RID: 8752 RVA: 0x000BC1AC File Offset: 0x000BA3AC
		public XPathNode[] SiblingPage
		{
			get
			{
				return this._pageSibling;
			}
		}

		// Token: 0x17000894 RID: 2196
		// (get) Token: 0x06002231 RID: 8753 RVA: 0x000BC1B4 File Offset: 0x000BA3B4
		public XPathNode[] ParentPage
		{
			get
			{
				return this._pageParent;
			}
		}

		// Token: 0x17000895 RID: 2197
		// (get) Token: 0x06002232 RID: 8754 RVA: 0x000BC1BC File Offset: 0x000BA3BC
		public XPathDocument Document
		{
			get
			{
				return this._doc;
			}
		}

		// Token: 0x17000896 RID: 2198
		// (get) Token: 0x06002233 RID: 8755 RVA: 0x000BC1C4 File Offset: 0x000BA3C4
		public int LineNumberBase
		{
			get
			{
				return this._lineNumBase;
			}
		}

		// Token: 0x17000897 RID: 2199
		// (get) Token: 0x06002234 RID: 8756 RVA: 0x000BC1CC File Offset: 0x000BA3CC
		public int LinePositionBase
		{
			get
			{
				return this._linePosBase;
			}
		}

		// Token: 0x04000FF2 RID: 4082
		private string _localName;

		// Token: 0x04000FF3 RID: 4083
		private string _namespaceUri;

		// Token: 0x04000FF4 RID: 4084
		private string _prefix;

		// Token: 0x04000FF5 RID: 4085
		private XPathNode[] _pageParent;

		// Token: 0x04000FF6 RID: 4086
		private XPathNode[] _pageSibling;

		// Token: 0x04000FF7 RID: 4087
		private XPathDocument _doc;

		// Token: 0x04000FF8 RID: 4088
		private int _lineNumBase;

		// Token: 0x04000FF9 RID: 4089
		private int _linePosBase;

		// Token: 0x04000FFA RID: 4090
		private XPathNodePageInfo _pageInfo;
	}
}
