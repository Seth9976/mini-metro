using System;
using System.Collections.Generic;
using System.Globalization;

namespace UnityEngine.UIElements
{
	// Token: 0x02000054 RID: 84
	public abstract class BaseSlider<TValueType> : BaseField<TValueType>, IValueField<TValueType> where TValueType : IComparable<TValueType>
	{
		// Token: 0x17000095 RID: 149
		// (get) Token: 0x060002FE RID: 766 RVA: 0x0000E13E File Offset: 0x0000C33E
		// (set) Token: 0x060002FF RID: 767 RVA: 0x0000E146 File Offset: 0x0000C346
		internal VisualElement dragContainer { get; private set; }

		// Token: 0x17000096 RID: 150
		// (get) Token: 0x06000300 RID: 768 RVA: 0x0000E14F File Offset: 0x0000C34F
		// (set) Token: 0x06000301 RID: 769 RVA: 0x0000E157 File Offset: 0x0000C357
		internal VisualElement dragElement { get; private set; }

		// Token: 0x17000097 RID: 151
		// (get) Token: 0x06000302 RID: 770 RVA: 0x0000E160 File Offset: 0x0000C360
		// (set) Token: 0x06000303 RID: 771 RVA: 0x0000E168 File Offset: 0x0000C368
		internal VisualElement trackElement { get; private set; }

		// Token: 0x17000098 RID: 152
		// (get) Token: 0x06000304 RID: 772 RVA: 0x0000E171 File Offset: 0x0000C371
		// (set) Token: 0x06000305 RID: 773 RVA: 0x0000E179 File Offset: 0x0000C379
		internal VisualElement dragBorderElement { get; private set; }

		// Token: 0x17000099 RID: 153
		// (get) Token: 0x06000306 RID: 774 RVA: 0x0000E182 File Offset: 0x0000C382
		// (set) Token: 0x06000307 RID: 775 RVA: 0x0000E18A File Offset: 0x0000C38A
		internal TextField inputTextField { get; private set; }

		// Token: 0x1700009A RID: 154
		// (get) Token: 0x06000308 RID: 776 RVA: 0x0000E194 File Offset: 0x0000C394
		private protected override bool canSwitchToMixedValue
		{
			get
			{
				bool flag = this.inputTextField == null;
				return flag || !this.inputTextField.textInputBase.textElement.hasFocus || (this.inputTextField.textInputBase.textElement.hasFocus && this.focusController != null && this.focusController.IsPendingFocus(this));
			}
		}

		// Token: 0x1700009B RID: 155
		// (get) Token: 0x06000309 RID: 777 RVA: 0x0000E200 File Offset: 0x0000C400
		// (set) Token: 0x0600030A RID: 778 RVA: 0x0000E218 File Offset: 0x0000C418
		public TValueType lowValue
		{
			get
			{
				return this.m_LowValue;
			}
			set
			{
				bool flag = !EqualityComparer<TValueType>.Default.Equals(this.m_LowValue, value);
				if (flag)
				{
					this.m_LowValue = value;
					this.ClampValue();
					this.UpdateDragElementPosition();
					base.SaveViewData();
				}
			}
		}

		// Token: 0x1700009C RID: 156
		// (get) Token: 0x0600030B RID: 779 RVA: 0x0000E25C File Offset: 0x0000C45C
		// (set) Token: 0x0600030C RID: 780 RVA: 0x0000E274 File Offset: 0x0000C474
		public TValueType highValue
		{
			get
			{
				return this.m_HighValue;
			}
			set
			{
				bool flag = !EqualityComparer<TValueType>.Default.Equals(this.m_HighValue, value);
				if (flag)
				{
					this.m_HighValue = value;
					this.ClampValue();
					this.UpdateDragElementPosition();
					base.SaveViewData();
				}
			}
		}

		// Token: 0x0600030D RID: 781 RVA: 0x0000E2B8 File Offset: 0x0000C4B8
		internal void SetHighValueWithoutNotify(TValueType newHighValue)
		{
			this.m_HighValue = newHighValue;
			TValueType tvalueType = (this.clamped ? this.GetClampedValue(this.value) : this.value);
			this.SetValueWithoutNotify(tvalueType);
			this.UpdateDragElementPosition();
			base.SaveViewData();
		}

		// Token: 0x1700009D RID: 157
		// (get) Token: 0x0600030E RID: 782 RVA: 0x0000E300 File Offset: 0x0000C500
		// (set) Token: 0x0600030F RID: 783 RVA: 0x0000E318 File Offset: 0x0000C518
		public virtual float pageSize
		{
			get
			{
				return this.m_PageSize;
			}
			set
			{
				this.m_PageSize = value;
			}
		}

