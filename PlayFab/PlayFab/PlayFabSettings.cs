using System;
using System.Collections.Generic;
using System.Text;
using PlayFab.Internal;
using UnityEngine;

namespace PlayFab
{
	// Token: 0x0200002D RID: 45
	public static class PlayFabSettings
	{
		// Token: 0x1700000D RID: 13
		// (get) Token: 0x06000377 RID: 887 RVA: 0x0001313E File Offset: 0x0001133E
		private static PlayFabSharedSettings PlayFabSharedPrivate
		{
			get
			{
				if (PlayFabSettings._playFabShared == null)
				{
					PlayFabSettings._playFabShared = PlayFabSettings.GetSharedSettingsObjectPrivate();
				}
				return PlayFabSettings._playFabShared;
			}
		}

		// Token: 0x06000378 RID: 888 RVA: 0x0001315C File Offset: 0x0001135C
		private static PlayFabSharedSettings GetSharedSettingsObjectPrivate()
		{
			PlayFabSharedSettings[] array = Resources.LoadAll<PlayFabSharedSettings>("PlayFabSharedSettings");
			if (array.Length != 1)
			{
				Debug.LogWarning("The number of PlayFabSharedSettings objects should be 1: " + array.Length.ToString());
				Debug.LogWarning("If you are upgrading your SDK, you can ignore this warning as PlayFabSharedSettings will be imported soon. If you are not upgrading your SDK and you see this message, you should re-download the latest PlayFab source code.");
			}
			return array[0];
		}

		// Token: 0x1700000E RID: 14
		// (get) Token: 0x06000379 RID: 889 RVA: 0x000131A1 File Offset: 0x000113A1
		public static string DeviceUniqueIdentifier
		{
			get
			{
				return SystemInfo.deviceUniqueIdentifier;
			}
		}

		// Token: 0x1700000F RID: 15
		// (get) Token: 0x0600037A RID: 890 RVA: 0x000131A8 File Offset: 0x000113A8
		// (set) Token: 0x0600037B RID: 891 RVA: 0x000131B4 File Offset: 0x000113B4
		public static string TitleId
		{
			get
			{
				return PlayFabSettings.staticSettings.TitleId;
			}
			set
			{
				PlayFabSettings.staticSettings.TitleId = value;
			}
		}

		// Token: 0x17000010 RID: 16
		// (get) Token: 0x0600037C RID: 892 RVA: 0x000131C1 File Offset: 0x000113C1
		// (set) Token: 0x0600037D RID: 893 RVA: 0x000131CD File Offset: 0x000113CD
		internal static string VerticalName
		{
			get
			{
				return PlayFabSettings.staticSettings.VerticalName;
			}
			set
			{
				PlayFabSettings.staticSettings.VerticalName = value;
			}
		}

		// Token: 0x17000011 RID: 17
		// (get) Token: 0x0600037E RID: 894 RVA: 0x000131DA File Offset: 0x000113DA
		// (set) Token: 0x0600037F RID: 895 RVA: 0x000131E6 File Offset: 0x000113E6
		public static bool DisableDeviceInfo
		{
			get
			{
				return PlayFabSettings.staticSettings.DisableDeviceInfo;
			}
			set
			{
				PlayFabSettings.staticSettings.DisableDeviceInfo = value;
			}
		}

		// Token: 0x17000012 RID: 18
		// (get) Token: 0x06000380 RID: 896 RVA: 0x000131F3 File Offset: 0x000113F3
		// (set) Token: 0x06000381 RID: 897 RVA: 0x000131FF File Offset: 0x000113FF
		public static bool DisableFocusTimeCollection
		{
			get
			{
				return PlayFabSettings.staticSettings.DisableFocusTimeCollection;
			}
			set
			{
				PlayFabSettings.staticSettings.DisableFocusTimeCollection = value;
			}
		}

