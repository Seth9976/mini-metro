using System;
using System.Collections.Generic;

namespace System.Xml.Schema
{
	// Token: 0x0200023C RID: 572
	internal class SchemaInfo : IDtdInfo
	{
		// Token: 0x06001B07 RID: 6919 RVA: 0x000992E0 File Offset: 0x000974E0
		internal SchemaInfo()
		{
			this.schemaType = SchemaType.None;
		}

		// Token: 0x170006D5 RID: 1749
		// (get) Token: 0x06001B08 RID: 6920 RVA: 0x00099347 File Offset: 0x00097547
		// (set) Token: 0x06001B09 RID: 6921 RVA: 0x0009934F File Offset: 0x0009754F
		public XmlQualifiedName DocTypeName
		{
			get
			{
				return this.docTypeName;
			}
			set
			{
				this.docTypeName = value;
			}
		}

		// Token: 0x170006D6 RID: 1750
		// (set) Token: 0x06001B0A RID: 6922 RVA: 0x00099358 File Offset: 0x00097558
		internal string InternalDtdSubset
		{
			set
			{
				this.internalDtdSubset = value;
			}
		}

		// Token: 0x170006D7 RID: 1751
		// (get) Token: 0x06001B0B RID: 6923 RVA: 0x00099361 File Offset: 0x00097561
		internal Dictionary<XmlQualifiedName, SchemaElementDecl> ElementDecls
		{
			get
			{
				return this.elementDecls;
			}
		}

		// Token: 0x170006D8 RID: 1752
		// (get) Token: 0x06001B0C RID: 6924 RVA: 0x00099369 File Offset: 0x00097569
		internal Dictionary<XmlQualifiedName, SchemaElementDecl> UndeclaredElementDecls
		{
			get
			{
				return this.undeclaredElementDecls;
			}
		}

		// Token: 0x170006D9 RID: 1753
		// (get) Token: 0x06001B0D RID: 6925 RVA: 0x00099371 File Offset: 0x00097571
		internal Dictionary<XmlQualifiedName, SchemaEntity> GeneralEntities
		{
			get
			{
				if (this.generalEntities == null)
				{
					this.generalEntities = new Dictionary<XmlQualifiedName, SchemaEntity>();
				}
				return this.generalEntities;
			}
		}

		// Token: 0x170006DA RID: 1754
		// (get) Token: 0x06001B0E RID: 6926 RVA: 0x0009938C File Offset: 0x0009758C
		internal Dictionary<XmlQualifiedName, SchemaEntity> ParameterEntities
		{
			get
			{
				if (this.parameterEntities == null)
				{
					this.parameterEntities = new Dictionary<XmlQualifiedName, SchemaEntity>();
				}
				return this.parameterEntities;
			}
		}

		// Token: 0x170006DB RID: 1755
		// (get) Token: 0x06001B0F RID: 6927 RVA: 0x000993A7 File Offset: 0x000975A7
		// (set) Token: 0x06001B10 RID: 6928 RVA: 0x000993AF File Offset: 0x000975AF
		internal SchemaType SchemaType
		{
			get
			{
				return this.schemaType;
			}
			set
			{
				this.schemaType = value;
			}
		}

		// Token: 0x170006DC RID: 1756
		// (get) Token: 0x06001B11 RID: 6929 RVA: 0x000993B8 File Offset: 0x000975B8
		internal Dictionary<string, bool> TargetNamespaces
		{
			get
			{
				return this.targetNamespaces;
			}
		}

		// Token: 0x170006DD RID: 1757
		// (get) Token: 0x06001B12 RID: 6930 RVA: 0x000993C0 File Offset: 0x000975C0
		internal Dictionary<XmlQualifiedName, SchemaElementDecl> ElementDeclsByType
		{
			get
			{
				return this.elementDeclsByType;
			}
		}

		// Token: 0x170006DE RID: 1758
		// (get) Token: 0x06001B13 RID: 6931 RVA: 0x000993C8 File Offset: 0x000975C8
		internal Dictionary<XmlQualifiedName, SchemaAttDef> AttributeDecls
		{
			get
			{
				return this.attributeDecls;
			}
		}

		// Token: 0x170006DF RID: 1759
		// (get) Token: 0x06001B14 RID: 6932 RVA: 0x000993D0 File Offset: 0x000975D0
		internal Dictionary<string, SchemaNotation> Notations
		{
			get
			{
				if (this.notations == null)
				{
					this.notations = new Dictionary<string, SchemaNotation>();
				}
				return this.notations;
			}
		}

