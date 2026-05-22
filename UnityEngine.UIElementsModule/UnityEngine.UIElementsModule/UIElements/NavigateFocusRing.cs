using System;

namespace UnityEngine.UIElements
{
	// Token: 0x02000216 RID: 534
	internal class NavigateFocusRing : IFocusRing
	{
		// Token: 0x170002B0 RID: 688
		// (get) Token: 0x06000D48 RID: 3400 RVA: 0x00035A16 File Offset: 0x00033C16
		private FocusController focusController
		{
			get
			{
				return this.m_Root.focusController;
			}
		}

		// Token: 0x06000D49 RID: 3401 RVA: 0x00035A23 File Offset: 0x00033C23
		public NavigateFocusRing(VisualElement root)
		{
			this.m_Root = root;
			this.m_Ring = new VisualElementFocusRing(root, VisualElementFocusRing.DefaultFocusOrder.ChildOrder);
		}

		// Token: 0x06000D4A RID: 3402 RVA: 0x00035A44 File Offset: 0x00033C44
		public FocusChangeDirection GetFocusChangeDirection(Focusable currentFocusable, EventBase e)
		{
			bool flag = e.eventTypeId == EventBase<PointerDownEvent>.TypeId();
			if (flag)
			{
				Focusable focusable;
				bool focusableParentForPointerEvent = this.focusController.GetFocusableParentForPointerEvent(e.target as Focusable, out focusable);
				if (focusableParentForPointerEvent)
				{
					return VisualElementFocusChangeTarget.GetPooled(focusable);
				}
			}
			bool flag2 = e.eventTypeId == EventBase<NavigationMoveEvent>.TypeId();
			if (flag2)
			{
				switch (((NavigationMoveEvent)e).direction)
				{
				case NavigationMoveEvent.Direction.Left:
					return NavigateFocusRing.Left;
				case NavigationMoveEvent.Direction.Up:
					return NavigateFocusRing.Up;
				case NavigationMoveEvent.Direction.Right:
					return NavigateFocusRing.Right;
				case NavigationMoveEvent.Direction.Down:
					return NavigateFocusRing.Down;
				case NavigationMoveEvent.Direction.Next:
					return NavigateFocusRing.Next;
				case NavigationMoveEvent.Direction.Previous:
					return NavigateFocusRing.Previous;
				}
			}
			return FocusChangeDirection.none;
		}

		// Token: 0x06000D4B RID: 3403 RVA: 0x00035B10 File Offset: 0x00033D10
		public virtual Focusable GetNextFocusable(Focusable currentFocusable, FocusChangeDirection direction)
		{
			bool flag = direction == NavigateFocusRing.Up || direction == NavigateFocusRing.Down || direction == NavigateFocusRing.Right || direction == NavigateFocusRing.Left;
			Focusable focusable;
			if (flag)
			{
				focusable = this.GetNextFocusable2D(currentFocusable, (NavigateFocusRing.ChangeDirection)direction);
			}
			else
			{
				focusable = this.m_Ring.GetNextFocusable(currentFocusable, direction);
			}
			return focusable;
		}

