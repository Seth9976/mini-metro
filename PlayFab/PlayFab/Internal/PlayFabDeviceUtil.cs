using System;
using System.Collections.Generic;
using PlayFab.ClientModels;
using PlayFab.SharedModels;
using UnityEngine;

namespace PlayFab.Internal
{
	// Token: 0x02000281 RID: 641
	public static class PlayFabDeviceUtil
	{
		// Token: 0x06000681 RID: 1665 RVA: 0x000162FC File Offset: 0x000144FC
		private static void SendDeviceInfoToPlayFab(PlayFabApiSettings settings, IPlayFabInstanceApi instanceApi)
		{
			if (settings.DisableDeviceInfo || !PlayFabDeviceUtil._gatherDeviceInfo)
			{
				return;
			}
			ISerializerPlugin plugin = PluginManager.GetPlugin<ISerializerPlugin>(PluginContract.PlayFab_Serializer, "");
			DeviceInfoRequest deviceInfoRequest = new DeviceInfoRequest
			{
				Info = plugin.DeserializeObject<Dictionary<string, object>>(plugin.SerializeObject(new PlayFabDataGatherer()))
			};
			PlayFabClientInstanceAPI playFabClientInstanceAPI = instanceApi as PlayFabClientInstanceAPI;
			if (playFabClientInstanceAPI != null)
			{
				playFabClientInstanceAPI.ReportDeviceInfo(deviceInfoRequest, null, new Action<PlayFabError>(PlayFabDeviceUtil.OnGatherFail), settings, null);
				return;
			}
			PlayFabClientAPI.ReportDeviceInfo(deviceInfoRequest, null, new Action<PlayFabError>(PlayFabDeviceUtil.OnGatherFail), settings, null);
		}

		// Token: 0x06000682 RID: 1666 RVA: 0x00016378 File Offset: 0x00014578
		private static void OnGatherFail(PlayFabError error)
		{
			Debug.Log("OnGatherFail: " + error.GenerateErrorReport());
		}

		// Token: 0x06000683 RID: 1667 RVA: 0x00016390 File Offset: 0x00014590
		public static void OnPlayFabLogin(PlayFabResultCommon result, PlayFabApiSettings settings, IPlayFabInstanceApi instanceApi)
		{
			LoginResult loginResult = result as LoginResult;
			RegisterPlayFabUserResult registerPlayFabUserResult = result as RegisterPlayFabUserResult;
			if (loginResult == null && registerPlayFabUserResult == null)
			{
				return;
			}
			UserSettings userSettings = null;
			string text = null;
			string text2 = null;
			string text3 = null;
			if (loginResult != null)
			{
				userSettings = loginResult.SettingsForUser;
				text = loginResult.PlayFabId;
				if (loginResult.EntityToken != null)
				{
					text2 = loginResult.EntityToken.Entity.Id;
					text3 = loginResult.EntityToken.Entity.Type;
				}
			}
			else if (registerPlayFabUserResult != null)
			{
				userSettings = registerPlayFabUserResult.SettingsForUser;
				text = registerPlayFabUserResult.PlayFabId;
				if (registerPlayFabUserResult.EntityToken != null)
				{
					text2 = registerPlayFabUserResult.EntityToken.Entity.Id;
					text3 = registerPlayFabUserResult.EntityToken.Entity.Type;
				}
			}
			PlayFabDeviceUtil._OnPlayFabLogin(userSettings, text, text2, text3, settings, instanceApi);
		}

		// Token: 0x06000684 RID: 1668 RVA: 0x00016448 File Offset: 0x00014648
		private static void _OnPlayFabLogin(UserSettings settingsForUser, string playFabId, string entityId, string entityType, PlayFabApiSettings settings, IPlayFabInstanceApi instanceApi)
		{
			PlayFabDeviceUtil._needsAttribution = (PlayFabDeviceUtil._gatherDeviceInfo = (PlayFabDeviceUtil._gatherScreenTime = false));
			if (settingsForUser != null)
			{
				PlayFabDeviceUtil._needsAttribution = settingsForUser.NeedsAttribution;
				PlayFabDeviceUtil._gatherDeviceInfo = settingsForUser.GatherDeviceInfo;
				PlayFabDeviceUtil._gatherScreenTime = settingsForUser.GatherFocusInfo;
			}
			PlayFabDeviceUtil.SendDeviceInfoToPlayFab(settings, instanceApi);
			if (!string.IsNullOrEmpty(entityId) && !string.IsNullOrEmpty(entityType) && PlayFabDeviceUtil._gatherScreenTime)
			{
				PlayFabHttp.InitializeScreenTimeTracker(entityId, entityType, playFabId);
				return;
			}
			settings.DisableFocusTimeCollection = true;
		}

		// Token: 0x04000D9B RID: 3483
		private static bool _needsAttribution;

		// Token: 0x04000D9C RID: 3484
		private static bool _gatherDeviceInfo;

		// Token: 0x04000D9D RID: 3485
		private static bool _gatherScreenTime;
	}
}
