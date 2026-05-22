using System;
using Unity.Profiling;

namespace UnityEngine.UIElements
{
	// Token: 0x02000390 RID: 912
	internal class VisualTreeHierarchyFlagsUpdater : BaseVisualTreeUpdater
	{
		// Token: 0x170005C1 RID: 1473
		// (get) Token: 0x0600187D RID: 6269 RVA: 0x00067759 File Offset: 0x00065959
		public override ProfilerMarker profilerMarker
		{
			get
			{
				return VisualTreeHierarchyFlagsUpdater.s_ProfilerMarker;
			}
		}

		// Token: 0x0600187E RID: 6270 RVA: 0x00067760 File Offset: 0x00065960
		public override void OnVersionChanged(VisualElement ve, VersionChangeType versionChangeType)
		{
			bool flag = (versionChangeType & (VersionChangeType.Hierarchy | VersionChangeType.Overflow | VersionChangeType.BorderWidth | VersionChangeType.Transform | VersionChangeType.Size | VersionChangeType.EventCallbackCategories | VersionChangeType.Picking)) == (VersionChangeType)0;
			if (!flag)
			{
				bool flag2 = (versionChangeType & VersionChangeType.Transform) > (VersionChangeType)0;
				bool flag3 = (versionChangeType & (VersionChangeType.Overflow | VersionChangeType.BorderWidth | VersionChangeType.Transform | VersionChangeType.Size)) > (VersionChangeType)0;
				bool flag4 = (versionChangeType & (VersionChangeType.Hierarchy | VersionChangeType.EventCallbackCategories)) > (VersionChangeType)0;
				VisualElementFlags visualElementFlags = (flag2 ? (VisualElementFlags.WorldTransformDirty | VisualElementFlags.WorldBoundingBoxDirty) : ((VisualElementFlags)0)) | (flag3 ? VisualElementFlags.WorldClipDirty : ((VisualElementFlags)0)) | (flag4 ? VisualElementFlags.EventCallbackParentCategoriesDirty : ((VisualElementFlags)0));
				VisualElementFlags visualElementFlags2 = visualElementFlags & ~ve.m_Flags;
				bool flag5 = visualElementFlags2 > (VisualElementFlags)0;
				if (flag5)
				{
					VisualTreeHierarchyFlagsUpdater.DirtyHierarchy(ve, visualElementFlags2);
				}
				VisualTreeHierarchyFlagsUpdater.DirtyBoundingBoxHierarchy(ve);
				this.m_Version += 1U;
			}
		}

		// Token: 0x0600187F RID: 6271 RVA: 0x000677F4 File Offset: 0x000659F4
		private static void DirtyHierarchy(VisualElement ve, VisualElementFlags mustDirtyFlags)
		{
			ve.m_Flags |= mustDirtyFlags;
			int childCount = ve.hierarchy.childCount;
			for (int i = 0; i < childCount; i++)
			{
				VisualElement visualElement = ve.hierarchy[i];
				VisualElementFlags visualElementFlags = mustDirtyFlags & ~visualElement.m_Flags;
				bool flag = visualElementFlags > (VisualElementFlags)0;
				if (flag)
				{
					VisualTreeHierarchyFlagsUpdater.DirtyHierarchy(visualElement, visualElementFlags);
				}
			}
		}

		// Token: 0x06001880 RID: 6272 RVA: 0x00067864 File Offset: 0x00065A64
		private static void DirtyBoundingBoxHierarchy(VisualElement ve)
		{
			ve.isBoundingBoxDirty = true;
			ve.isWorldBoundingBoxDirty = true;
			VisualElement visualElement = ve.hierarchy.parent;
			while (visualElement != null && !visualElement.isBoundingBoxDirty)
			{
				visualElement.isBoundingBoxDirty = true;
				visualElement.isWorldBoundingBoxDirty = true;
				visualElement = visualElement.hierarchy.parent;
			}
		}

		// Token: 0x06001881 RID: 6273 RVA: 0x000678C8 File Offset: 0x00065AC8
		public override void Update()
		{
			bool flag = this.m_Version == this.m_LastVersion;
			if (!flag)
			{
				this.m_LastVersion = this.m_Version;
				base.panel.UpdateElementUnderPointers();
				base.panel.visualTree.UpdateBoundingBox();
			}
		}

		// Token: 0x04000C54 RID: 3156
		private uint m_Version = 0U;

		// Token: 0x04000C55 RID: 3157
		private uint m_LastVersion = 0U;

		// Token: 0x04000C56 RID: 3158
		private static readonly string s_Description = "Update Hierarchy Flags";

		// Token: 0x04000C57 RID: 3159
		private static readonly ProfilerMarker s_ProfilerMarker = new ProfilerMarker(VisualTreeHierarchyFlagsUpdater.s_Description);
	}
}