		// Token: 0x170006E0 RID: 1760
		// (get) Token: 0x06001B15 RID: 6933 RVA: 0x000993EB File Offset: 0x000975EB
		// (set) Token: 0x06001B16 RID: 6934 RVA: 0x000993F3 File Offset: 0x000975F3
		internal int ErrorCount
		{
			get
			{
				return this.errorCount;
			}
			set
			{
				this.errorCount = value;
			}
		}

		// Token: 0x06001B17 RID: 6935 RVA: 0x000993FC File Offset: 0x000975FC
		internal SchemaElementDecl GetElementDecl(XmlQualifiedName qname)
		{
			SchemaElementDecl schemaElementDecl;
			if (this.elementDecls.TryGetValue(qname, out schemaElementDecl))
			{
				return schemaElementDecl;
			}
			return null;
		}

		// Token: 0x06001B18 RID: 6936 RVA: 0x0009941C File Offset: 0x0009761C
		internal SchemaElementDecl GetTypeDecl(XmlQualifiedName qname)
		{
			SchemaElementDecl schemaElementDecl;
			if (this.elementDeclsByType.TryGetValue(qname, out schemaElementDecl))
			{
				return schemaElementDecl;
			}
			return null;
		}

		// Token: 0x06001B19 RID: 6937 RVA: 0x0009943C File Offset: 0x0009763C
		internal XmlSchemaElement GetElement(XmlQualifiedName qname)
		{
			SchemaElementDecl elementDecl = this.GetElementDecl(qname);
			if (elementDecl != null)
			{
				return elementDecl.SchemaElement;
			}
			return null;
		}

		// Token: 0x06001B1A RID: 6938 RVA: 0x0009945C File Offset: 0x0009765C
		internal bool HasSchema(string ns)
		{
			return this.targetNamespaces.ContainsKey(ns);
		}

		// Token: 0x06001B1B RID: 6939 RVA: 0x0009945C File Offset: 0x0009765C
		internal bool Contains(string ns)
		{
			return this.targetNamespaces.ContainsKey(ns);
		}

		// Token: 0x06001B1C RID: 6940 RVA: 0x0009946C File Offset: 0x0009766C
		internal SchemaAttDef GetAttributeXdr(SchemaElementDecl ed, XmlQualifiedName qname)
		{
			SchemaAttDef schemaAttDef = null;
			if (ed != null)
			{
				schemaAttDef = ed.GetAttDef(qname);
				if (schemaAttDef == null)
				{
					if (!ed.ContentValidator.IsOpen || qname.Namespace.Length == 0)
					{
						throw new XmlSchemaException("The '{0}' attribute is not declared.", qname.ToString());
					}
					if (!this.attributeDecls.TryGetValue(qname, out schemaAttDef) && this.targetNamespaces.ContainsKey(qname.Namespace))
					{
						throw new XmlSchemaException("The '{0}' attribute is not declared.", qname.ToString());
					}
				}
			}
			return schemaAttDef;
		}

		// Token: 0x06001B1D RID: 6941 RVA: 0x000994EC File Offset: 0x000976EC
		internal SchemaAttDef GetAttributeXsd(SchemaElementDecl ed, XmlQualifiedName qname, XmlSchemaObject partialValidationType, out AttributeMatchState attributeMatchState)
		{
			SchemaAttDef schemaAttDef = null;
			attributeMatchState = AttributeMatchState.UndeclaredAttribute;
			if (ed != null)
			{
				schemaAttDef = ed.GetAttDef(qname);
				if (schemaAttDef != null)
				{
					attributeMatchState = AttributeMatchState.AttributeFound;
					return schemaAttDef;
				}
				XmlSchemaAnyAttribute anyAttribute = ed.AnyAttribute;
				if (anyAttribute != null)
				{
					if (!anyAttribute.NamespaceList.Allows(qname))
					{
						attributeMatchState = AttributeMatchState.ProhibitedAnyAttribute;
					}
					else if (anyAttribute.ProcessContentsCorrect != XmlSchemaContentProcessing.Skip)
					{
						if (this.attributeDecls.TryGetValue(qname, out schemaAttDef))
						{
							if (schemaAttDef.Datatype.TypeCode == XmlTypeCode.Id)
							{
								attributeMatchState = AttributeMatchState.AnyIdAttributeFound;
							}
							else
							{
								attributeMatchState = AttributeMatchState.AttributeFound;
							}
						}
						else if (anyAttribute.ProcessContentsCorrect == XmlSchemaContentProcessing.Lax)
						{
							attributeMatchState = AttributeMatchState.AnyAttributeLax;
						}
					}
					else
					{
						attributeMatchState = AttributeMatchState.AnyAttributeSkip;
					}
				}
				else if (ed.ProhibitedAttributes.ContainsKey(qname))
				{
					attributeMatchState = AttributeMatchState.ProhibitedAttribute;
				}
			}
			else if (partialValidationType != null)
			{
				XmlSchemaAttribute xmlSchemaAttribute = partialValidationType as XmlSchemaAttribute;
				if (xmlSchemaAttribute != null)
				{
					if (qname.Equals(xmlSchemaAttribute.QualifiedName))
					{
						schemaAttDef = xmlSchemaAttribute.AttDef;
						attributeMatchState = AttributeMatchState.AttributeFound;
					}
					else
					{
						attributeMatchState = AttributeMatchState.AttributeNameMismatch;
					}
				}
				else
				{
					attributeMatchState = AttributeMatchState.ValidateAttributeInvalidCall;
				}
			}
			else if (this.attributeDecls.TryGetValue(qname, out schemaAttDef))
			{
				attributeMatchState = AttributeMatchState.AttributeFound;
			}
			else
			{
				attributeMatchState = AttributeMatchState.UndeclaredElementAndAttribute;
			}
			return schemaAttDef;
		}

