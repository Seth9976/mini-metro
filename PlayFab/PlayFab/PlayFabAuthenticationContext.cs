using System;

namespace PlayFab
{
	// Token: 0x02000029 RID: 41
	public sealed class PlayFabAuthenticationContext
	{
		// Token: 0x0600036E RID: 878 RVA: 0x000020FB File Offset: 0x000002FB
		public PlayFabAuthenticationContext()
		{
		}

		// Token: 0x0600036F RID: 879 RVA: 0x00012EC4 File Offset: 0x000110C4
		public PlayFabAuthenticationContext(string clientSessionTicket, string entityToken, string playFabId, string entityId, string entityType)
			: this()
		{
			this.ClientSessionTicket = clientSessionTicket;
			this.PlayFabId = playFabId;
			this.EntityToken = entityToken;
			this.EntityId = entityId;
			this.EntityType = entityType;
		}

		// Token: 0x06000370 RID: 880 RVA: 0x00012EF1 File Offset: 0x000110F1
		public void CopyFrom(PlayFabAuthenticationContext other)
		{
			this.ClientSessionTicket = other.ClientSessionTicket;
			this.PlayFabId = other.PlayFabId;
			this.EntityToken = other.EntityToken;
			this.EntityId = other.EntityId;
			this.EntityType = other.EntityType;
		}

		// Token: 0x06000371 RID: 881 RVA: 0x00012F2F File Offset: 0x0001112F
		public bool IsClientLoggedIn()
		{
			return !string.IsNullOrEmpty(this.ClientSessionTicket);
		}

		// Token: 0x06000372 RID: 882 RVA: 0x00012F3F File Offset: 0x0001113F
		public bool IsEntityLoggedIn()
		{
			return !string.IsNullOrEmpty(this.EntityToken);
		}

		// Token: 0x06000373 RID: 883 RVA: 0x00012F4F File Offset: 0x0001114F
		public void ForgetAllCredentials()
		{
			this.PlayFabId = null;
			this.ClientSessionTicket = null;
			this.EntityToken = null;
			this.EntityId = null;
			this.EntityType = null;
		}

		// Token: 0x04000303 RID: 771
		public string ClientSessionTicket;

		// Token: 0x04000304 RID: 772
		public string PlayFabId;

		// Token: 0x04000305 RID: 773
		public string EntityToken;

		// Token: 0x04000306 RID: 774
		public string EntityId;

		// Token: 0x04000307 RID: 775
		public string EntityType;
	}
}
