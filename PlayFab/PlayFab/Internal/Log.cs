using System;
using UnityEngine;

namespace PlayFab.Internal
{
	// Token: 0x02000282 RID: 642
	[Obsolete("This logging utility has been deprecated. Use UnityEngine.Debug.Log")]
	public static class Log
	{
		// Token: 0x06000685 RID: 1669 RVA: 0x000164BC File Offset: 0x000146BC
		[Obsolete("Debug is deprecated.")]
		public static void Debug(string text, params object[] args)
		{
			if ((PlayFabSettings.LogLevel & PlayFabLogLevel.Debug) != PlayFabLogLevel.None)
			{
				global::UnityEngine.Debug.Log(PlayFabUtil.timeStamp + " DEBUG: " + PlayFabUtil.Format(text, args));
			}
		}

		// Token: 0x06000686 RID: 1670 RVA: 0x000164E2 File Offset: 0x000146E2
		[Obsolete("Info is deprecated.")]
		public static void Info(string text, params object[] args)
		{
			if ((PlayFabSettings.LogLevel & PlayFabLogLevel.Info) != PlayFabLogLevel.None)
			{
				global::UnityEngine.Debug.Log(PlayFabUtil.timeStamp + " INFO: " + PlayFabUtil.Format(text, args));
			}
		}

		// Token: 0x06000687 RID: 1671 RVA: 0x00016508 File Offset: 0x00014708
		[Obsolete("Warning is deprecated.")]
		public static void Warning(string text, params object[] args)
		{
			if ((PlayFabSettings.LogLevel & PlayFabLogLevel.Warning) != PlayFabLogLevel.None)
			{
				global::UnityEngine.Debug.LogWarning(PlayFabUtil.timeStamp + " WARNING: " + PlayFabUtil.Format(text, args));
			}
		}

		// Token: 0x06000688 RID: 1672 RVA: 0x0001652E File Offset: 0x0001472E
		[Obsolete("Error is deprecated.")]
		public static void Error(string text, params object[] args)
		{
			if ((PlayFabSettings.LogLevel & PlayFabLogLevel.Error) != PlayFabLogLevel.None)
			{
				global::UnityEngine.Debug.LogError(PlayFabUtil.timeStamp + " ERROR: " + PlayFabUtil.Format(text, args));
			}
		}
	}
}
