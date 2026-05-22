using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using Unity.Profiling;
using UnityEngine.Pool;

namespace UnityEngine.UIElements
{
	// Token: 0x0200005C RID: 92
	public abstract class BaseVerticalCollectionView : BindableElement, ISerializationCallbackReceiver
	{
		// Token: 0x06000360 RID: 864 RVA: 0x0000FD4B File Offset: 0x0000DF4B
		internal bool HasCanStartDrag()
		{
			return this.canStartDrag != null;
		}

		// Token: 0x06000361 RID: 865 RVA: 0x0000FD58 File Offset: 0x0000DF58
		internal bool RaiseCanStartDrag(ReusableCollectionItem item, IEnumerable<int> ids)
		{
			Func<CanStartDragArgs, bool> func = this.canStartDrag;
			return func == null || func(new CanStartDragArgs((item != null) ? item.rootElement : null, (item != null) ? item.id : (-1), ids));
		}

		// Token: 0x06000362 RID: 866 RVA: 0x0000FD9C File Offset: 0x0000DF9C
		internal StartDragArgs RaiseSetupDragAndDrop(ReusableCollectionItem item, IEnumerable<int> ids, StartDragArgs args)
		{
			Func<SetupDragAndDropArgs, StartDragArgs> func = this.setupDragAndDrop;
			return (func != null) ? func(new SetupDragAndDropArgs((item != null) ? item.rootElement : null, ids, args)) : args;
		}

		// Token: 0x06000363 RID: 867 RVA: 0x0000FDD4 File Offset: 0x0000DFD4
		internal DragVisualMode RaiseHandleDragAndDrop(Vector2 pointerPosition, DragAndDropArgs dragAndDropArgs)
		{
			Func<HandleDragAndDropArgs, DragVisualMode> func = this.dragAndDropUpdate;
			return (func != null) ? func(new HandleDragAndDropArgs(pointerPosition, dragAndDropArgs)) : DragVisualMode.None;
		}

		// Token: 0x06000364 RID: 868 RVA: 0x0000FE00 File Offset: 0x0000E000
		internal DragVisualMode RaiseDrop(Vector2 pointerPosition, DragAndDropArgs dragAndDropArgs)
		{
			Func<HandleDragAndDropArgs, DragVisualMode> func = this.handleDrop;
			return (func != null) ? func(new HandleDragAndDropArgs(pointerPosition, dragAndDropArgs)) : DragVisualMode.None;
		}

		// Token: 0x170000A8 RID: 168
		// (get) Token: 0x06000365 RID: 869 RVA: 0x0000FE2B File Offset: 0x0000E02B
		// (set) Token: 0x06000366 RID: 870 RVA: 0x0000FE3F File Offset: 0x0000E03F
		public IList itemsSource
		{
			get
			{
				CollectionViewController viewController = this.viewController;
				return (viewController != null) ? viewController.itemsSource : null;
			}
			set
			{
				this.GetOrCreateViewController().itemsSource = value;
			}
		}

		// Token: 0x170000A9 RID: 169
		// (get) Token: 0x06000367 RID: 871 RVA: 0x0000FE4E File Offset: 0x0000E04E
		public override VisualElement contentContainer
		{
			get
			{
				return null;
			}
		}

		// Token: 0x170000AA RID: 170
		// (get) Token: 0x06000368 RID: 872 RVA: 0x0000FE54 File Offset: 0x0000E054
		// (set) Token: 0x06000369 RID: 873 RVA: 0x0000FE6C File Offset: 0x0000E06C
		public SelectionType selectionType
		{
			get
			{
				return this.m_SelectionType;
			}
			set
			{
				this.m_SelectionType = value;
				bool flag = this.m_SelectionType == SelectionType.None;
				if (flag)
				{
					this.ClearSelection();
				}
				else
				{
					bool flag2 = this.m_SelectionType == SelectionType.Single;
					if (flag2)
					{
						bool flag3 = this.m_Selection.indexCount > 1;
						if (flag3)
						{
							this.SetSelection(this.m_Selection.FirstIndex());
						}
					}
				}
			}
		}

		// Token: 0x170000AB RID: 171
		// (get) Token: 0x0600036A RID: 874 RVA: 0x0000FED0 File Offset: 0x0000E0D0
		public IEnumerable<object> selectedItems
		{
			get
			{
				foreach (int index in this.m_Selection.indices)
				{
					object item;
					bool flag = this.m_Selection.items.TryGetValue(index, out item);
					if (flag)
					{
						yield return item;
					}
					else
					{
						yield return null;
					}
					item = null;
				}
				List<int>.Enumerator enumerator = default(List<int>.Enumerator);
				yield break;
				yield break;
			}
		}

		// Token: 0x170000AC RID: 172
		// (get) Token: 0x0600036B RID: 875 RVA: 0x0000FEEF File Offset: 0x0000E0EF
		public IEnumerable<int> selectedIds
		{
			get
			{
				return this.m_Selection.selectedIds;
			}
		}

		// Token: 0x170000AD RID: 173
		// (get) Token: 0x0600036C RID: 876 RVA: 0x0000FEFC File Offset: 0x0000E0FC
		// (set) Token: 0x0600036D RID: 877 RVA: 0x0000FF29 File Offset: 0x0000E129
		public int selectedIndex
		{
			get
			{
				return (this.m_Selection.indexCount == 0) ? (-1) : this.m_Selection.FirstIndex();
			}
			set
			{
				this.SetSelection(value);
			}
		}

		// Token: 0x170000AE RID: 174
		// (get) Token: 0x0600036E RID: 878 RVA: 0x0000FF34 File Offset: 0x0000E134
		public IEnumerable<int> selectedIndices
		{
			get
			{
				return this.m_Selection.indices;
			}
		}

		// Token: 0x170000AF RID: 175
		// (get) Token: 0x0600036F RID: 879 RVA: 0x0000FF41 File Offset: 0x0000E141
		internal IEnumerable<ReusableCollectionItem> activeItems
		{
			get
			{
				CollectionVirtualizationController virtualizationController = this.m_VirtualizationController;
				return ((virtualizationController != null) ? virtualizationController.activeItems : null) ?? BaseVerticalCollectionView.k_EmptyItems;
			}
		}

		// Token: 0x170000B0 RID: 176
		// (get) Token: 0x06000370 RID: 880 RVA: 0x0000FF5E File Offset: 0x0000E15E
		internal ScrollView scrollView
		{
			get
			{
				return this.m_ScrollView;
			}
		}

		// Token: 0x170000B1 RID: 177
		// (get) Token: 0x06000371 RID: 881 RVA: 0x0000FF66 File Offset: 0x0000E166
		internal ListViewDragger dragger
		{
			get
			{
				return this.m_Dragger;
			}
		}

		// Token: 0x170000B2 RID: 178
		// (get) Token: 0x06000372 RID: 882 RVA: 0x0000FF6E File Offset: 0x0000E16E
		internal CollectionVirtualizationController virtualizationController
		{
			get
			{
				return this.GetOrCreateVirtualizationController();
			}
		}

		// Token: 0x170000B3 RID: 179
		// (get) Token: 0x06000373 RID: 883 RVA: 0x0000FF76 File Offset: 0x0000E176
		public CollectionViewController viewController
		{
			get
			{
				return this.m_ViewController;
			}
		}

		// Token: 0x06000374 RID: 884 RVA: 0x0000FF80 File Offset: 0x0000E180
		internal float ResolveItemHeight(float height = -1f)
		{
			return (height < 0f) ? this.fixedItemHeight : height;
		}

		// Token: 0x170000B4 RID: 180
		// (set) Token: 0x06000375 RID: 885 RVA: 0x0000FFA3 File Offset: 0x0000E1A3
		public bool showBorder
		{
			set
			{
				this.m_ScrollView.EnableInClassList(BaseVerticalCollectionView.borderUssClassName, value);
			}
		}

		// Token: 0x170000B5 RID: 181
		// (get) Token: 0x06000376 RID: 886 RVA: 0x0000FFB8 File Offset: 0x0000E1B8
		// (set) Token: 0x06000377 RID: 887 RVA: 0x00010000 File Offset: 0x0000E200
		public bool reorderable
		{
			get
			{
				ListViewDragger dragger = this.m_Dragger;
				bool? flag;
				if (dragger == null)
				{
					flag = null;
				}
				else
				{
					ICollectionDragAndDropController dragAndDropController = dragger.dragAndDropController;
					flag = ((dragAndDropController != null) ? new bool?(dragAndDropController.enableReordering) : null);
				}
				bool? flag2 = flag;
				return flag2.GetValueOrDefault();
			}
			set
			{
				ICollectionDragAndDropController dragAndDropController = this.m_Dragger.dragAndDropController;
				bool flag = dragAndDropController != null && dragAndDropController.enableReordering != value;
				if (flag)
				{
					dragAndDropController.enableReordering = value;
					this.Rebuild();
				}
			}
		}

