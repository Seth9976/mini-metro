using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine.Pool;

namespace UnityEngine.UIElements
{
	// Token: 0x02000044 RID: 68
	internal abstract class VerticalVirtualizationController<T> : CollectionVirtualizationController where T : ReusableCollectionItem, new()
	{
		// Token: 0x17000081 RID: 129
		// (get) Token: 0x06000281 RID: 641 RVA: 0x0000B2E8 File Offset: 0x000094E8
		public override IEnumerable<ReusableCollectionItem> activeItems
		{
			get
			{
				return this.m_ActiveItems;
			}
		}

		// Token: 0x17000082 RID: 130
		// (get) Token: 0x06000282 RID: 642 RVA: 0x0000B2F0 File Offset: 0x000094F0
		internal int itemsCount
		{
			get
			{
				return this.m_CollectionView.itemsSource.Count;
			}
		}

		// Token: 0x06000283 RID: 643 RVA: 0x0000B302 File Offset: 0x00009502
		protected virtual bool VisibleItemPredicate(T i)
		{
			return i.rootElement.style.display == DisplayStyle.Flex;
		}

		// Token: 0x17000083 RID: 131
		// (get) Token: 0x06000284 RID: 644 RVA: 0x0000B324 File Offset: 0x00009524
		internal T firstVisibleItem
		{
			get
			{
				return this.m_ActiveItems.FirstOrDefault(this.m_VisibleItemPredicateDelegate);
			}
		}

		// Token: 0x17000084 RID: 132
		// (get) Token: 0x06000285 RID: 645 RVA: 0x0000B337 File Offset: 0x00009537
		internal T lastVisibleItem
		{
			get
			{
				return this.m_ActiveItems.LastOrDefault(this.m_VisibleItemPredicateDelegate);
			}
		}

		// Token: 0x17000085 RID: 133
		// (get) Token: 0x06000286 RID: 646 RVA: 0x0000B34A File Offset: 0x0000954A
		public override int visibleItemCount
		{
			get
			{
				return this.m_ActiveItems.Count(this.m_VisibleItemPredicateDelegate);
			}
		}

		// Token: 0x17000086 RID: 134
		// (get) Token: 0x06000287 RID: 647 RVA: 0x0000B35D File Offset: 0x0000955D
		protected SerializedVirtualizationData serializedData
		{
			get
			{
				return this.m_CollectionView.serializedVirtualizationData;
			}
		}

		// Token: 0x17000087 RID: 135
		// (get) Token: 0x06000288 RID: 648 RVA: 0x0000B36A File Offset: 0x0000956A
		// (set) Token: 0x06000289 RID: 649 RVA: 0x0000B3A8 File Offset: 0x000095A8
		public override int firstVisibleIndex
		{
			get
			{
				return Mathf.Min(this.serializedData.firstVisibleIndex, (this.m_CollectionView.viewController != null) ? (this.m_CollectionView.viewController.GetItemsCount() - 1) : this.serializedData.firstVisibleIndex);
			}
			protected set
			{
				this.serializedData.firstVisibleIndex = value;
			}
		}

		// Token: 0x17000088 RID: 136
		// (get) Token: 0x0600028A RID: 650 RVA: 0x0000B3B6 File Offset: 0x000095B6
		protected float lastHeight
		{
			get
			{
				return this.m_CollectionView.lastHeight;
			}
		}

		// Token: 0x17000089 RID: 137
		// (get) Token: 0x0600028B RID: 651 RVA: 0x0000B3C3 File Offset: 0x000095C3
		protected virtual bool alwaysRebindOnRefresh
		{
			get
			{
				return true;
			}
		}

		// Token: 0x0600028C RID: 652 RVA: 0x0000B3C8 File Offset: 0x000095C8
		protected VerticalVirtualizationController(BaseVerticalCollectionView collectionView)
			: base(collectionView.scrollView)
		{
			this.m_CollectionView = collectionView;
			this.m_ActiveItems = new List<T>();
			this.m_VisibleItemPredicateDelegate = new Func<T, bool>(this.VisibleItemPredicate);
			this.m_ScrollView.contentContainer.disableClipping = false;
		}

