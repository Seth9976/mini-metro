using System;
using System.Collections;
using System.ComponentModel;
using System.IO;
using System.Threading;
using System.Xml.Serialization;

namespace System.Xml.Schema
{
	/// <summary>An in-memory representation of an XML Schema as specified in the World Wide Web Consortium (W3C) XML Schema Part 1: Structures and XML Schema Part 2: Datatypes specifications.</summary>
	// Token: 0x02000256 RID: 598
	[XmlRoot("schema", Namespace = "http://www.w3.org/2001/XMLSchema")]
	public class XmlSchema : XmlSchemaObject
	{
		/// <summary>Reads an XML Schema from the supplied <see cref="T:System.IO.TextReader" />.</summary>
		/// <returns>The <see cref="T:System.Xml.Schema.XmlSchema" /> object representing the XML Schema.</returns>
		/// <param name="reader">The TextReader containing the XML Schema to read. </param>
		/// <param name="validationEventHandler">The validation event handler that receives information about the XML Schema syntax errors. </param>
		/// <exception cref="T:System.Xml.Schema.XmlSchemaException">An <see cref="T:System.Xml.Schema.XmlSchemaException" /> is raised if no <see cref="T:System.Xml.Schema.ValidationEventHandler" /> is specified.</exception>
		// Token: 0x06001C26 RID: 7206 RVA: 0x000A40DB File Offset: 0x000A22DB
		public static XmlSchema Read(TextReader reader, ValidationEventHandler validationEventHandler)
		{
			return XmlSchema.Read(new XmlTextReader(reader), validationEventHandler);
		}

		/// <summary>Reads an XML Schema from the supplied <see cref="T:System.Xml.XmlReader" />.</summary>
		/// <returns>The <see cref="T:System.Xml.Schema.XmlSchema" /> object representing the XML Schema.</returns>
		/// <param name="reader">The XmlReader containing the XML Schema to read. </param>
		/// <param name="validationEventHandler">The validation event handler that receives information about the XML Schema syntax errors. </param>
		/// <exception cref="T:System.Xml.Schema.XmlSchemaException">An <see cref="T:System.Xml.Schema.XmlSchemaException" /> is raised if no <see cref="T:System.Xml.Schema.ValidationEventHandler" /> is specified.</exception>
		// Token: 0x06001C27 RID: 7207 RVA: 0x000A40EC File Offset: 0x000A22EC
		public static XmlSchema Read(XmlReader reader, ValidationEventHandler validationEventHandler)
		{
			XmlNameTable nameTable = reader.NameTable;
			Parser parser = new Parser(SchemaType.XSD, nameTable, new SchemaNames(nameTable), validationEventHandler);
			try
			{
				parser.Parse(reader, null);
			}
			catch (XmlSchemaException ex)
			{
				if (validationEventHandler != null)
				{
					validationEventHandler(null, new ValidationEventArgs(ex));
					return null;
				}
				throw ex;
			}
			return parser.XmlSchema;
		}

		// Token: 0x06001C28 RID: 7208 RVA: 0x000A414C File Offset: 0x000A234C
		internal bool CompileSchema(XmlSchemaCollection xsc, XmlResolver resolver, SchemaInfo schemaInfo, string ns, ValidationEventHandler validationEventHandler, XmlNameTable nameTable, bool CompileContentModel)
		{
			bool flag2;
			lock (this)
			{
				if (!new SchemaCollectionPreprocessor(nameTable, null, validationEventHandler)
				{
					XmlResolver = resolver
				}.Execute(this, ns, true, xsc))
				{
					flag2 = false;
				}
				else
				{
					SchemaCollectionCompiler schemaCollectionCompiler = new SchemaCollectionCompiler(nameTable, validationEventHandler);
					this.isCompiled = schemaCollectionCompiler.Execute(this, schemaInfo, CompileContentModel);
					this.SetIsCompiled(this.isCompiled);
					flag2 = this.isCompiled;
				}
			}
			return flag2;
		}

