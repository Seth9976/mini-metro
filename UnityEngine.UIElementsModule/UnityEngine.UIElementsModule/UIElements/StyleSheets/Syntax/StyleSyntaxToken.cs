using System;

namespace UnityEngine.UIElements.StyleSheets.Syntax
{
	// Token: 0x02000420 RID: 1056
	internal struct StyleSyntaxToken
	{
		// Token: 0x06001C02 RID: 7170 RVA: 0x00084B9D File Offset: 0x00082D9D
		public StyleSyntaxToken(StyleSyntaxTokenType t)
		{
			this.type = t;
			this.text = null;
			this.number = 0;
		}

		// Token: 0x06001C03 RID: 7171 RVA: 0x00084BB5 File Offset: 0x00082DB5
		public StyleSyntaxToken(StyleSyntaxTokenType type, string text)
		{
			this.type = type;
			this.text = text;
			this.number = 0;
		}

		// Token: 0x06001C04 RID: 7172 RVA: 0x00084BCD File Offset: 0x00082DCD
		public StyleSyntaxToken(StyleSyntaxTokenType type, int number)
		{
			this.type = type;
			this.text = null;
			this.number = number;
		}

		// Token: 0x0400100D RID: 4109
		public StyleSyntaxTokenType type;

		// Token: 0x0400100E RID: 4110
		public string text;

		// Token: 0x0400100F RID: 4111
		public int number;
	}
}
