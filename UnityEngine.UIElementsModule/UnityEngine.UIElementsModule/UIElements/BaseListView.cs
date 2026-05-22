using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;

namespace UnityEngine.UIElements
{
	// Token: 0x0200004E RID: 78
	public abstract class BaseListView : BaseVerticalCollectionView
	{
		// Token: 0x1700008C RID: 140
		// (get) Token: 0x060002C6 RID: 710 RVA: 0x0000CE1C File Offset: 0x0000B01C
		// (set) Token: 0x060002C7 RID: 711 RVA: 0x0000CE24 File Offset: 0x0000B024
		public bool showBoundCollectionSize
		{
			get
			{
				return this.m_ShowBoundCollectionSize;
			}
			set
			{
				bool flag = this.m_ShowBoundCollectionSize == value;
				if (!flag)
				{
					this.m_ShowBoundCollectionSize = value;
					this.SetupArraySizeField();
				}
			}
		}

		// Token: 0x1700008D RID: 141
		// (get) Token: 0x060002C8 RID: 712 RVA: 0x0000CE4F File Offset: 0x0000B04F
		// (set) Token: 0x060002C9 RID: 713 RVA: 0x0000CE58 File Offset: 0x0000B058
		public bool showFoldoutHeader
		{
			get
			{
				return this.m_ShowFoldoutHeader;
			}
			set
			{
				bool flag = this.m_ShowFoldoutHeader == value;
				if (!flag)
				{
					this.m_ShowFoldoutHeader = value;
					base.EnableInClassList(BaseListView.listViewWithHeaderUssClassName, value);
					bool showFoldoutHeader = this.m_ShowFoldoutHeader;
					if (showFoldoutHeader)
					{
						bool flag2 = this.m_Foldout != null;
						if (flag2)
						{
							return;
						}
						this.m_Foldout = new Foldout
						{
							name = BaseListView.foldoutHeaderUssClassName,
							text = this.m_HeaderTitle
						};
						this.m_Foldout.toggle.tabIndex = 10;
						this.m_Foldout.toggle.m_Clickable.acceptClicksIfDisabled = true;
						this.m_Foldout.AddToClassList(BaseListView.foldoutHeaderUssClassName);
						this.m_Foldout.tabIndex = 1;
						base.hierarchy.Add(this.m_Foldout);
						this.m_Foldout.Add(base.scrollView);
					}
					else
					{
						bool flag3 = this.m_Foldout != null;
						if (flag3)
						{
							Foldout foldout = this.m_Foldout;
							if (foldout != null)
							{
								foldout.RemoveFromHierarchy();
							}
							this.m_Foldout = null;
							base.hierarchy.Add(base.scrollView);
						}
					}
					this.SetupArraySizeField();
					this.UpdateListViewLabel();
					bool showAddRemoveFooter = this.showAddRemoveFooter;
					if (showAddRemoveFooter)
					{
						this.EnableFooter(true);
					}
				}
			}
		}

		// Token: 0x060002CA RID: 714 RVA: 0x0000CFA8 File Offset: 0x0000B1A8
		internal void SetupArraySizeField()
		{
			bool flag = !this.showBoundCollectionSize || (!this.showFoldoutHeader && base.GetProperty("__unity-collection-view-internal-binding") == null);
			if (flag)
			{
				TextField arraySizeField = this.m_ArraySizeField;
				if (arraySizeField != null)
				{
					arraySizeField.RemoveFromHierarchy();
				}
			}
			else
			{
				bool flag2 = this.m_ArraySizeField == null;
				if (flag2)
				{
					this.m_ArraySizeField = new TextField
					{
						name = BaseListView.arraySizeFieldUssClassName,
						tabIndex = 20
					};
					this.m_ArraySizeField.AddToClassList(BaseListView.arraySizeFieldUssClassName);
					this.m_ArraySizeField.RegisterValueChangedCallback(new EventCallback<ChangeEvent<string>>(this.OnArraySizeFieldChanged));
					this.m_ArraySizeField.isDelayed = true;
					this.m_ArraySizeField.focusable = true;
				}
				this.m_ArraySizeField.EnableInClassList(BaseListView.arraySizeFieldWithFooterUssClassName, this.showAddRemoveFooter);
				this.m_ArraySizeField.EnableInClassList(BaseListView.arraySizeFieldWithHeaderUssClassName, this.showFoldoutHeader);
				bool showFoldoutHeader = this.showFoldoutHeader;
				if (showFoldoutHeader)
				{
					this.m_ArraySizeField.label = string.Empty;
					base.hierarchy.Add(this.m_ArraySizeField);
				}
				else
				{
					this.m_ArraySizeField.label = BaseListView.k_SizeFieldLabel;
					base.hierarchy.Insert(0, this.m_ArraySizeField);
				}
				this.UpdateArraySizeField();
			}
		}

