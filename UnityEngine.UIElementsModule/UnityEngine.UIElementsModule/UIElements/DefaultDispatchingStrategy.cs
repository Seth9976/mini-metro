using System;

namespace UnityEngine.UIElements
{
	// Token: 0x0200017B RID: 379
	internal class DefaultDispatchingStrategy : IEventDispatchingStrategy
	{
		// Token: 0x060009E6 RID: 2534 RVA: 0x0002D6AC File Offset: 0x0002B8AC
		public bool CanDispatchEvent(EventBase evt)
		{
			return !(evt is IMGUIEvent);
		}

		// Token: 0x060009E7 RID: 2535 RVA: 0x0002D6CC File Offset: 0x0002B8CC
		public void DispatchEvent(EventBase evt, IPanel panel)
		{
			VisualElement visualElement = evt.target as VisualElement;
			bool flag = visualElement != null && visualElement.panel == panel;
			if (flag)
			{
				evt.propagateToIMGUI = visualElement.isIMGUIContainer;
				EventDispatchUtilities.PropagateEvent(evt);
			}
			else
			{
				bool flag2 = !evt.isPropagationStopped && panel != null;
				if (flag2)
				{
					bool flag3 = evt.propagateToIMGUI || evt.eventTypeId == EventBase<MouseEnterWindowEvent>.TypeId() || evt.eventTypeId == EventBase<MouseLeaveWindowEvent>.TypeId();
					if (flag3)
					{
						EventDispatchUtilities.PropagateToIMGUIContainer(panel.visualTree, evt);
					}
				}
			}
			evt.stopDispatch = true;
		}
	}
}
