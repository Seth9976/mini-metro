using System;

namespace Mono.Net.Dns
{
	// Token: 0x020000A1 RID: 161
	internal enum ResolverError
	{
		// Token: 0x040002BF RID: 703
		NoError,
		// Token: 0x040002C0 RID: 704
		FormatError,
		// Token: 0x040002C1 RID: 705
		ServerFailure,
		// Token: 0x040002C2 RID: 706
		NameError,
		// Token: 0x040002C3 RID: 707
		NotImplemented,
		// Token: 0x040002C4 RID: 708
		Refused,
		// Token: 0x040002C5 RID: 709
		ResponseHeaderError,
		// Token: 0x040002C6 RID: 710
		ResponseFormatError,
		// Token: 0x040002C7 RID: 711
		Timeout
	}
}