		// Token: 0x170000B6 RID: 182
		// (set) Token: 0x06000378 RID: 888 RVA: 0x00010044 File Offset: 0x0000E244
		public bool horizontalScrollingEnabled
		{
			set
			{
				bool flag = this.m_HorizontalScrollingEnabled == value;
				if (!flag)
				{
					this.m_HorizontalScrollingEnabled = value;
					this.m_ScrollView.horizontalScrollerVisibility = (value ? ScrollerVisibility.Auto : ScrollerVisibility.Hidden);
					this.m_ScrollView.mode = (value ? ScrollViewMode.VerticalAndHorizontal : ScrollViewMode.Vertical);
				}
			}
		}

		// Token: 0x170000B7 RID: 183
		// (get) Token: 0x06000379 RID: 889 RVA: 0x00010090 File Offset: 0x0000E290
		// (set) Token: 0x0600037A RID: 890 RVA: 0x000100A8 File Offset: 0x0000E2A8
		public AlternatingRowBackground showAlternatingRowBackgrounds
		{
			get
			{
				return this.m_ShowAlternatingRowBackgrounds;
			}
			set
			{
				bool flag = this.m_ShowAlternatingRowBackgrounds == value;
				if (!flag)
				{
					this.m_ShowAlternatingRowBackgrounds = value;
					this.RefreshItems();
				}
			}
		}

		// Token: 0x170000B8 RID: 184
		// (get) Token: 0x0600037B RID: 891 RVA: 0x000100D3 File Offset: 0x0000E2D3
		// (set) Token: 0x0600037C RID: 892 RVA: 0x000100DC File Offset: 0x0000E2DC
		public CollectionVirtualizationMethod virtualizationMethod
		{
			get
			{
				return this.m_VirtualizationMethod;
			}
			set
			{
				CollectionVirtualizationMethod virtualizationMethod = this.m_VirtualizationMethod;
				this.m_VirtualizationMethod = value;
				bool flag = virtualizationMethod != value;
				if (flag)
				{
					this.CreateVirtualizationController();
					this.Rebuild();
				}
			}
		}

		// Token: 0x170000B9 RID: 185
		// (get) Token: 0x0600037D RID: 893 RVA: 0x00010113 File Offset: 0x0000E313
		// (set) Token: 0x0600037E RID: 894 RVA: 0x0001011C File Offset: 0x0000E31C
		public float fixedItemHeight
		{
			get
			{
				return this.m_FixedItemHeight;
			}
			set
			{
				bool flag = value < 0f;
				if (flag)
				{
					throw new ArgumentOutOfRangeException("fixedItemHeight", "Value needs to be positive for virtualization.");
				}
				this.m_ItemHeightIsInline = true;
				bool flag2 = Math.Abs(this.m_FixedItemHeight - value) > float.Epsilon;
				if (flag2)
				{
					this.m_FixedItemHeight = value;
					this.RefreshItems();
				}
			}
		}

		// Token: 0x170000BA RID: 186
		// (get) Token: 0x0600037F RID: 895 RVA: 0x00010175 File Offset: 0x0000E375
		internal float lastHeight
		{
			get
			{
				return this.m_LastHeight;
			}
		}

		// Token: 0x06000380 RID: 896 RVA: 0x0001017D File Offset: 0x0000E37D
		private protected virtual void CreateVirtualizationController()
		{
			this.CreateVirtualizationController<ReusableCollectionItem>();
		}

		// Token: 0x06000381 RID: 897 RVA: 0x00010188 File Offset: 0x0000E388
		internal CollectionVirtualizationController GetOrCreateVirtualizationController()
		{
			bool flag = this.m_VirtualizationController == null;
			if (flag)
			{
				this.CreateVirtualizationController();
			}
			return this.m_VirtualizationController;
		}

		// Token: 0x06000382 RID: 898 RVA: 0x000101B4 File Offset: 0x0000E3B4
		internal void CreateVirtualizationController<T>() where T : ReusableCollectionItem, new()
		{
			CollectionVirtualizationMethod virtualizationMethod = this.virtualizationMethod;
			CollectionVirtualizationMethod collectionVirtualizationMethod = virtualizationMethod;
			if (collectionVirtualizationMethod != CollectionVirtualizationMethod.FixedHeight)
			{
				if (collectionVirtualizationMethod != CollectionVirtualizationMethod.DynamicHeight)
				{
					throw new ArgumentOutOfRangeException("virtualizationMethod", this.virtualizationMethod, "Unsupported virtualizationMethod virtualization");
				}
				this.m_VirtualizationController = new DynamicHeightVirtualizationController<T>(this);
			}
			else
			{
				this.m_VirtualizationController = new FixedHeightVirtualizationController<T>(this);
			}
		}

		// Token: 0x06000383 RID: 899 RVA: 0x00010210 File Offset: 0x0000E410
		internal CollectionViewController GetOrCreateViewController()
		{
			bool flag = this.m_ViewController == null;
			if (flag)
			{
				this.SetViewController(this.CreateViewController());
			}
			return this.m_ViewController;
		}

		// Token: 0x06000384 RID: 900
		protected abstract CollectionViewController CreateViewController();

		// Token: 0x06000385 RID: 901 RVA: 0x00010244 File Offset: 0x0000E444
		public virtual void SetViewController(CollectionViewController controller)
		{
			bool flag = this.m_ViewController != null;
			if (flag)
			{
				this.m_ViewController.itemIndexChanged -= this.m_ItemIndexChangedCallback;
				this.m_ViewController.itemsSourceChanged -= this.m_ItemsSourceChangedCallback;
				this.m_ViewController.Dispose();
				this.m_ViewController = null;
			}
			this.m_ViewController = controller;
			bool flag2 = this.m_ViewController != null;
			if (flag2)
			{
				this.m_ViewController.SetView(this);
				this.m_ViewController.itemIndexChanged += this.m_ItemIndexChangedCallback;
				this.m_ViewController.itemsSourceChanged += this.m_ItemsSourceChangedCallback;
			}
		}

		// Token: 0x06000386 RID: 902 RVA: 0x000102E0 File Offset: 0x0000E4E0
		internal virtual ListViewDragger CreateDragger()
		{
			return new ListViewDragger(this);
		}

		// Token: 0x06000387 RID: 903 RVA: 0x000102F8 File Offset: 0x0000E4F8
		internal void InitializeDragAndDropController(bool enableReordering)
		{
			bool flag = this.m_Dragger != null;
			if (flag)
			{
				this.m_Dragger.UnregisterCallbacksFromTarget(true);
				this.m_Dragger.dragAndDropController = null;
				this.m_Dragger = null;
			}
			this.m_Dragger = this.CreateDragger();
			this.m_Dragger.dragAndDropController = this.CreateDragAndDropController();
			bool flag2 = this.m_Dragger.dragAndDropController == null;
			if (!flag2)
			{
				this.m_Dragger.dragAndDropController.enableReordering = enableReordering;
			}
		}

		// Token: 0x06000388 RID: 904
		internal abstract ICollectionDragAndDropController CreateDragAndDropController();

		// Token: 0x06000389 RID: 905 RVA: 0x0001037C File Offset: 0x0000E57C
		public BaseVerticalCollectionView()
		{
			base.AddToClassList(BaseVerticalCollectionView.ussClassName);
			this.m_Selection = new BaseVerticalCollectionView.Selection
			{
				selectedIds = this.m_SelectedIds
			};
			this.selectionType = SelectionType.Single;
			this.m_ScrollView = new ScrollView();
			this.m_ScrollView.AddToClassList(BaseVerticalCollectionView.listScrollViewUssClassName);
			this.m_ScrollView.verticalScroller.valueChanged += delegate(float v)
			{
				this.OnScroll(new Vector2(0f, v));
			};
			this.m_ScrollView.RegisterCallback<GeometryChangedEvent>(new EventCallback<GeometryChangedEvent>(this.OnSizeChanged), TrickleDown.NoTrickleDown);
			base.RegisterCallback<CustomStyleResolvedEvent>(new EventCallback<CustomStyleResolvedEvent>(this.OnCustomStyleResolved), TrickleDown.NoTrickleDown);
			this.m_ScrollView.contentContainer.RegisterCallback<AttachToPanelEvent>(new EventCallback<AttachToPanelEvent>(this.OnAttachToPanel), TrickleDown.NoTrickleDown);
			this.m_ScrollView.contentContainer.RegisterCallback<DetachFromPanelEvent>(new EventCallback<DetachFromPanelEvent>(this.OnDetachFromPanel), TrickleDown.NoTrickleDown);
			base.hierarchy.Add(this.m_ScrollView);
			this.m_ScrollView.contentContainer.focusable = true;
			this.m_ScrollView.contentContainer.usageHints &= ~UsageHints.GroupTransform;
			this.m_ScrollView.viewDataKey = "unity-vertical-collection-scroll-view";
			this.m_ScrollView.verticalScroller.viewDataKey = null;
			this.m_ScrollView.horizontalScroller.viewDataKey = null;
			base.focusable = true;
			base.isCompositeRoot = true;
			base.delegatesFocus = true;
			this.m_ItemIndexChangedCallback = new Action<int, int>(this.OnItemIndexChanged);
			this.m_ItemsSourceChangedCallback = new Action(this.OnItemsSourceChanged);
			this.InitializeDragAndDropController(false);
		}

