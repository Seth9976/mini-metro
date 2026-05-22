using System;
using UnityEngine.Scripting.APIUpdating;

namespace UnityEngine.UIElements
{
	// Token: 0x0200020E RID: 526
	[MovedFrom(true, "UnityEditor.UIElements", "UnityEditor.UIElementsModule", null)]
	public abstract class BaseFieldMouseDragger
	{
		// Token: 0x06000CF1 RID: 3313 RVA: 0x00034962 File Offset: 0x00032B62
		public void SetDragZone(VisualElement dragElement)
		{
			this.SetDragZone(dragElement, new Rect(0f, 0f, -1f, -1f));
		}

		// Token: 0x06000CF2 RID: 3314
		public abstract void SetDragZone(VisualElement dragElement, Rect hotZone);
	}
}
