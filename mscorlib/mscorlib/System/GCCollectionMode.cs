using System;

namespace System
{
	/// <summary>Specifies the behavior for a forced garbage collection.</summary>
	/// <filterpriority>2</filterpriority>
	// Token: 0x02000193 RID: 403
	[Serializable]
	public enum GCCollectionMode
	{
		/// <summary>The default setting for this enumeration, which is currently <see cref="F:System.GCCollectionMode.Forced" />. </summary>
		// Token: 0x04000627 RID: 1575
		Default,
		/// <summary>Forces the garbage collection to occur immediately.</summary>
		// Token: 0x04000628 RID: 1576
		Forced,
		/// <summary>Allows the garbage collector to determine whether the current time is optimal to reclaim objects. </summary>
		// Token: 0x04000629 RID: 1577
		Optimized
	}
}
