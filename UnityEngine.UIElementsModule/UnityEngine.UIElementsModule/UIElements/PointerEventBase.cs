using System;

namespace UnityEngine.UIElements
{
	// Token: 0x020001E6 RID: 486
	[EventCategory(EventCategory.Pointer)]
	public abstract class PointerEventBase<T> : EventBase<T>, IPointerEvent, IPointerEventInternal where T : PointerEventBase<T>, new()
	{
		// Token: 0x17000276 RID: 630
		// (get) Token: 0x06000C23 RID: 3107 RVA: 0x00032A20 File Offset: 0x00030C20
		// (set) Token: 0x06000C24 RID: 3108 RVA: 0x00032A28 File Offset: 0x00030C28
		public int pointerId { get; protected set; }

		// Token: 0x17000277 RID: 631
		// (get) Token: 0x06000C25 RID: 3109 RVA: 0x00032A31 File Offset: 0x00030C31
		// (set) Token: 0x06000C26 RID: 3110 RVA: 0x00032A39 File Offset: 0x00030C39
		public string pointerType { get; protected set; }

		// Token: 0x17000278 RID: 632
		// (get) Token: 0x06000C27 RID: 3111 RVA: 0x00032A42 File Offset: 0x00030C42
		// (set) Token: 0x06000C28 RID: 3112 RVA: 0x00032A4A File Offset: 0x00030C4A
		public bool isPrimary { get; protected set; }

		// Token: 0x17000279 RID: 633
		// (get) Token: 0x06000C29 RID: 3113 RVA: 0x00032A53 File Offset: 0x00030C53
		// (set) Token: 0x06000C2A RID: 3114 RVA: 0x00032A5B File Offset: 0x00030C5B
		public int button { get; protected set; }

		// Token: 0x1700027A RID: 634
		// (get) Token: 0x06000C2B RID: 3115 RVA: 0x00032A64 File Offset: 0x00030C64
		// (set) Token: 0x06000C2C RID: 3116 RVA: 0x00032A6C File Offset: 0x00030C6C
		public int pressedButtons { get; protected set; }

		// Token: 0x1700027B RID: 635
		// (get) Token: 0x06000C2D RID: 3117 RVA: 0x00032A75 File Offset: 0x00030C75
		// (set) Token: 0x06000C2E RID: 3118 RVA: 0x00032A7D File Offset: 0x00030C7D
		public Vector3 position { get; protected set; }

		// Token: 0x1700027C RID: 636
		// (get) Token: 0x06000C2F RID: 3119 RVA: 0x00032A86 File Offset: 0x00030C86
		// (set) Token: 0x06000C30 RID: 3120 RVA: 0x00032A8E File Offset: 0x00030C8E
		public Vector3 localPosition { get; protected set; }

		// Token: 0x1700027D RID: 637
		// (get) Token: 0x06000C31 RID: 3121 RVA: 0x00032A97 File Offset: 0x00030C97
		// (set) Token: 0x06000C32 RID: 3122 RVA: 0x00032A9F File Offset: 0x00030C9F
		public Vector3 deltaPosition { get; protected set; }

		// Token: 0x1700027E RID: 638
		// (get) Token: 0x06000C33 RID: 3123 RVA: 0x00032AA8 File Offset: 0x00030CA8
		// (set) Token: 0x06000C34 RID: 3124 RVA: 0x00032AB0 File Offset: 0x00030CB0
		public float deltaTime { get; protected set; }

		// Token: 0x1700027F RID: 639
		// (get) Token: 0x06000C35 RID: 3125 RVA: 0x00032AB9 File Offset: 0x00030CB9
		// (set) Token: 0x06000C36 RID: 3126 RVA: 0x00032AC1 File Offset: 0x00030CC1
		public int clickCount { get; protected set; }

		// Token: 0x17000280 RID: 640
		// (get) Token: 0x06000C37 RID: 3127 RVA: 0x00032ACA File Offset: 0x00030CCA
		// (set) Token: 0x06000C38 RID: 3128 RVA: 0x00032AD2 File Offset: 0x00030CD2
		public float pressure { get; protected set; }

		// Token: 0x17000281 RID: 641
		// (get) Token: 0x06000C39 RID: 3129 RVA: 0x00032ADB File Offset: 0x00030CDB
		// (set) Token: 0x06000C3A RID: 3130 RVA: 0x00032AE3 File Offset: 0x00030CE3
		public float tangentialPressure { get; protected set; }

