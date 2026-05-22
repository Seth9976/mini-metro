using System;
using System.Collections.Generic;
using MS.Internal.Xml.Cache;

namespace System.Xml.XPath
{
	/// <summary>Provides a fast, read-only, in-memory representation of an XML document by using the XPath data model.</summary>
	// Token: 0x020000E2 RID: 226
	public class XPathDocument
	{
		// Token: 0x17000322 RID: 802
		// (get) Token: 0x06000C3B RID: 3131 RVA: 0x00037490 File Offset: 0x00035690
		internal XmlNameTable NameTable
		{
			get
			{
				return this.nameTable;
			}
		}

		// Token: 0x17000323 RID: 803
		// (get) Token: 0x06000C3C RID: 3132 RVA: 0x00037498 File Offset: 0x00035698
		internal bool HasLineInfo
		{
			get
			{
				return this.hasLineInfo;
			}
		}

		// Token: 0x06000C3D RID: 3133 RVA: 0x000374A0 File Offset: 0x000356A0
		internal int GetXmlNamespaceNode(out XPathNode[] pageXmlNmsp)
		{
			pageXmlNmsp = this.pageXmlNmsp;
			return this.idxXmlNmsp;
		}

		// Token: 0x06000C3E RID: 3134 RVA: 0x000374B0 File Offset: 0x000356B0
		internal int LookupNamespaces(XPathNode[] pageElem, int idxElem, out XPathNode[] pageNmsp)
		{
			XPathNodeRef xpathNodeRef = new XPathNodeRef(pageElem, idxElem);
			if (this.mapNmsp == null || !this.mapNmsp.ContainsKey(xpathNodeRef))
			{
				pageNmsp = null;
				return 0;
			}
			xpathNodeRef = this.mapNmsp[xpathNodeRef];
			pageNmsp = xpathNodeRef.Page;
			return xpathNodeRef.Index;
		}

		// Token: 0x0400052D RID: 1325
		private XPathNode[] pageXmlNmsp;

		// Token: 0x0400052E RID: 1326
		private int idxXmlNmsp;

		// Token: 0x0400052F RID: 1327
		private XmlNameTable nameTable;

		// Token: 0x04000530 RID: 1328
		private bool hasLineInfo;

		// Token: 0x04000531 RID: 1329
		private Dictionary<XPathNodeRef, XPathNodeRef> mapNmsp;
	}
}
