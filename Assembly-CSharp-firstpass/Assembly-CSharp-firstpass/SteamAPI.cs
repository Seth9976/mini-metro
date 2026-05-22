using System;

namespace Steamworks
{
	// Token: 0x020001A3 RID: 419
	public static class SteamAPI
	{
		// Token: 0x0600093E RID: 2366 RVA: 0x0000D82C File Offset: 0x0000BA2C
		public static bool Init()
		{
			InteropHelp.TestIfPlatformSupported();
			bool flag = NativeMethods.SteamAPI_Init();
			if (flag)
			{
				flag = CSteamAPIContext.Init();
			}
			if (flag)
			{
				CallbackDispatcher.Initialize();
			}
			return flag;
		}

		// Token: 0x0600093F RID: 2367 RVA: 0x0000D856 File Offset: 0x0000BA56
		public static void Shutdown()
		{
			InteropHelp.TestIfPlatformSupported();
			NativeMethods.SteamAPI_Shutdown();
			CSteamAPIContext.Clear();
			CallbackDispatcher.Shutdown();
		}

		// Token: 0x06000940 RID: 2368 RVA: 0x0000D86C File Offset: 0x0000BA6C
		public static bool RestartAppIfNecessary(AppId_t unOwnAppID)
		{
			InteropHelp.TestIfPlatformSupported();
			return NativeMethods.SteamAPI_RestartAppIfNecessary(unOwnAppID);
		}

		// Token: 0x06000941 RID: 2369 RVA: 0x0000D879 File Offset: 0x0000BA79
		public static void ReleaseCurrentThreadMemory()
		{
			InteropHelp.TestIfPlatformSupported();
			NativeMethods.SteamAPI_ReleaseCurrentThreadMemory();
		}

		// Token: 0x06000942 RID: 2370 RVA: 0x0000D885 File Offset: 0x0000BA85
		public static void RunCallbacks()
		{
			CallbackDispatcher.RunFrame(false);
		}

		// Token: 0x06000943 RID: 2371 RVA: 0x0000D88D File Offset: 0x0000BA8D
		public static bool IsSteamRunning()
		{
			InteropHelp.TestIfPlatformSupported();
			return NativeMethods.SteamAPI_IsSteamRunning();
		}

		// Token: 0x06000944 RID: 2372 RVA: 0x0000D899 File Offset: 0x0000BA99
		public static HSteamPipe GetHSteamPipe()
		{
			InteropHelp.TestIfPlatformSupported();
			return (HSteamPipe)NativeMethods.SteamAPI_GetHSteamPipe();
		}

		// Token: 0x06000945 RID: 2373 RVA: 0x0000D8AA File Offset: 0x0000BAAA
		public static HSteamUser GetHSteamUser()
		{
			InteropHelp.TestIfPlatformSupported();
			return (HSteamUser)NativeMethods.SteamAPI_GetHSteamUser();
		}
	}
}
