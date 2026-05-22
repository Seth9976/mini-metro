using System;
using System.Runtime.InteropServices;

namespace Steamworks
{
	// Token: 0x0200000A RID: 10
	public static class SteamGameServerApps
	{
		// Token: 0x060000E1 RID: 225 RVA: 0x00003DDC File Offset: 0x00001FDC
		public static bool BIsSubscribed()
		{
			InteropHelp.TestIfAvailableGameServer();
			return NativeMethods.ISteamApps_BIsSubscribed(CSteamGameServerAPIContext.GetSteamApps());
		}

		// Token: 0x060000E2 RID: 226 RVA: 0x00003DED File Offset: 0x00001FED
		public static bool BIsLowViolence()
		{
			InteropHelp.TestIfAvailableGameServer();
			return NativeMethods.ISteamApps_BIsLowViolence(CSteamGameServerAPIContext.GetSteamApps());
		}

		// Token: 0x060000E3 RID: 227 RVA: 0x00003DFE File Offset: 0x00001FFE
		public static bool BIsCybercafe()
		{
			InteropHelp.TestIfAvailableGameServer();
			return NativeMethods.ISteamApps_BIsCybercafe(CSteamGameServerAPIContext.GetSteamApps());
		}

		// Token: 0x060000E4 RID: 228 RVA: 0x00003E0F File Offset: 0x0000200F
		public static bool BIsVACBanned()
		{
			InteropHelp.TestIfAvailableGameServer();
			return NativeMethods.ISteamApps_BIsVACBanned(CSteamGameServerAPIContext.GetSteamApps());
		}

		// Token: 0x060000E5 RID: 229 RVA: 0x00003E20 File Offset: 0x00002020
		public static string GetCurrentGameLanguage()
		{
			InteropHelp.TestIfAvailableGameServer();
			return InteropHelp.PtrToStringUTF8(NativeMethods.ISteamApps_GetCurrentGameLanguage(CSteamGameServerAPIContext.GetSteamApps()));
		}

		// Token: 0x060000E6 RID: 230 RVA: 0x00003E36 File Offset: 0x00002036
		public static string GetAvailableGameLanguages()
		{
			InteropHelp.TestIfAvailableGameServer();
			return InteropHelp.PtrToStringUTF8(NativeMethods.ISteamApps_GetAvailableGameLanguages(CSteamGameServerAPIContext.GetSteamApps()));
		}

		// Token: 0x060000E7 RID: 231 RVA: 0x00003E4C File Offset: 0x0000204C
		public static bool BIsSubscribedApp(AppId_t appID)
		{
			InteropHelp.TestIfAvailableGameServer();
			return NativeMethods.ISteamApps_BIsSubscribedApp(CSteamGameServerAPIContext.GetSteamApps(), appID);
		}

		// Token: 0x060000E8 RID: 232 RVA: 0x00003E5E File Offset: 0x0000205E
		public static bool BIsDlcInstalled(AppId_t appID)
		{
			InteropHelp.TestIfAvailableGameServer();
			return NativeMethods.ISteamApps_BIsDlcInstalled(CSteamGameServerAPIContext.GetSteamApps(), appID);
		}

		// Token: 0x060000E9 RID: 233 RVA: 0x00003E70 File Offset: 0x00002070
		public static uint GetEarliestPurchaseUnixTime(AppId_t nAppID)
		{
			InteropHelp.TestIfAvailableGameServer();
			return NativeMethods.ISteamApps_GetEarliestPurchaseUnixTime(CSteamGameServerAPIContext.GetSteamApps(), nAppID);
		}

		// Token: 0x060000EA RID: 234 RVA: 0x00003E82 File Offset: 0x00002082
		public static bool BIsSubscribedFromFreeWeekend()
		{
			InteropHelp.TestIfAvailableGameServer();
			return NativeMethods.ISteamApps_BIsSubscribedFromFreeWeekend(CSteamGameServerAPIContext.GetSteamApps());
		}

		// Token: 0x060000EB RID: 235 RVA: 0x00003E93 File Offset: 0x00002093
		public static int GetDLCCount()
		{
			InteropHelp.TestIfAvailableGameServer();
			return NativeMethods.ISteamApps_GetDLCCount(CSteamGameServerAPIContext.GetSteamApps());
		}

