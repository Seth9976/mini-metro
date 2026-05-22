using System;

namespace System
{
	// Token: 0x020000E8 RID: 232
	internal ref struct DTSubString
	{
		// Token: 0x170000A0 RID: 160
		internal unsafe char this[int relativeIndex]
		{
			get
			{
				return (char)(*this.s[this.index + relativeIndex]);
			}
		}

		// Token: 0x0400038B RID: 907
		internal ReadOnlySpan<char> s;

		// Token: 0x0400038C RID: 908
		internal int index;

		// Token: 0x0400038D RID: 909
		internal int length;

		// Token: 0x0400038E RID: 910
		internal DTSubStringType type;

		// Token: 0x0400038F RID: 911
		internal int value;
	}
}
