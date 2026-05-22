using System;

namespace System.IO
{
	/// <summary>Specifies the position in a stream to use for seeking.</summary>
	/// <filterpriority>2</filterpriority>
	// Token: 0x02000788 RID: 1928
	public enum SeekOrigin
	{
		/// <summary>Specifies the beginning of a stream.</summary>
		// Token: 0x040020B9 RID: 8377
		Begin,
		/// <summary>Specifies the current position within a stream.</summary>
		// Token: 0x040020BA RID: 8378
		Current,
		/// <summary>Specifies the end of a stream.</summary>
		// Token: 0x040020BB RID: 8379
		End
	}
}
