using System;
using System.IO;
using System.Xml.Schema;
using System.Xml.XmlConfiguration;

namespace System.Xml
{
	/// <summary>Specifies a set of features to support on the <see cref="T:System.Xml.XmlReader" /> object created by the <see cref="Overload:System.Xml.XmlReader.Create" /> method. </summary>
	// Token: 0x02000047 RID: 71
	public sealed class XmlReaderSettings
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Xml.XmlReaderSettings" /> class.</summary>
		// Token: 0x0600033C RID: 828 RVA: 0x0000B6E4 File Offset: 0x000098E4
		public XmlReaderSettings()
		{
			this.Initialize();
		}

		/// <summary>Gets or sets whether asynchronous <see cref="T:System.Xml.XmlReader" /> methods can be used on a particular <see cref="T:System.Xml.XmlReader" /> instance.</summary>
		/// <returns>true if asynchronous methods can be used; otherwise, false.</returns>
		// Token: 0x170000A5 RID: 165
		// (get) Token: 0x0600033D RID: 829 RVA: 0x0000B6F2 File Offset: 0x000098F2
		// (set) Token: 0x0600033E RID: 830 RVA: 0x0000B6FA File Offset: 0x000098FA
		public bool Async
		{
			get
			{
				return this.useAsync;
			}
			set
			{
				this.CheckReadOnly("Async");
				this.useAsync = value;
			}
		}

		/// <summary>Gets or sets the <see cref="T:System.Xml.XmlNameTable" /> used for atomized string comparisons.</summary>
		/// <returns>The <see cref="T:System.Xml.XmlNameTable" /> that stores all the atomized strings used by all <see cref="T:System.Xml.XmlReader" /> instances created using this <see cref="T:System.Xml.XmlReaderSettings" /> object.The default is null. The created <see cref="T:System.Xml.XmlReader" /> instance will use a new empty <see cref="T:System.Xml.NameTable" /> if this value is null.</returns>
		// Token: 0x170000A6 RID: 166
		// (get) Token: 0x0600033F RID: 831 RVA: 0x0000B70E File Offset: 0x0000990E
		// (set) Token: 0x06000340 RID: 832 RVA: 0x0000B716 File Offset: 0x00009916
		public XmlNameTable NameTable
		{
			get
			{
				return this.nameTable;
			}
			set
			{
				this.CheckReadOnly("NameTable");
				this.nameTable = value;
			}
		}

		// Token: 0x170000A7 RID: 167
		// (get) Token: 0x06000341 RID: 833 RVA: 0x0000B72A File Offset: 0x0000992A
		// (set) Token: 0x06000342 RID: 834 RVA: 0x0000B732 File Offset: 0x00009932
		internal bool IsXmlResolverSet { get; set; }

		/// <summary>Sets the <see cref="T:System.Xml.XmlResolver" /> used to access external documents.</summary>
		/// <returns>An <see cref="T:System.Xml.XmlResolver" /> used to access external documents. If set to null, an <see cref="T:System.Xml.XmlException" /> is thrown when the <see cref="T:System.Xml.XmlReader" /> tries to access an external resource. The default is a new <see cref="T:System.Xml.XmlUrlResolver" /> with no credentials.</returns>
		// Token: 0x170000A8 RID: 168
		// (set) Token: 0x06000343 RID: 835 RVA: 0x0000B73B File Offset: 0x0000993B
		public XmlResolver XmlResolver
		{
			set
			{
				this.CheckReadOnly("XmlResolver");
				this.xmlResolver = value;
				this.IsXmlResolverSet = true;
			}
		}

		// Token: 0x06000344 RID: 836 RVA: 0x0000B756 File Offset: 0x00009956
		internal XmlResolver GetXmlResolver()
		{
			return this.xmlResolver;
		}

		// Token: 0x06000345 RID: 837 RVA: 0x0000B75E File Offset: 0x0000995E
		internal XmlResolver GetXmlResolver_CheckConfig()
		{
			if (XmlReaderSection.ProhibitDefaultUrlResolver && !this.IsXmlResolverSet)
			{
				return null;
			}
			return this.xmlResolver;
		}

