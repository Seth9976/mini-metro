using System;

namespace MS.Internal.Xml.Cache
{
	// Token: 0x020002E4 RID: 740
	internal struct XPathNodeRef
	{
		// Token: 0x0600221F RID: 8735 RVA: 0x000BBF62 File Offset: 0x000BA162
		public XPathNodeRef(XPathNode[] page, int idx)
		{
			this._page = page;
			this._idx = idx;
		}

		// Token: 0x1700088A RID: 2186
		// (get) Token: 0x06002220 RID: 8736 RVA: 0x000BBF72 File Offset: 0x000BA172
		public XPathNode[] Page
		{
			get
			{
				return this._page;
			}
		}

		// Token: 0x1700088B RID: 2187
		// (get) Token: 0x06002221 RID: 8737 RVA: 0x000BBF7A File Offset: 0x000BA17A
		public int Index
		{
			get
			{
				return this._idx;
			}
		}

		// Token: 0x06002222 RID: 8738 RVA: 0x000BBF82 File Offset: 0x000BA182
		public override int GetHashCode()
		{
			return XPathNodeHelper.GetLocation(this._page, this._idx);
		}

		// Token: 0x04000FED RID: 4077
		private XPathNode[] _page;

		// Token: 0x04000FEE RID: 4078
		private int _idx;
	}
}