		// Token: 0x17000013 RID: 19
		// (get) Token: 0x06000382 RID: 898 RVA: 0x0001320C File Offset: 0x0001140C
		// (set) Token: 0x06000383 RID: 899 RVA: 0x00013218 File Offset: 0x00011418
		[Obsolete("LogLevel has been deprecated, please use UnityEngine.Debug.Log for your logging needs.")]
		public static PlayFabLogLevel LogLevel
		{
			get
			{
				return PlayFabSettings.PlayFabSharedPrivate.LogLevel;
			}
			set
			{
				PlayFabSettings.PlayFabSharedPrivate.LogLevel = value;
			}
		}

		// Token: 0x17000014 RID: 20
		// (get) Token: 0x06000384 RID: 900 RVA: 0x00013225 File Offset: 0x00011425
		// (set) Token: 0x06000385 RID: 901 RVA: 0x00013231 File Offset: 0x00011431
		public static WebRequestType RequestType
		{
			get
			{
				return PlayFabSettings.PlayFabSharedPrivate.RequestType;
			}
			set
			{
				PlayFabSettings.PlayFabSharedPrivate.RequestType = value;
			}
		}

		// Token: 0x17000015 RID: 21
		// (get) Token: 0x06000386 RID: 902 RVA: 0x0001323E File Offset: 0x0001143E
		// (set) Token: 0x06000387 RID: 903 RVA: 0x0001324A File Offset: 0x0001144A
		public static int RequestTimeout
		{
			get
			{
				return PlayFabSettings.PlayFabSharedPrivate.RequestTimeout;
			}
			set
			{
				PlayFabSettings.PlayFabSharedPrivate.RequestTimeout = value;
			}
		}

		// Token: 0x17000016 RID: 22
		// (get) Token: 0x06000388 RID: 904 RVA: 0x00013257 File Offset: 0x00011457
		// (set) Token: 0x06000389 RID: 905 RVA: 0x00013263 File Offset: 0x00011463
		public static bool RequestKeepAlive
		{
			get
			{
				return PlayFabSettings.PlayFabSharedPrivate.RequestKeepAlive;
			}
			set
			{
				PlayFabSettings.PlayFabSharedPrivate.RequestKeepAlive = value;
			}
		}

		// Token: 0x17000017 RID: 23
		// (get) Token: 0x0600038A RID: 906 RVA: 0x00013270 File Offset: 0x00011470
		// (set) Token: 0x0600038B RID: 907 RVA: 0x0001327C File Offset: 0x0001147C
		public static string LoggerHost
		{
			get
			{
				return PlayFabSettings.PlayFabSharedPrivate.LoggerHost;
			}
			set
			{
				PlayFabSettings.PlayFabSharedPrivate.LoggerHost = value;
			}
		}

		// Token: 0x17000018 RID: 24
		// (get) Token: 0x0600038C RID: 908 RVA: 0x00013289 File Offset: 0x00011489
		// (set) Token: 0x0600038D RID: 909 RVA: 0x00013295 File Offset: 0x00011495
		public static int LoggerPort
		{
			get
			{
				return PlayFabSettings.PlayFabSharedPrivate.LoggerPort;
			}
			set
			{
				PlayFabSettings.PlayFabSharedPrivate.LoggerPort = value;
			}
		}

		// Token: 0x17000019 RID: 25
		// (get) Token: 0x0600038E RID: 910 RVA: 0x000132A2 File Offset: 0x000114A2
		// (set) Token: 0x0600038F RID: 911 RVA: 0x000132AE File Offset: 0x000114AE
		public static bool EnableRealTimeLogging
		{
			get
			{
				return PlayFabSettings.PlayFabSharedPrivate.EnableRealTimeLogging;
			}
			set
			{
				PlayFabSettings.PlayFabSharedPrivate.EnableRealTimeLogging = value;
			}
		}

		// Token: 0x1700001A RID: 26
		// (get) Token: 0x06000390 RID: 912 RVA: 0x000132BB File Offset: 0x000114BB
		// (set) Token: 0x06000391 RID: 913 RVA: 0x000132C7 File Offset: 0x000114C7
		public static int LogCapLimit
		{
			get
			{
				return PlayFabSettings.PlayFabSharedPrivate.LogCapLimit;
			}
			set
			{
				PlayFabSettings.PlayFabSharedPrivate.LogCapLimit = value;
			}
		}

