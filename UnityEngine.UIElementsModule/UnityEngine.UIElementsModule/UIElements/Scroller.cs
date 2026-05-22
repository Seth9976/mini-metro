using System;
using System.Diagnostics;

namespace UnityEngine.UIElements
{
	// Token: 0x02000105 RID: 261
	public class Scroller : VisualElement
	{
		// Token: 0x1400001E RID: 30
		// (add) Token: 0x06000758 RID: 1880 RVA: 0x0002132C File Offset: 0x0001F52C
		// (remove) Token: 0x06000759 RID: 1881 RVA: 0x00021364 File Offset: 0x0001F564
		[field: DebuggerBrowsable(DebuggerBrowsableState.Never)]
		public event Action<float> valueChanged;

		// Token: 0x1700015F RID: 351
		// (get) Token: 0x0600075A RID: 1882 RVA: 0x00021399 File Offset: 0x0001F599
		// (set) Token: 0x0600075B RID: 1883 RVA: 0x000213A1 File Offset: 0x0001F5A1
		public Slider slider { get; private set; }

		// Token: 0x17000160 RID: 352
		// (get) Token: 0x0600075C RID: 1884 RVA: 0x000213AA File Offset: 0x0001F5AA
		// (set) Token: 0x0600075D RID: 1885 RVA: 0x000213B2 File Offset: 0x0001F5B2
		public RepeatButton lowButton { get; private set; }

		// Token: 0x17000161 RID: 353
		// (get) Token: 0x0600075E RID: 1886 RVA: 0x000213BB File Offset: 0x0001F5BB
		// (set) Token: 0x0600075F RID: 1887 RVA: 0x000213C3 File Offset: 0x0001F5C3
		public RepeatButton highButton { get; private set; }

		// Token: 0x17000162 RID: 354
		// (get) Token: 0x06000760 RID: 1888 RVA: 0x000213CC File Offset: 0x0001F5CC
		// (set) Token: 0x06000761 RID: 1889 RVA: 0x000213E9 File Offset: 0x0001F5E9
		public float value
		{
			get
			{
				return this.slider.value;
			}
			set
			{
				this.slider.value = value;
			}
		}

		// Token: 0x17000163 RID: 355
		// (get) Token: 0x06000762 RID: 1890 RVA: 0x000213FC File Offset: 0x0001F5FC
		// (set) Token: 0x06000763 RID: 1891 RVA: 0x00021419 File Offset: 0x0001F619
		public float lowValue
		{
			get
			{
				return this.slider.lowValue;
			}
			set
			{
				this.slider.lowValue = value;
			}
		}

		// Token: 0x17000164 RID: 356
		// (get) Token: 0x06000764 RID: 1892 RVA: 0x0002142C File Offset: 0x0001F62C
		// (set) Token: 0x06000765 RID: 1893 RVA: 0x00021449 File Offset: 0x0001F649
		public float highValue
		{
			get
			{
				return this.slider.highValue;
			}
			set
			{
				this.slider.highValue = value;
			}
		}

		// Token: 0x17000165 RID: 357
		// (set) Token: 0x06000766 RID: 1894 RVA: 0x0002145C File Offset: 0x0001F65C
		public SliderDirection direction
		{
			set
			{
				this.slider.direction = value;
				this.slider.inverted = value == SliderDirection.Vertical;
				bool flag = value == SliderDirection.Horizontal;
				if (flag)
				{
					base.style.flexDirection = FlexDirection.Row;
					base.AddToClassList(Scroller.horizontalVariantUssClassName);
					base.RemoveFromClassList(Scroller.verticalVariantUssClassName);
				}
				else
				{
					base.style.flexDirection = FlexDirection.Column;
					base.AddToClassList(Scroller.verticalVariantUssClassName);
					base.RemoveFromClassList(Scroller.horizontalVariantUssClassName);
				}
			}
		}

		// Token: 0x06000767 RID: 1895 RVA: 0x000214E9 File Offset: 0x0001F6E9
		public Scroller()
			: this(0f, 0f, null, SliderDirection.Vertical)
		{
		}

		// Token: 0x06000768 RID: 1896 RVA: 0x00021500 File Offset: 0x0001F700
		public Scroller(float lowValue, float highValue, Action<float> valueChanged, SliderDirection direction = SliderDirection.Vertical)
		{
			base.AddToClassList(Scroller.ussClassName);
			this.slider = new Scroller.ScrollerSlider(lowValue, highValue, direction, 20f)
			{
				name = "unity-slider",
				viewDataKey = "Slider"
			};
			this.slider.AddToClassList(Scroller.sliderUssClassName);
			this.slider.RegisterValueChangedCallback(new EventCallback<ChangeEvent<float>>(this.OnSliderValueChange));
			this.lowButton = new RepeatButton(new Action(this.ScrollPageUp), 250L, 30L)
			{
				name = "unity-low-button"
			};
			this.lowButton.AddToClassList(Scroller.lowButtonUssClassName);
			base.Add(this.lowButton);
			this.highButton = new RepeatButton(new Action(this.ScrollPageDown), 250L, 30L)
			{
				name = "unity-high-button"
			};
			this.highButton.AddToClassList(Scroller.highButtonUssClassName);
			base.Add(this.highButton);
			base.Add(this.slider);
			this.direction = direction;
			this.valueChanged = valueChanged;
		}

