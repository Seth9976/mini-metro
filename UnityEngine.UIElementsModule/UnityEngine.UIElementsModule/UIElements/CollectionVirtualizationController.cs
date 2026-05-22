using System;
using System.Collections.Generic;

namespace UnityEngine.UIElements
{
	// Token: 0x02000039 RID: 57
	internal abstract class CollectionVirtualizationController
	{
		// Token: 0x1700006C RID: 108
		// (get) Token: 0x060001FF RID: 511
		// (set) Token: 0x06000200 RID: 512
		public abstract int firstVisibleIndex { get; protected set; }

		// Token: 0x1700006D RID: 109
		// (get) Token: 0x06000201 RID: 513
		public abstract int visibleItemCount { get; }

		// Token: 0x06000202 RID: 514 RVA: 0x00007F1E File Offset: 0x0000611E
		protected CollectionVirtualizationController(ScrollView scrollView)
		{
			this.m_ScrollView = scrollView;
		}

		// Token: 0x06000203 RID: 515
		public abstract void Refresh(bool rebuild);

		// Token: 0x06000204 RID: 516
		public abstract void ScrollToItem(int id);

		// Token: 0x06000205 RID: 517
		public abstract void Resize(Vector2 size);

		// Token: 0x06000206 RID: 518
		public abstract void OnScroll(Vector2 offset);

		// Token: 0x06000207 RID: 519
		public abstract int GetIndexFromPosition(Vector2 position);

		// Token: 0x06000208 RID: 520
		public abstract float GetExpectedItemHeight(int index);

		// Token: 0x06000209 RID: 521
		public abstract float GetExpectedContentHeight();

		// Token: 0x0600020A RID: 522
		public abstract void OnFocus(VisualElement leafTarget);

		// Token: 0x0600020B RID: 523
		public abstract void OnBlur(VisualElement willFocus);

		// Token: 0x0600020C RID: 524
		public abstract void UpdateBackground();

		// Token: 0x1700006E RID: 110
		// (get) Token: 0x0600020D RID: 525
		public abstract IEnumerable<ReusableCollectionItem> activeItems { get; }

		// Token: 0x0600020E RID: 526
		internal abstract void StartDragItem(ReusableCollectionItem item);

		// Token: 0x0600020F RID: 527
		internal abstract void EndDrag(int dropIndex);

		// Token: 0x040000BE RID: 190
		protected readonly ScrollView m_ScrollView;
	}
}