		// Token: 0x1700009E RID: 158
		// (get) Token: 0x06000310 RID: 784 RVA: 0x0000E324 File Offset: 0x0000C524
		// (set) Token: 0x06000311 RID: 785 RVA: 0x0000E33C File Offset: 0x0000C53C
		public virtual bool showInputField
		{
			get
			{
				return this.m_ShowInputField;
			}
			set
			{
				bool flag = this.m_ShowInputField != value;
				if (flag)
				{
					this.m_ShowInputField = value;
					this.UpdateTextFieldVisibility();
				}
			}
		}

		// Token: 0x1700009F RID: 159
		// (get) Token: 0x06000312 RID: 786 RVA: 0x0000E36A File Offset: 0x0000C56A
		// (set) Token: 0x06000313 RID: 787 RVA: 0x0000E372 File Offset: 0x0000C572
		internal bool clamped { get; set; } = true;

		// Token: 0x170000A0 RID: 160
		// (get) Token: 0x06000314 RID: 788 RVA: 0x0000E37B File Offset: 0x0000C57B
		// (set) Token: 0x06000315 RID: 789 RVA: 0x0000E383 File Offset: 0x0000C583
		internal ClampedDragger<TValueType> clampedDragger { get; private set; }

		// Token: 0x06000316 RID: 790 RVA: 0x0000E38C File Offset: 0x0000C58C
		private TValueType Clamp(TValueType value, TValueType lowBound, TValueType highBound)
		{
			TValueType tvalueType = value;
			bool flag = lowBound.CompareTo(value) > 0;
			if (flag)
			{
				tvalueType = lowBound;
			}
			else
			{
				bool flag2 = highBound.CompareTo(value) < 0;
				if (flag2)
				{
					tvalueType = highBound;
				}
			}
			return tvalueType;
		}

		// Token: 0x06000317 RID: 791 RVA: 0x0000E3D8 File Offset: 0x0000C5D8
		private TValueType GetClampedValue(TValueType newValue)
		{
			TValueType tvalueType = this.lowValue;
			TValueType tvalueType2 = this.highValue;
			bool flag = tvalueType.CompareTo(tvalueType2) > 0;
			if (flag)
			{
				TValueType tvalueType3 = tvalueType;
				tvalueType = tvalueType2;
				tvalueType2 = tvalueType3;
			}
			return this.Clamp(newValue, tvalueType, tvalueType2);
		}

		// Token: 0x170000A1 RID: 161
		// (get) Token: 0x06000318 RID: 792 RVA: 0x0000E420 File Offset: 0x0000C620
		// (set) Token: 0x06000319 RID: 793 RVA: 0x0000E438 File Offset: 0x0000C638
		public override TValueType value
		{
			get
			{
				return base.value;
			}
			set
			{
				TValueType tvalueType = (this.clamped ? this.GetClampedValue(value) : value);
				base.value = tvalueType;
			}
		}

		// Token: 0x0600031A RID: 794 RVA: 0x00002F4A File Offset: 0x0000114A
		public virtual void ApplyInputDeviceDelta(Vector3 delta, DeltaSpeed speed, TValueType startValue)
		{
		}

		// Token: 0x0600031B RID: 795 RVA: 0x00002F4A File Offset: 0x0000114A
		void IValueField<TValueType>.StartDragging()
		{
		}

		// Token: 0x0600031C RID: 796 RVA: 0x00002F4A File Offset: 0x0000114A
		void IValueField<TValueType>.StopDragging()
		{
		}

		// Token: 0x0600031D RID: 797 RVA: 0x0000E464 File Offset: 0x0000C664
		public override void SetValueWithoutNotify(TValueType newValue)
		{
			TValueType tvalueType = (this.clamped ? this.GetClampedValue(newValue) : newValue);
			base.SetValueWithoutNotify(tvalueType);
			this.UpdateDragElementPosition();
			this.UpdateTextFieldValue();
		}

		// Token: 0x170000A2 RID: 162
		// (get) Token: 0x0600031E RID: 798 RVA: 0x0000E49C File Offset: 0x0000C69C
		// (set) Token: 0x0600031F RID: 799 RVA: 0x0000E4B4 File Offset: 0x0000C6B4
		public SliderDirection direction
		{
			get
			{
				return this.m_Direction;
			}
			set
			{
				this.m_Direction = value;
				bool flag = this.m_Direction == SliderDirection.Horizontal;
				if (flag)
				{
					base.RemoveFromClassList(BaseSlider<TValueType>.verticalVariantUssClassName);
					base.AddToClassList(BaseSlider<TValueType>.horizontalVariantUssClassName);
				}
				else
				{
					base.RemoveFromClassList(BaseSlider<TValueType>.horizontalVariantUssClassName);
					base.AddToClassList(BaseSlider<TValueType>.verticalVariantUssClassName);
				}
			}
		}