		// Token: 0x06001B1E RID: 6942 RVA: 0x000995E4 File Offset: 0x000977E4
		internal SchemaAttDef GetAttributeXsd(SchemaElementDecl ed, XmlQualifiedName qname, ref bool skip)
		{
			AttributeMatchState attributeMatchState;
			SchemaAttDef attributeXsd = this.GetAttributeXsd(ed, qname, null, out attributeMatchState);
			switch (attributeMatchState)
			{
			case AttributeMatchState.UndeclaredAttribute:
				throw new XmlSchemaException("The '{0}' attribute is not declared.", qname.ToString());
			case AttributeMatchState.AnyAttributeSkip:
				skip = true;
				break;
			case AttributeMatchState.ProhibitedAnyAttribute:
			case AttributeMatchState.ProhibitedAttribute:
				throw new XmlSchemaException("The '{0}' attribute is not allowed.", qname.ToString());
			}
			return attributeXsd;
		}

		// Token: 0x06001B1F RID: 6943 RVA: 0x0009964C File Offset: 0x0009784C
		internal void Add(SchemaInfo sinfo, ValidationEventHandler eventhandler)
		{
			if (this.schemaType == SchemaType.None)
			{
				this.schemaType = sinfo.SchemaType;
			}
			else if (this.schemaType != sinfo.SchemaType)
			{
				if (eventhandler != null)
				{
					eventhandler(this, new ValidationEventArgs(new XmlSchemaException("Different schema types cannot be mixed.", string.Empty)));
				}
				return;
			}
			foreach (string text in sinfo.TargetNamespaces.Keys)
			{
				if (!this.targetNamespaces.ContainsKey(text))
				{
					this.targetNamespaces.Add(text, true);
				}
			}
			foreach (KeyValuePair<XmlQualifiedName, SchemaElementDecl> keyValuePair in sinfo.elementDecls)
			{
				if (!this.elementDecls.ContainsKey(keyValuePair.Key))
				{
					this.elementDecls.Add(keyValuePair.Key, keyValuePair.Value);
				}
			}
			foreach (KeyValuePair<XmlQualifiedName, SchemaElementDecl> keyValuePair2 in sinfo.elementDeclsByType)
			{
				if (!this.elementDeclsByType.ContainsKey(keyValuePair2.Key))
				{
					this.elementDeclsByType.Add(keyValuePair2.Key, keyValuePair2.Value);
				}
			}
			foreach (SchemaAttDef schemaAttDef in sinfo.AttributeDecls.Values)
			{
				if (!this.attributeDecls.ContainsKey(schemaAttDef.Name))
				{
					this.attributeDecls.Add(schemaAttDef.Name, schemaAttDef);
				}
			}
			foreach (SchemaNotation schemaNotation in sinfo.Notations.Values)
			{
				if (!this.Notations.ContainsKey(schemaNotation.Name.Name))
				{
					this.Notations.Add(schemaNotation.Name.Name, schemaNotation);
				}
			}
		}

		// Token: 0x06001B20 RID: 6944 RVA: 0x000998AC File Offset: 0x00097AAC
		internal void Finish()
		{
			Dictionary<XmlQualifiedName, SchemaElementDecl> dictionary = this.elementDecls;
			for (int i = 0; i < 2; i++)
			{
				foreach (SchemaElementDecl schemaElementDecl in dictionary.Values)
				{
					if (schemaElementDecl.HasNonCDataAttribute)
					{
						this.hasNonCDataAttributes = true;
					}
					if (schemaElementDecl.DefaultAttDefs != null)
					{
						this.hasDefaultAttributes = true;
					}
				}
				dictionary = this.undeclaredElementDecls;
			}
		}

