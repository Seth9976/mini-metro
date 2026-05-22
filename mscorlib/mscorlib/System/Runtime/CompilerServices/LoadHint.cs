using System;

namespace System.Runtime.CompilerServices
{
	/// <summary>Specifies the preferred default binding for a dependent assembly.</summary>
	// Token: 0x020005AA RID: 1450
	[Serializable]
	public enum LoadHint
	{
		/// <summary>No preference specified.</summary>
		// Token: 0x040016D5 RID: 5845
		Default,
		/// <summary>The dependency is always loaded.</summary>
		// Token: 0x040016D6 RID: 5846
		Always,
		/// <summary>The dependency is sometimes loaded.</summary>
		// Token: 0x040016D7 RID: 5847
		Sometimes
	}
}