		// Token: 0x0600038A RID: 906 RVA: 0x00010544 File Offset: 0x0000E744
		public BaseVerticalCollectionView(IList itemsSource, float itemHeight = -1f)
			: this()
		{
			bool flag = Math.Abs(itemHeight - -1f) > float.Epsilon;
			if (flag)
			{
				this.m_FixedItemHeight = itemHeight;
				this.m_ItemHeightIsInline = true;
			}
			bool flag2 = itemsSource != null;
			if (flag2)
			{
				this.itemsSource = itemsSource;
			}
		}

		// Token: 0x0600038B RID: 907 RVA: 0x00010594 File Offset: 0x0000E794
		public VisualElement GetRootElementForId(int id)
		{
			ReusableCollectionItem reusableCollectionItem = this.activeItems.FirstOrDefault((ReusableCollectionItem t) => t.id == id);
			return (reusableCollectionItem != null) ? reusableCollectionItem.rootElement : null;
		}

		// Token: 0x0600038C RID: 908 RVA: 0x000105D8 File Offset: 0x0000E7D8
		internal virtual bool HasValidDataAndBindings()
		{
			return this.m_ViewController != null && this.itemsSource != null;
		}

		// Token: 0x0600038D RID: 909 RVA: 0x000105FE File Offset: 0x0000E7FE
		private void OnItemIndexChanged(int srcIndex, int dstIndex)
		{
			Action<int, int> action = this.itemIndexChanged;
			if (action != null)
			{
				action(srcIndex, dstIndex);
			}
			this.RefreshItems();
		}

		// Token: 0x0600038E RID: 910 RVA: 0x0001061C File Offset: 0x0000E81C
		private void OnItemsSourceChanged()
		{
			Action action = this.itemsSourceChanged;
			if (action != null)
			{
				action();
			}
		}

		// Token: 0x0600038F RID: 911 RVA: 0x00010634 File Offset: 0x0000E834
		public void RefreshItems()
		{
			using (BaseVerticalCollectionView.k_RefreshMarker.Auto())
			{
				bool flag = this.m_ViewController == null;
				if (!flag)
				{
					IVisualElementScheduledItem rebuildScheduled = this.m_RebuildScheduled;
					bool flag2 = rebuildScheduled != null && rebuildScheduled.isActive;
					if (flag2)
					{
						this.Rebuild();
					}
					else
					{
						this.RefreshSelection();
						this.virtualizationController.Refresh(false);
						this.PostRefresh();
					}
				}
			}
		}

		// Token: 0x06000390 RID: 912 RVA: 0x000106C0 File Offset: 0x0000E8C0
		public void Rebuild()
		{
			using (BaseVerticalCollectionView.k_RebuildMarker.Auto())
			{
				bool flag = this.m_ViewController == null;
				if (!flag)
				{
					this.RefreshSelection();
					this.virtualizationController.Refresh(true);
					this.PostRefresh();
					IVisualElementScheduledItem rebuildScheduled = this.m_RebuildScheduled;
					if (rebuildScheduled != null)
					{
						rebuildScheduled.Pause();
					}
				}
			}
		}

		// Token: 0x06000391 RID: 913 RVA: 0x0001073C File Offset: 0x0000E93C
		internal void ScheduleRebuild()
		{
			bool flag = this.m_RebuildScheduled == null;
			if (flag)
			{
				this.m_RebuildScheduled = base.schedule.Execute(new Action(this.Rebuild));
			}
			else
			{
				bool flag2 = !this.m_RebuildScheduled.isActive;
				if (flag2)
				{
					this.m_RebuildScheduled.Resume();
				}
			}
		}

		// Token: 0x06000392 RID: 914 RVA: 0x00010794 File Offset: 0x0000E994
		private void RefreshSelection()
		{
			BaseVerticalCollectionView.<>c__DisplayClass172_0 CS$<>8__locals1;
			CS$<>8__locals1.<>4__this = this;
			CS$<>8__locals1.selectedIndicesChanged = false;
			CS$<>8__locals1.previousSelectionCount = this.m_Selection.indexCount;
			this.m_Selection.items.Clear();
			CollectionViewController viewController = this.viewController;
			bool flag = ((viewController != null) ? viewController.itemsSource : null) == null;
			if (flag)
			{
				this.m_Selection.ClearIndices();
				this.<RefreshSelection>g__NotifyIfChanged|172_0(ref CS$<>8__locals1);
			}
			else
			{
				bool flag2 = this.m_Selection.idCount > 0;
				if (flag2)
				{
					List<int> list;
					using (CollectionPool<List<int>, int>.Get(out list))
					{
						foreach (int num in this.m_Selection.selectedIds)
						{
							int indexForId = this.viewController.GetIndexForId(num);
							bool flag3 = indexForId < 0;
							if (flag3)
							{
								CS$<>8__locals1.selectedIndicesChanged = true;
							}
							else
							{
								bool flag4 = !this.m_Selection.ContainsIndex(indexForId);
								if (flag4)
								{
									CS$<>8__locals1.selectedIndicesChanged = true;
								}
								list.Add(indexForId);
							}
						}
						this.m_Selection.ClearIndices();
						foreach (int num2 in list)
						{
							this.m_Selection.AddIndex(num2, this.viewController.GetItemForIndex(num2));
						}
					}
				}
				this.<RefreshSelection>g__NotifyIfChanged|172_0(ref CS$<>8__locals1);
			}
		}

		// Token: 0x06000393 RID: 915 RVA: 0x00010950 File Offset: 0x0000EB50
		private protected virtual void PostRefresh()
		{
			bool flag = !this.HasValidDataAndBindings();
			if (!flag)
			{
				this.m_LastHeight = this.m_ScrollView.layout.height;
				bool flag2 = float.IsNaN(this.m_ScrollView.layout.height);
				if (!flag2)
				{
					this.Resize(this.m_ScrollView.layout.size);
				}
			}
		}

		// Token: 0x06000394 RID: 916 RVA: 0x000109C0 File Offset: 0x0000EBC0
		public void ScrollToItem(int index)
		{
			bool flag = !this.HasValidDataAndBindings();
			if (!flag)
			{
				this.virtualizationController.ScrollToItem(index);
			}
		}

		// Token: 0x06000395 RID: 917 RVA: 0x000109EC File Offset: 0x0000EBEC
		public void ScrollToItemById(int id)
		{
			bool flag = !this.HasValidDataAndBindings();
			if (!flag)
			{
				int indexForId = this.viewController.GetIndexForId(id);
				this.virtualizationController.ScrollToItem(indexForId);
			}
		}

		// Token: 0x06000396 RID: 918 RVA: 0x00010A24 File Offset: 0x0000EC24
		private void OnScroll(Vector2 offset)
		{
			bool flag = !this.HasValidDataAndBindings();
			if (!flag)
			{
				this.virtualizationController.OnScroll(offset);
			}
		}

		// Token: 0x06000397 RID: 919 RVA: 0x00010A4E File Offset: 0x0000EC4E
		private void Resize(Vector2 size)
		{
			this.virtualizationController.Resize(size);
			this.m_LastHeight = size.y;
			this.virtualizationController.UpdateBackground();
		}

		// Token: 0x06000398 RID: 920 RVA: 0x00010A78 File Offset: 0x0000EC78
		private void OnAttachToPanel(AttachToPanelEvent evt)
		{
			bool flag = evt.destinationPanel == null;
			if (!flag)
			{
				this.m_ScrollView.contentContainer.AddManipulator(this.m_NavigationManipulator = new KeyboardNavigationManipulator(new Action<KeyboardNavigationOperation, EventBase>(this.Apply)));
				this.m_ScrollView.contentContainer.RegisterCallback<PointerMoveEvent>(new EventCallback<PointerMoveEvent>(this.OnPointerMove), TrickleDown.NoTrickleDown);
				this.m_ScrollView.contentContainer.RegisterCallback<PointerDownEvent>(new EventCallback<PointerDownEvent>(this.OnPointerDown), TrickleDown.NoTrickleDown);
				this.m_ScrollView.contentContainer.RegisterCallback<PointerCancelEvent>(new EventCallback<PointerCancelEvent>(this.OnPointerCancel), TrickleDown.NoTrickleDown);
				this.m_ScrollView.contentContainer.RegisterCallback<PointerUpEvent>(new EventCallback<PointerUpEvent>(this.OnPointerUp), TrickleDown.NoTrickleDown);
			}
		}