		// Token: 0x1700008E RID: 142
		// (set) Token: 0x060002CB RID: 715 RVA: 0x0000D100 File Offset: 0x0000B300
		public string headerTitle
		{
			set
			{
				this.m_HeaderTitle = value;
				bool flag = this.m_Foldout != null;
				if (flag)
				{
					this.m_Foldout.text = this.m_HeaderTitle;
				}
			}
		}

		// Token: 0x1700008F RID: 143
		// (get) Token: 0x060002CC RID: 716 RVA: 0x0000D134 File Offset: 0x0000B334
		// (set) Token: 0x060002CD RID: 717 RVA: 0x0000D13F File Offset: 0x0000B33F
		public bool showAddRemoveFooter
		{
			get
			{
				return this.m_Footer != null;
			}
			set
			{
				this.EnableFooter(value);
			}
		}

		// Token: 0x060002CE RID: 718 RVA: 0x0000D14C File Offset: 0x0000B34C
		private void EnableFooter(bool enabled)
		{
			base.EnableInClassList(BaseListView.listViewWithFooterUssClassName, enabled);
			base.scrollView.EnableInClassList(BaseListView.scrollViewWithFooterUssClassName, enabled);
			bool flag = this.m_ArraySizeField != null;
			if (flag)
			{
				this.m_ArraySizeField.EnableInClassList(BaseListView.arraySizeFieldWithFooterUssClassName, enabled);
			}
			if (enabled)
			{
				bool flag2 = this.m_Footer == null;
				if (flag2)
				{
					this.m_Footer = new VisualElement
					{
						name = BaseListView.footerUssClassName
					};
					this.m_Footer.AddToClassList(BaseListView.footerUssClassName);
					this.m_AddButton = new Button(new Action(this.OnAddClicked))
					{
						name = BaseListView.footerAddButtonName,
						text = "+"
					};
					this.m_Footer.Add(this.m_AddButton);
					this.m_RemoveButton = new Button(new Action(this.OnRemoveClicked))
					{
						name = BaseListView.footerRemoveButtonName,
						text = "-"
					};
					this.m_Footer.Add(this.m_RemoveButton);
				}
				bool flag3 = this.m_Foldout != null;
				if (flag3)
				{
					this.m_Foldout.contentContainer.Add(this.m_Footer);
				}
				else
				{
					base.hierarchy.Add(this.m_Footer);
				}
			}
			else
			{
				Button removeButton = this.m_RemoveButton;
				if (removeButton != null)
				{
					removeButton.RemoveFromHierarchy();
				}
				Button addButton = this.m_AddButton;
				if (addButton != null)
				{
					addButton.RemoveFromHierarchy();
				}
				VisualElement footer = this.m_Footer;
				if (footer != null)
				{
					footer.RemoveFromHierarchy();
				}
				this.m_RemoveButton = null;
				this.m_AddButton = null;
				this.m_Footer = null;
			}
		}

		// Token: 0x060002CF RID: 719 RVA: 0x0000D2E9 File Offset: 0x0000B4E9
		private void AddItems(int itemCount)
		{
			this.viewController.AddItems(itemCount);
		}

		// Token: 0x060002D0 RID: 720 RVA: 0x0000D2FC File Offset: 0x0000B4FC
		private void OnArraySizeFieldChanged(ChangeEvent<string> evt)
		{
			bool flag = this.m_ArraySizeField.showMixedValue && BaseField<string>.mixedValueString == evt.newValue;
			if (!flag)
			{
				int num;
				bool flag2 = !int.TryParse(evt.newValue, out num) || num < 0;
				if (flag2)
				{
					this.m_ArraySizeField.SetValueWithoutNotify(evt.previousValue);
				}
				else
				{
					int itemsCount = this.viewController.GetItemsCount();
					bool flag3 = itemsCount == 0 && num == this.viewController.GetItemsMinCount();
					if (!flag3)
					{
						bool flag4 = num > itemsCount;
						if (flag4)
						{
							this.viewController.AddItems(num - itemsCount);
						}
						else
						{
							bool flag5 = num < itemsCount;
							if (flag5)
							{
								this.viewController.RemoveItems(itemsCount - num);
							}
							else
							{
								bool flag6 = num == 0;
								if (flag6)
								{
									this.viewController.ClearItems();
									this.m_IsOverMultiEditLimit = false;
								}
							}
						}
						this.UpdateListViewLabel();
					}
				}
			}
		}

