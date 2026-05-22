using System;

namespace UnityEngine.UIElements
{
	// Token: 0x02000126 RID: 294
	public class TwoPaneSplitView : VisualElement
	{
		// Token: 0x17000197 RID: 407
		// (get) Token: 0x06000835 RID: 2101 RVA: 0x00025EFC File Offset: 0x000240FC
		public VisualElement fixedPane
		{
			get
			{
				return this.m_FixedPane;
			}
		}

		// Token: 0x17000198 RID: 408
		// (get) Token: 0x06000836 RID: 2102 RVA: 0x00025F04 File Offset: 0x00024104
		public VisualElement flexedPane
		{
			get
			{
				return this.m_FlexedPane;
			}
		}

		// Token: 0x17000199 RID: 409
		// (get) Token: 0x06000837 RID: 2103 RVA: 0x00025F0C File Offset: 0x0002410C
		internal VisualElement dragLine
		{
			get
			{
				return this.m_DragLine;
			}
		}

		// Token: 0x1700019A RID: 410
		// (get) Token: 0x06000838 RID: 2104 RVA: 0x00025F14 File Offset: 0x00024114
		public int fixedPaneIndex
		{
			get
			{
				return this.m_FixedPaneIndex;
			}
		}

		// Token: 0x1700019B RID: 411
		// (get) Token: 0x06000839 RID: 2105 RVA: 0x00025F1C File Offset: 0x0002411C
		public TwoPaneSplitViewOrientation orientation
		{
			get
			{
				return this.m_Orientation;
			}
		}

		// Token: 0x1700019C RID: 412
		// (get) Token: 0x0600083A RID: 2106 RVA: 0x00025F24 File Offset: 0x00024124
		// (set) Token: 0x0600083B RID: 2107 RVA: 0x00025F44 File Offset: 0x00024144
		internal float fixedPaneDimension
		{
			get
			{
				return string.IsNullOrEmpty(base.viewDataKey) ? this.m_FixedPaneInitialDimension : this.m_FixedPaneDimension;
			}
			set
			{
				bool flag = value == this.m_FixedPaneDimension;
				if (!flag)
				{
					this.m_FixedPaneDimension = value;
					base.SaveViewData();
				}
			}
		}

		// Token: 0x0600083C RID: 2108 RVA: 0x00025F70 File Offset: 0x00024170
		public TwoPaneSplitView()
		{
			base.AddToClassList(TwoPaneSplitView.s_UssClassName);
			this.m_Content = new VisualElement();
			this.m_Content.name = "unity-content-container";
			this.m_Content.AddToClassList(TwoPaneSplitView.s_ContentContainerClassName);
			base.hierarchy.Add(this.m_Content);
			this.m_DragLineAnchor = new VisualElement();
			this.m_DragLineAnchor.name = "unity-dragline-anchor";
			this.m_DragLineAnchor.AddToClassList(TwoPaneSplitView.s_HandleDragLineAnchorClassName);
			base.hierarchy.Add(this.m_DragLineAnchor);
			this.m_DragLine = new VisualElement();
			this.m_DragLine.name = "unity-dragline";
			this.m_DragLine.AddToClassList(TwoPaneSplitView.s_HandleDragLineClassName);
			this.m_DragLineAnchor.Add(this.m_DragLine);
		}

		// Token: 0x0600083D RID: 2109 RVA: 0x00026068 File Offset: 0x00024268
		public void CollapseChild(int index)
		{
			bool flag = index != 0 && index != 1;
			if (!flag)
			{
				bool flag2 = this.m_LeftPane == null;
				if (flag2)
				{
					this.m_CollapseChildCalledBeforeSetupComplete = true;
					this.m_CollapsedChildIndex = index;
				}
				else
				{
					this.m_DragLine.style.display = DisplayStyle.None;
					this.m_DragLineAnchor.style.display = DisplayStyle.None;
					bool flag3 = index == 0;
					if (flag3)
					{
						this.m_RightPane.style.width = StyleKeyword.Initial;
						this.m_RightPane.style.height = StyleKeyword.Initial;
						this.m_RightPane.style.flexGrow = 1f;
						this.m_LeftPane.style.display = DisplayStyle.None;
					}
					else
					{
						this.m_LeftPane.style.width = StyleKeyword.Initial;
						this.m_LeftPane.style.height = StyleKeyword.Initial;
						this.m_LeftPane.style.flexGrow = 1f;
						this.m_RightPane.style.display = DisplayStyle.None;
					}
					this.m_CollapseMode = true;
				}
			}
		}

