using System;
using UnityEngine.UIElements.StyleSheets;

namespace UnityEngine.UIElements
{
	// Token: 0x0200010B RID: 267
	public class ScrollView : VisualElement
	{
		// Token: 0x17000166 RID: 358
		// (get) Token: 0x06000775 RID: 1909 RVA: 0x00021924 File Offset: 0x0001FB24
		// (set) Token: 0x06000776 RID: 1910 RVA: 0x0002193C File Offset: 0x0001FB3C
		public ScrollerVisibility horizontalScrollerVisibility
		{
			get
			{
				return this.m_HorizontalScrollerVisibility;
			}
			set
			{
				this.m_HorizontalScrollerVisibility = value;
				this.UpdateScrollers(this.needsHorizontal, this.needsVertical);
			}
		}

		// Token: 0x17000167 RID: 359
		// (get) Token: 0x06000777 RID: 1911 RVA: 0x0002195C File Offset: 0x0001FB5C
		// (set) Token: 0x06000778 RID: 1912 RVA: 0x00021974 File Offset: 0x0001FB74
		public ScrollerVisibility verticalScrollerVisibility
		{
			get
			{
				return this.m_VerticalScrollerVisibility;
			}
			set
			{
				this.m_VerticalScrollerVisibility = value;
				this.UpdateScrollers(this.needsHorizontal, this.needsVertical);
			}
		}

		// Token: 0x17000168 RID: 360
		// (set) Token: 0x06000779 RID: 1913 RVA: 0x00021991 File Offset: 0x0001FB91
		[Obsolete("showHorizontal is obsolete. Use horizontalScrollerVisibility instead")]
		public bool showHorizontal
		{
			set
			{
				this.m_HorizontalScrollerVisibility = (value ? ScrollerVisibility.AlwaysVisible : ScrollerVisibility.Auto);
			}
		}

		// Token: 0x17000169 RID: 361
		// (set) Token: 0x0600077A RID: 1914 RVA: 0x000219A0 File Offset: 0x0001FBA0
		[Obsolete("showVertical is obsolete. Use verticalScrollerVisibility instead")]
		public bool showVertical
		{
			set
			{
				this.m_VerticalScrollerVisibility = (value ? ScrollerVisibility.AlwaysVisible : ScrollerVisibility.Auto);
			}
		}

		// Token: 0x1700016A RID: 362
		// (get) Token: 0x0600077B RID: 1915 RVA: 0x000219AF File Offset: 0x0001FBAF
		internal bool needsHorizontal
		{
			get
			{
				return (this.mode != ScrollViewMode.Vertical && this.horizontalScrollerVisibility == ScrollerVisibility.AlwaysVisible) || (this.horizontalScrollerVisibility == ScrollerVisibility.Auto && this.scrollableWidth > 0.001f);
			}
		}

		// Token: 0x1700016B RID: 363
		// (get) Token: 0x0600077C RID: 1916 RVA: 0x000219DD File Offset: 0x0001FBDD
		internal bool needsVertical
		{
			get
			{
				return (this.mode != ScrollViewMode.Horizontal && this.verticalScrollerVisibility == ScrollerVisibility.AlwaysVisible) || (this.verticalScrollerVisibility == ScrollerVisibility.Auto && this.scrollableHeight > 0.001f);
			}
		}

		// Token: 0x1700016C RID: 364
		// (get) Token: 0x0600077D RID: 1917 RVA: 0x00021A0C File Offset: 0x0001FC0C
		internal bool isVerticalScrollDisplayed
		{
			get
			{
				return this.verticalScroller.resolvedStyle.display == DisplayStyle.Flex;
			}
		}

		// Token: 0x1700016D RID: 365
		// (get) Token: 0x0600077E RID: 1918 RVA: 0x00021A34 File Offset: 0x0001FC34
		internal bool isHorizontalScrollDisplayed
		{
			get
			{
				return this.horizontalScroller.resolvedStyle.display == DisplayStyle.Flex;
			}
		}

		// Token: 0x1700016E RID: 366
		// (get) Token: 0x0600077F RID: 1919 RVA: 0x00021A5C File Offset: 0x0001FC5C
		// (set) Token: 0x06000780 RID: 1920 RVA: 0x00021A8C File Offset: 0x0001FC8C
		public Vector2 scrollOffset
		{
			get
			{
				return new Vector2(this.horizontalScroller.value, this.verticalScroller.value);
			}
			set
			{
				bool flag = value != this.scrollOffset;
				if (flag)
				{
					this.horizontalScroller.value = value.x;
					this.verticalScroller.value = value.y;
					bool flag2 = base.panel != null;
					if (flag2)
					{
						this.UpdateScrollers(this.needsHorizontal, this.needsVertical);
						this.UpdateContentViewTransform();
					}
				}
			}
		}

		// Token: 0x1700016F RID: 367
		// (set) Token: 0x06000781 RID: 1921 RVA: 0x00021AF9 File Offset: 0x0001FCF9
		public float horizontalPageSize
		{
			set
			{
				this.m_HorizontalPageSize = value;
				this.UpdateHorizontalSliderPageSize();
			}
		}

		// Token: 0x17000170 RID: 368
		// (set) Token: 0x06000782 RID: 1922 RVA: 0x00021B0A File Offset: 0x0001FD0A
		public float verticalPageSize
		{
			set
			{
				this.m_VerticalPageSize = value;
				this.UpdateVerticalSliderPageSize();
			}
		}

		// Token: 0x17000171 RID: 369
		// (get) Token: 0x06000783 RID: 1923 RVA: 0x00021B1C File Offset: 0x0001FD1C
		// (set) Token: 0x06000784 RID: 1924 RVA: 0x00021B34 File Offset: 0x0001FD34
		public float mouseWheelScrollSize
		{
			get
			{
				return this.m_MouseWheelScrollSize;
			}
			set
			{
				float mouseWheelScrollSize = this.m_MouseWheelScrollSize;
				bool flag = Math.Abs(this.m_MouseWheelScrollSize - value) > float.Epsilon;
				if (flag)
				{
					this.m_MouseWheelScrollSizeIsInline = true;
					this.m_MouseWheelScrollSize = value;
				}
			}
		}

		// Token: 0x17000172 RID: 370
		// (get) Token: 0x06000785 RID: 1925 RVA: 0x00021B74 File Offset: 0x0001FD74
		internal float scrollableWidth
		{
			get
			{
				return this.contentContainer.boundingBox.width - this.contentViewport.layout.width;
			}
		}

		// Token: 0x17000173 RID: 371
		// (get) Token: 0x06000786 RID: 1926 RVA: 0x00021BB0 File Offset: 0x0001FDB0
		internal float scrollableHeight
		{
			get
			{
				return this.contentContainer.boundingBox.height - this.contentViewport.layout.height;
			}
		}

		// Token: 0x17000174 RID: 372
		// (get) Token: 0x06000787 RID: 1927 RVA: 0x00021BE9 File Offset: 0x0001FDE9
		private bool hasInertia
		{
			get
			{
				return this.scrollDecelerationRate > 0f;
			}
		}

		// Token: 0x17000175 RID: 373
		// (get) Token: 0x06000788 RID: 1928 RVA: 0x00021BF8 File Offset: 0x0001FDF8
		// (set) Token: 0x06000789 RID: 1929 RVA: 0x00021C10 File Offset: 0x0001FE10
		public float scrollDecelerationRate
		{
			get
			{
				return this.m_ScrollDecelerationRate;
			}
			set
			{
				this.m_ScrollDecelerationRate = Mathf.Max(0f, value);
			}
		}

		// Token: 0x17000176 RID: 374
		// (get) Token: 0x0600078A RID: 1930 RVA: 0x00021C24 File Offset: 0x0001FE24
		// (set) Token: 0x0600078B RID: 1931 RVA: 0x00021C3C File Offset: 0x0001FE3C
		public float elasticity
		{
			get
			{
				return this.m_Elasticity;
			}
			set
			{
				this.m_Elasticity = Mathf.Max(0f, value);
			}
		}

		// Token: 0x17000177 RID: 375
		// (get) Token: 0x0600078C RID: 1932 RVA: 0x00021C50 File Offset: 0x0001FE50
		// (set) Token: 0x0600078D RID: 1933 RVA: 0x00021C68 File Offset: 0x0001FE68
		public ScrollView.TouchScrollBehavior touchScrollBehavior
		{
			get
			{
				return this.m_TouchScrollBehavior;
			}
			set
			{
				this.m_TouchScrollBehavior = value;
				bool flag = this.m_TouchScrollBehavior == ScrollView.TouchScrollBehavior.Clamped;
				if (flag)
				{
					this.horizontalScroller.slider.clamped = true;
					this.verticalScroller.slider.clamped = true;
				}
				else
				{
					this.horizontalScroller.slider.clamped = false;
					this.verticalScroller.slider.clamped = false;
				}
			}
		}

		// Token: 0x17000178 RID: 376
		// (get) Token: 0x0600078E RID: 1934 RVA: 0x00021CD8 File Offset: 0x0001FED8
		// (set) Token: 0x0600078F RID: 1935 RVA: 0x00021CE0 File Offset: 0x0001FEE0
		public ScrollView.NestedInteractionKind nestedInteractionKind
		{
			get
			{
				return this.m_NestedInteractionKind;
			}
			set
			{
				this.m_NestedInteractionKind = value;
			}
		}

