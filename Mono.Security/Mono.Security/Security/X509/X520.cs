using System;
using System.Text;

namespace Mono.Security.X509
{
	// Token: 0x02000029 RID: 41
	public class X520
	{
		// Token: 0x0200002A RID: 42
		public abstract class AttributeTypeAndValue
		{
			// Token: 0x060001A6 RID: 422 RVA: 0x0000B8C5 File Offset: 0x00009AC5
			protected AttributeTypeAndValue(string oid, int upperBound)
			{
				this.oid = oid;
				this.upperBound = upperBound;
				this.encoding = byte.MaxValue;
			}

			// Token: 0x060001A7 RID: 423 RVA: 0x0000B8E6 File Offset: 0x00009AE6
			protected AttributeTypeAndValue(string oid, int upperBound, byte encoding)
			{
				this.oid = oid;
				this.upperBound = upperBound;
				this.encoding = encoding;
			}

			// Token: 0x17000078 RID: 120
			// (get) Token: 0x060001A8 RID: 424 RVA: 0x0000B903 File Offset: 0x00009B03
			// (set) Token: 0x060001A9 RID: 425 RVA: 0x0000B90C File Offset: 0x00009B0C
			public string Value
			{
				get
				{
					return this.attrValue;
				}
				set
				{
					if (this.attrValue != null && this.attrValue.Length > this.upperBound)
					{
						throw new FormatException(string.Format(Locale.GetText("Value length bigger than upperbound ({0})."), this.upperBound));
					}
					this.attrValue = value;
				}
			}

			// Token: 0x17000079 RID: 121
			// (get) Token: 0x060001AA RID: 426 RVA: 0x0000B95B File Offset: 0x00009B5B
			public ASN1 ASN1
			{
				get
				{
					return this.GetASN1();
				}
			}

			// Token: 0x060001AB RID: 427 RVA: 0x0000B964 File Offset: 0x00009B64
			internal ASN1 GetASN1(byte encoding)
			{
				byte b = encoding;
				if (b == 255)
				{
					b = this.SelectBestEncoding();
				}
				ASN1 asn = new ASN1(48);
				asn.Add(ASN1Convert.FromOid(this.oid));
				if (b != 19)
				{
					if (b != 22)
					{
						if (b == 30)
						{
							asn.Add(new ASN1(30, Encoding.BigEndianUnicode.GetBytes(this.attrValue)));
						}
					}
					else
					{
						asn.Add(new ASN1(22, Encoding.ASCII.GetBytes(this.attrValue)));
					}
				}
				else
				{
					asn.Add(new ASN1(19, Encoding.ASCII.GetBytes(this.attrValue)));
				}
				return asn;
			}

			// Token: 0x060001AC RID: 428 RVA: 0x0000BA0C File Offset: 0x00009C0C
			internal ASN1 GetASN1()
			{
				return this.GetASN1(this.encoding);
			}

			// Token: 0x060001AD RID: 429 RVA: 0x0000BA1A File Offset: 0x00009C1A
			public byte[] GetBytes(byte encoding)
			{
				return this.GetASN1(encoding).GetBytes();
			}

			// Token: 0x060001AE RID: 430 RVA: 0x0000BA28 File Offset: 0x00009C28
			public byte[] GetBytes()
			{
				return this.GetASN1().GetBytes();
			}

			// Token: 0x060001AF RID: 431 RVA: 0x0000BA38 File Offset: 0x00009C38
			private byte SelectBestEncoding()
			{
				foreach (char c in this.attrValue)
				{
					if (c == '@' || c == '_')
					{
						return 30;
					}
					if (c > '\u007f')
					{
						return 30;
					}
				}
				return 19;
			}

			// Token: 0x040000CA RID: 202
			private string oid;

			// Token: 0x040000CB RID: 203
			private string attrValue;

			// Token: 0x040000CC RID: 204
			private int upperBound;

			// Token: 0x040000CD RID: 205
			private byte encoding;
		}

		// Token: 0x0200002B RID: 43
		public class Name : X520.AttributeTypeAndValue
		{
			// Token: 0x060001B0 RID: 432 RVA: 0x0000BA7C File Offset: 0x00009C7C
			public Name()
				: base("2.5.4.41", 32768)
			{
			}
		}

		// Token: 0x0200002C RID: 44
		public class CommonName : X520.AttributeTypeAndValue
		{
			// Token: 0x060001B1 RID: 433 RVA: 0x0000BA8E File Offset: 0x00009C8E
			public CommonName()
				: base("2.5.4.3", 64)
			{
			}
		}

