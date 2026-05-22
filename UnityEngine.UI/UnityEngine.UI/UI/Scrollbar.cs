using System;
using System.Collections;
using UnityEngine.Events;
using UnityEngine.EventSystems;

namespace UnityEngine.UI
{
	// Token: 0x02000053 RID: 83
	[RequireComponent(typeof(RectTransform))]
	[ExecuteAlways]
	[AddComponentMenu("UI/Scrollbar", 36)]
	public class Scrollbar : Selectable, IBeginDragHandler, IEventSystemHandler, IDragHandler, IInitializePotentialDragHandler, ICanvasElement
	{
		// Token: 0x170000E9 RID: 233
		// (get) Token: 0x0600035E RID: 862 RVA: 0x0000FD5F File Offset: 0x0000DF5F
		// (set) Token: 0x0600035F RID: 863 RVA: 0x0000FD67 File Offset: 0x0000DF67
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

		// Token: 0x170000EA RID: 234
		// (get) Token: 0x06000360 RID: 864 RVA: 0x0000FD83 File Offset: 0x0000DF83
		// (set) Token: 0x06000361 RID: 865 RVA: 0x0000FD8B File Offset: 0x0000DF8B
		public Scrollbar.Direction direction
		{
			get
			{
				return this.m_Direction;
			}
			set
			{
				if (SetPropertyUtility.SetStruct<Scrollbar.Direction>(ref this.m_Direction, value))
				{
					this.UpdateVisuals();
				}
			}
		}

		// Token: 0x06000362 RID: 866 RVA: 0x0000FDA1 File Offset: 0x0000DFA1
		protected Scrollbar()
		{
		}

		// Token: 0x170000EB RID: 235
		// (get) Token: 0x06000363 RID: 867 RVA: 0x0000FDCC File Offset: 0x0000DFCC
		// (set) Token: 0x06000364 RID: 868 RVA: 0x0000FE05 File Offset: 0x0000E005
		public float value
		{
			get
			{
				float num = this.m_Value;
				if (this.m_NumberOfSteps > 1)
				{
					num = Mathf.Round(num * (float)(this.m_NumberOfSteps - 1)) / (float)(this.m_NumberOfSteps - 1);
				}
				return num;
			}
			set
			{
				this.Set(value, true);
			}
		}

		// Token: 0x06000365 RID: 869 RVA: 0x0000FE0F File Offset: 0x0000E00F
		public virtual void SetValueWithoutNotify(float input)
		{
			this.Set(input, false);
		}

		// Token: 0x170000EC RID: 236
		// (get) Token: 0x06000366 RID: 870 RVA: 0x0000FE19 File Offset: 0x0000E019
		// (set) Token: 0x06000367 RID: 871 RVA: 0x0000FE21 File Offset: 0x0000E021
		public float size
		{
			get
			{
				return this.m_Size;
			}
			set
			{
				if (SetPropertyUtility.SetStruct<float>(ref this.m_Size, Mathf.Clamp01(value)))
				{
					this.UpdateVisuals();
				}
			}
		}

		// Token: 0x170000ED RID: 237
		// (get) Token: 0x06000368 RID: 872 RVA: 0x0000FE3C File Offset: 0x0000E03C
		// (set) Token: 0x06000369 RID: 873 RVA: 0x0000FE44 File Offset: 0x0000E044
		public int numberOfSteps
		{
			get
			{
				return this.m_NumberOfSteps;
			}
			set
			{
				if (SetPropertyUtility.SetStruct<int>(ref this.m_NumberOfSteps, value))
				{
					this.Set(this.m_Value, true);
					this.UpdateVisuals();
				}
			}
		}

		// Token: 0x170000EE RID: 238
		// (get) Token: 0x0600036A RID: 874 RVA: 0x0000FE67 File Offset: 0x0000E067
		// (set) Token: 0x0600036B RID: 875 RVA: 0x0000FE6F File Offset: 0x0000E06F
		public Scrollbar.ScrollEvent onValueChanged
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