		// Token: 0x06000399 RID: 921 RVA: 0x00010B3C File Offset: 0x0000ED3C
		private void OnDetachFromPanel(DetachFromPanelEvent evt)
		{
			bool flag = evt.originPanel == null;
			if (!flag)
			{
				this.m_ScrollView.contentContainer.RemoveManipulator(this.m_NavigationManipulator);
				this.m_ScrollView.contentContainer.UnregisterCallback<PointerMoveEvent>(new EventCallback<PointerMoveEvent>(this.OnPointerMove), TrickleDown.NoTrickleDown);
				this.m_ScrollView.contentContainer.UnregisterCallback<PointerDownEvent>(new EventCallback<PointerDownEvent>(this.OnPointerDown), TrickleDown.NoTrickleDown);
				this.m_ScrollView.contentContainer.UnregisterCallback<PointerCancelEvent>(new EventCallback<PointerCancelEvent>(this.OnPointerCancel), TrickleDown.NoTrickleDown);
				this.m_ScrollView.contentContainer.UnregisterCallback<PointerUpEvent>(new EventCallback<PointerUpEvent>(this.OnPointerUp), TrickleDown.NoTrickleDown);
			}
		}

		// Token: 0x0600039A RID: 922 RVA: 0x00010BEC File Offset: 0x0000EDEC
		private bool Apply(KeyboardNavigationOperation op, bool shiftKey, bool altKey)
		{
			BaseVerticalCollectionView.<>c__DisplayClass183_0 CS$<>8__locals1;
			CS$<>8__locals1.<>4__this = this;
			CS$<>8__locals1.shiftKey = shiftKey;
			bool flag = this.selectionType == SelectionType.None || !this.HasValidDataAndBindings();
			bool flag2;
			if (flag)
			{
				flag2 = false;
			}
			else
			{
				switch (op)
				{
				case KeyboardNavigationOperation.SelectAll:
					this.SelectAll();
					return true;
				case KeyboardNavigationOperation.Cancel:
					this.ClearSelection();
					return true;
				case KeyboardNavigationOperation.Submit:
				{
					Action<IEnumerable<object>> action = this.itemsChosen;
					if (action != null)
					{
						action(this.selectedItems);
					}
					this.ScrollToItem(this.selectedIndex);
					return true;
				}
				case KeyboardNavigationOperation.Previous:
				{
					bool flag3 = this.selectedIndex > 0;
					if (flag3)
					{
						this.<Apply>g__HandleSelectionAndScroll|183_0(this.selectedIndex - 1, ref CS$<>8__locals1);
						return true;
					}
					break;
				}
				case KeyboardNavigationOperation.Next:
				{
					bool flag4 = this.selectedIndex + 1 < this.m_ViewController.itemsSource.Count;
					if (flag4)
					{
						this.<Apply>g__HandleSelectionAndScroll|183_0(this.selectedIndex + 1, ref CS$<>8__locals1);
						return true;
					}
					break;
				}
				case KeyboardNavigationOperation.MoveRight:
				{
					bool flag5 = this.m_Selection.indexCount > 0;
					if (flag5)
					{
						return this.HandleItemNavigation(true, altKey);
					}
					break;
				}
				case KeyboardNavigationOperation.MoveLeft:
				{
					bool flag6 = this.m_Selection.indexCount > 0;
					if (flag6)
					{
						return this.HandleItemNavigation(false, altKey);
					}
					break;
				}
				case KeyboardNavigationOperation.PageUp:
				{
					bool flag7 = this.m_Selection.indexCount > 0;
					if (flag7)
					{
						int num = (this.m_IsRangeSelectionDirectionUp ? this.m_Selection.minIndex : this.m_Selection.maxIndex);
						this.<Apply>g__HandleSelectionAndScroll|183_0(Mathf.Max(0, num - (this.virtualizationController.visibleItemCount - 1)), ref CS$<>8__locals1);
					}
					return true;
				}
				case KeyboardNavigationOperation.PageDown:
				{
					bool flag8 = this.m_Selection.indexCount > 0;
					if (flag8)
					{
						int num2 = (this.m_IsRangeSelectionDirectionUp ? this.m_Selection.minIndex : this.m_Selection.maxIndex);
						this.<Apply>g__HandleSelectionAndScroll|183_0(Mathf.Min(this.viewController.itemsSource.Count - 1, num2 + (this.virtualizationController.visibleItemCount - 1)), ref CS$<>8__locals1);
					}
					return true;
				}
				case KeyboardNavigationOperation.Begin:
					this.<Apply>g__HandleSelectionAndScroll|183_0(0, ref CS$<>8__locals1);
					return true;
				case KeyboardNavigationOperation.End:
					this.<Apply>g__HandleSelectionAndScroll|183_0(this.m_ViewController.itemsSource.Count - 1, ref CS$<>8__locals1);
					return true;
				default:
					throw new ArgumentOutOfRangeException("op", op, null);
				}
				flag2 = false;
			}
			return flag2;
		}

		// Token: 0x0600039B RID: 923 RVA: 0x00010E78 File Offset: 0x0000F078
		private void Apply(KeyboardNavigationOperation op, EventBase sourceEvent)
		{
			KeyDownEvent keyDownEvent = sourceEvent as KeyDownEvent;
			bool flag;
			if (keyDownEvent == null || !keyDownEvent.shiftKey)
			{
				INavigationEvent navigationEvent = sourceEvent as INavigationEvent;
				if (navigationEvent != null)
				{
					if (navigationEvent.shiftKey)
					{
						goto IL_0030;
					}
				}
				flag = false;
				goto IL_0038;
			}
			IL_0030:
			flag = true;
			IL_0038:
			bool flag2 = flag;
			keyDownEvent = sourceEvent as KeyDownEvent;
			bool flag3;
			if (keyDownEvent == null || !keyDownEvent.altKey)
			{
				INavigationEvent navigationEvent = sourceEvent as INavigationEvent;
				if (navigationEvent != null)
				{
					if (navigationEvent.altKey)
					{
						goto IL_006C;
					}
				}
				flag3 = false;
				goto IL_0072;
			}
			IL_006C:
			flag3 = true;
			IL_0072:
			bool flag4 = flag3;
			bool flag5 = this.Apply(op, flag2, flag4);
			if (flag5)
			{
				sourceEvent.StopPropagation();
				sourceEvent.PreventDefault();
			}
		}

		// Token: 0x0600039C RID: 924 RVA: 0x00010F18 File Offset: 0x0000F118
		private protected virtual bool HandleItemNavigation(bool moveIn, bool altKey)
		{
			return false;
		}

		// Token: 0x0600039D RID: 925 RVA: 0x00010F2C File Offset: 0x0000F12C
		private void OnPointerMove(PointerMoveEvent evt)
		{
			bool flag = evt.button == 0;
			if (flag)
			{
				bool flag2 = (evt.pressedButtons & 1) == 0;
				if (flag2)
				{
					this.ProcessPointerUp(evt);
				}
				else
				{
					this.ProcessPointerDown(evt);
				}
			}
		}

		// Token: 0x0600039E RID: 926 RVA: 0x00010F70 File Offset: 0x0000F170
		private void OnPointerDown(PointerDownEvent evt)
		{
			bool flag = evt.pointerType != PointerType.mouse;
			if (flag)
			{
				this.ProcessPointerDown(evt);
				base.panel.PreventCompatibilityMouseEvents(evt.pointerId);
			}
			else
			{
				this.ProcessPointerDown(evt);
			}
		}

		// Token: 0x0600039F RID: 927 RVA: 0x00010FBC File Offset: 0x0000F1BC
		private void OnPointerCancel(PointerCancelEvent evt)
		{
			bool flag = !this.HasValidDataAndBindings();
			if (!flag)
			{
				bool flag2 = !evt.isPrimary;
				if (!flag2)
				{
					this.ClearSelection();
				}
			}
		}

		// Token: 0x060003A0 RID: 928 RVA: 0x00010FF0 File Offset: 0x0000F1F0
		private void OnPointerUp(PointerUpEvent evt)
		{
			bool flag = evt.pointerType != PointerType.mouse;
			if (flag)
			{
				this.ProcessPointerUp(evt);
				base.panel.PreventCompatibilityMouseEvents(evt.pointerId);
			}
			else
			{
				this.ProcessPointerUp(evt);
			}
		}

