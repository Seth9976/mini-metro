using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

namespace UnityEngine.UIElements
{
	// Token: 0x02000139 RID: 313
	internal class DefaultEventSystem
	{
		// Token: 0x170001AF RID: 431
		// (get) Token: 0x0600089C RID: 2204 RVA: 0x000280FD File Offset: 0x000262FD
		private bool isAppFocused
		{
			get
			{
				return Application.isFocused;
			}
		}

		// Token: 0x170001B0 RID: 432
		// (get) Token: 0x0600089D RID: 2205 RVA: 0x00028104 File Offset: 0x00026304
		internal DefaultEventSystem.IInput input
		{
			get
			{
				DefaultEventSystem.IInput input;
				if ((input = this.m_Input) == null)
				{
					input = (this.m_Input = this.GetDefaultInput());
				}
				return input;
			}
		}

		// Token: 0x0600089E RID: 2206 RVA: 0x0002812C File Offset: 0x0002632C
		private DefaultEventSystem.IInput GetDefaultInput()
		{
			DefaultEventSystem.IInput input = new DefaultEventSystem.Input();
			try
			{
				input.GetAxisRaw(this.m_HorizontalAxis);
			}
			catch (InvalidOperationException)
			{
				input = new DefaultEventSystem.NoInput();
				Debug.LogWarning("UI Toolkit is currently relying on the legacy Input Manager for its active input source, but the legacy Input Manager is not available using your current Project Settings. Some UI Toolkit functionality might be missing or not working properly as a result. To fix this problem, you can enable \"Input Manager (old)\" or \"Both\" in the Active Input Source setting of the Player section. UI Toolkit is using its internal default event system to process input. Alternatively, you may activate new Input System support with UI Toolkit by adding an EventSystem component to your active scene.");
			}
			return input;
		}

		// Token: 0x0600089F RID: 2207 RVA: 0x0002817C File Offset: 0x0002637C
		private bool ShouldIgnoreEventsOnAppNotFocused()
		{
			OperatingSystemFamily operatingSystemFamily = SystemInfo.operatingSystemFamily;
			OperatingSystemFamily operatingSystemFamily2 = operatingSystemFamily;
			return operatingSystemFamily2 - OperatingSystemFamily.MacOSX <= 2;
		}

		// Token: 0x170001B1 RID: 433
		// (get) Token: 0x060008A0 RID: 2208 RVA: 0x000281A3 File Offset: 0x000263A3
		// (set) Token: 0x060008A1 RID: 2209 RVA: 0x000281AC File Offset: 0x000263AC
		public BaseRuntimePanel focusedPanel
		{
			get
			{
				return this.m_FocusedPanel;
			}
			set
			{
				bool flag = this.m_FocusedPanel != value;
				if (flag)
				{
					BaseRuntimePanel focusedPanel = this.m_FocusedPanel;
					if (focusedPanel != null)
					{
						focusedPanel.Blur();
					}
					this.m_FocusedPanel = value;
					BaseRuntimePanel focusedPanel2 = this.m_FocusedPanel;
					if (focusedPanel2 != null)
					{
						focusedPanel2.Focus();
					}
				}
			}
		}

		// Token: 0x060008A2 RID: 2210 RVA: 0x000281F8 File Offset: 0x000263F8
		public void Update(DefaultEventSystem.UpdateMode updateMode = DefaultEventSystem.UpdateMode.Always)
		{
			bool flag = !this.isAppFocused && this.ShouldIgnoreEventsOnAppNotFocused() && updateMode == DefaultEventSystem.UpdateMode.IgnoreIfAppNotFocused;
			if (!flag)
			{
				this.m_SendingPenEvent = this.ProcessPenEvents();
				bool flag2 = !this.m_SendingPenEvent;
				if (flag2)
				{
					this.m_SendingTouchEvents = this.ProcessTouchEvents();
				}
				bool flag3 = !this.m_SendingPenEvent && !this.m_SendingTouchEvents;
				if (flag3)
				{
					this.ProcessMouseEvents();
				}
				else
				{
					this.m_MouseProcessedAtLeastOnce = false;
				}
				using (this.FocusBasedEventSequence())
				{
					this.SendIMGUIEvents();
					this.SendInputEvents();
				}
			}
		}

		// Token: 0x060008A3 RID: 2211 RVA: 0x000282A8 File Offset: 0x000264A8
		internal DefaultEventSystem.FocusBasedEventSequenceContext FocusBasedEventSequence()
		{
			return new DefaultEventSystem.FocusBasedEventSequenceContext(this);
		}

