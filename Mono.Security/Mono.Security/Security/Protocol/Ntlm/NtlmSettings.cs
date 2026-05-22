using System;

namespace Mono.Security.Protocol.Ntlm
{
	// Token: 0x02000046 RID: 70
	public static class NtlmSettings
	{
		// Token: 0x17000087 RID: 135
		// (get) Token: 0x060001F9 RID: 505 RVA: 0x0000CDCE File Offset: 0x0000AFCE
		public static NtlmAuthLevel DefaultAuthLevel
		{
			get
			{
				return NtlmSettings.defaultAuthLevel;
			}
		}

		// Token: 0x040000F9 RID: 249
		private static NtlmAuthLevel defaultAuthLevel = NtlmAuthLevel.LM_and_NTLM_and_try_NTLMv2_Session;
	}
}
