using System;
using UnityEngine.UIElements.Experimental;

namespace UnityEngine.UIElements
{
	// Token: 0x02000156 RID: 342
	internal class ListViewDraggerAnimated : ListViewDragger
	{
		// Token: 0x170001E3 RID: 483
		// (get) Token: 0x06000966 RID: 2406 RVA: 0x0002B494 File Offset: 0x00029694
		// (set) Token: 0x06000967 RID: 2407 RVA: 0x0002B49C File Offset: 0x0002969C
		public bool isDragging { get; private set; }

		// Token: 0x170001E4 RID: 484
		// (get) Token: 0x06000968 RID: 2408 RVA: 0x0002B4A5 File Offset: 0x000296A5
		public ReusableCollectionItem draggedItem
		{
			get
			{
				return this.m_Item;
			}
		}

		// Token: 0x170001E5 RID: 485
		// (get) Token: 0x06000969 RID: 2409 RVA: 0x000080AE File Offset: 0x000062AE
		protected override bool supportsDragEvents
		{
			get
			{
				return false;
			}
		}

		// Token: 0x0600096A RID: 2410 RVA: 0x0002B4AD File Offset: 0x000296AD
		public ListViewDraggerAnimated(BaseVerticalCollectionView listView)
			: base(listView)
		{
		}

		// Token: 0x0600096B RID: 2411 RVA: 0x0002B4B8 File Offset: 0x000296B8
		protected internal override StartDragArgs StartDrag(Vector3 pointerPosition)
		{
			base.targetView.ClearSelection();
			ReusableCollectionItem recycledItem = base.GetRecycledItem(pointerPosition);
			bool flag = recycledItem == null;
			StartDragArgs startDragArgs;
			if (flag)
			{
				startDragArgs = new StartDragArgs(string.Empty, DragVisualMode.Rejected);
			}
			else
			{
				base.targetView.SetSelection(recycledItem.index);
				this.isDragging = true;
				this.m_Item = recycledItem;
				base.targetView.virtualizationController.StartDragItem(this.m_Item);
				float y = this.m_Item.rootElement.layout.y;
				this.m_SelectionHeight = this.m_Item.rootElement.layout.height;
				this.m_Item.rootElement.style.position = Position.Absolute;
				this.m_Item.rootElement.style.height = this.m_Item.rootElement.layout.height;
				this.m_Item.rootElement.style.width = this.m_Item.rootElement.layout.width;
				this.m_Item.rootElement.style.top = y;
				this.m_DragStartIndex = this.m_Item.index;
				this.m_CurrentIndex = this.m_DragStartIndex;
				this.m_CurrentPointerPosition = pointerPosition;
				this.m_LocalOffsetOnStart = base.targetScrollView.contentContainer.WorldToLocal(pointerPosition).y - y;
				ReusableCollectionItem recycledItemFromIndex = base.targetView.GetRecycledItemFromIndex(this.m_CurrentIndex + 1);
				bool flag2 = recycledItemFromIndex != null;
				if (flag2)
				{
					this.m_OffsetItem = recycledItemFromIndex;
					this.Animate(this.m_OffsetItem, this.m_SelectionHeight);
					this.m_OffsetItem.rootElement.style.paddingTop = this.m_SelectionHeight;
					bool flag3 = base.targetView.virtualizationMethod == CollectionVirtualizationMethod.FixedHeight;
					if (flag3)
					{
						this.m_OffsetItem.rootElement.style.height = base.targetView.fixedItemHeight + this.m_SelectionHeight;
					}
				}
				startDragArgs = base.dragAndDropController.SetupDragAndDrop(new int[] { this.m_Item.index }, true);
			}
			return startDragArgs;
		}

		// Token: 0x0600096C RID: 2412 RVA: 0x0002B710 File Offset: 0x00029910
		protected internal override void UpdateDrag(Vector3 pointerPosition)
		{
			bool flag = this.m_Item == null;
			if (!flag)
			{
				base.HandleDragAndScroll(pointerPosition);
				this.m_CurrentPointerPosition = pointerPosition;
				Vector2 vector = base.targetScrollView.contentContainer.WorldToLocal(this.m_CurrentPointerPosition);
				Rect layout = this.m_Item.rootElement.layout;
				float height = base.targetScrollView.contentContainer.layout.height;
				layout.y = Mathf.Clamp(vector.y - this.m_LocalOffsetOnStart, 0f, height - this.m_SelectionHeight);
				float num = base.targetScrollView.contentContainer.resolvedStyle.paddingTop;
				this.m_CurrentIndex = -1;
				foreach (ReusableCollectionItem reusableCollectionItem in base.targetView.activeItems)
				{
					bool flag2 = reusableCollectionItem.index < 0 || (reusableCollectionItem.rootElement.style.display == DisplayStyle.None && !reusableCollectionItem.isDragGhost);
					if (!flag2)
					{
						bool flag3 = reusableCollectionItem.index == this.m_Item.index && reusableCollectionItem.index < base.targetView.itemsSource.Count - 1;
						if (flag3)
						{
							float expectedItemHeight = base.targetView.virtualizationController.GetExpectedItemHeight(reusableCollectionItem.index + 1);
							bool flag4 = layout.y <= num + expectedItemHeight * 0.5f;
							if (flag4)
							{
								this.m_CurrentIndex = reusableCollectionItem.index;
							}
						}
						else
						{
							float expectedItemHeight2 = base.targetView.virtualizationController.GetExpectedItemHeight(reusableCollectionItem.index);
							bool flag5 = layout.y <= num + expectedItemHeight2 * 0.5f;
							if (flag5)
							{
								bool flag6 = this.m_CurrentIndex == -1;
								if (flag6)
								{
									this.m_CurrentIndex = reusableCollectionItem.index;
								}
								bool flag7 = this.m_OffsetItem == reusableCollectionItem;
								if (flag7)
								{
									break;
								}
								this.Animate(this.m_OffsetItem, 0f);
								this.Animate(reusableCollectionItem, this.m_SelectionHeight);
								this.m_OffsetItem = reusableCollectionItem;
								break;
							}
							else
							{
								num += expectedItemHeight2;
							}
						}
					}
				}
				bool flag8 = this.m_CurrentIndex == -1;
				if (flag8)
				{
					this.m_CurrentIndex = base.targetView.itemsSource.Count;
					this.Animate(this.m_OffsetItem, 0f);
					this.m_OffsetItem = null;
				}
				this.m_Item.rootElement.layout = layout;
				this.m_Item.rootElement.BringToFront();
			}
		}

