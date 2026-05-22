using System;

namespace System
{
	/// <summary>Represents the SHIFT, ALT, and CTRL modifier keys on a keyboard.</summary>
	/// <filterpriority>2</filterpriority>
	// Token: 0x02000165 RID: 357
	[Flags]
	public enum ConsoleModifiers
	{
		/// <summary>The left or right ALT modifier key.</summary>
		// Token: 0x040005A5 RID: 1445
		Alt = 1,
		/// <summary>The left or right SHIFT modifier key.</summary>
		// Token: 0x040005A6 RID: 1446
		Shift = 2,
		/// <summary>The left or right CTRL modifier key.</summary>
		// Token: 0x040005A7 RID: 1447
		Control = 4
	}
}