		// Token: 0x060003A1 RID: 929 RVA: 0x0001103C File Offset: 0x0000F23C
		private void ProcessPointerDown(IPointerEvent evt)
		{
			bool flag = !this.HasValidDataAndBindings();
			if (!flag)
			{
				bool flag2 = !evt.isPrimary;
				if (!flag2)
				{
					bool flag3 = evt.button != 0;
					if (!flag3)
					{
						bool flag4 = evt.pointerType != PointerType.mouse;
						if (flag4)
						{
							this.m_TouchDownPosition = evt.position;
							PointerDownEvent pointerDownEvent = evt as PointerDownEvent;
							long num = ((pointerDownEvent != null) ? pointerDownEvent.timestamp : 0L);
							this.m_PointerDownCount = ((num - this.m_LastPointerDownTimeStamp < (long)Event.GetDoubleClickTime()) ? (this.m_PointerDownCount + 1) : 1);
							this.m_LastPointerDownTimeStamp = num;
						}
						else
						{
							this.m_PointerDownCount = evt.clickCount;
							this.DoSelect(evt.localPosition, this.m_PointerDownCount, evt.actionKey, evt.shiftKey);
						}
					}
				}
			}
		}

		// Token: 0x060003A2 RID: 930 RVA: 0x00011114 File Offset: 0x0000F314
		private void ProcessPointerUp(IPointerEvent evt)
		{
			bool flag = !this.HasValidDataAndBindings();
			if (!flag)
			{
				bool flag2 = !evt.isPrimary;
				if (!flag2)
				{
					bool flag3 = evt.button != 0;
					if (!flag3)
					{
						bool flag4 = evt.pointerType != PointerType.mouse;
						if (flag4)
						{
							bool flag5 = (evt.position - this.m_TouchDownPosition).sqrMagnitude <= 100f;
							if (flag5)
							{
								this.DoSelect(evt.localPosition, this.m_PointerDownCount, evt.actionKey, evt.shiftKey);
							}
							PointerUpEvent pointerUpEvent = evt as PointerUpEvent;
							long num = ((pointerUpEvent != null) ? pointerUpEvent.timestamp : 0L);
							this.m_PointerDownCount = ((num - this.m_LastPointerDownTimeStamp < (long)Event.GetDoubleClickTime()) ? this.m_PointerDownCount : 0);
						}
						else
						{
							int indexFromPosition = this.virtualizationController.GetIndexFromPosition(evt.localPosition);
							bool flag6 = this.selectionType == SelectionType.Multiple && !evt.shiftKey && !evt.actionKey && this.m_Selection.indexCount > 1 && this.m_Selection.ContainsIndex(indexFromPosition);
							if (flag6)
							{
								this.ProcessSingleClick(indexFromPosition);
							}
						}
					}
				}
			}
		}

		// Token: 0x060003A3 RID: 931 RVA: 0x0001125C File Offset: 0x0000F45C
		private void DoSelect(Vector2 localPosition, int clickCount, bool actionKey, bool shiftKey)
		{
			int indexFromPosition = this.virtualizationController.GetIndexFromPosition(localPosition);
			int num = ((this.m_Selection.indexCount > 0 && this.m_Selection.FirstIndex() != indexFromPosition) ? 1 : ((clickCount > 2) ? 2 : clickCount));
			bool flag = indexFromPosition > this.viewController.itemsSource.Count - 1;
			if (!flag)
			{
				bool flag2 = this.selectionType == SelectionType.None;
				if (!flag2)
				{
					int idForIndex = this.viewController.GetIdForIndex(indexFromPosition);
					int num2 = num;
					int num3 = num2;
					if (num3 != 1)
					{
						if (num3 == 2)
						{
							bool flag3 = this.itemsChosen == null;
							if (!flag3)
							{
								bool flag4 = false;
								foreach (int num4 in this.selectedIndices)
								{
									bool flag5 = indexFromPosition == num4;
									if (flag5)
									{
										flag4 = true;
										break;
									}
								}
								this.ProcessSingleClick(indexFromPosition);
								bool flag6 = !flag4;
								if (!flag6)
								{
									Action<IEnumerable<object>> action = this.itemsChosen;
									if (action != null)
									{
										action(this.selectedItems);
									}
								}
							}
						}
					}
					else
					{
						bool flag7 = this.selectionType == SelectionType.Multiple && actionKey;
						if (flag7)
						{
							bool flag8 = this.m_Selection.ContainsId(idForIndex);
							if (flag8)
							{
								this.RemoveFromSelection(indexFromPosition);
							}
							else
							{
								this.AddToSelection(indexFromPosition);
							}
						}
						else
						{
							bool flag9 = this.selectionType == SelectionType.Multiple && shiftKey;
							if (flag9)
							{
								bool flag10 = this.m_Selection.indexCount == 0;
								if (flag10)
								{
									this.SetSelection(indexFromPosition);
								}
								else
								{
									this.DoRangeSelection(indexFromPosition);
								}
							}
							else
							{
								bool flag11 = this.selectionType == SelectionType.Multiple && this.m_Selection.ContainsIndex(indexFromPosition);
								if (flag11)
								{
									Action action2 = this.selectionNotChanged;
									if (action2 != null)
									{
										action2();
									}
								}
								else
								{
									bool flag12 = this.selectionType == SelectionType.Single && this.m_Selection.ContainsIndex(indexFromPosition);
									if (flag12)
									{
										Action action3 = this.selectionNotChanged;
										if (action3 != null)
										{
											action3();
										}
									}
									this.SetSelection(indexFromPosition);
								}
							}
						}
					}
				}
			}
		}

		// Token: 0x060003A4 RID: 932 RVA: 0x00011484 File Offset: 0x0000F684
		internal void DoRangeSelection(int rangeSelectionFinalIndex)
		{
			int num = (this.m_IsRangeSelectionDirectionUp ? this.m_Selection.maxIndex : this.m_Selection.minIndex);
			this.ClearSelectionWithoutValidation();
			List<int> list = new List<int>();
			this.m_IsRangeSelectionDirectionUp = rangeSelectionFinalIndex < num;
			bool isRangeSelectionDirectionUp = this.m_IsRangeSelectionDirectionUp;
			if (isRangeSelectionDirectionUp)
			{
				for (int i = rangeSelectionFinalIndex; i <= num; i++)
				{
					list.Add(i);
				}
			}
			else
			{
				for (int j = rangeSelectionFinalIndex; j >= num; j--)
				{
					list.Add(j);
				}
			}
			this.AddToSelection(list);
		}

		// Token: 0x060003A5 RID: 933 RVA: 0x0000FF29 File Offset: 0x0000E129
		private void ProcessSingleClick(int clickedIndex)
		{
			this.SetSelection(clickedIndex);
		}

		// Token: 0x060003A6 RID: 934 RVA: 0x00011524 File Offset: 0x0000F724
		internal void SelectAll()
		{
			bool flag = !this.HasValidDataAndBindings();
			if (!flag)
			{
				bool flag2 = this.selectionType != SelectionType.Multiple;
				if (!flag2)
				{
					for (int i = 0; i < this.m_ViewController.itemsSource.Count; i++)
					{
						int idForIndex = this.viewController.GetIdForIndex(i);
						object itemForIndex = this.viewController.GetItemForIndex(i);
						foreach (ReusableCollectionItem reusableCollectionItem in this.activeItems)
						{
							bool flag3 = reusableCollectionItem.id == idForIndex;
							if (flag3)
							{
								reusableCollectionItem.SetSelected(true);
							}
						}
						bool flag4 = !this.m_Selection.ContainsId(idForIndex);
						if (flag4)
						{
							this.m_Selection.AddId(idForIndex);
							this.m_Selection.AddIndex(i, itemForIndex);
						}
					}
					this.NotifyOfSelectionChange();
					base.SaveViewData();
				}
			}
		}

		// Token: 0x060003A7 RID: 935 RVA: 0x0001163C File Offset: 0x0000F83C
		public void AddToSelection(int index)
		{
			this.AddToSelection(new int[] { index });
		}

		// Token: 0x060003A8 RID: 936 RVA: 0x00011650 File Offset: 0x0000F850
		internal void AddToSelection(IList<int> indexes)
		{
			bool flag = !this.HasValidDataAndBindings() || indexes == null || indexes.Count == 0;
			if (!flag)
			{
				foreach (int num in indexes)
				{
					this.AddToSelectionWithoutValidation(num);
				}
				this.NotifyOfSelectionChange();
				base.SaveViewData();
			}
		}

		// Token: 0x060003A9 RID: 937 RVA: 0x000116CC File Offset: 0x0000F8CC
		private void AddToSelectionWithoutValidation(int index)
		{
			bool flag = this.m_Selection.ContainsIndex(index);
			if (!flag)
			{
				int idForIndex = this.viewController.GetIdForIndex(index);
				object itemForIndex = this.viewController.GetItemForIndex(index);
				foreach (ReusableCollectionItem reusableCollectionItem in this.activeItems)
				{
					bool flag2 = reusableCollectionItem.id == idForIndex;
					if (flag2)
					{
						reusableCollectionItem.SetSelected(true);
					}
				}
				this.m_Selection.AddId(idForIndex);
				this.m_Selection.AddIndex(index, itemForIndex);
			}
		}

