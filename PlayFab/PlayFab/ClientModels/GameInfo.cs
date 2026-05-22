using System;
using System.Collections.Generic;
using PlayFab.SharedModels;

namespace PlayFab.ClientModels
{
	// Token: 0x020002DC RID: 732
	[Serializable]
	public class GameInfo : PlayFabBaseModel
	{
		// Token: 0x0400107A RID: 4218
		public string BuildVersion;

		// Token: 0x0400107B RID: 4219
		public string GameMode;

		// Token: 0x0400107C RID: 4220
		public string GameServerData;

		// Token: 0x0400107D RID: 4221
		public GameInstanceState? GameServerStateEnum;

		// Token: 0x0400107E RID: 4222
		public DateTime? LastHeartbeat;

		// Token: 0x0400107F RID: 4223
		public string LobbyID;

		// Token: 0x04001080 RID: 4224
		public int? MaxPlayers;

		// Token: 0x04001081 RID: 4225
		public List<string> PlayerUserIds;

		// Token: 0x04001082 RID: 4226
		public Region? Region;

		// Token: 0x04001083 RID: 4227
		public uint RunTime;

		// Token: 0x04001084 RID: 4228
		public string ServerIPV4Address;

		// Token: 0x04001085 RID: 4229
		public string ServerIPV6Address;

		// Token: 0x04001086 RID: 4230
		public int? ServerPort;

		// Token: 0x04001087 RID: 4231
		public string ServerPublicDNSName;

		// Token: 0x04001088 RID: 4232
		public string StatisticName;

		// Token: 0x04001089 RID: 4233
		public Dictionary<string, string> Tags;
	}
}
