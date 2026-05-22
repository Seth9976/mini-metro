using System;
using System.Collections;
using System.Collections.Generic;

namespace UnityEngine.UIElements
{
	// Token: 0x02000323 RID: 803
	public struct UQueryState<T> : IEnumerable<T>, IEnumerable, IEquatable<UQueryState<T>> where T : VisualElement
	{
		// Token: 0x060016EA RID: 5866 RVA: 0x00061BFC File Offset: 0x0005FDFC
		internal UQueryState(VisualElement element, List<RuleMatcher> matchers)
		{
			this.m_Element = element;
			this.m_Matchers = matchers;
		}

		// Token: 0x060016EB RID: 5867 RVA: 0x00061C10 File Offset: 0x0005FE10
		public UQueryState<T> RebuildOn(VisualElement element)
		{
			return new UQueryState<T>(element, this.m_Matchers);
		}

		// Token: 0x060016EC RID: 5868 RVA: 0x00061C30 File Offset: 0x0005FE30
		private T Single(UQuery.SingleQueryMatcher matcher)
		{
			bool flag = matcher.IsInUse();
			if (flag)
			{
				matcher = matcher.CreateNew();
			}
			matcher.Run(this.m_Element, this.m_Matchers);
			T t = matcher.match as T;
			matcher.match = null;
			return t;
		}

		// Token: 0x060016ED RID: 5869 RVA: 0x00061C83 File Offset: 0x0005FE83
		public T First()
		{
			return this.Single(UQuery.FirstQueryMatcher.Instance);
		}

		// Token: 0x060016EE RID: 5870 RVA: 0x00061C90 File Offset: 0x0005FE90
		public UQueryState<T>.Enumerator GetEnumerator()
		{
			return new UQueryState<T>.Enumerator(this);
		}

		// Token: 0x060016EF RID: 5871 RVA: 0x00061C9D File Offset: 0x0005FE9D
		IEnumerator<T> IEnumerable<T>.GetEnumerator()
		{
			return this.GetEnumerator();
		}

		// Token: 0x060016F0 RID: 5872 RVA: 0x00061C9D File Offset: 0x0005FE9D
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.GetEnumerator();
		}

		// Token: 0x060016F1 RID: 5873 RVA: 0x00061CAC File Offset: 0x0005FEAC
		public bool Equals(UQueryState<T> other)
		{
			return this.m_Element == other.m_Element && EqualityComparer<List<RuleMatcher>>.Default.Equals(this.m_Matchers, other.m_Matchers);
		}

		// Token: 0x060016F2 RID: 5874 RVA: 0x00061CE8 File Offset: 0x0005FEE8
		public override bool Equals(object obj)
		{
			bool flag = !(obj is UQueryState<T>);
			return !flag && this.Equals((UQueryState<T>)obj);
		}

		// Token: 0x060016F3 RID: 5875 RVA: 0x00061D1C File Offset: 0x0005FF1C
		public override int GetHashCode()
		{
			int num = 488160421;
			num = num * -1521134295 + EqualityComparer<VisualElement>.Default.GetHashCode(this.m_Element);
			return num * -1521134295 + EqualityComparer<List<RuleMatcher>>.Default.GetHashCode(this.m_Matchers);
		}

		// Token: 0x04000B40 RID: 2880
		private static UQueryState<T>.ActionQueryMatcher s_Action = new UQueryState<T>.ActionQueryMatcher();

		// Token: 0x04000B41 RID: 2881
		private readonly VisualElement m_Element;

		// Token: 0x04000B42 RID: 2882
		internal readonly List<RuleMatcher> m_Matchers;

		// Token: 0x04000B43 RID: 2883
		private static readonly UQueryState<T>.ListQueryMatcher<T> s_List = new UQueryState<T>.ListQueryMatcher<T>();

		// Token: 0x04000B44 RID: 2884
		private static readonly UQueryState<T>.ListQueryMatcher<VisualElement> s_EnumerationList = new UQueryState<T>.ListQueryMatcher<VisualElement>();

		// Token: 0x02000324 RID: 804
		private class ListQueryMatcher<TElement> : UQuery.UQueryMatcher where TElement : VisualElement
		{
			// Token: 0x17000572 RID: 1394
			// (get) Token: 0x060016F5 RID: 5877 RVA: 0x00061D87 File Offset: 0x0005FF87
			// (set) Token: 0x060016F6 RID: 5878 RVA: 0x00061D8F File Offset: 0x0005FF8F
			public List<TElement> matches { get; set; }

			// Token: 0x060016F7 RID: 5879 RVA: 0x00061D98 File Offset: 0x0005FF98
			protected override bool OnRuleMatchedElement(RuleMatcher matcher, VisualElement element)
			{
				this.matches.Add(element as TElement);
				return false;
			}

			// Token: 0x060016F8 RID: 5880 RVA: 0x00061DC2 File Offset: 0x0005FFC2
			public void Reset()
			{
				this.matches = null;
			}
		}

		// Token: 0x02000325 RID: 805
		private class ActionQueryMatcher : UQuery.UQueryMatcher
		{
			// Token: 0x17000573 RID: 1395
			// (get) Token: 0x060016FA RID: 5882 RVA: 0x00061DCD File Offset: 0x0005FFCD
			internal Action<T> callBack { get; }

			// Token: 0x060016FB RID: 5883 RVA: 0x00061DD8 File Offset: 0x0005FFD8
			protected override bool OnRuleMatchedElement(RuleMatcher matcher, VisualElement element)
			{
				T t = element as T;
				bool flag = t != null;
				if (flag)
				{
					this.callBack(t);
				}
				return false;
			}
		}

		// Token: 0x02000326 RID: 806
		public struct Enumerator : IEnumerator<T>, IEnumerator, IDisposable
		{
			// Token: 0x060016FD RID: 5885 RVA: 0x00061E14 File Offset: 0x00060014
			internal Enumerator(UQueryState<T> queryState)
			{
				this.iterationList = VisualElementListPool.Get(0);
				UQueryState<T>.s_EnumerationList.matches = this.iterationList;
				UQueryState<T>.s_EnumerationList.Run(queryState.m_Element, queryState.m_Matchers);
				UQueryState<T>.s_EnumerationList.Reset();
				this.currentIndex = -1;
			}

			// Token: 0x17000574 RID: 1396
			// (get) Token: 0x060016FE RID: 5886 RVA: 0x00061E68 File Offset: 0x00060068
			public T Current
			{
				get
				{
					return (T)((object)this.iterationList[this.currentIndex]);
				}
			}

			// Token: 0x17000575 RID: 1397
			// (get) Token: 0x060016FF RID: 5887 RVA: 0x00061E80 File Offset: 0x00060080
			object IEnumerator.Current
			{
				get
				{
					return this.Current;
				}
			}

			// Token: 0x06001700 RID: 5888 RVA: 0x00061E90 File Offset: 0x00060090
			public bool MoveNext()
			{
				int num = this.currentIndex + 1;
				this.currentIndex = num;
				return num < this.iterationList.Count;
			}

			// Token: 0x06001701 RID: 5889 RVA: 0x00061EC0 File Offset: 0x000600C0
			public void Reset()
			{
				this.currentIndex = -1;
			}

			// Token: 0x06001702 RID: 5890 RVA: 0x00061ECA File Offset: 0x000600CA
			public void Dispose()
			{
				VisualElementListPool.Release(this.iterationList);
				this.iterationList = null;
			}

			// Token: 0x04000B47 RID: 2887
			private List<VisualElement> iterationList;

			// Token: 0x04000B48 RID: 2888
			private int currentIndex;
		}
	}
}