		/// <summary>Gets or sets line number offset of the <see cref="T:System.Xml.XmlReader" /> object.</summary>
		/// <returns>The line number offset. The default is 0.</returns>
		// Token: 0x170000A9 RID: 169
		// (get) Token: 0x06000346 RID: 838 RVA: 0x0000B777 File Offset: 0x00009977
		// (set) Token: 0x06000347 RID: 839 RVA: 0x0000B77F File Offset: 0x0000997F
		public int LineNumberOffset
		{
			get
			{
				return this.lineNumberOffset;
			}
			set
			{
				this.CheckReadOnly("LineNumberOffset");
				this.lineNumberOffset = value;
			}
		}

		/// <summary>Gets or sets line position offset of the <see cref="T:System.Xml.XmlReader" /> object.</summary>
		/// <returns>The line position offset. The default is 0.</returns>
		// Token: 0x170000AA RID: 170
		// (get) Token: 0x06000348 RID: 840 RVA: 0x0000B793 File Offset: 0x00009993
		// (set) Token: 0x06000349 RID: 841 RVA: 0x0000B79B File Offset: 0x0000999B
		public int LinePositionOffset
		{
			get
			{
				return this.linePositionOffset;
			}
			set
			{
				this.CheckReadOnly("LinePositionOffset");
				this.linePositionOffset = value;
			}
		}

		/// <summary>Gets or sets the level of conformance which the <see cref="T:System.Xml.XmlReader" /> will comply.</summary>
		/// <returns>One of the <see cref="T:System.Xml.ConformanceLevel" /> values that specifies the level of conformance which the <see cref="T:System.Xml.XmlReader" /> will comply. The default is ConformanceLevel.Document.</returns>
		// Token: 0x170000AB RID: 171
		// (get) Token: 0x0600034A RID: 842 RVA: 0x0000B7AF File Offset: 0x000099AF
		// (set) Token: 0x0600034B RID: 843 RVA: 0x0000B7B7 File Offset: 0x000099B7
		public ConformanceLevel ConformanceLevel
		{
			get
			{
				return this.conformanceLevel;
			}
			set
			{
				this.CheckReadOnly("ConformanceLevel");
				if (value > ConformanceLevel.Document)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				this.conformanceLevel = value;
			}
		}

		/// <summary>Gets or sets a value indicating whether to do character checking.</summary>
		/// <returns>true to do character checking; otherwise false. The default is true.NoteIf the <see cref="T:System.Xml.XmlReader" /> is processing text data, it always checks that the XML names and text content are valid, regardless of the property setting. Setting <see cref="P:System.Xml.XmlReaderSettings.CheckCharacters" /> to false turns off character checking for character entity references.</returns>
		// Token: 0x170000AC RID: 172
		// (get) Token: 0x0600034C RID: 844 RVA: 0x0000B7DA File Offset: 0x000099DA
		// (set) Token: 0x0600034D RID: 845 RVA: 0x0000B7E2 File Offset: 0x000099E2
		public bool CheckCharacters
		{
			get
			{
				return this.checkCharacters;
			}
			set
			{
				this.CheckReadOnly("CheckCharacters");
				this.checkCharacters = value;
			}
		}

		/// <summary>Gets or sets a value indicating the maximum allowable number of characters XML document. A zero (0) value means no limits on the size of the XML document. A non-zero value specifies the maximum size, in characters.</summary>
		/// <returns>The maximum allowable number of characters in an XML document. The default is 0.</returns>
		// Token: 0x170000AD RID: 173
		// (get) Token: 0x0600034E RID: 846 RVA: 0x0000B7F6 File Offset: 0x000099F6
		// (set) Token: 0x0600034F RID: 847 RVA: 0x0000B7FE File Offset: 0x000099FE
		public long MaxCharactersInDocument
		{
			get
			{
				return this.maxCharactersInDocument;
			}
			set
			{
				this.CheckReadOnly("MaxCharactersInDocument");
				if (value < 0L)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				this.maxCharactersInDocument = value;
			}
		}

