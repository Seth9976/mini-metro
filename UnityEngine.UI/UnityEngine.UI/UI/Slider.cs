using System;
using UnityEngine.Events;
using UnityEngine.EventSystems;

namespace UnityEngine.UI
{
	// Token: 0x02000060 RID: 96
	[AddComponentMenu("UI/Slider", 34)]
	[RequireComponent(typeof(RectTransform))]
	[ExecuteAlways]
	public class Slider : Selectable, IDragHandler, IEventSystemHandler, IInitializePotentialDragHandler, ICanvasElement
	{
		// Token: 0x17000123 RID: 291
		// (get) Token: 0x0600042F RID: 1071 RVA: 0x000130A5 File Offset: 0x000112A5
		// (set) Token: 0x06000430 RID: 1072 RVA: 0x000130AD File Offset: 0x000112AD
		public RectTransform fillRect
		{
			get
			{
				return this.m_FillRect;
			}
			set
			{
				if (SetPropertyUtility.SetClass<RectTransform>(ref this.m_FillRect, value))
				{
					this.UpdateCachedReferences();
					this.UpdateVisuals();
				}
			}
		}

		// Token: 0x17000124 RID: 292
		// (get) Token: 0x06000431 RID: 1073 RVA: 0x000130C9 File Offset: 0x000112C9
		// (set) Token: 0x06000432 RID: 1074 RVA: 0x000130D1 File Offset: 0x000112D1
		public RectTransform handleRect
		{
			get
			{
				return this.m_HandleRect;
			}
			set
			{
				if (SetPropertyUtility.SetClass<RectTransform>(ref this.m_HandleRect, value))
				{
					this.UpdateCachedReferences();
					this.UpdateVisuals();
				}
			}
		}

		// Token: 0x17000125 RID: 293
		// (get) Token: 0x06000433 RID: 1075 RVA: 0x000130ED File Offset: 0x000112ED
		// (set) Token: 0x06000434 RID: 1076 RVA: 0x000130F5 File Offset: 0x000112F5
		public Slider.Direction direction
		{
			get
			{
				return this.m_Direction;
			}
			set
			{
				if (SetPropertyUtility.SetStruct<Slider.Direction>(ref this.m_Direction, value))
				{
					this.UpdateVisuals();
				}
			}
		}

		// Token: 0x17000126 RID: 294
		// (get) Token: 0x06000435 RID: 1077 RVA: 0x0001310B File Offset: 0x0001130B
		// (set) Token: 0x06000436 RID: 1078 RVA: 0x00013113 File Offset: 0x00011313
		public float minValue
		{
			get
			{
				return this.m_MinValue;
			}
			set
			{
				if (SetPropertyUtility.SetStruct<float>(ref this.m_MinValue, value))
				{
					this.Set(this.m_Value, true);
					this.UpdateVisuals();
				}
			}
		}

		// Token: 0x17000127 RID: 295
		// (get) Token: 0x06000437 RID: 1079 RVA: 0x00013136 File Offset: 0x00011336
		// (set) Token: 0x06000438 RID: 1080 RVA: 0x0001313E File Offset: 0x0001133E
		public float maxValue
		{
			get
			{
				return this.m_MaxValue;
			}
			set
			{
				if (SetPropertyUtility.SetStruct<float>(ref this.m_MaxValue, value))
				{
					this.Set(this.m_Value, true);
					this.UpdateVisuals();
				}
			}
		}

		// Token: 0x17000128 RID: 296
		// (get) Token: 0x06000439 RID: 1081 RVA: 0x00013161 File Offset: 0x00011361
		// (set) Token: 0x0600043A RID: 1082 RVA: 0x00013169 File Offset: 0x00011369
		public bool wholeNumbers
		{
			get
			{
				return this.m_WholeNumbers;
			}
			set
			{
				if (SetPropertyUtility.SetStruct<bool>(ref this.m_WholeNumbers, value))
				{
					this.Set(this.m_Value, true);
					this.UpdateVisuals();
				}
			}
		}

		// Token: 0x17000129 RID: 297
		// (get) Token: 0x0600043B RID: 1083 RVA: 0x0001318C File Offset: 0x0001138C
		// (set) Token: 0x0600043C RID: 1084 RVA: 0x000131A8 File Offset: 0x000113A8
		public virtual float value
		{
			get
			{
				if (!this.wholeNumbers)
				{
					return this.m_Value;
				}
				return Mathf.Round(this.m_Value);
			}
			set
			{
				this.Set(value, true);
			}
		}