		// Token: 0x170000EF RID: 239
		// (get) Token: 0x0600036C RID: 876 RVA: 0x0000FE78 File Offset: 0x0000E078
		private float stepSize
		{
			get
			{
				if (this.m_NumberOfSteps <= 1)
				{
					return 0.1f;
				}
				return 1f / (float)(this.m_NumberOfSteps - 1);
			}
		}

		// Token: 0x0600036D RID: 877 RVA: 0x00002169 File Offset: 0x00000369
		public virtual void Rebuild(CanvasUpdate executing)
		{
		}

		// Token: 0x0600036E RID: 878 RVA: 0x00002169 File Offset: 0x00000369
		public virtual void LayoutComplete()
		{
		}

		// Token: 0x0600036F RID: 879 RVA: 0x00002169 File Offset: 0x00000369
		public virtual void GraphicUpdateComplete()
		{
		}

		// Token: 0x06000370 RID: 880 RVA: 0x0000FE98 File Offset: 0x0000E098
		protected override void OnEnable()
		{
			base.OnEnable();
			this.UpdateCachedReferences();
			this.Set(this.m_Value, false);
			this.UpdateVisuals();
		}

		// Token: 0x06000371 RID: 881 RVA: 0x0000FEB9 File Offset: 0x0000E0B9
		protected override void OnDisable()
		{
			this.m_Tracker.Clear();
			base.OnDisable();
		}

		// Token: 0x06000372 RID: 882 RVA: 0x0000FECC File Offset: 0x0000E0CC
		protected virtual void Update()
		{
			if (this.m_DelayedUpdateVisuals)
			{
				this.m_DelayedUpdateVisuals = false;
				this.UpdateVisuals();
			}
		}

		// Token: 0x06000373 RID: 883 RVA: 0x0000FEE3 File Offset: 0x0000E0E3
		private void UpdateCachedReferences()
		{
			if (this.m_HandleRect && this.m_HandleRect.parent != null)
			{
				this.m_ContainerRect = this.m_HandleRect.parent.GetComponent<RectTransform>();
				return;
			}
			this.m_ContainerRect = null;
		}

		// Token: 0x06000374 RID: 884 RVA: 0x0000FF23 File Offset: 0x0000E123
		private void Set(float input, bool sendCallback = true)
		{
			float value = this.m_Value;
			this.m_Value = input;
			if (value == this.value)
			{
				return;
			}
			this.UpdateVisuals();
			if (sendCallback)
			{
				UISystemProfilerApi.AddMarker("Scrollbar.value", this);
				this.m_OnValueChanged.Invoke(this.value);
			}
		}

		// Token: 0x06000375 RID: 885 RVA: 0x0000FF60 File Offset: 0x0000E160
		protected override void OnRectTransformDimensionsChange()
		{
			base.OnRectTransformDimensionsChange();
			if (!this.IsActive())
			{
				return;
			}
			this.UpdateVisuals();
		}

		// Token: 0x170000F0 RID: 240
		// (get) Token: 0x06000376 RID: 886 RVA: 0x0000FF77 File Offset: 0x0000E177
		private Scrollbar.Axis axis
		{
			get
			{
				if (this.m_Direction != Scrollbar.Direction.LeftToRight && this.m_Direction != Scrollbar.Direction.RightToLeft)
				{
					return Scrollbar.Axis.Vertical;
				}
				return Scrollbar.Axis.Horizontal;
			}
		}

		// Token: 0x170000F1 RID: 241
		// (get) Token: 0x06000377 RID: 887 RVA: 0x0000FF8D File Offset: 0x0000E18D
		private bool reverseValue
		{
			get
			{
				return this.m_Direction == Scrollbar.Direction.RightToLeft || this.m_Direction == Scrollbar.Direction.TopToBottom;
			}
		}