		/// <summary>Gets or sets a value indicating the maximum allowable number of characters in a document that result from expanding entities.</summary>
		/// <returns>The maximum allowable number of characters from expanded entities. The default is 0.</returns>
		// Token: 0x170000AE RID: 174
		// (get) Token: 0x06000350 RID: 848 RVA: 0x0000B822 File Offset: 0x00009A22
		// (set) Token: 0x06000351 RID: 849 RVA: 0x0000B82A File Offset: 0x00009A2A
		public long MaxCharactersFromEntities
		{
			get
			{
				return this.maxCharactersFromEntities;
			}
			set
			{
				this.CheckReadOnly("MaxCharactersFromEntities");
				if (value < 0L)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				this.maxCharactersFromEntities = value;
			}
		}

		/// <summary>Gets or sets a value indicating whether to ignore insignificant white space.</summary>
		/// <returns>true to ignore white space; otherwise false. The default is false.</returns>
		// Token: 0x170000AF RID: 175
		// (get) Token: 0x06000352 RID: 850 RVA: 0x0000B84E File Offset: 0x00009A4E
		// (set) Token: 0x06000353 RID: 851 RVA: 0x0000B856 File Offset: 0x00009A56
		public bool IgnoreWhitespace
		{
			get
			{
				return this.ignoreWhitespace;
			}
			set
			{
				this.CheckReadOnly("IgnoreWhitespace");
				this.ignoreWhitespace = value;
			}
		}

		/// <summary>Gets or sets a value indicating whether to ignore processing instructions.</summary>
		/// <returns>true to ignore processing instructions; otherwise false. The default is false.</returns>
		// Token: 0x170000B0 RID: 176
		// (get) Token: 0x06000354 RID: 852 RVA: 0x0000B86A File Offset: 0x00009A6A
		// (set) Token: 0x06000355 RID: 853 RVA: 0x0000B872 File Offset: 0x00009A72
		public bool IgnoreProcessingInstructions
		{
			get
			{
				return this.ignorePIs;
			}
			set
			{
				this.CheckReadOnly("IgnoreProcessingInstructions");
				this.ignorePIs = value;
			}
		}

		/// <summary>Gets or sets a value indicating whether to ignore comments.</summary>
		/// <returns>true to ignore comments; otherwise false. The default is false.</returns>
		// Token: 0x170000B1 RID: 177
		// (get) Token: 0x06000356 RID: 854 RVA: 0x0000B886 File Offset: 0x00009A86
		// (set) Token: 0x06000357 RID: 855 RVA: 0x0000B88E File Offset: 0x00009A8E
		public bool IgnoreComments
		{
			get
			{
				return this.ignoreComments;
			}
			set
			{
				this.CheckReadOnly("IgnoreComments");
				this.ignoreComments = value;
			}
		}

		/// <summary>Gets or sets a value that determines the processing of DTDs.</summary>
		/// <returns>One of the values of the <see cref="T:System.Xml.DtdProcessing" /> enumeration that determines the processing of DTDs.</returns>
		// Token: 0x170000B2 RID: 178
		// (get) Token: 0x06000358 RID: 856 RVA: 0x0000B8A2 File Offset: 0x00009AA2
		// (set) Token: 0x06000359 RID: 857 RVA: 0x0000B8AA File Offset: 0x00009AAA
		public DtdProcessing DtdProcessing
		{
			get
			{
				return this.dtdProcessing;
			}
			set
			{
				this.CheckReadOnly("DtdProcessing");
				if (value > DtdProcessing.Parse)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				this.dtdProcessing = value;
			}
		}

		/// <summary>Gets or sets a value indicating whether the underlying stream or <see cref="T:System.IO.TextReader" /> should be closed when the reader is closed.</summary>
		/// <returns>true to close the underlying stream or <see cref="T:System.IO.TextReader" /> when the reader is closed; otherwise false. The default is false.</returns>
		// Token: 0x170000B3 RID: 179
		// (get) Token: 0x0600035A RID: 858 RVA: 0x0000B8CD File Offset: 0x00009ACD
		// (set) Token: 0x0600035B RID: 859 RVA: 0x0000B8D5 File Offset: 0x00009AD5
		public bool CloseInput
		{
			get
			{
				return this.closeInput;
			}
			set
			{
				this.CheckReadOnly("CloseInput");
				this.closeInput = value;
			}
		}