		// Token: 0x17000282 RID: 642
		// (get) Token: 0x06000C3B RID: 3131 RVA: 0x00032AEC File Offset: 0x00030CEC
		// (set) Token: 0x06000C3C RID: 3132 RVA: 0x00032B28 File Offset: 0x00030D28
		public float altitudeAngle
		{
			get
			{
				bool altitudeNeedsConversion = this.m_AltitudeNeedsConversion;
				if (altitudeNeedsConversion)
				{
					this.m_AltitudeAngle = PointerEventBase<T>.TiltToAltitude(this.tilt);
					this.m_AltitudeNeedsConversion = false;
				}
				return this.m_AltitudeAngle;
			}
			protected set
			{
				this.m_AltitudeNeedsConversion = true;
				this.m_AltitudeAngle = value;
			}
		}

		// Token: 0x17000283 RID: 643
		// (get) Token: 0x06000C3D RID: 3133 RVA: 0x00032B3C File Offset: 0x00030D3C
		// (set) Token: 0x06000C3E RID: 3134 RVA: 0x00032B78 File Offset: 0x00030D78
		public float azimuthAngle
		{
			get
			{
				bool azimuthNeedsConversion = this.m_AzimuthNeedsConversion;
				if (azimuthNeedsConversion)
				{
					this.m_AzimuthAngle = PointerEventBase<T>.TiltToAzimuth(this.tilt);
					this.m_AzimuthNeedsConversion = false;
				}
				return this.m_AzimuthAngle;
			}
			protected set
			{
				this.m_AzimuthNeedsConversion = true;
				this.m_AzimuthAngle = value;
			}
		}

		// Token: 0x17000284 RID: 644
		// (get) Token: 0x06000C3F RID: 3135 RVA: 0x00032B89 File Offset: 0x00030D89
		// (set) Token: 0x06000C40 RID: 3136 RVA: 0x00032B91 File Offset: 0x00030D91
		public float twist { get; protected set; }

		// Token: 0x17000285 RID: 645
		// (get) Token: 0x06000C41 RID: 3137 RVA: 0x00032B9C File Offset: 0x00030D9C
		// (set) Token: 0x06000C42 RID: 3138 RVA: 0x00032C03 File Offset: 0x00030E03
		public Vector2 tilt
		{
			get
			{
				bool flag = Application.platform != RuntimePlatform.WindowsEditor && Application.platform != RuntimePlatform.WindowsPlayer && this.pointerType == PointerType.touch && this.m_TiltNeeded;
				if (flag)
				{
					this.m_Tilt = PointerEventBase<T>.AzimuthAndAlitutudeToTilt(this.m_AltitudeAngle, this.m_AzimuthAngle);
					this.m_TiltNeeded = false;
				}
				return this.m_Tilt;
			}
			protected set
			{
				this.m_TiltNeeded = true;
				this.m_Tilt = value;
			}
		}

		// Token: 0x17000286 RID: 646
		// (get) Token: 0x06000C43 RID: 3139 RVA: 0x00032C14 File Offset: 0x00030E14
		// (set) Token: 0x06000C44 RID: 3140 RVA: 0x00032C1C File Offset: 0x00030E1C
		public PenStatus penStatus { get; protected set; }

		// Token: 0x17000287 RID: 647
		// (get) Token: 0x06000C45 RID: 3141 RVA: 0x00032C25 File Offset: 0x00030E25
		// (set) Token: 0x06000C46 RID: 3142 RVA: 0x00032C2D File Offset: 0x00030E2D
		public Vector2 radius { get; protected set; }

		// Token: 0x17000288 RID: 648
		// (get) Token: 0x06000C47 RID: 3143 RVA: 0x00032C36 File Offset: 0x00030E36
		// (set) Token: 0x06000C48 RID: 3144 RVA: 0x00032C3E File Offset: 0x00030E3E
		public Vector2 radiusVariance { get; protected set; }

		// Token: 0x17000289 RID: 649
		// (get) Token: 0x06000C49 RID: 3145 RVA: 0x00032C47 File Offset: 0x00030E47
		// (set) Token: 0x06000C4A RID: 3146 RVA: 0x00032C4F File Offset: 0x00030E4F
		public EventModifiers modifiers { get; protected set; }

