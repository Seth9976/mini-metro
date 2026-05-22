using System;
using System.Runtime.InteropServices;
using System.Threading;

namespace System.Security.AccessControl
{
	/// <summary>Represents the Windows access control security for a named mutex. This class cannot be inherited. </summary>
	// Token: 0x02000403 RID: 1027
	public sealed class MutexSecurity : NativeObjectSecurity
	{
		// Token: 0x060022D8 RID: 8920 RVA: 0x0008DD46 File Offset: 0x0008BF46
		internal MutexSecurity(SafeHandle handle, AccessControlSections includeSections)
			: base(false, ResourceType.KernelObject, handle, includeSections, new NativeObjectSecurity.ExceptionFromErrorCode(MutexSecurity.MutexExceptionFromErrorCode), null)
		{
		}

		// Token: 0x060022D9 RID: 8921 RVA: 0x0008DD5F File Offset: 0x0008BF5F
		private static Exception MutexExceptionFromErrorCode(int errorCode, string name, SafeHandle handle, object context)
		{
			if (errorCode == 2)
			{
				return new WaitHandleCannotBeOpenedException();
			}
			return NativeObjectSecurity.DefaultExceptionFromErrorCode(errorCode, name, handle, context);
		}
	}
}