		// Token: 0x060008A4 RID: 2212 RVA: 0x000282C0 File Offset: 0x000264C0
		private void SendIMGUIEvents()
		{
			bool flag = true;
			while (Event.PopEvent(this.m_Event))
			{
				bool flag2 = this.m_Event.type == EventType.Ignore || this.m_Event.type == EventType.Repaint || this.m_Event.type == EventType.Layout;
				if (!flag2)
				{
					this.m_CurrentModifiers = (flag ? this.m_Event.modifiers : (this.m_CurrentModifiers | this.m_Event.modifiers));
					flag = false;
					bool flag3 = this.m_Event.type == EventType.KeyUp || this.m_Event.type == EventType.KeyDown;
					if (flag3)
					{
						this.SendFocusBasedEvent<DefaultEventSystem>((DefaultEventSystem self) => UIElementsRuntimeUtility.CreateEvent(self.m_Event), this);
						this.ProcessTabEvent(this.m_Event, this.m_CurrentModifiers);
					}
					else
					{
						bool flag4 = this.m_Event.type == EventType.ScrollWheel;
						if (flag4)
						{
							int? num;
							Vector2 vector = UIElementsRuntimeUtility.MultiDisplayBottomLeftToPanelPosition(this.input.mousePosition, out num);
							Vector2 vector2 = vector - this.m_LastMousePosition;
							Vector2 delta = this.m_Event.delta;
							this.SendPositionBasedEvent<ValueTuple<EventModifiers, Vector2>>(vector, vector2, PointerId.mousePointerId, num, (Vector3 panelPosition, Vector3 _, [TupleElementNames(new string[] { "modifiers", "scrollDelta" })] ValueTuple<EventModifiers, Vector2> t) => WheelEvent.GetPooled(t.Item2, panelPosition, t.Item1), new ValueTuple<EventModifiers, Vector2>(this.m_CurrentModifiers, delta), false);
						}
						else
						{
							bool flag5 = (!this.m_SendingTouchEvents && !this.m_SendingPenEvent && this.m_Event.pointerType != PointerType.Mouse) || this.m_Event.type == EventType.MouseEnterWindow || this.m_Event.type == EventType.MouseLeaveWindow;
							if (flag5)
							{
								int num2 = ((this.m_Event.pointerType == PointerType.Mouse) ? PointerId.mousePointerId : ((this.m_Event.pointerType == PointerType.Touch) ? PointerId.touchPointerIdBase : PointerId.penPointerIdBase));
								int? num3;
								Vector3 vector3 = UIElementsRuntimeUtility.MultiDisplayToLocalScreenPosition(this.m_Event.mousePosition, out num3);
								Vector2 delta2 = this.m_Event.delta;
								this.SendPositionBasedEvent<Event>(vector3, delta2, num2, num3, delegate(Vector3 panelPosition, Vector3 panelDelta, Event evt)
								{
									evt.mousePosition = panelPosition;
									evt.delta = panelDelta;
									return UIElementsRuntimeUtility.CreateEvent(evt);
								}, this.m_Event, this.m_Event.type == EventType.MouseDown || this.m_Event.type == EventType.TouchDown);
							}
						}
					}
				}
			}
		}

		// Token: 0x060008A5 RID: 2213 RVA: 0x00028544 File Offset: 0x00026744
		private void ProcessMouseEvents()
		{
			bool flag = !this.input.mousePresent;
			if (!flag)
			{
				int? num;
				Vector2 vector = UIElementsRuntimeUtility.MultiDisplayBottomLeftToPanelPosition(this.input.mousePosition, out num);
				Vector2 vector2 = vector - this.m_LastMousePosition;
				bool flag2 = !this.m_MouseProcessedAtLeastOnce;
				if (flag2)
				{
					vector2 = Vector2.zero;
					this.m_LastMousePosition = vector;
					this.m_MouseProcessedAtLeastOnce = true;
				}
				else
				{
					bool flag3 = !Mathf.Approximately(vector2.x, 0f) || !Mathf.Approximately(vector2.y, 0f);
					if (flag3)
					{
						this.m_LastMousePosition = vector;
						this.SendPositionBasedEvent<DefaultEventSystem>(vector, vector2, PointerId.mousePointerId, num, (Vector3 panelPosition, Vector3 panelDelta, DefaultEventSystem self) => PointerEventBase<PointerMoveEvent>.GetPooled(EventType.MouseMove, panelPosition, panelDelta, -1, 0, self.m_CurrentModifiers), this, false);
					}
				}
				int mouseButtonCount = this.input.mouseButtonCount;
				for (int i = 0; i < mouseButtonCount; i++)
				{
					bool mouseButtonDown = this.input.GetMouseButtonDown(i);
					if (mouseButtonDown)
					{
						bool flag4 = this.m_LastMousePressButton != i || this.input.unscaledTime >= this.m_NextMousePressTime;
						if (flag4)
						{
							this.m_LastMousePressButton = i;
							this.m_LastMouseClickCount = 0;
						}
						int num2 = this.m_LastMouseClickCount + 1;
						this.m_LastMouseClickCount = num2;
						int num3 = num2;
						this.m_NextMousePressTime = this.input.unscaledTime + this.input.doubleClickTime;
						this.SendPositionBasedEvent<ValueTuple<int, int, EventModifiers>>(vector, vector2, PointerId.mousePointerId, num, (Vector3 panelPosition, Vector3 panelDelta, [TupleElementNames(new string[] { "button", "clickCount", "modifiers" })] ValueTuple<int, int, EventModifiers> t) => PointerEventHelper.GetPooled(EventType.MouseDown, panelPosition, panelDelta, t.Item1, t.Item2, t.Item3), new ValueTuple<int, int, EventModifiers>(i, num3, this.m_CurrentModifiers), true);
					}
					bool mouseButtonUp = this.input.GetMouseButtonUp(i);
					if (mouseButtonUp)
					{
						int lastMouseClickCount = this.m_LastMouseClickCount;
						this.SendPositionBasedEvent<ValueTuple<int, int, EventModifiers>>(vector, vector2, PointerId.mousePointerId, num, (Vector3 panelPosition, Vector3 panelDelta, [TupleElementNames(new string[] { "button", "clickCount", "modifiers" })] ValueTuple<int, int, EventModifiers> t) => PointerEventHelper.GetPooled(EventType.MouseUp, panelPosition, panelDelta, t.Item1, t.Item2, t.Item3), new ValueTuple<int, int, EventModifiers>(i, lastMouseClickCount, this.m_CurrentModifiers), false);
					}
				}
			}
		}