		// Token: 0x0600083E RID: 2110 RVA: 0x000261B0 File Offset: 0x000243B0
		internal void Init(int fixedPaneIndex, float fixedPaneInitialDimension, TwoPaneSplitViewOrientation orientation)
		{
			this.m_Orientation = orientation;
			this.m_FixedPaneIndex = fixedPaneIndex;
			this.m_FixedPaneInitialDimension = fixedPaneInitialDimension;
			this.m_Content.RemoveFromClassList(TwoPaneSplitView.s_HorizontalClassName);
			this.m_Content.RemoveFromClassList(TwoPaneSplitView.s_VerticalClassName);
			bool flag = this.m_Orientation == TwoPaneSplitViewOrientation.Horizontal;
			if (flag)
			{
				this.m_Content.AddToClassList(TwoPaneSplitView.s_HorizontalClassName);
			}
			else
			{
				this.m_Content.AddToClassList(TwoPaneSplitView.s_VerticalClassName);
			}
			this.m_DragLineAnchor.RemoveFromClassList(TwoPaneSplitView.s_HandleDragLineAnchorHorizontalClassName);
			this.m_DragLineAnchor.RemoveFromClassList(TwoPaneSplitView.s_HandleDragLineAnchorVerticalClassName);
			bool flag2 = this.m_Orientation == TwoPaneSplitViewOrientation.Horizontal;
			if (flag2)
			{
				this.m_DragLineAnchor.AddToClassList(TwoPaneSplitView.s_HandleDragLineAnchorHorizontalClassName);
			}
			else
			{
				this.m_DragLineAnchor.AddToClassList(TwoPaneSplitView.s_HandleDragLineAnchorVerticalClassName);
			}
			this.m_DragLine.RemoveFromClassList(TwoPaneSplitView.s_HandleDragLineHorizontalClassName);
			this.m_DragLine.RemoveFromClassList(TwoPaneSplitView.s_HandleDragLineVerticalClassName);
			bool flag3 = this.m_Orientation == TwoPaneSplitViewOrientation.Horizontal;
			if (flag3)
			{
				this.m_DragLine.AddToClassList(TwoPaneSplitView.s_HandleDragLineHorizontalClassName);
			}
			else
			{
				this.m_DragLine.AddToClassList(TwoPaneSplitView.s_HandleDragLineVerticalClassName);
			}
			bool flag4 = this.m_Resizer != null;
			if (flag4)
			{
				this.m_DragLineAnchor.RemoveManipulator(this.m_Resizer);
				this.m_Resizer = null;
			}
			bool flag5 = this.m_Content.childCount != 2;
			if (flag5)
			{
				base.RegisterCallback<GeometryChangedEvent>(new EventCallback<GeometryChangedEvent>(this.OnPostDisplaySetup), TrickleDown.NoTrickleDown);
			}
			else
			{
				this.PostDisplaySetup();
			}
			this.m_DragLineAnchor.RegisterCallback<GeometryChangedEvent>(new EventCallback<GeometryChangedEvent>(this.OnAnchorPostDisplaySetup), TrickleDown.NoTrickleDown);
		}

		// Token: 0x0600083F RID: 2111 RVA: 0x00026344 File Offset: 0x00024544
		private void OnPostDisplaySetup(GeometryChangedEvent evt)
		{
			bool flag = this.m_Content.childCount != 2;
			if (flag)
			{
				Debug.LogError("TwoPaneSplitView needs exactly 2 children.");
			}
			else
			{
				this.PostDisplaySetup();
				bool collapseChildCalledBeforeSetupComplete = this.m_CollapseChildCalledBeforeSetupComplete;
				if (collapseChildCalledBeforeSetupComplete)
				{
					this.CollapseChild(this.m_CollapsedChildIndex);
					this.m_CollapseChildCalledBeforeSetupComplete = false;
				}
				base.UnregisterCallback<GeometryChangedEvent>(new EventCallback<GeometryChangedEvent>(this.OnPostDisplaySetup), TrickleDown.NoTrickleDown);
				this.ReplacePanesBasedOnAnchor();
			}
		}