		// Token: 0x170000A3 RID: 163
		// (get) Token: 0x06000320 RID: 800 RVA: 0x0000E50C File Offset: 0x0000C70C
		// (set) Token: 0x06000321 RID: 801 RVA: 0x0000E524 File Offset: 0x0000C724
		public bool inverted
		{
			get
			{
				return this.m_Inverted;
			}
			set
			{
				bool flag = this.m_Inverted != value;
				if (flag)
				{
					this.m_Inverted = value;
					this.UpdateDragElementPosition();
				}
			}
		}

		// Token: 0x06000322 RID: 802 RVA: 0x0000E554 File Offset: 0x0000C754
		internal BaseSlider(string label, TValueType start, TValueType end, SliderDirection direction = SliderDirection.Horizontal, float pageSize = 0f)
			: base(label, null)
		{
			base.AddToClassList(BaseSlider<TValueType>.ussClassName);
			base.labelElement.AddToClassList(BaseSlider<TValueType>.labelUssClassName);
			base.visualInput.AddToClassList(BaseSlider<TValueType>.inputUssClassName);
			this.direction = direction;
			this.pageSize = pageSize;
			this.lowValue = start;
			this.highValue = end;
			base.pickingMode = PickingMode.Ignore;
			this.dragContainer = new VisualElement
			{
				name = "unity-drag-container"
			};
			this.dragContainer.AddToClassList(BaseSlider<TValueType>.dragContainerUssClassName);
			this.dragContainer.RegisterCallback<GeometryChangedEvent>(new EventCallback<GeometryChangedEvent>(this.UpdateDragElementPosition), TrickleDown.NoTrickleDown);
			base.visualInput.Add(this.dragContainer);
			this.trackElement = new VisualElement
			{
				name = "unity-tracker",
				usageHints = UsageHints.DynamicColor
			};
			this.trackElement.AddToClassList(BaseSlider<TValueType>.trackerUssClassName);
			this.dragContainer.Add(this.trackElement);
			this.dragBorderElement = new VisualElement
			{
				name = "unity-dragger-border"
			};
			this.dragBorderElement.AddToClassList(BaseSlider<TValueType>.draggerBorderUssClassName);
			this.dragContainer.Add(this.dragBorderElement);
			this.dragElement = new VisualElement
			{
				name = "unity-dragger",
				usageHints = UsageHints.DynamicTransform
			};
			this.dragElement.RegisterCallback<GeometryChangedEvent>(new EventCallback<GeometryChangedEvent>(this.UpdateDragElementPosition), TrickleDown.NoTrickleDown);
			this.dragElement.AddToClassList(BaseSlider<TValueType>.draggerUssClassName);
			this.dragContainer.Add(this.dragElement);
			this.clampedDragger = new ClampedDragger<TValueType>(this, new Action(this.SetSliderValueFromClick), new Action(this.SetSliderValueFromDrag));
			this.dragContainer.pickingMode = PickingMode.Position;
			this.dragContainer.AddManipulator(this.clampedDragger);
			base.RegisterCallback<KeyDownEvent>(new EventCallback<KeyDownEvent>(this.OnKeyDown), TrickleDown.NoTrickleDown);
			base.RegisterCallback<NavigationMoveEvent>(new EventCallback<NavigationMoveEvent>(this.OnNavigationMove), TrickleDown.NoTrickleDown);
			this.UpdateTextFieldVisibility();
			FieldMouseDragger<TValueType> fieldMouseDragger = new FieldMouseDragger<TValueType>(this);
			fieldMouseDragger.SetDragZone(base.labelElement);
			base.labelElement.AddToClassList(BaseField<TValueType>.labelDraggerVariantUssClassName);
		}

		// Token: 0x06000323 RID: 803 RVA: 0x0000E7AC File Offset: 0x0000C9AC
		protected static float GetClosestPowerOfTen(float positiveNumber)
		{
			bool flag = positiveNumber <= 0f;
			float num;
			if (flag)
			{
				num = 1f;
			}
			else
			{
				num = Mathf.Pow(10f, (float)Mathf.RoundToInt(Mathf.Log10(positiveNumber)));
			}
			return num;
		}

		// Token: 0x06000324 RID: 804 RVA: 0x0000E7EC File Offset: 0x0000C9EC
		protected static float RoundToMultipleOf(float value, float roundingValue)
		{
			bool flag = roundingValue == 0f;
			float num;
			if (flag)
			{
				num = value;
			}
			else
			{
				num = Mathf.Round(value / roundingValue) * roundingValue;
			}
			return num;
		}

		// Token: 0x06000325 RID: 805 RVA: 0x0000E818 File Offset: 0x0000CA18
		private void ClampValue()
		{
			this.value = base.rawValue;
		}

		// Token: 0x06000326 RID: 806
		internal abstract TValueType SliderLerpUnclamped(TValueType a, TValueType b, float interpolant);

		// Token: 0x06000327 RID: 807
		internal abstract float SliderNormalizeValue(TValueType currentValue, TValueType lowerValue, TValueType higherValue);

		// Token: 0x06000328 RID: 808
		internal abstract TValueType ParseStringToValue(string previousValue, string newValue);