		// Token: 0x060008A6 RID: 2214 RVA: 0x00028788 File Offset: 0x00026988
		private void SendInputEvents()
		{
			bool flag = this.ShouldSendMoveFromInput();
			bool flag2 = flag;
			if (flag2)
			{
				this.SendFocusBasedEvent<DefaultEventSystem>((DefaultEventSystem self) => NavigationMoveEvent.GetPooled(self.GetRawMoveVector(), self.m_IsMoveFromKeyboard ? NavigationDeviceType.Keyboard : NavigationDeviceType.NonKeyboard, self.m_CurrentModifiers), this);
			}
			bool buttonDown = this.input.GetButtonDown(this.m_SubmitButton);
			if (buttonDown)
			{
				this.SendFocusBasedEvent<DefaultEventSystem>((DefaultEventSystem self) => NavigationEventBase<NavigationSubmitEvent>.GetPooled(self.input.anyKey ? NavigationDeviceType.Keyboard : NavigationDeviceType.NonKeyboard, self.m_CurrentModifiers), this);
			}
			bool buttonDown2 = this.input.GetButtonDown(this.m_CancelButton);
			if (buttonDown2)
			{
				this.SendFocusBasedEvent<DefaultEventSystem>((DefaultEventSystem self) => NavigationEventBase<NavigationCancelEvent>.GetPooled(self.input.anyKey ? NavigationDeviceType.Keyboard : NavigationDeviceType.NonKeyboard, self.m_CurrentModifiers), this);
			}
		}

		// Token: 0x060008A7 RID: 2215 RVA: 0x00028847 File Offset: 0x00026A47
		internal void OnFocusEvent(RuntimePanel panel, FocusEvent evt)
		{
			this.focusedPanel = panel;
		}

		// Token: 0x060008A8 RID: 2216 RVA: 0x00028854 File Offset: 0x00026A54
		internal void SendFocusBasedEvent<TArg>(Func<TArg, EventBase> evtFactory, TArg arg)
		{
			bool flag = this.m_PreviousFocusedPanel != null;
			if (flag)
			{
				using (EventBase eventBase = evtFactory(arg))
				{
					eventBase.target = this.m_PreviousFocusedElement ?? this.m_PreviousFocusedPanel.visualTree;
					this.m_PreviousFocusedPanel.visualTree.SendEvent(eventBase);
					this.UpdateFocusedPanel(this.m_PreviousFocusedPanel);
					return;
				}
			}
			List<Panel> sortedPlayerPanels = UIElementsRuntimeUtility.GetSortedPlayerPanels();
			for (int i = sortedPlayerPanels.Count - 1; i >= 0; i--)
			{
				Panel panel = sortedPlayerPanels[i];
				BaseRuntimePanel baseRuntimePanel = panel as BaseRuntimePanel;
				bool flag2 = baseRuntimePanel != null;
				if (flag2)
				{
					using (EventBase eventBase2 = evtFactory(arg))
					{
						eventBase2.target = baseRuntimePanel.visualTree;
						baseRuntimePanel.visualTree.SendEvent(eventBase2);
						bool flag3 = baseRuntimePanel.focusController.focusedElement != null;
						if (flag3)
						{
							this.focusedPanel = baseRuntimePanel;
							break;
						}
						bool isPropagationStopped = eventBase2.isPropagationStopped;
						if (isPropagationStopped)
						{
							break;
						}
					}
				}
			}
		}