		// Token: 0x1700028A RID: 650
		// (get) Token: 0x06000C4B RID: 3147 RVA: 0x00032C58 File Offset: 0x00030E58
		public bool shiftKey
		{
			get
			{
				return (this.modifiers & EventModifiers.Shift) > EventModifiers.None;
			}
		}

		// Token: 0x1700028B RID: 651
		// (get) Token: 0x06000C4C RID: 3148 RVA: 0x00032C78 File Offset: 0x00030E78
		public bool ctrlKey
		{
			get
			{
				return (this.modifiers & EventModifiers.Control) > EventModifiers.None;
			}
		}

		// Token: 0x1700028C RID: 652
		// (get) Token: 0x06000C4D RID: 3149 RVA: 0x00032C98 File Offset: 0x00030E98
		public bool commandKey
		{
			get
			{
				return (this.modifiers & EventModifiers.Command) > EventModifiers.None;
			}
		}

		// Token: 0x1700028D RID: 653
		// (get) Token: 0x06000C4E RID: 3150 RVA: 0x00032CB8 File Offset: 0x00030EB8
		public bool altKey
		{
			get
			{
				return (this.modifiers & EventModifiers.Alt) > EventModifiers.None;
			}
		}

		// Token: 0x1700028E RID: 654
		// (get) Token: 0x06000C4F RID: 3151 RVA: 0x00032CD8 File Offset: 0x00030ED8
		public bool actionKey
		{
			get
			{
				bool flag = Application.platform == RuntimePlatform.OSXEditor || Application.platform == RuntimePlatform.OSXPlayer;
				bool flag2;
				if (flag)
				{
					flag2 = this.commandKey;
				}
				else
				{
					flag2 = this.ctrlKey;
				}
				return flag2;
			}
		}

		// Token: 0x1700028F RID: 655
		// (get) Token: 0x06000C50 RID: 3152 RVA: 0x00032D11 File Offset: 0x00030F11
		// (set) Token: 0x06000C51 RID: 3153 RVA: 0x00032D19 File Offset: 0x00030F19
		bool IPointerEventInternal.triggeredByOS { get; set; }

		// Token: 0x17000290 RID: 656
		// (get) Token: 0x06000C52 RID: 3154 RVA: 0x00032D22 File Offset: 0x00030F22
		// (set) Token: 0x06000C53 RID: 3155 RVA: 0x00032D2A File Offset: 0x00030F2A
		bool IPointerEventInternal.recomputeTopElementUnderPointer { get; set; }

		// Token: 0x06000C54 RID: 3156 RVA: 0x00032D33 File Offset: 0x00030F33
		protected override void Init()
		{
			base.Init();
			this.LocalInit();
		}

		// Token: 0x06000C55 RID: 3157 RVA: 0x00032D44 File Offset: 0x00030F44
		private void LocalInit()
		{
			base.propagation = EventBase.EventPropagation.Bubbles | EventBase.EventPropagation.TricklesDown | EventBase.EventPropagation.Cancellable;
			base.propagateToIMGUI = false;
			this.pointerId = 0;
			this.pointerType = PointerType.unknown;
			this.isPrimary = false;
			this.button = -1;
			this.pressedButtons = 0;
			this.position = Vector3.zero;
			this.localPosition = Vector3.zero;
			this.deltaPosition = Vector3.zero;
			this.deltaTime = 0f;
			this.clickCount = 0;
			this.pressure = 0f;
			this.tangentialPressure = 0f;
			this.altitudeAngle = 0f;
			this.azimuthAngle = 0f;
			this.tilt = new Vector2(0f, 0f);
			this.twist = 0f;
			this.penStatus = PenStatus.None;
			this.radius = Vector2.zero;
			this.radiusVariance = Vector2.zero;
			this.modifiers = EventModifiers.None;
			((IPointerEventInternal)this).triggeredByOS = false;
			((IPointerEventInternal)this).recomputeTopElementUnderPointer = false;
		}

		// Token: 0x17000291 RID: 657
		// (get) Token: 0x06000C56 RID: 3158 RVA: 0x00032E50 File Offset: 0x00031050
		// (set) Token: 0x06000C57 RID: 3159 RVA: 0x00032E68 File Offset: 0x00031068
		public override IEventHandler currentTarget
		{
			get
			{
				return base.currentTarget;
			}
			internal set
			{
				base.currentTarget = value;
				VisualElement visualElement = this.currentTarget as VisualElement;
				bool flag = visualElement != null;
				if (flag)
				{
					this.localPosition = visualElement.WorldToLocal(this.position);
				}
				else
				{
					this.localPosition = this.position;
				}
			}
		}