		// Token: 0x06000329 RID: 809
		internal abstract void ComputeValueFromKey(BaseSlider<TValueType>.SliderKey sliderKey, bool isShift);

		// Token: 0x0600032A RID: 810 RVA: 0x0000E828 File Offset: 0x0000CA28
		private TValueType SliderLerpDirectionalUnclamped(TValueType a, TValueType b, float positionInterpolant)
		{
			float num = ((this.direction == SliderDirection.Vertical) ? (1f - positionInterpolant) : positionInterpolant);
			bool inverted = this.inverted;
			TValueType tvalueType;
			if (inverted)
			{
				tvalueType = this.SliderLerpUnclamped(b, a, num);
			}
			else
			{
				tvalueType = this.SliderLerpUnclamped(a, b, num);
			}
			return tvalueType;
		}

		// Token: 0x0600032B RID: 811 RVA: 0x0000E870 File Offset: 0x0000CA70
		private void SetSliderValueFromDrag()
		{
			bool flag = this.clampedDragger.dragDirection != ClampedDragger<TValueType>.DragDirection.Free;
			if (!flag)
			{
				Vector2 delta = this.clampedDragger.delta;
				bool flag2 = this.direction == SliderDirection.Horizontal;
				if (flag2)
				{
					this.ComputeValueAndDirectionFromDrag(this.dragContainer.resolvedStyle.width, this.dragElement.resolvedStyle.width, this.m_DragElementStartPos.x + delta.x);
				}
				else
				{
					this.ComputeValueAndDirectionFromDrag(this.dragContainer.resolvedStyle.height, this.dragElement.resolvedStyle.height, this.m_DragElementStartPos.y + delta.y);
				}
			}
		}

		// Token: 0x0600032C RID: 812 RVA: 0x0000E928 File Offset: 0x0000CB28
		private void ComputeValueAndDirectionFromDrag(float sliderLength, float dragElementLength, float dragElementPos)
		{
			float num = sliderLength - dragElementLength;
			bool flag = Mathf.Abs(num) < 1E-30f;
			if (!flag)
			{
				bool clamped = this.clamped;
				float num2;
				if (clamped)
				{
					num2 = Mathf.Max(0f, Mathf.Min(dragElementPos, num)) / num;
				}
				else
				{
					num2 = dragElementPos / num;
				}
				this.value = this.SliderLerpDirectionalUnclamped(this.lowValue, this.highValue, num2);
			}
		}

		// Token: 0x0600032D RID: 813 RVA: 0x0000E98C File Offset: 0x0000CB8C
		private void SetSliderValueFromClick()
		{
			bool flag = this.clampedDragger.dragDirection == ClampedDragger<TValueType>.DragDirection.Free;
			if (!flag)
			{
				bool flag2 = this.clampedDragger.dragDirection == ClampedDragger<TValueType>.DragDirection.None;
				if (flag2)
				{
					bool flag3 = Mathf.Approximately(this.pageSize, 0f);
					if (flag3)
					{
						bool flag4 = this.direction == SliderDirection.Horizontal;
						float num;
						float num2;
						float num5;
						float num6;
						float num7;
						if (flag4)
						{
							num = this.dragContainer.resolvedStyle.width;
							num2 = this.dragElement.resolvedStyle.width;
							float num3 = num - num2;
							float num4 = this.clampedDragger.startMousePosition.x - num2 / 2f;
							num5 = Mathf.Max(0f, Mathf.Min(num4, num3));
							num6 = this.dragElement.transform.position.y;
							num7 = num5;
						}
						else
						{
							num = this.dragContainer.resolvedStyle.height;
							num2 = this.dragElement.resolvedStyle.height;
							float num8 = num - num2;
							float num9 = this.clampedDragger.startMousePosition.y - num2 / 2f;
							num5 = this.dragElement.transform.position.x;
							num6 = Mathf.Max(0f, Mathf.Min(num9, num8));
							num7 = num6;
						}
						Vector3 vector = new Vector3(num5, num6, 0f);
						this.dragElement.transform.position = vector;
						this.dragBorderElement.transform.position = vector;
						this.m_DragElementStartPos = new Rect(num5, num6, this.dragElement.resolvedStyle.width, this.dragElement.resolvedStyle.height);
						this.clampedDragger.dragDirection = ClampedDragger<TValueType>.DragDirection.Free;
						this.ComputeValueAndDirectionFromDrag(num, num2, num7);
						return;
					}
					this.m_DragElementStartPos = new Rect(this.dragElement.transform.position.x, this.dragElement.transform.position.y, this.dragElement.resolvedStyle.width, this.dragElement.resolvedStyle.height);
				}
				bool flag5 = this.direction == SliderDirection.Horizontal;
				if (flag5)
				{
					this.ComputeValueAndDirectionFromClick(this.dragContainer.resolvedStyle.width, this.dragElement.resolvedStyle.width, this.dragElement.transform.position.x, this.clampedDragger.lastMousePosition.x);
				}
				else
				{
					this.ComputeValueAndDirectionFromClick(this.dragContainer.resolvedStyle.height, this.dragElement.resolvedStyle.height, this.dragElement.transform.position.y, this.clampedDragger.lastMousePosition.y);
				}
			}
		}

