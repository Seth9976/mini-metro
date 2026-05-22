using System;

namespace UnityEngine.UIElements
{
	// Token: 0x0200030F RID: 783
	public interface ITextSelection
	{
		// Token: 0x17000560 RID: 1376
		// (get) Token: 0x0600165B RID: 5723
		// (set) Token: 0x0600165C RID: 5724
		bool isSelectable { get; set; }

		// Token: 0x17000561 RID: 1377
		// (get) Token: 0x0600165D RID: 5725
		// (set) Token: 0x0600165E RID: 5726
		Color cursorColor { get; set; }

		// Token: 0x17000562 RID: 1378
		// (get) Token: 0x0600165F RID: 5727
		// (set) Token: 0x06001660 RID: 5728
		int cursorIndex { get; set; }

		// Token: 0x17000563 RID: 1379
		// (get) Token: 0x06001661 RID: 5729
		bool doubleClickSelectsWord { get; }

		// Token: 0x17000564 RID: 1380
		// (get) Token: 0x06001662 RID: 5730
		// (set) Token: 0x06001663 RID: 5731
		int selectIndex { get; set; }

		// Token: 0x17000565 RID: 1381
		// (get) Token: 0x06001664 RID: 5732
		// (set) Token: 0x06001665 RID: 5733
		Color selectionColor { get; set; }

		// Token: 0x17000566 RID: 1382
		// (get) Token: 0x06001666 RID: 5734
		bool tripleClickSelectsLine { get; }

		// Token: 0x06001667 RID: 5735
		bool HasSelection();

		// Token: 0x06001668 RID: 5736
		void SelectAll();

		// Token: 0x06001669 RID: 5737
		void SelectNone();

		// Token: 0x17000567 RID: 1383
		// (get) Token: 0x0600166A RID: 5738
		// (set) Token: 0x0600166B RID: 5739
		bool selectAllOnFocus { get; set; }

		// Token: 0x17000568 RID: 1384
		// (get) Token: 0x0600166C RID: 5740
		// (set) Token: 0x0600166D RID: 5741
		bool selectAllOnMouseUp { get; set; }

		// Token: 0x17000569 RID: 1385
		// (get) Token: 0x0600166E RID: 5742
		Vector2 cursorPosition { get; }

		// Token: 0x1700056A RID: 1386
		// (get) Token: 0x0600166F RID: 5743
		float lineHeightAtCursorPosition { get; }

		// Token: 0x1700056B RID: 1387
		// (get) Token: 0x06001670 RID: 5744
		float cursorWidth { get; }
	}
}
