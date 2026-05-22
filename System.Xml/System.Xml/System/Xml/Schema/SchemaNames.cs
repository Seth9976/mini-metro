using System;

namespace System.Xml.Schema
{
	// Token: 0x0200023D RID: 573
	internal sealed class SchemaNames
	{
		// Token: 0x06001B27 RID: 6951 RVA: 0x000999B4 File Offset: 0x00097BB4
		public SchemaNames(XmlNameTable nameTable)
		{
			this.nameTable = nameTable;
			this.NsDataType = nameTable.Add("urn:schemas-microsoft-com:datatypes");
			this.NsDataTypeAlias = nameTable.Add("uuid:C2F41010-65B3-11D1-A29F-00AA00C14882");
			this.NsDataTypeOld = nameTable.Add("urn:uuid:C2F41010-65B3-11D1-A29F-00AA00C14882/");
			this.NsXml = nameTable.Add("http://www.w3.org/XML/1998/namespace");
			this.NsXmlNs = nameTable.Add("http://www.w3.org/2000/xmlns/");
			this.NsXdr = nameTable.Add("urn:schemas-microsoft-com:xml-data");
			this.NsXdrAlias = nameTable.Add("uuid:BDC6E3F0-6DA3-11D1-A2A3-00AA00C14882");
			this.NsXs = nameTable.Add("http://www.w3.org/2001/XMLSchema");
			this.NsXsi = nameTable.Add("http://www.w3.org/2001/XMLSchema-instance");
			this.XsiType = nameTable.Add("type");
			this.XsiNil = nameTable.Add("nil");
			this.XsiSchemaLocation = nameTable.Add("schemaLocation");
			this.XsiNoNamespaceSchemaLocation = nameTable.Add("noNamespaceSchemaLocation");
			this.XsdSchema = nameTable.Add("schema");
			this.XdrSchema = nameTable.Add("Schema");
			this.QnPCData = new XmlQualifiedName(nameTable.Add("#PCDATA"));
			this.QnXml = new XmlQualifiedName(nameTable.Add("xml"));
			this.QnXmlNs = new XmlQualifiedName(nameTable.Add("xmlns"), this.NsXmlNs);
			this.QnDtDt = new XmlQualifiedName(nameTable.Add("dt"), this.NsDataType);
			this.QnXmlLang = new XmlQualifiedName(nameTable.Add("lang"), this.NsXml);
			this.QnName = new XmlQualifiedName(nameTable.Add("name"));
			this.QnType = new XmlQualifiedName(nameTable.Add("type"));
			this.QnMaxOccurs = new XmlQualifiedName(nameTable.Add("maxOccurs"));
			this.QnMinOccurs = new XmlQualifiedName(nameTable.Add("minOccurs"));
			this.QnInfinite = new XmlQualifiedName(nameTable.Add("*"));
			this.QnModel = new XmlQualifiedName(nameTable.Add("model"));
			this.QnOpen = new XmlQualifiedName(nameTable.Add("open"));
			this.QnClosed = new XmlQualifiedName(nameTable.Add("closed"));
			this.QnContent = new XmlQualifiedName(nameTable.Add("content"));
			this.QnMixed = new XmlQualifiedName(nameTable.Add("mixed"));
			this.QnEmpty = new XmlQualifiedName(nameTable.Add("empty"));
			this.QnEltOnly = new XmlQualifiedName(nameTable.Add("eltOnly"));
			this.QnTextOnly = new XmlQualifiedName(nameTable.Add("textOnly"));
			this.QnOrder = new XmlQualifiedName(nameTable.Add("order"));
			this.QnSeq = new XmlQualifiedName(nameTable.Add("seq"));
			this.QnOne = new XmlQualifiedName(nameTable.Add("one"));
			this.QnMany = new XmlQualifiedName(nameTable.Add("many"));
			this.QnRequired = new XmlQualifiedName(nameTable.Add("required"));
			this.QnYes = new XmlQualifiedName(nameTable.Add("yes"));
			this.QnNo = new XmlQualifiedName(nameTable.Add("no"));
			this.QnString = new XmlQualifiedName(nameTable.Add("string"));
			this.QnID = new XmlQualifiedName(nameTable.Add("id"));
			this.QnIDRef = new XmlQualifiedName(nameTable.Add("idref"));
			this.QnIDRefs = new XmlQualifiedName(nameTable.Add("idrefs"));
			this.QnEntity = new XmlQualifiedName(nameTable.Add("entity"));
			this.QnEntities = new XmlQualifiedName(nameTable.Add("entities"));
			this.QnNmToken = new XmlQualifiedName(nameTable.Add("nmtoken"));
			this.QnNmTokens = new XmlQualifiedName(nameTable.Add("nmtokens"));
			this.QnEnumeration = new XmlQualifiedName(nameTable.Add("enumeration"));
			this.QnDefault = new XmlQualifiedName(nameTable.Add("default"));
			this.QnTargetNamespace = new XmlQualifiedName(nameTable.Add("targetNamespace"));
			this.QnVersion = new XmlQualifiedName(nameTable.Add("version"));
			this.QnFinalDefault = new XmlQualifiedName(nameTable.Add("finalDefault"));
			this.QnBlockDefault = new XmlQualifiedName(nameTable.Add("blockDefault"));
			this.QnFixed = new XmlQualifiedName(nameTable.Add("fixed"));
			this.QnAbstract = new XmlQualifiedName(nameTable.Add("abstract"));
			this.QnBlock = new XmlQualifiedName(nameTable.Add("block"));
			this.QnSubstitutionGroup = new XmlQualifiedName(nameTable.Add("substitutionGroup"));
			this.QnFinal = new XmlQualifiedName(nameTable.Add("final"));
			this.QnNillable = new XmlQualifiedName(nameTable.Add("nillable"));
			this.QnRef = new XmlQualifiedName(nameTable.Add("ref"));
			this.QnBase = new XmlQualifiedName(nameTable.Add("base"));
			this.QnDerivedBy = new XmlQualifiedName(nameTable.Add("derivedBy"));
			this.QnNamespace = new XmlQualifiedName(nameTable.Add("namespace"));
			this.QnProcessContents = new XmlQualifiedName(nameTable.Add("processContents"));
			this.QnRefer = new XmlQualifiedName(nameTable.Add("refer"));
			this.QnPublic = new XmlQualifiedName(nameTable.Add("public"));
			this.QnSystem = new XmlQualifiedName(nameTable.Add("system"));
			this.QnSchemaLocation = new XmlQualifiedName(nameTable.Add("schemaLocation"));
			this.QnValue = new XmlQualifiedName(nameTable.Add("value"));
			this.QnUse = new XmlQualifiedName(nameTable.Add("use"));
			this.QnForm = new XmlQualifiedName(nameTable.Add("form"));
			this.QnAttributeFormDefault = new XmlQualifiedName(nameTable.Add("attributeFormDefault"));
			this.QnElementFormDefault = new XmlQualifiedName(nameTable.Add("elementFormDefault"));
			this.QnSource = new XmlQualifiedName(nameTable.Add("source"));
			this.QnMemberTypes = new XmlQualifiedName(nameTable.Add("memberTypes"));
			this.QnItemType = new XmlQualifiedName(nameTable.Add("itemType"));
			this.QnXPath = new XmlQualifiedName(nameTable.Add("xpath"));
			this.QnXdrSchema = new XmlQualifiedName(this.XdrSchema, this.NsXdr);
			this.QnXdrElementType = new XmlQualifiedName(nameTable.Add("ElementType"), this.NsXdr);
			this.QnXdrElement = new XmlQualifiedName(nameTable.Add("element"), this.NsXdr);
			this.QnXdrGroup = new XmlQualifiedName(nameTable.Add("group"), this.NsXdr);
			this.QnXdrAttributeType = new XmlQualifiedName(nameTable.Add("AttributeType"), this.NsXdr);
			this.QnXdrAttribute = new XmlQualifiedName(nameTable.Add("attribute"), this.NsXdr);
			this.QnXdrDataType = new XmlQualifiedName(nameTable.Add("datatype"), this.NsXdr);
			this.QnXdrDescription = new XmlQualifiedName(nameTable.Add("description"), this.NsXdr);
			this.QnXdrExtends = new XmlQualifiedName(nameTable.Add("extends"), this.NsXdr);
			this.QnXdrAliasSchema = new XmlQualifiedName(nameTable.Add("Schema"), this.NsDataTypeAlias);
			this.QnDtType = new XmlQualifiedName(nameTable.Add("type"), this.NsDataType);
			this.QnDtValues = new XmlQualifiedName(nameTable.Add("values"), this.NsDataType);
			this.QnDtMaxLength = new XmlQualifiedName(nameTable.Add("maxLength"), this.NsDataType);
			this.QnDtMinLength = new XmlQualifiedName(nameTable.Add("minLength"), this.NsDataType);
			this.QnDtMax = new XmlQualifiedName(nameTable.Add("max"), this.NsDataType);
			this.QnDtMin = new XmlQualifiedName(nameTable.Add("min"), this.NsDataType);
			this.QnDtMinExclusive = new XmlQualifiedName(nameTable.Add("minExclusive"), this.NsDataType);
			this.QnDtMaxExclusive = new XmlQualifiedName(nameTable.Add("maxExclusive"), this.NsDataType);
			this.QnXsdSchema = new XmlQualifiedName(this.XsdSchema, this.NsXs);
			this.QnXsdAnnotation = new XmlQualifiedName(nameTable.Add("annotation"), this.NsXs);
			this.QnXsdInclude = new XmlQualifiedName(nameTable.Add("include"), this.NsXs);
			this.QnXsdImport = new XmlQualifiedName(nameTable.Add("import"), this.NsXs);
			this.QnXsdElement = new XmlQualifiedName(nameTable.Add("element"), this.NsXs);
			this.QnXsdAttribute = new XmlQualifiedName(nameTable.Add("attribute"), this.NsXs);
			this.QnXsdAttributeGroup = new XmlQualifiedName(nameTable.Add("attributeGroup"), this.NsXs);
			this.QnXsdAnyAttribute = new XmlQualifiedName(nameTable.Add("anyAttribute"), this.NsXs);
			this.QnXsdGroup = new XmlQualifiedName(nameTable.Add("group"), this.NsXs);
			this.QnXsdAll = new XmlQualifiedName(nameTable.Add("all"), this.NsXs);
			this.QnXsdChoice = new XmlQualifiedName(nameTable.Add("choice"), this.NsXs);
			this.QnXsdSequence = new XmlQualifiedName(nameTable.Add("sequence"), this.NsXs);
			this.QnXsdAny = new XmlQualifiedName(nameTable.Add("any"), this.NsXs);
			this.QnXsdNotation = new XmlQualifiedName(nameTable.Add("notation"), this.NsXs);
			this.QnXsdSimpleType = new XmlQualifiedName(nameTable.Add("simpleType"), this.NsXs);
			this.QnXsdComplexType = new XmlQualifiedName(nameTable.Add("complexType"), this.NsXs);
			this.QnXsdUnique = new XmlQualifiedName(nameTable.Add("unique"), this.NsXs);
			this.QnXsdKey = new XmlQualifiedName(nameTable.Add("key"), this.NsXs);
			this.QnXsdKeyRef = new XmlQualifiedName(nameTable.Add("keyref"), this.NsXs);
			this.QnXsdSelector = new XmlQualifiedName(nameTable.Add("selector"), this.NsXs);
			this.QnXsdField = new XmlQualifiedName(nameTable.Add("field"), this.NsXs);
			this.QnXsdMinExclusive = new XmlQualifiedName(nameTable.Add("minExclusive"), this.NsXs);
			this.QnXsdMinInclusive = new XmlQualifiedName(nameTable.Add("minInclusive"), this.NsXs);
			this.QnXsdMaxInclusive = new XmlQualifiedName(nameTable.Add("maxInclusive"), this.NsXs);
			this.QnXsdMaxExclusive = new XmlQualifiedName(nameTable.Add("maxExclusive"), this.NsXs);
			this.QnXsdTotalDigits = new XmlQualifiedName(nameTable.Add("totalDigits"), this.NsXs);
			this.QnXsdFractionDigits = new XmlQualifiedName(nameTable.Add("fractionDigits"), this.NsXs);
			this.QnXsdLength = new XmlQualifiedName(nameTable.Add("length"), this.NsXs);
			this.QnXsdMinLength = new XmlQualifiedName(nameTable.Add("minLength"), this.NsXs);
			this.QnXsdMaxLength = new XmlQualifiedName(nameTable.Add("maxLength"), this.NsXs);
			this.QnXsdEnumeration = new XmlQualifiedName(nameTable.Add("enumeration"), this.NsXs);
			this.QnXsdPattern = new XmlQualifiedName(nameTable.Add("pattern"), this.NsXs);
			this.QnXsdDocumentation = new XmlQualifiedName(nameTable.Add("documentation"), this.NsXs);
			this.QnXsdAppinfo = new XmlQualifiedName(nameTable.Add("appinfo"), this.NsXs);
			this.QnXsdComplexContent = new XmlQualifiedName(nameTable.Add("complexContent"), this.NsXs);
			this.QnXsdSimpleContent = new XmlQualifiedName(nameTable.Add("simpleContent"), this.NsXs);
			this.QnXsdRestriction = new XmlQualifiedName(nameTable.Add("restriction"), this.NsXs);
			this.QnXsdExtension = new XmlQualifiedName(nameTable.Add("extension"), this.NsXs);
			this.QnXsdUnion = new XmlQualifiedName(nameTable.Add("union"), this.NsXs);
			this.QnXsdList = new XmlQualifiedName(nameTable.Add("list"), this.NsXs);
			this.QnXsdWhiteSpace = new XmlQualifiedName(nameTable.Add("whiteSpace"), this.NsXs);
			this.QnXsdRedefine = new XmlQualifiedName(nameTable.Add("redefine"), this.NsXs);
			this.QnXsdAnyType = new XmlQualifiedName(nameTable.Add("anyType"), this.NsXs);
			this.CreateTokenToQNameTable();
		}