		// Token: 0x060003AA RID: 938 RVA: 0x00011778 File Offset: 0x0000F978
		public void RemoveFromSelection(int index)
		{
			bool flag = !this.HasValidDataAndBindings();
			if (!flag)
			{
				this.RemoveFromSelectionWithoutValidation(index);
				this.NotifyOfSelectionChange();
				base.SaveViewData();
			}
		}

		// Token: 0x060003AB RID: 939 RVA: 0x000117AC File Offset: 0x0000F9AC
		private void RemoveFromSelectionWithoutValidation(int index)
		{
			bool flag = !this.m_Selection.TryRemove(index);
			if (!flag)
			{
				int idForIndex = this.viewController.GetIdForIndex(index);
				foreach (ReusableCollectionItem reusableCollectionItem in this.activeItems)
				{
					bool flag2 = reusableCollectionItem.id == idForIndex;
					if (flag2)
					{
						reusableCollectionItem.SetSelected(false);
					}
				}
				this.m_Selection.RemoveId(idForIndex);
			}
		}

		// Token: 0x060003AC RID: 940 RVA: 0x0001183C File Offset: 0x0000FA3C
		public void SetSelection(int index)
		{
			bool flag = index < 0;
			if (flag)
			{
				this.ClearSelection();
			}
			else
			{
				this.SetSelection(new int[] { index });
			}
		}

		// Token: 0x060003AD RID: 941 RVA: 0x0001186D File Offset: 0x0000FA6D
		public void SetSelection(IEnumerable<int> indices)
		{
			this.SetSelectionInternal(indices, true);
		}

		// Token: 0x060003AE RID: 942 RVA: 0x00011879 File Offset: 0x0000FA79
		public void SetSelectionWithoutNotify(IEnumerable<int> indices)
		{
			this.SetSelectionInternal(indices, false);
		}

		// Token: 0x060003AF RID: 943 RVA: 0x00011888 File Offset: 0x0000FA88
		internal void SetSelectionInternal(IEnumerable<int> indices, bool sendNotification)
		{
			bool flag = !this.HasValidDataAndBindings() || indices == null;
			if (!flag)
			{
				bool flag2 = this.MatchesExistingSelection(indices);
				if (!flag2)
				{
					this.ClearSelectionWithoutValidation();
					ICollection collection = indices as ICollection;
					bool flag3 = collection != null && this.m_Selection.capacity < collection.Count;
					if (flag3)
					{
						this.m_Selection.capacity = collection.Count;
					}
					foreach (int num in indices)
					{
						this.AddToSelectionWithoutValidation(num);
					}
					if (sendNotification)
					{
						this.NotifyOfSelectionChange();
					}
					base.SaveViewData();
				}
			}
		}

		// Token: 0x060003B0 RID: 944 RVA: 0x00011958 File Offset: 0x0000FB58
		private bool MatchesExistingSelection(IEnumerable<int> indices)
		{
			IList<int> list = indices as IList<int>;
			List<int> list2 = null;
			bool flag3;
			try
			{
				bool flag = list == null;
				if (flag)
				{
					list2 = CollectionPool<List<int>, int>.Get();
					list2.AddRange(indices);
					list = list2;
				}
				bool flag2 = list.Count != this.m_Selection.indexCount;
				if (flag2)
				{
					flag3 = false;
				}
				else
				{
					for (int i = 0; i < list.Count; i++)
					{
						bool flag4 = list[i] != this.m_Selection.indices[i];
						if (flag4)
						{
							return false;
						}
					}
					flag3 = true;
				}
			}
			finally
			{
				bool flag5 = list2 != null;
				if (flag5)
				{
					CollectionPool<List<int>, int>.Release(list2);
				}
			}
			return flag3;
		}

		// Token: 0x060003B1 RID: 945 RVA: 0x00011A1C File Offset: 0x0000FC1C
		private void NotifyOfSelectionChange()
		{
			bool flag = !this.HasValidDataAndBindings();
			if (!flag)
			{
				Action<IEnumerable<object>> action = this.selectionChanged;
				if (action != null)
				{
					action(this.selectedItems);
				}
				Action<IEnumerable<int>> action2 = this.selectedIndicesChanged;
				if (action2 != null)
				{
					action2(this.m_Selection.indices);
				}
			}
		}

		// Token: 0x060003B2 RID: 946 RVA: 0x00011A70 File Offset: 0x0000FC70
		public void ClearSelection()
		{
			bool flag = !this.HasValidDataAndBindings() || this.m_Selection.idCount == 0;
			if (!flag)
			{
				this.ClearSelectionWithoutValidation();
				this.NotifyOfSelectionChange();
			}
		}

		// Token: 0x060003B3 RID: 947 RVA: 0x00011AAC File Offset: 0x0000FCAC
		private void ClearSelectionWithoutValidation()
		{
			foreach (ReusableCollectionItem reusableCollectionItem in this.activeItems)
			{
				reusableCollectionItem.SetSelected(false);
			}
			this.m_Selection.Clear();
		}

		// Token: 0x060003B4 RID: 948 RVA: 0x00011B0C File Offset: 0x0000FD0C
		internal override void OnViewDataReady()
		{
			base.OnViewDataReady();
			string fullHierarchicalViewDataKey = base.GetFullHierarchicalViewDataKey();
			base.OverwriteFromViewData(this, fullHierarchicalViewDataKey);
			this.m_ScrollView.UpdateContentViewTransform();
		}

		// Token: 0x060003B5 RID: 949 RVA: 0x00011B40 File Offset: 0x0000FD40
		[EventInterest(new Type[]
		{
			typeof(PointerUpEvent),
			typeof(FocusEvent),
			typeof(NavigationSubmitEvent),
			typeof(BlurEvent)
		})]
		protected override void ExecuteDefaultAction(EventBase evt)
		{
			base.ExecuteDefaultAction(evt);
			bool flag = evt.eventTypeId == EventBase<PointerUpEvent>.TypeId();
			if (flag)
			{
				ListViewDragger dragger = this.m_Dragger;
				if (dragger != null)
				{
					dragger.OnPointerUpEvent((PointerUpEvent)evt);
				}
			}
			else
			{
				bool flag2 = evt.eventTypeId == EventBase<FocusEvent>.TypeId();
				if (flag2)
				{
					CollectionVirtualizationController virtualizationController = this.m_VirtualizationController;
					if (virtualizationController != null)
					{
						virtualizationController.OnFocus(evt.leafTarget as VisualElement);
					}
				}
				else
				{
					bool flag3 = evt.eventTypeId == EventBase<BlurEvent>.TypeId();
					if (flag3)
					{
						BlurEvent blurEvent = evt as BlurEvent;
						CollectionVirtualizationController virtualizationController2 = this.m_VirtualizationController;
						if (virtualizationController2 != null)
						{
							virtualizationController2.OnBlur(((blurEvent != null) ? blurEvent.relatedTarget : null) as VisualElement);
						}
					}
					else
					{
						bool flag4 = evt.eventTypeId == EventBase<NavigationSubmitEvent>.TypeId();
						if (flag4)
						{
							bool flag5 = evt.target == this;
							if (flag5)
							{
								this.m_ScrollView.contentContainer.Focus();
							}
						}
					}
				}
			}
		}

		// Token: 0x060003B6 RID: 950 RVA: 0x00011C30 File Offset: 0x0000FE30
		private void OnSizeChanged(GeometryChangedEvent evt)
		{
			bool flag = !this.HasValidDataAndBindings();
			if (!flag)
			{
				bool flag2 = Mathf.Approximately(evt.newRect.width, evt.oldRect.width) && Mathf.Approximately(evt.newRect.height, evt.oldRect.height);
				if (!flag2)
				{
					this.Resize(evt.newRect.size);
				}
			}
		}

		// Token: 0x060003B7 RID: 951 RVA: 0x00011CB0 File Offset: 0x0000FEB0
		private void OnCustomStyleResolved(CustomStyleResolvedEvent e)
		{
			int num;
			bool flag = !this.m_ItemHeightIsInline && e.customStyle.TryGetValue(BaseVerticalCollectionView.s_ItemHeightProperty, out num);
			if (flag)
			{
				bool flag2 = Math.Abs(this.m_FixedItemHeight - (float)num) > float.Epsilon;
				if (flag2)
				{
					this.m_FixedItemHeight = (float)num;
					this.RefreshItems();
				}
			}
		}

