using System;
using UnityEngine.Scripting;

namespace UnityEngine.Rendering
{
	// Token: 0x0200025D RID: 605
	[RequiredByNativeCode]
	public class OnDemandRendering
	{
		// Token: 0x17000198 RID: 408
		// (get) Token: 0x060008E0 RID: 2272 RVA: 0x00014CC8 File Offset: 0x00012EC8
		public static int renderFrameInterval
		{
			get
			{
				return OnDemandRendering.m_RenderFrameInterval;
			}
		}

		// Token: 0x060008E1 RID: 2273 RVA: 0x00014CDF File Offset: 0x00012EDF
		[RequiredByNativeCode]
		internal static void GetRenderFrameInterval(out int frameInterval)
		{
			frameInterval = OnDemandRendering.renderFrameInterval;
		}

		// Token: 0x0400069F RID: 1695
		private static int m_RenderFrameInterval = 1;
	}
}