		// Token: 0x06001B28 RID: 6952 RVA: 0x0009A700 File Offset: 0x00098900
		public void CreateTokenToQNameTable()
		{
			this.TokenToQName[1] = this.QnName;
			this.TokenToQName[2] = this.QnType;
			this.TokenToQName[3] = this.QnMaxOccurs;
			this.TokenToQName[4] = this.QnMinOccurs;
			this.TokenToQName[5] = this.QnInfinite;
			this.TokenToQName[6] = this.QnModel;
			this.TokenToQName[7] = this.QnOpen;
			this.TokenToQName[8] = this.QnClosed;
			this.TokenToQName[9] = this.QnContent;
			this.TokenToQName[10] = this.QnMixed;
			this.TokenToQName[11] = this.QnEmpty;
			this.TokenToQName[12] = this.QnEltOnly;
			this.TokenToQName[13] = this.QnTextOnly;
			this.TokenToQName[14] = this.QnOrder;
			this.TokenToQName[15] = this.QnSeq;
			this.TokenToQName[16] = this.QnOne;
			this.TokenToQName[17] = this.QnMany;
			this.TokenToQName[18] = this.QnRequired;
			this.TokenToQName[19] = this.QnYes;
			this.TokenToQName[20] = this.QnNo;
			this.TokenToQName[21] = this.QnString;
			this.TokenToQName[22] = this.QnID;
			this.TokenToQName[23] = this.QnIDRef;
			this.TokenToQName[24] = this.QnIDRefs;
			this.TokenToQName[25] = this.QnEntity;
			this.TokenToQName[26] = this.QnEntities;
			this.TokenToQName[27] = this.QnNmToken;
			this.TokenToQName[28] = this.QnNmTokens;
			this.TokenToQName[29] = this.QnEnumeration;
			this.TokenToQName[30] = this.QnDefault;
			this.TokenToQName[31] = this.QnXdrSchema;
			this.TokenToQName[32] = this.QnXdrElementType;
			this.TokenToQName[33] = this.QnXdrElement;
			this.TokenToQName[34] = this.QnXdrGroup;
			this.TokenToQName[35] = this.QnXdrAttributeType;
			this.TokenToQName[36] = this.QnXdrAttribute;
			this.TokenToQName[37] = this.QnXdrDataType;
			this.TokenToQName[38] = this.QnXdrDescription;
			this.TokenToQName[39] = this.QnXdrExtends;
			this.TokenToQName[40] = this.QnXdrAliasSchema;
			this.TokenToQName[41] = this.QnDtType;
			this.TokenToQName[42] = this.QnDtValues;
			this.TokenToQName[43] = this.QnDtMaxLength;
			this.TokenToQName[44] = this.QnDtMinLength;
			this.TokenToQName[45] = this.QnDtMax;
			this.TokenToQName[46] = this.QnDtMin;
			this.TokenToQName[47] = this.QnDtMinExclusive;
			this.TokenToQName[48] = this.QnDtMaxExclusive;
			this.TokenToQName[49] = this.QnTargetNamespace;
			this.TokenToQName[50] = this.QnVersion;
			this.TokenToQName[51] = this.QnFinalDefault;
			this.TokenToQName[52] = this.QnBlockDefault;
			this.TokenToQName[53] = this.QnFixed;
			this.TokenToQName[54] = this.QnAbstract;
			this.TokenToQName[55] = this.QnBlock;
			this.TokenToQName[56] = this.QnSubstitutionGroup;
			this.TokenToQName[57] = this.QnFinal;
			this.TokenToQName[58] = this.QnNillable;
			this.TokenToQName[59] = this.QnRef;
			this.TokenToQName[60] = this.QnBase;
			this.TokenToQName[61] = this.QnDerivedBy;
			this.TokenToQName[62] = this.QnNamespace;
			this.TokenToQName[63] = this.QnProcessContents;
			this.TokenToQName[64] = this.QnRefer;
			this.TokenToQName[65] = this.QnPublic;
			this.TokenToQName[66] = this.QnSystem;
			this.TokenToQName[67] = this.QnSchemaLocation;
			this.TokenToQName[68] = this.QnValue;
			this.TokenToQName[119] = this.QnItemType;
			this.TokenToQName[120] = this.QnMemberTypes;
			this.TokenToQName[121] = this.QnXPath;
			this.TokenToQName[74] = this.QnXsdSchema;
			this.TokenToQName[75] = this.QnXsdAnnotation;
			this.TokenToQName[76] = this.QnXsdInclude;
			this.TokenToQName[77] = this.QnXsdImport;
			this.TokenToQName[78] = this.QnXsdElement;
			this.TokenToQName[79] = this.QnXsdAttribute;
			this.TokenToQName[80] = this.QnXsdAttributeGroup;
			this.TokenToQName[81] = this.QnXsdAnyAttribute;
			this.TokenToQName[82] = this.QnXsdGroup;
			this.TokenToQName[83] = this.QnXsdAll;
			this.TokenToQName[84] = this.QnXsdChoice;
			this.TokenToQName[85] = this.QnXsdSequence;
			this.TokenToQName[86] = this.QnXsdAny;
			this.TokenToQName[87] = this.QnXsdNotation;
			this.TokenToQName[88] = this.QnXsdSimpleType;
			this.TokenToQName[89] = this.QnXsdComplexType;
			this.TokenToQName[90] = this.QnXsdUnique;
			this.TokenToQName[91] = this.QnXsdKey;
			this.TokenToQName[92] = this.QnXsdKeyRef;
			this.TokenToQName[93] = this.QnXsdSelector;
			this.TokenToQName[94] = this.QnXsdField;
			this.TokenToQName[95] = this.QnXsdMinExclusive;
			this.TokenToQName[96] = this.QnXsdMinInclusive;
			this.TokenToQName[97] = this.QnXsdMaxExclusive;
			this.TokenToQName[98] = this.QnXsdMaxInclusive;
			this.TokenToQName[99] = this.QnXsdTotalDigits;
			this.TokenToQName[100] = this.QnXsdFractionDigits;
			this.TokenToQName[101] = this.QnXsdLength;
			this.TokenToQName[102] = this.QnXsdMinLength;
			this.TokenToQName[103] = this.QnXsdMaxLength;
			this.TokenToQName[104] = this.QnXsdEnumeration;
			this.TokenToQName[105] = this.QnXsdPattern;
			this.TokenToQName[117] = this.QnXsdWhiteSpace;
			this.TokenToQName[106] = this.QnXsdDocumentation;
			this.TokenToQName[107] = this.QnXsdAppinfo;
			this.TokenToQName[108] = this.QnXsdComplexContent;
			this.TokenToQName[110] = this.QnXsdRestriction;
			this.TokenToQName[113] = this.QnXsdRestriction;
			this.TokenToQName[115] = this.QnXsdRestriction;
			this.TokenToQName[109] = this.QnXsdExtension;
			this.TokenToQName[112] = this.QnXsdExtension;
			this.TokenToQName[111] = this.QnXsdSimpleContent;
			this.TokenToQName[116] = this.QnXsdUnion;
			this.TokenToQName[114] = this.QnXsdList;
			this.TokenToQName[118] = this.QnXsdRedefine;
			this.TokenToQName[69] = this.QnSource;
			this.TokenToQName[72] = this.QnUse;
			this.TokenToQName[73] = this.QnForm;
			this.TokenToQName[71] = this.QnElementFormDefault;
			this.TokenToQName[70] = this.QnAttributeFormDefault;
			this.TokenToQName[122] = this.QnXmlLang;
			this.TokenToQName[0] = XmlQualifiedName.Empty;
		}