		// Token: 0x060000EC RID: 236 RVA: 0x00003EA4 File Offset: 0x000020A4
		public static bool BGetDLCDataByIndex(int iDLC, out AppId_t pAppID, out bool pbAvailable, out string pchName, int cchNameBufferSize)
		{
			InteropHelp.TestIfAvailableGameServer();
			IntPtr intPtr = Marshal.AllocHGlobal(cchNameBufferSize);
			bool flag = NativeMethods.ISteamApps_BGetDLCDataByIndex(CSteamGameServerAPIContext.GetSteamApps(), iDLC, out pAppID, out pbAvailable, intPtr, cchNameBufferSize);
			pchName = (flag ? InteropHelp.PtrToStringUTF8(intPtr) : null);
			Marshal.FreeHGlobal(intPtr);
			return flag;
		}

		// Token: 0x060000ED RID: 237 RVA: 0x00003EE4 File Offset: 0x000020E4
		public static void InstallDLC(AppId_t nAppID)
		{
			InteropHelp.TestIfAvailableGameServer();
			NativeMethods.ISteamApps_InstallDLC(CSteamGameServerAPIContext.GetSteamApps(), nAppID);
		}

		// Token: 0x060000EE RID: 238 RVA: 0x00003EF6 File Offset: 0x000020F6
		public static void UninstallDLC(AppId_t nAppID)
		{
			InteropHelp.TestIfAvailableGameServer();
			NativeMethods.ISteamApps_UninstallDLC(CSteamGameServerAPIContext.GetSteamApps(), nAppID);
		}

		// Token: 0x060000EF RID: 239 RVA: 0x00003F08 File Offset: 0x00002108
		public static void RequestAppProofOfPurchaseKey(AppId_t nAppID)
		{
			InteropHelp.TestIfAvailableGameServer();
			NativeMethods.ISteamApps_RequestAppProofOfPurchaseKey(CSteamGameServerAPIContext.GetSteamApps(), nAppID);
		}

		// Token: 0x060000F0 RID: 240 RVA: 0x00003F1C File Offset: 0x0000211C
		public static bool GetCurrentBetaName(out string pchName, int cchNameBufferSize)
		{
			InteropHelp.TestIfAvailableGameServer();
			IntPtr intPtr = Marshal.AllocHGlobal(cchNameBufferSize);
			bool flag = NativeMethods.ISteamApps_GetCurrentBetaName(CSteamGameServerAPIContext.GetSteamApps(), intPtr, cchNameBufferSize);
			pchName = (flag ? InteropHelp.PtrToStringUTF8(intPtr) : null);
			Marshal.FreeHGlobal(intPtr);
			return flag;
		}

		// Token: 0x060000F1 RID: 241 RVA: 0x00003F57 File Offset: 0x00002157
		public static bool MarkContentCorrupt(bool bMissingFilesOnly)
		{
			InteropHelp.TestIfAvailableGameServer();
			return NativeMethods.ISteamApps_MarkContentCorrupt(CSteamGameServerAPIContext.GetSteamApps(), bMissingFilesOnly);
		}

		// Token: 0x060000F2 RID: 242 RVA: 0x00003F69 File Offset: 0x00002169
		public static uint GetInstalledDepots(AppId_t appID, DepotId_t[] pvecDepots, uint cMaxDepots)
		{
			InteropHelp.TestIfAvailableGameServer();
			return NativeMethods.ISteamApps_GetInstalledDepots(CSteamGameServerAPIContext.GetSteamApps(), appID, pvecDepots, cMaxDepots);
		}

		// Token: 0x060000F3 RID: 243 RVA: 0x00003F80 File Offset: 0x00002180
		public static uint GetAppInstallDir(AppId_t appID, out string pchFolder, uint cchFolderBufferSize)
		{
			InteropHelp.TestIfAvailableGameServer();
			IntPtr intPtr = Marshal.AllocHGlobal((int)cchFolderBufferSize);
			uint num = NativeMethods.ISteamApps_GetAppInstallDir(CSteamGameServerAPIContext.GetSteamApps(), appID, intPtr, cchFolderBufferSize);
			pchFolder = ((num != 0U) ? InteropHelp.PtrToStringUTF8(intPtr) : null);
			Marshal.FreeHGlobal(intPtr);
			return num;
		}

		// Token: 0x060000F4 RID: 244 RVA: 0x00003FBC File Offset: 0x000021BC
		public static bool BIsAppInstalled(AppId_t appID)
		{
			InteropHelp.TestIfAvailableGameServer();
			return NativeMethods.ISteamApps_BIsAppInstalled(CSteamGameServerAPIContext.GetSteamApps(), appID);
		}