		/// <summary>Gets or sets a value indicating whether the <see cref="T:System.Xml.XmlReader" /> will perform validation or type assignment when reading.</summary>
		/// <returns>One of the <see cref="T:System.Xml.ValidationType" /> values that indicates whether XmlReader will perform validation or type assignment when reading. The default is ValidationType.None.</returns>
		// Token: 0x170000B4 RID: 180
		// (get) Token: 0x0600035C RID: 860 RVA: 0x0000B8E9 File Offset: 0x00009AE9
		// (set) Token: 0x0600035D RID: 861 RVA: 0x0000B8F1 File Offset: 0x00009AF1
		public ValidationType ValidationType
		{
			get
			{
				return this.validationType;
			}
			set
			{
				this.CheckReadOnly("ValidationType");
				if (value > ValidationType.Schema)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				this.validationType = value;
			}
		}

		/// <summary>Gets or sets a value indicating the schema validation settings. This setting applies to schema validating <see cref="T:System.Xml.XmlReader" /> objects (<see cref="P:System.Xml.XmlReaderSettings.ValidationType" /> property set to ValidationType.Schema).</summary>
		/// <returns>A set of <see cref="T:System.Xml.Schema.XmlSchemaValidationFlags" /> values. <see cref="F:System.Xml.Schema.XmlSchemaValidationFlags.ProcessIdentityConstraints" /> and <see cref="F:System.Xml.Schema.XmlSchemaValidationFlags.AllowXmlAttributes" /> are enabled by default. <see cref="F:System.Xml.Schema.XmlSchemaValidationFlags.ProcessInlineSchema" />, <see cref="F:System.Xml.Schema.XmlSchemaValidationFlags.ProcessSchemaLocation" />, and <see cref="F:System.Xml.Schema.XmlSchemaValidationFlags.ReportValidationWarnings" /> are disabled by default.</returns>
		// Token: 0x170000B5 RID: 181
		// (get) Token: 0x0600035E RID: 862 RVA: 0x0000B914 File Offset: 0x00009B14
		// (set) Token: 0x0600035F RID: 863 RVA: 0x0000B91C File Offset: 0x00009B1C
		public XmlSchemaValidationFlags ValidationFlags
		{
			get
			{
				return this.validationFlags;
			}
			set
			{
				this.CheckReadOnly("ValidationFlags");
				if (value > (XmlSchemaValidationFlags.ProcessInlineSchema | XmlSchemaValidationFlags.ProcessSchemaLocation | XmlSchemaValidationFlags.ReportValidationWarnings | XmlSchemaValidationFlags.ProcessIdentityConstraints | XmlSchemaValidationFlags.AllowXmlAttributes))
				{
					throw new ArgumentOutOfRangeException("value");
				}
				this.validationFlags = value;
			}
		}

		/// <summary>Gets or sets the <see cref="T:System.Xml.Schema.XmlSchemaSet" /> to use when performing schema validation.</summary>
		/// <returns>The <see cref="T:System.Xml.Schema.XmlSchemaSet" /> to use when performing schema validation. The default is an empty <see cref="T:System.Xml.Schema.XmlSchemaSet" /> object.</returns>
		// Token: 0x170000B6 RID: 182
		// (get) Token: 0x06000360 RID: 864 RVA: 0x0000B940 File Offset: 0x00009B40
		// (set) Token: 0x06000361 RID: 865 RVA: 0x0000B95B File Offset: 0x00009B5B
		public XmlSchemaSet Schemas
		{
			get
			{
				if (this.schemas == null)
				{
					this.schemas = new XmlSchemaSet();
				}
				return this.schemas;
			}
			set
			{
				this.CheckReadOnly("Schemas");
				this.schemas = value;
			}
		}