		// Token: 0x06001B29 RID: 6953 RVA: 0x0009AE38 File Offset: 0x00099038
		public SchemaType SchemaTypeFromRoot(string localName, string ns)
		{
			if (this.IsXSDRoot(localName, ns))
			{
				return SchemaType.XSD;
			}
			if (this.IsXDRRoot(localName, XmlSchemaDatatype.XdrCanonizeUri(ns, this.nameTable, this)))
			{
				return SchemaType.XDR;
			}
			return SchemaType.None;
		}

		// Token: 0x06001B2A RID: 6954 RVA: 0x0009AE5F File Offset: 0x0009905F
		public bool IsXSDRoot(string localName, string ns)
		{
			return localName == this.XsdSchema && ns == this.NsXs;
		}

		// Token: 0x06001B2B RID: 6955 RVA: 0x0009AE7D File Offset: 0x0009907D
		public bool IsXDRRoot(string localName, string ns)
		{
			return localName == this.XdrSchema && ns == this.NsXdr;
		}

		// Token: 0x04000AAC RID: 2732
		private XmlNameTable nameTable;

		// Token: 0x04000AAD RID: 2733
		public string NsDataType;

		// Token: 0x04000AAE RID: 2734
		public string NsDataTypeAlias;

		// Token: 0x04000AAF RID: 2735
		public string NsDataTypeOld;