		// Token: 0x060008A9 RID: 2217 RVA: 0x00028994 File Offset: 0x00026B94
		private void SendPositionBasedEvent<TArg>(Vector3 mousePosition, Vector3 delta, int pointerId, int? targetDisplay, Func<Vector3, Vector3, TArg, EventBase> evtFactory, TArg arg, bool deselectIfNoTarget = false)
		{
			bool flag = this.focusedPanel != null;
			if (flag)
			{
				this.UpdateFocusedPanel(this.focusedPanel);
			}
			IPanel panel = PointerDeviceState.GetPlayerPanelWithSoftPointerCapture(pointerId);
			IEventHandler capturingElement = RuntimePanel.s_EventDispatcher.pointerState.GetCapturingElement(pointerId);
			VisualElement visualElement = capturingElement as VisualElement;
			bool flag2 = visualElement != null;
			if (flag2)
			{
				panel = visualElement.panel;
			}
			BaseRuntimePanel baseRuntimePanel = null;
			Vector2 zero = Vector2.zero;
			Vector2 zero2 = Vector2.zero;
			BaseRuntimePanel baseRuntimePanel2 = panel as BaseRuntimePanel;
			bool flag3 = baseRuntimePanel2 != null;
			if (flag3)
			{
				baseRuntimePanel = baseRuntimePanel2;
				baseRuntimePanel.ScreenToPanel(mousePosition, delta, out zero, out zero2, false);
			}
			else
			{
				List<Panel> sortedPlayerPanels = UIElementsRuntimeUtility.GetSortedPlayerPanels();
				for (int i = sortedPlayerPanels.Count - 1; i >= 0; i--)
				{
					BaseRuntimePanel baseRuntimePanel3 = sortedPlayerPanels[i] as BaseRuntimePanel;
					bool flag4;
					if (baseRuntimePanel3 != null)
					{
						if (targetDisplay != null)
						{
							int targetDisplay2 = baseRuntimePanel3.targetDisplay;
							int? num = targetDisplay;
							flag4 = (targetDisplay2 == num.GetValueOrDefault()) & (num != null);
						}
						else
						{
							flag4 = true;
						}
					}
					else
					{
						flag4 = false;
					}
					bool flag5 = flag4;
					if (flag5)
					{
						bool flag6 = baseRuntimePanel3.ScreenToPanel(mousePosition, delta, out zero, out zero2, false) && baseRuntimePanel3.Pick(zero) != null;
						if (flag6)
						{
							baseRuntimePanel = baseRuntimePanel3;
							break;
						}
					}
				}
			}
			BaseRuntimePanel baseRuntimePanel4 = PointerDeviceState.GetPanel(pointerId, ContextType.Player) as BaseRuntimePanel;
			bool flag7 = baseRuntimePanel4 != baseRuntimePanel;
			if (flag7)
			{
				if (baseRuntimePanel4 != null)
				{
					baseRuntimePanel4.PointerLeavesPanel(pointerId, baseRuntimePanel4.ScreenToPanel(mousePosition));
				}
				if (baseRuntimePanel != null)
				{
					baseRuntimePanel.PointerEntersPanel(pointerId, zero);
				}
			}
			bool flag8 = baseRuntimePanel != null;
			if (flag8)
			{
				using (EventBase eventBase = evtFactory(zero, zero2, arg))
				{
					baseRuntimePanel.visualTree.SendEvent(eventBase);
					bool processedByFocusController = eventBase.processedByFocusController;
					if (processedByFocusController)
					{
						this.UpdateFocusedPanel(baseRuntimePanel);
					}
					bool flag9 = eventBase.eventTypeId == EventBase<PointerDownEvent>.TypeId();
					if (flag9)
					{
						PointerDeviceState.SetPlayerPanelWithSoftPointerCapture(pointerId, baseRuntimePanel);
					}
					else
					{
						bool flag10 = eventBase.eventTypeId == EventBase<PointerUpEvent>.TypeId() && ((PointerUpEvent)eventBase).pressedButtons == 0;
						if (flag10)
						{
							PointerDeviceState.SetPlayerPanelWithSoftPointerCapture(pointerId, null);
						}
					}
				}
			}
			else if (deselectIfNoTarget)
			{
				this.focusedPanel = null;
			}
		}

		// Token: 0x060008AA RID: 2218 RVA: 0x00028C00 File Offset: 0x00026E00
		private void UpdateFocusedPanel(BaseRuntimePanel runtimePanel)
		{
			bool flag = runtimePanel.focusController.focusedElement != null;
			if (flag)
			{
				this.focusedPanel = runtimePanel;
			}
			else
			{
				bool flag2 = this.focusedPanel == runtimePanel;
				if (flag2)
				{
					this.focusedPanel = null;
				}
			}
		}

		// Token: 0x060008AB RID: 2219 RVA: 0x00028C44 File Offset: 0x00026E44
		private static EventBase MakeTouchEvent(Touch touch, EventModifiers modifiers)
		{
			EventBase eventBase;
			switch (touch.phase)
			{
			case TouchPhase.Began:
				eventBase = PointerEventBase<PointerDownEvent>.GetPooled(touch, modifiers);
				break;
			case TouchPhase.Moved:
				eventBase = PointerEventBase<PointerMoveEvent>.GetPooled(touch, modifiers);
				break;
			case TouchPhase.Stationary:
				eventBase = PointerEventBase<PointerStationaryEvent>.GetPooled(touch, modifiers);
				break;
			case TouchPhase.Ended:
				eventBase = PointerEventBase<PointerUpEvent>.GetPooled(touch, modifiers);
				break;
			case TouchPhase.Canceled:
				eventBase = PointerEventBase<PointerCancelEvent>.GetPooled(touch, modifiers);
				break;
			default:
				eventBase = null;
				break;
			}
			return eventBase;
		}

