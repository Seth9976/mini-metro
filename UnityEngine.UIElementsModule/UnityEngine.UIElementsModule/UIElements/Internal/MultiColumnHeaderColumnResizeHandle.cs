using System;

namespace UnityEngine.UIElements.Internal
{
	// Token: 0x02000442 RID: 1090
	internal class MultiColumnHeaderColumnResizeHandle : VisualElement
	{
		// Token: 0x170006B9 RID: 1721
		// (get) Token: 0x06001D3C RID: 7484 RVA: 0x00089C69 File Offset: 0x00087E69
		public VisualElement dragArea { get; }

		// Token: 0x06001D3D RID: 7485 RVA: 0x00089C74 File Offset: 0x00087E74
		public MultiColumnHeaderColumnResizeHandle()
		{
			base.AddToClassList(MultiColumnHeaderColumnResizeHandle.ussClassName);
			this.dragArea = new VisualElement
			{
				focusable = true
			};
			this.dragArea.AddToClassList(MultiColumnHeaderColumnResizeHandle.dragAreaUssClassName);
			base.Add(this.dragArea);
		}

		// Token: 0x0400108F RID: 4239
		public static readonly string ussClassName = MultiColumnCollectionHeader.ussClassName + "__column-resize-handle";

		// Token: 0x04001090 RID: 4240
		public static readonly string dragAreaUssClassName = MultiColumnHeaderColumnResizeHandle.ussClassName + "__drag-area";
	}
}
