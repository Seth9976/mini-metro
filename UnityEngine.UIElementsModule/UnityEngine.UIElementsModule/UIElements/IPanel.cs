using System;

namespace UnityEngine.UIElements
{
	// Token: 0x0200024A RID: 586
	public interface IPanel : IDisposable
	{
		// Token: 0x170002E5 RID: 741
		// (get) Token: 0x06000E4D RID: 3661
		VisualElement visualTree { get; }

		// Token: 0x170002E6 RID: 742
		// (get) Token: 0x06000E4E RID: 3662
		EventDispatcher dispatcher { get; }

		// Token: 0x170002E7 RID: 743
		// (get) Token: 0x06000E4F RID: 3663
		ContextType contextType { get; }

		// Token: 0x170002E8 RID: 744
		// (get) Token: 0x06000E50 RID: 3664
		FocusController focusController { get; }

		// Token: 0x06000E51 RID: 3665
		VisualElement Pick(Vector2 point);
	}
}
