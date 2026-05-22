using System;
using UnityEngine.Scripting;
using UnityEngine.Scripting.APIUpdating;

namespace UnityEngine.PlayerLoop
{
	// Token: 0x020001B8 RID: 440
	[RequiredByNativeCode]
	[MovedFrom("UnityEngine.Experimental.PlayerLoop")]
	public struct EarlyUpdate
	{
		// Token: 0x020001B9 RID: 441
		[RequiredByNativeCode]
		public struct PollPlayerConnection
		{
		}

		// Token: 0x020001BA RID: 442
		[RequiredByNativeCode]
		public struct PollHtcsPlayerConnection
		{
		}

		// Token: 0x020001BB RID: 443
		[RequiredByNativeCode]
		public struct GpuTimestamp
		{
		}

		// Token: 0x020001BC RID: 444
		[RequiredByNativeCode]
		public struct AnalyticsCoreStatsUpdate
		{
		}

		// Token: 0x020001BD RID: 445
		[RequiredByNativeCode]
		public struct UnityWebRequestUpdate
		{
		}

		// Token: 0x020001BE RID: 446
		[RequiredByNativeCode]
		public struct UpdateStreamingManager
		{
		}

		// Token: 0x020001BF RID: 447
		[RequiredByNativeCode]
		public struct ExecuteMainThreadJobs
		{
		}

		// Token: 0x020001C0 RID: 448
		[RequiredByNativeCode]
		public struct ProcessMouseInWindow
		{
		}

		// Token: 0x020001C1 RID: 449
		[RequiredByNativeCode]
		public struct ClearIntermediateRenderers
		{
		}

		// Token: 0x020001C2 RID: 450
		[RequiredByNativeCode]
		public struct ClearLines
		{
		}

		// Token: 0x020001C3 RID: 451
		[RequiredByNativeCode]
		public struct PresentBeforeUpdate
		{
		}

		// Token: 0x020001C4 RID: 452
		[RequiredByNativeCode]
		public struct ResetFrameStatsAfterPresent
		{
		}

		// Token: 0x020001C5 RID: 453
		[RequiredByNativeCode]
		public struct UpdateAsyncReadbackManager
		{
		}

		// Token: 0x020001C6 RID: 454
		[RequiredByNativeCode]
		public struct UpdateTextureStreamingManager
		{
		}

		// Token: 0x020001C7 RID: 455
		[RequiredByNativeCode]
		public struct UpdatePreloading
		{
		}

		// Token: 0x020001C8 RID: 456
		[RequiredByNativeCode]
		public struct UpdateContentLoading
		{
		}

		// Token: 0x020001C9 RID: 457
		[RequiredByNativeCode]
		public struct UpdateAsyncInstantiate
		{
		}

		// Token: 0x020001CA RID: 458
		[RequiredByNativeCode]
		public struct RendererNotifyInvisible
		{
		}

		// Token: 0x020001CB RID: 459
		[RequiredByNativeCode]
		public struct PlayerCleanupCachedData
		{
		}

		// Token: 0x020001CC RID: 460
		[RequiredByNativeCode]
		public struct UpdateMainGameViewRect
		{
		}

		// Token: 0x020001CD RID: 461
		[RequiredByNativeCode]
		public struct UpdateCanvasRectTransform
		{
		}

		// Token: 0x020001CE RID: 462
		[RequiredByNativeCode]
		public struct UpdateInputManager
		{
		}

		// Token: 0x020001CF RID: 463
		[RequiredByNativeCode]
		public struct ProcessRemoteInput
		{
		}

		// Token: 0x020001D0 RID: 464
		[RequiredByNativeCode]
		public struct XRUpdate
		{
		}

		// Token: 0x020001D1 RID: 465
		[RequiredByNativeCode]
		public struct ScriptRunDelayedStartupFrame
		{
		}

		// Token: 0x020001D2 RID: 466
		[RequiredByNativeCode]
		public struct UpdateKinect
		{
		}

		// Token: 0x020001D3 RID: 467
		[RequiredByNativeCode]
		public struct DeliverIosPlatformEvents
		{
		}

		// Token: 0x020001D4 RID: 468
		[RequiredByNativeCode]
		public struct DispatchEventQueueEvents
		{
		}

		// Token: 0x020001D5 RID: 469
		[RequiredByNativeCode]
		public struct Physics2DEarlyUpdate
		{
		}

		// Token: 0x020001D6 RID: 470
		[RequiredByNativeCode]
		public struct PhysicsResetInterpolatedTransformPosition
		{
		}

		// Token: 0x020001D7 RID: 471
		[RequiredByNativeCode]
		public struct SpriteAtlasManagerUpdate
		{
		}

		// Token: 0x020001D8 RID: 472
		[Obsolete("TangoUpdate has been deprecated. Use ARCoreUpdate instead (UnityUpgradable) -> UnityEngine.PlayerLoop.EarlyUpdate/ARCoreUpdate", false)]
		[RequiredByNativeCode]
		public struct TangoUpdate
		{
		}

		// Token: 0x020001D9 RID: 473
		[RequiredByNativeCode]
		public struct ARCoreUpdate
		{
		}

		// Token: 0x020001DA RID: 474
		[RequiredByNativeCode]
		public struct PerformanceAnalyticsUpdate
		{
		}
	}
}