		// Token: 0x060002D1 RID: 721 RVA: 0x0000D3F0 File Offset: 0x0000B5F0
		internal void UpdateArraySizeField()
		{
			bool flag = !this.HasValidDataAndBindings() || this.m_ArraySizeField == null;
			if (!flag)
			{
				bool flag2 = !this.m_ArraySizeField.showMixedValue;
				if (flag2)
				{
					this.m_ArraySizeField.SetValueWithoutNotify(this.viewController.GetItemsMinCount().ToString());
				}
				VisualElement footer = this.footer;
				if (footer != null)
				{
					footer.SetEnabled(!this.m_IsOverMultiEditLimit);
				}
			}
		}

		// Token: 0x060002D2 RID: 722 RVA: 0x0000D464 File Offset: 0x0000B664
		internal void UpdateListViewLabel()
		{
			bool flag = !this.HasValidDataAndBindings();
			if (!flag)
			{
				bool flag2 = base.itemsSource.Count == 0;
				bool isOverMultiEditLimit = this.m_IsOverMultiEditLimit;
				if (isOverMultiEditLimit)
				{
					if (this.m_ListViewLabel == null)
					{
						this.m_ListViewLabel = new Label();
					}
					this.m_ListViewLabel.text = this.m_MaxMultiEditStr;
					base.scrollView.contentViewport.Add(this.m_ListViewLabel);
				}
				else
				{
					bool flag3 = flag2;
					if (flag3)
					{
						if (this.m_ListViewLabel == null)
						{
							this.m_ListViewLabel = new Label();
						}
						this.m_ListViewLabel.text = BaseListView.k_EmptyListStr;
						base.scrollView.contentViewport.Add(this.m_ListViewLabel);
					}
					else
					{
						Label listViewLabel = this.m_ListViewLabel;
						if (listViewLabel != null)
						{
							listViewLabel.RemoveFromHierarchy();
						}
						this.m_ListViewLabel = null;
					}
				}
				Label listViewLabel2 = this.m_ListViewLabel;
				if (listViewLabel2 != null)
				{
					listViewLabel2.EnableInClassList(BaseListView.emptyLabelUssClassName, flag2);
				}
				Label listViewLabel3 = this.m_ListViewLabel;
				if (listViewLabel3 != null)
				{
					listViewLabel3.EnableInClassList(BaseListView.overMaxMultiEditLimitClassName, this.m_IsOverMultiEditLimit);
				}
			}
		}

		// Token: 0x060002D3 RID: 723 RVA: 0x0000D574 File Offset: 0x0000B774
		private void OnAddClicked()
		{
			this.AddItems(1);
			bool flag = base.binding == null;
			if (flag)
			{
				base.SetSelection(base.itemsSource.Count - 1);
				base.ScrollToItem(-1);
			}
			else
			{
				base.schedule.Execute(delegate
				{
					base.SetSelection(base.itemsSource.Count - 1);
					base.ScrollToItem(-1);
				}).ExecuteLater(100L);
			}
			bool flag2 = this.HasValidDataAndBindings() && this.m_ArraySizeField != null;
			if (flag2)
			{
				this.m_ArraySizeField.showMixedValue = false;
			}
		}

		// Token: 0x060002D4 RID: 724 RVA: 0x0000D600 File Offset: 0x0000B800
		private void OnRemoveClicked()
		{
			bool flag = base.selectedIndices.Any<int>();
			if (flag)
			{
				this.viewController.RemoveItems(base.selectedIndices.ToList<int>());
				base.ClearSelection();
			}
			else
			{
				bool flag2 = base.itemsSource.Count > 0;
				if (flag2)
				{
					int num = base.itemsSource.Count - 1;
					this.viewController.RemoveItem(num);
				}
			}
			bool flag3 = this.HasValidDataAndBindings() && this.m_ArraySizeField != null;
			if (flag3)
			{
				this.m_ArraySizeField.showMixedValue = false;
			}
		}

		// Token: 0x17000090 RID: 144
		// (get) Token: 0x060002D5 RID: 725 RVA: 0x0000D693 File Offset: 0x0000B893
		internal VisualElement footer
		{
			get
			{
				return this.m_Footer;
			}
		}

