using System;

namespace UnityEngine
{
	// Token: 0x02000021 RID: 33
	internal enum TextEditOp
	{
		// Token: 0x040000E3 RID: 227
		MoveLeft,
		// Token: 0x040000E4 RID: 228
		MoveRight,
		// Token: 0x040000E5 RID: 229
		MoveUp,
		// Token: 0x040000E6 RID: 230
		MoveDown,
		// Token: 0x040000E7 RID: 231
		MoveLineStart,
		// Token: 0x040000E8 RID: 232
		MoveLineEnd,
		// Token: 0x040000E9 RID: 233
		MoveTextStart,
		// Token: 0x040000EA RID: 234
		MoveTextEnd,
		// Token: 0x040000EB RID: 235
		MovePageUp,
		// Token: 0x040000EC RID: 236
		MovePageDown,
		// Token: 0x040000ED RID: 237
		MoveGraphicalLineStart,
		// Token: 0x040000EE RID: 238
		MoveGraphicalLineEnd,
		// Token: 0x040000EF RID: 239
		MoveWordLeft,
		// Token: 0x040000F0 RID: 240
		MoveWordRight,
		// Token: 0x040000F1 RID: 241
		MoveParagraphForward,
		// Token: 0x040000F2 RID: 242
		MoveParagraphBackward,
		// Token: 0x040000F3 RID: 243
		MoveToStartOfNextWord,
		// Token: 0x040000F4 RID: 244
		MoveToEndOfPreviousWord,
		// Token: 0x040000F5 RID: 245
		Delete,
		// Token: 0x040000F6 RID: 246
		Backspace,
		// Token: 0x040000F7 RID: 247
		DeleteWordBack,
		// Token: 0x040000F8 RID: 248
		DeleteWordForward,
		// Token: 0x040000F9 RID: 249
		DeleteLineBack,
		// Token: 0x040000FA RID: 250
		Cut,
		// Token: 0x040000FB RID: 251
		Paste,
		// Token: 0x040000FC RID: 252
		ScrollStart,
		// Token: 0x040000FD RID: 253
		ScrollEnd,
		// Token: 0x040000FE RID: 254
		ScrollPageUp,
		// Token: 0x040000FF RID: 255
		ScrollPageDown
	}
}