		// Token: 0x0600032E RID: 814 RVA: 0x0000EC60 File Offset: 0x0000CE60
		private void OnKeyDown(KeyDownEvent evt)
		{
			BaseSlider<TValueType>.SliderKey sliderKey = BaseSlider<TValueType>.SliderKey.None;
			bool flag = this.direction == SliderDirection.Horizontal;
			bool flag2 = (flag && evt.keyCode == KeyCode.Home) || (!flag && evt.keyCode == KeyCode.End);
			if (flag2)
			{
				sliderKey = (this.inverted ? BaseSlider<TValueType>.SliderKey.Highest : BaseSlider<TValueType>.SliderKey.Lowest);
			}
			else
			{
				bool flag3 = (flag && evt.keyCode == KeyCode.End) || (!flag && evt.keyCode == KeyCode.Home);
				if (flag3)
				{
					sliderKey = (this.inverted ? BaseSlider<TValueType>.SliderKey.Lowest : BaseSlider<TValueType>.SliderKey.Highest);
				}
				else
				{
					bool flag4 = (flag && evt.keyCode == KeyCode.PageUp) || (!flag && evt.keyCode == KeyCode.PageDown);
					if (flag4)
					{
						sliderKey = (this.inverted ? BaseSlider<TValueType>.SliderKey.HigherPage : BaseSlider<TValueType>.SliderKey.LowerPage);
					}
					else
					{
						bool flag5 = (flag && evt.keyCode == KeyCode.PageDown) || (!flag && evt.keyCode == KeyCode.PageUp);
						if (flag5)
						{
							sliderKey = (this.inverted ? BaseSlider<TValueType>.SliderKey.LowerPage : BaseSlider<TValueType>.SliderKey.HigherPage);
						}
					}
				}
			}
			bool flag6 = sliderKey == BaseSlider<TValueType>.SliderKey.None;
			if (!flag6)
			{
				this.ComputeValueFromKey(sliderKey, evt.shiftKey);
				evt.StopPropagation();
			}
		}

		// Token: 0x0600032F RID: 815 RVA: 0x0000ED84 File Offset: 0x0000CF84
		private void OnNavigationMove(NavigationMoveEvent evt)
		{
			BaseSlider<TValueType>.SliderKey sliderKey = BaseSlider<TValueType>.SliderKey.None;
			bool flag = this.direction == SliderDirection.Horizontal;
			bool flag2 = evt.direction == (flag ? NavigationMoveEvent.Direction.Left : NavigationMoveEvent.Direction.Down);
			if (flag2)
			{
				sliderKey = (this.inverted ? BaseSlider<TValueType>.SliderKey.Higher : BaseSlider<TValueType>.SliderKey.Lower);
			}
			else
			{
				bool flag3 = evt.direction == (flag ? NavigationMoveEvent.Direction.Right : NavigationMoveEvent.Direction.Up);
				if (flag3)
				{
					sliderKey = (this.inverted ? BaseSlider<TValueType>.SliderKey.Lower : BaseSlider<TValueType>.SliderKey.Higher);
				}
			}
			bool flag4 = sliderKey == BaseSlider<TValueType>.SliderKey.None;
			if (!flag4)
			{
				this.ComputeValueFromKey(sliderKey, evt.shiftKey);
				evt.StopPropagation();
				evt.PreventDefault();
			}
		}

		// Token: 0x06000330 RID: 816 RVA: 0x0000EE08 File Offset: 0x0000D008
		internal virtual void ComputeValueAndDirectionFromClick(float sliderLength, float dragElementLength, float dragElementPos, float dragElementLastPos)
		{
			float num = sliderLength - dragElementLength;
			bool flag = Mathf.Abs(num) < 1E-30f;
			if (!flag)
			{
				bool flag2 = dragElementLastPos < dragElementPos;
				bool flag3 = dragElementLastPos > dragElementPos + dragElementLength;
				bool flag4 = (this.inverted ? flag3 : flag2);
				bool flag5 = (this.inverted ? flag2 : flag3);
				this.m_AdjustedPageSizeFromClick = (this.inverted ? (this.m_AdjustedPageSizeFromClick - this.pageSize) : (this.m_AdjustedPageSizeFromClick + this.pageSize));
				bool flag6 = flag4 && this.clampedDragger.dragDirection != ClampedDragger<TValueType>.DragDirection.LowToHigh;
				if (flag6)
				{
					this.clampedDragger.dragDirection = ClampedDragger<TValueType>.DragDirection.HighToLow;
					float num2 = Mathf.Max(0f, Mathf.Min(dragElementPos - this.m_AdjustedPageSizeFromClick, num)) / num;
					this.value = this.SliderLerpDirectionalUnclamped(this.lowValue, this.highValue, num2);
				}
				else
				{
					bool flag7 = flag5 && this.clampedDragger.dragDirection != ClampedDragger<TValueType>.DragDirection.HighToLow;
					if (flag7)
					{
						this.clampedDragger.dragDirection = ClampedDragger<TValueType>.DragDirection.LowToHigh;
						float num3 = Mathf.Max(0f, Mathf.Min(dragElementPos + this.m_AdjustedPageSizeFromClick, num)) / num;
						this.value = this.SliderLerpDirectionalUnclamped(this.lowValue, this.highValue, num3);
					}
				}
			}
		}

