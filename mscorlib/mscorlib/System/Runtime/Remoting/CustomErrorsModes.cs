using System;
using System.Runtime.InteropServices;

namespace System.Runtime.Remoting
{
	/// <summary>Specifies how custom errors are handled.</summary>
	// Token: 0x0200041A RID: 1050
	[ComVisible(true)]
	public enum CustomErrorsModes
	{
		/// <summary>All callers receive filtered exception information.</summary>
		// Token: 0x040011D3 RID: 4563
		On,
		/// <summary>All callers receive complete exception information.</summary>
		// Token: 0x040011D4 RID: 4564
		Off,
		/// <summary>Local callers receive complete exception information; remote callers receive filtered exception information.</summary>
		// Token: 0x040011D5 RID: 4565
		RemoteOnly
	}
}
