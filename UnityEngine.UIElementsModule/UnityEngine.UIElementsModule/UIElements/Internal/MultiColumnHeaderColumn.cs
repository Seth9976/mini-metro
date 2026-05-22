using System;

namespace UnityEngine.UIElements.Internal
{
	// Token: 0x02000441 RID: 1089
	internal class MultiColumnHeaderColumn : VisualElement
	{
		// Token: 0x170006B3 RID: 1715
		// (get) Token: 0x06001D22 RID: 7458 RVA: 0x00089204 File Offset: 0x00087404
		// (set) Token: 0x06001D23 RID: 7459 RVA: 0x0008920C File Offset: 0x0008740C
		public Clickable clickable { get; private set; }

		// Token: 0x170006B4 RID: 1716
		// (get) Token: 0x06001D24 RID: 7460 RVA: 0x00089215 File Offset: 0x00087415
		// (set) Token: 0x06001D25 RID: 7461 RVA: 0x0008921D File Offset: 0x0008741D
		public ColumnMover mover { get; private set; }

		// Token: 0x170006B5 RID: 1717
		// (set) Token: 0x06001D26 RID: 7462 RVA: 0x00089226 File Offset: 0x00087426
		public string sortOrderLabel
		{
			set
			{
				this.m_SortIndicatorContainer.sortOrderLabel = value;
			}
		}

		// Token: 0x170006B6 RID: 1718
		// (get) Token: 0x06001D27 RID: 7463 RVA: 0x00089235 File Offset: 0x00087435
		// (set) Token: 0x06001D28 RID: 7464 RVA: 0x0008923D File Offset: 0x0008743D
		public Column column { get; private set; }

		// Token: 0x170006B7 RID: 1719
		// (get) Token: 0x06001D29 RID: 7465 RVA: 0x00089246 File Offset: 0x00087446
		// (set) Token: 0x06001D2A RID: 7466 RVA: 0x00089250 File Offset: 0x00087450
		public VisualElement content
		{
			get
			{
				return this.m_Content;
			}
			set
			{
				bool flag = this.m_Content != null;
				if (flag)
				{
					bool flag2 = this.m_Content.parent == this.m_ContentContainer;
					if (flag2)
					{
						this.m_Content.RemoveFromHierarchy();
					}
					this.DestroyHeaderContent();
					this.m_Content = null;
				}
				this.m_Content = value;
				bool flag3 = this.m_Content != null;
				if (flag3)
				{
					this.m_Content.AddToClassList(MultiColumnHeaderColumn.contentUssClassName);
					this.m_ContentContainer.Add(this.m_Content);
				}
			}
		}

		// Token: 0x170006B8 RID: 1720
		// (get) Token: 0x06001D2B RID: 7467 RVA: 0x000892D9 File Offset: 0x000874D9
		// (set) Token: 0x06001D2C RID: 7468 RVA: 0x00089300 File Offset: 0x00087500
		private bool isContentBound
		{
			get
			{
				return this.m_Content != null && (bool)this.m_Content.GetProperty(MultiColumnHeaderColumn.s_BoundVEPropertyName);
			}
			set
			{
				VisualElement content = this.m_Content;
				if (content != null)
				{
					content.SetProperty(MultiColumnHeaderColumn.s_BoundVEPropertyName, value);
				}
			}
		}

		// Token: 0x06001D2D RID: 7469 RVA: 0x00089324 File Offset: 0x00087524
		public MultiColumnHeaderColumn(Column column)
		{
			this.column = column;
			this.column.changed += this.OnColumnChanged;
			this.column.resized += this.OnColumnResized;
			base.AddToClassList(MultiColumnHeaderColumn.ussClassName);
			base.style.marginLeft = 0f;
			base.style.marginTop = 0f;
			base.style.marginRight = 0f;
			base.style.marginBottom = 0f;
			base.style.paddingLeft = 0f;
			base.style.paddingTop = 0f;
			base.style.paddingRight = 0f;
			base.style.paddingBottom = 0f;
			base.Add(this.m_SortIndicatorContainer = new MultiColumnHeaderColumnSortIndicator());
			this.m_ContentContainer = new VisualElement();
			this.m_ContentContainer.style.flexGrow = 1f;
			this.m_ContentContainer.style.flexShrink = 1f;
			this.m_ContentContainer.AddToClassList(MultiColumnHeaderColumn.contentContainerUssClassName);
			base.Add(this.m_ContentContainer);
			this.UpdateHeaderTemplate();
			this.UpdateGeometryFromColumn();
			this.InitManipulators();
		}