		// Token: 0x17000179 RID: 377
		// (set) Token: 0x06000790 RID: 1936 RVA: 0x00021CEC File Offset: 0x0001FEEC
		public long elasticAnimationIntervalMs
		{
			set
			{
				long elasticAnimationIntervalMs = this.m_ElasticAnimationIntervalMs;
				this.m_ElasticAnimationIntervalMs = value;
				bool flag = elasticAnimationIntervalMs != this.m_ElasticAnimationIntervalMs;
				if (flag)
				{
					this.m_PostPointerUpAnimation = base.schedule.Execute(new Action(this.PostPointerUpAnimation)).Every(this.m_ElasticAnimationIntervalMs);
				}
			}
		}

		// Token: 0x06000791 RID: 1937 RVA: 0x00021D44 File Offset: 0x0001FF44
		private void OnHorizontalScrollDragElementChanged(GeometryChangedEvent evt)
		{
			bool flag = evt.oldRect.size == evt.newRect.size;
			if (!flag)
			{
				this.UpdateHorizontalSliderPageSize();
			}
		}

		// Token: 0x06000792 RID: 1938 RVA: 0x00021D84 File Offset: 0x0001FF84
		private void OnVerticalScrollDragElementChanged(GeometryChangedEvent evt)
		{
			bool flag = evt.oldRect.size == evt.newRect.size;
			if (!flag)
			{
				this.UpdateVerticalSliderPageSize();
			}
		}

		// Token: 0x06000793 RID: 1939 RVA: 0x00021DC4 File Offset: 0x0001FFC4
		private void UpdateHorizontalSliderPageSize()
		{
			float width = this.horizontalScroller.resolvedStyle.width;
			float num = this.m_HorizontalPageSize;
			bool flag = width > 0f;
			if (flag)
			{
				bool flag2 = Mathf.Approximately(this.m_HorizontalPageSize, -1f);
				if (flag2)
				{
					float width2 = this.horizontalScroller.slider.dragElement.resolvedStyle.width;
					num = width2 * 0.9f;
				}
			}
			bool flag3 = num >= 0f;
			if (flag3)
			{
				this.horizontalScroller.slider.pageSize = num;
			}
		}

		// Token: 0x06000794 RID: 1940 RVA: 0x00021E58 File Offset: 0x00020058
		private void UpdateVerticalSliderPageSize()
		{
			float height = this.verticalScroller.resolvedStyle.height;
			float num = this.m_VerticalPageSize;
			bool flag = height > 0f;
			if (flag)
			{
				bool flag2 = Mathf.Approximately(this.m_VerticalPageSize, -1f);
				if (flag2)
				{
					float height2 = this.verticalScroller.slider.dragElement.resolvedStyle.height;
					num = height2 * 0.9f;
				}
			}
			bool flag3 = num >= 0f;
			if (flag3)
			{
				this.verticalScroller.slider.pageSize = num;
			}
		}

		// Token: 0x06000795 RID: 1941 RVA: 0x00021EEC File Offset: 0x000200EC
		internal void UpdateContentViewTransform()
		{
			Vector3 position = this.contentContainer.transform.position;
			Vector2 scrollOffset = this.scrollOffset;
			bool needsVertical = this.needsVertical;
			if (needsVertical)
			{
				scrollOffset.y += this.contentContainer.resolvedStyle.top;
			}
			position.x = GUIUtility.RoundToPixelGrid(-scrollOffset.x);
			position.y = GUIUtility.RoundToPixelGrid(-scrollOffset.y);
			this.contentContainer.transform.position = position;
			base.IncrementVersion(VersionChangeType.Repaint);
		}

		// Token: 0x06000796 RID: 1942 RVA: 0x00021F7C File Offset: 0x0002017C
		public void ScrollTo(VisualElement child)
		{
			bool flag = child == null;
			if (flag)
			{
				throw new ArgumentNullException("child");
			}
			bool flag2 = !this.contentContainer.Contains(child);
			if (flag2)
			{
				throw new ArgumentException("Cannot scroll to a VisualElement that's not a child of the ScrollView content-container.");
			}
			this.m_Velocity = Vector2.zero;
			float num = 0f;
			float num2 = 0f;
			bool flag3 = this.scrollableHeight > 0f;
			if (flag3)
			{
				num = this.GetYDeltaOffset(child);
				this.verticalScroller.value = this.scrollOffset.y + num;
			}
			bool flag4 = this.scrollableWidth > 0f;
			if (flag4)
			{
				num2 = this.GetXDeltaOffset(child);
				this.horizontalScroller.value = this.scrollOffset.x + num2;
			}
			bool flag5 = num == 0f && num2 == 0f;
			if (!flag5)
			{
				this.UpdateContentViewTransform();
			}
		}

		// Token: 0x06000797 RID: 1943 RVA: 0x00022060 File Offset: 0x00020260
		private float GetXDeltaOffset(VisualElement child)
		{
			float num = this.contentContainer.transform.position.x * -1f;
			Rect worldBound = this.contentViewport.worldBound;
			float num2 = worldBound.xMin + num;
			float num3 = worldBound.xMax + num;
			Rect worldBound2 = child.worldBound;
			float num4 = worldBound2.xMin + num;
			float num5 = worldBound2.xMax + num;
			bool flag = (num4 >= num2 && num5 <= num3) || float.IsNaN(num4) || float.IsNaN(num5);
			float num6;
			if (flag)
			{
				num6 = 0f;
			}
			else
			{
				float deltaDistance = this.GetDeltaDistance(num2, num3, num4, num5);
				num6 = deltaDistance * this.horizontalScroller.highValue / this.scrollableWidth;
			}
			return num6;
		}

		// Token: 0x06000798 RID: 1944 RVA: 0x00022120 File Offset: 0x00020320
		private float GetYDeltaOffset(VisualElement child)
		{
			float num = this.contentContainer.transform.position.y * -1f;
			Rect worldBound = this.contentViewport.worldBound;
			float num2 = worldBound.yMin + num;
			float num3 = worldBound.yMax + num;
			Rect worldBound2 = child.worldBound;
			float num4 = worldBound2.yMin + num;
			float num5 = worldBound2.yMax + num;
			bool flag = (num4 >= num2 && num5 <= num3) || float.IsNaN(num4) || float.IsNaN(num5);
			float num6;
			if (flag)
			{
				num6 = 0f;
			}
			else
			{
				float deltaDistance = this.GetDeltaDistance(num2, num3, num4, num5);
				num6 = deltaDistance * this.verticalScroller.highValue / this.scrollableHeight;
			}
			return num6;
		}

		// Token: 0x06000799 RID: 1945 RVA: 0x000221E0 File Offset: 0x000203E0
		private float GetDeltaDistance(float viewMin, float viewMax, float childBoundaryMin, float childBoundaryMax)
		{
			float num = viewMax - viewMin;
			float num2 = childBoundaryMax - childBoundaryMin;
			bool flag = num2 > num;
			float num3;
			if (flag)
			{
				bool flag2 = viewMin > childBoundaryMin && childBoundaryMax > viewMax;
				if (flag2)
				{
					num3 = 0f;
				}
				else
				{
					num3 = ((childBoundaryMin > viewMin) ? (childBoundaryMin - viewMin) : (childBoundaryMax - viewMax));
				}
			}
			else
			{
				float num4 = childBoundaryMax - viewMax;
				bool flag3 = num4 < -1f;
				if (flag3)
				{
					num4 = childBoundaryMin - viewMin;
				}
				num3 = num4;
			}
			return num3;
		}

		// Token: 0x1700017A RID: 378
		// (get) Token: 0x0600079A RID: 1946 RVA: 0x0002224C File Offset: 0x0002044C
		public VisualElement contentViewport { get; }

		// Token: 0x1700017B RID: 379
		// (get) Token: 0x0600079B RID: 1947 RVA: 0x00022254 File Offset: 0x00020454
		public Scroller horizontalScroller { get; }

		// Token: 0x1700017C RID: 380
		// (get) Token: 0x0600079C RID: 1948 RVA: 0x0002225C File Offset: 0x0002045C
		public Scroller verticalScroller { get; }

		// Token: 0x1700017D RID: 381
		// (get) Token: 0x0600079D RID: 1949 RVA: 0x00022264 File Offset: 0x00020464
		public override VisualElement contentContainer
		{
			get
			{
				return this.m_ContentContainer;
			}
		}

		// Token: 0x0600079E RID: 1950 RVA: 0x0002227C File Offset: 0x0002047C
		public ScrollView()
			: this(ScrollViewMode.Vertical)
		{
		}

