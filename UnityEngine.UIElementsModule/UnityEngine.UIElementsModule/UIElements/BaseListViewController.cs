using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using UnityEngine.Pool;

namespace UnityEngine.UIElements
{
	// Token: 0x0200002C RID: 44
	public abstract class BaseListViewController : CollectionViewController
	{
		// Token: 0x14000005 RID: 5
		// (add) Token: 0x0600014F RID: 335 RVA: 0x000057AC File Offset: 0x000039AC
		// (remove) Token: 0x06000150 RID: 336 RVA: 0x000057E4 File Offset: 0x000039E4
		[field: DebuggerBrowsable(DebuggerBrowsableState.Never)]
		public event Action itemsSourceSizeChanged;

		// Token: 0x14000006 RID: 6
		// (add) Token: 0x06000151 RID: 337 RVA: 0x0000581C File Offset: 0x00003A1C
		// (remove) Token: 0x06000152 RID: 338 RVA: 0x00005854 File Offset: 0x00003A54
		[field: DebuggerBrowsable(DebuggerBrowsableState.Never)]
		public event Action<IEnumerable<int>> itemsAdded;

		// Token: 0x14000007 RID: 7
		// (add) Token: 0x06000153 RID: 339 RVA: 0x0000588C File Offset: 0x00003A8C
		// (remove) Token: 0x06000154 RID: 340 RVA: 0x000058C4 File Offset: 0x00003AC4
		[field: DebuggerBrowsable(DebuggerBrowsableState.Never)]
		public event Action<IEnumerable<int>> itemsRemoved;

		// Token: 0x17000059 RID: 89
		// (get) Token: 0x06000155 RID: 341 RVA: 0x000058F9 File Offset: 0x00003AF9
		protected BaseListView baseListView
		{
			get
			{
				return base.view as BaseListView;
			}
		}

		// Token: 0x06000156 RID: 342 RVA: 0x00005908 File Offset: 0x00003B08
		internal override void InvokeMakeItem(ReusableCollectionItem reusableItem)
		{
			ReusableListViewItem reusableListViewItem = reusableItem as ReusableListViewItem;
			bool flag = reusableListViewItem != null;
			if (flag)
			{
				reusableListViewItem.Init(this.MakeItem(), this.baseListView.reorderable && this.baseListView.reorderMode == ListViewReorderMode.Animated);
				this.PostInitRegistration(reusableListViewItem);
			}
		}

		// Token: 0x06000157 RID: 343 RVA: 0x0000595C File Offset: 0x00003B5C
		internal void PostInitRegistration(ReusableListViewItem listItem)
		{
			listItem.bindableElement.style.position = Position.Relative;
			listItem.bindableElement.style.flexBasis = StyleKeyword.Initial;
			listItem.bindableElement.style.marginTop = 0f;
			listItem.bindableElement.style.marginBottom = 0f;
			listItem.bindableElement.style.paddingTop = 0f;
			listItem.bindableElement.style.flexGrow = 0f;
			listItem.bindableElement.style.flexShrink = 0f;
		}

		// Token: 0x06000158 RID: 344 RVA: 0x00005A20 File Offset: 0x00003C20
		internal override void InvokeBindItem(ReusableCollectionItem reusableItem, int index)
		{
			ReusableListViewItem reusableListViewItem = reusableItem as ReusableListViewItem;
			bool flag = reusableListViewItem != null;
			if (flag)
			{
				bool flag2 = this.baseListView.reorderable && this.baseListView.reorderMode == ListViewReorderMode.Animated;
				reusableListViewItem.UpdateDragHandle(flag2 && this.NeedsDragHandle(index));
			}
			base.InvokeBindItem(reusableItem, index);
		}

		// Token: 0x06000159 RID: 345 RVA: 0x00005A7C File Offset: 0x00003C7C
		public virtual bool NeedsDragHandle(int index)
		{
			return true;
		}