		// Token: 0x06001C29 RID: 7209 RVA: 0x000A41D0 File Offset: 0x000A23D0
		internal void CompileSchemaInSet(XmlNameTable nameTable, ValidationEventHandler eventHandler, XmlSchemaCompilationSettings compilationSettings)
		{
			Compiler compiler = new Compiler(nameTable, eventHandler, null, compilationSettings);
			compiler.Prepare(this, true);
			this.isCompiledBySet = compiler.Compile();
		}

		/// <summary>Gets or sets the form for attributes declared in the target namespace of the schema.</summary>
		/// <returns>The <see cref="T:System.Xml.Schema.XmlSchemaForm" /> value that indicates if attributes from the target namespace are required to be qualified with the namespace prefix. The default is <see cref="F:System.Xml.Schema.XmlSchemaForm.None" />.</returns>
		// Token: 0x170006F8 RID: 1784
		// (get) Token: 0x06001C2A RID: 7210 RVA: 0x000A41FB File Offset: 0x000A23FB
		// (set) Token: 0x06001C2B RID: 7211 RVA: 0x000A4203 File Offset: 0x000A2403
		[XmlAttribute("attributeFormDefault")]
		[DefaultValue(XmlSchemaForm.None)]
		public XmlSchemaForm AttributeFormDefault
		{
			get
			{
				return this.attributeFormDefault;
			}
			set
			{
				this.attributeFormDefault = value;
			}
		}

		/// <summary>Gets or sets the blockDefault attribute which sets the default value of the block attribute on element and complex types in the targetNamespace of the schema.</summary>
		/// <returns>An <see cref="T:System.Xml.Schema.XmlSchemaDerivationMethod" /> value representing the different methods for preventing derivation. The default value is XmlSchemaDerivationMethod.None.</returns>
		// Token: 0x170006F9 RID: 1785
		// (get) Token: 0x06001C2C RID: 7212 RVA: 0x000A420C File Offset: 0x000A240C
		// (set) Token: 0x06001C2D RID: 7213 RVA: 0x000A4214 File Offset: 0x000A2414
		[DefaultValue(XmlSchemaDerivationMethod.None)]
		[XmlAttribute("blockDefault")]
		public XmlSchemaDerivationMethod BlockDefault
		{
			get
			{
				return this.blockDefault;
			}
			set
			{
				this.blockDefault = value;
			}
		}

		/// <summary>Gets or sets the finalDefault attribute which sets the default value of the final attribute on elements and complex types in the target namespace of the schema.</summary>
		/// <returns>An <see cref="T:System.Xml.Schema.XmlSchemaDerivationMethod" /> value representing the different methods for preventing derivation. The default value is XmlSchemaDerivationMethod.None.</returns>
		// Token: 0x170006FA RID: 1786
		// (get) Token: 0x06001C2E RID: 7214 RVA: 0x000A421D File Offset: 0x000A241D
		// (set) Token: 0x06001C2F RID: 7215 RVA: 0x000A4225 File Offset: 0x000A2425
		[DefaultValue(XmlSchemaDerivationMethod.None)]
		[XmlAttribute("finalDefault")]
		public XmlSchemaDerivationMethod FinalDefault
		{
			get
			{
				return this.finalDefault;
			}
			set
			{
				this.finalDefault = value;
			}
		}

		/// <summary>Gets or sets the form for elements declared in the target namespace of the schema.</summary>
		/// <returns>The <see cref="T:System.Xml.Schema.XmlSchemaForm" /> value that indicates if elements from the target namespace are required to be qualified with the namespace prefix. The default is <see cref="F:System.Xml.Schema.XmlSchemaForm.None" />.</returns>
		// Token: 0x170006FB RID: 1787
		// (get) Token: 0x06001C30 RID: 7216 RVA: 0x000A422E File Offset: 0x000A242E
		// (set) Token: 0x06001C31 RID: 7217 RVA: 0x000A4236 File Offset: 0x000A2436
		[DefaultValue(XmlSchemaForm.None)]
		[XmlAttribute("elementFormDefault")]
		public XmlSchemaForm ElementFormDefault
		{
			get
			{
				return this.elementFormDefault;
			}
			set
			{
				this.elementFormDefault = value;
			}
		}