		// Token: 0x06000840 RID: 2112 RVA: 0x000263B8 File Offset: 0x000245B8
		private void ReplacePanesBasedOnAnchor()
		{
			bool flag = this.m_Orientation == TwoPaneSplitViewOrientation.Horizontal;
			if (flag)
			{
				this.m_RightPane.style.left = this.m_DragLineAnchor.worldBound.width;
			}
			else
			{
				this.m_RightPane.style.top = this.m_DragLineAnchor.worldBound.height;
			}
		}

		// Token: 0x06000841 RID: 2113 RVA: 0x00026428 File Offset: 0x00024628
		private void OnAnchorPostDisplaySetup(GeometryChangedEvent evt)
		{
			bool flag = Mathf.Approximately(evt.newRect.width, evt.oldRect.width) && Mathf.Approximately(evt.newRect.height, evt.oldRect.height);
			if (!flag)
			{
				this.IdentifyLeftAndRightPane();
				this.ReplacePanesBasedOnAnchor();
			}
		}

		// Token: 0x06000842 RID: 2114 RVA: 0x00026494 File Offset: 0x00024694
		private void IdentifyLeftAndRightPane()
		{
			this.m_LeftPane = this.m_Content[0];
			bool flag = this.m_FixedPaneIndex == 0;
			if (flag)
			{
				this.m_FixedPane = this.m_LeftPane;
			}
			else
			{
				this.m_FlexedPane = this.m_LeftPane;
			}
			this.m_RightPane = this.m_Content[1];
			bool flag2 = this.m_FixedPaneIndex == 1;
			if (flag2)
			{
				this.m_FixedPane = this.m_RightPane;
			}
			else
			{
				this.m_FlexedPane = this.m_RightPane;
			}
		}