		// Token: 0x060003B8 RID: 952 RVA: 0x00002F4A File Offset: 0x0000114A
		void ISerializationCallbackReceiver.OnBeforeSerialize()
		{
		}

		// Token: 0x060003B9 RID: 953 RVA: 0x00011D0B File Offset: 0x0000FF0B
		void ISerializationCallbackReceiver.OnAfterDeserialize()
		{
			this.m_Selection.selectedIds = this.m_SelectedIds;
			this.RefreshItems();
		}

		// Token: 0x060003BC RID: 956 RVA: 0x00011E48 File Offset: 0x00010048
		[CompilerGenerated]
		private void <RefreshSelection>g__NotifyIfChanged|172_0(ref BaseVerticalCollectionView.<>c__DisplayClass172_0 A_1)
		{
			bool flag = A_1.selectedIndicesChanged || this.m_Selection.indexCount != A_1.previousSelectionCount;
			if (flag)
			{
				this.NotifyOfSelectionChange();
			}
		}

		// Token: 0x060003BD RID: 957 RVA: 0x00011E84 File Offset: 0x00010084
		[CompilerGenerated]
		private void <Apply>g__HandleSelectionAndScroll|183_0(int index, ref BaseVerticalCollectionView.<>c__DisplayClass183_0 A_2)
		{
			bool flag = index < 0 || index >= this.m_ViewController.itemsSource.Count;
			if (!flag)
			{
				bool flag2 = ((this.selectionType == SelectionType.Multiple) & A_2.shiftKey) && this.m_Selection.indexCount != 0;
				if (flag2)
				{
					this.DoRangeSelection(index);
				}
				else
				{
					this.selectedIndex = index;
				}
				this.ScrollToItem(index);
			}
		}

		// Token: 0x04000194 RID: 404
		private static readonly ProfilerMarker k_RefreshMarker = new ProfilerMarker("BaseVerticalCollectionView.RefreshItems");

		// Token: 0x04000195 RID: 405
		private static readonly ProfilerMarker k_RebuildMarker = new ProfilerMarker("BaseVerticalCollectionView.Rebuild");

		// Token: 0x04000196 RID: 406
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		[CompilerGenerated]
		private Action<IEnumerable<object>> itemsChosen;

		// Token: 0x04000197 RID: 407
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		[CompilerGenerated]
		private Action<IEnumerable<object>> selectionChanged;

		// Token: 0x04000198 RID: 408
		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private Action<IEnumerable<int>> selectedIndicesChanged;

		// Token: 0x04000199 RID: 409
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		[CompilerGenerated]
		private Action<int, int> itemIndexChanged;

		// Token: 0x0400019A RID: 410
		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private Action itemsSourceChanged;

		// Token: 0x0400019B RID: 411
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		[CompilerGenerated]
		private Action selectionNotChanged;

		// Token: 0x0400019C RID: 412
		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private Func<CanStartDragArgs, bool> canStartDrag;

		// Token: 0x0400019D RID: 413
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		[CompilerGenerated]
		private Func<SetupDragAndDropArgs, StartDragArgs> setupDragAndDrop;

		// Token: 0x0400019E RID: 414
		[CompilerGenerated]
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		private Func<HandleDragAndDropArgs, DragVisualMode> dragAndDropUpdate;

		// Token: 0x0400019F RID: 415
		[DebuggerBrowsable(DebuggerBrowsableState.Never)]
		[CompilerGenerated]
		private Func<HandleDragAndDropArgs, DragVisualMode> handleDrop;

		// Token: 0x040001A0 RID: 416
		private SelectionType m_SelectionType;

		// Token: 0x040001A1 RID: 417
		private static readonly List<ReusableCollectionItem> k_EmptyItems = new List<ReusableCollectionItem>();

		// Token: 0x040001A2 RID: 418
		private bool m_HorizontalScrollingEnabled;

		// Token: 0x040001A3 RID: 419
		[SerializeField]
		private AlternatingRowBackground m_ShowAlternatingRowBackgrounds = AlternatingRowBackground.None;

		// Token: 0x040001A4 RID: 420
		internal static readonly int s_DefaultItemHeight = 22;

		// Token: 0x040001A5 RID: 421
		internal float m_FixedItemHeight = (float)BaseVerticalCollectionView.s_DefaultItemHeight;

		// Token: 0x040001A6 RID: 422
		internal bool m_ItemHeightIsInline;

		// Token: 0x040001A7 RID: 423
		private CollectionVirtualizationMethod m_VirtualizationMethod;

		// Token: 0x040001A8 RID: 424
		private readonly ScrollView m_ScrollView;

		// Token: 0x040001A9 RID: 425
		private CollectionViewController m_ViewController;

		// Token: 0x040001AA RID: 426
		private CollectionVirtualizationController m_VirtualizationController;

		// Token: 0x040001AB RID: 427
		private KeyboardNavigationManipulator m_NavigationManipulator;

		// Token: 0x040001AC RID: 428
		[SerializeField]
		internal SerializedVirtualizationData serializedVirtualizationData = new SerializedVirtualizationData();

		// Token: 0x040001AD RID: 429
		[SerializeField]
		private readonly List<int> m_SelectedIds = new List<int>();

		// Token: 0x040001AE RID: 430
		private readonly BaseVerticalCollectionView.Selection m_Selection;

		// Token: 0x040001AF RID: 431
		private float m_LastHeight;

		// Token: 0x040001B0 RID: 432
		private bool m_IsRangeSelectionDirectionUp;

		// Token: 0x040001B1 RID: 433
		private ListViewDragger m_Dragger;

		// Token: 0x040001B2 RID: 434
		internal static CustomStyleProperty<int> s_ItemHeightProperty = new CustomStyleProperty<int>("--unity-item-height");

		// Token: 0x040001B3 RID: 435
		private Action<int, int> m_ItemIndexChangedCallback;

		// Token: 0x040001B4 RID: 436
		private Action m_ItemsSourceChangedCallback;

		// Token: 0x040001B5 RID: 437
		internal IVisualElementScheduledItem m_RebuildScheduled;

		// Token: 0x040001B6 RID: 438
		public static readonly string ussClassName = "unity-collection-view";

		// Token: 0x040001B7 RID: 439
		public static readonly string borderUssClassName = BaseVerticalCollectionView.ussClassName + "--with-border";

		// Token: 0x040001B8 RID: 440
		public static readonly string itemUssClassName = BaseVerticalCollectionView.ussClassName + "__item";

		// Token: 0x040001B9 RID: 441
		public static readonly string dragHoverBarUssClassName = BaseVerticalCollectionView.ussClassName + "__drag-hover-bar";

		// Token: 0x040001BA RID: 442
		public static readonly string dragHoverMarkerUssClassName = BaseVerticalCollectionView.ussClassName + "__drag-hover-marker";

		// Token: 0x040001BB RID: 443
		public static readonly string itemDragHoverUssClassName = BaseVerticalCollectionView.itemUssClassName + "--drag-hover";

		// Token: 0x040001BC RID: 444
		public static readonly string itemSelectedVariantUssClassName = BaseVerticalCollectionView.itemUssClassName + "--selected";

		// Token: 0x040001BD RID: 445
		public static readonly string itemAlternativeBackgroundUssClassName = BaseVerticalCollectionView.itemUssClassName + "--alternative-background";

		// Token: 0x040001BE RID: 446
		public static readonly string listScrollViewUssClassName = BaseVerticalCollectionView.ussClassName + "__scroll-view";

		// Token: 0x040001BF RID: 447
		internal static readonly string backgroundFillUssClassName = BaseVerticalCollectionView.ussClassName + "__background-fill";

		// Token: 0x040001C0 RID: 448
		private Vector3 m_TouchDownPosition;

		// Token: 0x040001C1 RID: 449
		private long m_LastPointerDownTimeStamp;

		// Token: 0x040001C2 RID: 450
		private int m_PointerDownCount;