		// Token: 0x17000091 RID: 145
		// (get) Token: 0x060002D6 RID: 726 RVA: 0x0000D69B File Offset: 0x0000B89B
		public new BaseListViewController viewController
		{
			get
			{
				return base.viewController as BaseListViewController;
			}
		}

		// Token: 0x060002D7 RID: 727 RVA: 0x0000D6A8 File Offset: 0x0000B8A8
		private protected override void CreateVirtualizationController()
		{
			base.CreateVirtualizationController<ReusableListViewItem>();
		}

		// Token: 0x060002D8 RID: 728 RVA: 0x0000D6B4 File Offset: 0x0000B8B4
		public override void SetViewController(CollectionViewController controller)
		{
			if (this.m_ItemAddedCallback == null)
			{
				this.m_ItemAddedCallback = new Action<IEnumerable<int>>(this.OnItemAdded);
			}
			if (this.m_ItemRemovedCallback == null)
			{
				this.m_ItemRemovedCallback = new Action<IEnumerable<int>>(this.OnItemsRemoved);
			}
			if (this.m_ItemsSourceSizeChangedCallback == null)
			{
				this.m_ItemsSourceSizeChangedCallback = new Action(this.OnItemsSourceSizeChanged);
			}
			bool flag = this.viewController != null;
			if (flag)
			{
				this.viewController.itemsAdded -= this.m_ItemAddedCallback;
				this.viewController.itemsRemoved -= this.m_ItemRemovedCallback;
				this.viewController.itemsSourceSizeChanged -= this.m_ItemsSourceSizeChangedCallback;
			}
			base.SetViewController(controller);
			bool flag2 = this.viewController != null;
			if (flag2)
			{
				this.viewController.itemsAdded += this.m_ItemAddedCallback;
				this.viewController.itemsRemoved += this.m_ItemRemovedCallback;
				this.viewController.itemsSourceSizeChanged += this.m_ItemsSourceSizeChangedCallback;
			}
		}

		// Token: 0x060002D9 RID: 729 RVA: 0x0000D7A2 File Offset: 0x0000B9A2
		private void OnItemAdded(IEnumerable<int> indices)
		{
			Action<IEnumerable<int>> action = this.itemsAdded;
			if (action != null)
			{
				action(indices);
			}
		}

		// Token: 0x060002DA RID: 730 RVA: 0x0000D7B8 File Offset: 0x0000B9B8
		private void OnItemsRemoved(IEnumerable<int> indices)
		{
			Action<IEnumerable<int>> action = this.itemsRemoved;
			if (action != null)
			{
				action(indices);
			}
		}

		// Token: 0x060002DB RID: 731 RVA: 0x0000D7D0 File Offset: 0x0000B9D0
		private void OnItemsSourceSizeChanged()
		{
			bool flag = base.GetProperty("__unity-collection-view-internal-binding") == null;
			if (flag)
			{
				base.RefreshItems();
			}
			Action action = this.itemsSourceSizeChanged;
			if (action != null)
			{
				action();
			}
		}

		// Token: 0x1400000E RID: 14
		// (add) Token: 0x060002DC RID: 732 RVA: 0x0000D810 File Offset: 0x0000BA10
		// (remove) Token: 0x060002DD RID: 733 RVA: 0x0000D848 File Offset: 0x0000BA48
		[field: DebuggerBrowsable(DebuggerBrowsableState.Never)]
		internal event Action reorderModeChanged;

		// Token: 0x17000092 RID: 146
		// (get) Token: 0x060002DE RID: 734 RVA: 0x0000D87D File Offset: 0x0000BA7D
		// (set) Token: 0x060002DF RID: 735 RVA: 0x0000D888 File Offset: 0x0000BA88
		public ListViewReorderMode reorderMode
		{
			get
			{
				return this.m_ReorderMode;
			}
			set
			{
				bool flag = value != this.m_ReorderMode;
				if (flag)
				{
					this.m_ReorderMode = value;
					base.InitializeDragAndDropController(base.reorderable);
					Action action = this.reorderModeChanged;
					if (action != null)
					{
						action();
					}
					base.Rebuild();
				}
			}
		}

		// Token: 0x060002E0 RID: 736 RVA: 0x0000D8D8 File Offset: 0x0000BAD8
		internal override ListViewDragger CreateDragger()
		{
			bool flag = this.m_ReorderMode == ListViewReorderMode.Simple;
			ListViewDragger listViewDragger;
			if (flag)
			{
				listViewDragger = new ListViewDragger(this);
			}
			else
			{
				listViewDragger = new ListViewDraggerAnimated(this);
			}
			return listViewDragger;
		}

