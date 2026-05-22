using System;

namespace UnityEngine.UIElements
{
	// Token: 0x02000212 RID: 530
	public interface IFocusRing
	{
		// Token: 0x06000D1E RID: 3358
		FocusChangeDirection GetFocusChangeDirection(Focusable currentFocusable, EventBase e);

		// Token: 0x06000D1F RID: 3359
		Focusable GetNextFocusable(Focusable currentFocusable, FocusChangeDirection direction);
	}
}