		// Token: 0x0600043D RID: 1085 RVA: 0x000131B2 File Offset: 0x000113B2
		public virtual void SetValueWithoutNotify(float input)
		{
			this.Set(input, false);
		}

		// Token: 0x1700012A RID: 298
		// (get) Token: 0x0600043E RID: 1086 RVA: 0x000131BC File Offset: 0x000113BC
		// (set) Token: 0x0600043F RID: 1087 RVA: 0x000131EE File Offset: 0x000113EE
		public float normalizedValue
		{
			get
			{
				if (Mathf.Approximately(this.minValue, this.maxValue))
				{
					return 0f;
				}
				return Mathf.InverseLerp(this.minValue, this.maxValue, this.value);
			}
			set
			{
				this.value = Mathf.Lerp(this.minValue, this.maxValue, value);
			}
		}

		// Token: 0x1700012B RID: 299
		// (get) Token: 0x06000440 RID: 1088 RVA: 0x00013208 File Offset: 0x00011408
		// (set) Token: 0x06000441 RID: 1089 RVA: 0x00013210 File Offset: 0x00011410
		public Slider.SliderEvent onValueChanged
		{
			get
			{
				return this.m_OnValueChanged;
			}
			set
			{
				this.m_OnValueChanged = value;
			}
		}

		// Token: 0x1700012C RID: 300
		// (get) Token: 0x06000442 RID: 1090 RVA: 0x00013219 File Offset: 0x00011419
		private float stepSize
		{
			get
			{
				if (!this.wholeNumbers)
				{
					return (this.maxValue - this.minValue) * 0.1f;
				}
				return 1f;
			}
		}

		// Token: 0x06000443 RID: 1091 RVA: 0x0001323C File Offset: 0x0001143C
		protected Slider()
		{
		}

		// Token: 0x06000444 RID: 1092 RVA: 0x00002169 File Offset: 0x00000369
		public virtual void Rebuild(CanvasUpdate executing)
		{
		}

		// Token: 0x06000445 RID: 1093 RVA: 0x00002169 File Offset: 0x00000369
		public virtual void LayoutComplete()
		{
		}

		// Token: 0x06000446 RID: 1094 RVA: 0x00002169 File Offset: 0x00000369
		public virtual void GraphicUpdateComplete()
		{
		}

		// Token: 0x06000447 RID: 1095 RVA: 0x00013265 File Offset: 0x00011465
		protected override void OnEnable()
		{
			base.OnEnable();
			this.UpdateCachedReferences();
			this.Set(this.m_Value, false);
			this.UpdateVisuals();
		}

		// Token: 0x06000448 RID: 1096 RVA: 0x00013286 File Offset: 0x00011486
		protected override void OnDisable()
		{
			this.m_Tracker.Clear();
			base.OnDisable();
		}

		// Token: 0x06000449 RID: 1097 RVA: 0x00013299 File Offset: 0x00011499
		protected virtual void Update()
		{
			if (this.m_DelayedUpdateVisuals)
			{
				this.m_DelayedUpdateVisuals = false;
				this.Set(this.m_Value, false);
				this.UpdateVisuals();
			}
		}

		// Token: 0x0600044A RID: 1098 RVA: 0x000132C0 File Offset: 0x000114C0
		protected override void OnDidApplyAnimationProperties()
		{
			this.m_Value = this.ClampValue(this.m_Value);
			float num = this.normalizedValue;
			if (this.m_FillContainerRect != null)
			{
				if (this.m_FillImage != null && this.m_FillImage.type == Image.Type.Filled)
				{
					num = this.m_FillImage.fillAmount;
				}
				else
				{
					num = (this.reverseValue ? (1f - this.m_FillRect.anchorMin[(int)this.axis]) : this.m_FillRect.anchorMax[(int)this.axis]);
				}
			}
			else if (this.m_HandleContainerRect != null)
			{
				num = (this.reverseValue ? (1f - this.m_HandleRect.anchorMin[(int)this.axis]) : this.m_HandleRect.anchorMin[(int)this.axis]);
			}
			this.UpdateVisuals();
			if (num != this.normalizedValue)
			{
				UISystemProfilerApi.AddMarker("Slider.value", this);
				this.onValueChanged.Invoke(this.m_Value);
			}
			base.OnDidApplyAnimationProperties();
		}

