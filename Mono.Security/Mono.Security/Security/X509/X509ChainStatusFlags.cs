using System;

namespace Mono.Security.X509
{
	// Token: 0x02000022 RID: 34
	[Flags]
	[Serializable]
	public enum X509ChainStatusFlags
	{
		// Token: 0x040000A5 RID: 165
		InvalidBasicConstraints = 1024,
		// Token: 0x040000A6 RID: 166
		NoError = 0,
		// Token: 0x040000A7 RID: 167
		NotSignatureValid = 8,
		// Token: 0x040000A8 RID: 168
		NotTimeNested = 2,
		// Token: 0x040000A9 RID: 169
		NotTimeValid = 1,
		// Token: 0x040000AA RID: 170
		PartialChain = 65536,
		// Token: 0x040000AB RID: 171
		UntrustedRoot = 32
	}
}