		/// <summary>Gets or sets the Uniform Resource Identifier (URI) of the schema target namespace.</summary>
		/// <returns>The schema target namespace.</returns>
		// Token: 0x170006FC RID: 1788
		// (get) Token: 0x06001C32 RID: 7218 RVA: 0x000A423F File Offset: 0x000A243F
		// (set) Token: 0x06001C33 RID: 7219 RVA: 0x000A4247 File Offset: 0x000A2447
		[XmlAttribute("targetNamespace", DataType = "anyURI")]
		public string TargetNamespace
		{
			get
			{
				return this.targetNs;
			}
			set
			{
				this.targetNs = value;
			}
		}

		/// <summary>Gets or sets the version of the schema.</summary>
		/// <returns>The version of the schema. The default value is String.Empty.</returns>
		// Token: 0x170006FD RID: 1789
		// (get) Token: 0x06001C34 RID: 7220 RVA: 0x000A4250 File Offset: 0x000A2450
		// (set) Token: 0x06001C35 RID: 7221 RVA: 0x000A4258 File Offset: 0x000A2458
		[XmlAttribute("version", DataType = "token")]
		public string Version
		{
			get
			{
				return this.version;
			}
			set
			{
				this.version = value;
			}
		}

		/// <summary>Gets the collection of included and imported schemas.</summary>
		/// <returns>An <see cref="T:System.Xml.Schema.XmlSchemaObjectCollection" /> of the included and imported schemas.</returns>
		// Token: 0x170006FE RID: 1790
		// (get) Token: 0x06001C36 RID: 7222 RVA: 0x000A4261 File Offset: 0x000A2461
		[XmlElement("include", typeof(XmlSchemaInclude))]
		[XmlElement("import", typeof(XmlSchemaImport))]
		[XmlElement("redefine", typeof(XmlSchemaRedefine))]
		public XmlSchemaObjectCollection Includes
		{
			get
			{
				return this.includes;
			}
		}

		/// <summary>Gets the collection of schema elements in the schema and is used to add new element types at the schema element level.</summary>
		/// <returns>An <see cref="T:System.Xml.Schema.XmlSchemaObjectCollection" /> of schema elements in the schema.</returns>
		// Token: 0x170006FF RID: 1791
		// (get) Token: 0x06001C37 RID: 7223 RVA: 0x000A4269 File Offset: 0x000A2469
		[XmlElement("simpleType", typeof(XmlSchemaSimpleType))]
		[XmlElement("attributeGroup", typeof(XmlSchemaAttributeGroup))]
		[XmlElement("attribute", typeof(XmlSchemaAttribute))]
		[XmlElement("group", typeof(XmlSchemaGroup))]
		[XmlElement("element", typeof(XmlSchemaElement))]
		[XmlElement("annotation", typeof(XmlSchemaAnnotation))]
		[XmlElement("complexType", typeof(XmlSchemaComplexType))]
		[XmlElement("notation", typeof(XmlSchemaNotation))]
		public XmlSchemaObjectCollection Items
		{
			get
			{
				return this.items;
			}
		}

		// Token: 0x17000700 RID: 1792
		// (get) Token: 0x06001C38 RID: 7224 RVA: 0x000A4271 File Offset: 0x000A2471
		// (set) Token: 0x06001C39 RID: 7225 RVA: 0x000A4279 File Offset: 0x000A2479
		[XmlIgnore]
		internal bool IsCompiledBySet
		{
			get
			{
				return this.isCompiledBySet;
			}
			set
			{
				this.isCompiledBySet = value;
			}
		}

		// Token: 0x17000701 RID: 1793
		// (get) Token: 0x06001C3A RID: 7226 RVA: 0x000A4282 File Offset: 0x000A2482
		// (set) Token: 0x06001C3B RID: 7227 RVA: 0x000A428A File Offset: 0x000A248A
		[XmlIgnore]
		internal bool IsPreprocessed
		{
			get
			{
				return this.isPreprocessed;
			}
			set
			{
				this.isPreprocessed = value;
			}
		}

