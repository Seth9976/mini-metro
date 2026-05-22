using System;
using System.Collections;
using System.Diagnostics;
using System.Linq;
using UnityEngine.Assertions;

namespace UnityEngine.UIElements
{
	// Token: 0x0200002F RID: 47
	public abstract class CollectionViewController : IDisposable
	{
		// Token: 0x14000008 RID: 8
		// (add) Token: 0x06000190 RID: 400 RVA: 0x00006E8C File Offset: 0x0000508C
		// (remove) Token: 0x06000191 RID: 401 RVA: 0x00006EC4 File Offset: 0x000050C4
		[field: DebuggerBrowsable(DebuggerBrowsableState.Never)]
		public event Action itemsSourceChanged;

		// Token: 0x14000009 RID: 9
		// (add) Token: 0x06000192 RID: 402 RVA: 0x00006EFC File Offset: 0x000050FC
		// (remove) Token: 0x06000193 RID: 403 RVA: 0x00006F34 File Offset: 0x00005134
		[field: DebuggerBrowsable(DebuggerBrowsableState.Never)]
		public event Action<int, int> itemIndexChanged;

		// Token: 0x1700005C RID: 92
		// (get) Token: 0x06000194 RID: 404 RVA: 0x00006F69 File Offset: 0x00005169
		// (set) Token: 0x06000195 RID: 405 RVA: 0x00006F74 File Offset: 0x00005174
		public virtual IList itemsSource
		{
			get
			{
				return this.m_ItemsSource;
			}
			set
			{
				bool flag = this.m_ItemsSource == value;
				if (!flag)
				{
					this.m_ItemsSource = value;
					bool flag2 = this.m_View.GetProperty("__unity-collection-view-internal-binding") == null;
					if (flag2)
					{
						this.m_View.RefreshItems();
					}
					this.RaiseItemsSourceChanged();
				}
			}
		}

		// Token: 0x06000196 RID: 406 RVA: 0x00006FC9 File Offset: 0x000051C9
		protected void SetItemsSourceWithoutNotify(IList source)
		{
			this.m_ItemsSource = source;
		}

		// Token: 0x1700005D RID: 93
		// (get) Token: 0x06000197 RID: 407 RVA: 0x00006FD3 File Offset: 0x000051D3
		protected BaseVerticalCollectionView view
		{
			get
			{
				return this.m_View;
			}
		}

		// Token: 0x06000198 RID: 408 RVA: 0x00006FDB File Offset: 0x000051DB
		public void SetView(BaseVerticalCollectionView collectionView)
		{
			this.m_View = collectionView;
			this.PrepareView();
			Assert.IsNotNull<BaseVerticalCollectionView>(this.m_View, "View must not be null.");
		}

		// Token: 0x06000199 RID: 409 RVA: 0x00002F4A File Offset: 0x0000114A
		protected virtual void PrepareView()
		{
		}

		// Token: 0x0600019A RID: 410 RVA: 0x00006FFD File Offset: 0x000051FD
		public virtual void Dispose()
		{
			this.itemsSourceChanged = null;
			this.itemIndexChanged = null;
			this.m_View = null;
		}

		// Token: 0x0600019B RID: 411 RVA: 0x00007018 File Offset: 0x00005218
		public virtual int GetItemsCount()
		{
			IList itemsSource = this.m_ItemsSource;
			return (itemsSource != null) ? itemsSource.Count : 0;
		}

		// Token: 0x0600019C RID: 412 RVA: 0x0000703C File Offset: 0x0000523C
		internal virtual int GetItemsMinCount()
		{
			return this.GetItemsCount();
		}

		// Token: 0x0600019D RID: 413 RVA: 0x00007044 File Offset: 0x00005244
		public virtual int GetIndexForId(int id)
		{
			return id;
		}

		// Token: 0x0600019E RID: 414 RVA: 0x00007058 File Offset: 0x00005258
		public virtual int GetIdForIndex(int index)
		{
			return index;
		}

		// Token: 0x0600019F RID: 415 RVA: 0x0000706C File Offset: 0x0000526C
		public virtual object GetItemForIndex(int index)
		{
			bool flag = this.m_ItemsSource == null;
			object obj;
			if (flag)
			{
				obj = null;
			}
			else
			{
				bool flag2 = index < 0 || index >= this.m_ItemsSource.Count;
				if (flag2)
				{
					obj = null;
				}
				else
				{
					obj = this.m_ItemsSource[index];
				}
			}
			return obj;
		}

		// Token: 0x060001A0 RID: 416 RVA: 0x000070BB File Offset: 0x000052BB
		internal virtual void InvokeMakeItem(ReusableCollectionItem reusableItem)
		{
			reusableItem.Init(this.MakeItem());
		}

		// Token: 0x060001A1 RID: 417 RVA: 0x000070CC File Offset: 0x000052CC
		internal virtual void InvokeBindItem(ReusableCollectionItem reusableItem, int index)
		{
			this.BindItem(reusableItem.bindableElement, index);
			reusableItem.SetSelected(this.m_View.selectedIndices.Contains(index));
			reusableItem.rootElement.pseudoStates &= ~PseudoStates.Hover;
			reusableItem.index = index;
		}

		// Token: 0x060001A2 RID: 418 RVA: 0x0000711D File Offset: 0x0000531D
		internal virtual void InvokeUnbindItem(ReusableCollectionItem reusableItem, int index)
		{
			this.UnbindItem(reusableItem.bindableElement, index);
			reusableItem.index = -1;
		}

		// Token: 0x060001A3 RID: 419 RVA: 0x00007136 File Offset: 0x00005336
		internal virtual void InvokeDestroyItem(ReusableCollectionItem reusableItem)
		{
			this.DestroyItem(reusableItem.bindableElement);
		}

		// Token: 0x060001A4 RID: 420
		protected abstract VisualElement MakeItem();

		// Token: 0x060001A5 RID: 421
		protected abstract void BindItem(VisualElement element, int index);

		// Token: 0x060001A6 RID: 422
		protected abstract void UnbindItem(VisualElement element, int index);

		// Token: 0x060001A7 RID: 423
		protected abstract void DestroyItem(VisualElement element);

		// Token: 0x060001A8 RID: 424 RVA: 0x00007146 File Offset: 0x00005346
		protected void RaiseItemsSourceChanged()
		{
			Action action = this.itemsSourceChanged;
			if (action != null)
			{
				action();
			}
		}

		// Token: 0x060001A9 RID: 425 RVA: 0x0000715B File Offset: 0x0000535B
		protected void RaiseItemIndexChanged(int srcIndex, int dstIndex)
		{
			Action<int, int> action = this.itemIndexChanged;
			if (action != null)
			{
				action(srcIndex, dstIndex);
			}
		}

		// Token: 0x040000A4 RID: 164
		private BaseVerticalCollectionView m_View;

		// Token: 0x040000A5 RID: 165
		private IList m_ItemsSource;
	}
}