		// Token: 0x0600028D RID: 653 RVA: 0x0000B4A8 File Offset: 0x000096A8
		public override void Refresh(bool rebuild)
		{
			bool flag = this.m_CollectionView.HasValidDataAndBindings();
			for (int i = 0; i < this.m_ActiveItems.Count; i++)
			{
				int num = this.firstVisibleIndex + i;
				T t = this.m_ActiveItems[i];
				bool flag2 = t.rootElement.style.display == DisplayStyle.Flex;
				if (rebuild)
				{
					bool flag3 = flag;
					if (flag3)
					{
						this.m_CollectionView.viewController.InvokeUnbindItem(t, t.index);
					}
					this.m_Pool.Release(t);
				}
				else
				{
					bool flag4 = this.m_CollectionView.itemsSource != null && num >= 0 && num < this.itemsCount;
					if (flag4)
					{
						bool flag5 = !flag;
						if (!flag5)
						{
							bool flag6 = flag2 || this.alwaysRebindOnRefresh;
							if (flag6)
							{
								bool flag7 = t.index != -1;
								if (flag7)
								{
									this.m_CollectionView.viewController.InvokeUnbindItem(t, t.index);
								}
								this.Setup(t, num);
							}
						}
					}
					else
					{
						bool flag8 = flag2;
						if (flag8)
						{
							this.ReleaseItem(i--);
						}
					}
				}
			}
			if (rebuild)
			{
				this.m_Pool.Clear();
				this.m_ActiveItems.Clear();
				this.m_ScrollView.Clear();
			}
		}

		// Token: 0x0600028E RID: 654 RVA: 0x0000B634 File Offset: 0x00009834
		protected void Setup(T recycledItem, int newIndex)
		{
			bool isDragGhost = recycledItem.isDragGhost;
			bool flag = this.GetDraggedIndex() == newIndex;
			if (flag)
			{
				bool flag2 = recycledItem.index != -1;
				if (flag2)
				{
					this.m_CollectionView.viewController.InvokeUnbindItem(recycledItem, recycledItem.index);
				}
				recycledItem.SetDragGhost(true);
				recycledItem.index = this.m_DraggedItem.index;
				recycledItem.rootElement.style.display = DisplayStyle.Flex;
			}
			else
			{
				bool flag3 = isDragGhost;
				if (flag3)
				{
					recycledItem.SetDragGhost(false);
				}
				bool flag4 = newIndex >= this.itemsCount;
				if (flag4)
				{
					recycledItem.rootElement.style.display = DisplayStyle.None;
					bool flag5 = recycledItem.index >= 0 && recycledItem.index < this.itemsCount;
					if (flag5)
					{
						this.m_CollectionView.viewController.InvokeUnbindItem(recycledItem, recycledItem.index);
						recycledItem.index = -1;
					}
				}
				else
				{
					recycledItem.rootElement.style.display = DisplayStyle.Flex;
					int idForIndex = this.m_CollectionView.viewController.GetIdForIndex(newIndex);
					bool flag6 = recycledItem.index == newIndex && recycledItem.id == idForIndex;
					if (!flag6)
					{
						bool flag7 = this.m_CollectionView.showAlternatingRowBackgrounds != AlternatingRowBackground.None && newIndex % 2 == 1;
						recycledItem.rootElement.EnableInClassList(BaseVerticalCollectionView.itemAlternativeBackgroundUssClassName, flag7);
						int index = recycledItem.index;
						bool flag8 = recycledItem.index != -1;
						if (flag8)
						{
							this.m_CollectionView.viewController.InvokeUnbindItem(recycledItem, recycledItem.index);
						}
						recycledItem.index = newIndex;
						recycledItem.id = idForIndex;
						int num = newIndex - this.firstVisibleIndex;
						bool flag9 = num >= this.m_ScrollView.contentContainer.childCount;
						if (flag9)
						{
							recycledItem.rootElement.BringToFront();
						}
						else
						{
							bool flag10 = num >= 0;
							if (flag10)
							{
								recycledItem.rootElement.PlaceBehind(this.m_ScrollView.contentContainer[num]);
							}
							else
							{
								recycledItem.rootElement.SendToBack();
							}
						}
						this.m_CollectionView.viewController.InvokeBindItem(recycledItem, newIndex);
						this.HandleFocus(recycledItem, index);
					}
				}
			}
		}

		// Token: 0x0600028F RID: 655 RVA: 0x0000B918 File Offset: 0x00009B18
		public override void OnFocus(VisualElement leafTarget)
		{
			bool flag = leafTarget == this.m_ScrollView.contentContainer;
			if (!flag)
			{
				this.m_LastFocusedElementTreeChildIndexes.Clear();
				bool flag2 = this.m_ScrollView.contentContainer.FindElementInTree(leafTarget, this.m_LastFocusedElementTreeChildIndexes);
				if (flag2)
				{
					VisualElement visualElement = this.m_ScrollView.contentContainer[this.m_LastFocusedElementTreeChildIndexes[0]];
					foreach (ReusableCollectionItem reusableCollectionItem in this.activeItems)
					{
						bool flag3 = reusableCollectionItem.rootElement == visualElement;
						if (flag3)
						{
							this.m_LastFocusedElementIndex = reusableCollectionItem.index;
							break;
						}
					}
					this.m_LastFocusedElementTreeChildIndexes.RemoveAt(0);
				}
				else
				{
					this.m_LastFocusedElementIndex = -1;
				}
			}
		}