		// Token: 0x0200005D RID: 93
		public new class UxmlTraits : BindableElement.UxmlTraits
		{
			// Token: 0x060003BE RID: 958 RVA: 0x00011EFC File Offset: 0x000100FC
			public UxmlTraits()
			{
				base.focusable.defaultValue = true;
			}

			// Token: 0x060003BF RID: 959 RVA: 0x00012014 File Offset: 0x00010214
			public override void Init(VisualElement ve, IUxmlAttributes bag, CreationContext cc)
			{
				base.Init(ve, bag, cc);
				int num = 0;
				BaseVerticalCollectionView baseVerticalCollectionView = (BaseVerticalCollectionView)ve;
				baseVerticalCollectionView.reorderable = this.m_Reorderable.GetValueFromBag(bag, cc);
				bool flag = this.m_FixedItemHeight.TryGetValueFromBag(bag, cc, ref num);
				if (flag)
				{
					baseVerticalCollectionView.fixedItemHeight = (float)num;
				}
				baseVerticalCollectionView.virtualizationMethod = this.m_VirtualizationMethod.GetValueFromBag(bag, cc);
				baseVerticalCollectionView.showBorder = this.m_ShowBorder.GetValueFromBag(bag, cc);
				baseVerticalCollectionView.selectionType = this.m_SelectionType.GetValueFromBag(bag, cc);
				baseVerticalCollectionView.showAlternatingRowBackgrounds = this.m_ShowAlternatingRowBackgrounds.GetValueFromBag(bag, cc);
				baseVerticalCollectionView.horizontalScrollingEnabled = this.m_HorizontalScrollingEnabled.GetValueFromBag(bag, cc);
			}

			// Token: 0x040001C3 RID: 451
			private readonly UxmlIntAttributeDescription m_FixedItemHeight = new UxmlIntAttributeDescription
			{
				name = "fixed-item-height",
				obsoleteNames = new string[] { "itemHeight, item-height" },
				defaultValue = BaseVerticalCollectionView.s_DefaultItemHeight
			};

			// Token: 0x040001C4 RID: 452
			private readonly UxmlEnumAttributeDescription<CollectionVirtualizationMethod> m_VirtualizationMethod = new UxmlEnumAttributeDescription<CollectionVirtualizationMethod>
			{
				name = "virtualization-method",
				defaultValue = CollectionVirtualizationMethod.FixedHeight
			};

			// Token: 0x040001C5 RID: 453
			private readonly UxmlBoolAttributeDescription m_ShowBorder = new UxmlBoolAttributeDescription
			{
				name = "show-border",
				defaultValue = false
			};

			// Token: 0x040001C6 RID: 454
			private readonly UxmlEnumAttributeDescription<SelectionType> m_SelectionType = new UxmlEnumAttributeDescription<SelectionType>
			{
				name = "selection-type",
				defaultValue = SelectionType.Single
			};

			// Token: 0x040001C7 RID: 455
			private readonly UxmlEnumAttributeDescription<AlternatingRowBackground> m_ShowAlternatingRowBackgrounds = new UxmlEnumAttributeDescription<AlternatingRowBackground>
			{
				name = "show-alternating-row-backgrounds",
				defaultValue = AlternatingRowBackground.None
			};

			// Token: 0x040001C8 RID: 456
			private readonly UxmlBoolAttributeDescription m_Reorderable = new UxmlBoolAttributeDescription
			{
				name = "reorderable",
				defaultValue = false
			};

			// Token: 0x040001C9 RID: 457
			private readonly UxmlBoolAttributeDescription m_HorizontalScrollingEnabled = new UxmlBoolAttributeDescription
			{
				name = "horizontal-scrolling",
				defaultValue = false
			};
		}

		// Token: 0x0200005E RID: 94
		private class Selection
		{
			// Token: 0x170000BB RID: 187
			// (get) Token: 0x060003C0 RID: 960 RVA: 0x000120CB File Offset: 0x000102CB
			// (set) Token: 0x060003C1 RID: 961 RVA: 0x000120D3 File Offset: 0x000102D3
			public List<int> selectedIds { get; set; }

			// Token: 0x170000BC RID: 188
			// (get) Token: 0x060003C2 RID: 962 RVA: 0x000120DC File Offset: 0x000102DC
			public int indexCount
			{
				get
				{
					return this.indices.Count;
				}
			}

			// Token: 0x170000BD RID: 189
			// (get) Token: 0x060003C3 RID: 963 RVA: 0x000120E9 File Offset: 0x000102E9
			public int idCount
			{
				get
				{
					return this.selectedIds.Count;
				}
			}

			// Token: 0x170000BE RID: 190
			// (get) Token: 0x060003C4 RID: 964 RVA: 0x000120F8 File Offset: 0x000102F8
			public int minIndex
			{
				get
				{
					bool flag = this.m_MinIndex == -1;
					if (flag)
					{
						this.m_MinIndex = this.indices.Min();
					}
					return this.m_MinIndex;
				}
			}

			// Token: 0x170000BF RID: 191
			// (get) Token: 0x060003C5 RID: 965 RVA: 0x00012130 File Offset: 0x00010330
			public int maxIndex
			{
				get
				{
					bool flag = this.m_MaxIndex == -1;
					if (flag)
					{
						this.m_MaxIndex = this.indices.Max();
					}
					return this.m_MaxIndex;
				}
			}

			// Token: 0x170000C0 RID: 192
			// (get) Token: 0x060003C6 RID: 966 RVA: 0x00012166 File Offset: 0x00010366
			// (set) Token: 0x060003C7 RID: 967 RVA: 0x00012174 File Offset: 0x00010374
			public int capacity
			{
				get
				{
					return this.indices.Capacity;
				}
				set
				{
					this.indices.Capacity = value;
					bool flag = this.selectedIds.Capacity < value;
					if (flag)
					{
						this.selectedIds.Capacity = value;
					}
				}
			}

			// Token: 0x060003C8 RID: 968 RVA: 0x000121AE File Offset: 0x000103AE
			public int FirstIndex()
			{
				return (this.indices.Count > 0) ? this.indices[0] : (-1);
			}

			// Token: 0x060003C9 RID: 969 RVA: 0x000121CD File Offset: 0x000103CD
			public bool ContainsIndex(int index)
			{
				return this.m_IndexLookup.Contains(index);
			}

			// Token: 0x060003CA RID: 970 RVA: 0x000121DB File Offset: 0x000103DB
			public bool ContainsId(int id)
			{
				return this.m_IdLookup.Contains(id);
			}

			// Token: 0x060003CB RID: 971 RVA: 0x000121E9 File Offset: 0x000103E9
			public void AddId(int id)
			{
				this.selectedIds.Add(id);
				this.m_IdLookup.Add(id);
			}

			// Token: 0x060003CC RID: 972 RVA: 0x00012208 File Offset: 0x00010408
			public void AddIndex(int index, object obj)
			{
				this.m_IndexLookup.Add(index);
				this.indices.Add(index);
				this.items[index] = obj;
				bool flag = index < this.m_MinIndex;
				if (flag)
				{
					this.m_MinIndex = index;
				}
				bool flag2 = index > this.m_MaxIndex;
				if (flag2)
				{
					this.m_MaxIndex = index;
				}
			}

			// Token: 0x060003CD RID: 973 RVA: 0x00012268 File Offset: 0x00010468
			public bool TryRemove(int index)
			{
				bool flag = !this.m_IndexLookup.Remove(index);
				bool flag2;
				if (flag)
				{
					flag2 = false;
				}
				else
				{
					int num = this.indices.IndexOf(index);
					bool flag3 = num >= 0;
					if (flag3)
					{
						this.indices.RemoveAt(num);
						this.items.Remove(index);
						bool flag4 = index == this.m_MinIndex;
						if (flag4)
						{
							this.m_MinIndex = -1;
						}
						bool flag5 = index == this.m_MaxIndex;
						if (flag5)
						{
							this.m_MaxIndex = -1;
						}
					}
					flag2 = true;
				}
				return flag2;
			}

			// Token: 0x060003CE RID: 974 RVA: 0x000122F2 File Offset: 0x000104F2
			public void RemoveId(int id)
			{
				this.selectedIds.Remove(id);
				this.m_IdLookup.Remove(id);
			}

			// Token: 0x060003CF RID: 975 RVA: 0x0001230F File Offset: 0x0001050F
			public void ClearItems()
			{
				this.items.Clear();
			}

			// Token: 0x060003D0 RID: 976 RVA: 0x0001231E File Offset: 0x0001051E
			public void ClearIds()
			{
				this.m_IdLookup.Clear();
				this.selectedIds.Clear();
			}

			// Token: 0x060003D1 RID: 977 RVA: 0x00012339 File Offset: 0x00010539
			public void ClearIndices()
			{
				this.m_IndexLookup.Clear();
				this.indices.Clear();
				this.m_MinIndex = -1;
				this.m_MaxIndex = -1;
			}

			// Token: 0x060003D2 RID: 978 RVA: 0x00012362 File Offset: 0x00010562
			public void Clear()
			{
				this.ClearItems();
				this.ClearIds();
				this.ClearIndices();
			}

			// Token: 0x040001CA RID: 458
			private readonly HashSet<int> m_IndexLookup = new HashSet<int>();

			// Token: 0x040001CB RID: 459
			private readonly HashSet<int> m_IdLookup = new HashSet<int>();

			// Token: 0x040001CC RID: 460
			private int m_MinIndex = -1;

			// Token: 0x040001CD RID: 461
			private int m_MaxIndex = -1;

			// Token: 0x040001CF RID: 463
			public readonly List<int> indices = new List<int>();

			// Token: 0x040001D0 RID: 464
			public readonly Dictionary<int, object> items = new Dictionary<int, object>();
		}
	}
}
