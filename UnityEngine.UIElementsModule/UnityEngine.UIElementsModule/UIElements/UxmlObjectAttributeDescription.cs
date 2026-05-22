using System;
using System.Collections.Generic;

namespace UnityEngine.UIElements
{
	// Token: 0x0200034C RID: 844
	internal class UxmlObjectAttributeDescription<T> where T : new()
	{
		// Token: 0x17000589 RID: 1417
		// (get) Token: 0x06001782 RID: 6018 RVA: 0x000638BE File Offset: 0x00061ABE
		public T defaultValue { get; }

		// Token: 0x06001783 RID: 6019 RVA: 0x000638C8 File Offset: 0x00061AC8
		public virtual T GetValueFromBag(IUxmlAttributes bag, CreationContext cc)
		{
			VisualTreeAsset visualTreeAsset = cc.visualTreeAsset;
			List<T> list = ((visualTreeAsset != null) ? visualTreeAsset.GetUxmlObjects<T>(bag, cc) : null);
			bool flag = list != null;
			if (flag)
			{
				using (List<T>.Enumerator enumerator = list.GetEnumerator())
				{
					if (enumerator.MoveNext())
					{
						return enumerator.Current;
					}
				}
			}
			return this.defaultValue;
		}
	}
}
