using System;
using System.Globalization;
using System.Text;

namespace Mono.Security.X509.Extensions
{
	// Token: 0x0200003D RID: 61
	public class BasicConstraintsExtension : X509Extension
	{
		// Token: 0x060001C7 RID: 455 RVA: 0x0000BB96 File Offset: 0x00009D96
		public BasicConstraintsExtension(X509Extension extension)
			: base(extension)
		{
		}

		// Token: 0x060001C8 RID: 456 RVA: 0x0000BCF8 File Offset: 0x00009EF8
		protected override void Decode()
		{
			this.cA = false;
			this.pathLenConstraint = -1;
			ASN1 asn = new ASN1(this.extnValue.Value);
			if (asn.Tag != 48)
			{
				throw new ArgumentException("Invalid BasicConstraints extension");
			}
			int num = 0;
			ASN1 asn2 = asn[num++];
			if (asn2 != null && asn2.Tag == 1)
			{
				this.cA = asn2.Value[0] == byte.MaxValue;
				asn2 = asn[num++];
			}
			if (asn2 != null && asn2.Tag == 2)
			{
				this.pathLenConstraint = ASN1Convert.ToInt32(asn2);
			}
		}

		// Token: 0x060001C9 RID: 457 RVA: 0x0000BD8C File Offset: 0x00009F8C
		protected override void Encode()
		{
			ASN1 asn = new ASN1(48);
			if (this.cA)
			{
				asn.Add(new ASN1(1, new byte[] { byte.MaxValue }));
			}
			if (this.cA && this.pathLenConstraint >= 0)
			{
				asn.Add(ASN1Convert.FromInt32(this.pathLenConstraint));
			}
			this.extnValue = new ASN1(4);
			this.extnValue.Add(asn);
		}

		// Token: 0x1700007C RID: 124
		// (get) Token: 0x060001CA RID: 458 RVA: 0x0000BE00 File Offset: 0x0000A000
		public bool CertificateAuthority
		{
			get
			{
				return this.cA;
			}
		}

		// Token: 0x1700007D RID: 125
		// (get) Token: 0x060001CB RID: 459 RVA: 0x0000BE08 File Offset: 0x0000A008
		public override string Name
		{
			get
			{
				return "Basic Constraints";
			}
		}

		// Token: 0x060001CC RID: 460 RVA: 0x0000BE10 File Offset: 0x0000A010
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Subject Type=");
			stringBuilder.Append(this.cA ? "CA" : "End Entity");
			stringBuilder.Append(Environment.NewLine);
			stringBuilder.Append("Path Length Constraint=");
			if (this.pathLenConstraint == -1)
			{
				stringBuilder.Append("None");
			}
			else
			{
				stringBuilder.Append(this.pathLenConstraint.ToString(CultureInfo.InvariantCulture));
			}
			stringBuilder.Append(Environment.NewLine);
			return stringBuilder.ToString();
		}

		// Token: 0x040000CF RID: 207
		private bool cA;

		// Token: 0x040000D0 RID: 208
		private int pathLenConstraint;
	}
}
