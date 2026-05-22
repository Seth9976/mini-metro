using System;

namespace System.Net
{
	/// <summary>Specifies the security protocols that are supported by the Schannel security package.</summary>
	// Token: 0x0200041A RID: 1050
	[Flags]
	public enum SecurityProtocolType
	{
		// Token: 0x0400103E RID: 4158
		SystemDefault = 0,
		/// <summary>Specifies the Secure Socket Layer (SSL) 3.0 security protocol.</summary>
		// Token: 0x0400103F RID: 4159
		Ssl3 = 48,
		/// <summary>Specifies the Transport Layer Security (TLS) 1.0 security protocol.</summary>
		// Token: 0x04001040 RID: 4160
		Tls = 192,
		/// <summary>Specifies the Transport Layer Security (TLS) 1.1 security protocol.</summary>
		// Token: 0x04001041 RID: 4161
		Tls11 = 768,
		/// <summary>Specifies the Transport Layer Security (TLS) 1.2 security protocol.</summary>
		// Token: 0x04001042 RID: 4162
		Tls12 = 3072,
		// Token: 0x04001043 RID: 4163
		Tls13 = 12288
	}
}
