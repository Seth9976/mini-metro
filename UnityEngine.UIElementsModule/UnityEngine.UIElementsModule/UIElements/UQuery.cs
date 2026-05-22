using System;
using System.Collections.Generic;
using UnityEngine.UIElements.StyleSheets;

namespace UnityEngine.UIElements
{
	// Token: 0x0200031C RID: 796
	public static class UQuery
	{
		// Token: 0x0200031D RID: 797
		internal interface IVisualPredicateWrapper
		{
			// Token: 0x060016D3 RID: 5843
			bool Predicate(object e);
		}

		// Token: 0x0200031E RID: 798
		internal class IsOfType<T> : UQuery.IVisualPredicateWrapper where T : VisualElement
		{
			// Token: 0x060016D4 RID: 5844 RVA: 0x00061A2C File Offset: 0x0005FC2C
			public bool Predicate(object e)
			{
				return e is T;
			}

			// Token: 0x04000B3A RID: 2874
			public static UQuery.IsOfType<T> s_Instance = new UQuery.IsOfType<T>();
		}

		// Token: 0x0200031F RID: 799
		internal abstract class UQueryMatcher : HierarchyTraversal
		{
			// Token: 0x060016D8 RID: 5848 RVA: 0x00061A5D File Offset: 0x0005FC5D
			public override void Traverse(VisualElement element)
			{
				base.Traverse(element);
			}

			// Token: 0x060016D9 RID: 5849 RVA: 0x00061A68 File Offset: 0x0005FC68
			protected virtual bool OnRuleMatchedElement(RuleMatcher matcher, VisualElement element)
			{
				return false;
			}

			// Token: 0x060016DA RID: 5850 RVA: 0x00002F4A File Offset: 0x0000114A
			private static void NoProcessResult(VisualElement e, MatchResultInfo i)
			{
			}

			// Token: 0x060016DB RID: 5851 RVA: 0x00061A7C File Offset: 0x0005FC7C
			public override void TraverseRecursive(VisualElement element, int depth)
			{
				int count = this.m_Matchers.Count;
				int count2 = this.m_Matchers.Count;
				for (int j = 0; j < count2; j++)
				{
					RuleMatcher ruleMatcher = this.m_Matchers[j];
					bool flag = StyleSelectorHelper.MatchRightToLeft(element, ruleMatcher.complexSelector, delegate(VisualElement e, MatchResultInfo i)
					{
						UQuery.UQueryMatcher.NoProcessResult(e, i);
					});
					if (flag)
					{
						bool flag2 = this.OnRuleMatchedElement(ruleMatcher, element);
						if (flag2)
						{
							return;
						}
					}
				}
				base.Recurse(element, depth);
				bool flag3 = this.m_Matchers.Count > count;
				if (flag3)
				{
					this.m_Matchers.RemoveRange(count, this.m_Matchers.Count - count);
					return;
				}
			}

			// Token: 0x060016DC RID: 5852 RVA: 0x00061B40 File Offset: 0x0005FD40
			public virtual void Run(VisualElement root, List<RuleMatcher> matchers)
			{
				this.m_Matchers = matchers;
				this.Traverse(root);
			}

			// Token: 0x04000B3B RID: 2875
			internal List<RuleMatcher> m_Matchers;
		}

		// Token: 0x02000321 RID: 801
		internal abstract class SingleQueryMatcher : UQuery.UQueryMatcher
		{
			// Token: 0x17000571 RID: 1393
			// (get) Token: 0x060016E0 RID: 5856 RVA: 0x00061B68 File Offset: 0x0005FD68
			// (set) Token: 0x060016E1 RID: 5857 RVA: 0x00061B70 File Offset: 0x0005FD70
			public VisualElement match { get; set; }

			// Token: 0x060016E2 RID: 5858 RVA: 0x00061B79 File Offset: 0x0005FD79
			public override void Run(VisualElement root, List<RuleMatcher> matchers)
			{
				this.match = null;
				base.Run(root, matchers);
				this.m_Matchers = null;
			}

			// Token: 0x060016E3 RID: 5859 RVA: 0x00061B94 File Offset: 0x0005FD94
			public bool IsInUse()
			{
				return this.m_Matchers != null;
			}

			// Token: 0x060016E4 RID: 5860
			public abstract UQuery.SingleQueryMatcher CreateNew();
		}

		// Token: 0x02000322 RID: 802
		internal class FirstQueryMatcher : UQuery.SingleQueryMatcher
		{
			// Token: 0x060016E6 RID: 5862 RVA: 0x00061BB8 File Offset: 0x0005FDB8
			protected override bool OnRuleMatchedElement(RuleMatcher matcher, VisualElement element)
			{
				bool flag = base.match == null;
				if (flag)
				{
					base.match = element;
				}
				return true;
			}

			// Token: 0x060016E7 RID: 5863 RVA: 0x00061BE0 File Offset: 0x0005FDE0
			public override UQuery.SingleQueryMatcher CreateNew()
			{
				return new UQuery.FirstQueryMatcher();
			}

			// Token: 0x04000B3F RID: 2879
			public static readonly UQuery.FirstQueryMatcher Instance = new UQuery.FirstQueryMatcher();
		}
	}
}