		// Token: 0x17000702 RID: 1794
		// (get) Token: 0x06001C3C RID: 7228 RVA: 0x000A4293 File Offset: 0x000A2493
		// (set) Token: 0x06001C3D RID: 7229 RVA: 0x000A429B File Offset: 0x000A249B
		[XmlIgnore]
		internal bool IsRedefined
		{
			get
			{
				return this.isRedefined;
			}
			set
			{
				this.isRedefined = value;
			}
		}

		/// <summary>Gets the post-schema-compilation value for all the attributes in the schema.</summary>
		/// <returns>An <see cref="T:System.Xml.Schema.XmlSchemaObjectTable" /> collection of all the attributes in the schema.</returns>
		// Token: 0x17000703 RID: 1795
		// (get) Token: 0x06001C3E RID: 7230 RVA: 0x000A42A4 File Offset: 0x000A24A4
		[XmlIgnore]
		public XmlSchemaObjectTable Attributes
		{
			get
			{
				if (this.attributes == null)
				{
					this.attributes = new XmlSchemaObjectTable();
				}
				return this.attributes;
			}
		}

		/// <summary>Gets the post-schema-compilation value of all the global attribute groups in the schema.</summary>
		/// <returns>An <see cref="T:System.Xml.Schema.XmlSchemaObjectTable" /> collection of all the global attribute groups in the schema.</returns>
		// Token: 0x17000704 RID: 1796
		// (get) Token: 0x06001C3F RID: 7231 RVA: 0x000A42BF File Offset: 0x000A24BF
		[XmlIgnore]
		public XmlSchemaObjectTable AttributeGroups
		{
			get
			{
				if (this.attributeGroups == null)
				{
					this.attributeGroups = new XmlSchemaObjectTable();
				}
				return this.attributeGroups;
			}
		}

		/// <summary>Gets the post-schema-compilation value of all schema types in the schema.</summary>
		/// <returns>An <see cref="T:System.Xml.Schema.XmlSchemaObjectCollection" /> of all schema types in the schema.</returns>
		// Token: 0x17000705 RID: 1797
		// (get) Token: 0x06001C40 RID: 7232 RVA: 0x000A42DA File Offset: 0x000A24DA
		[XmlIgnore]
		public XmlSchemaObjectTable SchemaTypes
		{
			get
			{
				if (this.types == null)
				{
					this.types = new XmlSchemaObjectTable();
				}
				return this.types;
			}
		}

		/// <summary>Gets the post-schema-compilation value for all the elements in the schema.</summary>
		/// <returns>An <see cref="T:System.Xml.Schema.XmlSchemaObjectTable" /> collection of all the elements in the schema.</returns>
		// Token: 0x17000706 RID: 1798
		// (get) Token: 0x06001C41 RID: 7233 RVA: 0x000A42F5 File Offset: 0x000A24F5
		[XmlIgnore]
		public XmlSchemaObjectTable Elements
		{
			get
			{
				if (this.elements == null)
				{
					this.elements = new XmlSchemaObjectTable();
				}
				return this.elements;
			}
		}

		/// <summary>Gets or sets the string ID.</summary>
		/// <returns>The ID of the string. The default value is String.Empty.</returns>
		// Token: 0x17000707 RID: 1799
		// (get) Token: 0x06001C42 RID: 7234 RVA: 0x000A4310 File Offset: 0x000A2510
		// (set) Token: 0x06001C43 RID: 7235 RVA: 0x000A4318 File Offset: 0x000A2518
		[XmlAttribute("id", DataType = "ID")]
		public string Id
		{
			get
			{
				return this.id;
			}
			set
			{
				this.id = value;
			}
		}

