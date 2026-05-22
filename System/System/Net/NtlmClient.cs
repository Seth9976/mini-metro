using System;
using Mono.Http;

namespace System.Net
{
	// Token: 0x0200052E RID: 1326
	internal class NtlmClient : IAuthenticationModule
	{
		// Token: 0x0600238A RID: 9098 RVA: 0x0008E406 File Offset: 0x0008C606
		public NtlmClient()
		{
			this.authObject = new NtlmClient();
		}

		// Token: 0x0600238B RID: 9099 RVA: 0x0008E419 File Offset: 0x0008C619
		public Authorization Authenticate(string challenge, WebRequest webRequest, ICredentials credentials)
		{
			if (this.authObject == null)
			{
				return null;
			}
			return this.authObject.Authenticate(challenge, webRequest, credentials);
		}

		// Token: 0x0600238C RID: 9100 RVA: 0x00002882 File Offset: 0x00000A82
		public Authorization PreAuthenticate(WebRequest webRequest, ICredentials credentials)
		{
			return null;
		}

		// Token: 0x170007A8 RID: 1960
		// (get) Token: 0x0600238D RID: 9101 RVA: 0x00009EAC File Offset: 0x000080AC
		public string AuthenticationType
		{
			get
			{
				return "NTLM";
			}
		}

		// Token: 0x170007A9 RID: 1961
		// (get) Token: 0x0600238E RID: 9102 RVA: 0x0000297A File Offset: 0x00000B7A
		public bool CanPreAuthenticate
		{
			get
			{
				return false;
			}
		}

		// Token: 0x0400166D RID: 5741
		private IAuthenticationModule authObject;
	}
}
