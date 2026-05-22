using System;

namespace System.Net
{
	// Token: 0x0200052D RID: 1325
	internal class NetConfig : ICloneable
	{
		// Token: 0x06002388 RID: 9096 RVA: 0x0008E3EE File Offset: 0x0008C5EE
		internal NetConfig()
		{
		}

		// Token: 0x06002389 RID: 9097 RVA: 0x0008E3FE File Offset: 0x0008C5FE
		object ICloneable.Clone()
		{
			return base.MemberwiseClone();
		}

		// Token: 0x0400166B RID: 5739
		internal bool ipv6Enabled;

		// Token: 0x0400166C RID: 5740
		internal int MaxResponseHeadersLength = 64;
	}
}