		// Token: 0x0600044B RID: 1099 RVA: 0x000133E8 File Offset: 0x000115E8
		private void UpdateCachedReferences()
		{
			if (this.m_FillRect && this.m_FillRect != (RectTransform)base.transform)
			{
				this.m_FillTransform = this.m_FillRect.transform;
				this.m_FillImage = this.m_FillRect.GetComponent<Image>();
				if (this.m_FillTransform.parent != null)
				{
					this.m_FillContainerRect = this.m_FillTransform.parent.GetComponent<RectTransform>();
				}
			}
			else
			{
				this.m_FillRect = null;
				this.m_FillContainerRect = null;
				this.m_FillImage = null;
			}
			if (this.m_HandleRect && this.m_HandleRect != (RectTransform)base.transform)
			{
				this.m_HandleTransform = this.m_HandleRect.transform;
				if (this.m_HandleTransform.parent != null)
				{
					this.m_HandleContainerRect = this.m_HandleTransform.parent.GetComponent<RectTransform>();
					return;
				}
			}
			else
			{
				this.m_HandleRect = null;
				this.m_HandleContainerRect = null;
			}
		}

		// Token: 0x0600044C RID: 1100 RVA: 0x000134EC File Offset: 0x000116EC
		private float ClampValue(float input)
		{
			float num = Mathf.Clamp(input, this.minValue, this.maxValue);
			if (this.wholeNumbers)
			{
				num = Mathf.Round(num);
			}
			return num;
		}

		// Token: 0x0600044D RID: 1101 RVA: 0x0001351C File Offset: 0x0001171C
		protected virtual void Set(float input, bool sendCallback = true)
		{
			float num = this.ClampValue(input);
			if (this.m_Value == num)
			{
				return;
			}
			this.m_Value = num;
			this.UpdateVisuals();
			if (sendCallback)
			{
				UISystemProfilerApi.AddMarker("Slider.value", this);
				this.m_OnValueChanged.Invoke(num);
			}
		}

		// Token: 0x0600044E RID: 1102 RVA: 0x00013562 File Offset: 0x00011762
		protected override void OnRectTransformDimensionsChange()
		{
			base.OnRectTransformDimensionsChange();
			if (!this.IsActive())
			{
				return;
			}
			this.UpdateVisuals();
		}

		// Token: 0x1700012D RID: 301
		// (get) Token: 0x0600044F RID: 1103 RVA: 0x00013579 File Offset: 0x00011779
		private Slider.Axis axis
		{
			get
			{
				if (this.m_Direction != Slider.Direction.LeftToRight && this.m_Direction != Slider.Direction.RightToLeft)
				{
					return Slider.Axis.Vertical;
				}
				return Slider.Axis.Horizontal;
			}
		}

		// Token: 0x1700012E RID: 302
		// (get) Token: 0x06000450 RID: 1104 RVA: 0x0001358F File Offset: 0x0001178F
		private bool reverseValue
		{
			get
			{
				return this.m_Direction == Slider.Direction.RightToLeft || this.m_Direction == Slider.Direction.TopToBottom;
			}
		}

		// Token: 0x06000451 RID: 1105 RVA: 0x000135A8 File Offset: 0x000117A8
		private void UpdateVisuals()
		{
			this.m_Tracker.Clear();
			if (this.m_FillContainerRect != null)
			{
				this.m_Tracker.Add(this, this.m_FillRect, DrivenTransformProperties.Anchors);
				Vector2 zero = Vector2.zero;
				Vector2 one = Vector2.one;
				if (this.m_FillImage != null && this.m_FillImage.type == Image.Type.Filled)
				{
					this.m_FillImage.fillAmount = this.normalizedValue;
				}
				else if (this.reverseValue)
				{
					zero[(int)this.axis] = 1f - this.normalizedValue;
				}
				else
				{
					one[(int)this.axis] = this.normalizedValue;
				}
				this.m_FillRect.anchorMin = zero;
				this.m_FillRect.anchorMax = one;
			}
			if (this.m_HandleContainerRect != null)
			{
				this.m_Tracker.Add(this, this.m_HandleRect, DrivenTransformProperties.Anchors);
				Vector2 zero2 = Vector2.zero;
				Vector2 one2 = Vector2.one;
				zero2[(int)this.axis] = (one2[(int)this.axis] = (this.reverseValue ? (1f - this.normalizedValue) : this.normalizedValue));
				this.m_HandleRect.anchorMin = zero2;
				this.m_HandleRect.anchorMax = one2;
			}
		}

