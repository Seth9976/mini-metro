using System;
using System.Xml.Serialization;

namespace System.Xml.Schema
{
	/// <summary>Abstract class for that is the base class for all particle types (e.g. <see cref="T:System.Xml.Schema.XmlSchemaAny" />).</summary>
	// Token: 0x02000298 RID: 664
	public abstract class XmlSchemaParticle : XmlSchemaAnnotated
	{
		/// <summary>Gets or sets the number as a string value. The minimum number of times the particle can occur.</summary>
		/// <returns>The number as a string value. String.Empty indicates that MinOccurs is equal to the default value. The default is a null reference.</returns>
		// Token: 0x170007E0 RID: 2016
		// (get) Token: 0x06001E54 RID: 7764 RVA: 0x000A72E6 File Offset: 0x000A54E6
		// (set) Token: 0x06001E55 RID: 7765 RVA: 0x000A7300 File Offset: 0x000A5500
		[XmlAttribute("minOccurs")]
		public string MinOccursString
		{
			get
			{
				if ((this.flags & XmlSchemaParticle.Occurs.Min) != XmlSchemaParticle.Occurs.None)
				{
					return XmlConvert.ToString(this.minOccurs);
				}
				return null;
			}
			set
			{
				if (value == null)
				{
					this.minOccurs = 1m;
					this.flags &= ~XmlSchemaParticle.Occurs.Min;
					return;
				}
				this.minOccurs = XmlConvert.ToInteger(value);
				if (this.minOccurs < 0m)
				{
					throw new XmlSchemaException("The value for the 'minOccurs' attribute must be xsd:nonNegativeInteger.", string.Empty);
				}
				this.flags |= XmlSchemaParticle.Occurs.Min;
			}
		}

		/// <summary>Gets or sets the number as a string value. Maximum number of times the particle can occur.</summary>
		/// <returns>The number as a string value. String.Empty indicates that MaxOccurs is equal to the default value. The default is a null reference.</returns>
		// Token: 0x170007E1 RID: 2017
		// (get) Token: 0x06001E56 RID: 7766 RVA: 0x000A7367 File Offset: 0x000A5567
		// (set) Token: 0x06001E57 RID: 7767 RVA: 0x000A73A0 File Offset: 0x000A55A0
		[XmlAttribute("maxOccurs")]
		public string MaxOccursString
		{
			get
			{
				if ((this.flags & XmlSchemaParticle.Occurs.Max) == XmlSchemaParticle.Occurs.None)
				{
					return null;
				}
				if (!(this.maxOccurs == 79228162514264337593543950335m))
				{
					return XmlConvert.ToString(this.maxOccurs);
				}
				return "unbounded";
			}
			set
			{
				if (value == null)
				{
					this.maxOccurs = 1m;
					this.flags &= ~XmlSchemaParticle.Occurs.Max;
					return;
				}
				if (value == "unbounded")
				{
					this.maxOccurs = decimal.MaxValue;
				}
				else
				{
					this.maxOccurs = XmlConvert.ToInteger(value);
					if (this.maxOccurs < 0m)
					{
						throw new XmlSchemaException("The value for the 'maxOccurs' attribute must be xsd:nonNegativeInteger or 'unbounded'.", string.Empty);
					}
					if (this.maxOccurs == 0m && (this.flags & XmlSchemaParticle.Occurs.Min) == XmlSchemaParticle.Occurs.None)
					{
						this.minOccurs = 0m;
					}
				}
				this.flags |= XmlSchemaParticle.Occurs.Max;
			}
		}

		/// <summary>Gets or sets the minimum number of times the particle can occur.</summary>
		/// <returns>The minimum number of times the particle can occur. The default is 1.</returns>
		// Token: 0x170007E2 RID: 2018
		// (get) Token: 0x06001E58 RID: 7768 RVA: 0x000A744E File Offset: 0x000A564E
		// (set) Token: 0x06001E59 RID: 7769 RVA: 0x000A7458 File Offset: 0x000A5658
		[XmlIgnore]
		public decimal MinOccurs
		{
			get
			{
				return this.minOccurs;
			}
			set
			{
				if (value < 0m || value != decimal.Truncate(value))
				{
					throw new XmlSchemaException("The value for the 'minOccurs' attribute must be xsd:nonNegativeInteger.", string.Empty);
				}
				this.minOccurs = value;
				this.flags |= XmlSchemaParticle.Occurs.Min;
			}
		}