		// Token: 0x06000331 RID: 817 RVA: 0x0000EF50 File Offset: 0x0000D150
		public void AdjustDragElement(float factor)
		{
			bool flag = factor < 1f;
			this.dragElement.visible = flag;
			bool flag2 = flag;
			if (flag2)
			{
				IStyle style = this.dragElement.style;
				this.dragElement.style.visibility = StyleKeyword.Null;
				bool flag3 = this.direction == SliderDirection.Horizontal;
				if (flag3)
				{
					float num = ((base.resolvedStyle.minWidth == StyleKeyword.Auto) ? 0f : base.resolvedStyle.minWidth.value);
					style.width = Mathf.Round(Mathf.Max(this.dragContainer.layout.width * factor, num));
				}
				else
				{
					float num2 = ((base.resolvedStyle.minHeight == StyleKeyword.Auto) ? 0f : base.resolvedStyle.minHeight.value);
					style.height = Mathf.Round(Mathf.Max(this.dragContainer.layout.height * factor, num2));
				}
			}
			this.dragBorderElement.visible = this.dragElement.visible;
		}

		// Token: 0x06000332 RID: 818 RVA: 0x0000F094 File Offset: 0x0000D294
		private void UpdateDragElementPosition(GeometryChangedEvent evt)
		{
			bool flag = evt.oldRect.size == evt.newRect.size;
			if (!flag)
			{
				this.UpdateDragElementPosition();
			}
		}

		// Token: 0x06000333 RID: 819 RVA: 0x0000F0D1 File Offset: 0x0000D2D1
		internal override void OnViewDataReady()
		{
			base.OnViewDataReady();
			this.UpdateDragElementPosition();
		}

		// Token: 0x06000334 RID: 820 RVA: 0x0000F0E4 File Offset: 0x0000D2E4
		private bool SameValues(float a, float b, float epsilon)
		{
			return Mathf.Abs(b - a) < epsilon;
		}

		// Token: 0x06000335 RID: 821 RVA: 0x0000F104 File Offset: 0x0000D304
		private void UpdateDragElementPosition()
		{
			bool flag = base.panel == null;
			if (!flag)
			{
				float num = this.SliderNormalizeValue(this.value, this.lowValue, this.highValue);
				float num2 = (this.inverted ? (1f - num) : num);
				float num3 = base.scaledPixelsPerPoint * 0.5f;
				bool flag2 = this.direction == SliderDirection.Horizontal;
				if (flag2)
				{
					float width = this.dragElement.resolvedStyle.width;
					float num4 = -this.dragElement.resolvedStyle.marginLeft - this.dragElement.resolvedStyle.marginRight;
					float num5 = this.dragContainer.layout.width - width + num4;
					float num6 = num2 * num5;
					bool flag3 = float.IsNaN(num6);
					if (!flag3)
					{
						float x = this.dragElement.transform.position.x;
						bool flag4 = !this.SameValues(x, num6, num3);
						if (flag4)
						{
							Vector3 vector = new Vector3(num6, 0f, 0f);
							this.dragElement.transform.position = vector;
							this.dragBorderElement.transform.position = vector;
							this.m_AdjustedPageSizeFromClick = 0f;
						}
					}
				}
				else
				{
					float height = this.dragElement.resolvedStyle.height;
					float num7 = this.dragContainer.resolvedStyle.height - height;
					float num8 = (1f - num2) * num7;
					bool flag5 = float.IsNaN(num8);
					if (!flag5)
					{
						float y = this.dragElement.transform.position.y;
						bool flag6 = !this.SameValues(y, num8, num3);
						if (flag6)
						{
							Vector3 vector2 = new Vector3(0f, num8, 0f);
							this.dragElement.transform.position = vector2;
							this.dragBorderElement.transform.position = vector2;
							this.m_AdjustedPageSizeFromClick = 0f;
						}
					}
				}
			}
		}