		// Token: 0x06000290 RID: 656 RVA: 0x0000B9FC File Offset: 0x00009BFC
		public override void OnBlur(VisualElement willFocus)
		{
			bool flag = willFocus == null || willFocus != this.m_ScrollView.contentContainer;
			if (flag)
			{
				this.m_LastFocusedElementTreeChildIndexes.Clear();
				this.m_LastFocusedElementIndex = -1;
			}
		}

		// Token: 0x06000291 RID: 657 RVA: 0x0000BA3C File Offset: 0x00009C3C
		private void HandleFocus(ReusableCollectionItem recycledItem, int previousIndex)
		{
			bool flag = this.m_LastFocusedElementIndex == -1;
			if (!flag)
			{
				bool flag2 = this.m_LastFocusedElementIndex == recycledItem.index;
				if (flag2)
				{
					VisualElement visualElement = recycledItem.rootElement.ElementAtTreePath(this.m_LastFocusedElementTreeChildIndexes);
					if (visualElement != null)
					{
						visualElement.Focus();
					}
				}
				else
				{
					bool flag3 = this.m_LastFocusedElementIndex != previousIndex;
					if (flag3)
					{
						VisualElement visualElement2 = recycledItem.rootElement.ElementAtTreePath(this.m_LastFocusedElementTreeChildIndexes);
						if (visualElement2 != null)
						{
							visualElement2.Blur();
						}
					}
					else
					{
						this.m_ScrollView.contentContainer.Focus();
					}
				}
			}
		}

		// Token: 0x06000292 RID: 658 RVA: 0x0000BACC File Offset: 0x00009CCC
		public override void UpdateBackground()
		{
			float num;
			bool flag = this.m_CollectionView.showAlternatingRowBackgrounds != AlternatingRowBackground.All || (num = this.m_ScrollView.contentViewport.resolvedStyle.height - this.GetExpectedContentHeight()) <= 0f;
			if (flag)
			{
				VisualElement emptyRows = this.m_EmptyRows;
				if (emptyRows != null)
				{
					emptyRows.RemoveFromHierarchy();
				}
			}
			else
			{
				bool flag2 = this.lastVisibleItem == null;
				if (!flag2)
				{
					bool flag3 = this.m_EmptyRows == null;
					if (flag3)
					{
						this.m_EmptyRows = new VisualElement
						{
							classList = { BaseVerticalCollectionView.backgroundFillUssClassName }
						};
					}
					bool flag4 = this.m_EmptyRows.parent == null;
					if (flag4)
					{
						this.m_ScrollView.contentViewport.Add(this.m_EmptyRows);
					}
					float expectedItemHeight = this.GetExpectedItemHeight(-1);
					int num2 = Mathf.FloorToInt(num / expectedItemHeight) + 1;
					bool flag5 = num2 > this.m_EmptyRows.childCount;
					if (flag5)
					{
						int num3 = num2 - this.m_EmptyRows.childCount;
						for (int i = 0; i < num3; i++)
						{
							VisualElement visualElement = new VisualElement();
							visualElement.style.flexShrink = 0f;
							this.m_EmptyRows.Add(visualElement);
						}
					}
					T t = this.lastVisibleItem;
					int num4 = ((t != null) ? t.index : (-1));
					int childCount = this.m_EmptyRows.hierarchy.childCount;
					for (int j = 0; j < childCount; j++)
					{
						VisualElement visualElement2 = this.m_EmptyRows.hierarchy[j];
						num4++;
						visualElement2.style.height = expectedItemHeight;
						visualElement2.EnableInClassList(BaseVerticalCollectionView.itemAlternativeBackgroundUssClassName, num4 % 2 == 1);
					}
				}
			}
		}

		// Token: 0x06000293 RID: 659 RVA: 0x0000BCA8 File Offset: 0x00009EA8
		internal override void StartDragItem(ReusableCollectionItem item)
		{
			this.m_DraggedItem = item as T;
			int num = this.m_ActiveItems.IndexOf(this.m_DraggedItem);
			this.m_ActiveItems.RemoveAt(num);
			T orMakeItemAtIndex = this.GetOrMakeItemAtIndex(num, num);
			this.Setup(orMakeItemAtIndex, this.m_DraggedItem.index);
		}

