using System;
using System.Runtime.InteropServices;

namespace System.Security.Principal
{
	/// <summary>Specifies the type of Windows account used.</summary>
	// Token: 0x020003E3 RID: 995
	[ComVisible(true)]
	[Serializable]
	public enum WindowsAccountType
	{
		/// <summary>A standard user account.</summary>
		// Token: 0x04001100 RID: 4352
		Normal,
		/// <summary>A Windows guest account.</summary>
		// Token: 0x04001101 RID: 4353
		Guest,
		/// <summary>A Windows system account.</summary>
		// Token: 0x04001102 RID: 4354
		System,
		/// <summary>An anonymous account.</summary>
		// Token: 0x04001103 RID: 4355
		Anonymous
	}
}
