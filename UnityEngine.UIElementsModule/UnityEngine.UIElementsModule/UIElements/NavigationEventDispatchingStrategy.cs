using System;

namespace UnityEngine.UIElements
{
	// Token: 0x020001CC RID: 460
	internal class NavigationEventDispatchingStrategy : IEventDispatchingStrategy
	{
		// Token: 0x06000BA8 RID: 2984 RVA: 0x00031E0C File Offset: 0x0003000C
		public bool CanDispatchEvent(EventBase evt)
		{
			return evt is INavigationEvent;
		}

		// Token: 0x06000BA9 RID: 2985 RVA: 0x00031E28 File Offset: 0x00030028
		public void DispatchEvent(EventBase evt, IPanel panel)
		{
			bool flag = panel != null;
			if (flag)
			{
				if (evt.target == null)
				{
					evt.target = panel.focusController.GetLeafFocusedElement() ?? panel.visualTree;
				}
				EventDispatchUtilities.PropagateEvent(evt);
			}
			evt.propagateToIMGUI = false;
			evt.stopDispatch = true;
		}
	}
}