		// Token: 0x0600015A RID: 346 RVA: 0x00005A90 File Offset: 0x00003C90
		public virtual void AddItems(int itemCount)
		{
			bool flag = itemCount <= 0;
			if (!flag)
			{
				this.EnsureItemSourceCanBeResized();
				int count = this.itemsSource.Count;
				List<int> list = CollectionPool<List<int>, int>.Get();
				try
				{
					bool isFixedSize = this.itemsSource.IsFixedSize;
					if (isFixedSize)
					{
						this.itemsSource = BaseListViewController.AddToArray((Array)this.itemsSource, itemCount);
						for (int i = 0; i < itemCount; i++)
						{
							list.Add(count + i);
						}
					}
					else
					{
						Type type = this.itemsSource.GetType();
						Type type2 = type.GetInterfaces().FirstOrDefault(new Func<Type, bool>(BaseListViewController.<AddItems>g__IsGenericList|15_0));
						bool flag2 = type2 != null && type2.GetGenericArguments()[0].IsValueType;
						if (flag2)
						{
							Type type3 = type2.GetGenericArguments()[0];
							for (int j = 0; j < itemCount; j++)
							{
								list.Add(count + j);
								this.itemsSource.Add(Activator.CreateInstance(type3));
							}
						}
						else
						{
							for (int k = 0; k < itemCount; k++)
							{
								list.Add(count + k);
								this.itemsSource.Add(null);
							}
						}
					}
					this.RaiseItemsAdded(list);
				}
				finally
				{
					CollectionPool<List<int>, int>.Release(list);
				}
				this.RaiseOnSizeChanged();
			}
		}

		// Token: 0x0600015B RID: 347 RVA: 0x00005C14 File Offset: 0x00003E14
		public virtual void Move(int index, int newIndex)
		{
			bool flag = this.itemsSource == null;
			if (!flag)
			{
				bool flag2 = index == newIndex;
				if (!flag2)
				{
					int num = Mathf.Min(index, newIndex);
					int num2 = Mathf.Max(index, newIndex);
					bool flag3 = num < 0 || num2 >= this.itemsSource.Count;
					if (!flag3)
					{
						int num3 = newIndex;
						int num4 = ((newIndex < index) ? 1 : (-1));
						while (Mathf.Min(index, newIndex) < Mathf.Max(index, newIndex))
						{
							this.Swap(index, newIndex);
							newIndex += num4;
						}
						base.RaiseItemIndexChanged(index, num3);
					}
				}
			}
		}

		// Token: 0x0600015C RID: 348 RVA: 0x00005CAC File Offset: 0x00003EAC
		public virtual void RemoveItem(int index)
		{
			List<int> list;
			using (CollectionPool<List<int>, int>.Get(out list))
			{
				list.Add(index);
				this.RemoveItems(list);
			}
		}

		// Token: 0x0600015D RID: 349 RVA: 0x00005CF8 File Offset: 0x00003EF8
		public virtual void RemoveItems(List<int> indices)
		{
			this.EnsureItemSourceCanBeResized();
			bool flag = indices == null;
			if (!flag)
			{
				indices.Sort();
				this.RaiseItemsRemoved(indices);
				bool isFixedSize = this.itemsSource.IsFixedSize;
				if (isFixedSize)
				{
					this.itemsSource = BaseListViewController.RemoveFromArray((Array)this.itemsSource, indices);
				}
				else
				{
					for (int i = indices.Count - 1; i >= 0; i--)
					{
						this.itemsSource.RemoveAt(indices[i]);
					}
				}
				this.RaiseOnSizeChanged();
			}
		}

		// Token: 0x0600015E RID: 350 RVA: 0x00005D8C File Offset: 0x00003F8C
		internal virtual void RemoveItems(int itemCount)
		{
			bool flag = itemCount <= 0;
			if (!flag)
			{
				int itemsCount = this.GetItemsCount();
				List<int> list = CollectionPool<List<int>, int>.Get();
				try
				{
					int num = itemsCount - itemCount;
					for (int i = num; i < itemsCount; i++)
					{
						list.Add(i);
					}
					this.RemoveItems(list);
				}
				finally
				{
					CollectionPool<List<int>, int>.Release(list);
				}
			}
		}

