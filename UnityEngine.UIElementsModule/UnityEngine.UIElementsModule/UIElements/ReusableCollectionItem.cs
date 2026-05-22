using System;
using System.Diagnostics;
using UnityEngine.UIElements.Experimental;

namespace UnityEngine.UIElements
{
	// Token: 0x0200003F RID: 63
	internal class ReusableCollectionItem
	{
		// Token: 0x17000077 RID: 119
		// (get) Token: 0x06000249 RID: 585 RVA: 0x0000A6F2 File Offset: 0x000088F2
		public virtual VisualElement rootElement
		{
			get
			{
				return this.bindableElement;
			}
		}

		// Token: 0x17000078 RID: 120
		// (get) Token: 0x0600024A RID: 586 RVA: 0x0000A6FA File Offset: 0x000088FA
		// (set) Token: 0x0600024B RID: 587 RVA: 0x0000A702 File Offset: 0x00008902
		public VisualElement bindableElement { get; protected set; }

		// Token: 0x17000079 RID: 121
		// (get) Token: 0x0600024C RID: 588 RVA: 0x0000A70B File Offset: 0x0000890B
		// (set) Token: 0x0600024D RID: 589 RVA: 0x0000A713 File Offset: 0x00008913
		public ValueAnimation<StyleValues> animator { get; set; }

		// Token: 0x1700007A RID: 122
		// (get) Token: 0x0600024E RID: 590 RVA: 0x0000A71C File Offset: 0x0000891C
		// (set) Token: 0x0600024F RID: 591 RVA: 0x0000A724 File Offset: 0x00008924
		public int index { get; set; }

		// Token: 0x1700007B RID: 123
		// (get) Token: 0x06000250 RID: 592 RVA: 0x0000A72D File Offset: 0x0000892D
		// (set) Token: 0x06000251 RID: 593 RVA: 0x0000A735 File Offset: 0x00008935
		public int id { get; set; }

		// Token: 0x1700007C RID: 124
		// (get) Token: 0x06000252 RID: 594 RVA: 0x0000A73E File Offset: 0x0000893E
		// (set) Token: 0x06000253 RID: 595 RVA: 0x0000A746 File Offset: 0x00008946
		internal bool isDragGhost { get; private set; }

		// Token: 0x1400000A RID: 10
		// (add) Token: 0x06000254 RID: 596 RVA: 0x0000A750 File Offset: 0x00008950
		// (remove) Token: 0x06000255 RID: 597 RVA: 0x0000A788 File Offset: 0x00008988
		[field: DebuggerBrowsable(DebuggerBrowsableState.Never)]
		public event Action<ReusableCollectionItem> onGeometryChanged;

		// Token: 0x1400000B RID: 11
		// (add) Token: 0x06000256 RID: 598 RVA: 0x0000A7C0 File Offset: 0x000089C0
		// (remove) Token: 0x06000257 RID: 599 RVA: 0x0000A7F8 File Offset: 0x000089F8
		[field: DebuggerBrowsable(DebuggerBrowsableState.Never)]
		internal event Action<ReusableCollectionItem> onDestroy;

		// Token: 0x06000258 RID: 600 RVA: 0x0000A830 File Offset: 0x00008A30
		public ReusableCollectionItem()
		{
			this.index = (this.id = -1);
			this.m_GeometryChangedEventCallback = new EventCallback<GeometryChangedEvent>(this.OnGeometryChanged);
		}

		// Token: 0x06000259 RID: 601 RVA: 0x0000A869 File Offset: 0x00008A69
		public virtual void Init(VisualElement item)
		{
			this.bindableElement = item;
		}

		// Token: 0x0600025A RID: 602 RVA: 0x0000A874 File Offset: 0x00008A74
		public virtual void PreAttachElement()
		{
			this.rootElement.AddToClassList(BaseVerticalCollectionView.itemUssClassName);
			this.rootElement.RegisterCallback<GeometryChangedEvent>(this.m_GeometryChangedEventCallback, TrickleDown.NoTrickleDown);
		}

		// Token: 0x0600025B RID: 603 RVA: 0x0000A89C File Offset: 0x00008A9C
		public virtual void DetachElement()
		{
			this.rootElement.RemoveFromClassList(BaseVerticalCollectionView.itemUssClassName);
			this.rootElement.UnregisterCallback<GeometryChangedEvent>(this.m_GeometryChangedEventCallback, TrickleDown.NoTrickleDown);
			VisualElement rootElement = this.rootElement;
			if (rootElement != null)
			{
				rootElement.RemoveFromHierarchy();
			}
			this.SetSelected(false);
			this.SetDragGhost(false);
			this.index = (this.id = -1);
		}

		// Token: 0x0600025C RID: 604 RVA: 0x0000A902 File Offset: 0x00008B02
		public virtual void DestroyElement()
		{
			Action<ReusableCollectionItem> action = this.onDestroy;
			if (action != null)
			{
				action(this);
			}
		}

		// Token: 0x0600025D RID: 605 RVA: 0x0000A918 File Offset: 0x00008B18
		public virtual void SetSelected(bool selected)
		{
			if (selected)
			{
				this.rootElement.AddToClassList(BaseVerticalCollectionView.itemSelectedVariantUssClassName);
				this.rootElement.pseudoStates |= PseudoStates.Checked;
			}
			else
			{
				this.rootElement.RemoveFromClassList(BaseVerticalCollectionView.itemSelectedVariantUssClassName);
				this.rootElement.pseudoStates &= ~PseudoStates.Checked;
			}
		}

		// Token: 0x0600025E RID: 606 RVA: 0x0000A97C File Offset: 0x00008B7C
		public virtual void SetDragGhost(bool dragGhost)
		{
			this.isDragGhost = dragGhost;
			this.rootElement.style.maxHeight = (this.isDragGhost ? StyleKeyword.Undefined : StyleKeyword.Initial);
			this.bindableElement.style.display = (this.isDragGhost ? DisplayStyle.None : DisplayStyle.Flex);
		}

		// Token: 0x0600025F RID: 607 RVA: 0x0000A9D6 File Offset: 0x00008BD6
		protected void OnGeometryChanged(GeometryChangedEvent evt)
		{
			Action<ReusableCollectionItem> action = this.onGeometryChanged;
			if (action != null)
			{
				action(this);
			}
		}

		// Token: 0x040000E4 RID: 228
		protected EventCallback<GeometryChangedEvent> m_GeometryChangedEventCallback;
	}
}
