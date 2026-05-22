using System;

namespace Steamworks
{
	// Token: 0x0200001C RID: 28
	public static class SteamMusic
	{
		// Token: 0x06000307 RID: 775 RVA: 0x00008961 File Offset: 0x00006B61
		public static bool BIsEnabled()
		{
			InteropHelp.TestIfAvailableClient();
			return NativeMethods.ISteamMusic_BIsEnabled(CSteamAPIContext.GetSteamMusic());
		}

		// Token: 0x06000308 RID: 776 RVA: 0x00008972 File Offset: 0x00006B72
		public static bool BIsPlaying()
		{
			InteropHelp.TestIfAvailableClient();
			return NativeMethods.ISteamMusic_BIsPlaying(CSteamAPIContext.GetSteamMusic());
		}

		// Token: 0x06000309 RID: 777 RVA: 0x00008983 File Offset: 0x00006B83
		public static AudioPlayback_Status GetPlaybackStatus()
		{
			InteropHelp.TestIfAvailableClient();
			return NativeMethods.ISteamMusic_GetPlaybackStatus(CSteamAPIContext.GetSteamMusic());
		}

		// Token: 0x0600030A RID: 778 RVA: 0x00008994 File Offset: 0x00006B94
		public static void Play()
		{
			InteropHelp.TestIfAvailableClient();
			NativeMethods.ISteamMusic_Play(CSteamAPIContext.GetSteamMusic());
		}

		// Token: 0x0600030B RID: 779 RVA: 0x000089A5 File Offset: 0x00006BA5
		public static void Pause()
		{
			InteropHelp.TestIfAvailableClient();
			NativeMethods.ISteamMusic_Pause(CSteamAPIContext.GetSteamMusic());
		}

		// Token: 0x0600030C RID: 780 RVA: 0x000089B6 File Offset: 0x00006BB6
		public static void PlayPrevious()
		{
			InteropHelp.TestIfAvailableClient();
			NativeMethods.ISteamMusic_PlayPrevious(CSteamAPIContext.GetSteamMusic());
		}

		// Token: 0x0600030D RID: 781 RVA: 0x000089C7 File Offset: 0x00006BC7
		public static void PlayNext()
		{
			InteropHelp.TestIfAvailableClient();
			NativeMethods.ISteamMusic_PlayNext(CSteamAPIContext.GetSteamMusic());
		}

		// Token: 0x0600030E RID: 782 RVA: 0x000089D8 File Offset: 0x00006BD8
		public static void SetVolume(float flVolume)
		{
			InteropHelp.TestIfAvailableClient();
			NativeMethods.ISteamMusic_SetVolume(CSteamAPIContext.GetSteamMusic(), flVolume);
		}

		// Token: 0x0600030F RID: 783 RVA: 0x000089EA File Offset: 0x00006BEA
		public static float GetVolume()
		{
			InteropHelp.TestIfAvailableClient();
			return NativeMethods.ISteamMusic_GetVolume(CSteamAPIContext.GetSteamMusic());
		}
	}
}
