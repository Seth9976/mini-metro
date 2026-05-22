using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace System.Net
{
	// Token: 0x020003D3 RID: 979
	internal class NegotiationInfoClass
	{
		// Token: 0x06001928 RID: 6440 RVA: 0x00064EE0 File Offset: 0x000630E0
		internal unsafe NegotiationInfoClass(SafeHandle safeHandle, int negotiationState)
		{
			if (safeHandle.IsInvalid)
			{
				if (NetEventSource.IsEnabled)
				{
					NetEventSource.Info(this, FormattableStringFactory.Create("Invalid handle:{0}", new object[] { safeHandle }), ".ctor");
				}
				return;
			}
			IntPtr intPtr = safeHandle.DangerousGetHandle();
			if (NetEventSource.IsEnabled)
			{
				NetEventSource.Info(this, FormattableStringFactory.Create("packageInfo:{0} negotiationState:{1:x}", new object[] { intPtr, negotiationState }), ".ctor");
			}
			if (negotiationState == 0 || negotiationState == 1)
			{
				string text = null;
				IntPtr name = ((SecurityPackageInfo*)(void*)intPtr)->Name;
				if (name != IntPtr.Zero)
				{
					text = Marshal.PtrToStringUni(name);
				}
				if (NetEventSource.IsEnabled)
				{
					NetEventSource.Info(this, FormattableStringFactory.Create("packageInfo:{0} negotiationState:{1:x} name:{2}", new object[] { intPtr, negotiationState, text }), ".ctor");
				}
				if (string.Compare(text, "Kerberos", StringComparison.OrdinalIgnoreCase) == 0)
				{
					this.AuthenticationPackage = "Kerberos";
					return;
				}
				if (string.Compare(text, "NTLM", StringComparison.OrdinalIgnoreCase) == 0)
				{
					this.AuthenticationPackage = "NTLM";
					return;
				}
				this.AuthenticationPackage = text;
			}
		}

		// Token: 0x04000E5A RID: 3674
		internal string AuthenticationPackage;

		// Token: 0x04000E5B RID: 3675
		internal const string NTLM = "NTLM";

		// Token: 0x04000E5C RID: 3676
		internal const string Kerberos = "Kerberos";

		// Token: 0x04000E5D RID: 3677
		internal const string Negotiate = "Negotiate";

		// Token: 0x04000E5E RID: 3678
		internal const string Basic = "Basic";
	}
}