		/// <summary>Creates a copy of the <see cref="T:System.Xml.XmlReaderSettings" /> instance.</summary>
		/// <returns>The cloned <see cref="T:System.Xml.XmlReaderSettings" /> object.</returns>
		// Token: 0x06000362 RID: 866 RVA: 0x0000B96F File Offset: 0x00009B6F
		public XmlReaderSettings Clone()
		{
			XmlReaderSettings xmlReaderSettings = base.MemberwiseClone() as XmlReaderSettings;
			xmlReaderSettings.ReadOnly = false;
			return xmlReaderSettings;
		}

		// Token: 0x06000363 RID: 867 RVA: 0x0000B983 File Offset: 0x00009B83
		internal ValidationEventHandler GetEventHandler()
		{
			return this.valEventHandler;
		}

		// Token: 0x06000364 RID: 868 RVA: 0x0000B98C File Offset: 0x00009B8C
		internal XmlReader CreateReader(Stream input, Uri baseUri, string baseUriString, XmlParserContext inputContext)
		{
			if (input == null)
			{
				throw new ArgumentNullException("input");
			}
			if (baseUriString == null)
			{
				if (baseUri == null)
				{
					baseUriString = string.Empty;
				}
				else
				{
					baseUriString = baseUri.ToString();
				}
			}
			XmlReader xmlReader = new XmlTextReaderImpl(input, null, 0, this, baseUri, baseUriString, inputContext, this.closeInput);
			if (this.ValidationType != ValidationType.None)
			{
				xmlReader = this.AddValidation(xmlReader);
			}
			if (this.useAsync)
			{
				xmlReader = XmlAsyncCheckReader.CreateAsyncCheckWrapper(xmlReader);
			}
			return xmlReader;
		}

		// Token: 0x06000365 RID: 869 RVA: 0x0000B9F8 File Offset: 0x00009BF8
		internal XmlReader CreateReader(TextReader input, string baseUriString, XmlParserContext inputContext)
		{
			if (input == null)
			{
				throw new ArgumentNullException("input");
			}
			if (baseUriString == null)
			{
				baseUriString = string.Empty;
			}
			XmlReader xmlReader = new XmlTextReaderImpl(input, this, baseUriString, inputContext);
			if (this.ValidationType != ValidationType.None)
			{
				xmlReader = this.AddValidation(xmlReader);
			}
			if (this.useAsync)
			{
				xmlReader = XmlAsyncCheckReader.CreateAsyncCheckWrapper(xmlReader);
			}
			return xmlReader;
		}

		// Token: 0x170000B7 RID: 183
		// (set) Token: 0x06000366 RID: 870 RVA: 0x0000BA47 File Offset: 0x00009C47
		internal bool ReadOnly
		{
			set
			{
				this.isReadOnly = value;
			}
		}

		// Token: 0x06000367 RID: 871 RVA: 0x0000BA50 File Offset: 0x00009C50
		private void CheckReadOnly(string propertyName)
		{
			if (this.isReadOnly)
			{
				throw new XmlException("The '{0}' property is read only and cannot be set.", base.GetType().Name + "." + propertyName);
			}
		}

		// Token: 0x06000368 RID: 872 RVA: 0x0000BA7B File Offset: 0x00009C7B
		private void Initialize()
		{
			this.Initialize(null);
		}

		// Token: 0x06000369 RID: 873 RVA: 0x0000BA84 File Offset: 0x00009C84
		private void Initialize(XmlResolver resolver)
		{
			this.nameTable = null;
			if (!XmlReaderSettings.EnableLegacyXmlSettings())
			{
				this.xmlResolver = resolver;
				this.maxCharactersFromEntities = 10000000L;
			}
			else
			{
				this.xmlResolver = ((resolver == null) ? XmlReaderSettings.CreateDefaultResolver() : resolver);
				this.maxCharactersFromEntities = 0L;
			}
			this.lineNumberOffset = 0;
			this.linePositionOffset = 0;
			this.checkCharacters = true;
			this.conformanceLevel = ConformanceLevel.Document;
			this.ignoreWhitespace = false;
			this.ignorePIs = false;
			this.ignoreComments = false;
			this.dtdProcessing = DtdProcessing.Prohibit;
			this.closeInput = false;
			this.maxCharactersInDocument = 0L;
			this.schemas = null;
			this.validationType = ValidationType.None;
			this.validationFlags = XmlSchemaValidationFlags.ProcessIdentityConstraints;
			this.validationFlags |= XmlSchemaValidationFlags.AllowXmlAttributes;
			this.useAsync = false;
			this.isReadOnly = false;
			this.IsXmlResolverSet = false;
		}

