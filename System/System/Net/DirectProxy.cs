using System;

namespace System.Net
{
	// Token: 0x020004BA RID: 1210
	internal class DirectProxy : ProxyChain
	{
		// Token: 0x06001F3B RID: 7995 RVA: 0x0007C736 File Offset: 0x0007A936
		internal DirectProxy(Uri destination)
			: base(destination)
		{
		}

		// Token: 0x06001F3C RID: 7996 RVA: 0x0007C73F File Offset: 0x0007A93F
		protected override bool GetNextProxy(out Uri proxy)
		{
			proxy = null;
			if (this.m_ProxyRetrieved)
			{
				return false;
			}
			this.m_ProxyRetrieved = true;
			return true;
		}

		// Token: 0x040013F0 RID: 5104
		private bool m_ProxyRetrieved;
	}
}
