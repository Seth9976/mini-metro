using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine.Scripting;

namespace UnityEngine.Rendering
{
	// Token: 0x02000273 RID: 627
	public static class RenderPipelineManager
	{
		// Token: 0x170001AF RID: 431
		// (get) Token: 0x0600091C RID: 2332 RVA: 0x00015316 File Offset: 0x00013516
		// (set) Token: 0x0600091D RID: 2333 RVA: 0x0001531D File Offset: 0x0001351D
		public static RenderPipeline currentPipeline
		{
			get
			{
				return RenderPipelineManager.s_CurrentPipeline;
			}
			private set
			{
				RenderPipelineManager.s_CurrentPipelineType = ((value != null) ? value.GetType().ToString() : "Built-in Pipeline");
				RenderPipelineManager.s_CurrentPipeline = value;
			}
		}

		// Token: 0x0600091E RID: 2334 RVA: 0x00015340 File Offset: 0x00013540
		[RequiredByNativeCode]
		internal static void OnActiveRenderPipelineTypeChanged()
		{
			Action action = RenderPipelineManager.activeRenderPipelineTypeChanged;
			if (action != null)
			{
				action();
			}
		}

		// Token: 0x0600091F RID: 2335 RVA: 0x00015354 File Offset: 0x00013554
		[RequiredByNativeCode]
		internal static void OnActiveRenderPipelineAssetChanged(ScriptableObject from, ScriptableObject to)
		{
			Action<RenderPipelineAsset, RenderPipelineAsset> action = RenderPipelineManager.activeRenderPipelineAssetChanged;
			if (action != null)
			{
				action(from as RenderPipelineAsset, to as RenderPipelineAsset);
			}
		}

		// Token: 0x06000920 RID: 2336 RVA: 0x00015374 File Offset: 0x00013574
		[RequiredByNativeCode]
		internal static void HandleRenderPipelineChange(RenderPipelineAsset pipelineAsset)
		{
			bool flag = RenderPipelineManager.s_CurrentPipelineAsset != pipelineAsset;
			bool flag2 = flag;
			if (flag2)
			{
				RenderPipelineManager.CleanupRenderPipeline();
				RenderPipelineManager.s_CurrentPipelineAsset = pipelineAsset;
			}
		}

		// Token: 0x06000921 RID: 2337 RVA: 0x000153A4 File Offset: 0x000135A4
		[RequiredByNativeCode]
		internal static void CleanupRenderPipeline()
		{
			bool flag = RenderPipelineManager.currentPipeline != null && !RenderPipelineManager.currentPipeline.disposed;
			if (flag)
			{
				Action action = RenderPipelineManager.activeRenderPipelineDisposed;
				if (action != null)
				{
					action();
				}
				RenderPipelineManager.currentPipeline.Dispose();
				RenderPipelineManager.s_CurrentPipelineAsset = null;
				RenderPipelineManager.currentPipeline = null;
				SupportedRenderingFeatures.active = new SupportedRenderingFeatures();
			}
		}

		// Token: 0x06000922 RID: 2338 RVA: 0x00015404 File Offset: 0x00013604
		[RequiredByNativeCode]
		private static string GetCurrentPipelineAssetType()
		{
			return RenderPipelineManager.s_CurrentPipelineType;
		}

		// Token: 0x06000923 RID: 2339 RVA: 0x0001541C File Offset: 0x0001361C
		[RequiredByNativeCode]
		private static void DoRenderLoop_Internal(RenderPipelineAsset pipe, IntPtr loopPtr, Object renderRequest)
		{
			RenderPipelineManager.PrepareRenderPipeline(pipe);
			bool flag = RenderPipelineManager.currentPipeline == null;
			if (!flag)
			{
				ScriptableRenderContext scriptableRenderContext = new ScriptableRenderContext(loopPtr);
				RenderPipelineManager.s_Cameras.Clear();
				scriptableRenderContext.GetCameras(RenderPipelineManager.s_Cameras);
				bool flag2 = renderRequest == null;
				if (flag2)
				{
					RenderPipelineManager.currentPipeline.InternalRender(scriptableRenderContext, RenderPipelineManager.s_Cameras);
				}
				else
				{
					RenderPipelineManager.currentPipeline.InternalProcessRenderRequests<Object>(scriptableRenderContext, RenderPipelineManager.s_Cameras[0], renderRequest);
				}
				RenderPipelineManager.s_Cameras.Clear();
			}
		}

		// Token: 0x06000924 RID: 2340 RVA: 0x000154A0 File Offset: 0x000136A0
		internal static void PrepareRenderPipeline(RenderPipelineAsset pipelineAsset)
		{
			RenderPipelineManager.HandleRenderPipelineChange(pipelineAsset);
			bool flag = RenderPipelineManager.IsPipelineRequireCreation();
			if (flag)
			{
				RenderPipelineManager.currentPipeline = RenderPipelineManager.s_CurrentPipelineAsset.InternalCreatePipeline();
				Action action = RenderPipelineManager.activeRenderPipelineCreated;
				if (action != null)
				{
					action();
				}
			}
		}

		// Token: 0x06000925 RID: 2341 RVA: 0x000154E1 File Offset: 0x000136E1
		private static bool IsPipelineRequireCreation()
		{
			return RenderPipelineManager.s_CurrentPipelineAsset != null && (RenderPipelineManager.currentPipeline == null || RenderPipelineManager.currentPipeline.disposed);
		}

		// Token: 0x04000703 RID: 1795
		internal static RenderPipelineAsset s_CurrentPipelineAsset;

		// Token: 0x04000704 RID: 1796
		private static List<Camera> s_Cameras = new List<Camera>();

		// Token: 0x04000705 RID: 1797
		private static string s_CurrentPipelineType = "Built-in Pipeline";

		// Token: 0x04000706 RID: 1798
		private static RenderPipeline s_CurrentPipeline = null;

		// Token: 0x04000707 RID: 1799
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		[CompilerGenerated]
		private static Action activeRenderPipelineTypeChanged;

		// Token: 0x04000708 RID: 1800
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		[CompilerGenerated]
		private static Action<RenderPipelineAsset, RenderPipelineAsset> activeRenderPipelineAssetChanged;

		// Token: 0x04000709 RID: 1801
		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private static Action activeRenderPipelineCreated;

		// Token: 0x0400070A RID: 1802
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		[CompilerGenerated]
		private static Action activeRenderPipelineDisposed;
	}
}