		// Token: 0x06000C58 RID: 3160 RVA: 0x00032EC4 File Offset: 0x000310C4
		private static bool IsMouse(Event systemEvent)
		{
			EventType rawType = systemEvent.rawType;
			return rawType == EventType.MouseMove || rawType == EventType.MouseDown || rawType == EventType.MouseUp || rawType == EventType.MouseDrag || rawType == EventType.ContextClick || rawType == EventType.MouseEnterWindow || rawType == EventType.MouseLeaveWindow;
		}

		// Token: 0x06000C59 RID: 3161 RVA: 0x00032F00 File Offset: 0x00031100
		private static bool IsTouch(Event systemEvent)
		{
			EventType rawType = systemEvent.rawType;
			return rawType == EventType.TouchMove || rawType == EventType.TouchDown || rawType == EventType.TouchUp || rawType == EventType.TouchStationary || rawType == EventType.TouchEnter || rawType == EventType.TouchLeave;
		}

		// Token: 0x06000C5A RID: 3162 RVA: 0x00032F3C File Offset: 0x0003113C
		private static float TiltToAzimuth(Vector2 tilt)
		{
			float num = 0f;
			bool flag = tilt.x != 0f;
			if (flag)
			{
				num = 1.5707964f - Mathf.Atan2(-Mathf.Cos(tilt.x) * Mathf.Sin(tilt.y), Mathf.Cos(tilt.y) * Mathf.Sin(tilt.x));
				bool flag2 = num < 0f;
				if (flag2)
				{
					num += 6.2831855f;
				}
				bool flag3 = num >= 1.5707964f;
				if (flag3)
				{
					num -= 1.5707964f;
				}
				else
				{
					num += 4.712389f;
				}
			}
			return num;
		}

		// Token: 0x06000C5B RID: 3163 RVA: 0x00032FE0 File Offset: 0x000311E0
		private static Vector2 AzimuthAndAlitutudeToTilt(float altitude, float azimuth)
		{
			return new Vector2(0f, 0f)
			{
				x = Mathf.Atan(Mathf.Cos(azimuth) * Mathf.Cos(altitude) / Mathf.Sin(azimuth)),
				y = Mathf.Atan(Mathf.Cos(azimuth) * Mathf.Sin(altitude) / Mathf.Sin(azimuth))
			};
		}

		// Token: 0x06000C5C RID: 3164 RVA: 0x00033044 File Offset: 0x00031244
		private static float TiltToAltitude(Vector2 tilt)
		{
			return 1.5707964f - Mathf.Acos(Mathf.Cos(tilt.x) * Mathf.Cos(tilt.y));
		}