		// Token: 0x0200002D RID: 45
		public class SerialNumber : X520.AttributeTypeAndValue
		{
			// Token: 0x060001B2 RID: 434 RVA: 0x0000BA9D File Offset: 0x00009C9D
			public SerialNumber()
				: base("2.5.4.5", 64, 19)
			{
			}
		}

		// Token: 0x0200002E RID: 46
		public class LocalityName : X520.AttributeTypeAndValue
		{
			// Token: 0x060001B3 RID: 435 RVA: 0x0000BAAE File Offset: 0x00009CAE
			public LocalityName()
				: base("2.5.4.7", 128)
			{
			}
		}

		// Token: 0x0200002F RID: 47
		public class StateOrProvinceName : X520.AttributeTypeAndValue
		{
			// Token: 0x060001B4 RID: 436 RVA: 0x0000BAC0 File Offset: 0x00009CC0
			public StateOrProvinceName()
				: base("2.5.4.8", 128)
			{
			}
		}

		// Token: 0x02000030 RID: 48
		public class OrganizationName : X520.AttributeTypeAndValue
		{
			// Token: 0x060001B5 RID: 437 RVA: 0x0000BAD2 File Offset: 0x00009CD2
			public OrganizationName()
				: base("2.5.4.10", 64)
			{
			}
		}

		// Token: 0x02000031 RID: 49
		public class OrganizationalUnitName : X520.AttributeTypeAndValue
		{
			// Token: 0x060001B6 RID: 438 RVA: 0x0000BAE1 File Offset: 0x00009CE1
			public OrganizationalUnitName()
				: base("2.5.4.11", 64)
			{
			}
		}

		// Token: 0x02000032 RID: 50
		public class EmailAddress : X520.AttributeTypeAndValue
		{
			// Token: 0x060001B7 RID: 439 RVA: 0x0000BAF0 File Offset: 0x00009CF0
			public EmailAddress()
				: base("1.2.840.113549.1.9.1", 128, 22)
			{
			}
		}

		// Token: 0x02000033 RID: 51
		public class DomainComponent : X520.AttributeTypeAndValue
		{
			// Token: 0x060001B8 RID: 440 RVA: 0x0000BB04 File Offset: 0x00009D04
			public DomainComponent()
				: base("0.9.2342.19200300.100.1.25", int.MaxValue, 22)
			{
			}
		}

		// Token: 0x02000034 RID: 52
		public class UserId : X520.AttributeTypeAndValue
		{
			// Token: 0x060001B9 RID: 441 RVA: 0x0000BB18 File Offset: 0x00009D18
			public UserId()
				: base("0.9.2342.19200300.100.1.1", 256)
			{
			}
		}

		// Token: 0x02000035 RID: 53
		public class Oid : X520.AttributeTypeAndValue
		{
			// Token: 0x060001BA RID: 442 RVA: 0x0000BB2A File Offset: 0x00009D2A
			public Oid(string oid)
				: base(oid, int.MaxValue)
			{
			}
		}

		// Token: 0x02000036 RID: 54
		public class Title : X520.AttributeTypeAndValue
		{
			// Token: 0x060001BB RID: 443 RVA: 0x0000BB38 File Offset: 0x00009D38
			public Title()
				: base("2.5.4.12", 64)
			{
			}
		}

		// Token: 0x02000037 RID: 55
		public class CountryName : X520.AttributeTypeAndValue
		{
			// Token: 0x060001BC RID: 444 RVA: 0x0000BB47 File Offset: 0x00009D47
			public CountryName()
				: base("2.5.4.6", 2, 19)
			{
			}
		}

		// Token: 0x02000038 RID: 56
		public class DnQualifier : X520.AttributeTypeAndValue
		{
			// Token: 0x060001BD RID: 445 RVA: 0x0000BB57 File Offset: 0x00009D57
			public DnQualifier()
				: base("2.5.4.46", 2, 19)
			{
			}
		}

		// Token: 0x02000039 RID: 57
		public class Surname : X520.AttributeTypeAndValue
		{
			// Token: 0x060001BE RID: 446 RVA: 0x0000BB67 File Offset: 0x00009D67
			public Surname()
				: base("2.5.4.4", 32768)
			{
			}
		}

		// Token: 0x0200003A RID: 58
		public class GivenName : X520.AttributeTypeAndValue
		{
			// Token: 0x060001BF RID: 447 RVA: 0x0000BB79 File Offset: 0x00009D79
			public GivenName()
				: base("2.5.4.42", 16)
			{
			}
		}

		// Token: 0x0200003B RID: 59
		public class Initial : X520.AttributeTypeAndValue
		{
			// Token: 0x060001C0 RID: 448 RVA: 0x0000BB88 File Offset: 0x00009D88
			public Initial()
				: base("2.5.4.43", 5)
			{
			}
		}
	}
}