		// Token: 0x06001D2E RID: 7470 RVA: 0x000894B8 File Offset: 0x000876B8
		private void OnColumnChanged(Column c, ColumnDataType role)
		{
			bool flag = this.column != c;
			if (!flag)
			{
				bool flag2 = role == ColumnDataType.HeaderTemplate;
				if (flag2)
				{
					IVisualElementScheduledItem scheduledHeaderTemplateUpdate = this.m_ScheduledHeaderTemplateUpdate;
					if (scheduledHeaderTemplateUpdate != null)
					{
						scheduledHeaderTemplateUpdate.Pause();
					}
					this.m_ScheduledHeaderTemplateUpdate = base.schedule.Execute(new Action(this.UpdateHeaderTemplate));
				}
				else
				{
					this.UpdateDataFromColumn();
				}
			}
		}

		// Token: 0x06001D2F RID: 7471 RVA: 0x0008951D File Offset: 0x0008771D
		private void OnColumnResized(Column c)
		{
			this.UpdateGeometryFromColumn();
		}

		// Token: 0x06001D30 RID: 7472 RVA: 0x00089528 File Offset: 0x00087728
		private void InitManipulators()
		{
			this.AddManipulator(this.mover = new ColumnMover());
			this.mover.movingChanged += this.OnMoverChanged;
			this.AddManipulator(this.clickable = new Clickable(null));
			this.clickable.activators.Add(new ManipulatorActivationFilter
			{
				button = MouseButton.LeftMouse,
				modifiers = EventModifiers.Shift
			});
			EventModifiers eventModifiers = EventModifiers.Control;
			RuntimePlatform platform = Application.platform;
			bool flag = platform == RuntimePlatform.OSXEditor || platform == RuntimePlatform.OSXPlayer;
			if (flag)
			{
				eventModifiers = EventModifiers.Command;
			}
			this.clickable.activators.Add(new ManipulatorActivationFilter
			{
				button = MouseButton.LeftMouse,
				modifiers = eventModifiers
			});
		}

		// Token: 0x06001D31 RID: 7473 RVA: 0x000895F8 File Offset: 0x000877F8
		private void OnMoverChanged(ColumnMover mv)
		{
			bool moving = this.mover.moving;
			if (moving)
			{
				base.AddToClassList(MultiColumnHeaderColumn.movingUssClassName);
			}
			else
			{
				base.RemoveFromClassList(MultiColumnHeaderColumn.movingUssClassName);
			}
		}

		// Token: 0x06001D32 RID: 7474 RVA: 0x00089630 File Offset: 0x00087830
		private void UpdateDataFromColumn()
		{
			bool flag = this.column == null;
			if (!flag)
			{
				base.name = this.column.name;
				this.UnbindHeaderContent();
				this.BindHeaderContent();
			}
		}

		// Token: 0x06001D33 RID: 7475 RVA: 0x00089670 File Offset: 0x00087870
		private void BindHeaderContent()
		{
			bool flag = !this.isContentBound;
			if (flag)
			{
				Action<VisualElement> action = this.content.GetProperty(MultiColumnHeaderColumn.s_BindingCallbackVEPropertyName) as Action<VisualElement>;
				if (action != null)
				{
					action(this.content);
				}
				this.isContentBound = true;
			}
		}

		// Token: 0x06001D34 RID: 7476 RVA: 0x000896C4 File Offset: 0x000878C4
		private void UnbindHeaderContent()
		{
			bool isContentBound = this.isContentBound;
			if (isContentBound)
			{
				Action<VisualElement> action = this.content.GetProperty(MultiColumnHeaderColumn.s_UnbindingCallbackVEPropertyName) as Action<VisualElement>;
				if (action != null)
				{
					action(this.content);
				}
				this.isContentBound = false;
			}
		}