		// Token: 0x04000AB0 RID: 2736
		public string NsXml;

		// Token: 0x04000AB1 RID: 2737
		public string NsXmlNs;

		// Token: 0x04000AB2 RID: 2738
		public string NsXdr;

		// Token: 0x04000AB3 RID: 2739
		public string NsXdrAlias;

		// Token: 0x04000AB4 RID: 2740
		public string NsXs;

		// Token: 0x04000AB5 RID: 2741
		public string NsXsi;

		// Token: 0x04000AB6 RID: 2742
		public string XsiType;

		// Token: 0x04000AB7 RID: 2743
		public string XsiNil;

		// Token: 0x04000AB8 RID: 2744
		public string XsiSchemaLocation;

		// Token: 0x04000AB9 RID: 2745
		public string XsiNoNamespaceSchemaLocation;

		// Token: 0x04000ABA RID: 2746
		public string XsdSchema;

		// Token: 0x04000ABB RID: 2747
		public string XdrSchema;

		// Token: 0x04000ABC RID: 2748
		public XmlQualifiedName QnPCData;

		// Token: 0x04000ABD RID: 2749
		public XmlQualifiedName QnXml;

		// Token: 0x04000ABE RID: 2750
		public XmlQualifiedName QnXmlNs;

		// Token: 0x04000ABF RID: 2751
		public XmlQualifiedName QnDtDt;

