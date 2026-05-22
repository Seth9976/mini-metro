using System;

namespace System.Net
{
	// Token: 0x020004EE RID: 1262
	internal class BasicClient : IAuthenticationModule
	{
		// Token: 0x060020DA RID: 8410 RVA: 0x0008356E File Offset: 0x0008176E
		public Authorization Authenticate(string challenge, WebRequest webRequest, ICredentials credentials)
		{
			if (credentials == null || challenge == null)
			{
				return null;
			}
			if (challenge.Trim().ToLower().IndexOf("basic", StringComparison.Ordinal) == -1)
			{
				return null;
			}
			return BasicClient.InternalAuthenticate(webRequest, credentials);
		}

		// Token: 0x060020DB RID: 8411 RVA: 0x0008359C File Offset: 0x0008179C
		private static byte[] GetBytes(string str)
		{
			int i = str.Length;
			byte[] array = new byte[i];
			for (i--; i >= 0; i--)
			{
				array[i] = (byte)str[i];
			}
			return array;
		}

		// Token: 0x060020DC RID: 8412 RVA: 0x000835D4 File Offset: 0x000817D4
		private static Authorization InternalAuthenticate(WebRequest webRequest, ICredentials credentials)
		{
			HttpWebRequest httpWebRequest = webRequest as HttpWebRequest;
			if (httpWebRequest == null || credentials == null)
			{
				return null;
			}
			NetworkCredential credential = credentials.GetCredential(httpWebRequest.AuthUri, "basic");
			if (credential == null)
			{
				return null;
			}
			string userName = credential.UserName;
			if (userName == null || userName == "")
			{
				return null;
			}
			string password = credential.Password;
			string domain = credential.Domain;
			byte[] array;
			if (domain == null || domain == "" || domain.Trim() == "")
			{
				array = BasicClient.GetBytes(userName + ":" + password);
			}
			else
			{
				array = BasicClient.GetBytes(string.Concat(new string[] { domain, "\\", userName, ":", password }));
			}
			return new Authorization("Basic " + Convert.ToBase64String(array));
		}

		// Token: 0x060020DD RID: 8413 RVA: 0x000836AE File Offset: 0x000818AE
		public Authorization PreAuthenticate(WebRequest webRequest, ICredentials credentials)
		{
			return BasicClient.InternalAuthenticate(webRequest, credentials);
		}

		// Token: 0x170006D8 RID: 1752
		// (get) Token: 0x060020DE RID: 8414 RVA: 0x000836B7 File Offset: 0x000818B7
		public string AuthenticationType
		{
			get
			{
				return "Basic";
			}
		}

		// Token: 0x170006D9 RID: 1753
		// (get) Token: 0x060020DF RID: 8415 RVA: 0x00003C98 File Offset: 0x00001E98
		public bool CanPreAuthenticate
		{
			get
			{
				return true;
			}
		}
	}
}