		// Token: 0x0600015F RID: 351 RVA: 0x00005E00 File Offset: 0x00004000
		public virtual void ClearItems()
		{
			bool flag = this.itemsSource == null;
			if (!flag)
			{
				this.EnsureItemSourceCanBeResized();
				IEnumerable<int> enumerable = Enumerable.Range(0, this.itemsSource.Count - 1);
				this.itemsSource.Clear();
				this.RaiseItemsRemoved(enumerable);
				this.RaiseOnSizeChanged();
			}
		}

		// Token: 0x06000160 RID: 352 RVA: 0x00005E53 File Offset: 0x00004053
		protected void RaiseOnSizeChanged()
		{
			Action action = this.itemsSourceSizeChanged;
			if (action != null)
			{
				action();
			}
		}

		// Token: 0x06000161 RID: 353 RVA: 0x00005E68 File Offset: 0x00004068
		protected void RaiseItemsAdded(IEnumerable<int> indices)
		{
			Action<IEnumerable<int>> action = this.itemsAdded;
			if (action != null)
			{
				action(indices);
			}
		}

		// Token: 0x06000162 RID: 354 RVA: 0x00005E7E File Offset: 0x0000407E
		protected void RaiseItemsRemoved(IEnumerable<int> indices)
		{
			Action<IEnumerable<int>> action = this.itemsRemoved;
			if (action != null)
			{
				action(indices);
			}
		}

		// Token: 0x06000163 RID: 355 RVA: 0x00005E94 File Offset: 0x00004094
		private static Array AddToArray(Array source, int itemCount)
		{
			Type elementType = source.GetType().GetElementType();
			bool flag = elementType == null;
			if (flag)
			{
				throw new InvalidOperationException("Cannot resize source, because its size is fixed.");
			}
			Array array = Array.CreateInstance(elementType, source.Length + itemCount);
			Array.Copy(source, array, source.Length);
			return array;
		}

		// Token: 0x06000164 RID: 356 RVA: 0x00005EE8 File Offset: 0x000040E8
		private static Array RemoveFromArray(Array source, List<int> indicesToRemove)
		{
			int length = source.Length;
			int num = length - indicesToRemove.Count;
			bool flag = num < 0;
			if (flag)
			{
				throw new InvalidOperationException("Cannot remove more items than the current count from source.");
			}
			Type elementType = source.GetType().GetElementType();
			bool flag2 = num == 0;
			Array array;
			if (flag2)
			{
				array = Array.CreateInstance(elementType, 0);
			}
			else
			{
				Array array2 = Array.CreateInstance(elementType, num);
				int num2 = 0;
				int num3 = 0;
				for (int i = 0; i < source.Length; i++)
				{
					bool flag3 = num3 < indicesToRemove.Count && indicesToRemove[num3] == i;
					if (flag3)
					{
						num3++;
					}
					else
					{
						array2.SetValue(source.GetValue(i), num2);
						num2++;
					}
				}
				array = array2;
			}
			return array;
		}

		// Token: 0x06000165 RID: 357 RVA: 0x00005FB0 File Offset: 0x000041B0
		private void Swap(int lhs, int rhs)
		{
			IList itemsSource = this.itemsSource;
			IList itemsSource2 = this.itemsSource;
			object obj = this.itemsSource[rhs];
			object obj2 = this.itemsSource[lhs];
			itemsSource[lhs] = obj;
			itemsSource2[rhs] = obj2;
		}

		// Token: 0x06000166 RID: 358 RVA: 0x00006004 File Offset: 0x00004204
		private void EnsureItemSourceCanBeResized()
		{
			IList itemsSource = this.itemsSource;
			Type type = ((itemsSource != null) ? itemsSource.GetType() : null);
			bool flag = type != null && type.IsArray;
			bool flag2 = this.itemsSource == null || (this.itemsSource.IsFixedSize && !flag);
			if (flag2)
			{
				throw new InvalidOperationException("Cannot add or remove items from source, because it is null or its size is fixed.");
			}
		}

		// Token: 0x06000168 RID: 360 RVA: 0x00006069 File Offset: 0x00004269
		[CompilerGenerated]
		internal static bool <AddItems>g__IsGenericList|15_0(Type t)
		{
			return t.IsGenericType && t.GetGenericTypeDefinition() == typeof(IList<>);
		}
	}
}