		// Token: 0x04000AC0 RID: 2752
		public XmlQualifiedName QnXmlLang;

		// Token: 0x04000AC1 RID: 2753
		public XmlQualifiedName QnName;

		// Token: 0x04000AC2 RID: 2754
		public XmlQualifiedName QnType;

		// Token: 0x04000AC3 RID: 2755
		public XmlQualifiedName QnMaxOccurs;

		// Token: 0x04000AC4 RID: 2756
		public XmlQualifiedName QnMinOccurs;

		// Token: 0x04000AC5 RID: 2757
		public XmlQualifiedName QnInfinite;

		// Token: 0x04000AC6 RID: 2758
		public XmlQualifiedName QnModel;

		// Token: 0x04000AC7 RID: 2759
		public XmlQualifiedName QnOpen;

		// Token: 0x04000AC8 RID: 2760
		public XmlQualifiedName QnClosed;

		// Token: 0x04000AC9 RID: 2761
		public XmlQualifiedName QnContent;

		// Token: 0x04000ACA RID: 2762
		public XmlQualifiedName QnMixed;

		// Token: 0x04000ACB RID: 2763
		public XmlQualifiedName QnEmpty;

		// Token: 0x04000ACC RID: 2764
		public XmlQualifiedName QnEltOnly;

		// Token: 0x04000ACD RID: 2765
		public XmlQualifiedName QnTextOnly;

		// Token: 0x04000ACE RID: 2766
		public XmlQualifiedName QnOrder;

		// Token: 0x04000ACF RID: 2767
		public XmlQualifiedName QnSeq;

		// Token: 0x04000AD0 RID: 2768
		public XmlQualifiedName QnOne;

		// Token: 0x04000AD1 RID: 2769
		public XmlQualifiedName QnMany;

		// Token: 0x04000AD2 RID: 2770
		public XmlQualifiedName QnRequired;

		// Token: 0x04000AD3 RID: 2771
		public XmlQualifiedName QnYes;

		// Token: 0x04000AD4 RID: 2772
		public XmlQualifiedName QnNo;

		// Token: 0x04000AD5 RID: 2773
		public XmlQualifiedName QnString;

		// Token: 0x04000AD6 RID: 2774
		public XmlQualifiedName QnID;

		// Token: 0x04000AD7 RID: 2775
		public XmlQualifiedName QnIDRef;

		// Token: 0x04000AD8 RID: 2776
		public XmlQualifiedName QnIDRefs;

		// Token: 0x04000AD9 RID: 2777
		public XmlQualifiedName QnEntity;

		// Token: 0x04000ADA RID: 2778
		public XmlQualifiedName QnEntities;

		// Token: 0x04000ADB RID: 2779
		public XmlQualifiedName QnNmToken;

		// Token: 0x04000ADC RID: 2780
		public XmlQualifiedName QnNmTokens;

		// Token: 0x04000ADD RID: 2781
		public XmlQualifiedName QnEnumeration;

		// Token: 0x04000ADE RID: 2782
		public XmlQualifiedName QnDefault;

		// Token: 0x04000ADF RID: 2783
		public XmlQualifiedName QnXdrSchema;

		// Token: 0x04000AE0 RID: 2784
		public XmlQualifiedName QnXdrElementType;

		// Token: 0x04000AE1 RID: 2785
		public XmlQualifiedName QnXdrElement;

		// Token: 0x04000AE2 RID: 2786
		public XmlQualifiedName QnXdrGroup;

		// Token: 0x04000AE3 RID: 2787
		public XmlQualifiedName QnXdrAttributeType;

		// Token: 0x04000AE4 RID: 2788
		public XmlQualifiedName QnXdrAttribute;

		// Token: 0x04000AE5 RID: 2789
		public XmlQualifiedName QnXdrDataType;

		// Token: 0x04000AE6 RID: 2790
		public XmlQualifiedName QnXdrDescription;

		// Token: 0x04000AE7 RID: 2791
		public XmlQualifiedName QnXdrExtends;

		// Token: 0x04000AE8 RID: 2792
		public XmlQualifiedName QnXdrAliasSchema;

		// Token: 0x04000AE9 RID: 2793
		public XmlQualifiedName QnDtType;

		// Token: 0x04000AEA RID: 2794
		public XmlQualifiedName QnDtValues;

		// Token: 0x04000AEB RID: 2795
		public XmlQualifiedName QnDtMaxLength;

		// Token: 0x04000AEC RID: 2796
		public XmlQualifiedName QnDtMinLength;