		// Token: 0x06000452 RID: 1106 RVA: 0x000136F8 File Offset: 0x000118F8
		private void UpdateDrag(PointerEventData eventData, Camera cam)
		{
			RectTransform rectTransform = this.m_HandleContainerRect ?? this.m_FillContainerRect;
			if (rectTransform != null && rectTransform.rect.size[(int)this.axis] > 0f)
			{
				Vector2 zero = Vector2.zero;
				if (!MultipleDisplayUtilities.GetRelativeMousePositionForDrag(eventData, ref zero))
				{
					return;
				}
				Vector2 vector;
				if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(rectTransform, zero, cam, out vector))
				{
					return;
				}
				vector -= rectTransform.rect.position;
				float num = Mathf.Clamp01((vector - this.m_Offset)[(int)this.axis] / rectTransform.rect.size[(int)this.axis]);
				this.normalizedValue = (this.reverseValue ? (1f - num) : num);
			}
		}

		// Token: 0x06000453 RID: 1107 RVA: 0x00010202 File Offset: 0x0000E402
		private bool MayDrag(PointerEventData eventData)
		{
			return this.IsActive() && this.IsInteractable() && eventData.button == PointerEventData.InputButton.Left;
		}

		// Token: 0x06000454 RID: 1108 RVA: 0x000137D8 File Offset: 0x000119D8
		public override void OnPointerDown(PointerEventData eventData)
		{
			if (!this.MayDrag(eventData))
			{
				return;
			}
			base.OnPointerDown(eventData);
			this.m_Offset = Vector2.zero;
			if (this.m_HandleContainerRect != null && RectTransformUtility.RectangleContainsScreenPoint(this.m_HandleRect, eventData.pointerPressRaycast.screenPosition, eventData.enterEventCamera))
			{
				Vector2 vector;
				if (RectTransformUtility.ScreenPointToLocalPointInRectangle(this.m_HandleRect, eventData.pointerPressRaycast.screenPosition, eventData.pressEventCamera, out vector))
				{
					this.m_Offset = vector;
					return;
				}
			}
			else
			{
				this.UpdateDrag(eventData, eventData.pressEventCamera);
			}
		}

		// Token: 0x06000455 RID: 1109 RVA: 0x00013862 File Offset: 0x00011A62
		public virtual void OnDrag(PointerEventData eventData)
		{
			if (!this.MayDrag(eventData))
			{
				return;
			}
			this.UpdateDrag(eventData, eventData.pressEventCamera);
		}

		// Token: 0x06000456 RID: 1110 RVA: 0x0001387C File Offset: 0x00011A7C
		public override void OnMove(AxisEventData eventData)
		{
			if (!this.IsActive() || !this.IsInteractable())
			{
				base.OnMove(eventData);
				return;
			}
			switch (eventData.moveDir)
			{
			case MoveDirection.Left:
				if (this.axis == Slider.Axis.Horizontal && this.FindSelectableOnLeft() == null)
				{
					this.Set(this.reverseValue ? (this.value + this.stepSize) : (this.value - this.stepSize), true);
					return;
				}
				base.OnMove(eventData);
				return;
			case MoveDirection.Up:
				if (this.axis == Slider.Axis.Vertical && this.FindSelectableOnUp() == null)
				{
					this.Set(this.reverseValue ? (this.value - this.stepSize) : (this.value + this.stepSize), true);
					return;
				}
				base.OnMove(eventData);
				return;
			case MoveDirection.Right:
				if (this.axis == Slider.Axis.Horizontal && this.FindSelectableOnRight() == null)
				{
					this.Set(this.reverseValue ? (this.value - this.stepSize) : (this.value + this.stepSize), true);
					return;
				}
				base.OnMove(eventData);
				return;
			case MoveDirection.Down:
				if (this.axis == Slider.Axis.Vertical && this.FindSelectableOnDown() == null)
				{
					this.Set(this.reverseValue ? (this.value + this.stepSize) : (this.value - this.stepSize), true);
					return;
				}
				base.OnMove(eventData);
				return;
			default:
				return;
			}
		}

		// Token: 0x06000457 RID: 1111 RVA: 0x000139E8 File Offset: 0x00011BE8
		public override Selectable FindSelectableOnLeft()
		{
			if (base.navigation.mode == Navigation.Mode.Automatic && this.axis == Slider.Axis.Horizontal)
			{
				return null;
			}
			return base.FindSelectableOnLeft();
		}

