using System;
using System.Collections.Generic;
using Unity.Profiling;

namespace UnityEngine.UIElements
{
	// Token: 0x02000395 RID: 917
	internal class VisualTreeStyleUpdater : BaseVisualTreeUpdater
	{
		// Token: 0x170005C2 RID: 1474
		// (get) Token: 0x06001892 RID: 6290 RVA: 0x00067BCE File Offset: 0x00065DCE
		public override ProfilerMarker profilerMarker
		{
			get
			{
				return VisualTreeStyleUpdater.s_ProfilerMarker;
			}
		}

		// Token: 0x06001893 RID: 6291 RVA: 0x00067BD8 File Offset: 0x00065DD8
		public override void OnVersionChanged(VisualElement ve, VersionChangeType versionChangeType)
		{
			bool flag = (versionChangeType & (VersionChangeType.StyleSheet | VersionChangeType.TransitionProperty)) == (VersionChangeType)0;
			if (!flag)
			{
				this.m_Version += 1U;
				bool flag2 = (versionChangeType & VersionChangeType.StyleSheet) > (VersionChangeType)0;
				if (flag2)
				{
					bool isApplyingStyles = this.m_IsApplyingStyles;
					if (isApplyingStyles)
					{
						this.m_ApplyStyleUpdateList.Add(ve);
					}
					else
					{
						this.m_StyleContextHierarchyTraversal.AddChangedElement(ve, versionChangeType);
					}
				}
				bool flag3 = (versionChangeType & VersionChangeType.TransitionProperty) > (VersionChangeType)0;
				if (flag3)
				{
					this.m_TransitionPropertyUpdateList.Add(ve);
				}
			}
		}

		// Token: 0x06001894 RID: 6292 RVA: 0x00067C5C File Offset: 0x00065E5C
		public override void Update()
		{
			bool flag = this.m_Version == this.m_LastVersion;
			if (!flag)
			{
				this.m_LastVersion = this.m_Version;
				this.ApplyStyles();
				this.m_StyleContextHierarchyTraversal.Clear();
				foreach (VisualElement visualElement in this.m_ApplyStyleUpdateList)
				{
					this.m_StyleContextHierarchyTraversal.AddChangedElement(visualElement, VersionChangeType.StyleSheet);
				}
				this.m_ApplyStyleUpdateList.Clear();
				foreach (VisualElement visualElement2 in this.m_TransitionPropertyUpdateList)
				{
					bool flag2 = visualElement2.hasRunningAnimations || visualElement2.hasCompletedAnimations;
					if (flag2)
					{
						ComputedTransitionUtils.UpdateComputedTransitions(visualElement2.computedStyle);
						this.m_StyleContextHierarchyTraversal.CancelAnimationsWithNoTransitionProperty(visualElement2, visualElement2.computedStyle);
					}
				}
				this.m_TransitionPropertyUpdateList.Clear();
			}
		}

		// Token: 0x170005C3 RID: 1475
		// (get) Token: 0x06001895 RID: 6293 RVA: 0x00067D88 File Offset: 0x00065F88
		// (set) Token: 0x06001896 RID: 6294 RVA: 0x00067D90 File Offset: 0x00065F90
		private protected bool disposed { protected get; private set; }

		// Token: 0x06001897 RID: 6295 RVA: 0x00067D9C File Offset: 0x00065F9C
		protected override void Dispose(bool disposing)
		{
			bool disposed = this.disposed;
			if (!disposed)
			{
				if (disposing)
				{
					this.m_StyleContextHierarchyTraversal.Clear();
				}
				this.disposed = true;
			}
		}

		// Token: 0x06001898 RID: 6296 RVA: 0x00067DD0 File Offset: 0x00065FD0
		private void ApplyStyles()
		{
			Debug.Assert(base.visualTree.panel != null);
			this.m_IsApplyingStyles = true;
			this.m_StyleContextHierarchyTraversal.PrepareTraversal(base.panel.scaledPixelsPerPoint);
			this.m_StyleContextHierarchyTraversal.Traverse(base.visualTree);
			this.m_IsApplyingStyles = false;
		}

		// Token: 0x04000C66 RID: 3174
		private HashSet<VisualElement> m_ApplyStyleUpdateList = new HashSet<VisualElement>();

		// Token: 0x04000C67 RID: 3175
		private HashSet<VisualElement> m_TransitionPropertyUpdateList = new HashSet<VisualElement>();

		// Token: 0x04000C68 RID: 3176
		private bool m_IsApplyingStyles = false;

		// Token: 0x04000C69 RID: 3177
		private uint m_Version = 0U;

		// Token: 0x04000C6A RID: 3178
		private uint m_LastVersion = 0U;

		// Token: 0x04000C6B RID: 3179
		private VisualTreeStyleUpdaterTraversal m_StyleContextHierarchyTraversal = new VisualTreeStyleUpdaterTraversal();

		// Token: 0x04000C6C RID: 3180
		private static readonly string s_Description = "Update Style";

		// Token: 0x04000C6D RID: 3181
		private static readonly ProfilerMarker s_ProfilerMarker = new ProfilerMarker(VisualTreeStyleUpdater.s_Description);
	}
}