		// Token: 0x06000D4C RID: 3404 RVA: 0x00035B68 File Offset: 0x00033D68
		private Focusable GetNextFocusable2D(Focusable currentFocusable, NavigateFocusRing.ChangeDirection direction)
		{
			VisualElement visualElement = currentFocusable as VisualElement;
			bool flag = visualElement == null;
			if (flag)
			{
				visualElement = this.m_Root;
			}
			Rect worldBoundingBox = this.m_Root.worldBoundingBox;
			Rect rect = new Rect(worldBoundingBox.position - Vector2.one, worldBoundingBox.size + Vector2.one * 2f);
			Rect worldBound = visualElement.worldBound;
			Rect rect2 = new Rect(worldBound.position - Vector2.one, worldBound.size + Vector2.one * 2f);
			bool flag2 = direction == NavigateFocusRing.Up;
			if (flag2)
			{
				rect2.yMin = rect.yMin;
			}
			else
			{
				bool flag3 = direction == NavigateFocusRing.Down;
				if (flag3)
				{
					rect2.yMax = rect.yMax;
				}
				else
				{
					bool flag4 = direction == NavigateFocusRing.Left;
					if (flag4)
					{
						rect2.xMin = rect.xMin;
					}
					else
					{
						bool flag5 = direction == NavigateFocusRing.Right;
						if (flag5)
						{
							rect2.xMax = rect.xMax;
						}
					}
				}
			}
			NavigateFocusRing.FocusableHierarchyTraversal focusableHierarchyTraversal = default(NavigateFocusRing.FocusableHierarchyTraversal);
			focusableHierarchyTraversal.currentFocusable = visualElement;
			focusableHierarchyTraversal.direction = direction;
			focusableHierarchyTraversal.validRect = rect2;
			focusableHierarchyTraversal.firstPass = true;
			Focusable focusable = focusableHierarchyTraversal.GetBestOverall(this.m_Root, null);
			bool flag6 = focusable != null;
			Focusable focusable2;
			if (flag6)
			{
				focusable2 = focusable;
			}
			else
			{
				rect2 = new Rect(worldBound.position - Vector2.one, worldBound.size + Vector2.one * 2f);
				bool flag7 = direction == NavigateFocusRing.Down;
				if (flag7)
				{
					rect2.yMin = rect.yMin;
				}
				else
				{
					bool flag8 = direction == NavigateFocusRing.Up;
					if (flag8)
					{
						rect2.yMax = rect.yMax;
					}
					else
					{
						bool flag9 = direction == NavigateFocusRing.Right;
						if (flag9)
						{
							rect2.xMin = rect.xMin;
						}
						else
						{
							bool flag10 = direction == NavigateFocusRing.Left;
							if (flag10)
							{
								rect2.xMax = rect.xMax;
							}
						}
					}
				}
				focusableHierarchyTraversal = default(NavigateFocusRing.FocusableHierarchyTraversal);
				focusableHierarchyTraversal.currentFocusable = visualElement;
				focusableHierarchyTraversal.direction = direction;
				focusableHierarchyTraversal.validRect = rect2;
				focusableHierarchyTraversal.firstPass = false;
				focusable = focusableHierarchyTraversal.GetBestOverall(this.m_Root, null);
				bool flag11 = focusable != null;
				if (flag11)
				{
					focusable2 = focusable;
				}
				else
				{
					focusable2 = currentFocusable;
				}
			}
			return focusable2;
		}

		// Token: 0x06000D4D RID: 3405 RVA: 0x00035DD0 File Offset: 0x00033FD0
		private static bool IsActive(VisualElement v)
		{
			return v.resolvedStyle.display != DisplayStyle.None && v.enabledInHierarchy;
		}

		// Token: 0x06000D4E RID: 3406 RVA: 0x00035DFC File Offset: 0x00033FFC
		private static bool IsNavigable(Focusable focusable)
		{
			return focusable.canGrabFocus && focusable.tabIndex >= 0 && !focusable.delegatesFocus && !focusable.excludeFromFocusRing;
		}

		// Token: 0x04000686 RID: 1670
		public static readonly NavigateFocusRing.ChangeDirection Left = new NavigateFocusRing.ChangeDirection(1);

		// Token: 0x04000687 RID: 1671
		public static readonly NavigateFocusRing.ChangeDirection Right = new NavigateFocusRing.ChangeDirection(2);

		// Token: 0x04000688 RID: 1672
		public static readonly NavigateFocusRing.ChangeDirection Up = new NavigateFocusRing.ChangeDirection(3);

		// Token: 0x04000689 RID: 1673
		public static readonly NavigateFocusRing.ChangeDirection Down = new NavigateFocusRing.ChangeDirection(4);

		// Token: 0x0400068A RID: 1674
		public static readonly FocusChangeDirection Next = VisualElementFocusChangeDirection.right;

		// Token: 0x0400068B RID: 1675
		public static readonly FocusChangeDirection Previous = VisualElementFocusChangeDirection.left;

		// Token: 0x0400068C RID: 1676
		private readonly VisualElement m_Root;

		// Token: 0x0400068D RID: 1677
		private readonly VisualElementFocusRing m_Ring;

		// Token: 0x02000217 RID: 535
		public class ChangeDirection : FocusChangeDirection
		{
			// Token: 0x06000D50 RID: 3408 RVA: 0x00035E81 File Offset: 0x00034081
			public ChangeDirection(int i)
				: base(i)
			{
			}
		}

