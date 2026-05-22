using System;

namespace UnityEngine.UIElements
{
	// Token: 0x020001A5 RID: 421
	public class KeyDownEvent : KeyboardEventBase<KeyDownEvent>
	{
		// Token: 0x06000AE3 RID: 2787 RVA: 0x000300BB File Offset: 0x0002E2BB
		static KeyDownEvent()
		{
			EventBase<KeyDownEvent>.SetCreateFunction(() => new KeyDownEvent());
		}

		// Token: 0x06000AE4 RID: 2788 RVA: 0x000300D4 File Offset: 0x0002E2D4
		internal void GetEquivalentImguiEvent(Event outImguiEvent)
		{
			bool flag = base.imguiEvent != null;
			if (flag)
			{
				outImguiEvent.CopyFrom(base.imguiEvent);
			}
			else
			{
				outImguiEvent.type = EventType.KeyDown;
				outImguiEvent.modifiers = base.modifiers;
				outImguiEvent.character = base.character;
				outImguiEvent.keyCode = base.keyCode;
			}
		}

		// Token: 0x06000AE5 RID: 2789 RVA: 0x00030134 File Offset: 0x0002E334
		protected internal override void PostDispatch(IPanel panel)
		{
			base.PostDispatch(panel);
			bool flag;
			if (panel.contextType == ContextType.Editor)
			{
				Event imguiEvent = base.imguiEvent;
				flag = imguiEvent == null || imguiEvent.type != EventType.Used;
			}
			else
			{
				flag = false;
			}
			bool flag2 = flag;
			if (flag2)
			{
				this.SendEquivalentNavigationEventIfAny(panel);
			}
		}

		// Token: 0x06000AE6 RID: 2790 RVA: 0x00030180 File Offset: 0x0002E380
		private void SendEquivalentNavigationEventIfAny(IPanel panel)
		{
			bool flag = base.character == '\n' || base.character == '\u0003' || base.character == '\n' || base.character == ' ';
			if (flag)
			{
				using (NavigationSubmitEvent pooled = NavigationEventBase<NavigationSubmitEvent>.GetPooled(NavigationDeviceType.Keyboard, base.modifiers))
				{
					pooled.target = base.leafTarget;
					panel.visualTree.SendEvent(pooled);
				}
			}
			else
			{
				bool flag2 = base.keyCode == KeyCode.Escape;
				if (flag2)
				{
					using (NavigationCancelEvent pooled2 = NavigationEventBase<NavigationCancelEvent>.GetPooled(NavigationDeviceType.Keyboard, base.modifiers))
					{
						pooled2.target = base.leafTarget;
						panel.visualTree.SendEvent(pooled2);
					}
				}
				else
				{
					bool flag3 = this.ShouldSendNavigationMoveEvent();
					if (flag3)
					{
						using (NavigationMoveEvent pooled3 = NavigationMoveEvent.GetPooled(base.shiftKey ? NavigationMoveEvent.Direction.Previous : NavigationMoveEvent.Direction.Next, NavigationDeviceType.Keyboard, base.modifiers))
						{
							pooled3.target = base.leafTarget;
							panel.visualTree.SendEvent(pooled3);
						}
					}
					else
					{
						bool flag4 = base.keyCode == KeyCode.RightArrow || base.keyCode == KeyCode.LeftArrow || base.keyCode == KeyCode.UpArrow || base.keyCode == KeyCode.DownArrow;
						if (flag4)
						{
							Vector2 vector = ((base.keyCode == KeyCode.RightArrow) ? Vector2.right : ((base.keyCode == KeyCode.LeftArrow) ? Vector2.left : ((base.keyCode == KeyCode.UpArrow) ? Vector2.up : Vector2.down)));
							using (NavigationMoveEvent pooled4 = NavigationMoveEvent.GetPooled(vector, NavigationDeviceType.Keyboard, base.modifiers))
							{
								pooled4.target = base.leafTarget;
								panel.visualTree.SendEvent(pooled4);
							}
						}
					}
				}
			}
		}
	}
}
