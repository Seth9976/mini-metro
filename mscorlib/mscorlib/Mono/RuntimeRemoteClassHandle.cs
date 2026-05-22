using System;

namespace Mono
{
	// Token: 0x02000032 RID: 50
	internal struct RuntimeRemoteClassHandle
	{
		// Token: 0x17000005 RID: 5
		// (get) Token: 0x06000064 RID: 100 RVA: 0x000027DE File Offset: 0x000009DE
		internal unsafe RuntimeClassHandle ProxyClass
		{
			get
			{
				return new RuntimeClassHandle(this.value->proxy_class);
			}
		}

		// Token: 0x040000F7 RID: 247
		private unsafe RuntimeStructs.RemoteClass* value;
	}
}
