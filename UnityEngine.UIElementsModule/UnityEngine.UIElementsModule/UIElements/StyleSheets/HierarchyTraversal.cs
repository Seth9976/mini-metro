using System;

namespace UnityEngine.UIElements.StyleSheets
{
	// Token: 0x020003FB RID: 1019
	internal abstract class HierarchyTraversal
	{
		// Token: 0x06001AEA RID: 6890 RVA: 0x0007B217 File Offset: 0x00079417
		public virtual void Traverse(VisualElement element)
		{
			this.TraverseRecursive(element, 0);
		}

		// Token: 0x06001AEB RID: 6891
		public abstract void TraverseRecursive(VisualElement element, int depth);

		// Token: 0x06001AEC RID: 6892 RVA: 0x0007B224 File Offset: 0x00079424
		protected void Recurse(VisualElement element, int depth)
		{
			int i = 0;
			while (i < element.hierarchy.childCount)
			{
				VisualElement visualElement = element.hierarchy[i];
				this.TraverseRecursive(visualElement, depth + 1);
				bool flag = visualElement.hierarchy.parent != element;
				if (!flag)
				{
					i++;
				}
			}
		}
	}
}
