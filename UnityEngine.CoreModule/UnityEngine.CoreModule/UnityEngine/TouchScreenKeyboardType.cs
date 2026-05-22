using System;

namespace UnityEngine
{
	// Token: 0x0200014F RID: 335
	public enum TouchScreenKeyboardType
	{
		// Token: 0x04000514 RID: 1300
		Default,
		// Token: 0x04000515 RID: 1301
		ASCIICapable,
		// Token: 0x04000516 RID: 1302
		NumbersAndPunctuation,
		// Token: 0x04000517 RID: 1303
		URL,
		// Token: 0x04000518 RID: 1304
		NumberPad,
		// Token: 0x04000519 RID: 1305
		PhonePad,
		// Token: 0x0400051A RID: 1306
		NamePhonePad,
		// Token: 0x0400051B RID: 1307
		EmailAddress,
		// Token: 0x0400051C RID: 1308
		[Obsolete("Wii U is no longer supported as of Unity 2018.1.")]
		NintendoNetworkAccount,
		// Token: 0x0400051D RID: 1309
		Social,
		// Token: 0x0400051E RID: 1310
		Search,
		// Token: 0x0400051F RID: 1311
		DecimalPad,
		// Token: 0x04000520 RID: 1312
		OneTimeCode
	}
}
