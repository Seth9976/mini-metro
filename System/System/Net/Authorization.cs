using System;

namespace System.Net
{
	/// <summary>Contains an authentication message for an Internet server.</summary>
	// Token: 0x02000448 RID: 1096
	public class Authorization
	{
		/// <summary>Creates a new instance of the <see cref="T:System.Net.Authorization" /> class with the specified authorization message.</summary>
		/// <param name="token">The encrypted authorization message expected by the server. </param>
		// Token: 0x06001CDC RID: 7388 RVA: 0x00073DC1 File Offset: 0x00071FC1
		public Authorization(string token)
		{
			this.m_Message = ValidationHelper.MakeStringNull(token);
			this.m_Complete = true;
		}

		/// <summary>Creates a new instance of the <see cref="T:System.Net.Authorization" /> class with the specified authorization message and completion status.</summary>
		/// <param name="token">The encrypted authorization message expected by the server. </param>
		/// <param name="finished">The completion status of the authorization attempt. true if the authorization attempt is complete; otherwise, false. </param>
		// Token: 0x06001CDD RID: 7389 RVA: 0x00073DDC File Offset: 0x00071FDC
		public Authorization(string token, bool finished)
		{
			this.m_Message = ValidationHelper.MakeStringNull(token);
			this.m_Complete = finished;
		}

		/// <summary>Creates a new instance of the <see cref="T:System.Net.Authorization" /> class with the specified authorization message, completion status, and connection group identifier.</summary>
		/// <param name="token">The encrypted authorization message expected by the server. </param>
		/// <param name="finished">The completion status of the authorization attempt. true if the authorization attempt is complete; otherwise, false. </param>
		/// <param name="connectionGroupId">A unique identifier that can be used to create private client-server connections that are bound only to this authentication scheme. </param>
		// Token: 0x06001CDE RID: 7390 RVA: 0x00073DF7 File Offset: 0x00071FF7
		public Authorization(string token, bool finished, string connectionGroupId)
			: this(token, finished, connectionGroupId, false)
		{
		}

		// Token: 0x06001CDF RID: 7391 RVA: 0x00073E03 File Offset: 0x00072003
		internal Authorization(string token, bool finished, string connectionGroupId, bool mutualAuth)
		{
			this.m_Message = ValidationHelper.MakeStringNull(token);
			this.m_ConnectionGroupId = ValidationHelper.MakeStringNull(connectionGroupId);
			this.m_Complete = finished;
			this.m_MutualAuth = mutualAuth;
		}

		/// <summary>Gets the message returned to the server in response to an authentication challenge.</summary>
		/// <returns>The message that will be returned to the server in response to an authentication challenge.</returns>
		// Token: 0x170005F0 RID: 1520
		// (get) Token: 0x06001CE0 RID: 7392 RVA: 0x00073E32 File Offset: 0x00072032
		public string Message
		{
			get
			{
				return this.m_Message;
			}
		}

		/// <summary>Gets a unique identifier for user-specific connections.</summary>
		/// <returns>A unique string that associates a connection with an authenticating entity.</returns>
		// Token: 0x170005F1 RID: 1521
		// (get) Token: 0x06001CE1 RID: 7393 RVA: 0x00073E3A File Offset: 0x0007203A
		public string ConnectionGroupId
		{
			get
			{
				return this.m_ConnectionGroupId;
			}
		}

		/// <summary>Gets the completion status of the authorization.</summary>
		/// <returns>true if the authentication process is complete; otherwise, false.</returns>
		// Token: 0x170005F2 RID: 1522
		// (get) Token: 0x06001CE2 RID: 7394 RVA: 0x00073E42 File Offset: 0x00072042
		public bool Complete
		{
			get
			{
				return this.m_Complete;
			}
		}

		// Token: 0x06001CE3 RID: 7395 RVA: 0x00073E4A File Offset: 0x0007204A
		internal void SetComplete(bool complete)
		{
			this.m_Complete = complete;
		}

		/// <summary>Gets or sets the prefix for Uniform Resource Identifiers (URIs) that can be authenticated with the <see cref="P:System.Net.Authorization.Message" /> property.</summary>
		/// <returns>An array of strings that contains URI prefixes.</returns>
		// Token: 0x170005F3 RID: 1523
		// (get) Token: 0x06001CE4 RID: 7396 RVA: 0x00073E53 File Offset: 0x00072053
		// (set) Token: 0x06001CE5 RID: 7397 RVA: 0x00073E5C File Offset: 0x0007205C
		public string[] ProtectionRealm
		{
			get
			{
				return this.m_ProtectionRealm;
			}
			set
			{
				string[] array = ValidationHelper.MakeEmptyArrayNull(value);
				this.m_ProtectionRealm = array;
			}
		}

		/// <summary>Gets or sets a <see cref="T:System.Boolean" /> value that indicates whether mutual authentication occurred.</summary>
		/// <returns>true if both client and server were authenticated; otherwise, false.</returns>
		// Token: 0x170005F4 RID: 1524
		// (get) Token: 0x06001CE6 RID: 7398 RVA: 0x00073E77 File Offset: 0x00072077
		// (set) Token: 0x06001CE7 RID: 7399 RVA: 0x00073E89 File Offset: 0x00072089
		public bool MutuallyAuthenticated
		{
			get
			{
				return this.Complete && this.m_MutualAuth;
			}
			set
			{
				this.m_MutualAuth = value;
			}
		}

		// Token: 0x040010F2 RID: 4338
		private string m_Message;

		// Token: 0x040010F3 RID: 4339
		private bool m_Complete;

		// Token: 0x040010F4 RID: 4340
		private string[] m_ProtectionRealm;

		// Token: 0x040010F5 RID: 4341
		private string m_ConnectionGroupId;

		// Token: 0x040010F6 RID: 4342
		private bool m_MutualAuth;

		// Token: 0x040010F7 RID: 4343
		internal string ModuleAuthenticationType;
	}
}