		/// <summary>Gets the post-schema-compilation value of all the groups in the schema.</summary>
		/// <returns>An <see cref="T:System.Xml.Schema.XmlSchemaObjectTable" /> collection of all the groups in the schema.</returns>
		// Token: 0x17000708 RID: 1800
		// (get) Token: 0x06001C44 RID: 7236 RVA: 0x000A4321 File Offset: 0x000A2521
		[XmlIgnore]
		public XmlSchemaObjectTable Groups
		{
			get
			{
				return this.groups;
			}
		}

		/// <summary>Gets the post-schema-compilation value for all notations in the schema.</summary>
		/// <returns>An <see cref="T:System.Xml.Schema.XmlSchemaObjectTable" /> collection of all notations in the schema.</returns>
		// Token: 0x17000709 RID: 1801
		// (get) Token: 0x06001C45 RID: 7237 RVA: 0x000A4329 File Offset: 0x000A2529
		[XmlIgnore]
		public XmlSchemaObjectTable Notations
		{
			get
			{
				return this.notations;
			}
		}

		// Token: 0x1700070A RID: 1802
		// (get) Token: 0x06001C46 RID: 7238 RVA: 0x000A4331 File Offset: 0x000A2531
		[XmlIgnore]
		internal XmlSchemaObjectTable IdentityConstraints
		{
			get
			{
				return this.identityConstraints;
			}
		}

		// Token: 0x1700070B RID: 1803
		// (get) Token: 0x06001C47 RID: 7239 RVA: 0x000A4339 File Offset: 0x000A2539
		// (set) Token: 0x06001C48 RID: 7240 RVA: 0x000A4341 File Offset: 0x000A2541
		[XmlIgnore]
		internal Uri BaseUri
		{
			get
			{
				return this.baseUri;
			}
			set
			{
				this.baseUri = value;
			}
		}

		// Token: 0x1700070C RID: 1804
		// (get) Token: 0x06001C49 RID: 7241 RVA: 0x000A434A File Offset: 0x000A254A
		[XmlIgnore]
		internal int SchemaId
		{
			get
			{
				if (this.schemaId == -1)
				{
					this.schemaId = Interlocked.Increment(ref XmlSchema.globalIdCounter);
				}
				return this.schemaId;
			}
		}

		// Token: 0x1700070D RID: 1805
		// (get) Token: 0x06001C4A RID: 7242 RVA: 0x000A436B File Offset: 0x000A256B
		// (set) Token: 0x06001C4B RID: 7243 RVA: 0x000A4373 File Offset: 0x000A2573
		[XmlIgnore]
		internal bool IsChameleon
		{
			get
			{
				return this.isChameleon;
			}
			set
			{
				this.isChameleon = value;
			}
		}

		// Token: 0x1700070E RID: 1806
		// (get) Token: 0x06001C4C RID: 7244 RVA: 0x000A437C File Offset: 0x000A257C
		[XmlIgnore]
		internal Hashtable Ids
		{
			get
			{
				return this.ids;
			}
		}

		// Token: 0x1700070F RID: 1807
		// (get) Token: 0x06001C4D RID: 7245 RVA: 0x000A4384 File Offset: 0x000A2584
		[XmlIgnore]
		internal XmlDocument Document
		{
			get
			{
				if (this.document == null)
				{
					this.document = new XmlDocument();
				}
				return this.document;
			}
		}

		// Token: 0x17000710 RID: 1808
		// (get) Token: 0x06001C4E RID: 7246 RVA: 0x000A439F File Offset: 0x000A259F
		// (set) Token: 0x06001C4F RID: 7247 RVA: 0x000A43A7 File Offset: 0x000A25A7
		[XmlIgnore]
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

		// Token: 0x06001C50 RID: 7248 RVA: 0x000A43B0 File Offset: 0x000A25B0
		internal new XmlSchema Clone()
		{
			XmlSchema xmlSchema = new XmlSchema();
			xmlSchema.attributeFormDefault = this.attributeFormDefault;
			xmlSchema.elementFormDefault = this.elementFormDefault;
			xmlSchema.blockDefault = this.blockDefault;
			xmlSchema.finalDefault = this.finalDefault;
			xmlSchema.targetNs = this.targetNs;
			xmlSchema.version = this.version;
			xmlSchema.includes = this.includes;
			xmlSchema.Namespaces = base.Namespaces;
			xmlSchema.items = this.items;
			xmlSchema.BaseUri = this.BaseUri;
			SchemaCollectionCompiler.Cleanup(xmlSchema);
			return xmlSchema;
		}

