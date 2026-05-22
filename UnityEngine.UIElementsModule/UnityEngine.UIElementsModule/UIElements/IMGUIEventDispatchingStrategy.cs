using System;

namespace UnityEngine.UIElements
{
	// Token: 0x0200019F RID: 415
	internal class IMGUIEventDispatchingStrategy : IEventDispatchingStrategy
	{
		// Token: 0x06000AC0 RID: 2752 RVA: 0x0002FD24 File Offset: 0x0002DF24
		public bool CanDispatchEvent(EventBase evt)
		{
			return evt is IMGUIEvent;
		}

		// Token: 0x06000AC1 RID: 2753 RVA: 0x0002FD40 File Offset: 0x0002DF40
		public void DispatchEvent(EventBase evt, IPanel panel)
		{
			bool flag = panel != null;
			if (flag)
			{
				EventDispatchUtilities.PropagateToIMGUIContainer(panel.visualTree, evt);
			}
			evt.propagateToIMGUI = false;
			evt.stopDispatch = true;
		}
	}
}
