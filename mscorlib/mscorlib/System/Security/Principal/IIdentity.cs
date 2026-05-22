using System;

namespace System.Security.Principal
{
	/// <summary>Defines the basic functionality of an identity object.</summary>
	// Token: 0x020003D8 RID: 984
	public interface IIdentity
	{
		/// <summary>Gets the name of the current user.</summary>
		/// <returns>The name of the user on whose behalf the code is running.</returns>
		// Token: 0x170003F3 RID: 1011
		// (get) Token: 0x060021D9 RID: 8665
		string Name { get; }

		/// <summary>Gets the type of authentication used.</summary>
		/// <returns>The type of authentication used to identify the user.</returns>
		// Token: 0x170003F4 RID: 1012
		// (get) Token: 0x060021DA RID: 8666
		string AuthenticationType { get; }
	}
}
