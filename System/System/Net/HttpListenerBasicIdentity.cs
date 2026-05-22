using System;
using System.Security.Principal;

namespace System.Net
{
	/// <summary>Holds the user name and password from a basic authentication request.</summary>
	// Token: 0x0200050E RID: 1294
	public class HttpListenerBasicIdentity : GenericIdentity
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Net.HttpListenerBasicIdentity" /> class using the specified user name and password.</summary>
		/// <param name="username">The user name.</param>
		/// <param name="password">The password.</param>
		// Token: 0x060021E2 RID: 8674 RVA: 0x00087B8D File Offset: 0x00085D8D
		public HttpListenerBasicIdentity(string username, string password)
			: base(username, "Basic")
		{
			this.password = password;
		}

		/// <summary>Indicates the password from a basic authentication attempt.</summary>
		/// <returns>A <see cref="T:System.String" /> that holds the password.</returns>
		// Token: 0x1700070C RID: 1804
		// (get) Token: 0x060021E3 RID: 8675 RVA: 0x00087BA2 File Offset: 0x00085DA2
		public virtual string Password
		{
			get
			{
				return this.password;
			}
		}

		// Token: 0x04001576 RID: 5494
		private string password;
	}
}