		// Token: 0x06001C51 RID: 7249 RVA: 0x000A4440 File Offset: 0x000A2640
		internal XmlSchema DeepClone()
		{
			XmlSchema xmlSchema = new XmlSchema();
			xmlSchema.attributeFormDefault = this.attributeFormDefault;
			xmlSchema.elementFormDefault = this.elementFormDefault;
			xmlSchema.blockDefault = this.blockDefault;
			xmlSchema.finalDefault = this.finalDefault;
			xmlSchema.targetNs = this.targetNs;
			xmlSchema.version = this.version;
			xmlSchema.isPreprocessed = this.isPreprocessed;
			for (int i = 0; i < this.items.Count; i++)
			{
				XmlSchemaComplexType xmlSchemaComplexType;
				XmlSchemaObject xmlSchemaObject;
				XmlSchemaElement xmlSchemaElement;
				XmlSchemaGroup xmlSchemaGroup;
				if ((xmlSchemaComplexType = this.items[i] as XmlSchemaComplexType) != null)
				{
					xmlSchemaObject = xmlSchemaComplexType.Clone(this);
				}
				else if ((xmlSchemaElement = this.items[i] as XmlSchemaElement) != null)
				{
					xmlSchemaObject = xmlSchemaElement.Clone(this);
				}
				else if ((xmlSchemaGroup = this.items[i] as XmlSchemaGroup) != null)
				{
					xmlSchemaObject = xmlSchemaGroup.Clone(this);
				}
				else
				{
					xmlSchemaObject = this.items[i].Clone();
				}
				xmlSchema.Items.Add(xmlSchemaObject);
			}
			for (int j = 0; j < this.includes.Count; j++)
			{
				XmlSchemaExternal xmlSchemaExternal = (XmlSchemaExternal)this.includes[j].Clone();
				xmlSchema.Includes.Add(xmlSchemaExternal);
			}
			xmlSchema.Namespaces = base.Namespaces;
			xmlSchema.BaseUri = this.BaseUri;
			return xmlSchema;
		}

		// Token: 0x17000711 RID: 1809
		// (get) Token: 0x06001C52 RID: 7250 RVA: 0x000A459D File Offset: 0x000A279D
		// (set) Token: 0x06001C53 RID: 7251 RVA: 0x000A45A5 File Offset: 0x000A27A5
		[XmlIgnore]
		internal override string IdAttribute
		{
			get
			{
				return this.Id;
			}
			set
			{
				this.Id = value;
			}
		}

		// Token: 0x06001C54 RID: 7252 RVA: 0x000A45AE File Offset: 0x000A27AE
		internal void SetIsCompiled(bool isCompiled)
		{
			this.isCompiled = isCompiled;
		}

		// Token: 0x06001C55 RID: 7253 RVA: 0x000A45B7 File Offset: 0x000A27B7
		internal override void SetUnhandledAttributes(XmlAttribute[] moreAttributes)
		{
			this.moreAttributes = moreAttributes;
		}

		// Token: 0x06001C56 RID: 7254 RVA: 0x000A45C0 File Offset: 0x000A27C0
		internal override void AddAnnotation(XmlSchemaAnnotation annotation)
		{
			this.items.Add(annotation);
		}

		// Token: 0x17000712 RID: 1810
		// (get) Token: 0x06001C57 RID: 7255 RVA: 0x000A45CF File Offset: 0x000A27CF
		internal ArrayList ImportedSchemas
		{
			get
			{
				if (this.importedSchemas == null)
				{
					this.importedSchemas = new ArrayList();
				}
				return this.importedSchemas;
			}
		}

