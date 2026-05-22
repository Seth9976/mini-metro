using System;
using System.Globalization;
using System.Text;

namespace Mono.Security.X509.Extensions
{
	// Token: 0x0200003F RID: 63
	public class KeyUsageExtension : X509Extension
	{
		// Token: 0x060001CD RID: 461 RVA: 0x0000BB96 File Offset: 0x00009D96
		public KeyUsageExtension(X509Extension extension)
			: base(extension)
		{
		}

		// Token: 0x060001CE RID: 462 RVA: 0x0000BEA4 File Offset: 0x0000A0A4
		protected override void Decode()
		{
			ASN1 asn = new ASN1(this.extnValue.Value);
			if (asn.Tag != 3)
			{
				throw new ArgumentException("Invalid KeyUsage extension");
			}
			int i = 1;
			while (i < asn.Value.Length)
			{
				this.kubits = (this.kubits << 8) + (int)asn.Value[i++];
			}
		}

		// Token: 0x060001CF RID: 463 RVA: 0x0000BF00 File Offset: 0x0000A100
		protected override void Encode()
		{
			this.extnValue = new ASN1(4);
			ushort num = (ushort)this.kubits;
			if (num <= 0)
			{
				ASN1 extnValue = this.extnValue;
				byte b = 3;
				byte[] array = new byte[2];
				array[0] = 7;
				extnValue.Add(new ASN1(b, array));
				return;
			}
			byte b2 = 15;
			while (b2 > 0 && (num & 32768) != 32768)
			{
				num = (ushort)(num << 1);
				b2 -= 1;
			}
			if (this.kubits > 255)
			{
				b2 -= 8;
				this.extnValue.Add(new ASN1(3, new byte[]
				{
					b2,
					(byte)this.kubits,
					(byte)(this.kubits >> 8)
				}));
				return;
			}
			this.extnValue.Add(new ASN1(3, new byte[]
			{
				b2,
				(byte)this.kubits
			}));
		}

		// Token: 0x1700007E RID: 126
		// (get) Token: 0x060001D0 RID: 464 RVA: 0x0000BFD4 File Offset: 0x0000A1D4
		public override string Name
		{
			get
			{
				return "Key Usage";
			}
		}

		// Token: 0x060001D1 RID: 465 RVA: 0x0000BFDC File Offset: 0x0000A1DC
		public bool Support(KeyUsages usage)
		{
			int num = Convert.ToInt32(usage, CultureInfo.InvariantCulture);
			return (num & this.kubits) == num;
		}

		// Token: 0x060001D2 RID: 466 RVA: 0x0000C008 File Offset: 0x0000A208
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			if (this.Support(KeyUsages.digitalSignature))
			{
				stringBuilder.Append("Digital Signature");
			}
			if (this.Support(KeyUsages.nonRepudiation))
			{
				if (stringBuilder.Length > 0)
				{
					stringBuilder.Append(" , ");
				}
				stringBuilder.Append("Non-Repudiation");
			}
			if (this.Support(KeyUsages.keyEncipherment))
			{
				if (stringBuilder.Length > 0)
				{
					stringBuilder.Append(" , ");
				}
				stringBuilder.Append("Key Encipherment");
			}
			if (this.Support(KeyUsages.dataEncipherment))
			{
				if (stringBuilder.Length > 0)
				{
					stringBuilder.Append(" , ");
				}
				stringBuilder.Append("Data Encipherment");
			}
			if (this.Support(KeyUsages.keyAgreement))
			{
				if (stringBuilder.Length > 0)
				{
					stringBuilder.Append(" , ");
				}
				stringBuilder.Append("Key Agreement");
			}
			if (this.Support(KeyUsages.keyCertSign))
			{
				if (stringBuilder.Length > 0)
				{
					stringBuilder.Append(" , ");
				}
				stringBuilder.Append("Certificate Signing");
			}
			if (this.Support(KeyUsages.cRLSign))
			{
				if (stringBuilder.Length > 0)
				{
					stringBuilder.Append(" , ");
				}
				stringBuilder.Append("CRL Signing");
			}
			if (this.Support(KeyUsages.encipherOnly))
			{
				if (stringBuilder.Length > 0)
				{
					stringBuilder.Append(" , ");
				}
				stringBuilder.Append("Encipher Only ");
			}
			if (this.Support(KeyUsages.decipherOnly))
			{
				if (stringBuilder.Length > 0)
				{
					stringBuilder.Append(" , ");
				}
				stringBuilder.Append("Decipher Only");
			}
			stringBuilder.Append("(");
			stringBuilder.Append(this.kubits.ToString("X2", CultureInfo.InvariantCulture));
			stringBuilder.Append(")");
			stringBuilder.Append(Environment.NewLine);
			return stringBuilder.ToString();
		}

		// Token: 0x040000DC RID: 220
		private int kubits;
	}
}
