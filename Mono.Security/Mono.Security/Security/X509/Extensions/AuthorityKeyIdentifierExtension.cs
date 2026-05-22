using System;
using System.Globalization;
using System.Text;

namespace Mono.Security.X509.Extensions
{
	// Token: 0x0200003C RID: 60
	public class AuthorityKeyIdentifierExtension : X509Extension
	{
		// Token: 0x060001C1 RID: 449 RVA: 0x0000BB96 File Offset: 0x00009D96
		public AuthorityKeyIdentifierExtension(X509Extension extension)
			: base(extension)
		{
		}

		// Token: 0x060001C2 RID: 450 RVA: 0x0000BBA0 File Offset: 0x00009DA0
		protected override void Decode()
		{
			ASN1 asn = new ASN1(this.extnValue.Value);
			if (asn.Tag != 48)
			{
				throw new ArgumentException("Invalid AuthorityKeyIdentifier extension");
			}
			for (int i = 0; i < asn.Count; i++)
			{
				ASN1 asn2 = asn[i];
				if (asn2.Tag == 128)
				{
					this.aki = asn2.Value;
				}
			}
		}

		// Token: 0x060001C3 RID: 451 RVA: 0x0000BC08 File Offset: 0x00009E08
		protected override void Encode()
		{
			ASN1 asn = new ASN1(48);
			if (this.aki == null)
			{
				throw new InvalidOperationException("Invalid AuthorityKeyIdentifier extension");
			}
			asn.Add(new ASN1(128, this.aki));
			this.extnValue = new ASN1(4);
			this.extnValue.Add(asn);
		}

		// Token: 0x1700007A RID: 122
		// (get) Token: 0x060001C4 RID: 452 RVA: 0x0000BC60 File Offset: 0x00009E60
		public override string Name
		{
			get
			{
				return "Authority Key Identifier";
			}
		}

		// Token: 0x1700007B RID: 123
		// (get) Token: 0x060001C5 RID: 453 RVA: 0x0000BC67 File Offset: 0x00009E67
		public byte[] Identifier
		{
			get
			{
				if (this.aki == null)
				{
					return null;
				}
				return (byte[])this.aki.Clone();
			}
		}

		// Token: 0x060001C6 RID: 454 RVA: 0x0000BC84 File Offset: 0x00009E84
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			if (this.aki != null)
			{
				int i = 0;
				stringBuilder.Append("KeyID=");
				while (i < this.aki.Length)
				{
					stringBuilder.Append(this.aki[i].ToString("X2", CultureInfo.InvariantCulture));
					if (i % 2 == 1)
					{
						stringBuilder.Append(" ");
					}
					i++;
				}
			}
			return stringBuilder.ToString();
		}

		// Token: 0x040000CE RID: 206
		private byte[] aki;
	}
}