		// Token: 0x170006E1 RID: 1761
		// (get) Token: 0x06001B21 RID: 6945 RVA: 0x00099930 File Offset: 0x00097B30
		bool IDtdInfo.HasDefaultAttributes
		{
			get
			{
				return this.hasDefaultAttributes;
			}
		}

		// Token: 0x170006E2 RID: 1762
		// (get) Token: 0x06001B22 RID: 6946 RVA: 0x00099938 File Offset: 0x00097B38
		bool IDtdInfo.HasNonCDataAttributes
		{
			get
			{
				return this.hasNonCDataAttributes;
			}
		}

		// Token: 0x06001B23 RID: 6947 RVA: 0x00099940 File Offset: 0x00097B40
		IDtdAttributeListInfo IDtdInfo.LookupAttributeList(string prefix, string localName)
		{
			XmlQualifiedName xmlQualifiedName = new XmlQualifiedName(prefix, localName);
			SchemaElementDecl schemaElementDecl;
			if (!this.elementDecls.TryGetValue(xmlQualifiedName, out schemaElementDecl))
			{
				this.undeclaredElementDecls.TryGetValue(xmlQualifiedName, out schemaElementDecl);
			}
			return schemaElementDecl;
		}

		// Token: 0x06001B24 RID: 6948 RVA: 0x00099978 File Offset: 0x00097B78
		IDtdEntityInfo IDtdInfo.LookupEntity(string name)
		{
			if (this.generalEntities == null)
			{
				return null;
			}
			XmlQualifiedName xmlQualifiedName = new XmlQualifiedName(name);
			SchemaEntity schemaEntity;
			if (this.generalEntities.TryGetValue(xmlQualifiedName, out schemaEntity))
			{
				return schemaEntity;
			}
			return null;
		}

		// Token: 0x170006E3 RID: 1763
		// (get) Token: 0x06001B25 RID: 6949 RVA: 0x00099347 File Offset: 0x00097547
		XmlQualifiedName IDtdInfo.Name
		{
			get
			{
				return this.docTypeName;
			}
		}

		// Token: 0x170006E4 RID: 1764
		// (get) Token: 0x06001B26 RID: 6950 RVA: 0x000999A9 File Offset: 0x00097BA9
		string IDtdInfo.InternalDtdSubset
		{
			get
			{
				return this.internalDtdSubset;
			}
		}

		// Token: 0x04000A9E RID: 2718
		private Dictionary<XmlQualifiedName, SchemaElementDecl> elementDecls = new Dictionary<XmlQualifiedName, SchemaElementDecl>();

		// Token: 0x04000A9F RID: 2719
		private Dictionary<XmlQualifiedName, SchemaElementDecl> undeclaredElementDecls = new Dictionary<XmlQualifiedName, SchemaElementDecl>();

		// Token: 0x04000AA0 RID: 2720
		private Dictionary<XmlQualifiedName, SchemaEntity> generalEntities;

		// Token: 0x04000AA1 RID: 2721
		private Dictionary<XmlQualifiedName, SchemaEntity> parameterEntities;

		// Token: 0x04000AA2 RID: 2722
		private XmlQualifiedName docTypeName = XmlQualifiedName.Empty;

		// Token: 0x04000AA3 RID: 2723
		private string internalDtdSubset = string.Empty;

		// Token: 0x04000AA4 RID: 2724
		private bool hasNonCDataAttributes;

		// Token: 0x04000AA5 RID: 2725
		private bool hasDefaultAttributes;

		// Token: 0x04000AA6 RID: 2726
		private Dictionary<string, bool> targetNamespaces = new Dictionary<string, bool>();

		// Token: 0x04000AA7 RID: 2727
		private Dictionary<XmlQualifiedName, SchemaAttDef> attributeDecls = new Dictionary<XmlQualifiedName, SchemaAttDef>();

		// Token: 0x04000AA8 RID: 2728
		private int errorCount;

		// Token: 0x04000AA9 RID: 2729
		private SchemaType schemaType;

		// Token: 0x04000AAA RID: 2730
		private Dictionary<XmlQualifiedName, SchemaElementDecl> elementDeclsByType = new Dictionary<XmlQualifiedName, SchemaElementDecl>();

		// Token: 0x04000AAB RID: 2731
		private Dictionary<string, SchemaNotation> notations;
	}
}