		// Token: 0x06000378 RID: 888 RVA: 0x0000FFA4 File Offset: 0x0000E1A4
		private void UpdateVisuals()
		{
			this.m_Tracker.Clear();
			if (this.m_ContainerRect != null)
			{
				this.m_Tracker.Add(this, this.m_HandleRect, DrivenTransformProperties.Anchors);
				Vector2 zero = Vector2.zero;
				Vector2 one = Vector2.one;
				float num = Mathf.Clamp01(this.value) * (1f - this.size);
				if (this.reverseValue)
				{
					zero[(int)this.axis] = 1f - num - this.size;
					one[(int)this.axis] = 1f - num;
				}
				else
				{
					zero[(int)this.axis] = num;
					one[(int)this.axis] = num + this.size;
				}
				this.m_HandleRect.anchorMin = zero;
				this.m_HandleRect.anchorMax = one;
			}
		}

		// Token: 0x06000379 RID: 889 RVA: 0x00010080 File Offset: 0x0000E280
		private void UpdateDrag(PointerEventData eventData)
		{
			if (eventData.button != PointerEventData.InputButton.Left)
			{
				return;
			}
			if (this.m_ContainerRect == null)
			{
				return;
			}
			Vector2 zero = Vector2.zero;
			if (!MultipleDisplayUtilities.GetRelativeMousePositionForDrag(eventData, ref zero))
			{
				return;
			}
			Vector2 vector;
			if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(this.m_ContainerRect, zero, eventData.pressEventCamera, out vector))
			{
				return;
			}
			Vector2 vector2 = vector - this.m_Offset - this.m_ContainerRect.rect.position - (this.m_HandleRect.rect.size - this.m_HandleRect.sizeDelta) * 0.5f;
			float num = ((this.axis == Scrollbar.Axis.Horizontal) ? this.m_ContainerRect.rect.width : this.m_ContainerRect.rect.height) * (1f - this.size);
			if (num <= 0f)
			{
				return;
			}
			this.DoUpdateDrag(vector2, num);
		}

		// Token: 0x0600037A RID: 890 RVA: 0x00010178 File Offset: 0x0000E378
		private void DoUpdateDrag(Vector2 handleCorner, float remainingSize)
		{
			switch (this.m_Direction)
			{
			case Scrollbar.Direction.LeftToRight:
				this.Set(Mathf.Clamp01(handleCorner.x / remainingSize), true);
				return;
			case Scrollbar.Direction.RightToLeft:
				this.Set(Mathf.Clamp01(1f - handleCorner.x / remainingSize), true);
				return;
			case Scrollbar.Direction.BottomToTop:
				this.Set(Mathf.Clamp01(handleCorner.y / remainingSize), true);
				return;
			case Scrollbar.Direction.TopToBottom:
				this.Set(Mathf.Clamp01(1f - handleCorner.y / remainingSize), true);
				return;
			default:
				return;
			}
		}

		// Token: 0x0600037B RID: 891 RVA: 0x00010202 File Offset: 0x0000E402
		private bool MayDrag(PointerEventData eventData)
		{
			return this.IsActive() && this.IsInteractable() && eventData.button == PointerEventData.InputButton.Left;
		}

		// Token: 0x0600037C RID: 892 RVA: 0x00010220 File Offset: 0x0000E420
		public virtual void OnBeginDrag(PointerEventData eventData)
		{
			this.isPointerDownAndNotDragging = false;
			if (!this.MayDrag(eventData))
			{
				return;
			}
			if (this.m_ContainerRect == null)
			{
				return;
			}
			this.m_Offset = Vector2.zero;
			Vector2 vector;
			if (RectTransformUtility.RectangleContainsScreenPoint(this.m_HandleRect, eventData.pointerPressRaycast.screenPosition, eventData.enterEventCamera) && RectTransformUtility.ScreenPointToLocalPointInRectangle(this.m_HandleRect, eventData.pointerPressRaycast.screenPosition, eventData.pressEventCamera, out vector))
			{
				this.m_Offset = vector - this.m_HandleRect.rect.center;
			}
		}

		// Token: 0x0600037D RID: 893 RVA: 0x000102B5 File Offset: 0x0000E4B5
		public virtual void OnDrag(PointerEventData eventData)
		{
			if (!this.MayDrag(eventData))
			{
				return;
			}
			if (this.m_ContainerRect != null)
			{
				this.UpdateDrag(eventData);
			}
		}

