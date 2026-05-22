using System;
using System.Globalization;
using System.Text;

namespace Mono.Security.X509.Extensions
{
	// Token: 0x02000040 RID: 64
	public class SubjectKeyIdentifierExtension : X509Extension
	{
		// Token: 0x060001D3 RID: 467 RVA: 0x0000BB96 File Offset: 0x00009D96
		public SubjectKeyIdentifierExtension(X509Extension extension)
			: base(extension)
		{
		}

		// Token: 0x060001D4 RID: 468 RVA: 0x0000C1D4 File Offset: 0x0000A3D4
		protected override void Decode()
		{
			ASN1 asn = new ASN1(this.extnValue.Value);
			if (asn.Tag != 4)
			{
				throw new ArgumentException("Invalid SubjectKeyIdentifier extension");
			}
			this.ski = asn.Value;
		}

		// Token: 0x060001D5 RID: 469 RVA: 0x0000C214 File Offset: 0x0000A414
		protected override void Encode()
		{
			if (this.ski == null)
			{
				throw new InvalidOperationException("Invalid SubjectKeyIdentifier extension");
			}
			ASN1 asn = new ASN1(4, this.ski);
			this.extnValue = new ASN1(4);
			this.extnValue.Add(asn);
		}

		// Token: 0x1700007F RID: 127
		// (get) Token: 0x060001D6 RID: 470 RVA: 0x0000C25A File Offset: 0x0000A45A
		public override string Name
		{
			get
			{
				return "Subject Key Identifier";
			}
		}

		// Token: 0x17000080 RID: 128
		// (get) Token: 0x060001D7 RID: 471 RVA: 0x0000C261 File Offset: 0x0000A461
		public byte[] Identifier
		{
			get
			{
				if (this.ski == null)
				{
					return null;
				}
				return (byte[])this.ski.Clone();
			}
		}

		// Token: 0x060001D8 RID: 472 RVA: 0x0000C280 File Offset: 0x0000A480
		public override string ToString()
		{
			if (this.ski == null)
			{
				return null;
			}
			StringBuilder stringBuilder = new StringBuilder();
			for (int i = 0; i < this.ski.Length; i++)
			{
				stringBuilder.Append(this.ski[i].ToString("X2", CultureInfo.InvariantCulture));
				if (i % 2 == 1)
				{
					stringBuilder.Append(" ");
				}
			}
			return stringBuilder.ToString();
		}

		// Token: 0x040000DD RID: 221
		private byte[] ski;
	}
}