		// Token: 0x06000294 RID: 660 RVA: 0x0000BD08 File Offset: 0x00009F08
		internal override void EndDrag(int dropIndex)
		{
			ReusableCollectionItem recycledItemFromIndex = this.m_CollectionView.GetRecycledItemFromIndex(dropIndex);
			int num = ((recycledItemFromIndex != null) ? this.m_ScrollView.IndexOf(recycledItemFromIndex.rootElement) : this.m_ActiveItems.Count);
			this.m_ScrollView.Insert(num, this.m_DraggedItem.rootElement);
			this.m_ActiveItems.Insert(num, this.m_DraggedItem);
			for (int i = 0; i < this.m_ActiveItems.Count; i++)
			{
				T t = this.m_ActiveItems[i];
				bool isDragGhost = t.isDragGhost;
				if (isDragGhost)
				{
					t.index = -1;
					this.ReleaseItem(i);
					i--;
				}
			}
			bool flag = Math.Min(dropIndex, this.itemsCount - 1) != this.m_DraggedItem.index;
			if (flag)
			{
				bool flag2 = this.lastVisibleItem != null;
				if (flag2)
				{
					this.lastVisibleItem.rootElement.style.display = DisplayStyle.None;
				}
				bool flag3 = this.m_DraggedItem.index < dropIndex;
				if (flag3)
				{
					this.m_CollectionView.viewController.InvokeUnbindItem(this.m_DraggedItem, this.m_DraggedItem.index);
					this.m_DraggedItem.index = -1;
				}
				else
				{
					bool flag4 = recycledItemFromIndex != null;
					if (flag4)
					{
						this.m_CollectionView.viewController.InvokeUnbindItem(recycledItemFromIndex, recycledItemFromIndex.index);
						recycledItemFromIndex.index = -1;
					}
				}
			}
			this.m_DraggedItem = default(T);
		}

		// Token: 0x06000295 RID: 661 RVA: 0x0000BEC4 File Offset: 0x0000A0C4
		internal virtual T GetOrMakeItemAtIndex(int activeItemIndex = -1, int scrollViewIndex = -1)
		{
			T t = this.m_Pool.Get();
			bool flag = t.rootElement == null;
			if (flag)
			{
				this.m_CollectionView.viewController.InvokeMakeItem(t);
				t.onDestroy += this.OnDestroyItem;
			}
			t.PreAttachElement();
			bool flag2 = activeItemIndex == -1;
			if (flag2)
			{
				this.m_ActiveItems.Add(t);
			}
			else
			{
				this.m_ActiveItems.Insert(activeItemIndex, t);
			}
			bool flag3 = scrollViewIndex == -1;
			if (flag3)
			{
				this.m_ScrollView.Add(t.rootElement);
			}
			else
			{
				this.m_ScrollView.Insert(scrollViewIndex, t.rootElement);
			}
			return t;
		}

		// Token: 0x06000296 RID: 662 RVA: 0x0000BF9C File Offset: 0x0000A19C
		internal virtual void ReleaseItem(int activeItemsIndex)
		{
			T t = this.m_ActiveItems[activeItemsIndex];
			bool flag = t.index != -1;
			if (flag)
			{
				this.m_CollectionView.viewController.InvokeUnbindItem(t, t.index);
			}
			this.m_Pool.Release(t);
			this.m_ActiveItems.Remove(t);
		}

		// Token: 0x06000297 RID: 663 RVA: 0x0000C00A File Offset: 0x0000A20A
		private void OnDestroyItem(ReusableCollectionItem item)
		{
			this.m_CollectionView.viewController.InvokeDestroyItem(item);
			item.onDestroy -= this.OnDestroyItem;
		}

		// Token: 0x06000298 RID: 664 RVA: 0x0000C034 File Offset: 0x0000A234
		protected int GetDraggedIndex()
		{
			ListViewDraggerAnimated listViewDraggerAnimated = this.m_CollectionView.dragger as ListViewDraggerAnimated;
			bool flag = listViewDraggerAnimated != null && listViewDraggerAnimated.isDragging;
			int num;
			if (flag)
			{
				num = listViewDraggerAnimated.draggedItem.index;
			}
			else
			{
				num = -1;
			}
			return num;
		}

		// Token: 0x040000F5 RID: 245
		private readonly ObjectPool<T> m_Pool = new ObjectPool<T>(() => new T(), null, delegate(T i)
		{
			i.DetachElement();
		}, delegate(T i)
		{
			i.DestroyElement();
		}, true, 10, 10000);

		// Token: 0x040000F6 RID: 246
		protected BaseVerticalCollectionView m_CollectionView;

		// Token: 0x040000F7 RID: 247
		protected List<T> m_ActiveItems;

		// Token: 0x040000F8 RID: 248
		protected T m_DraggedItem;

		// Token: 0x040000F9 RID: 249
		private int m_LastFocusedElementIndex = -1;

		// Token: 0x040000FA RID: 250
		private List<int> m_LastFocusedElementTreeChildIndexes = new List<int>();

		// Token: 0x040000FB RID: 251
		protected readonly Func<T, bool> m_VisibleItemPredicateDelegate;

		// Token: 0x040000FC RID: 252
		protected List<T> m_ScrollInsertionList = new List<T>();

		// Token: 0x040000FD RID: 253
		private VisualElement m_EmptyRows;
	}
}