		// Token: 0x0600037E RID: 894 RVA: 0x000102D6 File Offset: 0x0000E4D6
		public override void OnPointerDown(PointerEventData eventData)
		{
			if (!this.MayDrag(eventData))
			{
				return;
			}
			base.OnPointerDown(eventData);
			this.isPointerDownAndNotDragging = true;
			this.m_PointerDownRepeat = base.StartCoroutine(this.ClickRepeat(eventData.pointerPressRaycast.screenPosition, eventData.enterEventCamera));
		}

		// Token: 0x0600037F RID: 895 RVA: 0x00010313 File Offset: 0x0000E513
		protected IEnumerator ClickRepeat(PointerEventData eventData)
		{
			return this.ClickRepeat(eventData.pointerPressRaycast.screenPosition, eventData.enterEventCamera);
		}

		// Token: 0x06000380 RID: 896 RVA: 0x0001032C File Offset: 0x0000E52C
		protected IEnumerator ClickRepeat(Vector2 screenPosition, Camera camera)
		{
			while (this.isPointerDownAndNotDragging)
			{
				Vector2 vector;
				if (!RectTransformUtility.RectangleContainsScreenPoint(this.m_HandleRect, screenPosition, camera) && RectTransformUtility.ScreenPointToLocalPointInRectangle(this.m_HandleRect, screenPosition, camera, out vector))
				{
					float num = ((((this.axis == Scrollbar.Axis.Horizontal) ? vector.x : vector.y) < 0f) ? this.size : (-this.size));
					this.value += (this.reverseValue ? num : (-num));
					this.value = Mathf.Clamp01(this.value);
					this.value = Mathf.Round(this.value * 10000f) / 10000f;
				}
				yield return new WaitForEndOfFrame();
			}
			base.StopCoroutine(this.m_PointerDownRepeat);
			yield break;
		}

		// Token: 0x06000381 RID: 897 RVA: 0x00010349 File Offset: 0x0000E549
		public override void OnPointerUp(PointerEventData eventData)
		{
			base.OnPointerUp(eventData);
			this.isPointerDownAndNotDragging = false;
		}

