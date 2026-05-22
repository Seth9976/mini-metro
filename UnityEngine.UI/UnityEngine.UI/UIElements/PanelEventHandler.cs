using System;
using System.Runtime.CompilerServices;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace UnityEngine.UIElements
{
	// Token: 0x02000083 RID: 131
	[AddComponentMenu("UI Toolkit/Panel Event Handler (UI Toolkit)")]
	public class PanelEventHandler : UIBehaviour, IPointerMoveHandler, IEventSystemHandler, IPointerUpHandler, IPointerDownHandler, ISubmitHandler, ICancelHandler, IMoveHandler, IScrollHandler, ISelectHandler, IDeselectHandler, IPointerExitHandler, IPointerEnterHandler, IRuntimePanelComponent, IPointerClickHandler
	{
		// Token: 0x17000165 RID: 357
		// (get) Token: 0x06000534 RID: 1332 RVA: 0x000164AF File Offset: 0x000146AF
		// (set) Token: 0x06000535 RID: 1333 RVA: 0x000164B8 File Offset: 0x000146B8
		public IPanel panel
		{
			get
			{
				return this.m_Panel;
			}
			set
			{
				BaseRuntimePanel baseRuntimePanel = (BaseRuntimePanel)value;
				if (this.m_Panel != baseRuntimePanel)
				{
					this.UnregisterCallbacks();
					this.m_Panel = baseRuntimePanel;
					this.RegisterCallbacks();
				}
			}
		}

		// Token: 0x17000166 RID: 358
		// (get) Token: 0x06000536 RID: 1334 RVA: 0x000164E8 File Offset: 0x000146E8
		private GameObject selectableGameObject
		{
			get
			{
				BaseRuntimePanel panel = this.m_Panel;
				if (panel == null)
				{
					return null;
				}
				return panel.selectableGameObject;
			}
		}

		// Token: 0x17000167 RID: 359
		// (get) Token: 0x06000537 RID: 1335 RVA: 0x000164FB File Offset: 0x000146FB
		private EventSystem eventSystem
		{
			get
			{
				return UIElementsRuntimeUtility.activeEventSystem as EventSystem;
			}
		}

		// Token: 0x17000168 RID: 360
		// (get) Token: 0x06000538 RID: 1336 RVA: 0x00016507 File Offset: 0x00014707
		private bool isCurrentFocusedPanel
		{
			get
			{
				return this.m_Panel != null && this.eventSystem != null && this.eventSystem.currentSelectedGameObject == this.selectableGameObject;
			}
		}

		// Token: 0x17000169 RID: 361
		// (get) Token: 0x06000539 RID: 1337 RVA: 0x00016537 File Offset: 0x00014737
		private Focusable currentFocusedElement
		{
			get
			{
				BaseRuntimePanel panel = this.m_Panel;
				if (panel == null)
				{
					return null;
				}
				return panel.focusController.GetLeafFocusedElement();
			}
		}

		// Token: 0x0600053A RID: 1338 RVA: 0x0001654F File Offset: 0x0001474F
		protected override void OnEnable()
		{
			base.OnEnable();
			this.RegisterCallbacks();
		}

		// Token: 0x0600053B RID: 1339 RVA: 0x0001655D File Offset: 0x0001475D
		protected override void OnDisable()
		{
			base.OnDisable();
			this.UnregisterCallbacks();
		}

		// Token: 0x0600053C RID: 1340 RVA: 0x0001656C File Offset: 0x0001476C
		private void RegisterCallbacks()
		{
			if (this.m_Panel != null)
			{
				this.m_Panel.destroyed += this.OnPanelDestroyed;
				this.m_Panel.visualTree.RegisterCallback<FocusEvent>(new EventCallback<FocusEvent>(this.OnElementFocus), TrickleDown.TrickleDown);
				this.m_Panel.visualTree.RegisterCallback<BlurEvent>(new EventCallback<BlurEvent>(this.OnElementBlur), TrickleDown.TrickleDown);
			}
		}

		// Token: 0x0600053D RID: 1341 RVA: 0x000165D4 File Offset: 0x000147D4
		private void UnregisterCallbacks()
		{
			if (this.m_Panel != null)
			{
				this.m_Panel.destroyed -= this.OnPanelDestroyed;
				this.m_Panel.visualTree.UnregisterCallback<FocusEvent>(new EventCallback<FocusEvent>(this.OnElementFocus), TrickleDown.TrickleDown);
				this.m_Panel.visualTree.UnregisterCallback<BlurEvent>(new EventCallback<BlurEvent>(this.OnElementBlur), TrickleDown.TrickleDown);
			}
		}

		// Token: 0x0600053E RID: 1342 RVA: 0x0001663A File Offset: 0x0001483A
		private void OnPanelDestroyed()
		{
			this.panel = null;
		}

		// Token: 0x0600053F RID: 1343 RVA: 0x00016643 File Offset: 0x00014843
		private void OnElementFocus(FocusEvent e)
		{
			if (!this.m_Selecting && this.eventSystem != null)
			{
				this.eventSystem.SetSelectedGameObject(this.selectableGameObject);
			}
		}

		// Token: 0x06000540 RID: 1344 RVA: 0x00002169 File Offset: 0x00000369
		private void OnElementBlur(BlurEvent e)
		{
		}

		// Token: 0x06000541 RID: 1345 RVA: 0x0001666C File Offset: 0x0001486C
		public void OnSelect(BaseEventData eventData)
		{
			this.m_Selecting = true;
			try
			{
				BaseRuntimePanel panel = this.m_Panel;
				if (panel != null)
				{
					panel.Focus();
				}
			}
			finally
			{
				this.m_Selecting = false;
			}
		}

		// Token: 0x06000542 RID: 1346 RVA: 0x000166AC File Offset: 0x000148AC
		public void OnDeselect(BaseEventData eventData)
		{
			BaseRuntimePanel panel = this.m_Panel;
			if (panel == null)
			{
				return;
			}
			panel.Blur();
		}

		// Token: 0x06000543 RID: 1347 RVA: 0x000166C0 File Offset: 0x000148C0
		public void OnPointerMove(PointerEventData eventData)
		{
			if (this.m_Panel == null || !this.ReadPointerData(this.m_PointerEvent, eventData, PanelEventHandler.PointerEventType.Default))
			{
				return;
			}
			using (PointerMoveEvent pooled = PointerEventBase<PointerMoveEvent>.GetPooled(this.m_PointerEvent))
			{
				this.SendEvent(pooled, eventData);
			}
		}

		// Token: 0x06000544 RID: 1348 RVA: 0x00016718 File Offset: 0x00014918
		public void OnPointerUp(PointerEventData eventData)
		{
			if (this.m_Panel == null || !this.ReadPointerData(this.m_PointerEvent, eventData, PanelEventHandler.PointerEventType.Up))
			{
				return;
			}
			using (PointerUpEvent pooled = PointerEventBase<PointerUpEvent>.GetPooled(this.m_PointerEvent))
			{
				this.SendEvent(pooled, eventData);
				if (pooled.pressedButtons == 0)
				{
					PointerDeviceState.SetPlayerPanelWithSoftPointerCapture(pooled.pointerId, null);
				}
			}
		}

		// Token: 0x06000545 RID: 1349 RVA: 0x00016784 File Offset: 0x00014984
		public void OnPointerDown(PointerEventData eventData)
		{
			if (this.m_Panel == null || !this.ReadPointerData(this.m_PointerEvent, eventData, PanelEventHandler.PointerEventType.Down))
			{
				return;
			}
			if (this.eventSystem != null)
			{
				this.eventSystem.SetSelectedGameObject(this.selectableGameObject);
			}
			using (PointerDownEvent pooled = PointerEventBase<PointerDownEvent>.GetPooled(this.m_PointerEvent))
			{
				this.SendEvent(pooled, eventData);
				PointerDeviceState.SetPlayerPanelWithSoftPointerCapture(pooled.pointerId, this.m_Panel);
			}
		}

		// Token: 0x06000546 RID: 1350 RVA: 0x0001680C File Offset: 0x00014A0C
		public void OnPointerExit(PointerEventData eventData)
		{
			if (this.m_Panel == null || !this.ReadPointerData(this.m_PointerEvent, eventData, PanelEventHandler.PointerEventType.Default))
			{
				return;
			}
			if (eventData.pointerCurrentRaycast.gameObject == base.gameObject && eventData.pointerPressRaycast.gameObject != base.gameObject && this.m_PointerEvent.pointerId != PointerId.mousePointerId)
			{
				using (PointerCancelEvent pooled = PointerEventBase<PointerCancelEvent>.GetPooled(this.m_PointerEvent))
				{
					this.SendEvent(pooled, eventData);
					if (pooled.pressedButtons == 0)
					{
						PointerDeviceState.SetPlayerPanelWithSoftPointerCapture(pooled.pointerId, null);
					}
				}
			}
			this.m_Panel.PointerLeavesPanel(this.m_PointerEvent.pointerId, this.m_PointerEvent.position);
		}

		// Token: 0x06000547 RID: 1351 RVA: 0x000168E4 File Offset: 0x00014AE4
		public void OnPointerEnter(PointerEventData eventData)
		{
			if (this.m_Panel == null || !this.ReadPointerData(this.m_PointerEvent, eventData, PanelEventHandler.PointerEventType.Default))
			{
				return;
			}
			this.m_Panel.PointerEntersPanel(this.m_PointerEvent.pointerId, this.m_PointerEvent.position);
		}

		// Token: 0x06000548 RID: 1352 RVA: 0x00016930 File Offset: 0x00014B30
		public void OnPointerClick(PointerEventData eventData)
		{
			this.m_LastClickTime = Time.unscaledTime;
		}

		// Token: 0x06000549 RID: 1353 RVA: 0x00016940 File Offset: 0x00014B40
		public void OnSubmit(BaseEventData eventData)
		{
			if (this.m_Panel == null)
			{
				return;
			}
			Focusable focusable = this.currentFocusedElement ?? this.m_Panel.visualTree;
			this.ProcessImguiEvents(focusable);
			using (NavigationSubmitEvent pooled = NavigationEventBase<NavigationSubmitEvent>.GetPooled(PanelEventHandler.s_Modifiers))
			{
				pooled.target = focusable;
				this.SendEvent(pooled, eventData);
			}
		}

		// Token: 0x0600054A RID: 1354 RVA: 0x000169AC File Offset: 0x00014BAC
		public void OnCancel(BaseEventData eventData)
		{
			if (this.m_Panel == null)
			{
				return;
			}
			Focusable focusable = this.currentFocusedElement ?? this.m_Panel.visualTree;
			this.ProcessImguiEvents(focusable);
			using (NavigationCancelEvent pooled = NavigationEventBase<NavigationCancelEvent>.GetPooled(PanelEventHandler.s_Modifiers))
			{
				pooled.target = focusable;
				this.SendEvent(pooled, eventData);
			}
		}

		// Token: 0x0600054B RID: 1355 RVA: 0x00016A18 File Offset: 0x00014C18
		public void OnMove(AxisEventData eventData)
		{
			if (this.m_Panel == null)
			{
				return;
			}
			Focusable focusable = this.currentFocusedElement ?? this.m_Panel.visualTree;
			this.ProcessImguiEvents(focusable);
			using (NavigationMoveEvent pooled = NavigationMoveEvent.GetPooled(eventData.moveVector, PanelEventHandler.s_Modifiers))
			{
				pooled.target = focusable;
				this.SendEvent(pooled, eventData);
			}
		}

		// Token: 0x0600054C RID: 1356 RVA: 0x00016A88 File Offset: 0x00014C88
		public void OnScroll(PointerEventData eventData)
		{
			if (this.m_Panel == null || !this.ReadPointerData(this.m_PointerEvent, eventData, PanelEventHandler.PointerEventType.Default))
			{
				return;
			}
			Vector2 vector = eventData.scrollDelta;
			vector.y = -vector.y;
			vector /= 20f;
			using (WheelEvent pooled = WheelEvent.GetPooled(vector, this.m_PointerEvent))
			{
				this.SendEvent(pooled, eventData);
			}
		}

		// Token: 0x0600054D RID: 1357 RVA: 0x00016B08 File Offset: 0x00014D08
		private void SendEvent(EventBase e, BaseEventData sourceEventData)
		{
			this.m_Panel.SendEvent(e, DispatchMode.Default);
			if (e.isPropagationStopped)
			{
				sourceEventData.Use();
			}
		}

		// Token: 0x0600054E RID: 1358 RVA: 0x00016B25 File Offset: 0x00014D25
		private void SendEvent(EventBase e, Event sourceEvent)
		{
			this.m_Panel.SendEvent(e, DispatchMode.Default);
		}

		// Token: 0x0600054F RID: 1359 RVA: 0x00016B34 File Offset: 0x00014D34
		internal void Update()
		{
			if (this.isCurrentFocusedPanel)
			{
				this.ProcessImguiEvents(this.currentFocusedElement ?? this.m_Panel.visualTree);
			}
		}

		// Token: 0x06000550 RID: 1360 RVA: 0x00016B59 File Offset: 0x00014D59
		private void LateUpdate()
		{
			this.ProcessImguiEvents(null);
		}

		// Token: 0x06000551 RID: 1361 RVA: 0x00016B64 File Offset: 0x00014D64
		private void ProcessImguiEvents(Focusable target)
		{
			bool flag = true;
			while (Event.PopEvent(this.m_Event))
			{
				if (this.m_Event.type != EventType.Ignore && this.m_Event.type != EventType.Repaint && this.m_Event.type != EventType.Layout)
				{
					PanelEventHandler.s_Modifiers = (flag ? this.m_Event.modifiers : (PanelEventHandler.s_Modifiers | this.m_Event.modifiers));
					flag = false;
					if (target != null)
					{
						this.ProcessKeyboardEvent(this.m_Event, target);
						if (this.eventSystem.sendNavigationEvents)
						{
							this.ProcessTabEvent(this.m_Event, target);
						}
					}
				}
			}
		}

		// Token: 0x06000552 RID: 1362 RVA: 0x00016C02 File Offset: 0x00014E02
		private void ProcessKeyboardEvent(Event e, Focusable target)
		{
			if (e.type == EventType.KeyUp)
			{
				this.SendKeyUpEvent(e, target);
				return;
			}
			if (e.type == EventType.KeyDown)
			{
				this.SendKeyDownEvent(e, target);
			}
		}

		// Token: 0x06000553 RID: 1363 RVA: 0x00016C27 File Offset: 0x00014E27
		private void ProcessTabEvent(Event e, Focusable target)
		{
			if (e.ShouldSendNavigationMoveEventRuntime())
			{
				this.SendTabEvent(e, e.shift ? NavigationMoveEvent.Direction.Previous : NavigationMoveEvent.Direction.Next, target);
			}
		}

		// Token: 0x06000554 RID: 1364 RVA: 0x00016C48 File Offset: 0x00014E48
		private void SendTabEvent(Event e, NavigationMoveEvent.Direction direction, Focusable target)
		{
			using (NavigationMoveEvent pooled = NavigationMoveEvent.GetPooled(direction, PanelEventHandler.s_Modifiers))
			{
				pooled.target = target;
				this.SendEvent(pooled, e);
			}
		}

		// Token: 0x06000555 RID: 1365 RVA: 0x00016C8C File Offset: 0x00014E8C
		private void SendKeyUpEvent(Event e, Focusable target)
		{
			using (KeyUpEvent keyUpEvent = (KeyUpEvent)UIElementsRuntimeUtility.CreateEvent(e))
			{
				keyUpEvent.target = target;
				this.SendEvent(keyUpEvent, e);
			}
		}

		// Token: 0x06000556 RID: 1366 RVA: 0x00016CD0 File Offset: 0x00014ED0
		private void SendKeyDownEvent(Event e, Focusable target)
		{
			using (KeyDownEvent keyDownEvent = (KeyDownEvent)UIElementsRuntimeUtility.CreateEvent(e))
			{
				keyDownEvent.target = target;
				this.SendEvent(keyDownEvent, e);
			}
		}

		// Token: 0x06000557 RID: 1367 RVA: 0x00016D14 File Offset: 0x00014F14
		private bool ReadPointerData(PanelEventHandler.PointerEvent pe, PointerEventData eventData, PanelEventHandler.PointerEventType eventType = PanelEventHandler.PointerEventType.Default)
		{
			if (this.eventSystem == null || this.eventSystem.currentInputModule == null)
			{
				return false;
			}
			pe.Read(this, eventData, eventType);
			Vector2 vector;
			Vector2 vector2;
			this.m_Panel.ScreenToPanel(pe.position, pe.deltaPosition, out vector, out vector2, true);
			pe.SetPosition(vector, vector2);
			return true;
		}

		// Token: 0x0400025E RID: 606
		private BaseRuntimePanel m_Panel;

		// Token: 0x0400025F RID: 607
		private readonly PanelEventHandler.PointerEvent m_PointerEvent = new PanelEventHandler.PointerEvent();

		// Token: 0x04000260 RID: 608
		private float m_LastClickTime;

		// Token: 0x04000261 RID: 609
		private bool m_Selecting;

		// Token: 0x04000262 RID: 610
		private Event m_Event = new Event();

		// Token: 0x04000263 RID: 611
		private static EventModifiers s_Modifiers;

		// Token: 0x02000084 RID: 132
		private enum PointerEventType
		{
			// Token: 0x04000265 RID: 613
			Default,
			// Token: 0x04000266 RID: 614
			Down,
			// Token: 0x04000267 RID: 615
			Up
		}

		// Token: 0x02000085 RID: 133
		private class PointerEvent : IPointerEvent
		{
			// Token: 0x1700016A RID: 362
			// (get) Token: 0x06000559 RID: 1369 RVA: 0x00016DA5 File Offset: 0x00014FA5
			// (set) Token: 0x0600055A RID: 1370 RVA: 0x00016DAD File Offset: 0x00014FAD
			public int pointerId { get; private set; }

			// Token: 0x1700016B RID: 363
			// (get) Token: 0x0600055B RID: 1371 RVA: 0x00016DB6 File Offset: 0x00014FB6
			// (set) Token: 0x0600055C RID: 1372 RVA: 0x00016DBE File Offset: 0x00014FBE
			public string pointerType { get; private set; }

			// Token: 0x1700016C RID: 364
			// (get) Token: 0x0600055D RID: 1373 RVA: 0x00016DC7 File Offset: 0x00014FC7
			// (set) Token: 0x0600055E RID: 1374 RVA: 0x00016DCF File Offset: 0x00014FCF
			public bool isPrimary { get; private set; }

			// Token: 0x1700016D RID: 365
			// (get) Token: 0x0600055F RID: 1375 RVA: 0x00016DD8 File Offset: 0x00014FD8
			// (set) Token: 0x06000560 RID: 1376 RVA: 0x00016DE0 File Offset: 0x00014FE0
			public int button { get; private set; }

			// Token: 0x1700016E RID: 366
			// (get) Token: 0x06000561 RID: 1377 RVA: 0x00016DE9 File Offset: 0x00014FE9
			// (set) Token: 0x06000562 RID: 1378 RVA: 0x00016DF1 File Offset: 0x00014FF1
			public int pressedButtons { get; private set; }

			// Token: 0x1700016F RID: 367
			// (get) Token: 0x06000563 RID: 1379 RVA: 0x00016DFA File Offset: 0x00014FFA
			// (set) Token: 0x06000564 RID: 1380 RVA: 0x00016E02 File Offset: 0x00015002
			public Vector3 position { get; private set; }

			// Token: 0x17000170 RID: 368
			// (get) Token: 0x06000565 RID: 1381 RVA: 0x00016E0B File Offset: 0x0001500B
			// (set) Token: 0x06000566 RID: 1382 RVA: 0x00016E13 File Offset: 0x00015013
			public Vector3 localPosition { get; private set; }

			// Token: 0x17000171 RID: 369
			// (get) Token: 0x06000567 RID: 1383 RVA: 0x00016E1C File Offset: 0x0001501C
			// (set) Token: 0x06000568 RID: 1384 RVA: 0x00016E24 File Offset: 0x00015024
			public Vector3 deltaPosition { get; private set; }

			// Token: 0x17000172 RID: 370
			// (get) Token: 0x06000569 RID: 1385 RVA: 0x00016E2D File Offset: 0x0001502D
			// (set) Token: 0x0600056A RID: 1386 RVA: 0x00016E35 File Offset: 0x00015035
			public float deltaTime { get; private set; }

			// Token: 0x17000173 RID: 371
			// (get) Token: 0x0600056B RID: 1387 RVA: 0x00016E3E File Offset: 0x0001503E
			// (set) Token: 0x0600056C RID: 1388 RVA: 0x00016E46 File Offset: 0x00015046
			public int clickCount { get; private set; }

			// Token: 0x17000174 RID: 372
			// (get) Token: 0x0600056D RID: 1389 RVA: 0x00016E4F File Offset: 0x0001504F
			// (set) Token: 0x0600056E RID: 1390 RVA: 0x00016E57 File Offset: 0x00015057
			public float pressure { get; private set; }

			// Token: 0x17000175 RID: 373
			// (get) Token: 0x0600056F RID: 1391 RVA: 0x00016E60 File Offset: 0x00015060
			// (set) Token: 0x06000570 RID: 1392 RVA: 0x00016E68 File Offset: 0x00015068
			public float tangentialPressure { get; private set; }

			// Token: 0x17000176 RID: 374
			// (get) Token: 0x06000571 RID: 1393 RVA: 0x00016E71 File Offset: 0x00015071
			// (set) Token: 0x06000572 RID: 1394 RVA: 0x00016E79 File Offset: 0x00015079
			public float altitudeAngle { get; private set; }

			// Token: 0x17000177 RID: 375
			// (get) Token: 0x06000573 RID: 1395 RVA: 0x00016E82 File Offset: 0x00015082
			// (set) Token: 0x06000574 RID: 1396 RVA: 0x00016E8A File Offset: 0x0001508A
			public float azimuthAngle { get; private set; }

			// Token: 0x17000178 RID: 376
			// (get) Token: 0x06000575 RID: 1397 RVA: 0x00016E93 File Offset: 0x00015093
			// (set) Token: 0x06000576 RID: 1398 RVA: 0x00016E9B File Offset: 0x0001509B
			public float twist { get; private set; }

			// Token: 0x17000179 RID: 377
			// (get) Token: 0x06000577 RID: 1399 RVA: 0x00016EA4 File Offset: 0x000150A4
			// (set) Token: 0x06000578 RID: 1400 RVA: 0x00016EAC File Offset: 0x000150AC
			public Vector2 tilt { get; private set; }

			// Token: 0x1700017A RID: 378
			// (get) Token: 0x06000579 RID: 1401 RVA: 0x00016EB5 File Offset: 0x000150B5
			// (set) Token: 0x0600057A RID: 1402 RVA: 0x00016EBD File Offset: 0x000150BD
			public PenStatus penStatus { get; private set; }

			// Token: 0x1700017B RID: 379
			// (get) Token: 0x0600057B RID: 1403 RVA: 0x00016EC6 File Offset: 0x000150C6
			// (set) Token: 0x0600057C RID: 1404 RVA: 0x00016ECE File Offset: 0x000150CE
			public Vector2 radius { get; private set; }

			// Token: 0x1700017C RID: 380
			// (get) Token: 0x0600057D RID: 1405 RVA: 0x00016ED7 File Offset: 0x000150D7
			// (set) Token: 0x0600057E RID: 1406 RVA: 0x00016EDF File Offset: 0x000150DF
			public Vector2 radiusVariance { get; private set; }

			// Token: 0x1700017D RID: 381
			// (get) Token: 0x0600057F RID: 1407 RVA: 0x00016EE8 File Offset: 0x000150E8
			// (set) Token: 0x06000580 RID: 1408 RVA: 0x00016EF0 File Offset: 0x000150F0
			public EventModifiers modifiers { get; private set; }

			// Token: 0x1700017E RID: 382
			// (get) Token: 0x06000581 RID: 1409 RVA: 0x00016EF9 File Offset: 0x000150F9
			public bool shiftKey
			{
				get
				{
					return (this.modifiers & EventModifiers.Shift) > EventModifiers.None;
				}
			}

			// Token: 0x1700017F RID: 383
			// (get) Token: 0x06000582 RID: 1410 RVA: 0x00016F06 File Offset: 0x00015106
			public bool ctrlKey
			{
				get
				{
					return (this.modifiers & EventModifiers.Control) > EventModifiers.None;
				}
			}

			// Token: 0x17000180 RID: 384
			// (get) Token: 0x06000583 RID: 1411 RVA: 0x00016F13 File Offset: 0x00015113
			public bool commandKey
			{
				get
				{
					return (this.modifiers & EventModifiers.Command) > EventModifiers.None;
				}
			}

			// Token: 0x17000181 RID: 385
			// (get) Token: 0x06000584 RID: 1412 RVA: 0x00016F20 File Offset: 0x00015120
			public bool altKey
			{
				get
				{
					return (this.modifiers & EventModifiers.Alt) > EventModifiers.None;
				}
			}

			// Token: 0x17000182 RID: 386
			// (get) Token: 0x06000585 RID: 1413 RVA: 0x00016F2D File Offset: 0x0001512D
			public bool actionKey
			{
				get
				{
					if (Application.platform != RuntimePlatform.OSXEditor && Application.platform != RuntimePlatform.OSXPlayer)
					{
						return this.ctrlKey;
					}
					return this.commandKey;
				}
			}

			// Token: 0x06000586 RID: 1414 RVA: 0x00016F4C File Offset: 0x0001514C
			public void Read(PanelEventHandler self, PointerEventData eventData, PanelEventHandler.PointerEventType eventType)
			{
				this.pointerId = self.eventSystem.currentInputModule.ConvertUIToolkitPointerId(eventData);
				this.pointerType = (PanelEventHandler.PointerEvent.<Read>g__InRange|90_0(this.pointerId, PointerId.touchPointerIdBase, PointerId.touchPointerCount) ? PointerType.touch : (PanelEventHandler.PointerEvent.<Read>g__InRange|90_0(this.pointerId, PointerId.penPointerIdBase, PointerId.penPointerCount) ? PointerType.pen : PointerType.mouse));
				this.isPrimary = this.pointerId == PointerId.mousePointerId || this.pointerId == PointerId.touchPointerIdBase || this.pointerId == PointerId.penPointerIdBase;
				int num = Screen.height;
				Vector3 relativeMousePositionForRaycast = MultipleDisplayUtilities.GetRelativeMousePositionForRaycast(eventData);
				int num2 = (int)relativeMousePositionForRaycast.z;
				if (num2 > 0 && num2 < Display.displays.Length)
				{
					num = Display.displays[num2].systemHeight;
				}
				Vector2 delta = eventData.delta;
				relativeMousePositionForRaycast.y = (float)num - relativeMousePositionForRaycast.y;
				delta.y = -delta.y;
				this.localPosition = (this.position = relativeMousePositionForRaycast);
				this.deltaPosition = delta;
				this.deltaTime = 0f;
				this.pressure = eventData.pressure;
				this.tangentialPressure = eventData.tangentialPressure;
				this.altitudeAngle = eventData.altitudeAngle;
				this.azimuthAngle = eventData.azimuthAngle;
				this.twist = eventData.twist;
				this.tilt = eventData.tilt;
				this.penStatus = eventData.penStatus;
				this.radius = eventData.radius;
				this.radiusVariance = eventData.radiusVariance;
				this.modifiers = PanelEventHandler.s_Modifiers;
				if (eventType == PanelEventHandler.PointerEventType.Default)
				{
					this.button = -1;
					this.clickCount = 0;
				}
				else
				{
					this.button = Mathf.Max(0, (int)eventData.button);
					this.clickCount = eventData.clickCount;
					if (eventType == PanelEventHandler.PointerEventType.Down)
					{
						if (Time.unscaledTime > self.m_LastClickTime + (float)ClickDetector.s_DoubleClickTime * 0.001f)
						{
							this.clickCount = 0;
						}
						int clickCount = this.clickCount;
						this.clickCount = clickCount + 1;
						PointerDeviceState.PressButton(this.pointerId, this.button);
					}
					else if (eventType == PanelEventHandler.PointerEventType.Up)
					{
						PointerDeviceState.ReleaseButton(this.pointerId, this.button);
					}
					this.clickCount = Mathf.Max(1, this.clickCount);
				}
				this.pressedButtons = PointerDeviceState.GetPressedButtons(this.pointerId);
			}

			// Token: 0x06000587 RID: 1415 RVA: 0x00017194 File Offset: 0x00015394
			public void SetPosition(Vector3 positionOverride, Vector3 deltaOverride)
			{
				this.position = positionOverride;
				this.localPosition = positionOverride;
				this.deltaPosition = deltaOverride;
			}

			// Token: 0x06000589 RID: 1417 RVA: 0x000171B8 File Offset: 0x000153B8
			[CompilerGenerated]
			internal static bool <Read>g__InRange|90_0(int i, int start, int count)
			{
				return i >= start && i < start + count;
			}
		}
	}
}