		/// <summary>Gets or sets the maximum number of times the particle can occur.</summary>
		/// <returns>The maximum number of times the particle can occur. The default is 1.</returns>
		// Token: 0x170007E3 RID: 2019
		// (get) Token: 0x06001E5A RID: 7770 RVA: 0x000A74A5 File Offset: 0x000A56A5
		// (set) Token: 0x06001E5B RID: 7771 RVA: 0x000A74B0 File Offset: 0x000A56B0
		[XmlIgnore]
		public decimal MaxOccurs
		{
			get
			{
				return this.maxOccurs;
			}
			set
			{
				if (value < 0m || value != decimal.Truncate(value))
				{
					throw new XmlSchemaException("The value for the 'maxOccurs' attribute must be xsd:nonNegativeInteger or 'unbounded'.", string.Empty);
				}
				this.maxOccurs = value;
				if (this.maxOccurs == 0m && (this.flags & XmlSchemaParticle.Occurs.Min) == XmlSchemaParticle.Occurs.None)
				{
					this.minOccurs = 0m;
				}
				this.flags |= XmlSchemaParticle.Occurs.Max;
			}
		}

		// Token: 0x170007E4 RID: 2020
		// (get) Token: 0x06001E5C RID: 7772 RVA: 0x000A7525 File Offset: 0x000A5725
		internal virtual bool IsEmpty
		{
			get
			{
				return this.maxOccurs == 0m;
			}
		}

		// Token: 0x170007E5 RID: 2021
		// (get) Token: 0x06001E5D RID: 7773 RVA: 0x000A7537 File Offset: 0x000A5737
		internal bool IsMultipleOccurrence
		{
			get
			{
				return this.maxOccurs > 1m;
			}
		}

		// Token: 0x170007E6 RID: 2022
		// (get) Token: 0x06001E5E RID: 7774 RVA: 0x0000A142 File Offset: 0x00008342
		internal virtual string NameString
		{
			get
			{
				return string.Empty;
			}
		}

		// Token: 0x06001E5F RID: 7775 RVA: 0x000A754C File Offset: 0x000A574C
		internal XmlQualifiedName GetQualifiedName()
		{
			XmlSchemaElement xmlSchemaElement = this as XmlSchemaElement;
			if (xmlSchemaElement != null)
			{
				return xmlSchemaElement.QualifiedName;
			}
			XmlSchemaAny xmlSchemaAny = this as XmlSchemaAny;
			if (xmlSchemaAny != null)
			{
				string text = xmlSchemaAny.Namespace;
				if (text != null)
				{
					text = text.Trim();
				}
				else
				{
					text = string.Empty;
				}
				return new XmlQualifiedName("*", (text.Length == 0) ? "##any" : text);
			}
			return XmlQualifiedName.Empty;
		}

		// Token: 0x04000D3F RID: 3391
		private decimal minOccurs = 1m;

		// Token: 0x04000D40 RID: 3392
		private decimal maxOccurs = 1m;

		// Token: 0x04000D41 RID: 3393
		private XmlSchemaParticle.Occurs flags;

		// Token: 0x04000D42 RID: 3394
		internal static readonly XmlSchemaParticle Empty = new XmlSchemaParticle.EmptyParticle();

		// Token: 0x02000299 RID: 665
		[Flags]
		private enum Occurs
		{
			// Token: 0x04000D44 RID: 3396
			None = 0,
			// Token: 0x04000D45 RID: 3397
			Min = 1,
			// Token: 0x04000D46 RID: 3398
			Max = 2
		}

		// Token: 0x0200029A RID: 666
		private class EmptyParticle : XmlSchemaParticle
		{
			// Token: 0x170007E7 RID: 2023
			// (get) Token: 0x06001E62 RID: 7778 RVA: 0x000075BF File Offset: 0x000057BF
			internal override bool IsEmpty
			{
				get
				{
					return true;
				}
			}
		}
	}
}
