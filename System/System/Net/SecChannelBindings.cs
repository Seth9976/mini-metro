using System;
using System.Runtime.InteropServices;

namespace System.Net
{
	// Token: 0x02000472 RID: 1138
	[StructLayout(0)]
	internal class SecChannelBindings
	{
		// Token: 0x04001245 RID: 4677
		internal int dwInitiatorAddrType;

		// Token: 0x04001246 RID: 4678
		internal int cbInitiatorLength;

		// Token: 0x04001247 RID: 4679
		internal int dwInitiatorOffset;

		// Token: 0x04001248 RID: 4680
		internal int dwAcceptorAddrType;

		// Token: 0x04001249 RID: 4681
		internal int cbAcceptorLength;

		// Token: 0x0400124A RID: 4682
		internal int dwAcceptorOffset;

		// Token: 0x0400124B RID: 4683
		internal int cbApplicationDataLength;

		// Token: 0x0400124C RID: 4684
		internal int dwApplicationDataOffset;
	}
}