		// Token: 0x060000F5 RID: 245 RVA: 0x00003FCE File Offset: 0x000021CE
		public static CSteamID GetAppOwner()
		{
			InteropHelp.TestIfAvailableGameServer();
			return (CSteamID)NativeMethods.ISteamApps_GetAppOwner(CSteamGameServerAPIContext.GetSteamApps());
		}

		// Token: 0x060000F6 RID: 246 RVA: 0x00003FE4 File Offset: 0x000021E4
		public static string GetLaunchQueryParam(string pchKey)
		{
			InteropHelp.TestIfAvailableGameServer();
			string text;
			using (InteropHelp.UTF8StringHandle utf8StringHandle = new InteropHelp.UTF8StringHandle(pchKey))
			{
				text = InteropHelp.PtrToStringUTF8(NativeMethods.ISteamApps_GetLaunchQueryParam(CSteamGameServerAPIContext.GetSteamApps(), utf8StringHandle));
			}
			return text;
		}

		// Token: 0x060000F7 RID: 247 RVA: 0x0000402C File Offset: 0x0000222C
		public static bool GetDlcDownloadProgress(AppId_t nAppID, out ulong punBytesDownloaded, out ulong punBytesTotal)
		{
			InteropHelp.TestIfAvailableGameServer();
			return NativeMethods.ISteamApps_GetDlcDownloadProgress(CSteamGameServerAPIContext.GetSteamApps(), nAppID, out punBytesDownloaded, out punBytesTotal);
		}

		// Token: 0x060000F8 RID: 248 RVA: 0x00004040 File Offset: 0x00002240
		public static int GetAppBuildId()
		{
			InteropHelp.TestIfAvailableGameServer();
			return NativeMethods.ISteamApps_GetAppBuildId(CSteamGameServerAPIContext.GetSteamApps());
		}

		// Token: 0x060000F9 RID: 249 RVA: 0x00004051 File Offset: 0x00002251
		public static void RequestAllProofOfPurchaseKeys()
		{
			InteropHelp.TestIfAvailableGameServer();
			NativeMethods.ISteamApps_RequestAllProofOfPurchaseKeys(CSteamGameServerAPIContext.GetSteamApps());
		}

		// Token: 0x060000FA RID: 250 RVA: 0x00004064 File Offset: 0x00002264
		public static SteamAPICall_t GetFileDetails(string pszFileName)
		{
			InteropHelp.TestIfAvailableGameServer();
			SteamAPICall_t steamAPICall_t;
			using (InteropHelp.UTF8StringHandle utf8StringHandle = new InteropHelp.UTF8StringHandle(pszFileName))
			{
				steamAPICall_t = (SteamAPICall_t)NativeMethods.ISteamApps_GetFileDetails(CSteamGameServerAPIContext.GetSteamApps(), utf8StringHandle);
			}
			return steamAPICall_t;
		}

		// Token: 0x060000FB RID: 251 RVA: 0x000040AC File Offset: 0x000022AC
		public static int GetLaunchCommandLine(out string pszCommandLine, int cubCommandLine)
		{
			InteropHelp.TestIfAvailableGameServer();
			IntPtr intPtr = Marshal.AllocHGlobal(cubCommandLine);
			int num = NativeMethods.ISteamApps_GetLaunchCommandLine(CSteamGameServerAPIContext.GetSteamApps(), intPtr, cubCommandLine);
			pszCommandLine = ((num != -1) ? InteropHelp.PtrToStringUTF8(intPtr) : null);
			Marshal.FreeHGlobal(intPtr);
			return num;
		}

		// Token: 0x060000FC RID: 252 RVA: 0x000040E8 File Offset: 0x000022E8
		public static bool BIsSubscribedFromFamilySharing()
		{
			InteropHelp.TestIfAvailableGameServer();
			return NativeMethods.ISteamApps_BIsSubscribedFromFamilySharing(CSteamGameServerAPIContext.GetSteamApps());
		}

		// Token: 0x060000FD RID: 253 RVA: 0x000040F9 File Offset: 0x000022F9
		public static bool BIsTimedTrial(out uint punSecondsAllowed, out uint punSecondsPlayed)
		{
			InteropHelp.TestIfAvailableGameServer();
			return NativeMethods.ISteamApps_BIsTimedTrial(CSteamGameServerAPIContext.GetSteamApps(), out punSecondsAllowed, out punSecondsPlayed);
		}
	}
}