		// Token: 0x0600079F RID: 1951 RVA: 0x00022288 File Offset: 0x00020488
		public ScrollView(ScrollViewMode scrollViewMode)
		{
			base.AddToClassList(ScrollView.ussClassName);
			this.m_ContentAndVerticalScrollContainer = new VisualElement
			{
				name = "unity-content-and-vertical-scroll-container"
			};
			this.m_ContentAndVerticalScrollContainer.AddToClassList(ScrollView.contentAndVerticalScrollUssClassName);
			base.hierarchy.Add(this.m_ContentAndVerticalScrollContainer);
			this.contentViewport = new VisualElement
			{
				name = "unity-content-viewport"
			};
			this.contentViewport.AddToClassList(ScrollView.viewportUssClassName);
			this.contentViewport.RegisterCallback<GeometryChangedEvent>(new EventCallback<GeometryChangedEvent>(this.OnGeometryChanged), TrickleDown.NoTrickleDown);
			this.contentViewport.pickingMode = PickingMode.Ignore;
			this.m_ContentAndVerticalScrollContainer.RegisterCallback<AttachToPanelEvent>(new EventCallback<AttachToPanelEvent>(this.OnAttachToPanel), TrickleDown.NoTrickleDown);
			this.m_ContentAndVerticalScrollContainer.RegisterCallback<DetachFromPanelEvent>(new EventCallback<DetachFromPanelEvent>(this.OnDetachFromPanel), TrickleDown.NoTrickleDown);
			this.m_ContentAndVerticalScrollContainer.Add(this.contentViewport);
			this.m_ContentContainer = new VisualElement
			{
				name = "unity-content-container"
			};
			this.m_ContentContainer.disableClipping = true;
			this.m_ContentContainer.RegisterCallback<GeometryChangedEvent>(new EventCallback<GeometryChangedEvent>(this.OnGeometryChanged), TrickleDown.NoTrickleDown);
			this.m_ContentContainer.AddToClassList(ScrollView.contentUssClassName);
			this.m_ContentContainer.usageHints = UsageHints.GroupTransform;
			this.contentViewport.Add(this.m_ContentContainer);
			this.SetScrollViewMode(scrollViewMode);
			this.horizontalScroller = new Scroller(0f, 2.1474836E+09f, delegate(float value)
			{
				this.scrollOffset = new Vector2(value, this.scrollOffset.y);
				this.UpdateContentViewTransform();
			}, SliderDirection.Horizontal)
			{
				viewDataKey = "HorizontalScroller"
			};
			this.horizontalScroller.AddToClassList(ScrollView.hScrollerUssClassName);
			this.horizontalScroller.style.display = DisplayStyle.None;
			base.hierarchy.Add(this.horizontalScroller);
			this.verticalScroller = new Scroller(0f, 2.1474836E+09f, delegate(float value)
			{
				this.scrollOffset = new Vector2(this.scrollOffset.x, value);
				this.UpdateContentViewTransform();
			}, SliderDirection.Vertical)
			{
				viewDataKey = "VerticalScroller"
			};
			this.horizontalScroller.slider.clampedDragger.draggingEnded += this.UpdateElasticBehaviour;
			this.verticalScroller.slider.clampedDragger.draggingEnded += this.UpdateElasticBehaviour;
			this.horizontalScroller.slider.clampedDragger.acceptClicksIfDisabled = true;
			this.verticalScroller.slider.clampedDragger.acceptClicksIfDisabled = true;
			this.verticalScroller.highButton.acceptClicksIfDisabled = true;
			this.verticalScroller.lowButton.acceptClicksIfDisabled = true;
			this.horizontalScroller.highButton.acceptClicksIfDisabled = true;
			this.horizontalScroller.lowButton.acceptClicksIfDisabled = true;
			this.horizontalScroller.lowButton.AddAction(new Action(this.UpdateElasticBehaviour));
			this.horizontalScroller.highButton.AddAction(new Action(this.UpdateElasticBehaviour));
			this.verticalScroller.lowButton.AddAction(new Action(this.UpdateElasticBehaviour));
			this.verticalScroller.highButton.AddAction(new Action(this.UpdateElasticBehaviour));
			this.verticalScroller.AddToClassList(ScrollView.vScrollerUssClassName);
			this.verticalScroller.style.display = DisplayStyle.None;
			this.m_ContentAndVerticalScrollContainer.Add(this.verticalScroller);
			this.touchScrollBehavior = ScrollView.TouchScrollBehavior.Clamped;
			base.RegisterCallback<WheelEvent>(new EventCallback<WheelEvent>(this.OnScrollWheel), InvokePolicy.IncludeDisabled, TrickleDown.NoTrickleDown);
			this.verticalScroller.RegisterCallback<GeometryChangedEvent>(new EventCallback<GeometryChangedEvent>(this.OnScrollersGeometryChanged), TrickleDown.NoTrickleDown);
			this.horizontalScroller.RegisterCallback<GeometryChangedEvent>(new EventCallback<GeometryChangedEvent>(this.OnScrollersGeometryChanged), TrickleDown.NoTrickleDown);
			this.horizontalPageSize = -1f;
			this.verticalPageSize = -1f;
			this.horizontalScroller.slider.dragElement.RegisterCallback<GeometryChangedEvent>(new EventCallback<GeometryChangedEvent>(this.OnHorizontalScrollDragElementChanged), TrickleDown.NoTrickleDown);
			this.verticalScroller.slider.dragElement.RegisterCallback<GeometryChangedEvent>(new EventCallback<GeometryChangedEvent>(this.OnVerticalScrollDragElementChanged), TrickleDown.NoTrickleDown);
			this.m_CapturedTargetPointerMoveCallback = new EventCallback<PointerMoveEvent>(this.OnPointerMove);
			this.m_CapturedTargetPointerUpCallback = new EventCallback<PointerUpEvent>(this.OnPointerUp);
			this.scrollOffset = Vector2.zero;
		}

		// Token: 0x1700017E RID: 382
		// (get) Token: 0x060007A0 RID: 1952 RVA: 0x0002274B File Offset: 0x0002094B
		// (set) Token: 0x060007A1 RID: 1953 RVA: 0x00022754 File Offset: 0x00020954
		public ScrollViewMode mode
		{
			get
			{
				return this.m_Mode;
			}
			set
			{
				bool flag = this.m_Mode == value;
				if (!flag)
				{
					this.SetScrollViewMode(value);
				}
			}
		}

		// Token: 0x060007A2 RID: 1954 RVA: 0x0002277C File Offset: 0x0002097C
		private void SetScrollViewMode(ScrollViewMode mode)
		{
			this.m_Mode = mode;
			base.RemoveFromClassList(ScrollView.verticalVariantUssClassName);
			base.RemoveFromClassList(ScrollView.horizontalVariantUssClassName);
			base.RemoveFromClassList(ScrollView.verticalHorizontalVariantUssClassName);
			base.RemoveFromClassList(ScrollView.scrollVariantUssClassName);
			this.contentContainer.RemoveFromClassList(ScrollView.verticalVariantContentUssClassName);
			this.contentContainer.RemoveFromClassList(ScrollView.horizontalVariantContentUssClassName);
			this.contentContainer.RemoveFromClassList(ScrollView.verticalHorizontalVariantContentUssClassName);
			this.contentViewport.RemoveFromClassList(ScrollView.verticalVariantViewportUssClassName);
			this.contentViewport.RemoveFromClassList(ScrollView.horizontalVariantViewportUssClassName);
			this.contentViewport.RemoveFromClassList(ScrollView.verticalHorizontalVariantViewportUssClassName);
			switch (mode)
			{
			case ScrollViewMode.Vertical:
				base.AddToClassList(ScrollView.scrollVariantUssClassName);
				base.AddToClassList(ScrollView.verticalVariantUssClassName);
				this.contentViewport.AddToClassList(ScrollView.verticalVariantViewportUssClassName);
				this.contentContainer.AddToClassList(ScrollView.verticalVariantContentUssClassName);
				break;
			case ScrollViewMode.Horizontal:
				base.AddToClassList(ScrollView.scrollVariantUssClassName);
				base.AddToClassList(ScrollView.horizontalVariantUssClassName);
				this.contentViewport.AddToClassList(ScrollView.horizontalVariantViewportUssClassName);
				this.contentContainer.AddToClassList(ScrollView.horizontalVariantContentUssClassName);
				break;
			case ScrollViewMode.VerticalAndHorizontal:
				base.AddToClassList(ScrollView.scrollVariantUssClassName);
				base.AddToClassList(ScrollView.verticalHorizontalVariantUssClassName);
				this.contentViewport.AddToClassList(ScrollView.verticalHorizontalVariantViewportUssClassName);
				this.contentContainer.AddToClassList(ScrollView.verticalHorizontalVariantContentUssClassName);
				break;
			}
		}

		// Token: 0x060007A3 RID: 1955 RVA: 0x000228F8 File Offset: 0x00020AF8
		private void OnAttachToPanel(AttachToPanelEvent evt)
		{
			bool flag = evt.destinationPanel == null;
			if (!flag)
			{
				this.m_AttachedRootVisualContainer = base.GetRootVisualContainer();
				VisualElement attachedRootVisualContainer = this.m_AttachedRootVisualContainer;
				if (attachedRootVisualContainer != null)
				{
					attachedRootVisualContainer.RegisterCallback<CustomStyleResolvedEvent>(new EventCallback<CustomStyleResolvedEvent>(this.OnRootCustomStyleResolved), TrickleDown.NoTrickleDown);
				}
				this.ReadSingleLineHeight();
				bool flag2 = evt.destinationPanel.contextType == ContextType.Player;
				if (flag2)
				{
					this.m_ContentAndVerticalScrollContainer.RegisterCallback<PointerMoveEvent>(new EventCallback<PointerMoveEvent>(this.OnPointerMove), TrickleDown.NoTrickleDown);
					this.contentContainer.RegisterCallback<PointerDownEvent>(new EventCallback<PointerDownEvent>(this.OnPointerDown), TrickleDown.TrickleDown);
					this.contentContainer.RegisterCallback<PointerCancelEvent>(new EventCallback<PointerCancelEvent>(this.OnPointerCancel), TrickleDown.NoTrickleDown);
					this.contentContainer.RegisterCallback<PointerUpEvent>(new EventCallback<PointerUpEvent>(this.OnPointerUp), TrickleDown.TrickleDown);
					this.contentContainer.RegisterCallback<PointerCaptureEvent>(new EventCallback<PointerCaptureEvent>(this.OnPointerCapture), TrickleDown.NoTrickleDown);
					this.contentContainer.RegisterCallback<PointerCaptureOutEvent>(new EventCallback<PointerCaptureOutEvent>(this.OnPointerCaptureOut), TrickleDown.NoTrickleDown);
					evt.destinationPanel.visualTree.RegisterCallback<PointerUpEvent>(new EventCallback<PointerUpEvent>(this.OnRootPointerUp), TrickleDown.TrickleDown);
				}
			}
		}

