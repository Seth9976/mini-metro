using System;

namespace UnityEngine.TextCore.Text
{
	// Token: 0x0200002D RID: 45
	internal struct CharacterSubstitution
	{
		// Token: 0x0600011F RID: 287 RVA: 0x0001C651 File Offset: 0x0001A851
		public CharacterSubstitution(int index, uint unicode)
		{
			this.index = index;
			this.unicode = unicode;
		}

		// Token: 0x0400020B RID: 523
		public int index;

		// Token: 0x0400020C RID: 524
		public uint unicode;
	}
}
