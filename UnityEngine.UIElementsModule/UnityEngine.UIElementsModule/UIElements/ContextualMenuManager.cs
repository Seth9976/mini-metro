using System;

namespace UnityEngine.UIElements
{
	// Token: 0x02000046 RID: 70
	public abstract class ContextualMenuManager
	{
		// Token: 0x1700008A RID: 138
		// (get) Token: 0x0600029E RID: 670 RVA: 0x0000C0A5 File Offset: 0x0000A2A5
		// (set) Token: 0x0600029F RID: 671 RVA: 0x0000C0AD File Offset: 0x0000A2AD
		internal bool displayMenuHandledOSX { get; set; }

		// Token: 0x060002A0 RID: 672
		public abstract void DisplayMenuIfEventMatches(EventBase evt, IEventHandler eventHandler);

		// Token: 0x060002A1 RID: 673 RVA: 0x0000C0B8 File Offset: 0x0000A2B8
		public void DisplayMenu(EventBase triggerEvent, IEventHandler target)
		{
			DropdownMenu dropdownMenu = new DropdownMenu();
			int num;
			int button;
			using (ContextualMenuPopulateEvent pooled = ContextualMenuPopulateEvent.GetPooled(triggerEvent, dropdownMenu, target, this))
			{
				IPointerEvent pointerEvent = triggerEvent as IPointerEvent;
				num = ((pointerEvent != null) ? pointerEvent.pointerId : PointerId.mousePointerId);
				button = pooled.button;
				if (target != null)
				{
					target.SendEvent(pooled);
				}
			}
			bool flag = Application.platform == RuntimePlatform.OSXEditor || Application.platform == RuntimePlatform.OSXPlayer;
			if (flag)
			{
				this.displayMenuHandledOSX = true;
				bool flag2 = button >= 0;
				if (flag2)
				{
					PointerDeviceState.ReleaseButton(num, button);
				}
			}
		}

		// Token: 0x060002A2 RID: 674
		protected internal abstract void DoDisplayMenu(DropdownMenu menu, EventBase triggerEvent);
	}
}
