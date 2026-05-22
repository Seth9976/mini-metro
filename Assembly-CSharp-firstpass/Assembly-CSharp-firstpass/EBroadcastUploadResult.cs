using System;

namespace Steamworks
{
	// Token: 0x0200014C RID: 332
	public enum EBroadcastUploadResult
	{
		// Token: 0x040008DA RID: 2266
		k_EBroadcastUploadResultNone,
		// Token: 0x040008DB RID: 2267
		k_EBroadcastUploadResultOK,
		// Token: 0x040008DC RID: 2268
		k_EBroadcastUploadResultInitFailed,
		// Token: 0x040008DD RID: 2269
		k_EBroadcastUploadResultFrameFailed,
		// Token: 0x040008DE RID: 2270
		k_EBroadcastUploadResultTimeout,
		// Token: 0x040008DF RID: 2271
		k_EBroadcastUploadResultBandwidthExceeded,
		// Token: 0x040008E0 RID: 2272
		k_EBroadcastUploadResultLowFPS,
		// Token: 0x040008E1 RID: 2273
		k_EBroadcastUploadResultMissingKeyFrames,
		// Token: 0x040008E2 RID: 2274
		k_EBroadcastUploadResultNoConnection,
		// Token: 0x040008E3 RID: 2275
		k_EBroadcastUploadResultRelayFailed,
		// Token: 0x040008E4 RID: 2276
		k_EBroadcastUploadResultSettingsChanged,
		// Token: 0x040008E5 RID: 2277
		k_EBroadcastUploadResultMissingAudio,
		// Token: 0x040008E6 RID: 2278
		k_EBroadcastUploadResultTooFarBehind,
		// Token: 0x040008E7 RID: 2279
		k_EBroadcastUploadResultTranscodeBehind,
		// Token: 0x040008E8 RID: 2280
		k_EBroadcastUploadResultNotAllowedToPlay,
		// Token: 0x040008E9 RID: 2281
		k_EBroadcastUploadResultBusy,
		// Token: 0x040008EA RID: 2282
		k_EBroadcastUploadResultBanned,
		// Token: 0x040008EB RID: 2283
		k_EBroadcastUploadResultAlreadyActive,
		// Token: 0x040008EC RID: 2284
		k_EBroadcastUploadResultForcedOff,
		// Token: 0x040008ED RID: 2285
		k_EBroadcastUploadResultAudioBehind,
		// Token: 0x040008EE RID: 2286
		k_EBroadcastUploadResultShutdown,
		// Token: 0x040008EF RID: 2287
		k_EBroadcastUploadResultDisconnect,
		// Token: 0x040008F0 RID: 2288
		k_EBroadcastUploadResultVideoInitFailed,
		// Token: 0x040008F1 RID: 2289
		k_EBroadcastUploadResultAudioInitFailed
	}
}