		// Token: 0x060007A4 RID: 1956 RVA: 0x00022A18 File Offset: 0x00020C18
		private void OnDetachFromPanel(DetachFromPanelEvent evt)
		{
			IVisualElementScheduledItem scheduledLayoutPassResetItem = this.m_ScheduledLayoutPassResetItem;
			if (scheduledLayoutPassResetItem != null)
			{
				scheduledLayoutPassResetItem.Pause();
			}
			this.ResetLayoutPass();
			bool flag = evt.originPanel == null;
			if (!flag)
			{
				VisualElement attachedRootVisualContainer = this.m_AttachedRootVisualContainer;
				if (attachedRootVisualContainer != null)
				{
					attachedRootVisualContainer.UnregisterCallback<CustomStyleResolvedEvent>(new EventCallback<CustomStyleResolvedEvent>(this.OnRootCustomStyleResolved), TrickleDown.NoTrickleDown);
				}
				this.m_AttachedRootVisualContainer = null;
				bool flag2 = evt.originPanel.contextType == ContextType.Player;
				if (flag2)
				{
					this.m_ContentAndVerticalScrollContainer.UnregisterCallback<PointerMoveEvent>(new EventCallback<PointerMoveEvent>(this.OnPointerMove), TrickleDown.NoTrickleDown);
					this.contentContainer.UnregisterCallback<PointerDownEvent>(new EventCallback<PointerDownEvent>(this.OnPointerDown), TrickleDown.TrickleDown);
					this.contentContainer.UnregisterCallback<PointerCancelEvent>(new EventCallback<PointerCancelEvent>(this.OnPointerCancel), TrickleDown.NoTrickleDown);
					this.contentContainer.UnregisterCallback<PointerUpEvent>(new EventCallback<PointerUpEvent>(this.OnPointerUp), TrickleDown.TrickleDown);
					this.contentContainer.UnregisterCallback<PointerCaptureEvent>(new EventCallback<PointerCaptureEvent>(this.OnPointerCapture), TrickleDown.NoTrickleDown);
					this.contentContainer.UnregisterCallback<PointerCaptureOutEvent>(new EventCallback<PointerCaptureOutEvent>(this.OnPointerCaptureOut), TrickleDown.NoTrickleDown);
					evt.originPanel.visualTree.UnregisterCallback<PointerUpEvent>(new EventCallback<PointerUpEvent>(this.OnRootPointerUp), TrickleDown.TrickleDown);
				}
			}
		}

		// Token: 0x060007A5 RID: 1957 RVA: 0x00022B44 File Offset: 0x00020D44
		private void OnPointerCapture(PointerCaptureEvent evt)
		{
			this.m_CapturedTarget = evt.target as VisualElement;
			bool flag = this.m_CapturedTarget == null;
			if (!flag)
			{
				this.m_TouchPointerMoveAllowed = true;
				this.m_CapturedTarget.RegisterCallback<PointerMoveEvent>(this.m_CapturedTargetPointerMoveCallback, TrickleDown.NoTrickleDown);
				this.m_CapturedTarget.RegisterCallback<PointerUpEvent>(this.m_CapturedTargetPointerUpCallback, TrickleDown.NoTrickleDown);
			}
		}

		// Token: 0x060007A6 RID: 1958 RVA: 0x00022BA0 File Offset: 0x00020DA0
		private void OnPointerCaptureOut(PointerCaptureOutEvent evt)
		{
			this.ReleaseScrolling(evt.pointerId, evt.target);
			bool flag = this.m_CapturedTarget == null;
			if (!flag)
			{
				this.m_CapturedTarget.UnregisterCallback<PointerMoveEvent>(this.m_CapturedTargetPointerMoveCallback, TrickleDown.NoTrickleDown);
				this.m_CapturedTarget.UnregisterCallback<PointerUpEvent>(this.m_CapturedTargetPointerUpCallback, TrickleDown.NoTrickleDown);
				this.m_CapturedTarget = null;
			}
		}

		// Token: 0x060007A7 RID: 1959 RVA: 0x00022C00 File Offset: 0x00020E00
		private void OnGeometryChanged(GeometryChangedEvent evt)
		{
			bool flag = evt.oldRect.size == evt.newRect.size;
			if (!flag)
			{
				bool flag2 = this.needsVertical;
				bool flag3 = this.needsHorizontal;
				bool flag4 = this.m_FirstLayoutPass == -1;
				if (flag4)
				{
					this.m_FirstLayoutPass = evt.layoutPass;
				}
				else
				{
					bool flag5 = evt.layoutPass - this.m_FirstLayoutPass > 5;
					if (flag5)
					{
						flag2 = flag2 || this.isVerticalScrollDisplayed;
						flag3 = flag3 || this.isHorizontalScrollDisplayed;
					}
				}
				this.UpdateScrollers(flag3, flag2);
				this.UpdateContentViewTransform();
				this.ScheduleResetLayoutPass();
			}
		}

		// Token: 0x060007A8 RID: 1960 RVA: 0x00022CAC File Offset: 0x00020EAC
		private void ScheduleResetLayoutPass()
		{
			bool flag = this.m_ScheduledLayoutPassResetItem == null;
			if (flag)
			{
				this.m_ScheduledLayoutPassResetItem = base.schedule.Execute(new Action(this.ResetLayoutPass));
			}
			else
			{
				this.m_ScheduledLayoutPassResetItem.Pause();
				this.m_ScheduledLayoutPassResetItem.Resume();
			}
		}

		// Token: 0x060007A9 RID: 1961 RVA: 0x00022D02 File Offset: 0x00020F02
		private void ResetLayoutPass()
		{
			this.m_FirstLayoutPass = -1;
		}

		// Token: 0x060007AA RID: 1962 RVA: 0x00022D0C File Offset: 0x00020F0C
		private static float ComputeElasticOffset(float deltaPointer, float initialScrollOffset, float lowLimit, float hardLowLimit, float highLimit, float hardHighLimit)
		{
			initialScrollOffset = Mathf.Max(initialScrollOffset, hardLowLimit * 0.95f);
			initialScrollOffset = Mathf.Min(initialScrollOffset, hardHighLimit * 0.95f);
			bool flag = initialScrollOffset < lowLimit && hardLowLimit < lowLimit;
			float num;
			float num3;
			if (flag)
			{
				num = lowLimit - hardLowLimit;
				float num2 = (lowLimit - initialScrollOffset) / num;
				num3 = num2 * num / (1f - num2);
				num3 += deltaPointer;
				initialScrollOffset = lowLimit;
			}
			else
			{
				bool flag2 = initialScrollOffset > highLimit && hardHighLimit > highLimit;
				if (flag2)
				{
					num = hardHighLimit - highLimit;
					float num4 = (initialScrollOffset - highLimit) / num;
					num3 = -1f * num4 * num / (1f - num4);
					num3 += deltaPointer;
					initialScrollOffset = highLimit;
				}
				else
				{
					num3 = deltaPointer;
				}
			}
			float num5 = initialScrollOffset - num3;
			bool flag3 = num5 < lowLimit;
			float num6;
			if (flag3)
			{
				num3 = lowLimit - num5;
				initialScrollOffset = lowLimit;
				num = lowLimit - hardLowLimit;
				num6 = 1f;
			}
			else
			{
				bool flag4 = num5 <= highLimit;
				if (flag4)
				{
					return num5;
				}
				num3 = num5 - highLimit;
				initialScrollOffset = highLimit;
				num = hardHighLimit - highLimit;
				num6 = -1f;
			}
			bool flag5 = Mathf.Abs(num3) < 1E-30f;
			float num7;
			if (flag5)
			{
				num7 = initialScrollOffset;
			}
			else
			{
				float num8 = num3 / (num3 + num);
				num8 *= num;
				num8 *= num6;
				num5 = initialScrollOffset - num8;
				num7 = num5;
			}
			return num7;
		}

		// Token: 0x060007AB RID: 1963 RVA: 0x00022E3C File Offset: 0x0002103C
		private void ComputeInitialSpringBackVelocity()
		{
			bool flag = this.touchScrollBehavior != ScrollView.TouchScrollBehavior.Elastic;
			if (flag)
			{
				this.m_SpringBackVelocity = Vector2.zero;
			}
			else
			{
				bool flag2 = this.scrollOffset.x < this.m_LowBounds.x;
				if (flag2)
				{
					this.m_SpringBackVelocity.x = this.m_LowBounds.x - this.scrollOffset.x;
				}
				else
				{
					bool flag3 = this.scrollOffset.x > this.m_HighBounds.x;
					if (flag3)
					{
						this.m_SpringBackVelocity.x = this.m_HighBounds.x - this.scrollOffset.x;
					}
					else
					{
						this.m_SpringBackVelocity.x = 0f;
					}
				}
				bool flag4 = this.scrollOffset.y < this.m_LowBounds.y;
				if (flag4)
				{
					this.m_SpringBackVelocity.y = this.m_LowBounds.y - this.scrollOffset.y;
				}
				else
				{
					bool flag5 = this.scrollOffset.y > this.m_HighBounds.y;
					if (flag5)
					{
						this.m_SpringBackVelocity.y = this.m_HighBounds.y - this.scrollOffset.y;
					}
					else
					{
						this.m_SpringBackVelocity.y = 0f;
					}
				}
			}
		}