		// Token: 0x060008AC RID: 2220 RVA: 0x00028CB0 File Offset: 0x00026EB0
		private static EventBase MakePenEvent(PenData pen, EventModifiers modifiers)
		{
			switch (pen.contactType)
			{
			case PenEventType.PenDown:
				return PointerEventBase<PointerDownEvent>.GetPooled(pen, modifiers);
			case PenEventType.PenUp:
				return PointerEventBase<PointerUpEvent>.GetPooled(pen, modifiers);
			}
			return null;
		}

		// Token: 0x060008AD RID: 2221 RVA: 0x00028CF4 File Offset: 0x00026EF4
		private bool ProcessTouchEvents()
		{
			for (int i = 0; i < this.input.touchCount; i++)
			{
				Touch touch = this.input.GetTouch(i);
				bool flag = touch.type == TouchType.Indirect;
				if (!flag)
				{
					int? num;
					touch.position = UIElementsRuntimeUtility.MultiDisplayBottomLeftToPanelPosition(touch.position, out num);
					int? num2;
					touch.rawPosition = UIElementsRuntimeUtility.MultiDisplayBottomLeftToPanelPosition(touch.rawPosition, out num2);
					touch.deltaPosition = UIElementsRuntimeUtility.ScreenBottomLeftToPanelDelta(touch.deltaPosition);
					this.SendPositionBasedEvent<Touch>(touch.position, touch.deltaPosition, PointerId.touchPointerIdBase + touch.fingerId, num, delegate(Vector3 panelPosition, Vector3 panelDelta, Touch _touch)
					{
						_touch.position = panelPosition;
						_touch.deltaPosition = panelDelta;
						return DefaultEventSystem.MakeTouchEvent(_touch, EventModifiers.None);
					}, touch, false);
				}
			}
			return this.input.touchCount > 0;
		}

		// Token: 0x060008AE RID: 2222 RVA: 0x00028DE8 File Offset: 0x00026FE8
		private bool ProcessPenEvents()
		{
			PenData lastPenContactEvent = this.input.GetLastPenContactEvent();
			bool flag = lastPenContactEvent.contactType == PenEventType.NoContact;
			bool flag2;
			if (flag)
			{
				flag2 = false;
			}
			else
			{
				this.SendPositionBasedEvent<PenData>(lastPenContactEvent.position, lastPenContactEvent.deltaPos, PointerId.penPointerIdBase, null, delegate(Vector3 panelPosition, Vector3 panelDelta, PenData _pen)
				{
					_pen.position = panelPosition;
					_pen.deltaPos = panelDelta;
					return DefaultEventSystem.MakePenEvent(_pen, EventModifiers.None);
				}, lastPenContactEvent, false);
				this.input.ClearLastPenContactEvent();
				flag2 = true;
			}
			return flag2;
		}

		// Token: 0x060008AF RID: 2223 RVA: 0x00028E70 File Offset: 0x00027070
		private Vector2 GetRawMoveVector()
		{
			Vector2 zero = Vector2.zero;
			zero.x = this.input.GetAxisRaw(this.m_HorizontalAxis);
			zero.y = this.input.GetAxisRaw(this.m_VerticalAxis);
			bool buttonDown = this.input.GetButtonDown(this.m_HorizontalAxis);
			if (buttonDown)
			{
				bool flag = zero.x < 0f;
				if (flag)
				{
					zero.x = -1f;
				}
				bool flag2 = zero.x > 0f;
				if (flag2)
				{
					zero.x = 1f;
				}
			}
			bool buttonDown2 = this.input.GetButtonDown(this.m_VerticalAxis);
			if (buttonDown2)
			{
				bool flag3 = zero.y < 0f;
				if (flag3)
				{
					zero.y = -1f;
				}
				bool flag4 = zero.y > 0f;
				if (flag4)
				{
					zero.y = 1f;
				}
			}
			return zero;
		}

