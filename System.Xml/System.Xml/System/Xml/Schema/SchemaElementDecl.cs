using System;
using System.Collections;
using System.Collections.Generic;

namespace System.Xml.Schema
{
	// Token: 0x02000239 RID: 569
	internal sealed class SchemaElementDecl : SchemaDeclBase, IDtdAttributeListInfo
	{
		// Token: 0x06001ABD RID: 6845 RVA: 0x00098E40 File Offset: 0x00097040
		internal SchemaElementDecl()
		{
		}

		// Token: 0x06001ABE RID: 6846 RVA: 0x00098E5E File Offset: 0x0009705E
		internal SchemaElementDecl(XmlSchemaDatatype dtype)
		{
			base.Datatype = dtype;
			this.contentValidator = ContentValidator.TextOnly;
		}

		// Token: 0x06001ABF RID: 6847 RVA: 0x00098E8E File Offset: 0x0009708E
		internal SchemaElementDecl(XmlQualifiedName name, string prefix)
			: base(name, prefix)
		{
		}

		// Token: 0x06001AC0 RID: 6848 RVA: 0x00098EAE File Offset: 0x000970AE
		internal static SchemaElementDecl CreateAnyTypeElementDecl()
		{
			return new SchemaElementDecl
			{
				Datatype = DatatypeImplementation.AnySimpleType.Datatype
			};
		}

		// Token: 0x170006AD RID: 1709
		// (get) Token: 0x06001AC1 RID: 6849 RVA: 0x00098EC5 File Offset: 0x000970C5
		bool IDtdAttributeListInfo.HasNonCDataAttributes
		{
			get
			{
				return this.hasNonCDataAttribute;
			}
		}

		// Token: 0x06001AC2 RID: 6850 RVA: 0x00098ED0 File Offset: 0x000970D0
		IDtdAttributeInfo IDtdAttributeListInfo.LookupAttribute(string prefix, string localName)
		{
			XmlQualifiedName xmlQualifiedName = new XmlQualifiedName(localName, prefix);
			SchemaAttDef schemaAttDef;
			if (this.attdefs.TryGetValue(xmlQualifiedName, out schemaAttDef))
			{
				return schemaAttDef;
			}
			return null;
		}

		// Token: 0x06001AC3 RID: 6851 RVA: 0x00098EF8 File Offset: 0x000970F8
		IEnumerable<IDtdDefaultAttributeInfo> IDtdAttributeListInfo.LookupDefaultAttributes()
		{
			return this.defaultAttdefs;
		}

		// Token: 0x170006AE RID: 1710
		// (get) Token: 0x06001AC4 RID: 6852 RVA: 0x00098F00 File Offset: 0x00097100
		// (set) Token: 0x06001AC5 RID: 6853 RVA: 0x00098F08 File Offset: 0x00097108
		internal bool IsIdDeclared
		{
			get
			{
				return this.isIdDeclared;
			}
			set
			{
				this.isIdDeclared = value;
			}
		}

		// Token: 0x170006AF RID: 1711
		// (get) Token: 0x06001AC6 RID: 6854 RVA: 0x00098EC5 File Offset: 0x000970C5
		// (set) Token: 0x06001AC7 RID: 6855 RVA: 0x00098F11 File Offset: 0x00097111
		internal bool HasNonCDataAttribute
		{
			get
			{
				return this.hasNonCDataAttribute;
			}
			set
			{
				this.hasNonCDataAttribute = value;
			}
		}

		// Token: 0x06001AC8 RID: 6856 RVA: 0x00098F1A File Offset: 0x0009711A
		internal SchemaElementDecl Clone()
		{
			return (SchemaElementDecl)base.MemberwiseClone();
		}

		// Token: 0x170006B0 RID: 1712
		// (get) Token: 0x06001AC9 RID: 6857 RVA: 0x00098F27 File Offset: 0x00097127
		// (set) Token: 0x06001ACA RID: 6858 RVA: 0x00098F2F File Offset: 0x0009712F
		internal bool IsAbstract
		{
			get
			{
				return this.isAbstract;
			}
			set
			{
				this.isAbstract = value;
			}
		}

