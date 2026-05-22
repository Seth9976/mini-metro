using System;

namespace System.Net
{
	// Token: 0x020004D6 RID: 1238
	internal struct HeaderVariantInfo
	{
		// Token: 0x06001FF4 RID: 8180 RVA: 0x0007FBA5 File Offset: 0x0007DDA5
		internal HeaderVariantInfo(string name, CookieVariant variant)
		{
			this.m_name = name;
			this.m_variant = variant;
		}

		// Token: 0x170006A8 RID: 1704
		// (get) Token: 0x06001FF5 RID: 8181 RVA: 0x0007FBB5 File Offset: 0x0007DDB5
		internal string Name
		{
			get
			{
				return this.m_name;
			}
		}

		// Token: 0x170006A9 RID: 1705
		// (get) Token: 0x06001FF6 RID: 8182 RVA: 0x0007FBBD File Offset: 0x0007DDBD
		internal CookieVariant Variant
		{
			get
			{
				return this.m_variant;
			}
		}

		// Token: 0x04001484 RID: 5252
		private string m_name;

		// Token: 0x04001485 RID: 5253
		private CookieVariant m_variant;
	}
}
