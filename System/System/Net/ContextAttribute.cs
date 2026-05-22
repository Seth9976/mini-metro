using System;

namespace System.Net
{
	// Token: 0x02000469 RID: 1129
	internal enum ContextAttribute
	{
		// Token: 0x040011DD RID: 4573
		Sizes,
		// Token: 0x040011DE RID: 4574
		Names,
		// Token: 0x040011DF RID: 4575
		Lifespan,
		// Token: 0x040011E0 RID: 4576
		DceInfo,
		// Token: 0x040011E1 RID: 4577
		StreamSizes,
		// Token: 0x040011E2 RID: 4578
		Authority = 6,
		// Token: 0x040011E3 RID: 4579
		PackageInfo = 10,
		// Token: 0x040011E4 RID: 4580
		NegotiationInfo = 12,
		// Token: 0x040011E5 RID: 4581
		UniqueBindings = 25,
		// Token: 0x040011E6 RID: 4582
		EndpointBindings,
		// Token: 0x040011E7 RID: 4583
		ClientSpecifiedSpn,
		// Token: 0x040011E8 RID: 4584
		RemoteCertificate = 83,
		// Token: 0x040011E9 RID: 4585
		LocalCertificate,
		// Token: 0x040011EA RID: 4586
		RootStore,
		// Token: 0x040011EB RID: 4587
		IssuerListInfoEx = 89,
		// Token: 0x040011EC RID: 4588
		ConnectionInfo,
		// Token: 0x040011ED RID: 4589
		UiInfo = 104
	}
}