		// Token: 0x06000336 RID: 822 RVA: 0x0000F308 File Offset: 0x0000D508
		[EventInterest(new Type[] { typeof(GeometryChangedEvent) })]
		protected override void ExecuteDefaultAction(EventBase evt)
		{
			base.ExecuteDefaultAction(evt);
			bool flag = evt == null;
			if (!flag)
			{
				bool flag2 = evt.eventTypeId == EventBase<GeometryChangedEvent>.TypeId();
				if (flag2)
				{
					this.UpdateDragElementPosition((GeometryChangedEvent)evt);
				}
			}
		}

		// Token: 0x06000337 RID: 823 RVA: 0x0000F34C File Offset: 0x0000D54C
		private void UpdateTextFieldVisibility()
		{
			bool showInputField = this.showInputField;
			if (showInputField)
			{
				bool flag = this.inputTextField == null;
				if (flag)
				{
					this.inputTextField = new TextField
					{
						name = "unity-text-field"
					};
					this.inputTextField.AddToClassList(BaseSlider<TValueType>.textFieldClassName);
					this.inputTextField.RegisterCallback<NavigationMoveEvent>(new EventCallback<NavigationMoveEvent>(this.OnInputNavigationMoveEvent), TrickleDown.TrickleDown);
					this.inputTextField.RegisterValueChangedCallback(new EventCallback<ChangeEvent<string>>(this.OnTextFieldValueChange));
					this.inputTextField.RegisterCallback<FocusInEvent>(new EventCallback<FocusInEvent>(this.OnTextFieldFocusIn), TrickleDown.NoTrickleDown);
					this.inputTextField.RegisterCallback<FocusOutEvent>(new EventCallback<FocusOutEvent>(this.OnTextFieldFocusOut), TrickleDown.NoTrickleDown);
					base.visualInput.Add(this.inputTextField);
					this.UpdateTextFieldValue();
				}
			}
			else
			{
				bool flag2 = this.inputTextField != null && this.inputTextField.panel != null;
				if (flag2)
				{
					bool flag3 = this.inputTextField.panel != null;
					if (flag3)
					{
						this.inputTextField.RemoveFromHierarchy();
					}
					this.inputTextField.UnregisterCallback<NavigationMoveEvent>(new EventCallback<NavigationMoveEvent>(this.OnInputNavigationMoveEvent), TrickleDown.NoTrickleDown);
					this.inputTextField.UnregisterValueChangedCallback(new EventCallback<ChangeEvent<string>>(this.OnTextFieldValueChange));
					this.inputTextField.UnregisterCallback<FocusInEvent>(new EventCallback<FocusInEvent>(this.OnTextFieldFocusIn), TrickleDown.NoTrickleDown);
					this.inputTextField.UnregisterCallback<FocusOutEvent>(new EventCallback<FocusOutEvent>(this.OnTextFieldFocusOut), TrickleDown.NoTrickleDown);
					this.inputTextField = null;
				}
			}
		}

		// Token: 0x06000338 RID: 824 RVA: 0x0000F4D0 File Offset: 0x0000D6D0
		private void UpdateTextFieldValue()
		{
			bool flag = this.inputTextField == null || this.m_IsEditingTextField;
			if (!flag)
			{
				this.inputTextField.SetValueWithoutNotify(string.Format(CultureInfo.InvariantCulture, "{0:g7}", this.value));
			}
		}

		// Token: 0x06000339 RID: 825 RVA: 0x0000F51B File Offset: 0x0000D71B
		private void OnTextFieldFocusIn(FocusInEvent evt)
		{
			this.m_IsEditingTextField = true;
		}

		// Token: 0x0600033A RID: 826 RVA: 0x0000F525 File Offset: 0x0000D725
		private void OnTextFieldFocusOut(FocusOutEvent evt)
		{
			this.m_IsEditingTextField = false;
			this.UpdateTextFieldValue();
		}

		// Token: 0x0600033B RID: 827 RVA: 0x0000F536 File Offset: 0x0000D736
		private void OnInputNavigationMoveEvent(NavigationMoveEvent evt)
		{
			evt.StopPropagation();
		}

		// Token: 0x0600033C RID: 828 RVA: 0x0000F540 File Offset: 0x0000D740
		private void OnTextFieldValueChange(ChangeEvent<string> evt)
		{
			TValueType clampedValue = this.GetClampedValue(this.ParseStringToValue(evt.previousValue, evt.newValue));
			bool flag = !EqualityComparer<TValueType>.Default.Equals(clampedValue, this.value);
			if (flag)
			{
				this.value = clampedValue;
				evt.StopPropagation();
				bool flag2 = base.elementPanel != null;
				if (flag2)
				{
					this.OnViewDataReady();
				}
			}
		}

		// Token: 0x0600033D RID: 829 RVA: 0x0000F5A4 File Offset: 0x0000D7A4
		protected override void UpdateMixedValueContent()
		{
			bool showMixedValue = base.showMixedValue;
			if (showMixedValue)
			{
				VisualElement dragElement = this.dragElement;
				if (dragElement != null)
				{
					dragElement.RemoveFromHierarchy();
				}
				bool flag = this.inputTextField != null;
				if (flag)
				{
					this.inputTextField.showMixedValue = true;
				}
			}
			else
			{
				this.dragContainer.Add(this.dragElement);
				bool flag2 = this.inputTextField != null;
				if (flag2)
				{
					this.inputTextField.showMixedValue = false;
				}
			}
		}

