using System;
using System.Runtime.InteropServices;

namespace System
{
	/// <summary>Used by <see cref="M:System.AppDomain.DoCallBack(System.CrossAppDomainDelegate)" /> for cross-application domain calls.</summary>
	/// <filterpriority>2</filterpriority>
	// Token: 0x020001B7 RID: 439
	// (Invoke) Token: 0x06001134 RID: 4404
	[ComVisible(true)]
	public delegate void CrossAppDomainDelegate();
}
