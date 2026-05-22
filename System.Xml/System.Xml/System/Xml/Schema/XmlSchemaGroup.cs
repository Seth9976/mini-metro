using System;
using System.Xml.Serialization;

namespace System.Xml.Schema
{
	/// <summary>Represents the group element from XML Schema as specified by the World Wide Web Consortium (W3C). This class defines groups at the schema level that are referenced from the complex types. It groups a set of element declarations so that they can be incorporated as a group into complex type definitions.</summary>
	// Token: 0x02000283 RID: 643
	public class XmlSchemaGroup : XmlSchemaAnnotated
	{
		/// <summary>Gets or sets the name of the schema group.</summary>
		/// <returns>The name of the schema group.</returns>
		// Token: 0x170007A8 RID: 1960
		// (get) Token: 0x06001DBB RID: 7611 RVA: 0x000A6832 File Offset: 0x000A4A32
		// (set) Token: 0x06001DBC RID: 7612 RVA: 0x000A683A File Offset: 0x000A4A3A
		[XmlAttribute("name")]
		public string Name
		{
			get
			{
				return this.name;
			}
			set
			{
				this.name = value;
			}
		}

		/// <summary>Gets or sets one of the <see cref="T:System.Xml.Schema.XmlSchemaChoice" />, <see cref="T:System.Xml.Schema.XmlSchemaAll" />, or <see cref="T:System.Xml.Schema.XmlSchemaSequence" /> classes.</summary>
		/// <returns>One of the <see cref="T:System.Xml.Schema.XmlSchemaChoice" />, <see cref="T:System.Xml.Schema.XmlSchemaAll" />, or <see cref="T:System.Xml.Schema.XmlSchemaSequence" /> classes.</returns>
		// Token: 0x170007A9 RID: 1961
		// (get) Token: 0x06001DBD RID: 7613 RVA: 0x000A6843 File Offset: 0x000A4A43
		// (set) Token: 0x06001DBE RID: 7614 RVA: 0x000A684B File Offset: 0x000A4A4B
		[XmlElement("all", typeof(XmlSchemaAll))]
		[XmlElement("sequence", typeof(XmlSchemaSequence))]
		[XmlElement("choice", typeof(XmlSchemaChoice))]
		public XmlSchemaGroupBase Particle
		{
			get
			{
				return this.particle;
			}
			set
			{
				this.particle = value;
			}
		}

		/// <summary>Gets the qualified name of the schema group.</summary>
		/// <returns>An <see cref="T:System.Xml.XmlQualifiedName" /> object representing the qualified name of the schema group.</returns>
		// Token: 0x170007AA RID: 1962
		// (get) Token: 0x06001DBF RID: 7615 RVA: 0x000A6854 File Offset: 0x000A4A54
		[XmlIgnore]
		public XmlQualifiedName QualifiedName
		{
			get
			{
				return this.qname;
			}
		}

		// Token: 0x170007AB RID: 1963
		// (get) Token: 0x06001DC0 RID: 7616 RVA: 0x000A685C File Offset: 0x000A4A5C
		// (set) Token: 0x06001DC1 RID: 7617 RVA: 0x000A6864 File Offset: 0x000A4A64
		[XmlIgnore]
		internal XmlSchemaParticle CanonicalParticle
		{
			get
			{
				return this.canonicalParticle;
			}
			set
			{
				this.canonicalParticle = value;
			}
		}

		// Token: 0x170007AC RID: 1964
		// (get) Token: 0x06001DC2 RID: 7618 RVA: 0x000A686D File Offset: 0x000A4A6D
		// (set) Token: 0x06001DC3 RID: 7619 RVA: 0x000A6875 File Offset: 0x000A4A75
		[XmlIgnore]
		internal XmlSchemaGroup Redefined
		{
			get
			{
				return this.redefined;
			}
			set
			{
				this.redefined = value;
			}
		}

		// Token: 0x170007AD RID: 1965
		// (get) Token: 0x06001DC4 RID: 7620 RVA: 0x000A687E File Offset: 0x000A4A7E
		// (set) Token: 0x06001DC5 RID: 7621 RVA: 0x000A6886 File Offset: 0x000A4A86
		[XmlIgnore]
		internal int SelfReferenceCount
		{
			get
			{
				return this.selfReferenceCount;
			}
			set
			{
				this.selfReferenceCount = value;
			}
		}

		// Token: 0x170007AE RID: 1966
		// (get) Token: 0x06001DC6 RID: 7622 RVA: 0x000A688F File Offset: 0x000A4A8F
		// (set) Token: 0x06001DC7 RID: 7623 RVA: 0x000A6897 File Offset: 0x000A4A97
		[XmlIgnore]
		internal override string NameAttribute
		{
			get
			{
				return this.Name;
			}
			set
			{
				this.Name = value;
			}
		}

		// Token: 0x06001DC8 RID: 7624 RVA: 0x000A68A0 File Offset: 0x000A4AA0
		internal void SetQualifiedName(XmlQualifiedName value)
		{
			this.qname = value;
		}

		// Token: 0x06001DC9 RID: 7625 RVA: 0x000A68A9 File Offset: 0x000A4AA9
		internal override XmlSchemaObject Clone()
		{
			return this.Clone(null);
		}

		// Token: 0x06001DCA RID: 7626 RVA: 0x000A68B4 File Offset: 0x000A4AB4
		internal XmlSchemaObject Clone(XmlSchema parentSchema)
		{
			XmlSchemaGroup xmlSchemaGroup = (XmlSchemaGroup)base.MemberwiseClone();
			if (XmlSchemaComplexType.HasParticleRef(this.particle, parentSchema))
			{
				xmlSchemaGroup.particle = XmlSchemaComplexType.CloneParticle(this.particle, parentSchema) as XmlSchemaGroupBase;
			}
			xmlSchemaGroup.canonicalParticle = XmlSchemaParticle.Empty;
			return xmlSchemaGroup;
		}

		// Token: 0x04000D08 RID: 3336
		private string name;

		// Token: 0x04000D09 RID: 3337
		private XmlSchemaGroupBase particle;

		// Token: 0x04000D0A RID: 3338
		private XmlSchemaParticle canonicalParticle;

		// Token: 0x04000D0B RID: 3339
		private XmlQualifiedName qname = XmlQualifiedName.Empty;

		// Token: 0x04000D0C RID: 3340
		private XmlSchemaGroup redefined;

		// Token: 0x04000D0D RID: 3341
		private int selfReferenceCount;
	}
}
