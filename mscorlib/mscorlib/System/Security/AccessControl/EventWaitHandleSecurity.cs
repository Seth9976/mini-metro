using System;
using System.Runtime.InteropServices;

namespace System.Security.AccessControl
{
	/// <summary>Represents the Windows access control security applied to a named system wait handle. This class cannot be inherited.</summary>
	// Token: 0x020003FC RID: 1020
	public sealed class EventWaitHandleSecurity : NativeObjectSecurity
	{
		// Token: 0x060022AA RID: 8874 RVA: 0x0008D98A File Offset: 0x0008BB8A
		internal EventWaitHandleSecurity(SafeHandle handle, AccessControlSections includeSections)
			: base(false, ResourceType.KernelObject, handle, includeSections)
		{
		}

		// Token: 0x060022AB RID: 8875 RVA: 0x0008D996 File Offset: 0x0008BB96
		internal void Persist(SafeHandle handle)
		{
			base.PersistModifications(handle);
		}
	}
}