		// Token: 0x060007AC RID: 1964 RVA: 0x00022F9C File Offset: 0x0002119C
		private void SpringBack()
		{
			bool flag = this.touchScrollBehavior != ScrollView.TouchScrollBehavior.Elastic;
			if (flag)
			{
				this.m_SpringBackVelocity = Vector2.zero;
			}
			else
			{
				Vector2 scrollOffset = this.scrollOffset;
				bool flag2 = scrollOffset.x < this.m_LowBounds.x;
				if (flag2)
				{
					scrollOffset.x = Mathf.SmoothDamp(scrollOffset.x, this.m_LowBounds.x, ref this.m_SpringBackVelocity.x, this.elasticity, float.PositiveInfinity, this.elapsedTimeSinceLastHorizontalTouchScroll);
					bool flag3 = Mathf.Abs(this.m_SpringBackVelocity.x) < base.scaledPixelsPerPoint;
					if (flag3)
					{
						this.m_SpringBackVelocity.x = 0f;
					}
				}
				else
				{
					bool flag4 = scrollOffset.x > this.m_HighBounds.x;
					if (flag4)
					{
						scrollOffset.x = Mathf.SmoothDamp(scrollOffset.x, this.m_HighBounds.x, ref this.m_SpringBackVelocity.x, this.elasticity, float.PositiveInfinity, this.elapsedTimeSinceLastHorizontalTouchScroll);
						bool flag5 = Mathf.Abs(this.m_SpringBackVelocity.x) < base.scaledPixelsPerPoint;
						if (flag5)
						{
							this.m_SpringBackVelocity.x = 0f;
						}
					}
					else
					{
						this.m_SpringBackVelocity.x = 0f;
					}
				}
				bool flag6 = scrollOffset.y < this.m_LowBounds.y;
				if (flag6)
				{
					scrollOffset.y = Mathf.SmoothDamp(scrollOffset.y, this.m_LowBounds.y, ref this.m_SpringBackVelocity.y, this.elasticity, float.PositiveInfinity, this.elapsedTimeSinceLastVerticalTouchScroll);
					bool flag7 = Mathf.Abs(this.m_SpringBackVelocity.y) < base.scaledPixelsPerPoint;
					if (flag7)
					{
						this.m_SpringBackVelocity.y = 0f;
					}
				}
				else
				{
					bool flag8 = scrollOffset.y > this.m_HighBounds.y;
					if (flag8)
					{
						scrollOffset.y = Mathf.SmoothDamp(scrollOffset.y, this.m_HighBounds.y, ref this.m_SpringBackVelocity.y, this.elasticity, float.PositiveInfinity, this.elapsedTimeSinceLastVerticalTouchScroll);
						bool flag9 = Mathf.Abs(this.m_SpringBackVelocity.y) < base.scaledPixelsPerPoint;
						if (flag9)
						{
							this.m_SpringBackVelocity.y = 0f;
						}
					}
					else
					{
						this.m_SpringBackVelocity.y = 0f;
					}
				}
				this.scrollOffset = scrollOffset;
			}
		}

		// Token: 0x060007AD RID: 1965 RVA: 0x00023218 File Offset: 0x00021418
		internal void ApplyScrollInertia()
		{
			bool flag = this.hasInertia && this.m_Velocity != Vector2.zero;
			if (flag)
			{
				Vector2 vector = Vector2.zero;
				float num = 0f;
				while (num < this.elapsedTimeSinceLastVerticalTouchScroll)
				{
					this.m_Velocity *= Mathf.Pow(this.scrollDecelerationRate, this.k_TouchScrollInertiaBaseTimeInterval);
					num += this.k_TouchScrollInertiaBaseTimeInterval;
					vector += this.m_Velocity * this.k_TouchScrollInertiaBaseTimeInterval;
				}
				float num2 = this.elapsedTimeSinceLastVerticalTouchScroll - num;
				bool flag2 = num2 > 0f && num2 < this.k_TouchScrollInertiaBaseTimeInterval;
				if (flag2)
				{
					this.m_Velocity *= Mathf.Pow(this.scrollDecelerationRate, num2);
					vector += this.m_Velocity * num2;
				}
				float num3 = base.scaledPixelsPerPoint * this.k_ScaledPixelsPerPointMultiplier;
				bool flag3 = Mathf.Abs(this.m_Velocity.x) <= num3 || (this.touchScrollBehavior == ScrollView.TouchScrollBehavior.Elastic && (this.scrollOffset.x < this.m_LowBounds.x || this.scrollOffset.x > this.m_HighBounds.x));
				if (flag3)
				{
					this.m_Velocity.x = 0f;
				}
				bool flag4 = Mathf.Abs(this.m_Velocity.y) <= num3 || (this.touchScrollBehavior == ScrollView.TouchScrollBehavior.Elastic && (this.scrollOffset.y < this.m_LowBounds.y || this.scrollOffset.y > this.m_HighBounds.y));
				if (flag4)
				{
					this.m_Velocity.y = 0f;
				}
				this.scrollOffset += vector;
			}
			else
			{
				this.m_Velocity = Vector2.zero;
			}
		}

		// Token: 0x060007AE RID: 1966 RVA: 0x00023410 File Offset: 0x00021610
		private void PostPointerUpAnimation()
		{
			this.elapsedTimeSinceLastVerticalTouchScroll = Time.unscaledTime - this.previousVerticalTouchScrollTimeStamp;
			this.previousVerticalTouchScrollTimeStamp = Time.unscaledTime;
			this.elapsedTimeSinceLastHorizontalTouchScroll = Time.unscaledTime - this.previousHorizontalTouchScrollTimeStamp;
			this.previousHorizontalTouchScrollTimeStamp = Time.unscaledTime;
			this.ApplyScrollInertia();
			this.SpringBack();
			bool flag = this.m_SpringBackVelocity == Vector2.zero && this.m_Velocity == Vector2.zero;
			if (flag)
			{
				this.m_PostPointerUpAnimation.Pause();
				this.elapsedTimeSinceLastVerticalTouchScroll = 0f;
				this.elapsedTimeSinceLastHorizontalTouchScroll = 0f;
				this.previousVerticalTouchScrollTimeStamp = 0f;
				this.previousHorizontalTouchScrollTimeStamp = 0f;
			}
		}

		// Token: 0x060007AF RID: 1967 RVA: 0x000234CC File Offset: 0x000216CC
		private void OnPointerDown(PointerDownEvent evt)
		{
			bool flag = evt.pointerType == PointerType.mouse || !evt.isPrimary;
			if (!flag)
			{
				bool flag2 = evt.pointerId != PointerId.invalidPointerId;
				if (flag2)
				{
					this.ReleaseScrolling(evt.pointerId, evt.target);
				}
				IVisualElementScheduledItem postPointerUpAnimation = this.m_PostPointerUpAnimation;
				if (postPointerUpAnimation != null)
				{
					postPointerUpAnimation.Pause();
				}
				bool flag3 = Mathf.Abs(this.m_Velocity.x) > 10f || Mathf.Abs(this.m_Velocity.y) > 10f;
				this.m_TouchPointerMoveAllowed = true;
				this.m_StartedMoving = false;
				this.InitTouchScrolling(evt.position);
				bool flag4 = flag3;
				if (flag4)
				{
					this.contentContainer.CapturePointer(evt.pointerId);
					this.contentContainer.panel.PreventCompatibilityMouseEvents(evt.pointerId);
					evt.StopPropagation();
					this.m_TouchStoppedVelocity = true;
				}
			}
		}

		// Token: 0x060007B0 RID: 1968 RVA: 0x000235CC File Offset: 0x000217CC
		private void OnPointerMove(PointerMoveEvent evt)
		{
			bool flag = evt.pointerType == PointerType.mouse || !evt.isPrimary || !this.m_TouchPointerMoveAllowed;
			if (!flag)
			{
				bool isHandledByDraggable = evt.isHandledByDraggable;
				if (isHandledByDraggable)
				{
					this.m_PointerStartPosition = evt.position;
					this.m_StartPosition = this.scrollOffset;
				}
				else
				{
					Vector2 vector = evt.position;
					Vector2 vector2 = vector - this.m_PointerStartPosition;
					bool flag2 = this.mode == ScrollViewMode.Horizontal;
					if (flag2)
					{
						vector2.y = 0f;
					}
					else
					{
						bool flag3 = this.mode == ScrollViewMode.Vertical;
						if (flag3)
						{
							vector2.x = 0f;
						}
					}
					bool flag4 = !this.m_TouchStoppedVelocity && !this.m_StartedMoving && vector2.sqrMagnitude < 100f;
					if (!flag4)
					{
						ScrollView.TouchScrollingResult touchScrollingResult = this.ComputeTouchScrolling(evt.position);
						bool flag5 = touchScrollingResult != ScrollView.TouchScrollingResult.Forward;
						if (flag5)
						{
							evt.isHandledByDraggable = true;
							evt.StopPropagation();
							bool flag6 = !this.contentContainer.HasPointerCapture(evt.pointerId);
							if (flag6)
							{
								this.contentContainer.CapturePointer(evt.pointerId);
							}
						}
						else
						{
							this.m_Velocity = Vector2.zero;
						}
					}
				}
			}
		}

