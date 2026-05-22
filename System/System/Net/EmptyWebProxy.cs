using System;

namespace System.Net
{
	// Token: 0x020004CB RID: 1227
	[Serializable]
	internal sealed class EmptyWebProxy : IAutoWebProxy, IWebProxy
	{
		// Token: 0x06001F89 RID: 8073 RVA: 0x000346B4 File Offset: 0x000328B4
		public Uri GetProxy(Uri uri)
		{
			return uri;
		}

		// Token: 0x06001F8A RID: 8074 RVA: 0x00003C98 File Offset: 0x00001E98
		public bool IsBypassed(Uri uri)
		{
			return true;
		}

		// Token: 0x17000681 RID: 1665
		// (get) Token: 0x06001F8B RID: 8075 RVA: 0x0007DACC File Offset: 0x0007BCCC
		// (set) Token: 0x06001F8C RID: 8076 RVA: 0x0007DAD4 File Offset: 0x0007BCD4
		public ICredentials Credentials
		{
			get
			{
				return this.m_credentials;
			}
			set
			{
				this.m_credentials = value;
			}
		}

		// Token: 0x06001F8D RID: 8077 RVA: 0x0007DADD File Offset: 0x0007BCDD
		ProxyChain IAutoWebProxy.GetProxies(Uri destination)
		{
			return new DirectProxy(destination);
		}

		// Token: 0x04001421 RID: 5153
		[NonSerialized]
		private ICredentials m_credentials;
	}
}
