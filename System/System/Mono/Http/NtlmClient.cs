using System;
using System.Net;
using System.Runtime.CompilerServices;

namespace Mono.Http
{
	// Token: 0x020000A5 RID: 165
	internal class NtlmClient : IAuthenticationModule
	{
		// Token: 0x0600027B RID: 635 RVA: 0x00009DDC File Offset: 0x00007FDC
		public Authorization Authenticate(string challenge, WebRequest webRequest, ICredentials credentials)
		{
			if (credentials == null || challenge == null)
			{
				return null;
			}
			string text = challenge.Trim();
			int num = text.ToLower().IndexOf("ntlm");
			if (num == -1)
			{
				return null;
			}
			num = text.IndexOfAny(new char[] { ' ', '\t' });
			if (num != -1)
			{
				text = text.Substring(num).Trim();
			}
			else
			{
				text = null;
			}
			HttpWebRequest httpWebRequest = webRequest as HttpWebRequest;
			if (httpWebRequest == null)
			{
				return null;
			}
			ConditionalWeakTable<HttpWebRequest, NtlmSession> conditionalWeakTable = NtlmClient.cache;
			Authorization authorization;
			lock (conditionalWeakTable)
			{
				authorization = NtlmClient.cache.GetValue(httpWebRequest, (HttpWebRequest x) => new NtlmSession()).Authenticate(text, webRequest, credentials);
			}
			return authorization;
		}

		// Token: 0x0600027C RID: 636 RVA: 0x00002882 File Offset: 0x00000A82
		public Authorization PreAuthenticate(WebRequest webRequest, ICredentials credentials)
		{
			return null;
		}

		// Token: 0x1700008E RID: 142
		// (get) Token: 0x0600027D RID: 637 RVA: 0x00009EAC File Offset: 0x000080AC
		public string AuthenticationType
		{
			get
			{
				return "NTLM";
			}
		}

		// Token: 0x1700008F RID: 143
		// (get) Token: 0x0600027E RID: 638 RVA: 0x0000297A File Offset: 0x00000B7A
		public bool CanPreAuthenticate
		{
			get
			{
				return false;
			}
		}

		// Token: 0x040002DC RID: 732
		private static readonly ConditionalWeakTable<HttpWebRequest, NtlmSession> cache = new ConditionalWeakTable<HttpWebRequest, NtlmSession>();
	}
}