		// Token: 0x06000769 RID: 1897 RVA: 0x0002162A File Offset: 0x0001F82A
		public void Adjust(float factor)
		{
			base.SetEnabled(factor < 1f);
			this.slider.AdjustDragElement(factor);
		}

		// Token: 0x0600076A RID: 1898 RVA: 0x00021649 File Offset: 0x0001F849
		private void OnSliderValueChange(ChangeEvent<float> evt)
		{
			this.value = evt.newValue;
			Action<float> action = this.valueChanged;
			if (action != null)
			{
				action(this.slider.value);
			}
			base.IncrementVersion(VersionChangeType.Repaint);
		}

		// Token: 0x0600076B RID: 1899 RVA: 0x00021682 File Offset: 0x0001F882
		public void ScrollPageUp()
		{
			this.ScrollPageUp(1f);
		}

		// Token: 0x0600076C RID: 1900 RVA: 0x00021691 File Offset: 0x0001F891
		public void ScrollPageDown()
		{
			this.ScrollPageDown(1f);
		}

		// Token: 0x0600076D RID: 1901 RVA: 0x000216A0 File Offset: 0x0001F8A0
		public void ScrollPageUp(float factor)
		{
			this.value -= factor * (this.slider.pageSize * ((this.slider.lowValue < this.slider.highValue) ? 1f : (-1f)));
		}

		// Token: 0x0600076E RID: 1902 RVA: 0x000216F0 File Offset: 0x0001F8F0
		public void ScrollPageDown(float factor)
		{
			this.value += factor * (this.slider.pageSize * ((this.slider.lowValue < this.slider.highValue) ? 1f : (-1f)));
		}

		// Token: 0x04000409 RID: 1033
		public static readonly string ussClassName = "unity-scroller";

		// Token: 0x0400040A RID: 1034
		public static readonly string horizontalVariantUssClassName = Scroller.ussClassName + "--horizontal";

		// Token: 0x0400040B RID: 1035
		public static readonly string verticalVariantUssClassName = Scroller.ussClassName + "--vertical";

		// Token: 0x0400040C RID: 1036
		public static readonly string sliderUssClassName = Scroller.ussClassName + "__slider";

		// Token: 0x0400040D RID: 1037
		public static readonly string lowButtonUssClassName = Scroller.ussClassName + "__low-button";

		// Token: 0x0400040E RID: 1038
		public static readonly string highButtonUssClassName = Scroller.ussClassName + "__high-button";

		// Token: 0x02000106 RID: 262
		private class ScrollerSlider : Slider
		{
			// Token: 0x06000770 RID: 1904 RVA: 0x000217BB File Offset: 0x0001F9BB
			public ScrollerSlider(float start, float end, SliderDirection direction, float pageSize)
				: base(start, end, direction, pageSize)
			{
			}

			// Token: 0x06000771 RID: 1905 RVA: 0x000217CC File Offset: 0x0001F9CC
			internal override float SliderNormalizeValue(float currentValue, float lowerValue, float higherValue)
			{
				return Mathf.Clamp(base.SliderNormalizeValue(currentValue, lowerValue, higherValue), 0f, 1f);
			}
		}

		// Token: 0x02000107 RID: 263
		public new class UxmlFactory : UxmlFactory<Scroller, Scroller.UxmlTraits>
		{
		}

		// Token: 0x02000108 RID: 264
		public new class UxmlTraits : VisualElement.UxmlTraits
		{
			// Token: 0x06000773 RID: 1907 RVA: 0x00021800 File Offset: 0x0001FA00
			public override void Init(VisualElement ve, IUxmlAttributes bag, CreationContext cc)
			{
				base.Init(ve, bag, cc);
				Scroller scroller = (Scroller)ve;
				scroller.slider.lowValue = this.m_LowValue.GetValueFromBag(bag, cc);
				scroller.slider.highValue = this.m_HighValue.GetValueFromBag(bag, cc);
				scroller.direction = this.m_Direction.GetValueFromBag(bag, cc);
				scroller.value = this.m_Value.GetValueFromBag(bag, cc);
			}

			// Token: 0x0400040F RID: 1039
			private UxmlFloatAttributeDescription m_LowValue = new UxmlFloatAttributeDescription
			{
				name = "low-value",
				obsoleteNames = new string[] { "lowValue" }
			};

			// Token: 0x04000410 RID: 1040
			private UxmlFloatAttributeDescription m_HighValue = new UxmlFloatAttributeDescription
			{
				name = "high-value",
				obsoleteNames = new string[] { "highValue" }
			};

			// Token: 0x04000411 RID: 1041
			private UxmlEnumAttributeDescription<SliderDirection> m_Direction = new UxmlEnumAttributeDescription<SliderDirection>
			{
				name = "direction",
				defaultValue = SliderDirection.Vertical
			};

			// Token: 0x04000412 RID: 1042
			private UxmlFloatAttributeDescription m_Value = new UxmlFloatAttributeDescription
			{
				name = "value"
			};
		}
	}
}