		// Token: 0x06001D35 RID: 7477 RVA: 0x00089714 File Offset: 0x00087914
		private void DestroyHeaderContent()
		{
			this.UnbindHeaderContent();
			Action<VisualElement> action = this.content.GetProperty(MultiColumnHeaderColumn.s_DestroyCallbackVEPropertyName) as Action<VisualElement>;
			this.content.SetProperty(MultiColumnHeaderColumn.s_BindingCallbackVEPropertyName, null);
			this.content.SetProperty(MultiColumnHeaderColumn.s_UnbindingCallbackVEPropertyName, null);
			this.content.SetProperty(MultiColumnHeaderColumn.s_DestroyCallbackVEPropertyName, null);
			this.content.SetProperty(MultiColumnHeaderColumn.s_BoundVEPropertyName, null);
			if (action != null)
			{
				action(this.content);
			}
		}

		// Token: 0x06001D36 RID: 7478 RVA: 0x000897B4 File Offset: 0x000879B4
		private VisualElement CreateDefaultHeaderContent()
		{
			VisualElement visualElement = new VisualElement
			{
				pickingMode = PickingMode.Ignore
			};
			visualElement.AddToClassList(MultiColumnHeaderColumn.defaultContentUssClassName);
			MultiColumnHeaderColumnIcon multiColumnHeaderColumnIcon = new MultiColumnHeaderColumnIcon
			{
				name = MultiColumnHeaderColumn.iconElementName,
				pickingMode = PickingMode.Ignore
			};
			Label label = new Label
			{
				name = MultiColumnHeaderColumn.titleElementName,
				pickingMode = PickingMode.Ignore
			};
			label.AddToClassList(MultiColumnHeaderColumn.titleUssClassName);
			visualElement.Add(multiColumnHeaderColumnIcon);
			visualElement.Add(label);
			return visualElement;
		}

		// Token: 0x06001D37 RID: 7479 RVA: 0x00089834 File Offset: 0x00087A34
		private void DefaultBindHeaderContent(VisualElement ve)
		{
			Label label = ve.Q(MultiColumnHeaderColumn.titleElementName, null);
			MultiColumnHeaderColumnIcon multiColumnHeaderColumnIcon = ve.Q(null, null);
			ve.RemoveFromClassList(MultiColumnHeaderColumn.hasTitleUssClassName);
			bool flag = label != null;
			if (flag)
			{
				label.text = this.column.title;
			}
			bool flag2 = !string.IsNullOrEmpty(this.column.title);
			if (flag2)
			{
				ve.AddToClassList(MultiColumnHeaderColumn.hasTitleUssClassName);
			}
			bool flag3 = multiColumnHeaderColumnIcon != null;
			if (flag3)
			{
				bool flag4 = this.column.icon.texture != null || this.column.icon.sprite != null || this.column.icon.vectorImage != null;
				if (flag4)
				{
					multiColumnHeaderColumnIcon.isImageInline = true;
					multiColumnHeaderColumnIcon.image = this.column.icon.texture;
					multiColumnHeaderColumnIcon.sprite = this.column.icon.sprite;
					multiColumnHeaderColumnIcon.vectorImage = this.column.icon.vectorImage;
				}
				else
				{
					bool isImageInline = multiColumnHeaderColumnIcon.isImageInline;
					if (isImageInline)
					{
						multiColumnHeaderColumnIcon.image = null;
						multiColumnHeaderColumnIcon.sprite = null;
						multiColumnHeaderColumnIcon.vectorImage = null;
					}
				}
				multiColumnHeaderColumnIcon.UpdateClassList();
			}
		}

		// Token: 0x06001D38 RID: 7480 RVA: 0x00089998 File Offset: 0x00087B98
		private void UpdateHeaderTemplate()
		{
			bool flag = this.column == null;
			if (!flag)
			{
				Func<VisualElement> func = this.column.makeHeader;
				Action<VisualElement> action = this.column.bindHeader;
				Action<VisualElement> action2 = this.column.unbindHeader;
				Action<VisualElement> action3 = this.column.destroyHeader;
				bool flag2 = func == null;
				if (flag2)
				{
					func = new Func<VisualElement>(this.CreateDefaultHeaderContent);
					action = new Action<VisualElement>(this.DefaultBindHeaderContent);
					action2 = null;
					action3 = null;
				}
				this.content = func();
				this.content.SetProperty(MultiColumnHeaderColumn.s_BindingCallbackVEPropertyName, action);
				this.content.SetProperty(MultiColumnHeaderColumn.s_UnbindingCallbackVEPropertyName, action2);
				this.content.SetProperty(MultiColumnHeaderColumn.s_DestroyCallbackVEPropertyName, action3);
				this.isContentBound = false;
				this.m_ScheduledHeaderTemplateUpdate = null;
				this.UpdateDataFromColumn();
			}
		}