		// Token: 0x060008B0 RID: 2224 RVA: 0x00028F64 File Offset: 0x00027164
		private bool ShouldSendMoveFromInput()
		{
			float unscaledTime = this.input.unscaledTime;
			Vector2 rawMoveVector = this.GetRawMoveVector();
			bool flag = Mathf.Approximately(rawMoveVector.x, 0f) && Mathf.Approximately(rawMoveVector.y, 0f);
			bool flag2;
			if (flag)
			{
				this.m_ConsecutiveMoveCount = 0;
				this.m_IsMoveFromKeyboard = false;
				flag2 = false;
			}
			else
			{
				bool flag3 = this.input.GetButtonDown(this.m_HorizontalAxis) || this.input.GetButtonDown(this.m_VerticalAxis);
				bool flag4 = Vector2.Dot(rawMoveVector, this.m_LastMoveVector) > 0f;
				bool flag5 = !flag3;
				if (flag5)
				{
					bool flag6 = flag4 && this.m_ConsecutiveMoveCount == 1;
					if (flag6)
					{
						flag3 = unscaledTime > this.m_PrevActionTime + this.m_RepeatDelay;
					}
					else
					{
						flag3 = unscaledTime > this.m_PrevActionTime + 1f / this.m_InputActionsPerSecond;
					}
				}
				bool flag7 = !flag3;
				if (flag7)
				{
					flag2 = false;
				}
				else
				{
					NavigationMoveEvent.Direction direction = NavigationMoveEvent.DetermineMoveDirection(rawMoveVector.x, rawMoveVector.y, 0.6f);
					bool flag8 = direction > NavigationMoveEvent.Direction.None;
					if (flag8)
					{
						bool flag9 = !flag4;
						if (flag9)
						{
							this.m_ConsecutiveMoveCount = 0;
						}
						this.m_ConsecutiveMoveCount++;
						this.m_PrevActionTime = unscaledTime;
						this.m_LastMoveVector = rawMoveVector;
						this.m_IsMoveFromKeyboard |= this.input.anyKey;
					}
					else
					{
						this.m_ConsecutiveMoveCount = 0;
						this.m_IsMoveFromKeyboard = false;
					}
					flag2 = direction > NavigationMoveEvent.Direction.None;
				}
			}
			return flag2;
		}

		// Token: 0x060008B1 RID: 2225 RVA: 0x000290E8 File Offset: 0x000272E8
		private void ProcessTabEvent(Event e, EventModifiers modifiers)
		{
			bool flag = e.ShouldSendNavigationMoveEventRuntime();
			if (flag)
			{
				NavigationMoveEvent.Direction direction = (e.shift ? NavigationMoveEvent.Direction.Previous : NavigationMoveEvent.Direction.Next);
				this.SendFocusBasedEvent<ValueTuple<NavigationMoveEvent.Direction, EventModifiers, DefaultEventSystem.IInput>>(([TupleElementNames(new string[] { "direction", "modifiers", "input" })] ValueTuple<NavigationMoveEvent.Direction, EventModifiers, DefaultEventSystem.IInput> t) => NavigationMoveEvent.GetPooled(t.Item1, t.Item3.anyKey ? NavigationDeviceType.Keyboard : NavigationDeviceType.NonKeyboard, t.Item2), new ValueTuple<NavigationMoveEvent.Direction, EventModifiers, DefaultEventSystem.IInput>(direction, modifiers, this.input));
			}
		}

		// Token: 0x040004D4 RID: 1236
		internal static Func<bool> IsEditorRemoteConnected = () => false;

		// Token: 0x040004D5 RID: 1237
		private DefaultEventSystem.IInput m_Input;

		// Token: 0x040004D6 RID: 1238
		private readonly string m_HorizontalAxis = "Horizontal";

		// Token: 0x040004D7 RID: 1239
		private readonly string m_VerticalAxis = "Vertical";

		// Token: 0x040004D8 RID: 1240
		private readonly string m_SubmitButton = "Submit";

		// Token: 0x040004D9 RID: 1241
		private readonly string m_CancelButton = "Cancel";

		// Token: 0x040004DA RID: 1242
		private readonly float m_InputActionsPerSecond = 10f;

		// Token: 0x040004DB RID: 1243
		private readonly float m_RepeatDelay = 0.5f;

		// Token: 0x040004DC RID: 1244
		private bool m_SendingTouchEvents;

		// Token: 0x040004DD RID: 1245
		private bool m_SendingPenEvent;

		// Token: 0x040004DE RID: 1246
		private Event m_Event = new Event();

		// Token: 0x040004DF RID: 1247
		private BaseRuntimePanel m_FocusedPanel;

		// Token: 0x040004E0 RID: 1248
		private BaseRuntimePanel m_PreviousFocusedPanel;

		// Token: 0x040004E1 RID: 1249
		private Focusable m_PreviousFocusedElement;

		// Token: 0x040004E2 RID: 1250
		private EventModifiers m_CurrentModifiers;

		// Token: 0x040004E3 RID: 1251
		private int m_LastMousePressButton = -1;

		// Token: 0x040004E4 RID: 1252
		private float m_NextMousePressTime = 0f;

		// Token: 0x040004E5 RID: 1253
		private int m_LastMouseClickCount = 0;

		// Token: 0x040004E6 RID: 1254
		private Vector2 m_LastMousePosition = Vector2.zero;

		// Token: 0x040004E7 RID: 1255
		private bool m_MouseProcessedAtLeastOnce;

