using System;

namespace System.Net
{
	/// <summary>Specifies protocols for authentication.</summary>
	// Token: 0x02000446 RID: 1094
	[Flags]
	public enum AuthenticationSchemes
	{
		/// <summary>No authentication is allowed. A client requesting an <see cref="T:System.Net.HttpListener" /> object with this flag set will always receive a 403 Forbidden status. Use this flag when a resource should never be served to a client.</summary>
		// Token: 0x040010EB RID: 4331
		None = 0,
		/// <summary>Specifies digest authentication.</summary>
		// Token: 0x040010EC RID: 4332
		Digest = 1,
		/// <summary>Negotiates with the client to determine the authentication scheme. If both client and server support Kerberos, it is used; otherwise, NTLM is used.</summary>
		// Token: 0x040010ED RID: 4333
		Negotiate = 2,
		/// <summary>Specifies NTLM authentication.</summary>
		// Token: 0x040010EE RID: 4334
		Ntlm = 4,
		/// <summary>Specifies basic authentication. </summary>
		// Token: 0x040010EF RID: 4335
		Basic = 8,
		/// <summary>Specifies anonymous authentication.</summary>
		// Token: 0x040010F0 RID: 4336
		Anonymous = 32768,
		/// <summary>Specifies Windows authentication.</summary>
		// Token: 0x040010F1 RID: 4337
		IntegratedWindowsAuthentication = 6
	}
}
