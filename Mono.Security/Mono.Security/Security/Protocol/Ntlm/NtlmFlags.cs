using System;

namespace Mono.Security.Protocol.Ntlm
{
	// Token: 0x02000045 RID: 69
	[Flags]
	public enum NtlmFlags
	{
		// Token: 0x040000EF RID: 239
		NegotiateUnicode = 1,
		// Token: 0x040000F0 RID: 240
		NegotiateOem = 2,
		// Token: 0x040000F1 RID: 241
		RequestTarget = 4,
		// Token: 0x040000F2 RID: 242
		NegotiateNtlm = 512,
		// Token: 0x040000F3 RID: 243
		NegotiateDomainSupplied = 4096,
		// Token: 0x040000F4 RID: 244
		NegotiateWorkstationSupplied = 8192,
		// Token: 0x040000F5 RID: 245
		NegotiateAlwaysSign = 32768,
		// Token: 0x040000F6 RID: 246
		NegotiateNtlm2Key = 524288,
		// Token: 0x040000F7 RID: 247
		Negotiate128 = 536870912,
		// Token: 0x040000F8 RID: 248
		Negotiate56 = -2147483648
	}
}