		// Token: 0x0600036A RID: 874 RVA: 0x0000BB4D File Offset: 0x00009D4D
		private static XmlResolver CreateDefaultResolver()
		{
			return new XmlUrlResolver();
		}

		// Token: 0x0600036B RID: 875 RVA: 0x0000BB54 File Offset: 0x00009D54
		internal XmlReader AddValidation(XmlReader reader)
		{
			if (this.validationType == ValidationType.Schema)
			{
				XmlResolver xmlResolver = this.GetXmlResolver_CheckConfig();
				if (xmlResolver == null && !this.IsXmlResolverSet && !XmlReaderSettings.EnableLegacyXmlSettings())
				{
					xmlResolver = new XmlUrlResolver();
				}
				reader = new XsdValidatingReader(reader, xmlResolver, this);
			}
			else if (this.validationType == ValidationType.DTD)
			{
				reader = this.CreateDtdValidatingReader(reader);
			}
			return reader;
		}

		// Token: 0x0600036C RID: 876 RVA: 0x0000BBA8 File Offset: 0x00009DA8
		private XmlValidatingReaderImpl CreateDtdValidatingReader(XmlReader baseReader)
		{
			return new XmlValidatingReaderImpl(baseReader, this.GetEventHandler(), (this.ValidationFlags & XmlSchemaValidationFlags.ProcessIdentityConstraints) > XmlSchemaValidationFlags.None);
		}

		// Token: 0x0600036D RID: 877 RVA: 0x0000BBC4 File Offset: 0x00009DC4
		internal static bool EnableLegacyXmlSettings()
		{
			if (XmlReaderSettings.s_enableLegacyXmlSettings != null)
			{
				return XmlReaderSettings.s_enableLegacyXmlSettings.Value;
			}
			if (!BinaryCompatibility.TargetsAtLeast_Desktop_V4_5_2)
			{
				XmlReaderSettings.s_enableLegacyXmlSettings = new bool?(true);
				return XmlReaderSettings.s_enableLegacyXmlSettings.Value;
			}
			XmlReaderSettings.s_enableLegacyXmlSettings = new bool?(false);
			return XmlReaderSettings.s_enableLegacyXmlSettings.Value;
		}

		// Token: 0x04000110 RID: 272
		private bool useAsync;

		// Token: 0x04000111 RID: 273
		private XmlNameTable nameTable;

		// Token: 0x04000112 RID: 274
		private XmlResolver xmlResolver;

		// Token: 0x04000113 RID: 275
		private int lineNumberOffset;

		// Token: 0x04000114 RID: 276
		private int linePositionOffset;

		// Token: 0x04000115 RID: 277
		private ConformanceLevel conformanceLevel;

		// Token: 0x04000116 RID: 278
		private bool checkCharacters;

		// Token: 0x04000117 RID: 279
		private long maxCharactersInDocument;

		// Token: 0x04000118 RID: 280
		private long maxCharactersFromEntities;

		// Token: 0x04000119 RID: 281
		private bool ignoreWhitespace;

		// Token: 0x0400011A RID: 282
		private bool ignorePIs;

		// Token: 0x0400011B RID: 283
		private bool ignoreComments;

		// Token: 0x0400011C RID: 284
		private DtdProcessing dtdProcessing;

		// Token: 0x0400011D RID: 285
		private ValidationType validationType;

		// Token: 0x0400011E RID: 286
		private XmlSchemaValidationFlags validationFlags;

		// Token: 0x0400011F RID: 287
		private XmlSchemaSet schemas;

		// Token: 0x04000120 RID: 288
		private ValidationEventHandler valEventHandler;

		// Token: 0x04000121 RID: 289
		private bool closeInput;

		// Token: 0x04000122 RID: 290
		private bool isReadOnly;

		// Token: 0x04000124 RID: 292
		private static bool? s_enableLegacyXmlSettings;
	}
}