		// Token: 0x06001D39 RID: 7481 RVA: 0x00089A7C File Offset: 0x00087C7C
		private void UpdateGeometryFromColumn()
		{
			bool flag = float.IsNaN(this.column.desiredWidth);
			if (!flag)
			{
				base.style.width = this.column.desiredWidth;
			}
		}

		// Token: 0x06001D3A RID: 7482 RVA: 0x00089ABC File Offset: 0x00087CBC
		public void Dispose()
		{
			this.mover.movingChanged -= this.OnMoverChanged;
			this.column.changed -= this.OnColumnChanged;
			this.column.resized -= this.OnColumnResized;
			this.RemoveManipulator(this.mover);
			this.RemoveManipulator(this.clickable);
			this.mover = null;
			this.column = null;
			this.content = null;
		}

		// Token: 0x04001077 RID: 4215
		public static readonly string ussClassName = MultiColumnCollectionHeader.ussClassName + "__column";

		// Token: 0x04001078 RID: 4216
		public static readonly string sortableUssClassName = MultiColumnHeaderColumn.ussClassName + "--sortable";

		// Token: 0x04001079 RID: 4217
		public static readonly string sortedAscendingUssClassName = MultiColumnHeaderColumn.ussClassName + "--sorted-ascending";

		// Token: 0x0400107A RID: 4218
		public static readonly string sortedDescendingUssClassName = MultiColumnHeaderColumn.ussClassName + "--sorted-descending";

		// Token: 0x0400107B RID: 4219
		public static readonly string movingUssClassName = MultiColumnHeaderColumn.ussClassName + "--moving";

		// Token: 0x0400107C RID: 4220
		public static readonly string contentContainerUssClassName = MultiColumnHeaderColumn.ussClassName + "__content-container";

		// Token: 0x0400107D RID: 4221
		public static readonly string contentUssClassName = MultiColumnHeaderColumn.ussClassName + "__content";

		// Token: 0x0400107E RID: 4222
		public static readonly string defaultContentUssClassName = MultiColumnHeaderColumn.ussClassName + "__default-content";

		// Token: 0x0400107F RID: 4223
		public static readonly string hasIconUssClassName = MultiColumnHeaderColumn.contentUssClassName + "--has-icon";

		// Token: 0x04001080 RID: 4224
		public static readonly string hasTitleUssClassName = MultiColumnHeaderColumn.contentUssClassName + "--has-title";

		// Token: 0x04001081 RID: 4225
		public static readonly string titleUssClassName = MultiColumnHeaderColumn.ussClassName + "__title";

		// Token: 0x04001082 RID: 4226
		public static readonly string iconElementName = "unity-multi-column-header-column-icon";

		// Token: 0x04001083 RID: 4227
		public static readonly string titleElementName = "unity-multi-column-header-column-title";

		// Token: 0x04001084 RID: 4228
		private static readonly string s_BoundVEPropertyName = "__bound";

		// Token: 0x04001085 RID: 4229
		private static readonly string s_BindingCallbackVEPropertyName = "__binding-callback";

		// Token: 0x04001086 RID: 4230
		private static readonly string s_UnbindingCallbackVEPropertyName = "__unbinding-callback";

		// Token: 0x04001087 RID: 4231
		private static readonly string s_DestroyCallbackVEPropertyName = "__destroy-callback";

		// Token: 0x04001088 RID: 4232
		private VisualElement m_ContentContainer;

		// Token: 0x04001089 RID: 4233
		private VisualElement m_Content;

		// Token: 0x0400108A RID: 4234
		private MultiColumnHeaderColumnSortIndicator m_SortIndicatorContainer;

		// Token: 0x0400108B RID: 4235
		private IVisualElementScheduledItem m_ScheduledHeaderTemplateUpdate;
	}
}