		// Token: 0x06000458 RID: 1112 RVA: 0x00013A18 File Offset: 0x00011C18
		public override Selectable FindSelectableOnRight()
		{
			if (base.navigation.mode == Navigation.Mode.Automatic && this.axis == Slider.Axis.Horizontal)
			{
				return null;
			}
			return base.FindSelectableOnRight();
		}

		// Token: 0x06000459 RID: 1113 RVA: 0x00013A48 File Offset: 0x00011C48
		public override Selectable FindSelectableOnUp()
		{
			if (base.navigation.mode == Navigation.Mode.Automatic && this.axis == Slider.Axis.Vertical)
			{
				return null;
			}
			return base.FindSelectableOnUp();
		}

		// Token: 0x0600045A RID: 1114 RVA: 0x00013A78 File Offset: 0x00011C78
		public override Selectable FindSelectableOnDown()
		{
			if (base.navigation.mode == Navigation.Mode.Automatic && this.axis == Slider.Axis.Vertical)
			{
				return null;
			}
			return base.FindSelectableOnDown();
		}

		// Token: 0x0600045B RID: 1115 RVA: 0x0001059B File Offset: 0x0000E79B
		public virtual void OnInitializePotentialDrag(PointerEventData eventData)
		{
			eventData.useDragThreshold = false;
		}

		// Token: 0x0600045C RID: 1116 RVA: 0x00013AA8 File Offset: 0x00011CA8
		public void SetDirection(Slider.Direction direction, bool includeRectLayouts)
		{
			Slider.Axis axis = this.axis;
			bool reverseValue = this.reverseValue;
			this.direction = direction;
			if (!includeRectLayouts)
			{
				return;
			}
			if (this.axis != axis)
			{
				RectTransformUtility.FlipLayoutAxes(base.transform as RectTransform, true, true);
			}
			if (this.reverseValue != reverseValue)
			{
				RectTransformUtility.FlipLayoutOnAxis(base.transform as RectTransform, (int)this.axis, true, true);
			}
		}

		// Token: 0x0600045D RID: 1117 RVA: 0x00004D10 File Offset: 0x00002F10
		Transform ICanvasElement.get_transform()
		{
			return base.transform;
		}

		// Token: 0x040001F3 RID: 499
		[SerializeField]
		private RectTransform m_FillRect;

		// Token: 0x040001F4 RID: 500
		[SerializeField]
		private RectTransform m_HandleRect;

		// Token: 0x040001F5 RID: 501
		[Space]
		[SerializeField]
		private Slider.Direction m_Direction;

		// Token: 0x040001F6 RID: 502
		[SerializeField]
		private float m_MinValue;

		// Token: 0x040001F7 RID: 503
		[SerializeField]
		private float m_MaxValue = 1f;

		// Token: 0x040001F8 RID: 504
		[SerializeField]
		private bool m_WholeNumbers;

		// Token: 0x040001F9 RID: 505
		[SerializeField]
		protected float m_Value;

		// Token: 0x040001FA RID: 506
		[Space]
		[SerializeField]
		private Slider.SliderEvent m_OnValueChanged = new Slider.SliderEvent();

		// Token: 0x040001FB RID: 507
		private Image m_FillImage;

		// Token: 0x040001FC RID: 508
		private Transform m_FillTransform;

		// Token: 0x040001FD RID: 509
		private RectTransform m_FillContainerRect;

		// Token: 0x040001FE RID: 510
		private Transform m_HandleTransform;

		// Token: 0x040001FF RID: 511
		private RectTransform m_HandleContainerRect;

		// Token: 0x04000200 RID: 512
		private Vector2 m_Offset = Vector2.zero;

		// Token: 0x04000201 RID: 513
		private DrivenRectTransformTracker m_Tracker;

		// Token: 0x04000202 RID: 514
		private bool m_DelayedUpdateVisuals;

		// Token: 0x02000061 RID: 97
		public enum Direction
		{
			// Token: 0x04000204 RID: 516
			LeftToRight,
			// Token: 0x04000205 RID: 517
			RightToLeft,
			// Token: 0x04000206 RID: 518
			BottomToTop,
			// Token: 0x04000207 RID: 519
			TopToBottom
		}

		// Token: 0x02000062 RID: 98
		[Serializable]
		public class SliderEvent : UnityEvent<float>
		{
		}

		// Token: 0x02000063 RID: 99
		private enum Axis
		{
			// Token: 0x04000209 RID: 521
			Horizontal,
			// Token: 0x0400020A RID: 522
			Vertical
		}
	}
}