		// Token: 0x02000218 RID: 536
		private struct FocusableHierarchyTraversal
		{
			// Token: 0x06000D51 RID: 3409 RVA: 0x00035E8C File Offset: 0x0003408C
			private bool ValidateHierarchyTraversal(VisualElement v)
			{
				return NavigateFocusRing.IsActive(v) && v.worldBoundingBox.Overlaps(this.validRect);
			}

			// Token: 0x06000D52 RID: 3410 RVA: 0x00035EC0 File Offset: 0x000340C0
			private bool ValidateElement(VisualElement v)
			{
				return NavigateFocusRing.IsNavigable(v) && v.worldBound.Overlaps(this.validRect);
			}

			// Token: 0x06000D53 RID: 3411 RVA: 0x00035EF4 File Offset: 0x000340F4
			private int Order(VisualElement a, VisualElement b)
			{
				Rect worldBound = a.worldBound;
				Rect worldBound2 = b.worldBound;
				int num = this.StrictOrder(worldBound, worldBound2);
				return (num != 0) ? num : this.TieBreaker(worldBound, worldBound2);
			}

			// Token: 0x06000D54 RID: 3412 RVA: 0x00035F2C File Offset: 0x0003412C
			private int StrictOrder(VisualElement a, VisualElement b)
			{
				return this.StrictOrder(a.worldBound, b.worldBound);
			}

			// Token: 0x06000D55 RID: 3413 RVA: 0x00035F50 File Offset: 0x00034150
			private int StrictOrder(Rect ra, Rect rb)
			{
				float num = 0f;
				bool flag = this.direction == NavigateFocusRing.Up;
				if (flag)
				{
					num = rb.yMax - ra.yMax;
				}
				else
				{
					bool flag2 = this.direction == NavigateFocusRing.Down;
					if (flag2)
					{
						num = ra.yMin - rb.yMin;
					}
					else
					{
						bool flag3 = this.direction == NavigateFocusRing.Left;
						if (flag3)
						{
							num = rb.xMax - ra.xMax;
						}
						else
						{
							bool flag4 = this.direction == NavigateFocusRing.Right;
							if (flag4)
							{
								num = ra.xMin - rb.xMin;
							}
						}
					}
				}
				bool flag5 = !Mathf.Approximately(num, 0f);
				int num2;
				if (flag5)
				{
					num2 = ((num > 0f) ? 1 : (-1));
				}
				else
				{
					num2 = 0;
				}
				return num2;
			}

			// Token: 0x06000D56 RID: 3414 RVA: 0x0003601C File Offset: 0x0003421C
			private int TieBreaker(Rect ra, Rect rb)
			{
				Rect worldBound = this.currentFocusable.worldBound;
				float num = (ra.min - worldBound.min).sqrMagnitude - (rb.min - worldBound.min).sqrMagnitude;
				bool flag = !Mathf.Approximately(num, 0f);
				int num2;
				if (flag)
				{
					num2 = ((num > 0f) ? 1 : (-1));
				}
				else
				{
					num2 = 0;
				}
				return num2;
			}

			// Token: 0x06000D57 RID: 3415 RVA: 0x00036098 File Offset: 0x00034298
			public VisualElement GetBestOverall(VisualElement candidate, VisualElement bestSoFar = null)
			{
				bool flag = !this.ValidateHierarchyTraversal(candidate);
				VisualElement visualElement;
				if (flag)
				{
					visualElement = bestSoFar;
				}
				else
				{
					bool flag2 = this.ValidateElement(candidate);
					if (flag2)
					{
						bool flag3 = (!this.firstPass || this.StrictOrder(candidate, this.currentFocusable) > 0) && (bestSoFar == null || this.Order(bestSoFar, candidate) > 0);
						if (flag3)
						{
							bestSoFar = candidate;
						}
						visualElement = bestSoFar;
					}
					else
					{
						int childCount = candidate.hierarchy.childCount;
						for (int i = 0; i < childCount; i++)
						{
							VisualElement visualElement2 = candidate.hierarchy[i];
							bestSoFar = this.GetBestOverall(visualElement2, bestSoFar);
						}
						visualElement = bestSoFar;
					}
				}
				return visualElement;
			}

			// Token: 0x0400068E RID: 1678
			public VisualElement currentFocusable;

			// Token: 0x0400068F RID: 1679
			public Rect validRect;

			// Token: 0x04000690 RID: 1680
			public bool firstPass;

			// Token: 0x04000691 RID: 1681
			public NavigateFocusRing.ChangeDirection direction;
		}
	}
}
