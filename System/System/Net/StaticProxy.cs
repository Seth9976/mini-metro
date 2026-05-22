using System;

namespace System.Net
{
	// Token: 0x020004BB RID: 1211
	internal class StaticProxy : ProxyChain
	{
		// Token: 0x06001F3D RID: 7997 RVA: 0x0007C756 File Offset: 0x0007A956
		internal StaticProxy(Uri destination, Uri proxy)
			: base(destination)
		{
			if (proxy == null)
			{
				throw new ArgumentNullException("proxy");
			}
			this.m_Proxy = proxy;
		}

		// Token: 0x06001F3E RID: 7998 RVA: 0x0007C77A File Offset: 0x0007A97A
		protected override bool GetNextProxy(out Uri proxy)
		{
			proxy = this.m_Proxy;
			if (proxy == null)
			{
				return false;
			}
			this.m_Proxy = null;
			return true;
		}

		// Token: 0x040013F1 RID: 5105
		private Uri m_Proxy;
	}
}
