using System;
using UnityEngine.Scripting;

namespace UnityEngine
{
	// Token: 0x02000024 RID: 36
	public class TextEditor
	{
		// Token: 0x0600017B RID: 379 RVA: 0x00008670 File Offset: 0x00006870
		[RequiredByNativeCode]
		public TextEditor()
		{
		}

		// Token: 0x0400011E RID: 286
		public TouchScreenKeyboard keyboardOnScreen = null;

		// Token: 0x0400011F RID: 287
		public int controlID = 0;

		// Token: 0x04000120 RID: 288
		public GUIStyle style = GUIStyle.none;

		// Token: 0x04000121 RID: 289
		public bool multiline = false;

		// Token: 0x04000122 RID: 290
		public bool hasHorizontalCursorPos = false;

		// Token: 0x04000123 RID: 291
		public bool isPasswordField = false;

		// Token: 0x04000124 RID: 292
		public Vector2 scrollOffset = Vector2.zero;

		// Token: 0x04000125 RID: 293
		private GUIContent m_Content = new GUIContent();

		// Token: 0x04000126 RID: 294
		private int m_CursorIndex = 0;

		// Token: 0x04000127 RID: 295
		private int m_SelectIndex = 0;

		// Token: 0x04000128 RID: 296
		private bool m_RevealCursor = false;

		// Token: 0x04000129 RID: 297
		private bool m_MouseDragSelectsWholeWords = false;

		// Token: 0x0400012A RID: 298
		private int m_DblClickInitPos = 0;

		// Token: 0x0400012B RID: 299
		private TextEditor.DblClickSnapping m_DblClickSnap = TextEditor.DblClickSnapping.WORDS;

		// Token: 0x0400012C RID: 300
		private bool m_bJustSelected = false;

		// Token: 0x0400012D RID: 301
		private int m_iAltCursorPos = -1;

		// Token: 0x02000025 RID: 37
		public enum DblClickSnapping : byte
		{
			// Token: 0x0400012F RID: 303
			WORDS,
			// Token: 0x04000130 RID: 304
			PARAGRAPHS
		}
	}
}