		// Token: 0x06000C5D RID: 3165 RVA: 0x00033078 File Offset: 0x00031278
		public static T GetPooled(Event systemEvent)
		{
			T pooled = EventBase<T>.GetPooled();
			bool flag = !PointerEventBase<T>.IsMouse(systemEvent) && !PointerEventBase<T>.IsTouch(systemEvent) && systemEvent.rawType != EventType.DragUpdated;
			if (flag)
			{
				Debug.Assert(false, string.Concat(new string[]
				{
					"Unexpected event type: ",
					systemEvent.rawType.ToString(),
					" (",
					systemEvent.type.ToString(),
					")"
				}));
			}
			PointerType pointerType = systemEvent.pointerType;
			PointerType pointerType2 = pointerType;
			if (pointerType2 != PointerType.Touch)
			{
				if (pointerType2 != PointerType.Pen)
				{
					pooled.pointerType = PointerType.mouse;
					pooled.pointerId = PointerId.mousePointerId;
				}
				else
				{
					pooled.pointerType = PointerType.pen;
					pooled.pointerId = PointerId.penPointerIdBase;
					bool flag2 = systemEvent.penStatus == PenStatus.Barrel;
					if (flag2)
					{
						PointerDeviceState.PressButton(pooled.pointerId, 1);
					}
					else
					{
						PointerDeviceState.ReleaseButton(pooled.pointerId, 1);
					}
					bool flag3 = systemEvent.penStatus == PenStatus.Eraser;
					if (flag3)
					{
						PointerDeviceState.PressButton(pooled.pointerId, 5);
					}
					else
					{
						PointerDeviceState.ReleaseButton(pooled.pointerId, 5);
					}
				}
			}
			else
			{
				pooled.pointerType = PointerType.touch;
				pooled.pointerId = PointerId.touchPointerIdBase;
			}
			pooled.isPrimary = true;
			pooled.altitudeAngle = 0f;
			pooled.azimuthAngle = 0f;
			pooled.radius = Vector2.zero;
			pooled.radiusVariance = Vector2.zero;
			pooled.imguiEvent = systemEvent;
			bool flag4 = systemEvent.rawType == EventType.MouseDown || systemEvent.rawType == EventType.TouchDown;
			if (flag4)
			{
				PointerDeviceState.PressButton(pooled.pointerId, systemEvent.button);
				pooled.button = systemEvent.button;
			}
			else
			{
				bool flag5 = systemEvent.rawType == EventType.MouseUp || systemEvent.rawType == EventType.TouchUp;
				if (flag5)
				{
					PointerDeviceState.ReleaseButton(pooled.pointerId, systemEvent.button);
					pooled.button = systemEvent.button;
				}
				else
				{
					bool flag6 = systemEvent.rawType == EventType.MouseMove || systemEvent.rawType == EventType.TouchMove;
					if (flag6)
					{
						pooled.button = -1;
					}
				}
			}
			pooled.pressedButtons = PointerDeviceState.GetPressedButtons(pooled.pointerId);
			pooled.position = systemEvent.mousePosition;
			pooled.localPosition = systemEvent.mousePosition;
			pooled.deltaPosition = systemEvent.delta;
			pooled.clickCount = systemEvent.clickCount;
			pooled.modifiers = systemEvent.modifiers;
			pooled.tilt = systemEvent.tilt;
			pooled.penStatus = systemEvent.penStatus;
			pooled.twist = systemEvent.twist;
			PointerType pointerType3 = systemEvent.pointerType;
			PointerType pointerType4 = pointerType3;
			if (pointerType4 != PointerType.Touch)
			{
				if (pointerType4 != PointerType.Pen)
				{
					pooled.pressure = ((pooled.pressedButtons == 0) ? 0f : 0.5f);
				}
				else
				{
					pooled.pressure = systemEvent.pressure;
				}
			}
			else
			{
				pooled.pressure = systemEvent.pressure;
			}
			pooled.tangentialPressure = 0f;
			pooled.triggeredByOS = true;
			return pooled;
		}

		// Token: 0x06000C5E RID: 3166 RVA: 0x00033460 File Offset: 0x00031660
		internal static T GetPooled(EventType eventType, Vector3 mousePosition, Vector2 delta, int button, int clickCount, EventModifiers modifiers)
		{
			T pooled = EventBase<T>.GetPooled();
			pooled.pointerId = PointerId.mousePointerId;
			pooled.pointerType = PointerType.mouse;
			pooled.isPrimary = true;
			bool flag = eventType == EventType.MouseDown;
			if (flag)
			{
				PointerDeviceState.PressButton(pooled.pointerId, button);
				pooled.button = button;
			}
			else
			{
				bool flag2 = eventType == EventType.MouseUp;
				if (flag2)
				{
					PointerDeviceState.ReleaseButton(pooled.pointerId, button);
					pooled.button = button;
				}
				else
				{
					pooled.button = -1;
				}
			}
			pooled.pressedButtons = PointerDeviceState.GetPressedButtons(pooled.pointerId);
			pooled.position = mousePosition;
			pooled.localPosition = mousePosition;
			pooled.deltaPosition = delta;
			pooled.clickCount = clickCount;
			pooled.modifiers = modifiers;
			pooled.pressure = ((pooled.pressedButtons == 0) ? 0f : 0.5f);
			pooled.triggeredByOS = true;
			return pooled;
		}

