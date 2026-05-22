using System;
using System.Globalization;

namespace System.Net
{
	// Token: 0x0200044C RID: 1100
	internal class CredentialHostKey
	{
		// Token: 0x06001CF9 RID: 7417 RVA: 0x00074364 File Offset: 0x00072564
		internal CredentialHostKey(string host, int port, string authenticationType)
		{
			this.Host = host;
			this.Port = port;
			this.AuthenticationType = authenticationType;
		}

		// Token: 0x06001CFA RID: 7418 RVA: 0x00074381 File Offset: 0x00072581
		internal bool Match(string host, int port, string authenticationType)
		{
			return host != null && authenticationType != null && string.Compare(authenticationType, this.AuthenticationType, StringComparison.OrdinalIgnoreCase) == 0 && string.Compare(this.Host, host, StringComparison.OrdinalIgnoreCase) == 0 && port == this.Port;
		}

		// Token: 0x06001CFB RID: 7419 RVA: 0x000743BC File Offset: 0x000725BC
		public override int GetHashCode()
		{
			if (!this.m_ComputedHashCode)
			{
				this.m_HashCode = this.AuthenticationType.ToUpperInvariant().GetHashCode() + this.Host.ToUpperInvariant().GetHashCode() + this.Port.GetHashCode();
				this.m_ComputedHashCode = true;
			}
			return this.m_HashCode;
		}

		// Token: 0x06001CFC RID: 7420 RVA: 0x00074414 File Offset: 0x00072614
		public override bool Equals(object comparand)
		{
			CredentialHostKey credentialHostKey = comparand as CredentialHostKey;
			return comparand != null && (string.Compare(this.AuthenticationType, credentialHostKey.AuthenticationType, StringComparison.OrdinalIgnoreCase) == 0 && string.Compare(this.Host, credentialHostKey.Host, StringComparison.OrdinalIgnoreCase) == 0) && this.Port == credentialHostKey.Port;
		}

		// Token: 0x06001CFD RID: 7421 RVA: 0x00074468 File Offset: 0x00072668
		public override string ToString()
		{
			return string.Concat(new string[]
			{
				"[",
				this.Host.Length.ToString(NumberFormatInfo.InvariantInfo),
				"]:",
				this.Host,
				":",
				this.Port.ToString(NumberFormatInfo.InvariantInfo),
				":",
				ValidationHelper.ToString(this.AuthenticationType)
			});
		}

		// Token: 0x04001101 RID: 4353
		internal string Host;

		// Token: 0x04001102 RID: 4354
		internal string AuthenticationType;

		// Token: 0x04001103 RID: 4355
		internal int Port;

		// Token: 0x04001104 RID: 4356
		private int m_HashCode;

		// Token: 0x04001105 RID: 4357
		private bool m_ComputedHashCode;
	}
}
