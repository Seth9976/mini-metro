using System;

namespace UnityEngine.UIElements
{
	// Token: 0x0200015A RID: 346
	public class DropdownMenuEventInfo
	{
		// Token: 0x0600097F RID: 2431 RVA: 0x0002C59C File Offset: 0x0002A79C
		public DropdownMenuEventInfo(EventBase e)
		{
			IMouseEvent mouseEvent = e as IMouseEvent;
			bool flag = mouseEvent != null;
			if (flag)
			{
				this.<mousePosition>k__BackingField = mouseEvent.mousePosition;
				this.<localMousePosition>k__BackingField = mouseEvent.localMousePosition;
				this.<modifiers>k__BackingField = mouseEvent.modifiers;
				this.<character>k__BackingField = '\0';
				this.<keyCode>k__BackingField = KeyCode.None;
			}
			else
			{
				IKeyboardEvent keyboardEvent = e as IKeyboardEvent;
				bool flag2 = keyboardEvent != null;
				if (flag2)
				{
					this.<character>k__BackingField = keyboardEvent.character;
					this.<keyCode>k__BackingField = keyboardEvent.keyCode;
					this.<modifiers>k__BackingField = keyboardEvent.modifiers;
					this.<mousePosition>k__BackingField = Vector2.zero;
					this.<localMousePosition>k__BackingField = Vector2.zero;
				}
			}
		}
	}
}
