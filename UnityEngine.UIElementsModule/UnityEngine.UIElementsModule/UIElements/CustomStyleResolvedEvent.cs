using System;

namespace UnityEngine.UIElements
{
	// Token: 0x020001FD RID: 509
	[EventCategory(EventCategory.Style)]
	public class CustomStyleResolvedEvent : EventBase<CustomStyleResolvedEvent>
	{
		// Token: 0x06000CB6 RID: 3254 RVA: 0x000345C0 File Offset: 0x000327C0
		static CustomStyleResolvedEvent()
		{
			EventBase<CustomStyleResolvedEvent>.SetCreateFunction(() => new CustomStyleResolvedEvent());
		}

		// Token: 0x17000293 RID: 659
		// (get) Token: 0x06000CB7 RID: 3255 RVA: 0x000345DC File Offset: 0x000327DC
		public ICustomStyle customStyle
		{
			get
			{
				VisualElement visualElement = base.target as VisualElement;
				return (visualElement != null) ? visualElement.customStyle : null;
			}
		}
	}
}
