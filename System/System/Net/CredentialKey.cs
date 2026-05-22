using System;
using System.Globalization;

namespace System.Net
{
	// Token: 0x0200044D RID: 1101
	internal class CredentialKey
	{
		// Token: 0x06001CFE RID: 7422 RVA: 0x000744E5 File Offset: 0x000726E5
		internal CredentialKey(Uri uriPrefix, string authenticationType)
		{
			this.UriPrefix = uriPrefix;
			this.UriPrefixLength = this.UriPrefix.ToString().Length;
			this.AuthenticationType = authenticationType;
		}

		// Token: 0x06001CFF RID: 7423 RVA: 0x00074518 File Offset: 0x00072718
		internal bool Match(Uri uri, string authenticationType)
		{
			return !(uri == null) && authenticationType != null && string.Compare(authenticationType, this.AuthenticationType, StringComparison.OrdinalIgnoreCase) == 0 && this.IsPrefix(uri, this.UriPrefix);
		}

		// Token: 0x06001D00 RID: 7424 RVA: 0x00074548 File Offset: 0x00072748
		internal bool IsPrefix(Uri uri, Uri prefixUri)
		{
			if (prefixUri.Scheme != uri.Scheme || prefixUri.Host != uri.Host || prefixUri.Port != uri.Port)
			{
				return false;
			}
			int num = prefixUri.AbsolutePath.LastIndexOf('/');
			return num <= uri.AbsolutePath.LastIndexOf('/') && string.Compare(uri.AbsolutePath, 0, prefixUri.AbsolutePath, 0, num, StringComparison.OrdinalIgnoreCase) == 0;
		}

		// Token: 0x06001D01 RID: 7425 RVA: 0x000745C3 File Offset: 0x000727C3
		public override int GetHashCode()
		{
			if (!this.m_ComputedHashCode)
			{
				this.m_HashCode = this.AuthenticationType.ToUpperInvariant().GetHashCode() + this.UriPrefixLength + this.UriPrefix.GetHashCode();
				this.m_ComputedHashCode = true;
			}
			return this.m_HashCode;
		}

		// Token: 0x06001D02 RID: 7426 RVA: 0x00074604 File Offset: 0x00072804
		public override bool Equals(object comparand)
		{
			CredentialKey credentialKey = comparand as CredentialKey;
			return comparand != null && string.Compare(this.AuthenticationType, credentialKey.AuthenticationType, StringComparison.OrdinalIgnoreCase) == 0 && this.UriPrefix.Equals(credentialKey.UriPrefix);
		}

		// Token: 0x06001D03 RID: 7427 RVA: 0x00074644 File Offset: 0x00072844
		public override string ToString()
		{
			return string.Concat(new string[]
			{
				"[",
				this.UriPrefixLength.ToString(NumberFormatInfo.InvariantInfo),
				"]:",
				ValidationHelper.ToString(this.UriPrefix),
				":",
				ValidationHelper.ToString(this.AuthenticationType)
			});
		}

		// Token: 0x04001106 RID: 4358
		internal Uri UriPrefix;

		// Token: 0x04001107 RID: 4359
		internal int UriPrefixLength = -1;

		// Token: 0x04001108 RID: 4360
		internal string AuthenticationType;

		// Token: 0x04001109 RID: 4361
		private int m_HashCode;

		// Token: 0x0400110A RID: 4362
		private bool m_ComputedHashCode;
	}
}
