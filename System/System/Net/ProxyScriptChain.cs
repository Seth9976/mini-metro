using System;

namespace System.Net
{
	// Token: 0x020004B9 RID: 1209
	internal class ProxyScriptChain : ProxyChain
	{
		// Token: 0x06001F38 RID: 7992 RVA: 0x0007C684 File Offset: 0x0007A884
		internal ProxyScriptChain(WebProxy proxy, Uri destination)
			: base(destination)
		{
			this.m_Proxy = proxy;
		}

		// Token: 0x06001F39 RID: 7993 RVA: 0x0007C694 File Offset: 0x0007A894
		protected override bool GetNextProxy(out Uri proxy)
		{
			if (this.m_CurrentIndex < 0)
			{
				proxy = null;
				return false;
			}
			if (this.m_CurrentIndex == 0)
			{
				this.m_ScriptProxies = this.m_Proxy.GetProxiesAuto(base.Destination, ref this.m_SyncStatus);
			}
			if (this.m_ScriptProxies == null || this.m_CurrentIndex >= this.m_ScriptProxies.Length)
			{
				proxy = this.m_Proxy.GetProxyAutoFailover(base.Destination);
				this.m_CurrentIndex = -1;
				return true;
			}
			Uri[] scriptProxies = this.m_ScriptProxies;
			int currentIndex = this.m_CurrentIndex;
			this.m_CurrentIndex = currentIndex + 1;
			proxy = scriptProxies[currentIndex];
			return true;
		}

		// Token: 0x06001F3A RID: 7994 RVA: 0x0007C723 File Offset: 0x0007A923
		internal override void Abort()
		{
			this.m_Proxy.AbortGetProxiesAuto(ref this.m_SyncStatus);
		}

		// Token: 0x040013EC RID: 5100
		private WebProxy m_Proxy;

		// Token: 0x040013ED RID: 5101
		private Uri[] m_ScriptProxies;

		// Token: 0x040013EE RID: 5102
		private int m_CurrentIndex;

		// Token: 0x040013EF RID: 5103
		private int m_SyncStatus;
	}
}
