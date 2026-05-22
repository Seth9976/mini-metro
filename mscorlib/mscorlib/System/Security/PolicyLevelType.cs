using System;

namespace System.Security
{
	/// <summary>Specifies the type of a managed code policy level.</summary>
	// Token: 0x02000302 RID: 770
	public enum PolicyLevelType
	{
		/// <summary>Security policy for all managed code in an application.</summary>
		// Token: 0x04000D59 RID: 3417
		AppDomain = 3,
		/// <summary>Security policy for all managed code in an enterprise.</summary>
		// Token: 0x04000D5A RID: 3418
		Enterprise = 2,
		/// <summary>Security policy for all managed code that is run on the computer.</summary>
		// Token: 0x04000D5B RID: 3419
		Machine = 1,
		/// <summary>Security policy for all managed code that is run by the user.</summary>
		// Token: 0x04000D5C RID: 3420
		User = 0
	}
}
