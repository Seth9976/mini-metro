using System;
using System.Runtime.InteropServices;

namespace System
{
	/// <summary>Represents the callback method to invoke when the application domain is initialized.</summary>
	/// <param name="args">An array of strings to pass as arguments to the callback method.</param>
	/// <filterpriority>2</filterpriority>
	// Token: 0x020001AE RID: 430
	// (Invoke) Token: 0x060010B8 RID: 4280
	[ComVisible(true)]
	[Serializable]
	public delegate void AppDomainInitializer(string[] args);
}
