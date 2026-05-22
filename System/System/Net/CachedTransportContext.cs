using System;
using System.Security.Authentication.ExtendedProtection;

namespace System.Net
{
	// Token: 0x02000487 RID: 1159
	internal class CachedTransportContext : TransportContext
	{
		// Token: 0x06001DB0 RID: 7600 RVA: 0x000762A5 File Offset: 0x000744A5
		internal CachedTransportContext(ChannelBinding binding)
		{
			this.binding = binding;
		}

		// Token: 0x06001DB1 RID: 7601 RVA: 0x000762B4 File Offset: 0x000744B4
		public override ChannelBinding GetChannelBinding(ChannelBindingKind kind)
		{
			if (kind != ChannelBindingKind.Endpoint)
			{
				return null;
			}
			return this.binding;
		}

		// Token: 0x040012D0 RID: 4816
		private ChannelBinding binding;
	}
}
