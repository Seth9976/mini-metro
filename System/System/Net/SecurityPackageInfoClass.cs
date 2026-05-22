using System;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace System.Net
{
	// Token: 0x020003DE RID: 990
	internal class SecurityPackageInfoClass
	{
		// Token: 0x06001986 RID: 6534 RVA: 0x0006646C File Offset: 0x0006466C
		internal unsafe SecurityPackageInfoClass(SafeHandle safeHandle, int index)
		{
			if (safeHandle.IsInvalid)
			{
				if (NetEventSource.IsEnabled)
				{
					NetEventSource.Info(this, FormattableStringFactory.Create("Invalid handle: {0}", new object[] { safeHandle }), ".ctor");
				}
				return;
			}
			IntPtr intPtr = safeHandle.DangerousGetHandle() + sizeof(SecurityPackageInfo) * index;
			if (NetEventSource.IsEnabled)
			{
				NetEventSource.Info(this, FormattableStringFactory.Create("unmanagedAddress: {0}", new object[] { intPtr }), ".ctor");
			}
			SecurityPackageInfo* ptr = (SecurityPackageInfo*)(void*)intPtr;
			this.Capabilities = ptr->Capabilities;
			this.Version = ptr->Version;
			this.RPCID = ptr->RPCID;
			this.MaxToken = ptr->MaxToken;
			IntPtr intPtr2 = ptr->Name;
			if (intPtr2 != IntPtr.Zero)
			{
				this.Name = Marshal.PtrToStringUni(intPtr2);
				if (NetEventSource.IsEnabled)
				{
					NetEventSource.Info(this, FormattableStringFactory.Create("Name: {0}", new object[] { this.Name }), ".ctor");
				}
			}
			intPtr2 = ptr->Comment;
			if (intPtr2 != IntPtr.Zero)
			{
				this.Comment = Marshal.PtrToStringUni(intPtr2);
				if (NetEventSource.IsEnabled)
				{
					NetEventSource.Info(this, FormattableStringFactory.Create("Comment: {0}", new object[] { this.Comment }), ".ctor");
				}
			}
			if (NetEventSource.IsEnabled)
			{
				NetEventSource.Info(this, this.ToString(), ".ctor");
			}
		}

		// Token: 0x06001987 RID: 6535 RVA: 0x000665D4 File Offset: 0x000647D4
		public override string ToString()
		{
			return string.Concat(new string[]
			{
				"Capabilities:",
				string.Format(CultureInfo.InvariantCulture, "0x{0:x}", this.Capabilities),
				" Version:",
				this.Version.ToString(NumberFormatInfo.InvariantInfo),
				" RPCID:",
				this.RPCID.ToString(NumberFormatInfo.InvariantInfo),
				" MaxToken:",
				this.MaxToken.ToString(NumberFormatInfo.InvariantInfo),
				" Name:",
				(this.Name == null) ? "(null)" : this.Name,
				" Comment:",
				(this.Comment == null) ? "(null)" : this.Comment
			});
		}

		// Token: 0x04000E7B RID: 3707
		internal int Capabilities;

		// Token: 0x04000E7C RID: 3708
		internal short Version;

		// Token: 0x04000E7D RID: 3709
		internal short RPCID;

		// Token: 0x04000E7E RID: 3710
		internal int MaxToken;

		// Token: 0x04000E7F RID: 3711
		internal string Name;

		// Token: 0x04000E80 RID: 3712
		internal string Comment;
	}
}
