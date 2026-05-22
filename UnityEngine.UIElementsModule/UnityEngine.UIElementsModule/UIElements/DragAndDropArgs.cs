using System;
using System.Runtime.CompilerServices;

namespace UnityEngine.UIElements
{
	// Token: 0x0200014A RID: 330
	internal struct DragAndDropArgs : IListDragAndDropArgs
	{
		// Token: 0x170001D5 RID: 469
		// (set) Token: 0x0600092A RID: 2346 RVA: 0x00029EE7 File Offset: 0x000280E7
		public object target
		{
			[CompilerGenerated]
			set
			{
				this.<target>k__BackingField = value;
			}
		}

		// Token: 0x170001D6 RID: 470
		// (get) Token: 0x0600092B RID: 2347 RVA: 0x00029EF0 File Offset: 0x000280F0
		// (set) Token: 0x0600092C RID: 2348 RVA: 0x00029EF8 File Offset: 0x000280F8
		public int insertAtIndex { readonly get; set; }

		// Token: 0x170001D7 RID: 471
		// (get) Token: 0x0600092D RID: 2349 RVA: 0x00029F01 File Offset: 0x00028101
		// (set) Token: 0x0600092E RID: 2350 RVA: 0x00029F09 File Offset: 0x00028109
		public int parentId { readonly get; set; }

		// Token: 0x170001D8 RID: 472
		// (get) Token: 0x0600092F RID: 2351 RVA: 0x00029F12 File Offset: 0x00028112
		// (set) Token: 0x06000930 RID: 2352 RVA: 0x00029F1A File Offset: 0x0002811A
		public int childIndex { readonly get; set; }

		// Token: 0x170001D9 RID: 473
		// (get) Token: 0x06000931 RID: 2353 RVA: 0x00029F23 File Offset: 0x00028123
		// (set) Token: 0x06000932 RID: 2354 RVA: 0x00029F2B File Offset: 0x0002812B
		public DragAndDropPosition dragAndDropPosition { readonly get; set; }

		// Token: 0x170001DA RID: 474
		// (get) Token: 0x06000933 RID: 2355 RVA: 0x00029F34 File Offset: 0x00028134
		// (set) Token: 0x06000934 RID: 2356 RVA: 0x00029F3C File Offset: 0x0002813C
		public DragAndDropData dragAndDropData { readonly get; set; }
	}
}
