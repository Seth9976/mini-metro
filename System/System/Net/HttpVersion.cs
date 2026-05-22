using System;

namespace System.Net
{
	/// <summary>Defines the HTTP version numbers that are supported by the <see cref="T:System.Net.HttpWebRequest" /> and <see cref="T:System.Net.HttpWebResponse" /> classes.</summary>
	// Token: 0x020003FF RID: 1023
	public class HttpVersion
	{
		// Token: 0x04000F77 RID: 3959
		public static readonly Version Unknown = new Version(0, 0);

		/// <summary>Defines a <see cref="T:System.Version" /> instance for HTTP 1.0.</summary>
		// Token: 0x04000F78 RID: 3960
		public static readonly Version Version10 = new Version(1, 0);

		/// <summary>Defines a <see cref="T:System.Version" /> instance for HTTP 1.1.</summary>
		// Token: 0x04000F79 RID: 3961
		public static readonly Version Version11 = new Version(1, 1);

		// Token: 0x04000F7A RID: 3962
		public static readonly Version Version20 = new Version(2, 0);
	}
}