		// Token: 0x170006B1 RID: 1713
		// (get) Token: 0x06001ACB RID: 6859 RVA: 0x00098F38 File Offset: 0x00097138
		// (set) Token: 0x06001ACC RID: 6860 RVA: 0x00098F40 File Offset: 0x00097140
		internal bool IsNillable
		{
			get
			{
				return this.isNillable;
			}
			set
			{
				this.isNillable = value;
			}
		}

		// Token: 0x170006B2 RID: 1714
		// (get) Token: 0x06001ACD RID: 6861 RVA: 0x00098F49 File Offset: 0x00097149
		// (set) Token: 0x06001ACE RID: 6862 RVA: 0x00098F51 File Offset: 0x00097151
		internal XmlSchemaDerivationMethod Block
		{
			get
			{
				return this.block;
			}
			set
			{
				this.block = value;
			}
		}

		// Token: 0x170006B3 RID: 1715
		// (get) Token: 0x06001ACF RID: 6863 RVA: 0x00098F5A File Offset: 0x0009715A
		// (set) Token: 0x06001AD0 RID: 6864 RVA: 0x00098F62 File Offset: 0x00097162
		internal bool IsNotationDeclared
		{
			get
			{
				return this.isNotationDeclared;
			}
			set
			{
				this.isNotationDeclared = value;
			}
		}

		// Token: 0x170006B4 RID: 1716
		// (get) Token: 0x06001AD1 RID: 6865 RVA: 0x00098F6B File Offset: 0x0009716B
		internal bool HasDefaultAttribute
		{
			get
			{
				return this.defaultAttdefs != null;
			}
		}

		// Token: 0x170006B5 RID: 1717
		// (get) Token: 0x06001AD2 RID: 6866 RVA: 0x00098F76 File Offset: 0x00097176
		internal bool HasRequiredAttribute
		{
			get
			{
				return this.hasRequiredAttribute;
			}
		}

		// Token: 0x170006B6 RID: 1718
		// (get) Token: 0x06001AD3 RID: 6867 RVA: 0x00098F7E File Offset: 0x0009717E
		// (set) Token: 0x06001AD4 RID: 6868 RVA: 0x00098F86 File Offset: 0x00097186
		internal ContentValidator ContentValidator
		{
			get
			{
				return this.contentValidator;
			}
			set
			{
				this.contentValidator = value;
			}
		}

		// Token: 0x170006B7 RID: 1719
		// (get) Token: 0x06001AD5 RID: 6869 RVA: 0x00098F8F File Offset: 0x0009718F
		// (set) Token: 0x06001AD6 RID: 6870 RVA: 0x00098F97 File Offset: 0x00097197
		internal XmlSchemaAnyAttribute AnyAttribute
		{
			get
			{
				return this.anyAttribute;
			}
			set
			{
				this.anyAttribute = value;
			}
		}

		// Token: 0x170006B8 RID: 1720
		// (get) Token: 0x06001AD7 RID: 6871 RVA: 0x00098FA0 File Offset: 0x000971A0
		// (set) Token: 0x06001AD8 RID: 6872 RVA: 0x00098FA8 File Offset: 0x000971A8
		internal CompiledIdentityConstraint[] Constraints
		{
			get
			{
				return this.constraints;
			}
			set
			{
				this.constraints = value;
			}
		}

		// Token: 0x170006B9 RID: 1721
		// (get) Token: 0x06001AD9 RID: 6873 RVA: 0x00098FB1 File Offset: 0x000971B1
		// (set) Token: 0x06001ADA RID: 6874 RVA: 0x00098FB9 File Offset: 0x000971B9
		internal XmlSchemaElement SchemaElement
		{
			get
			{
				return this.schemaElement;
			}
			set
			{
				this.schemaElement = value;
			}
		}

		// Token: 0x06001ADB RID: 6875 RVA: 0x00098FC4 File Offset: 0x000971C4
		internal void AddAttDef(SchemaAttDef attdef)
		{
			this.attdefs.Add(attdef.Name, attdef);
			if (attdef.Presence == SchemaDeclBase.Use.Required || attdef.Presence == SchemaDeclBase.Use.RequiredFixed)
			{
				this.hasRequiredAttribute = true;
			}
			if (attdef.Presence == SchemaDeclBase.Use.Default || attdef.Presence == SchemaDeclBase.Use.Fixed)
			{
				if (this.defaultAttdefs == null)
				{
					this.defaultAttdefs = new List<IDtdDefaultAttributeInfo>();
				}
				this.defaultAttdefs.Add(attdef);
			}
		}

