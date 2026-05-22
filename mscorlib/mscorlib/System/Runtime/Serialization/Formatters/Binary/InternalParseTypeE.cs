using System;

namespace System.Runtime.Serialization.Formatters.Binary
{
	// Token: 0x020004DF RID: 1247
	internal enum InternalParseTypeE
	{
		// Token: 0x040013E1 RID: 5089
		Empty,
		// Token: 0x040013E2 RID: 5090
		SerializedStreamHeader,
		// Token: 0x040013E3 RID: 5091
		Object,
		// Token: 0x040013E4 RID: 5092
		Member,
		// Token: 0x040013E5 RID: 5093
		ObjectEnd,
		// Token: 0x040013E6 RID: 5094
		MemberEnd,
		// Token: 0x040013E7 RID: 5095
		Headers,
		// Token: 0x040013E8 RID: 5096
		HeadersEnd,
		// Token: 0x040013E9 RID: 5097
		SerializedStreamHeaderEnd,
		// Token: 0x040013EA RID: 5098
		Envelope,
		// Token: 0x040013EB RID: 5099
		EnvelopeEnd,
		// Token: 0x040013EC RID: 5100
		Body,
		// Token: 0x040013ED RID: 5101
		BodyEnd
	}
}