		// Token: 0x04000AED RID: 2797
		public XmlQualifiedName QnDtMax;

		// Token: 0x04000AEE RID: 2798
		public XmlQualifiedName QnDtMin;

		// Token: 0x04000AEF RID: 2799
		public XmlQualifiedName QnDtMinExclusive;

		// Token: 0x04000AF0 RID: 2800
		public XmlQualifiedName QnDtMaxExclusive;

		// Token: 0x04000AF1 RID: 2801
		public XmlQualifiedName QnTargetNamespace;

		// Token: 0x04000AF2 RID: 2802
		public XmlQualifiedName QnVersion;

		// Token: 0x04000AF3 RID: 2803
		public XmlQualifiedName QnFinalDefault;

		// Token: 0x04000AF4 RID: 2804
		public XmlQualifiedName QnBlockDefault;

		// Token: 0x04000AF5 RID: 2805
		public XmlQualifiedName QnFixed;

		// Token: 0x04000AF6 RID: 2806
		public XmlQualifiedName QnAbstract;

		// Token: 0x04000AF7 RID: 2807
		public XmlQualifiedName QnBlock;

		// Token: 0x04000AF8 RID: 2808
		public XmlQualifiedName QnSubstitutionGroup;

		// Token: 0x04000AF9 RID: 2809
		public XmlQualifiedName QnFinal;

		// Token: 0x04000AFA RID: 2810
		public XmlQualifiedName QnNillable;

		// Token: 0x04000AFB RID: 2811
		public XmlQualifiedName QnRef;

		// Token: 0x04000AFC RID: 2812
		public XmlQualifiedName QnBase;

		// Token: 0x04000AFD RID: 2813
		public XmlQualifiedName QnDerivedBy;

		// Token: 0x04000AFE RID: 2814
		public XmlQualifiedName QnNamespace;

		// Token: 0x04000AFF RID: 2815
		public XmlQualifiedName QnProcessContents;

		// Token: 0x04000B00 RID: 2816
		public XmlQualifiedName QnRefer;

		// Token: 0x04000B01 RID: 2817
		public XmlQualifiedName QnPublic;

		// Token: 0x04000B02 RID: 2818
		public XmlQualifiedName QnSystem;

		// Token: 0x04000B03 RID: 2819
		public XmlQualifiedName QnSchemaLocation;

		// Token: 0x04000B04 RID: 2820
		public XmlQualifiedName QnValue;

		// Token: 0x04000B05 RID: 2821
		public XmlQualifiedName QnUse;

		// Token: 0x04000B06 RID: 2822
		public XmlQualifiedName QnForm;

		// Token: 0x04000B07 RID: 2823
		public XmlQualifiedName QnElementFormDefault;

		// Token: 0x04000B08 RID: 2824
		public XmlQualifiedName QnAttributeFormDefault;

		// Token: 0x04000B09 RID: 2825
		public XmlQualifiedName QnItemType;

		// Token: 0x04000B0A RID: 2826
		public XmlQualifiedName QnMemberTypes;

		// Token: 0x04000B0B RID: 2827
		public XmlQualifiedName QnXPath;

		// Token: 0x04000B0C RID: 2828
		public XmlQualifiedName QnXsdSchema;

		// Token: 0x04000B0D RID: 2829
		public XmlQualifiedName QnXsdAnnotation;

		// Token: 0x04000B0E RID: 2830
		public XmlQualifiedName QnXsdInclude;

		// Token: 0x04000B0F RID: 2831
		public XmlQualifiedName QnXsdImport;

		// Token: 0x04000B10 RID: 2832
		public XmlQualifiedName QnXsdElement;

		// Token: 0x04000B11 RID: 2833
		public XmlQualifiedName QnXsdAttribute;

		// Token: 0x04000B12 RID: 2834
		public XmlQualifiedName QnXsdAttributeGroup;

		// Token: 0x04000B13 RID: 2835
		public XmlQualifiedName QnXsdAnyAttribute;

		// Token: 0x04000B14 RID: 2836
		public XmlQualifiedName QnXsdGroup;

		// Token: 0x04000B15 RID: 2837
		public XmlQualifiedName QnXsdAll;

		// Token: 0x04000B16 RID: 2838
		public XmlQualifiedName QnXsdChoice;

		// Token: 0x04000B17 RID: 2839
		public XmlQualifiedName QnXsdSequence;

		// Token: 0x04000B18 RID: 2840
		public XmlQualifiedName QnXsdAny;

		// Token: 0x04000B19 RID: 2841
		public XmlQualifiedName QnXsdNotation;

		// Token: 0x04000B1A RID: 2842
		public XmlQualifiedName QnXsdSimpleType;

		// Token: 0x04000B1B RID: 2843
		public XmlQualifiedName QnXsdComplexType;

		// Token: 0x04000B1C RID: 2844
		public XmlQualifiedName QnXsdUnique;

		// Token: 0x04000B1D RID: 2845
		public XmlQualifiedName QnXsdKey;

		// Token: 0x04000B1E RID: 2846
		public XmlQualifiedName QnXsdKeyRef;

		// Token: 0x04000B1F RID: 2847
		public XmlQualifiedName QnXsdSelector;

		// Token: 0x04000B20 RID: 2848
		public XmlQualifiedName QnXsdField;

		// Token: 0x04000B21 RID: 2849
		public XmlQualifiedName QnXsdMinExclusive;

		// Token: 0x04000B22 RID: 2850
		public XmlQualifiedName QnXsdMinInclusive;

		// Token: 0x04000B23 RID: 2851
		public XmlQualifiedName QnXsdMaxInclusive;

		// Token: 0x04000B24 RID: 2852
		public XmlQualifiedName QnXsdMaxExclusive;

		// Token: 0x04000B25 RID: 2853
		public XmlQualifiedName QnXsdTotalDigits;

