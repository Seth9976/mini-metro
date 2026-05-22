using System;

namespace UnityEngine.UIElements
{
	// Token: 0x0200016D RID: 365
	public abstract class MouseCaptureEventBase<T> : PointerCaptureEventBase<T> where T : MouseCaptureEventBase<T>, new()
	{
		// Token: 0x060009BA RID: 2490 RVA: 0x0002D2FF File Offset: 0x0002B4FF
		protected override void Init()
		{
			base.Init();
		}
	}
}