		// Token: 0x06000C5F RID: 3167 RVA: 0x000335A4 File Offset: 0x000317A4
		public static T GetPooled(Touch touch, EventModifiers modifiers = EventModifiers.None)
		{
			T pooled = EventBase<T>.GetPooled();
			pooled.pointerId = touch.fingerId + PointerId.touchPointerIdBase;
			pooled.pointerType = PointerType.touch;
			bool flag = false;
			for (int i = PointerId.touchPointerIdBase; i < PointerId.touchPointerIdBase + PointerId.touchPointerCount; i++)
			{
				bool flag2 = i != pooled.pointerId && PointerDeviceState.GetPressedButtons(i) != 0;
				if (flag2)
				{
					flag = true;
					break;
				}
			}
			pooled.isPrimary = !flag;
			bool flag3 = touch.phase == TouchPhase.Began;
			if (flag3)
			{
				PointerDeviceState.PressButton(pooled.pointerId, 0);
				pooled.button = 0;
			}
			else
			{
				bool flag4 = touch.phase == TouchPhase.Ended || touch.phase == TouchPhase.Canceled;
				if (flag4)
				{
					PointerDeviceState.ReleaseButton(pooled.pointerId, 0);
					pooled.button = 0;
				}
				else
				{
					pooled.button = -1;
				}
			}
			pooled.pressedButtons = PointerDeviceState.GetPressedButtons(pooled.pointerId);
			pooled.position = touch.position;
			pooled.localPosition = touch.position;
			pooled.deltaPosition = touch.deltaPosition;
			pooled.deltaTime = touch.deltaTime;
			pooled.clickCount = touch.tapCount;
			pooled.pressure = ((Mathf.Abs(touch.maximumPossiblePressure) > 1E-30f) ? (touch.pressure / touch.maximumPossiblePressure) : 1f);
			pooled.tangentialPressure = 0f;
			pooled.altitudeAngle = touch.altitudeAngle;
			pooled.azimuthAngle = touch.azimuthAngle;
			pooled.twist = 0f;
			pooled.tilt = new Vector2(0f, 0f);
			pooled.penStatus = PenStatus.None;
			pooled.radius = new Vector2(touch.radius, touch.radius);
			pooled.radiusVariance = new Vector2(touch.radiusVariance, touch.radiusVariance);
			pooled.modifiers = modifiers;
			pooled.triggeredByOS = true;
			return pooled;
		}

		// Token: 0x06000C60 RID: 3168 RVA: 0x0003384C File Offset: 0x00031A4C
		public static T GetPooled(PenData pen, EventModifiers modifiers = EventModifiers.None)
		{
			T pooled = EventBase<T>.GetPooled();
			pooled.pointerId = PointerId.penPointerIdBase;
			pooled.pointerType = PointerType.pen;
			pooled.isPrimary = true;
			bool flag = pen.contactType == PenEventType.PenDown;
			if (flag)
			{
				PointerDeviceState.PressButton(pooled.pointerId, 0);
				pooled.button = 0;
			}
			else
			{
				bool flag2 = pen.contactType == PenEventType.PenUp;
				if (flag2)
				{
					PointerDeviceState.ReleaseButton(pooled.pointerId, 0);
					pooled.button = 0;
				}
				else
				{
					pooled.button = -1;
				}
			}
			bool flag3 = pen.penStatus == PenStatus.Barrel;
			if (flag3)
			{
				PointerDeviceState.PressButton(pooled.pointerId, 1);
			}
			else
			{
				PointerDeviceState.ReleaseButton(pooled.pointerId, 1);
			}
			bool flag4 = pen.penStatus == PenStatus.Eraser;
			if (flag4)
			{
				PointerDeviceState.PressButton(pooled.pointerId, 5);
			}
			else
			{
				PointerDeviceState.ReleaseButton(pooled.pointerId, 5);
			}
			pooled.pressedButtons = PointerDeviceState.GetPressedButtons(pooled.pointerId);
			pooled.position = pen.position;
			pooled.localPosition = pen.position;
			pooled.deltaPosition = pen.deltaPos;
			pooled.clickCount = 0;
			pooled.pressure = pen.pressure;
			pooled.tangentialPressure = 0f;
			pooled.twist = pen.twist;
			pooled.tilt = pen.tilt;
			pooled.penStatus = pen.penStatus;
			pooled.radius = Vector2.zero;
			pooled.radiusVariance = Vector2.zero;
			pooled.modifiers = modifiers;
			pooled.triggeredByOS = true;
			return pooled;
		}