		// Token: 0x040004E8 RID: 1256
		private int m_ConsecutiveMoveCount;

		// Token: 0x040004E9 RID: 1257
		private Vector2 m_LastMoveVector;

		// Token: 0x040004EA RID: 1258
		private float m_PrevActionTime;

		// Token: 0x040004EB RID: 1259
		private bool m_IsMoveFromKeyboard;

		// Token: 0x0200013A RID: 314
		public enum UpdateMode
		{
			// Token: 0x040004ED RID: 1261
			Always,
			// Token: 0x040004EE RID: 1262
			IgnoreIfAppNotFocused
		}

		// Token: 0x0200013B RID: 315
		internal struct FocusBasedEventSequenceContext : IDisposable
		{
			// Token: 0x060008B4 RID: 2228 RVA: 0x000291E0 File Offset: 0x000273E0
			public FocusBasedEventSequenceContext(DefaultEventSystem es)
			{
				this.es = es;
				es.m_PreviousFocusedPanel = es.focusedPanel;
				BaseRuntimePanel focusedPanel = es.focusedPanel;
				es.m_PreviousFocusedElement = ((focusedPanel != null) ? focusedPanel.focusController.GetLeafFocusedElement() : null);
			}

			// Token: 0x060008B5 RID: 2229 RVA: 0x00029213 File Offset: 0x00027413
			public void Dispose()
			{
				this.es.m_PreviousFocusedPanel = null;
				this.es.m_PreviousFocusedElement = null;
			}

			// Token: 0x040004EF RID: 1263
			private DefaultEventSystem es;
		}

		// Token: 0x0200013C RID: 316
		internal interface IInput
		{
			// Token: 0x060008B6 RID: 2230
			bool GetButtonDown(string button);

			// Token: 0x060008B7 RID: 2231
			float GetAxisRaw(string axis);

			// Token: 0x060008B8 RID: 2232
			void ClearLastPenContactEvent();

			// Token: 0x060008B9 RID: 2233
			PenData GetLastPenContactEvent();

			// Token: 0x170001B2 RID: 434
			// (get) Token: 0x060008BA RID: 2234
			int touchCount { get; }

			// Token: 0x060008BB RID: 2235
			Touch GetTouch(int index);

			// Token: 0x170001B3 RID: 435
			// (get) Token: 0x060008BC RID: 2236
			bool mousePresent { get; }

			// Token: 0x060008BD RID: 2237
			bool GetMouseButtonDown(int button);

			// Token: 0x060008BE RID: 2238
			bool GetMouseButtonUp(int button);

			// Token: 0x170001B4 RID: 436
			// (get) Token: 0x060008BF RID: 2239
			Vector3 mousePosition { get; }

			// Token: 0x170001B5 RID: 437
			// (get) Token: 0x060008C0 RID: 2240
			int mouseButtonCount { get; }

			// Token: 0x170001B6 RID: 438
			// (get) Token: 0x060008C1 RID: 2241
			bool anyKey { get; }

			// Token: 0x170001B7 RID: 439
			// (get) Token: 0x060008C2 RID: 2242
			float unscaledTime { get; }

			// Token: 0x170001B8 RID: 440
			// (get) Token: 0x060008C3 RID: 2243
			float doubleClickTime { get; }
		}

		// Token: 0x0200013D RID: 317
		private class Input : DefaultEventSystem.IInput
		{
			// Token: 0x060008C4 RID: 2244 RVA: 0x0002922E File Offset: 0x0002742E
			public bool GetButtonDown(string button)
			{
				return UnityEngine.Input.GetButtonDown(button);
			}

			// Token: 0x060008C5 RID: 2245 RVA: 0x00029236 File Offset: 0x00027436
			public float GetAxisRaw(string axis)
			{
				return UnityEngine.Input.GetAxis(axis);
			}

			// Token: 0x060008C6 RID: 2246 RVA: 0x0002923E File Offset: 0x0002743E
			public void ClearLastPenContactEvent()
			{
				UnityEngine.Input.ClearLastPenContactEvent();
			}

			// Token: 0x060008C7 RID: 2247 RVA: 0x00029246 File Offset: 0x00027446
			public PenData GetLastPenContactEvent()
			{
				return UnityEngine.Input.GetLastPenContactEvent();
			}

			// Token: 0x170001B9 RID: 441
			// (get) Token: 0x060008C8 RID: 2248 RVA: 0x0002924D File Offset: 0x0002744D
			public int touchCount
			{
				get
				{
					return UnityEngine.Input.touchCount;
				}
			}

			// Token: 0x060008C9 RID: 2249 RVA: 0x00029254 File Offset: 0x00027454
			public Touch GetTouch(int index)
			{
				return UnityEngine.Input.GetTouch(index);
			}

			// Token: 0x170001BA RID: 442
			// (get) Token: 0x060008CA RID: 2250 RVA: 0x0002925C File Offset: 0x0002745C
			public bool mousePresent
			{
				get
				{
					return UnityEngine.Input.mousePresent;
				}
			}