		// Token: 0x06000843 RID: 2115 RVA: 0x00026514 File Offset: 0x00024714
		private void PostDisplaySetup()
		{
			bool flag = this.m_Content.childCount != 2;
			if (flag)
			{
				Debug.LogError("TwoPaneSplitView needs exactly 2 children.");
			}
			else
			{
				this.m_DragLineAnchor.UnregisterCallback<GeometryChangedEvent>(new EventCallback<GeometryChangedEvent>(this.OnAnchorPostDisplaySetup), TrickleDown.NoTrickleDown);
				bool flag2 = this.fixedPaneDimension < 0f;
				if (flag2)
				{
					this.fixedPaneDimension = this.m_FixedPaneInitialDimension;
				}
				float fixedPaneDimension = this.fixedPaneDimension;
				this.IdentifyLeftAndRightPane();
				this.m_FixedPane.style.flexBasis = StyleKeyword.Null;
				this.m_FixedPane.style.flexShrink = StyleKeyword.Null;
				this.m_FixedPane.style.flexGrow = StyleKeyword.Null;
				this.m_FlexedPane.style.flexGrow = StyleKeyword.Null;
				this.m_FlexedPane.style.flexShrink = StyleKeyword.Null;
				this.m_FlexedPane.style.flexBasis = StyleKeyword.Null;
				this.m_FixedPane.style.width = StyleKeyword.Null;
				this.m_FixedPane.style.height = StyleKeyword.Null;
				this.m_FlexedPane.style.width = StyleKeyword.Null;
				this.m_FlexedPane.style.height = StyleKeyword.Null;
				bool flag3 = this.m_Orientation == TwoPaneSplitViewOrientation.Horizontal;
				if (flag3)
				{
					this.m_FixedPane.style.width = fixedPaneDimension;
					this.m_FixedPane.style.height = StyleKeyword.Null;
				}
				else
				{
					this.m_FixedPane.style.width = StyleKeyword.Null;
					this.m_FixedPane.style.height = fixedPaneDimension;
				}
				this.m_FixedPane.style.flexShrink = 0f;
				this.m_FixedPane.style.flexGrow = 0f;
				this.m_FlexedPane.style.flexGrow = 1f;
				this.m_FlexedPane.style.flexShrink = 0f;
				this.m_FlexedPane.style.flexBasis = 0f;
				this.m_DragLineAnchor.style.left = 0f;
				this.m_DragLineAnchor.style.top = 0f;
				bool flag4 = this.m_Orientation == TwoPaneSplitViewOrientation.Horizontal;
				if (flag4)
				{
					float num = this.m_FixedPane.resolvedStyle.marginLeft + this.m_FixedPane.resolvedStyle.marginRight;
					bool flag5 = this.m_FixedPaneIndex == 0;
					if (flag5)
					{
						this.m_DragLineAnchor.style.left = num + fixedPaneDimension;
					}
					else
					{
						this.m_DragLineAnchor.style.left = base.resolvedStyle.width - num - fixedPaneDimension - this.m_DragLineAnchor.resolvedStyle.width;
					}
				}
				else
				{
					float num2 = this.m_FixedPane.resolvedStyle.marginTop + this.m_FixedPane.resolvedStyle.marginBottom;
					bool flag6 = this.m_FixedPaneIndex == 0;
					if (flag6)
					{
						this.m_DragLineAnchor.style.top = num2 + fixedPaneDimension;
					}
					else
					{
						this.m_DragLineAnchor.style.top = base.resolvedStyle.height - num2 - fixedPaneDimension - this.m_DragLineAnchor.resolvedStyle.height;
					}
				}
				bool flag7 = this.m_FixedPaneIndex == 0;
				int num3;
				if (flag7)
				{
					num3 = 1;
				}
				else
				{
					num3 = -1;
				}
				bool flag8 = this.m_Resizer != null;
				if (flag8)
				{
					this.m_DragLineAnchor.RemoveManipulator(this.m_Resizer);
				}
				this.m_Resizer = new TwoPaneSplitViewResizer(this, num3);
				this.m_DragLineAnchor.AddManipulator(this.m_Resizer);
				base.RegisterCallback<GeometryChangedEvent>(new EventCallback<GeometryChangedEvent>(this.OnSizeChange), TrickleDown.NoTrickleDown);
				this.m_DragLineAnchor.RegisterCallback<GeometryChangedEvent>(new EventCallback<GeometryChangedEvent>(this.OnAnchorPostDisplaySetup), TrickleDown.NoTrickleDown);
			}
		}

		// Token: 0x06000844 RID: 2116 RVA: 0x0002694A File Offset: 0x00024B4A
		private void OnSizeChange(GeometryChangedEvent evt)
		{
			this.UpdateLayout(true, true);
		}