		// Token: 0x060007B1 RID: 1969 RVA: 0x0002371D File Offset: 0x0002191D
		private void OnPointerCancel(PointerCancelEvent evt)
		{
			this.ReleaseScrolling(evt.pointerId, evt.target);
		}

		// Token: 0x060007B2 RID: 1970 RVA: 0x00023734 File Offset: 0x00021934
		private void OnPointerUp(PointerUpEvent evt)
		{
			bool flag = this.ReleaseScrolling(evt.pointerId, evt.target);
			if (flag)
			{
				this.contentContainer.panel.PreventCompatibilityMouseEvents(evt.pointerId);
				evt.StopPropagation();
			}
		}

		// Token: 0x060007B3 RID: 1971 RVA: 0x00023778 File Offset: 0x00021978
		internal void InitTouchScrolling(Vector2 position)
		{
			this.m_PointerStartPosition = position;
			this.m_StartPosition = this.scrollOffset;
			this.m_Velocity = Vector2.zero;
			this.m_SpringBackVelocity = Vector2.zero;
			this.m_LowBounds = new Vector2(Mathf.Min(this.horizontalScroller.lowValue, this.horizontalScroller.highValue), Mathf.Min(this.verticalScroller.lowValue, this.verticalScroller.highValue));
			this.m_HighBounds = new Vector2(Mathf.Max(this.horizontalScroller.lowValue, this.horizontalScroller.highValue), Mathf.Max(this.verticalScroller.lowValue, this.verticalScroller.highValue));
		}

		// Token: 0x060007B4 RID: 1972 RVA: 0x00023834 File Offset: 0x00021A34
		internal ScrollView.TouchScrollingResult ComputeTouchScrolling(Vector2 position)
		{
			bool flag = this.touchScrollBehavior == ScrollView.TouchScrollBehavior.Clamped;
			Vector2 vector;
			if (flag)
			{
				vector = this.m_StartPosition - (position - this.m_PointerStartPosition);
				vector = Vector2.Max(vector, this.m_LowBounds);
				vector = Vector2.Min(vector, this.m_HighBounds);
			}
			else
			{
				bool flag2 = this.touchScrollBehavior == ScrollView.TouchScrollBehavior.Elastic;
				if (flag2)
				{
					Vector2 vector2 = position - this.m_PointerStartPosition;
					vector.x = ScrollView.ComputeElasticOffset(vector2.x, this.m_StartPosition.x, this.m_LowBounds.x, this.m_LowBounds.x - this.contentViewport.resolvedStyle.width, this.m_HighBounds.x, this.m_HighBounds.x + this.contentViewport.resolvedStyle.width);
					vector.y = ScrollView.ComputeElasticOffset(vector2.y, this.m_StartPosition.y, this.m_LowBounds.y, this.m_LowBounds.y - this.contentViewport.resolvedStyle.height, this.m_HighBounds.y, this.m_HighBounds.y + this.contentViewport.resolvedStyle.height);
					this.previousVerticalTouchScrollTimeStamp = Time.unscaledTime;
					this.previousHorizontalTouchScrollTimeStamp = Time.unscaledTime;
				}
				else
				{
					vector = this.m_StartPosition - (position - this.m_PointerStartPosition);
				}
			}
			bool flag3 = this.mode == ScrollViewMode.Vertical;
			if (flag3)
			{
				vector.x = this.m_LowBounds.x;
			}
			else
			{
				bool flag4 = this.mode == ScrollViewMode.Horizontal;
				if (flag4)
				{
					vector.y = this.m_LowBounds.y;
				}
			}
			bool flag5 = this.scrollOffset != vector;
			bool flag6 = flag5;
			ScrollView.TouchScrollingResult touchScrollingResult;
			if (flag6)
			{
				touchScrollingResult = (this.ApplyTouchScrolling(vector) ? ScrollView.TouchScrollingResult.Apply : ScrollView.TouchScrollingResult.Forward);
			}
			else
			{
				touchScrollingResult = ((this.m_StartedMoving && this.nestedInteractionKind != ScrollView.NestedInteractionKind.ForwardScrolling) ? ScrollView.TouchScrollingResult.Block : ScrollView.TouchScrollingResult.Forward);
			}
			return touchScrollingResult;
		}

		// Token: 0x060007B5 RID: 1973 RVA: 0x00023A44 File Offset: 0x00021C44
		private bool ApplyTouchScrolling(Vector2 newScrollOffset)
		{
			this.m_StartedMoving = true;
			bool hasInertia = this.hasInertia;
			if (hasInertia)
			{
				bool flag = newScrollOffset == this.m_LowBounds || newScrollOffset == this.m_HighBounds;
				if (flag)
				{
					this.m_Velocity = Vector2.zero;
					this.scrollOffset = newScrollOffset;
					return false;
				}
				bool flag2 = this.m_LastVelocityLerpTime > 0f;
				if (flag2)
				{
					float num = Time.unscaledTime - this.m_LastVelocityLerpTime;
					this.m_Velocity = Vector2.Lerp(this.m_Velocity, Vector2.zero, num * 10f);
				}
				this.m_LastVelocityLerpTime = Time.unscaledTime;
				float num2 = this.k_TouchScrollInertiaBaseTimeInterval;
				Vector2 vector = (newScrollOffset - this.scrollOffset) / num2;
				this.m_Velocity = Vector2.Lerp(this.m_Velocity, vector, num2 * 10f);
			}
			bool flag3 = this.scrollOffset != newScrollOffset;
			this.scrollOffset = newScrollOffset;
			return flag3;
		}

		// Token: 0x060007B6 RID: 1974 RVA: 0x00023B44 File Offset: 0x00021D44
		private bool ReleaseScrolling(int pointerId, IEventHandler target)
		{
			this.m_TouchStoppedVelocity = false;
			this.m_StartedMoving = false;
			this.m_TouchPointerMoveAllowed = false;
			bool flag = target != this.contentContainer || !this.contentContainer.HasPointerCapture(pointerId);
			bool flag2;
			if (flag)
			{
				flag2 = false;
			}
			else
			{
				this.previousVerticalTouchScrollTimeStamp = Time.unscaledTime;
				this.previousHorizontalTouchScrollTimeStamp = Time.unscaledTime;
				bool flag3 = this.touchScrollBehavior == ScrollView.TouchScrollBehavior.Elastic || this.hasInertia;
				if (flag3)
				{
					this.ExecuteElasticSpringAnimation();
				}
				this.contentContainer.ReleasePointer(pointerId);
				flag2 = true;
			}
			return flag2;
		}

		// Token: 0x060007B7 RID: 1975 RVA: 0x00023BD4 File Offset: 0x00021DD4
		private void ExecuteElasticSpringAnimation()
		{
			this.ComputeInitialSpringBackVelocity();
			bool flag = this.m_PostPointerUpAnimation == null;
			if (flag)
			{
				this.m_PostPointerUpAnimation = base.schedule.Execute(new Action(this.PostPointerUpAnimation)).Every(this.m_ElasticAnimationIntervalMs);
			}
			else
			{
				this.m_PostPointerUpAnimation.Pause();
				this.m_PostPointerUpAnimation.Resume();
			}
		}

		// Token: 0x060007B8 RID: 1976 RVA: 0x00023C3C File Offset: 0x00021E3C
		private void AdjustScrollers()
		{
			float num = ((this.contentContainer.boundingBox.width > 1E-30f) ? (this.contentViewport.layout.width / this.contentContainer.boundingBox.width) : 1f);
			float num2 = ((this.contentContainer.boundingBox.height > 1E-30f) ? (this.contentViewport.layout.height / this.contentContainer.boundingBox.height) : 1f);
			this.horizontalScroller.Adjust(num);
			this.verticalScroller.Adjust(num2);
		}

		// Token: 0x060007B9 RID: 1977 RVA: 0x00023CF8 File Offset: 0x00021EF8
		internal void UpdateScrollers(bool displayHorizontal, bool displayVertical)
		{
			this.AdjustScrollers();
			this.horizontalScroller.SetEnabled(this.contentContainer.boundingBox.width - this.contentViewport.layout.width > 0f);
			this.verticalScroller.SetEnabled(this.contentContainer.boundingBox.height - this.contentViewport.layout.height > 0f);
			bool flag = displayHorizontal && this.m_HorizontalScrollerVisibility != ScrollerVisibility.Hidden;
			bool flag2 = displayVertical && this.m_VerticalScrollerVisibility != ScrollerVisibility.Hidden;
			DisplayStyle displayStyle = (flag ? DisplayStyle.Flex : DisplayStyle.None);
			DisplayStyle displayStyle2 = (flag2 ? DisplayStyle.Flex : DisplayStyle.None);
			bool flag3 = displayStyle != this.horizontalScroller.style.display;
			if (flag3)
			{
				this.horizontalScroller.style.display = displayStyle;
			}
			bool flag4 = displayStyle2 != this.verticalScroller.style.display;
			if (flag4)
			{
				this.verticalScroller.style.display = displayStyle2;
			}
			this.verticalScroller.lowValue = 0f;
			this.verticalScroller.highValue = this.scrollableHeight;
			this.horizontalScroller.lowValue = 0f;
			this.horizontalScroller.highValue = this.scrollableWidth;
		}