		// Token: 0x0600033E RID: 830 RVA: 0x0000F620 File Offset: 0x0000D820
		internal override void RegisterEditingCallbacks()
		{
			base.labelElement.RegisterCallback<PointerDownEvent>(new EventCallback<PointerDownEvent>(base.StartEditing), TrickleDown.TrickleDown);
			this.dragContainer.RegisterCallback<PointerDownEvent>(new EventCallback<PointerDownEvent>(base.StartEditing), TrickleDown.TrickleDown);
			this.dragContainer.RegisterCallback<PointerUpEvent>(new EventCallback<PointerUpEvent>(base.EndEditing), TrickleDown.NoTrickleDown);
		}

		// Token: 0x0600033F RID: 831 RVA: 0x0000F67C File Offset: 0x0000D87C
		internal override void UnregisterEditingCallbacks()
		{
			base.labelElement.UnregisterCallback<PointerDownEvent>(new EventCallback<PointerDownEvent>(base.StartEditing), TrickleDown.TrickleDown);
			this.dragContainer.UnregisterCallback<PointerDownEvent>(new EventCallback<PointerDownEvent>(base.StartEditing), TrickleDown.TrickleDown);
			this.dragContainer.UnregisterCallback<PointerUpEvent>(new EventCallback<PointerUpEvent>(base.EndEditing), TrickleDown.NoTrickleDown);
		}

		// Token: 0x0400015C RID: 348
		private float m_AdjustedPageSizeFromClick = 0f;

		// Token: 0x04000162 RID: 354
		private bool m_IsEditingTextField;

		// Token: 0x04000163 RID: 355
		[SerializeField]
		private TValueType m_LowValue;

		// Token: 0x04000164 RID: 356
		[SerializeField]
		private TValueType m_HighValue;

		// Token: 0x04000165 RID: 357
		private float m_PageSize;

		// Token: 0x04000166 RID: 358
		private bool m_ShowInputField = false;

		// Token: 0x04000169 RID: 361
		private Rect m_DragElementStartPos;

		// Token: 0x0400016A RID: 362
		private SliderDirection m_Direction;

		// Token: 0x0400016B RID: 363
		private bool m_Inverted = false;

		// Token: 0x0400016C RID: 364
		public new static readonly string ussClassName = "unity-base-slider";

		// Token: 0x0400016D RID: 365
		public new static readonly string labelUssClassName = BaseSlider<TValueType>.ussClassName + "__label";

		// Token: 0x0400016E RID: 366
		public new static readonly string inputUssClassName = BaseSlider<TValueType>.ussClassName + "__input";

		// Token: 0x0400016F RID: 367
		public static readonly string horizontalVariantUssClassName = BaseSlider<TValueType>.ussClassName + "--horizontal";

		// Token: 0x04000170 RID: 368
		public static readonly string verticalVariantUssClassName = BaseSlider<TValueType>.ussClassName + "--vertical";

		// Token: 0x04000171 RID: 369
		public static readonly string dragContainerUssClassName = BaseSlider<TValueType>.ussClassName + "__drag-container";

		// Token: 0x04000172 RID: 370
		public static readonly string trackerUssClassName = BaseSlider<TValueType>.ussClassName + "__tracker";

		// Token: 0x04000173 RID: 371
		public static readonly string draggerUssClassName = BaseSlider<TValueType>.ussClassName + "__dragger";

		// Token: 0x04000174 RID: 372
		public static readonly string draggerBorderUssClassName = BaseSlider<TValueType>.ussClassName + "__dragger-border";

		// Token: 0x04000175 RID: 373
		public static readonly string textFieldClassName = BaseSlider<TValueType>.ussClassName + "__text-field";

		// Token: 0x02000055 RID: 85
		public new class UxmlTraits : BaseField<TValueType>.UxmlTraits
		{
			// Token: 0x06000341 RID: 833 RVA: 0x0000F7A3 File Offset: 0x0000D9A3
			public UxmlTraits()
			{
				this.m_PickingMode.defaultValue = PickingMode.Ignore;
			}
		}

		// Token: 0x02000056 RID: 86
		internal enum SliderKey
		{
			// Token: 0x04000177 RID: 375
			None,
			// Token: 0x04000178 RID: 376
			Lowest,
			// Token: 0x04000179 RID: 377
			LowerPage,
			// Token: 0x0400017A RID: 378
			Lower,
			// Token: 0x0400017B RID: 379
			Higher,
			// Token: 0x0400017C RID: 380
			HigherPage,
			// Token: 0x0400017D RID: 381
			Highest
		}
	}
}