		// Token: 0x1700001B RID: 27
		// (get) Token: 0x06000392 RID: 914 RVA: 0x000132D4 File Offset: 0x000114D4
		// (set) Token: 0x06000393 RID: 915 RVA: 0x000132E9 File Offset: 0x000114E9
		public static string LocalApiServer
		{
			get
			{
				return PlayFabSettings._localApiServer ?? PlayFabUtil.GetLocalSettingsFileProperty("LocalApiServer");
			}
			set
			{
				PlayFabSettings._localApiServer = value;
			}
		}

		// Token: 0x06000394 RID: 916 RVA: 0x000132F4 File Offset: 0x000114F4
		public static string GetFullUrl(string apiCall, Dictionary<string, string> getParams, PlayFabApiSettings apiSettings = null)
		{
			StringBuilder stringBuilder = new StringBuilder(1000);
			string text = null;
			string text2 = null;
			string text3 = null;
			if (apiSettings != null)
			{
				if (!string.IsNullOrEmpty(apiSettings.ProductionEnvironmentUrl))
				{
					text = apiSettings.ProductionEnvironmentUrl;
				}
				if (!string.IsNullOrEmpty(apiSettings.VerticalName))
				{
					text2 = apiSettings.VerticalName;
				}
				if (!string.IsNullOrEmpty(apiSettings.TitleId))
				{
					text3 = apiSettings.TitleId;
				}
			}
			if (text == null)
			{
				text = ((!string.IsNullOrEmpty(PlayFabSettings.PlayFabSharedPrivate.ProductionEnvironmentUrl)) ? PlayFabSettings.PlayFabSharedPrivate.ProductionEnvironmentUrl : "playfabapi.com");
			}
			if (text2 == null && apiSettings != null && !string.IsNullOrEmpty(apiSettings.VerticalName))
			{
				text2 = apiSettings.VerticalName;
			}
			if (text3 == null)
			{
				text3 = PlayFabSettings.PlayFabSharedPrivate.TitleId;
			}
			string text4 = text;
			if (!text4.StartsWith("http"))
			{
				stringBuilder.Append("https://");
				if (!string.IsNullOrEmpty(text3))
				{
					stringBuilder.Append(text3).Append(".");
				}
				if (!string.IsNullOrEmpty(text2))
				{
					stringBuilder.Append(text2).Append(".");
				}
			}
			stringBuilder.Append(text4).Append(apiCall);
			if (getParams != null)
			{
				bool flag = true;
				foreach (KeyValuePair<string, string> keyValuePair in getParams)
				{
					if (flag)
					{
						stringBuilder.Append("?");
						flag = false;
					}
					else
					{
						stringBuilder.Append("&");
					}
					stringBuilder.Append(keyValuePair.Key).Append("=").Append(keyValuePair.Value);
				}
			}
			return stringBuilder.ToString();
		}

		// Token: 0x0400032F RID: 815
		private static PlayFabSharedSettings _playFabShared = null;

		// Token: 0x04000330 RID: 816
		public static readonly PlayFabApiSettings staticSettings = new PlayFabSettingsRedirect(() => PlayFabSettings.PlayFabSharedPrivate);

		// Token: 0x04000331 RID: 817
		public static readonly PlayFabAuthenticationContext staticPlayer = new PlayFabAuthenticationContext();

		// Token: 0x04000332 RID: 818
		public const string SdkVersion = "2.154.221107";

		// Token: 0x04000333 RID: 819
		public const string BuildIdentifier = "adobuild_unitysdk_167";

		// Token: 0x04000334 RID: 820
		public const string VersionString = "UnitySDK-2.154.221107";

		// Token: 0x04000335 RID: 821
		public const string DefaultPlayFabApiUrl = "playfabapi.com";

		// Token: 0x04000336 RID: 822
		private static string _localApiServer;
	}
}
