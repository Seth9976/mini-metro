using System;

namespace MS.Internal.Xml.Cache
{
	// Token: 0x020002E6 RID: 742
	internal sealed class XPathNodePageInfo
	{
		// Token: 0x1700088C RID: 2188
		// (get) Token: 0x06002229 RID: 8745 RVA: 0x000BC174 File Offset: 0x000BA374
		public int PageNumber
		{
			get
			{
				return this._pageNum;
			}
		}

		// Token: 0x1700088D RID: 2189
		// (get) Token: 0x0600222A RID: 8746 RVA: 0x000BC17C File Offset: 0x000BA37C
		public int NodeCount
		{
			get
			{
				return this._nodeCount;
			}
		}

		// Token: 0x1700088E RID: 2190
		// (get) Token: 0x0600222B RID: 8747 RVA: 0x000BC184 File Offset: 0x000BA384
		public XPathNode[] NextPage
		{
			get
			{
				return this._pageNext;
			}
		}

		// Token: 0x04000FEF RID: 4079
		private int _pageNum;

		// Token: 0x04000FF0 RID: 4080
		private int _nodeCount;

		// Token: 0x04000FF1 RID: 4081
		private XPathNode[] _pageNext;
	}
}