		// Token: 0x0600096D RID: 2413 RVA: 0x0002B9EC File Offset: 0x00029BEC
		private void Animate(ReusableCollectionItem element, float paddingTop)
		{
			bool flag = element == null;
			if (!flag)
			{
				bool flag2 = element.animator != null;
				if (flag2)
				{
					bool flag3 = (element.animator.isRunning && element.animator.to.paddingTop == paddingTop) || (!element.animator.isRunning && element.rootElement.style.paddingTop == paddingTop);
					if (flag3)
					{
						return;
					}
				}
				ValueAnimation<StyleValues> animator = element.animator;
				if (animator != null)
				{
					animator.Stop();
				}
				ValueAnimation<StyleValues> animator2 = element.animator;
				if (animator2 != null)
				{
					animator2.Recycle();
				}
				StyleValues styleValues = ((base.targetView.virtualizationMethod == CollectionVirtualizationMethod.FixedHeight) ? new StyleValues
				{
					paddingTop = paddingTop,
					height = base.targetView.ResolveItemHeight(-1f) + paddingTop
				} : new StyleValues
				{
					paddingTop = paddingTop
				});
				element.animator = element.rootElement.experimental.animation.Start(styleValues, 500);
				element.animator.KeepAlive();
			}
		}

		// Token: 0x0600096E RID: 2414 RVA: 0x0002BB14 File Offset: 0x00029D14
		protected internal override void OnDrop(Vector3 pointerPosition)
		{
			bool flag = this.m_Item == null;
			if (!flag)
			{
				this.isDragging = false;
				this.m_Item.rootElement.ClearManualLayout();
				base.targetView.virtualizationController.EndDrag(this.m_CurrentIndex);
				bool flag2 = this.m_OffsetItem != null;
				if (flag2)
				{
					ValueAnimation<StyleValues> animator = this.m_OffsetItem.animator;
					if (animator != null)
					{
						animator.Stop();
					}
					ValueAnimation<StyleValues> animator2 = this.m_OffsetItem.animator;
					if (animator2 != null)
					{
						animator2.Recycle();
					}
					this.m_OffsetItem.animator = null;
					this.m_OffsetItem.rootElement.style.paddingTop = 0f;
					bool flag3 = base.targetView.virtualizationMethod == CollectionVirtualizationMethod.FixedHeight;
					if (flag3)
					{
						this.m_OffsetItem.rootElement.style.height = base.targetView.ResolveItemHeight(-1f);
					}
				}
				ListViewDragger.DragPosition dragPosition = new ListViewDragger.DragPosition
				{
					recycledItem = this.m_Item,
					insertAtIndex = this.m_CurrentIndex,
					dropPosition = DragAndDropPosition.BetweenItems
				};
				DragAndDropArgs dragAndDropArgs = base.MakeDragAndDropArgs(dragPosition);
				base.dragAndDropController.OnDrop(dragAndDropArgs);
				base.dragAndDrop.AcceptDrag();
				this.m_Item = null;
				this.m_OffsetItem = null;
			}
		}

		// Token: 0x0600096F RID: 2415 RVA: 0x00002F4A File Offset: 0x0000114A
		protected override void ClearDragAndDropUI(bool dragCancelled)
		{
		}

		// Token: 0x06000970 RID: 2416 RVA: 0x0002BC74 File Offset: 0x00029E74
		protected override bool TryGetDragPosition(Vector2 pointerPosition, ref ListViewDragger.DragPosition dragPosition)
		{
			dragPosition.recycledItem = this.m_Item;
			dragPosition.insertAtIndex = this.m_CurrentIndex;
			dragPosition.dropPosition = DragAndDropPosition.BetweenItems;
			return true;
		}

		// Token: 0x04000536 RID: 1334
		private int m_DragStartIndex;

		// Token: 0x04000537 RID: 1335
		private int m_CurrentIndex;

		// Token: 0x04000538 RID: 1336
		private float m_SelectionHeight;

		// Token: 0x04000539 RID: 1337
		private float m_LocalOffsetOnStart;

		// Token: 0x0400053A RID: 1338
		private Vector3 m_CurrentPointerPosition;

		// Token: 0x0400053B RID: 1339
		private ReusableCollectionItem m_Item;

		// Token: 0x0400053C RID: 1340
		private ReusableCollectionItem m_OffsetItem;
	}
}