		// Token: 0x060007BA RID: 1978 RVA: 0x00023E78 File Offset: 0x00022078
		private void OnScrollersGeometryChanged(GeometryChangedEvent evt)
		{
			bool flag = evt.oldRect.size == evt.newRect.size;
			if (!flag)
			{
				bool flag2 = this.needsHorizontal && this.m_HorizontalScrollerVisibility != ScrollerVisibility.Hidden;
				bool flag3 = flag2;
				if (flag3)
				{
					this.horizontalScroller.style.marginRight = this.verticalScroller.layout.width;
				}
				this.AdjustScrollers();
			}
		}

		// Token: 0x060007BB RID: 1979 RVA: 0x00023F00 File Offset: 0x00022100
		private void OnScrollWheel(WheelEvent evt)
		{
			bool flag = false;
			bool flag2 = this.mode != ScrollViewMode.Horizontal && this.contentContainer.boundingBox.height - base.layout.height > 0f;
			bool flag3 = this.mode != ScrollViewMode.Vertical && this.contentContainer.boundingBox.width - base.layout.width > 0f;
			float num = ((flag3 && !flag2) ? evt.delta.y : evt.delta.x);
			float num2 = (this.m_MouseWheelScrollSizeIsInline ? this.mouseWheelScrollSize : this.m_SingleLineHeight);
			bool flag4 = flag2;
			if (flag4)
			{
				float value = this.verticalScroller.value;
				this.verticalScroller.value += evt.delta.y * ((this.verticalScroller.lowValue < this.verticalScroller.highValue) ? 1f : (-1f)) * num2;
				bool flag5 = this.nestedInteractionKind == ScrollView.NestedInteractionKind.StopScrolling || !Mathf.Approximately(this.verticalScroller.value, value);
				if (flag5)
				{
					evt.StopPropagation();
					flag = true;
				}
			}
			bool flag6 = flag3;
			if (flag6)
			{
				float value2 = this.horizontalScroller.value;
				this.horizontalScroller.value += num * ((this.horizontalScroller.lowValue < this.horizontalScroller.highValue) ? 1f : (-1f)) * num2;
				bool flag7 = this.nestedInteractionKind == ScrollView.NestedInteractionKind.StopScrolling || !Mathf.Approximately(this.horizontalScroller.value, value2);
				if (flag7)
				{
					evt.StopPropagation();
					flag = true;
				}
			}
			bool flag8 = flag;
			if (flag8)
			{
				this.UpdateElasticBehaviour();
				this.UpdateContentViewTransform();
			}
		}

		// Token: 0x060007BC RID: 1980 RVA: 0x000240E2 File Offset: 0x000222E2
		private void OnRootCustomStyleResolved(CustomStyleResolvedEvent evt)
		{
			this.ReadSingleLineHeight();
		}

		// Token: 0x060007BD RID: 1981 RVA: 0x000240EC File Offset: 0x000222EC
		private void OnRootPointerUp(PointerUpEvent evt)
		{
			this.m_TouchPointerMoveAllowed = false;
		}

		// Token: 0x060007BE RID: 1982 RVA: 0x000240F8 File Offset: 0x000222F8
		private void ReadSingleLineHeight()
		{
			VisualElement attachedRootVisualContainer = this.m_AttachedRootVisualContainer;
			StylePropertyValue stylePropertyValue;
			bool flag = ((attachedRootVisualContainer != null) ? attachedRootVisualContainer.computedStyle.customProperties : null) != null && this.m_AttachedRootVisualContainer.computedStyle.customProperties.TryGetValue("--unity-metrics-single_line-height", out stylePropertyValue);
			if (flag)
			{
				Dimension dimension;
				bool flag2 = stylePropertyValue.sheet.TryReadDimension(stylePropertyValue.handle, out dimension);
				if (flag2)
				{
					this.m_SingleLineHeight = dimension.value;
				}
			}
			else
			{
				this.m_SingleLineHeight = UIElementsUtility.singleLineHeight;
			}
		}

		// Token: 0x060007BF RID: 1983 RVA: 0x00024178 File Offset: 0x00022378
		private void UpdateElasticBehaviour()
		{
			bool flag = this.touchScrollBehavior == ScrollView.TouchScrollBehavior.Elastic;
			if (flag)
			{
				this.m_LowBounds = new Vector2(Mathf.Min(this.horizontalScroller.lowValue, this.horizontalScroller.highValue), Mathf.Min(this.verticalScroller.lowValue, this.verticalScroller.highValue));
				this.m_HighBounds = new Vector2(Mathf.Max(this.horizontalScroller.lowValue, this.horizontalScroller.highValue), Mathf.Max(this.verticalScroller.lowValue, this.verticalScroller.highValue));
				this.ExecuteElasticSpringAnimation();
			}
		}

		// Token: 0x0400041B RID: 1051
		private int m_FirstLayoutPass = -1;

		// Token: 0x0400041C RID: 1052
		private ScrollerVisibility m_HorizontalScrollerVisibility;

		// Token: 0x0400041D RID: 1053
		private ScrollerVisibility m_VerticalScrollerVisibility;

		// Token: 0x0400041E RID: 1054
		private VisualElement m_AttachedRootVisualContainer;

		// Token: 0x0400041F RID: 1055
		private float m_SingleLineHeight = UIElementsUtility.singleLineHeight;

		// Token: 0x04000420 RID: 1056
		internal bool m_MouseWheelScrollSizeIsInline;

		// Token: 0x04000421 RID: 1057
		private float m_HorizontalPageSize;

		// Token: 0x04000422 RID: 1058
		private float m_VerticalPageSize;

		// Token: 0x04000423 RID: 1059
		private float m_MouseWheelScrollSize = 18f;

		// Token: 0x04000424 RID: 1060
		private static readonly float k_DefaultScrollDecelerationRate = 0.135f;

		// Token: 0x04000425 RID: 1061
		private float m_ScrollDecelerationRate = ScrollView.k_DefaultScrollDecelerationRate;

		// Token: 0x04000426 RID: 1062
		private float k_ScaledPixelsPerPointMultiplier = 10f;

		// Token: 0x04000427 RID: 1063
		private float k_TouchScrollInertiaBaseTimeInterval = 0.004167f;

		// Token: 0x04000428 RID: 1064
		private static readonly float k_DefaultElasticity = 0.1f;

		// Token: 0x04000429 RID: 1065
		private float m_Elasticity = ScrollView.k_DefaultElasticity;

		// Token: 0x0400042A RID: 1066
		private ScrollView.TouchScrollBehavior m_TouchScrollBehavior;

		// Token: 0x0400042B RID: 1067
		private ScrollView.NestedInteractionKind m_NestedInteractionKind;

		// Token: 0x0400042C RID: 1068
		private static readonly long k_DefaultElasticAnimationInterval = 16L;

		// Token: 0x0400042D RID: 1069
		private long m_ElasticAnimationIntervalMs = ScrollView.k_DefaultElasticAnimationInterval;

		// Token: 0x04000431 RID: 1073
		private VisualElement m_ContentContainer;

		// Token: 0x04000432 RID: 1074
		private VisualElement m_ContentAndVerticalScrollContainer;

		// Token: 0x04000433 RID: 1075
		private float previousVerticalTouchScrollTimeStamp = 0f;

		// Token: 0x04000434 RID: 1076
		private float previousHorizontalTouchScrollTimeStamp = 0f;

		// Token: 0x04000435 RID: 1077
		private float elapsedTimeSinceLastVerticalTouchScroll = 0f;

		// Token: 0x04000436 RID: 1078
		private float elapsedTimeSinceLastHorizontalTouchScroll = 0f;

		// Token: 0x04000437 RID: 1079
		public static readonly string ussClassName = "unity-scroll-view";

		// Token: 0x04000438 RID: 1080
		public static readonly string viewportUssClassName = ScrollView.ussClassName + "__content-viewport";

		// Token: 0x04000439 RID: 1081
		public static readonly string horizontalVariantViewportUssClassName = ScrollView.viewportUssClassName + "--horizontal";

		// Token: 0x0400043A RID: 1082
		public static readonly string verticalVariantViewportUssClassName = ScrollView.viewportUssClassName + "--vertical";

		// Token: 0x0400043B RID: 1083
		public static readonly string verticalHorizontalVariantViewportUssClassName = ScrollView.viewportUssClassName + "--vertical-horizontal";

		// Token: 0x0400043C RID: 1084
		public static readonly string contentAndVerticalScrollUssClassName = ScrollView.ussClassName + "__content-and-vertical-scroll-container";

		// Token: 0x0400043D RID: 1085
		public static readonly string contentUssClassName = ScrollView.ussClassName + "__content-container";

		// Token: 0x0400043E RID: 1086
		public static readonly string horizontalVariantContentUssClassName = ScrollView.contentUssClassName + "--horizontal";

		// Token: 0x0400043F RID: 1087
		public static readonly string verticalVariantContentUssClassName = ScrollView.contentUssClassName + "--vertical";

		// Token: 0x04000440 RID: 1088
		public static readonly string verticalHorizontalVariantContentUssClassName = ScrollView.contentUssClassName + "--vertical-horizontal";

