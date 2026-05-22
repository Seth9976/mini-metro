using System;

namespace Mono.Security.X509
{
	// Token: 0x02000015 RID: 21
	internal class SafeBag
	{
		// Token: 0x0600006E RID: 110 RVA: 0x00003F02 File Offset: 0x00002102
		public SafeBag(string bagOID, ASN1 asn1)
		{
			this._bagOID = bagOID;
			this._asn1 = asn1;
		}

		// Token: 0x17000018 RID: 24
		// (get) Token: 0x0600006F RID: 111 RVA: 0x00003F18 File Offset: 0x00002118
		public string BagOID
		{
			get
			{
				return this._bagOID;
			}
		}

		// Token: 0x17000019 RID: 25
		// (get) Token: 0x06000070 RID: 112 RVA: 0x00003F20 File Offset: 0x00002120
		public ASN1 ASN1
		{
			get
			{
				return this._asn1;
			}
		}

		// Token: 0x04000032 RID: 50
		private string _bagOID;

		// Token: 0x04000033 RID: 51
		private ASN1 _asn1;
	}
}
