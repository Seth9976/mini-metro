using System;
using System.Runtime.CompilerServices;

namespace Mono.Security.Interface
{
	// Token: 0x02000051 RID: 81
	public class MonoTlsConnectionInfo
	{
		// Token: 0x17000095 RID: 149
		// (get) Token: 0x0600021A RID: 538 RVA: 0x0000D945 File Offset: 0x0000BB45
		// (set) Token: 0x0600021B RID: 539 RVA: 0x0000D94D File Offset: 0x0000BB4D
		[CLSCompliant(false)]
		public CipherSuiteCode CipherSuiteCode { get; set; }

		// Token: 0x17000096 RID: 150
		// (get) Token: 0x0600021C RID: 540 RVA: 0x0000D956 File Offset: 0x0000BB56
		// (set) Token: 0x0600021D RID: 541 RVA: 0x0000D95E File Offset: 0x0000BB5E
		public TlsProtocols ProtocolVersion { get; set; }

		// Token: 0x17000097 RID: 151
		// (set) Token: 0x0600021E RID: 542 RVA: 0x0000D967 File Offset: 0x0000BB67
		public string PeerDomainName
		{
			[CompilerGenerated]
			set
			{
				this.<PeerDomainName>k__BackingField = value;
			}
		}

		// Token: 0x0600021F RID: 543 RVA: 0x0000D970 File Offset: 0x0000BB70
		public override string ToString()
		{
			return string.Format("[MonoTlsConnectionInfo: {0}:{1}]", this.ProtocolVersion, this.CipherSuiteCode);
		}
	}
}