		// Token: 0x04000B26 RID: 2854
		public XmlQualifiedName QnXsdFractionDigits;

		// Token: 0x04000B27 RID: 2855
		public XmlQualifiedName QnXsdLength;

		// Token: 0x04000B28 RID: 2856
		public XmlQualifiedName QnXsdMinLength;

		// Token: 0x04000B29 RID: 2857
		public XmlQualifiedName QnXsdMaxLength;

		// Token: 0x04000B2A RID: 2858
		public XmlQualifiedName QnXsdEnumeration;

		// Token: 0x04000B2B RID: 2859
		public XmlQualifiedName QnXsdPattern;

		// Token: 0x04000B2C RID: 2860
		public XmlQualifiedName QnXsdDocumentation;

		// Token: 0x04000B2D RID: 2861
		public XmlQualifiedName QnXsdAppinfo;

		// Token: 0x04000B2E RID: 2862
		public XmlQualifiedName QnSource;

		// Token: 0x04000B2F RID: 2863
		public XmlQualifiedName QnXsdComplexContent;

		// Token: 0x04000B30 RID: 2864
		public XmlQualifiedName QnXsdSimpleContent;

		// Token: 0x04000B31 RID: 2865
		public XmlQualifiedName QnXsdRestriction;

		// Token: 0x04000B32 RID: 2866
		public XmlQualifiedName QnXsdExtension;

		// Token: 0x04000B33 RID: 2867
		public XmlQualifiedName QnXsdUnion;

		// Token: 0x04000B34 RID: 2868
		public XmlQualifiedName QnXsdList;

		// Token: 0x04000B35 RID: 2869
		public XmlQualifiedName QnXsdWhiteSpace;

		// Token: 0x04000B36 RID: 2870
		public XmlQualifiedName QnXsdRedefine;

		// Token: 0x04000B37 RID: 2871
		public XmlQualifiedName QnXsdAnyType;

		// Token: 0x04000B38 RID: 2872
		internal XmlQualifiedName[] TokenToQName = new XmlQualifiedName[123];