		// Token: 0x06000845 RID: 2117 RVA: 0x00026958 File Offset: 0x00024B58
		private void UpdateLayout(bool updateFixedPane, bool updateDragLine)
		{
			bool collapseMode = this.m_CollapseMode;
			if (!collapseMode)
			{
				bool flag = base.resolvedStyle.display == DisplayStyle.None || base.resolvedStyle.visibility == Visibility.Hidden;
				if (!flag)
				{
					float num = base.resolvedStyle.width;
					float num2 = this.m_FixedPane.resolvedStyle.width;
					float num3 = this.m_FixedPane.resolvedStyle.marginLeft + this.m_FixedPane.resolvedStyle.marginRight;
					float num4 = this.m_FixedPane.resolvedStyle.minWidth.value;
					float num5 = this.m_FlexedPane.resolvedStyle.marginLeft + this.m_FlexedPane.resolvedStyle.marginRight;
					float num6 = this.m_FlexedPane.resolvedStyle.minWidth.value;
					bool flag2 = this.m_Orientation == TwoPaneSplitViewOrientation.Vertical;
					if (flag2)
					{
						num = base.resolvedStyle.height;
						num2 = this.m_FixedPane.resolvedStyle.height;
						num3 = this.m_FixedPane.resolvedStyle.marginTop + this.m_FixedPane.resolvedStyle.marginBottom;
						num4 = this.m_FixedPane.resolvedStyle.minHeight.value;
						num5 = this.m_FlexedPane.resolvedStyle.marginTop + this.m_FlexedPane.resolvedStyle.marginBottom;
						num6 = this.m_FlexedPane.resolvedStyle.minHeight.value;
					}
					bool flag3 = num >= num2 + num3 + num6 + num5;
					if (flag3)
					{
						if (updateDragLine)
						{
							this.SetDragLineOffset((this.m_FixedPaneIndex == 0) ? (num2 + num3) : (num - num2 - num3));
						}
					}
					else
					{
						bool flag4 = num >= num4 + num3 + num6 + num5;
						if (flag4)
						{
							float num7 = num - num6 - num5 - num3;
							float num8 = ((this.m_Orientation == TwoPaneSplitViewOrientation.Horizontal) ? Math.Abs(this.m_DragLineAnchor.worldBound.width - (this.m_DragLine.resolvedStyle.width - Math.Abs(this.m_DragLine.resolvedStyle.left))) : Math.Abs(this.m_DragLineAnchor.worldBound.height - (this.m_DragLine.resolvedStyle.height - Math.Abs(this.m_DragLine.resolvedStyle.top))));
							num7 -= num8;
							if (updateFixedPane)
							{
								this.SetFixedPaneDimension(num7);
							}
							if (updateDragLine)
							{
								this.SetDragLineOffset((this.m_FixedPaneIndex == 0) ? (num7 + num3 + num8) : (num6 + num5));
							}
						}
						else
						{
							if (updateFixedPane)
							{
								this.SetFixedPaneDimension(num4);
							}
							if (updateDragLine)
							{
								this.SetDragLineOffset((this.m_FixedPaneIndex == 0) ? (num4 + num3) : (num6 + num5));
							}
						}
					}
				}
			}
		}

		// Token: 0x1700019D RID: 413
		// (get) Token: 0x06000846 RID: 2118 RVA: 0x00026C48 File Offset: 0x00024E48
		public override VisualElement contentContainer
		{
			get
			{
				return this.m_Content;
			}
		}

		// Token: 0x06000847 RID: 2119 RVA: 0x00026C60 File Offset: 0x00024E60
		internal override void OnViewDataReady()
		{
			base.OnViewDataReady();
			string fullHierarchicalViewDataKey = base.GetFullHierarchicalViewDataKey();
			base.OverwriteFromViewData(this, fullHierarchicalViewDataKey);
			this.PostDisplaySetup();
		}

		// Token: 0x06000848 RID: 2120 RVA: 0x00026C8C File Offset: 0x00024E8C
		private void SetDragLineOffset(float offset)
		{
			bool flag = this.m_Orientation == TwoPaneSplitViewOrientation.Horizontal;
			if (flag)
			{
				this.m_DragLineAnchor.style.left = offset;
			}
			else
			{
				this.m_DragLineAnchor.style.top = offset;
			}
		}

		// Token: 0x06000849 RID: 2121 RVA: 0x00026CD8 File Offset: 0x00024ED8
		private void SetFixedPaneDimension(float dimension)
		{
			bool flag = this.m_Orientation == TwoPaneSplitViewOrientation.Horizontal;
			if (flag)
			{
				this.m_FixedPane.style.width = dimension;
			}
			else
			{
				this.m_FixedPane.style.height = dimension;
			}
		}

		// Token: 0x040004A3 RID: 1187
		private static readonly string s_UssClassName = "unity-two-pane-split-view";

		// Token: 0x040004A4 RID: 1188
		private static readonly string s_ContentContainerClassName = "unity-two-pane-split-view__content-container";

		// Token: 0x040004A5 RID: 1189
		private static readonly string s_HandleDragLineClassName = "unity-two-pane-split-view__dragline";

		// Token: 0x040004A6 RID: 1190
		private static readonly string s_HandleDragLineVerticalClassName = TwoPaneSplitView.s_HandleDragLineClassName + "--vertical";

		// Token: 0x040004A7 RID: 1191
		private static readonly string s_HandleDragLineHorizontalClassName = TwoPaneSplitView.s_HandleDragLineClassName + "--horizontal";