		// Token: 0x06001ADC RID: 6876 RVA: 0x0009902C File Offset: 0x0009722C
		internal SchemaAttDef GetAttDef(XmlQualifiedName qname)
		{
			SchemaAttDef schemaAttDef;
			if (this.attdefs.TryGetValue(qname, out schemaAttDef))
			{
				return schemaAttDef;
			}
			return null;
		}

		// Token: 0x170006BA RID: 1722
		// (get) Token: 0x06001ADD RID: 6877 RVA: 0x00098EF8 File Offset: 0x000970F8
		internal IList<IDtdDefaultAttributeInfo> DefaultAttDefs
		{
			get
			{
				return this.defaultAttdefs;
			}
		}

		// Token: 0x170006BB RID: 1723
		// (get) Token: 0x06001ADE RID: 6878 RVA: 0x0009904C File Offset: 0x0009724C
		internal Dictionary<XmlQualifiedName, SchemaAttDef> AttDefs
		{
			get
			{
				return this.attdefs;
			}
		}

		// Token: 0x170006BC RID: 1724
		// (get) Token: 0x06001ADF RID: 6879 RVA: 0x00099054 File Offset: 0x00097254
		internal Dictionary<XmlQualifiedName, XmlQualifiedName> ProhibitedAttributes
		{
			get
			{
				return this.prohibitedAttributes;
			}
		}

		// Token: 0x06001AE0 RID: 6880 RVA: 0x0009905C File Offset: 0x0009725C
		internal void CheckAttributes(Hashtable presence, bool standalone)
		{
			foreach (SchemaAttDef schemaAttDef in this.attdefs.Values)
			{
				if (presence[schemaAttDef.Name] == null)
				{
					if (schemaAttDef.Presence == SchemaDeclBase.Use.Required)
					{
						throw new XmlSchemaException("The required attribute '{0}' is missing.", schemaAttDef.Name.ToString());
					}
					if (standalone && schemaAttDef.IsDeclaredInExternal && (schemaAttDef.Presence == SchemaDeclBase.Use.Default || schemaAttDef.Presence == SchemaDeclBase.Use.Fixed))
					{
						throw new XmlSchemaException("The standalone document declaration must have a value of 'no'.", string.Empty);
					}
				}
			}
		}

		// Token: 0x04000A77 RID: 2679
		private Dictionary<XmlQualifiedName, SchemaAttDef> attdefs = new Dictionary<XmlQualifiedName, SchemaAttDef>();

		// Token: 0x04000A78 RID: 2680
		private List<IDtdDefaultAttributeInfo> defaultAttdefs;

		// Token: 0x04000A79 RID: 2681
		private bool isIdDeclared;

		// Token: 0x04000A7A RID: 2682
		private bool hasNonCDataAttribute;

		// Token: 0x04000A7B RID: 2683
		private bool isAbstract;

		// Token: 0x04000A7C RID: 2684
		private bool isNillable;

		// Token: 0x04000A7D RID: 2685
		private bool hasRequiredAttribute;

		// Token: 0x04000A7E RID: 2686
		private bool isNotationDeclared;

		// Token: 0x04000A7F RID: 2687
		private Dictionary<XmlQualifiedName, XmlQualifiedName> prohibitedAttributes = new Dictionary<XmlQualifiedName, XmlQualifiedName>();

		// Token: 0x04000A80 RID: 2688
		private ContentValidator contentValidator;

		// Token: 0x04000A81 RID: 2689
		private XmlSchemaAnyAttribute anyAttribute;

		// Token: 0x04000A82 RID: 2690
		private XmlSchemaDerivationMethod block;

		// Token: 0x04000A83 RID: 2691
		private CompiledIdentityConstraint[] constraints;

		// Token: 0x04000A84 RID: 2692
		private XmlSchemaElement schemaElement;

		// Token: 0x04000A85 RID: 2693
		internal static readonly SchemaElementDecl Empty = new SchemaElementDecl();
	}
}
