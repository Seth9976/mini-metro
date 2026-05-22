using System;

namespace System
{
	/// <summary>Specifies whether a <see cref="T:System.DateTime" /> object represents a local time, a Coordinated Universal Time (UTC), or is not specified as either local time or UTC.</summary>
	/// <filterpriority>2</filterpriority>
	// Token: 0x020000CE RID: 206
	public enum DateTimeKind
	{
		/// <summary>The time represented is not specified as either local time or Coordinated Universal Time (UTC).</summary>
		// Token: 0x04000317 RID: 791
		Unspecified,
		/// <summary>The time represented is UTC.</summary>
		// Token: 0x04000318 RID: 792
		Utc,
		/// <summary>The time represented is local time.</summary>
		// Token: 0x04000319 RID: 793
		Local
	}
}
