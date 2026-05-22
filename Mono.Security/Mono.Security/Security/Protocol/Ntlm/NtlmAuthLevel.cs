using System;

namespace Mono.Security.Protocol.Ntlm
{
	// Token: 0x02000044 RID: 68
	public enum NtlmAuthLevel
	{
		// Token: 0x040000EA RID: 234
		LM_and_NTLM,
		// Token: 0x040000EB RID: 235
		LM_and_NTLM_and_try_NTLMv2_Session,
		// Token: 0x040000EC RID: 236
		NTLM_only,
		// Token: 0x040000ED RID: 237
		NTLMv2_only
	}
}
