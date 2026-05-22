using System;
using System.Collections.Generic;

namespace UnityEngine.UIElements
{
	// Token: 0x020001FB RID: 507
	internal class PropagationPaths
	{
		// Token: 0x06000CAF RID: 3247 RVA: 0x00034437 File Offset: 0x00032637
		public PropagationPaths()
		{
			this.trickleDownPath = new List<VisualElement>(16);
			this.targetElements = new List<VisualElement>(4);
			this.bubbleUpPath = new List<VisualElement>(16);
		}

		// Token: 0x06000CB0 RID: 3248 RVA: 0x00034468 File Offset: 0x00032668
		public static PropagationPaths Build(VisualElement elem, EventBase evt)
		{
			PropagationPaths propagationPaths = PropagationPaths.s_Pool.Get();
			EventCategory eventCategory = evt.eventCategory;
			bool flag = elem.HasEventCallbacksOrDefaultActions(eventCategory);
			if (flag)
			{
				propagationPaths.targetElements.Add(elem);
			}
			for (VisualElement visualElement = elem.nextParentWithEventCallback; visualElement != null; visualElement = visualElement.nextParentWithEventCallback)
			{
				bool flag2 = visualElement.isCompositeRoot && !evt.ignoreCompositeRoots;
				if (flag2)
				{
					bool flag3 = visualElement.HasEventCallbacksOrDefaultActions(eventCategory);
					if (flag3)
					{
						propagationPaths.targetElements.Add(visualElement);
					}
				}
				else
				{
					bool flag4 = visualElement.HasEventCallbacks(eventCategory);
					if (flag4)
					{
						bool flag5 = evt.tricklesDown && visualElement.HasTrickleDownHandlers();
						if (flag5)
						{
							propagationPaths.trickleDownPath.Add(visualElement);
						}
						bool flag6 = evt.bubbles && visualElement.HasBubbleUpHandlers();
						if (flag6)
						{
							propagationPaths.bubbleUpPath.Add(visualElement);
						}
					}
				}
			}
			return propagationPaths;
		}

		// Token: 0x06000CB1 RID: 3249 RVA: 0x0003455C File Offset: 0x0003275C
		public void Release()
		{
			this.bubbleUpPath.Clear();
			this.targetElements.Clear();
			this.trickleDownPath.Clear();
			PropagationPaths.s_Pool.Release(this);
		}

		// Token: 0x04000657 RID: 1623
		private static readonly ObjectPool<PropagationPaths> s_Pool = new ObjectPool<PropagationPaths>(() => new PropagationPaths(), 100);

		// Token: 0x04000658 RID: 1624
		public readonly List<VisualElement> trickleDownPath;

		// Token: 0x04000659 RID: 1625
		public readonly List<VisualElement> targetElements;

		// Token: 0x0400065A RID: 1626
		public readonly List<VisualElement> bubbleUpPath;

		// Token: 0x0400065B RID: 1627
		private const int k_DefaultPropagationDepth = 16;

		// Token: 0x0400065C RID: 1628
		private const int k_DefaultTargetCount = 4;
	}
}
