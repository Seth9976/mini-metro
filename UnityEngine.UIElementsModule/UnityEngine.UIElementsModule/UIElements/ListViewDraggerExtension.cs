using System;

namespace UnityEngine.UIElements
{
	// Token: 0x02000155 RID: 341
	internal static class ListViewDraggerExtension
	{
		// Token: 0x06000964 RID: 2404 RVA: 0x0002B3BC File Offset: 0x000295BC
		public static ReusableCollectionItem GetRecycledItemFromId(this BaseVerticalCollectionView listView, int id)
		{
			foreach (ReusableCollectionItem reusableCollectionItem in listView.activeItems)
			{
				bool flag = reusableCollectionItem.id.Equals(id);
				if (flag)
				{
					return reusableCollectionItem;
				}
			}
			return null;
		}

		// Token: 0x06000965 RID: 2405 RVA: 0x0002B428 File Offset: 0x00029628
		public static ReusableCollectionItem GetRecycledItemFromIndex(this BaseVerticalCollectionView listView, int index)
		{
			foreach (ReusableCollectionItem reusableCollectionItem in listView.activeItems)
			{
				bool flag = reusableCollectionItem.index.Equals(index);
				if (flag)
				{
					return reusableCollectionItem;
				}
			}
			return null;
		}
	}
}