		// Token: 0x06000C61 RID: 3169 RVA: 0x00033A70 File Offset: 0x00031C70
		internal static T GetPooled(IPointerEvent triggerEvent, Vector2 position, int pointerId)
		{
			bool flag = triggerEvent != null;
			T t;
			if (flag)
			{
				t = PointerEventBase<T>.GetPooled(triggerEvent);
			}
			else
			{
				T pooled = EventBase<T>.GetPooled();
				pooled.position = position;
				pooled.localPosition = position;
				pooled.pointerId = pointerId;
				pooled.pointerType = PointerType.GetPointerType(pointerId);
				t = pooled;
			}
			return t;
		}

		// Token: 0x06000C62 RID: 3170 RVA: 0x00033AE0 File Offset: 0x00031CE0
		public static T GetPooled(IPointerEvent triggerEvent)
		{
			T pooled = EventBase<T>.GetPooled();
			bool flag = triggerEvent != null;
			if (flag)
			{
				pooled.pointerId = triggerEvent.pointerId;
				pooled.pointerType = triggerEvent.pointerType;
				pooled.isPrimary = triggerEvent.isPrimary;
				pooled.button = triggerEvent.button;
				pooled.pressedButtons = triggerEvent.pressedButtons;
				pooled.position = triggerEvent.position;
				pooled.localPosition = triggerEvent.localPosition;
				pooled.deltaPosition = triggerEvent.deltaPosition;
				pooled.deltaTime = triggerEvent.deltaTime;
				pooled.clickCount = triggerEvent.clickCount;
				pooled.pressure = triggerEvent.pressure;
				pooled.tangentialPressure = triggerEvent.tangentialPressure;
				pooled.altitudeAngle = triggerEvent.altitudeAngle;
				pooled.azimuthAngle = triggerEvent.azimuthAngle;
				pooled.twist = triggerEvent.twist;
				pooled.tilt = triggerEvent.tilt;
				pooled.penStatus = triggerEvent.penStatus;
				pooled.radius = triggerEvent.radius;
				pooled.radiusVariance = triggerEvent.radiusVariance;
				pooled.modifiers = triggerEvent.modifiers;
				IPointerEventInternal pointerEventInternal = triggerEvent as IPointerEventInternal;
				bool flag2 = pointerEventInternal != null;
				if (flag2)
				{
					pooled.triggeredByOS |= pointerEventInternal.triggeredByOS;
				}
			}
			return pooled;
		}

		// Token: 0x06000C63 RID: 3171 RVA: 0x00033C9C File Offset: 0x00031E9C
		protected internal override void PreDispatch(IPanel panel)
		{
			base.PreDispatch(panel);
			bool triggeredByOS = ((IPointerEventInternal)this).triggeredByOS;
			if (triggeredByOS)
			{
				PointerDeviceState.SavePointerPosition(this.pointerId, this.position, panel, panel.contextType);
			}
		}

		// Token: 0x06000C64 RID: 3172 RVA: 0x00033CDC File Offset: 0x00031EDC
		protected internal override void PostDispatch(IPanel panel)
		{
			for (int i = 0; i < PointerId.maxPointers; i++)
			{
				panel.ProcessPointerCapture(i);
			}
			bool flag = !panel.ShouldSendCompatibilityMouseEvents(this) && ((IPointerEventInternal)this).triggeredByOS;
			if (flag)
			{
				BaseVisualElementPanel baseVisualElementPanel = panel as BaseVisualElementPanel;
				if (baseVisualElementPanel != null)
				{
					baseVisualElementPanel.CommitElementUnderPointers();
				}
			}
			base.PostDispatch(panel);
		}

		// Token: 0x06000C65 RID: 3173 RVA: 0x00033D3C File Offset: 0x00031F3C
		protected PointerEventBase()
		{
			this.LocalInit();
		}

		// Token: 0x04000633 RID: 1587
		private bool m_AltitudeNeedsConversion = true;

		// Token: 0x04000634 RID: 1588
		private bool m_AzimuthNeedsConversion = true;

		// Token: 0x04000635 RID: 1589
		private float m_AltitudeAngle = 0f;

		// Token: 0x04000636 RID: 1590
		private float m_AzimuthAngle = 0f;

		// Token: 0x04000637 RID: 1591
		private bool m_TiltNeeded = true;

		// Token: 0x04000638 RID: 1592
		private Vector2 m_Tilt = new Vector2(0f, 0f);
	}
}