		// Token: 0x060002E1 RID: 737 RVA: 0x0000D906 File Offset: 0x0000BB06
		internal override ICollectionDragAndDropController CreateDragAndDropController()
		{
			return new ListViewReorderableDragAndDropController(this);
		}

		// Token: 0x060002E2 RID: 738 RVA: 0x0000D90E File Offset: 0x0000BB0E
		public BaseListView()
		{
			base.AddToClassList(BaseListView.ussClassName);
			base.pickingMode = PickingMode.Ignore;
		}

		// Token: 0x060002E3 RID: 739 RVA: 0x0000D933 File Offset: 0x0000BB33
		private protected override void PostRefresh()
		{
			this.UpdateArraySizeField();
			this.UpdateListViewLabel();
			base.PostRefresh();
		}

		// Token: 0x060002E4 RID: 740 RVA: 0x0000D94C File Offset: 0x0000BB4C
		private protected override bool HandleItemNavigation(bool moveIn, bool altPressed)
		{
			bool flag = false;
			foreach (int num in base.selectedIndices)
			{
				foreach (ReusableCollectionItem reusableCollectionItem in base.activeItems)
				{
					bool flag2 = reusableCollectionItem.index == num && base.GetProperty("__unity-collection-view-internal-binding") != null;
					if (flag2)
					{
						Foldout foldout = reusableCollectionItem.bindableElement.Q(null, null);
						bool flag3 = foldout != null;
						if (flag3)
						{
							foldout.value = moveIn;
							flag = true;
						}
					}
				}
			}
			return flag;
		}

		// Token: 0x0400011F RID: 287
		private static readonly string k_SizeFieldLabel = "Size";

		// Token: 0x04000120 RID: 288
		private bool m_ShowBoundCollectionSize = true;

		// Token: 0x04000121 RID: 289
		private bool m_ShowFoldoutHeader;

		// Token: 0x04000122 RID: 290
		private string m_HeaderTitle;

		// Token: 0x04000123 RID: 291
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		[CompilerGenerated]
		private Action<IEnumerable<int>> itemsAdded;

		// Token: 0x04000124 RID: 292
		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private Action<IEnumerable<int>> itemsRemoved;

		// Token: 0x04000125 RID: 293
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		[CompilerGenerated]
		private Action itemsSourceSizeChanged;

		// Token: 0x04000126 RID: 294
		private Label m_ListViewLabel;

		// Token: 0x04000127 RID: 295
		private Foldout m_Foldout;

		// Token: 0x04000128 RID: 296
		private TextField m_ArraySizeField;

		// Token: 0x04000129 RID: 297
		private bool m_IsOverMultiEditLimit;

		// Token: 0x0400012A RID: 298
		private VisualElement m_Footer;

		// Token: 0x0400012B RID: 299
		private Button m_AddButton;

		// Token: 0x0400012C RID: 300
		private Button m_RemoveButton;

		// Token: 0x0400012D RID: 301
		private Action<IEnumerable<int>> m_ItemAddedCallback;

		// Token: 0x0400012E RID: 302
		private Action<IEnumerable<int>> m_ItemRemovedCallback;

		// Token: 0x0400012F RID: 303
		private Action m_ItemsSourceSizeChangedCallback;

		// Token: 0x04000130 RID: 304
		private ListViewReorderMode m_ReorderMode;

		// Token: 0x04000132 RID: 306
		public new static readonly string ussClassName = "unity-list-view";

		// Token: 0x04000133 RID: 307
		public new static readonly string itemUssClassName = BaseListView.ussClassName + "__item";

		// Token: 0x04000134 RID: 308
		public static readonly string emptyLabelUssClassName = BaseListView.ussClassName + "__empty-label";

		// Token: 0x04000135 RID: 309
		public static readonly string overMaxMultiEditLimitClassName = BaseListView.ussClassName + "__over-max-multi-edit-limit-label";

		// Token: 0x04000136 RID: 310
		public static readonly string reorderableUssClassName = BaseListView.ussClassName + "__reorderable";

		// Token: 0x04000137 RID: 311
		public static readonly string reorderableItemUssClassName = BaseListView.reorderableUssClassName + "-item";

		// Token: 0x04000138 RID: 312
		public static readonly string reorderableItemContainerUssClassName = BaseListView.reorderableItemUssClassName + "__container";

		// Token: 0x04000139 RID: 313
		public static readonly string reorderableItemHandleUssClassName = BaseListView.reorderableUssClassName + "-handle";

