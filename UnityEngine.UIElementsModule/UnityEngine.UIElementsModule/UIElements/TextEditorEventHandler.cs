using System;

namespace UnityEngine.UIElements
{
	// Token: 0x020000BB RID: 187
	internal class TextEditorEventHandler
	{
		// Token: 0x0600055E RID: 1374 RVA: 0x000186A3 File Offset: 0x000168A3
		protected TextEditorEventHandler(TextElement textElement, TextEditingUtilities editingUtilities)
		{
			this.textElement = textElement;
			this.editingUtilities = editingUtilities;
		}

		// Token: 0x0600055F RID: 1375 RVA: 0x00002F4A File Offset: 0x0000114A
		public virtual void ExecuteDefaultActionAtTarget(EventBase evt)
		{
		}

		// Token: 0x040002E6 RID: 742
		protected TextElement textElement;

		// Token: 0x040002E7 RID: 743
		protected TextEditingUtilities editingUtilities;
	}
}