			// Token: 0x060008CB RID: 2251 RVA: 0x00029263 File Offset: 0x00027463
			public bool GetMouseButtonDown(int button)
			{
				return UnityEngine.Input.GetMouseButtonDown(button);
			}

			// Token: 0x060008CC RID: 2252 RVA: 0x0002926B File Offset: 0x0002746B
			public bool GetMouseButtonUp(int button)
			{
				return UnityEngine.Input.GetMouseButtonUp(button);
			}

			// Token: 0x170001BB RID: 443
			// (get) Token: 0x060008CD RID: 2253 RVA: 0x00029273 File Offset: 0x00027473
			public Vector3 mousePosition
			{
				get
				{
					return UnityEngine.Input.mousePosition;
				}
			}

			// Token: 0x170001BC RID: 444
			// (get) Token: 0x060008CE RID: 2254 RVA: 0x0002927A File Offset: 0x0002747A
			public int mouseButtonCount
			{
				get
				{
					return 3;
				}
			}

			// Token: 0x170001BD RID: 445
			// (get) Token: 0x060008CF RID: 2255 RVA: 0x0002927D File Offset: 0x0002747D
			public bool anyKey
			{
				get
				{
					return UnityEngine.Input.anyKey;
				}
			}

			// Token: 0x170001BE RID: 446
			// (get) Token: 0x060008D0 RID: 2256 RVA: 0x00029284 File Offset: 0x00027484
			public float unscaledTime
			{
				get
				{
					return Time.unscaledTime;
				}
			}

			// Token: 0x170001BF RID: 447
			// (get) Token: 0x060008D1 RID: 2257 RVA: 0x0002928B File Offset: 0x0002748B
			public float doubleClickTime
			{
				get
				{
					return (float)Event.GetDoubleClickTime() * 0.001f;
				}
			}
		}

		// Token: 0x0200013E RID: 318
		private class NoInput : DefaultEventSystem.IInput
		{
			// Token: 0x060008D3 RID: 2259 RVA: 0x000080AE File Offset: 0x000062AE
			public bool GetButtonDown(string button)
			{
				return false;
			}

			// Token: 0x060008D4 RID: 2260 RVA: 0x00029299 File Offset: 0x00027499
			public float GetAxisRaw(string axis)
			{
				return 0f;
			}

			// Token: 0x170001C0 RID: 448
			// (get) Token: 0x060008D5 RID: 2261 RVA: 0x000080AE File Offset: 0x000062AE
			public int touchCount
			{
				get
				{
					return 0;
				}
			}

			// Token: 0x060008D6 RID: 2262 RVA: 0x000292A0 File Offset: 0x000274A0
			public Touch GetTouch(int index)
			{
				return default(Touch);
			}

			// Token: 0x060008D7 RID: 2263 RVA: 0x00002F4A File Offset: 0x0000114A
			public void ClearLastPenContactEvent()
			{
			}

			// Token: 0x060008D8 RID: 2264 RVA: 0x000292B8 File Offset: 0x000274B8
			public PenData GetLastPenContactEvent()
			{
				return default(PenData);
			}

			// Token: 0x170001C1 RID: 449
			// (get) Token: 0x060008D9 RID: 2265 RVA: 0x000080AE File Offset: 0x000062AE
			public bool mousePresent
			{
				get
				{
					return false;
				}
			}

			// Token: 0x060008DA RID: 2266 RVA: 0x000080AE File Offset: 0x000062AE
			public bool GetMouseButtonDown(int button)
			{
				return false;
			}

			// Token: 0x060008DB RID: 2267 RVA: 0x000080AE File Offset: 0x000062AE
			public bool GetMouseButtonUp(int button)
			{
				return false;
			}

			// Token: 0x170001C2 RID: 450
			// (get) Token: 0x060008DC RID: 2268 RVA: 0x000292D0 File Offset: 0x000274D0
			public Vector3 mousePosition
			{
				get
				{
					return default(Vector3);
				}
			}

			// Token: 0x170001C3 RID: 451
			// (get) Token: 0x060008DD RID: 2269 RVA: 0x000080AE File Offset: 0x000062AE
			public int mouseButtonCount
			{
				get
				{
					return 0;
				}
			}

			// Token: 0x170001C4 RID: 452
			// (get) Token: 0x060008DE RID: 2270 RVA: 0x000080AE File Offset: 0x000062AE
			public bool anyKey
			{
				get
				{
					return false;
				}
			}

			// Token: 0x170001C5 RID: 453
			// (get) Token: 0x060008DF RID: 2271 RVA: 0x00029299 File Offset: 0x00027499
			public float unscaledTime
			{
				get
				{
					return 0f;
				}
			}

			// Token: 0x170001C6 RID: 454
			// (get) Token: 0x060008E0 RID: 2272 RVA: 0x000292E6 File Offset: 0x000274E6
			public float doubleClickTime
			{
				get
				{
					return float.PositiveInfinity;
				}
			}
		}
	}
}