		// Token: 0x0400013A RID: 314
		public static readonly string reorderableItemHandleBarUssClassName = BaseListView.reorderableItemHandleUssClassName + "-bar";

		// Token: 0x0400013B RID: 315
		public static readonly string footerUssClassName = BaseListView.ussClassName + "__footer";

		// Token: 0x0400013C RID: 316
		public static readonly string foldoutHeaderUssClassName = BaseListView.ussClassName + "__foldout-header";

		// Token: 0x0400013D RID: 317
		public static readonly string arraySizeFieldUssClassName = BaseListView.ussClassName + "__size-field";

		// Token: 0x0400013E RID: 318
		public static readonly string arraySizeFieldWithHeaderUssClassName = BaseListView.arraySizeFieldUssClassName + "--with-header";

		// Token: 0x0400013F RID: 319
		public static readonly string arraySizeFieldWithFooterUssClassName = BaseListView.arraySizeFieldUssClassName + "--with-footer";

		// Token: 0x04000140 RID: 320
		public static readonly string listViewWithHeaderUssClassName = BaseListView.ussClassName + "--with-header";

		// Token: 0x04000141 RID: 321
		public static readonly string listViewWithFooterUssClassName = BaseListView.ussClassName + "--with-footer";

		// Token: 0x04000142 RID: 322
		public static readonly string scrollViewWithFooterUssClassName = BaseListView.ussClassName + "__scroll-view--with-footer";

		// Token: 0x04000143 RID: 323
		public static readonly string footerAddButtonName = BaseListView.ussClassName + "__add-button";

		// Token: 0x04000144 RID: 324
		public static readonly string footerRemoveButtonName = BaseListView.ussClassName + "__remove-button";

		// Token: 0x04000145 RID: 325
		private string m_MaxMultiEditStr;

		// Token: 0x04000146 RID: 326
		private static readonly string k_EmptyListStr = "List is empty";

		// Token: 0x0200004F RID: 79
		public new class UxmlTraits : BaseVerticalCollectionView.UxmlTraits
		{
			// Token: 0x060002E7 RID: 743 RVA: 0x0000DBE4 File Offset: 0x0000BDE4
			public override void Init(VisualElement ve, IUxmlAttributes bag, CreationContext cc)
			{
				base.Init(ve, bag, cc);
				BaseListView baseListView = (BaseListView)ve;
				baseListView.reorderMode = this.m_ReorderMode.GetValueFromBag(bag, cc);
				baseListView.showFoldoutHeader = this.m_ShowFoldoutHeader.GetValueFromBag(bag, cc);
				baseListView.headerTitle = this.m_HeaderTitle.GetValueFromBag(bag, cc);
				baseListView.showAddRemoveFooter = this.m_ShowAddRemoveFooter.GetValueFromBag(bag, cc);
				baseListView.showBoundCollectionSize = this.m_ShowBoundCollectionSize.GetValueFromBag(bag, cc);
			}

			// Token: 0x060002E8 RID: 744 RVA: 0x0000DC68 File Offset: 0x0000BE68
			protected UxmlTraits()
			{
				this.m_PickingMode.defaultValue = PickingMode.Ignore;
			}

			// Token: 0x04000147 RID: 327
			private readonly UxmlBoolAttributeDescription m_ShowFoldoutHeader = new UxmlBoolAttributeDescription
			{
				name = "show-foldout-header",
				defaultValue = false
			};

			// Token: 0x04000148 RID: 328
			private readonly UxmlStringAttributeDescription m_HeaderTitle = new UxmlStringAttributeDescription
			{
				name = "header-title",
				defaultValue = string.Empty
			};

			// Token: 0x04000149 RID: 329
			private readonly UxmlBoolAttributeDescription m_ShowAddRemoveFooter = new UxmlBoolAttributeDescription
			{
				name = "show-add-remove-footer",
				defaultValue = false
			};

			// Token: 0x0400014A RID: 330
			private readonly UxmlEnumAttributeDescription<ListViewReorderMode> m_ReorderMode = new UxmlEnumAttributeDescription<ListViewReorderMode>
			{
				name = "reorder-mode",
				defaultValue = ListViewReorderMode.Simple
			};

			// Token: 0x0400014B RID: 331
			private readonly UxmlBoolAttributeDescription m_ShowBoundCollectionSize = new UxmlBoolAttributeDescription
			{
				name = "show-bound-collection-size",
				defaultValue = true
			};
		}
	}
}