		// Token: 0x17000713 RID: 1811
		// (get) Token: 0x06001C58 RID: 7256 RVA: 0x000A45EA File Offset: 0x000A27EA
		internal ArrayList ImportedNamespaces
		{
			get
			{
				if (this.importedNamespaces == null)
				{
					this.importedNamespaces = new ArrayList();
				}
				return this.importedNamespaces;
			}
		}

		// Token: 0x06001C59 RID: 7257 RVA: 0x000A4608 File Offset: 0x000A2808
		internal void GetExternalSchemasList(IList extList, XmlSchema schema)
		{
			if (extList.Contains(schema))
			{
				return;
			}
			extList.Add(schema);
			for (int i = 0; i < schema.Includes.Count; i++)
			{
				XmlSchemaExternal xmlSchemaExternal = (XmlSchemaExternal)schema.Includes[i];
				if (xmlSchemaExternal.Schema != null)
				{
					this.GetExternalSchemasList(extList, xmlSchemaExternal.Schema);
				}
			}
		}

		// Token: 0x04000C52 RID: 3154
		private XmlSchemaForm attributeFormDefault;

		// Token: 0x04000C53 RID: 3155
		private XmlSchemaForm elementFormDefault;

		// Token: 0x04000C54 RID: 3156
		private XmlSchemaDerivationMethod blockDefault = XmlSchemaDerivationMethod.None;

		// Token: 0x04000C55 RID: 3157
		private XmlSchemaDerivationMethod finalDefault = XmlSchemaDerivationMethod.None;

		// Token: 0x04000C56 RID: 3158
		private string targetNs;

		// Token: 0x04000C57 RID: 3159
		private string version;

		// Token: 0x04000C58 RID: 3160
		private XmlSchemaObjectCollection includes = new XmlSchemaObjectCollection();

		// Token: 0x04000C59 RID: 3161
		private XmlSchemaObjectCollection items = new XmlSchemaObjectCollection();

		// Token: 0x04000C5A RID: 3162
		private string id;

		// Token: 0x04000C5B RID: 3163
		private XmlAttribute[] moreAttributes;

		// Token: 0x04000C5C RID: 3164
		private bool isCompiled;

		// Token: 0x04000C5D RID: 3165
		private bool isCompiledBySet;

		// Token: 0x04000C5E RID: 3166
		private bool isPreprocessed;

		// Token: 0x04000C5F RID: 3167
		private bool isRedefined;

		// Token: 0x04000C60 RID: 3168
		private int errorCount;

		// Token: 0x04000C61 RID: 3169
		private XmlSchemaObjectTable attributes;

		// Token: 0x04000C62 RID: 3170
		private XmlSchemaObjectTable attributeGroups = new XmlSchemaObjectTable();

		// Token: 0x04000C63 RID: 3171
		private XmlSchemaObjectTable elements = new XmlSchemaObjectTable();

		// Token: 0x04000C64 RID: 3172
		private XmlSchemaObjectTable types = new XmlSchemaObjectTable();

		// Token: 0x04000C65 RID: 3173
		private XmlSchemaObjectTable groups = new XmlSchemaObjectTable();

		// Token: 0x04000C66 RID: 3174
		private XmlSchemaObjectTable notations = new XmlSchemaObjectTable();

		// Token: 0x04000C67 RID: 3175
		private XmlSchemaObjectTable identityConstraints = new XmlSchemaObjectTable();

		// Token: 0x04000C68 RID: 3176
		private static int globalIdCounter = -1;

		// Token: 0x04000C69 RID: 3177
		private ArrayList importedSchemas;

		// Token: 0x04000C6A RID: 3178
		private ArrayList importedNamespaces;

		// Token: 0x04000C6B RID: 3179
		private int schemaId = -1;

		// Token: 0x04000C6C RID: 3180
		private Uri baseUri;

		// Token: 0x04000C6D RID: 3181
		private bool isChameleon;

		// Token: 0x04000C6E RID: 3182
		private Hashtable ids = new Hashtable();

		// Token: 0x04000C6F RID: 3183
		private XmlDocument document;
	}
}
