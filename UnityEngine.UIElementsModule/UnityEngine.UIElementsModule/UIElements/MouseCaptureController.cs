using System;

namespace UnityEngine.UIElements
{
	// Token: 0x02000238 RID: 568
	public static class MouseCaptureController
	{
		// Token: 0x06000E22 RID: 3618 RVA: 0x000396B8 File Offset: 0x000378B8
		public static bool HasMouseCapture(this IEventHandler handler)
		{
			VisualElement visualElement = handler as VisualElement;
			return visualElement.HasPointerCapture(PointerId.mousePointerId);
		}

		// Token: 0x06000E23 RID: 3619 RVA: 0x000396DC File Offset: 0x000378DC
		public static void CaptureMouse(this IEventHandler handler)
		{
			VisualElement visualElement = handler as VisualElement;
			bool flag = visualElement != null;
			if (flag)
			{
				visualElement.CapturePointer(PointerId.mousePointerId);
				visualElement.panel.ProcessPointerCapture(PointerId.mousePointerId);
			}
		}

		// Token: 0x06000E24 RID: 3620 RVA: 0x00039718 File Offset: 0x00037918
		public static void ReleaseMouse(this IEventHandler handler)
		{
			VisualElement visualElement = handler as VisualElement;
			bool flag = visualElement != null;
			if (flag)
			{
				visualElement.ReleasePointer(PointerId.mousePointerId);
				visualElement.panel.ProcessPointerCapture(PointerId.mousePointerId);
			}
		}
	}
}