		// Token: 0x0200023E RID: 574
		public enum Token
		{
			// Token: 0x04000B3A RID: 2874
			Empty,
			// Token: 0x04000B3B RID: 2875
			SchemaName,
			// Token: 0x04000B3C RID: 2876
			SchemaType,
			// Token: 0x04000B3D RID: 2877
			SchemaMaxOccurs,
			// Token: 0x04000B3E RID: 2878
			SchemaMinOccurs,
			// Token: 0x04000B3F RID: 2879
			SchemaInfinite,
			// Token: 0x04000B40 RID: 2880
			SchemaModel,
			// Token: 0x04000B41 RID: 2881
			SchemaOpen,
			// Token: 0x04000B42 RID: 2882
			SchemaClosed,
			// Token: 0x04000B43 RID: 2883
			SchemaContent,
			// Token: 0x04000B44 RID: 2884
			SchemaMixed,
			// Token: 0x04000B45 RID: 2885
			SchemaEmpty,
			// Token: 0x04000B46 RID: 2886
			SchemaElementOnly,
			// Token: 0x04000B47 RID: 2887
			SchemaTextOnly,
			// Token: 0x04000B48 RID: 2888
			SchemaOrder,
			// Token: 0x04000B49 RID: 2889
			SchemaSeq,
			// Token: 0x04000B4A RID: 2890
			SchemaOne,
			// Token: 0x04000B4B RID: 2891
			SchemaMany,
			// Token: 0x04000B4C RID: 2892
			SchemaRequired,
			// Token: 0x04000B4D RID: 2893
			SchemaYes,
			// Token: 0x04000B4E RID: 2894
			SchemaNo,
			// Token: 0x04000B4F RID: 2895
			SchemaString,
			// Token: 0x04000B50 RID: 2896
			SchemaId,
			// Token: 0x04000B51 RID: 2897
			SchemaIdref,
			// Token: 0x04000B52 RID: 2898
			SchemaIdrefs,
			// Token: 0x04000B53 RID: 2899
			SchemaEntity,
			// Token: 0x04000B54 RID: 2900
			SchemaEntities,
			// Token: 0x04000B55 RID: 2901
			SchemaNmtoken,
			// Token: 0x04000B56 RID: 2902
			SchemaNmtokens,
			// Token: 0x04000B57 RID: 2903
			SchemaEnumeration,
			// Token: 0x04000B58 RID: 2904
			SchemaDefault,
			// Token: 0x04000B59 RID: 2905
			XdrRoot,
			// Token: 0x04000B5A RID: 2906
			XdrElementType,
			// Token: 0x04000B5B RID: 2907
			XdrElement,
			// Token: 0x04000B5C RID: 2908
			XdrGroup,
			// Token: 0x04000B5D RID: 2909
			XdrAttributeType,
			// Token: 0x04000B5E RID: 2910
			XdrAttribute,
			// Token: 0x04000B5F RID: 2911
			XdrDatatype,
			// Token: 0x04000B60 RID: 2912
			XdrDescription,
			// Token: 0x04000B61 RID: 2913
			XdrExtends,
			// Token: 0x04000B62 RID: 2914
			SchemaXdrRootAlias,
			// Token: 0x04000B63 RID: 2915
			SchemaDtType,
			// Token: 0x04000B64 RID: 2916
			SchemaDtValues,
			// Token: 0x04000B65 RID: 2917
			SchemaDtMaxLength,
			// Token: 0x04000B66 RID: 2918
			SchemaDtMinLength,
			// Token: 0x04000B67 RID: 2919
			SchemaDtMax,
			// Token: 0x04000B68 RID: 2920
			SchemaDtMin,
			// Token: 0x04000B69 RID: 2921
			SchemaDtMinExclusive,
			// Token: 0x04000B6A RID: 2922
			SchemaDtMaxExclusive,
			// Token: 0x04000B6B RID: 2923
			SchemaTargetNamespace,
			// Token: 0x04000B6C RID: 2924
			SchemaVersion,
			// Token: 0x04000B6D RID: 2925
			SchemaFinalDefault,
			// Token: 0x04000B6E RID: 2926
			SchemaBlockDefault,
			// Token: 0x04000B6F RID: 2927
			SchemaFixed,
			// Token: 0x04000B70 RID: 2928
			SchemaAbstract,
			// Token: 0x04000B71 RID: 2929
			SchemaBlock,
			// Token: 0x04000B72 RID: 2930
			SchemaSubstitutionGroup,
			// Token: 0x04000B73 RID: 2931
			SchemaFinal,
			// Token: 0x04000B74 RID: 2932
			SchemaNillable,
			// Token: 0x04000B75 RID: 2933
			SchemaRef,
			// Token: 0x04000B76 RID: 2934
			SchemaBase,
			// Token: 0x04000B77 RID: 2935
			SchemaDerivedBy,
			// Token: 0x04000B78 RID: 2936
			SchemaNamespace,
			// Token: 0x04000B79 RID: 2937
			SchemaProcessContents,
			// Token: 0x04000B7A RID: 2938
			SchemaRefer,
			// Token: 0x04000B7B RID: 2939
			SchemaPublic,
			// Token: 0x04000B7C RID: 2940
			SchemaSystem,
			// Token: 0x04000B7D RID: 2941
			SchemaSchemaLocation,
			// Token: 0x04000B7E RID: 2942
			SchemaValue,
			// Token: 0x04000B7F RID: 2943
			SchemaSource,
			// Token: 0x04000B80 RID: 2944
			SchemaAttributeFormDefault,
			// Token: 0x04000B81 RID: 2945
			SchemaElementFormDefault,
			// Token: 0x04000B82 RID: 2946
			SchemaUse,
			// Token: 0x04000B83 RID: 2947
			SchemaForm,
			// Token: 0x04000B84 RID: 2948
			XsdSchema,
			// Token: 0x04000B85 RID: 2949
			XsdAnnotation,
			// Token: 0x04000B86 RID: 2950
			XsdInclude,
			// Token: 0x04000B87 RID: 2951
			XsdImport,
			// Token: 0x04000B88 RID: 2952
			XsdElement,
			// Token: 0x04000B89 RID: 2953
			XsdAttribute,
			// Token: 0x04000B8A RID: 2954
			xsdAttributeGroup,
			// Token: 0x04000B8B RID: 2955
			XsdAnyAttribute,
			// Token: 0x04000B8C RID: 2956
			XsdGroup,
			// Token: 0x04000B8D RID: 2957
			XsdAll,
			// Token: 0x04000B8E RID: 2958
			XsdChoice,
			// Token: 0x04000B8F RID: 2959
			XsdSequence,
			// Token: 0x04000B90 RID: 2960
			XsdAny,
			// Token: 0x04000B91 RID: 2961
			XsdNotation,
			// Token: 0x04000B92 RID: 2962
			XsdSimpleType,
			// Token: 0x04000B93 RID: 2963
			XsdComplexType,
			// Token: 0x04000B94 RID: 2964
			XsdUnique,
			// Token: 0x04000B95 RID: 2965
			XsdKey,
			// Token: 0x04000B96 RID: 2966
			XsdKeyref,
			// Token: 0x04000B97 RID: 2967
			XsdSelector,
			// Token: 0x04000B98 RID: 2968
			XsdField,
			// Token: 0x04000B99 RID: 2969
			XsdMinExclusive,
			// Token: 0x04000B9A RID: 2970
			XsdMinInclusive,
			// Token: 0x04000B9B RID: 2971
			XsdMaxExclusive,
			// Token: 0x04000B9C RID: 2972
			XsdMaxInclusive,
			// Token: 0x04000B9D RID: 2973
			XsdTotalDigits,
			// Token: 0x04000B9E RID: 2974
			XsdFractionDigits,
			// Token: 0x04000B9F RID: 2975
			XsdLength,
			// Token: 0x04000BA0 RID: 2976
			XsdMinLength,
			// Token: 0x04000BA1 RID: 2977
			XsdMaxLength,
			// Token: 0x04000BA2 RID: 2978
			XsdEnumeration,
			// Token: 0x04000BA3 RID: 2979
			XsdPattern,
			// Token: 0x04000BA4 RID: 2980
			XsdDocumentation,
			// Token: 0x04000BA5 RID: 2981
			XsdAppInfo,
			// Token: 0x04000BA6 RID: 2982
			XsdComplexContent,
			// Token: 0x04000BA7 RID: 2983
			XsdComplexContentExtension,
			// Token: 0x04000BA8 RID: 2984
			XsdComplexContentRestriction,
			// Token: 0x04000BA9 RID: 2985
			XsdSimpleContent,
			// Token: 0x04000BAA RID: 2986
			XsdSimpleContentExtension,
			// Token: 0x04000BAB RID: 2987
			XsdSimpleContentRestriction,
			// Token: 0x04000BAC RID: 2988
			XsdSimpleTypeList,
			// Token: 0x04000BAD RID: 2989
			XsdSimpleTypeRestriction,
			// Token: 0x04000BAE RID: 2990
			XsdSimpleTypeUnion,
			// Token: 0x04000BAF RID: 2991
			XsdWhitespace,
			// Token: 0x04000BB0 RID: 2992
			XsdRedefine,
			// Token: 0x04000BB1 RID: 2993
			SchemaItemType,
			// Token: 0x04000BB2 RID: 2994
			SchemaMemberTypes,
			// Token: 0x04000BB3 RID: 2995
			SchemaXPath,
			// Token: 0x04000BB4 RID: 2996
			XmlLang
		}
	}
}