		// Token: 0x04000441 RID: 1089
		public static readonly string hScrollerUssClassName = ScrollView.ussClassName + "__horizontal-scroller";

		// Token: 0x04000442 RID: 1090
		public static readonly string vScrollerUssClassName = ScrollView.ussClassName + "__vertical-scroller";

		// Token: 0x04000443 RID: 1091
		public static readonly string horizontalVariantUssClassName = ScrollView.ussClassName + "--horizontal";

		// Token: 0x04000444 RID: 1092
		public static readonly string verticalVariantUssClassName = ScrollView.ussClassName + "--vertical";

		// Token: 0x04000445 RID: 1093
		public static readonly string verticalHorizontalVariantUssClassName = ScrollView.ussClassName + "--vertical-horizontal";

		// Token: 0x04000446 RID: 1094
		public static readonly string scrollVariantUssClassName = ScrollView.ussClassName + "--scroll";

		// Token: 0x04000447 RID: 1095
		private ScrollViewMode m_Mode;

		// Token: 0x04000448 RID: 1096
		private IVisualElementScheduledItem m_ScheduledLayoutPassResetItem;

		// Token: 0x04000449 RID: 1097
		private Vector2 m_StartPosition;

		// Token: 0x0400044A RID: 1098
		private Vector2 m_PointerStartPosition;

		// Token: 0x0400044B RID: 1099
		private Vector2 m_Velocity;

		// Token: 0x0400044C RID: 1100
		private Vector2 m_SpringBackVelocity;

		// Token: 0x0400044D RID: 1101
		private Vector2 m_LowBounds;

		// Token: 0x0400044E RID: 1102
		private Vector2 m_HighBounds;

		// Token: 0x0400044F RID: 1103
		private float m_LastVelocityLerpTime;

		// Token: 0x04000450 RID: 1104
		private bool m_StartedMoving;

		// Token: 0x04000451 RID: 1105
		private bool m_TouchPointerMoveAllowed;

		// Token: 0x04000452 RID: 1106
		private bool m_TouchStoppedVelocity;

		// Token: 0x04000453 RID: 1107
		private VisualElement m_CapturedTarget;

		// Token: 0x04000454 RID: 1108
		private EventCallback<PointerMoveEvent> m_CapturedTargetPointerMoveCallback;

		// Token: 0x04000455 RID: 1109
		private EventCallback<PointerUpEvent> m_CapturedTargetPointerUpCallback;

		// Token: 0x04000456 RID: 1110
		internal IVisualElementScheduledItem m_PostPointerUpAnimation;

		// Token: 0x0200010C RID: 268
		public new class UxmlFactory : UxmlFactory<ScrollView, ScrollView.UxmlTraits>
		{
		}

		// Token: 0x0200010D RID: 269
		public new class UxmlTraits : VisualElement.UxmlTraits
		{
			// Token: 0x060007C4 RID: 1988 RVA: 0x000243D0 File Offset: 0x000225D0
			public override void Init(VisualElement ve, IUxmlAttributes bag, CreationContext cc)
			{
				base.Init(ve, bag, cc);
				ScrollView scrollView = (ScrollView)ve;
				scrollView.mode = this.m_ScrollViewMode.GetValueFromBag(bag, cc);
				ScrollerVisibility scrollerVisibility = ScrollerVisibility.Auto;
				bool flag = this.m_HorizontalScrollerVisibility.TryGetValueFromBag(bag, cc, ref scrollerVisibility);
				if (flag)
				{
					scrollView.horizontalScrollerVisibility = scrollerVisibility;
				}
				else
				{
					scrollView.showHorizontal = this.m_ShowHorizontal.GetValueFromBag(bag, cc);
				}
				ScrollerVisibility scrollerVisibility2 = ScrollerVisibility.Auto;
				bool flag2 = this.m_VerticalScrollerVisibility.TryGetValueFromBag(bag, cc, ref scrollerVisibility2);
				if (flag2)
				{
					scrollView.verticalScrollerVisibility = scrollerVisibility2;
				}
				else
				{
					scrollView.showVertical = this.m_ShowVertical.GetValueFromBag(bag, cc);
				}
				scrollView.nestedInteractionKind = this.m_NestedInteractionKind.GetValueFromBag(bag, cc);
				scrollView.horizontalPageSize = this.m_HorizontalPageSize.GetValueFromBag(bag, cc);
				scrollView.verticalPageSize = this.m_VerticalPageSize.GetValueFromBag(bag, cc);
				scrollView.mouseWheelScrollSize = this.m_MouseWheelScrollSize.GetValueFromBag(bag, cc);
				scrollView.scrollDecelerationRate = this.m_ScrollDecelerationRate.GetValueFromBag(bag, cc);
				scrollView.touchScrollBehavior = this.m_TouchScrollBehavior.GetValueFromBag(bag, cc);
				scrollView.elasticity = this.m_Elasticity.GetValueFromBag(bag, cc);
				scrollView.elasticAnimationIntervalMs = this.m_ElasticAnimationIntervalMs.GetValueFromBag(bag, cc);
			}

			// Token: 0x04000457 RID: 1111
			private UxmlEnumAttributeDescription<ScrollViewMode> m_ScrollViewMode = new UxmlEnumAttributeDescription<ScrollViewMode>
			{
				name = "mode",
				defaultValue = ScrollViewMode.Vertical
			};

			// Token: 0x04000458 RID: 1112
			private UxmlEnumAttributeDescription<ScrollView.NestedInteractionKind> m_NestedInteractionKind = new UxmlEnumAttributeDescription<ScrollView.NestedInteractionKind>
			{
				name = "nested-interaction-kind",
				defaultValue = ScrollView.NestedInteractionKind.Default
			};

			// Token: 0x04000459 RID: 1113
			private UxmlBoolAttributeDescription m_ShowHorizontal = new UxmlBoolAttributeDescription
			{
				name = "show-horizontal-scroller"
			};

			// Token: 0x0400045A RID: 1114
			private UxmlBoolAttributeDescription m_ShowVertical = new UxmlBoolAttributeDescription
			{
				name = "show-vertical-scroller"
			};

			// Token: 0x0400045B RID: 1115
			private UxmlEnumAttributeDescription<ScrollerVisibility> m_HorizontalScrollerVisibility = new UxmlEnumAttributeDescription<ScrollerVisibility>
			{
				name = "horizontal-scroller-visibility"
			};

			// Token: 0x0400045C RID: 1116
			private UxmlEnumAttributeDescription<ScrollerVisibility> m_VerticalScrollerVisibility = new UxmlEnumAttributeDescription<ScrollerVisibility>
			{
				name = "vertical-scroller-visibility"
			};

			// Token: 0x0400045D RID: 1117
			private UxmlFloatAttributeDescription m_HorizontalPageSize = new UxmlFloatAttributeDescription
			{
				name = "horizontal-page-size",
				defaultValue = -1f
			};

			// Token: 0x0400045E RID: 1118
			private UxmlFloatAttributeDescription m_VerticalPageSize = new UxmlFloatAttributeDescription
			{
				name = "vertical-page-size",
				defaultValue = -1f
			};

			// Token: 0x0400045F RID: 1119
			private UxmlFloatAttributeDescription m_MouseWheelScrollSize = new UxmlFloatAttributeDescription
			{
				name = "mouse-wheel-scroll-size",
				defaultValue = 18f
			};

			// Token: 0x04000460 RID: 1120
			private UxmlEnumAttributeDescription<ScrollView.TouchScrollBehavior> m_TouchScrollBehavior = new UxmlEnumAttributeDescription<ScrollView.TouchScrollBehavior>
			{
				name = "touch-scroll-type",
				defaultValue = ScrollView.TouchScrollBehavior.Clamped
			};

			// Token: 0x04000461 RID: 1121
			private UxmlFloatAttributeDescription m_ScrollDecelerationRate = new UxmlFloatAttributeDescription
			{
				name = "scroll-deceleration-rate",
				defaultValue = ScrollView.k_DefaultScrollDecelerationRate
			};

			// Token: 0x04000462 RID: 1122
			private UxmlFloatAttributeDescription m_Elasticity = new UxmlFloatAttributeDescription
			{
				name = "elasticity",
				defaultValue = ScrollView.k_DefaultElasticity
			};

			// Token: 0x04000463 RID: 1123
			private UxmlLongAttributeDescription m_ElasticAnimationIntervalMs = new UxmlLongAttributeDescription
			{
				name = "elastic-animation-interval-ms",
				defaultValue = ScrollView.k_DefaultElasticAnimationInterval
			};
		}

		// Token: 0x0200010E RID: 270
		public enum TouchScrollBehavior
		{
			// Token: 0x04000465 RID: 1125
			Unrestricted,
			// Token: 0x04000466 RID: 1126
			Elastic,
			// Token: 0x04000467 RID: 1127
			Clamped
		}

		// Token: 0x0200010F RID: 271
		public enum NestedInteractionKind
		{
			// Token: 0x04000469 RID: 1129
			Default,
			// Token: 0x0400046A RID: 1130
			StopScrolling,
			// Token: 0x0400046B RID: 1131
			ForwardScrolling
		}

		// Token: 0x02000110 RID: 272
		internal enum TouchScrollingResult
		{
			// Token: 0x0400046D RID: 1133
			Apply,
			// Token: 0x0400046E RID: 1134
			Forward,
			// Token: 0x0400046F RID: 1135
			Block
		}
	}
}