		// Token: 0x040004A8 RID: 1192
		private static readonly string s_HandleDragLineAnchorClassName = "unity-two-pane-split-view__dragline-anchor";

		// Token: 0x040004A9 RID: 1193
		private static readonly string s_HandleDragLineAnchorVerticalClassName = TwoPaneSplitView.s_HandleDragLineAnchorClassName + "--vertical";

		// Token: 0x040004AA RID: 1194
		private static readonly string s_HandleDragLineAnchorHorizontalClassName = TwoPaneSplitView.s_HandleDragLineAnchorClassName + "--horizontal";

		// Token: 0x040004AB RID: 1195
		private static readonly string s_VerticalClassName = "unity-two-pane-split-view--vertical";

		// Token: 0x040004AC RID: 1196
		private static readonly string s_HorizontalClassName = "unity-two-pane-split-view--horizontal";

		// Token: 0x040004AD RID: 1197
		private VisualElement m_LeftPane;

		// Token: 0x040004AE RID: 1198
		private VisualElement m_RightPane;

		// Token: 0x040004AF RID: 1199
		private VisualElement m_FixedPane;

		// Token: 0x040004B0 RID: 1200
		private VisualElement m_FlexedPane;

		// Token: 0x040004B1 RID: 1201
		[SerializeField]
		private float m_FixedPaneDimension = -1f;

		// Token: 0x040004B2 RID: 1202
		private VisualElement m_DragLine;

		// Token: 0x040004B3 RID: 1203
		private VisualElement m_DragLineAnchor;

		// Token: 0x040004B4 RID: 1204
		private bool m_CollapseMode;

		// Token: 0x040004B5 RID: 1205
		private bool m_CollapseChildCalledBeforeSetupComplete;

		// Token: 0x040004B6 RID: 1206
		private int m_CollapsedChildIndex = -1;

		// Token: 0x040004B7 RID: 1207
		private VisualElement m_Content;

		// Token: 0x040004B8 RID: 1208
		private TwoPaneSplitViewOrientation m_Orientation;

		// Token: 0x040004B9 RID: 1209
		private int m_FixedPaneIndex;

		// Token: 0x040004BA RID: 1210
		private float m_FixedPaneInitialDimension;

		// Token: 0x040004BB RID: 1211
		internal TwoPaneSplitViewResizer m_Resizer;

		// Token: 0x02000127 RID: 295
		public new class UxmlFactory : UxmlFactory<TwoPaneSplitView, TwoPaneSplitView.UxmlTraits>
		{
		}

		// Token: 0x02000128 RID: 296
		public new class UxmlTraits : VisualElement.UxmlTraits
		{
			// Token: 0x0600084C RID: 2124 RVA: 0x00026DC8 File Offset: 0x00024FC8
			public override void Init(VisualElement ve, IUxmlAttributes bag, CreationContext cc)
			{
				base.Init(ve, bag, cc);
				int valueFromBag = this.m_FixedPaneIndex.GetValueFromBag(bag, cc);
				int valueFromBag2 = this.m_FixedPaneInitialDimension.GetValueFromBag(bag, cc);
				TwoPaneSplitViewOrientation valueFromBag3 = this.m_Orientation.GetValueFromBag(bag, cc);
				((TwoPaneSplitView)ve).Init(valueFromBag, (float)valueFromBag2, valueFromBag3);
			}

			// Token: 0x040004BC RID: 1212
			private UxmlIntAttributeDescription m_FixedPaneIndex = new UxmlIntAttributeDescription
			{
				name = "fixed-pane-index",
				defaultValue = 0
			};

			// Token: 0x040004BD RID: 1213
			private UxmlIntAttributeDescription m_FixedPaneInitialDimension = new UxmlIntAttributeDescription
			{
				name = "fixed-pane-initial-dimension",
				defaultValue = 100
			};

			// Token: 0x040004BE RID: 1214
			private UxmlEnumAttributeDescription<TwoPaneSplitViewOrientation> m_Orientation = new UxmlEnumAttributeDescription<TwoPaneSplitViewOrientation>
			{
				name = "orientation",
				defaultValue = TwoPaneSplitViewOrientation.Horizontal
			};
		}
	}
}