		// Token: 0x06000382 RID: 898 RVA: 0x0001035C File Offset: 0x0000E55C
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
				if (this.axis == Scrollbar.Axis.Horizontal && this.FindSelectableOnLeft() == null)
				{
					this.Set(Mathf.Clamp01(this.reverseValue ? (this.value + this.stepSize) : (this.value - this.stepSize)), true);
					return;
				}
				base.OnMove(eventData);
				return;
			case MoveDirection.Up:
				if (this.axis == Scrollbar.Axis.Vertical && this.FindSelectableOnUp() == null)
				{
					this.Set(Mathf.Clamp01(this.reverseValue ? (this.value - this.stepSize) : (this.value + this.stepSize)), true);
					return;
				}
				base.OnMove(eventData);
				return;
			case MoveDirection.Right:
				if (this.axis == Scrollbar.Axis.Horizontal && this.FindSelectableOnRight() == null)
				{
					this.Set(Mathf.Clamp01(this.reverseValue ? (this.value - this.stepSize) : (this.value + this.stepSize)), true);
					return;
				}
				base.OnMove(eventData);
				return;
			case MoveDirection.Down:
				if (this.axis == Scrollbar.Axis.Vertical && this.FindSelectableOnDown() == null)
				{
					this.Set(Mathf.Clamp01(this.reverseValue ? (this.value + this.stepSize) : (this.value - this.stepSize)), true);
					return;
				}
				base.OnMove(eventData);
				return;
			default:
				return;
			}
		}

		// Token: 0x06000383 RID: 899 RVA: 0x000104DC File Offset: 0x0000E6DC
		public override Selectable FindSelectableOnLeft()
		{
			if (base.navigation.mode == Navigation.Mode.Automatic && this.axis == Scrollbar.Axis.Horizontal)
			{
				return null;
			}
			return base.FindSelectableOnLeft();
		}

		// Token: 0x06000384 RID: 900 RVA: 0x0001050C File Offset: 0x0000E70C
		public override Selectable FindSelectableOnRight()
		{
			if (base.navigation.mode == Navigation.Mode.Automatic && this.axis == Scrollbar.Axis.Horizontal)
			{
				return null;
			}
			return base.FindSelectableOnRight();
		}

		// Token: 0x06000385 RID: 901 RVA: 0x0001053C File Offset: 0x0000E73C
		public override Selectable FindSelectableOnUp()
		{
			if (base.navigation.mode == Navigation.Mode.Automatic && this.axis == Scrollbar.Axis.Vertical)
			{
				return null;
			}
			return base.FindSelectableOnUp();
		}

		// Token: 0x06000386 RID: 902 RVA: 0x0001056C File Offset: 0x0000E76C
		public override Selectable FindSelectableOnDown()
		{
			if (base.navigation.mode == Navigation.Mode.Automatic && this.axis == Scrollbar.Axis.Vertical)
			{
				return null;
			}
			return base.FindSelectableOnDown();
		}

		// Token: 0x06000387 RID: 903 RVA: 0x0001059B File Offset: 0x0000E79B
		public virtual void OnInitializePotentialDrag(PointerEventData eventData)
		{
			eventData.useDragThreshold = false;
		}

		// Token: 0x06000388 RID: 904 RVA: 0x000105A4 File Offset: 0x0000E7A4
		public void SetDirection(Scrollbar.Direction direction, bool includeRectLayouts)
		{
			Scrollbar.Axis axis = this.axis;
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

		// Token: 0x06000389 RID: 905 RVA: 0x00004D10 File Offset: 0x00002F10
		Transform ICanvasElement.get_transform()
		{
			return base.transform;
		}

		// Token: 0x04000192 RID: 402
		[SerializeField]
		private RectTransform m_HandleRect;

		// Token: 0x04000193 RID: 403
		[SerializeField]
		private Scrollbar.Direction m_Direction;

		// Token: 0x04000194 RID: 404
		[Range(0f, 1f)]
		[SerializeField]
		private float m_Value;

		// Token: 0x04000195 RID: 405
		[Range(0f, 1f)]
		[SerializeField]
		private float m_Size = 0.2f;

		// Token: 0x04000196 RID: 406
		[Range(0f, 11f)]
		[SerializeField]
		private int m_NumberOfSteps;

		// Token: 0x04000197 RID: 407
		[SerializeField]
		[Space(6f)]
		private Scrollbar.ScrollEvent m_OnValueChanged = new Scrollbar.ScrollEvent();

		// Token: 0x04000198 RID: 408
		private RectTransform m_ContainerRect;

		// Token: 0x04000199 RID: 409
		private Vector2 m_Offset = Vector2.zero;

		// Token: 0x0400019A RID: 410
		private DrivenRectTransformTracker m_Tracker;

		// Token: 0x0400019B RID: 411
		private Coroutine m_PointerDownRepeat;

		// Token: 0x0400019C RID: 412
		private bool isPointerDownAndNotDragging;

		// Token: 0x0400019D RID: 413
		private bool m_DelayedUpdateVisuals;

		// Token: 0x02000054 RID: 84
		public enum Direction
		{
			// Token: 0x0400019F RID: 415
			LeftToRight,
			// Token: 0x040001A0 RID: 416
			RightToLeft,
			// Token: 0x040001A1 RID: 417
			BottomToTop,
			// Token: 0x040001A2 RID: 418
			TopToBottom
		}

		// Token: 0x02000055 RID: 85
		[Serializable]
		public class ScrollEvent : UnityEvent<float>
		{
		}

		// Token: 0x02000056 RID: 86
		private enum Axis
		{
			// Token: 0x040001A4 RID: 420
			Horizontal,
			// Token: 0x040001A5 RID: 421
			Vertical
		}
	}
}
