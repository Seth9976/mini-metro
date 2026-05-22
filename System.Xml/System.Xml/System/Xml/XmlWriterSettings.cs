using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace System.Xml
{
	/// <summary>Specifies a set of features to support on the <see cref="T:System.Xml.XmlWriter" /> object created by the <see cref="Overload:System.Xml.XmlWriter.Create" /> method.</summary>
	// Token: 0x0200007E RID: 126
	public sealed class XmlWriterSettings
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Xml.XmlWriterSettings" /> class.</summary>
		// Token: 0x060006FE RID: 1790 RVA: 0x0002193D File Offset: 0x0001FB3D
		public XmlWriterSettings()
		{
			this.Initialize();
		}

		/// <summary>Gets or sets a value that indicates whether asynchronous <see cref="T:System.Xml.XmlWriter" /> methods can be used on a particular <see cref="T:System.Xml.XmlWriter" /> instance.</summary>
		/// <returns>true if asynchronous methods can be used; otherwise, false.</returns>
		// Token: 0x1700019A RID: 410
		// (get) Token: 0x060006FF RID: 1791 RVA: 0x00021956 File Offset: 0x0001FB56
		public bool Async
		{
			get
			{
				return this.useAsync;
			}
		}

		/// <summary>Gets or sets the type of text encoding to use.</summary>
		/// <returns>The text encoding to use. The default is Encoding.UTF8.</returns>
		// Token: 0x1700019B RID: 411
		// (get) Token: 0x06000700 RID: 1792 RVA: 0x0002195E File Offset: 0x0001FB5E
		public Encoding Encoding
		{
			get
			{
				return this.encoding;
			}
		}

		/// <summary>Gets or sets a value indicating whether to omit an XML declaration.</summary>
		/// <returns>true to omit the XML declaration; otherwise, false. The default is false, an XML declaration is written.</returns>
		// Token: 0x1700019C RID: 412
		// (get) Token: 0x06000701 RID: 1793 RVA: 0x00021966 File Offset: 0x0001FB66
		// (set) Token: 0x06000702 RID: 1794 RVA: 0x0002196E File Offset: 0x0001FB6E
		public bool OmitXmlDeclaration
		{
			get
			{
				return this.omitXmlDecl;
			}
			set
			{
				this.CheckReadOnly("OmitXmlDeclaration");
				this.omitXmlDecl = value;
			}
		}

		/// <summary>Gets or sets a value indicating whether to normalize line breaks in the output.</summary>
		/// <returns>One of the <see cref="T:System.Xml.NewLineHandling" /> values. The default is <see cref="F:System.Xml.NewLineHandling.Replace" />.</returns>
		// Token: 0x1700019D RID: 413
		// (get) Token: 0x06000703 RID: 1795 RVA: 0x00021982 File Offset: 0x0001FB82
		public NewLineHandling NewLineHandling
		{
			get
			{
				return this.newLineHandling;
			}
		}

		/// <summary>Gets or sets the character string to use for line breaks.</summary>
		/// <returns>The character string to use for line breaks. This can be set to any string value. However, to ensure valid XML, you should specify only valid white space characters, such as space characters, tabs, carriage returns, or line feeds. The default is \r\n (carriage return, new line).</returns>
		/// <exception cref="T:System.ArgumentNullException">The value assigned to the <see cref="P:System.Xml.XmlWriterSettings.NewLineChars" /> is null.</exception>
		// Token: 0x1700019E RID: 414
		// (get) Token: 0x06000704 RID: 1796 RVA: 0x0002198A File Offset: 0x0001FB8A
		public string NewLineChars
		{
			get
			{
				return this.newLineChars;
			}
		}

		/// <summary>Gets or sets a value indicating whether to indent elements.</summary>
		/// <returns>true to write individual elements on new lines and indent; otherwise, false. The default is false.</returns>
		// Token: 0x1700019F RID: 415
		// (get) Token: 0x06000705 RID: 1797 RVA: 0x00021992 File Offset: 0x0001FB92
		// (set) Token: 0x06000706 RID: 1798 RVA: 0x0002199D File Offset: 0x0001FB9D
		public bool Indent
		{
			get
			{
				return this.indent == TriState.True;
			}
			set
			{
				this.CheckReadOnly("Indent");
				this.indent = (value ? TriState.True : TriState.False);
			}
		}

		/// <summary>Gets or sets the character string to use when indenting. This setting is used when the <see cref="P:System.Xml.XmlWriterSettings.Indent" /> property is set to true.</summary>
		/// <returns>The character string to use when indenting. This can be set to any string value. However, to ensure valid XML, you should specify only valid white space characters, such as space characters, tabs, carriage returns, or line feeds. The default is two spaces.</returns>
		/// <exception cref="T:System.ArgumentNullException">The value assigned to the <see cref="P:System.Xml.XmlWriterSettings.IndentChars" /> is null.</exception>
		// Token: 0x170001A0 RID: 416
		// (get) Token: 0x06000707 RID: 1799 RVA: 0x000219B7 File Offset: 0x0001FBB7
		public string IndentChars
		{
			get
			{
				return this.indentChars;
			}
		}

		/// <summary>Gets or sets a value indicating whether to write attributes on a new line.</summary>
		/// <returns>true to write attributes on individual lines; otherwise, false. The default is false.NoteThis setting has no effect when the <see cref="P:System.Xml.XmlWriterSettings.Indent" /> property value is false.When <see cref="P:System.Xml.XmlWriterSettings.NewLineOnAttributes" /> is set to true, each attribute is pre-pended with a new line and one extra level of indentation.</returns>
		// Token: 0x170001A1 RID: 417
		// (get) Token: 0x06000708 RID: 1800 RVA: 0x000219BF File Offset: 0x0001FBBF
		public bool NewLineOnAttributes
		{
			get
			{
				return this.newLineOnAttributes;
			}
		}

		/// <summary>Gets or sets a value indicating whether the <see cref="T:System.Xml.XmlWriter" /> should also close the underlying stream or <see cref="T:System.IO.TextWriter" /> when the <see cref="M:System.Xml.XmlWriter.Close" /> method is called.</summary>
		/// <returns>true to also close the underlying stream or <see cref="T:System.IO.TextWriter" />; otherwise, false. The default is false.</returns>
		// Token: 0x170001A2 RID: 418
		// (get) Token: 0x06000709 RID: 1801 RVA: 0x000219C7 File Offset: 0x0001FBC7
		public bool CloseOutput
		{
			get
			{
				return this.closeOutput;
			}
		}

		/// <summary>Gets or sets the level of conformance which the <see cref="T:System.Xml.XmlWriter" /> complies with.</summary>
		/// <returns>One of the <see cref="T:System.Xml.ConformanceLevel" /> values. The default is ConformanceLevel.Document.</returns>
		// Token: 0x170001A3 RID: 419
		// (get) Token: 0x0600070A RID: 1802 RVA: 0x000219CF File Offset: 0x0001FBCF
		public ConformanceLevel ConformanceLevel
		{
			get
			{
				return this.conformanceLevel;
			}
		}

		/// <summary>Gets or sets a value indicating whether to do character checking.</summary>
		/// <returns>true to do character checking; otherwise, false. The default is true.</returns>
		// Token: 0x170001A4 RID: 420
		// (get) Token: 0x0600070B RID: 1803 RVA: 0x000219D7 File Offset: 0x0001FBD7
		public bool CheckCharacters
		{
			get
			{
				return this.checkCharacters;
			}
		}

		/// <summary>Gets or sets a value that indicates whether the <see cref="T:System.Xml.XmlWriter" /> should remove duplicate namespace declarations when writing XML content. The default behavior is for the writer to output all namespace declarations that are present in the writer's namespace resolver.</summary>
		/// <returns>The <see cref="T:System.Xml.NamespaceHandling" /> enumeration used to specify whether to remove duplicate namespace declarations in the <see cref="T:System.Xml.XmlWriter" />.</returns>
		// Token: 0x170001A5 RID: 421
		// (get) Token: 0x0600070C RID: 1804 RVA: 0x000219DF File Offset: 0x0001FBDF
		public NamespaceHandling NamespaceHandling
		{
			get
			{
				return this.namespaceHandling;
			}
		}

		/// <summary>Gets or sets a value that indicates whether the <see cref="T:System.Xml.XmlWriter" /> will add closing tags to all unclosed element tags when the <see cref="M:System.Xml.XmlWriter.Close" /> method is called.</summary>
		/// <returns>true if all unclosed element tags will be closed out; otherwise, false. The default value is true. </returns>
		// Token: 0x170001A6 RID: 422
		// (get) Token: 0x0600070D RID: 1805 RVA: 0x000219E7 File Offset: 0x0001FBE7
		public bool WriteEndDocumentOnClose
		{
			get
			{
				return this.writeEndDocumentOnClose;
			}
		}

		/// <summary>Gets the method used to serialize the <see cref="T:System.Xml.XmlWriter" /> output.</summary>
		/// <returns>One of the <see cref="T:System.Xml.XmlOutputMethod" /> values. The default is <see cref="F:System.Xml.XmlOutputMethod.Xml" />.</returns>
		// Token: 0x170001A7 RID: 423
		// (get) Token: 0x0600070E RID: 1806 RVA: 0x000219EF File Offset: 0x0001FBEF
		// (set) Token: 0x0600070F RID: 1807 RVA: 0x000219F7 File Offset: 0x0001FBF7
		public XmlOutputMethod OutputMethod
		{
			get
			{
				return this.outputMethod;
			}
			internal set
			{
				this.outputMethod = value;
			}
		}

		/// <summary>Creates a copy of the <see cref="T:System.Xml.XmlWriterSettings" /> instance.</summary>
		/// <returns>The cloned <see cref="T:System.Xml.XmlWriterSettings" /> object.</returns>
		// Token: 0x06000710 RID: 1808 RVA: 0x00021A00 File Offset: 0x0001FC00
		public XmlWriterSettings Clone()
		{
			XmlWriterSettings xmlWriterSettings = base.MemberwiseClone() as XmlWriterSettings;
			xmlWriterSettings.cdataSections = new List<XmlQualifiedName>(this.cdataSections);
			xmlWriterSettings.isReadOnly = false;
			return xmlWriterSettings;
		}

		// Token: 0x170001A8 RID: 424
		// (get) Token: 0x06000711 RID: 1809 RVA: 0x00021A25 File Offset: 0x0001FC25
		internal List<XmlQualifiedName> CDataSectionElements
		{
			get
			{
				return this.cdataSections;
			}
		}

		/// <summary>Gets or sets a value that indicates whether the <see cref="T:System.Xml.XmlWriter" /> do not escape URI attributes.</summary>
		/// <returns>true if the <see cref="T:System.Xml.XmlWriter" /> do not escape URI attributes; otherwise, false.</returns>
		// Token: 0x170001A9 RID: 425
		// (get) Token: 0x06000712 RID: 1810 RVA: 0x00021A2D File Offset: 0x0001FC2D
		public bool DoNotEscapeUriAttributes
		{
			get
			{
				return this.doNotEscapeUriAttributes;
			}
		}

		// Token: 0x170001AA RID: 426
		// (get) Token: 0x06000713 RID: 1811 RVA: 0x00021A35 File Offset: 0x0001FC35
		internal bool MergeCDataSections
		{
			get
			{
				return this.mergeCDataSections;
			}
		}

		// Token: 0x170001AB RID: 427
		// (get) Token: 0x06000714 RID: 1812 RVA: 0x00021A3D File Offset: 0x0001FC3D
		internal string MediaType
		{
			get
			{
				return this.mediaType;
			}
		}

		// Token: 0x170001AC RID: 428
		// (get) Token: 0x06000715 RID: 1813 RVA: 0x00021A45 File Offset: 0x0001FC45
		internal string DocTypeSystem
		{
			get
			{
				return this.docTypeSystem;
			}
		}

		// Token: 0x170001AD RID: 429
		// (get) Token: 0x06000716 RID: 1814 RVA: 0x00021A4D File Offset: 0x0001FC4D
		internal string DocTypePublic
		{
			get
			{
				return this.docTypePublic;
			}
		}

		// Token: 0x170001AE RID: 430
		// (get) Token: 0x06000717 RID: 1815 RVA: 0x00021A55 File Offset: 0x0001FC55
		internal XmlStandalone Standalone
		{
			get
			{
				return this.standalone;
			}
		}

		// Token: 0x170001AF RID: 431
		// (get) Token: 0x06000718 RID: 1816 RVA: 0x00021A5D File Offset: 0x0001FC5D
		internal bool AutoXmlDeclaration
		{
			get
			{
				return this.autoXmlDecl;
			}
		}

		// Token: 0x170001B0 RID: 432
		// (get) Token: 0x06000719 RID: 1817 RVA: 0x00021A65 File Offset: 0x0001FC65
		internal TriState IndentInternal
		{
			get
			{
				return this.indent;
			}
		}

		// Token: 0x170001B1 RID: 433
		// (get) Token: 0x0600071A RID: 1818 RVA: 0x00021A6D File Offset: 0x0001FC6D
		internal bool IsQuerySpecific
		{
			get
			{
				return this.cdataSections.Count != 0 || this.docTypePublic != null || this.docTypeSystem != null || this.standalone == XmlStandalone.Yes;
			}
		}

		// Token: 0x0600071B RID: 1819 RVA: 0x00021A98 File Offset: 0x0001FC98
		internal XmlWriter CreateWriter(Stream output)
		{
			if (output == null)
			{
				throw new ArgumentNullException("output");
			}
			XmlWriter xmlWriter;
			if (this.Encoding.WebName == "utf-8")
			{
				switch (this.OutputMethod)
				{
				case XmlOutputMethod.Xml:
					if (this.Indent)
					{
						xmlWriter = new XmlUtf8RawTextWriterIndent(output, this);
					}
					else
					{
						xmlWriter = new XmlUtf8RawTextWriter(output, this);
					}
					break;
				case XmlOutputMethod.Html:
					if (this.Indent)
					{
						xmlWriter = new HtmlUtf8RawTextWriterIndent(output, this);
					}
					else
					{
						xmlWriter = new HtmlUtf8RawTextWriter(output, this);
					}
					break;
				case XmlOutputMethod.Text:
					xmlWriter = new TextUtf8RawTextWriter(output, this);
					break;
				case XmlOutputMethod.AutoDetect:
					xmlWriter = new XmlAutoDetectWriter(output, this);
					break;
				default:
					return null;
				}
			}
			else
			{
				switch (this.OutputMethod)
				{
				case XmlOutputMethod.Xml:
					if (this.Indent)
					{
						xmlWriter = new XmlEncodedRawTextWriterIndent(output, this);
					}
					else
					{
						xmlWriter = new XmlEncodedRawTextWriter(output, this);
					}
					break;
				case XmlOutputMethod.Html:
					if (this.Indent)
					{
						xmlWriter = new HtmlEncodedRawTextWriterIndent(output, this);
					}
					else
					{
						xmlWriter = new HtmlEncodedRawTextWriter(output, this);
					}
					break;
				case XmlOutputMethod.Text:
					xmlWriter = new TextEncodedRawTextWriter(output, this);
					break;
				case XmlOutputMethod.AutoDetect:
					xmlWriter = new XmlAutoDetectWriter(output, this);
					break;
				default:
					return null;
				}
			}
			if (this.OutputMethod != XmlOutputMethod.AutoDetect && this.IsQuerySpecific)
			{
				xmlWriter = new QueryOutputWriter((XmlRawWriter)xmlWriter, this);
			}
			xmlWriter = new XmlWellFormedWriter(xmlWriter, this);
			if (this.useAsync)
			{
				xmlWriter = new XmlAsyncCheckWriter(xmlWriter);
			}
			return xmlWriter;
		}

		// Token: 0x0600071C RID: 1820 RVA: 0x00021BE8 File Offset: 0x0001FDE8
		internal XmlWriter CreateWriter(TextWriter output)
		{
			if (output == null)
			{
				throw new ArgumentNullException("output");
			}
			XmlWriter xmlWriter;
			switch (this.OutputMethod)
			{
			case XmlOutputMethod.Xml:
				if (this.Indent)
				{
					xmlWriter = new XmlEncodedRawTextWriterIndent(output, this);
				}
				else
				{
					xmlWriter = new XmlEncodedRawTextWriter(output, this);
				}
				break;
			case XmlOutputMethod.Html:
				if (this.Indent)
				{
					xmlWriter = new HtmlEncodedRawTextWriterIndent(output, this);
				}
				else
				{
					xmlWriter = new HtmlEncodedRawTextWriter(output, this);
				}
				break;
			case XmlOutputMethod.Text:
				xmlWriter = new TextEncodedRawTextWriter(output, this);
				break;
			case XmlOutputMethod.AutoDetect:
				xmlWriter = new XmlAutoDetectWriter(output, this);
				break;
			default:
				return null;
			}
			if (this.OutputMethod != XmlOutputMethod.AutoDetect && this.IsQuerySpecific)
			{
				xmlWriter = new QueryOutputWriter((XmlRawWriter)xmlWriter, this);
			}
			xmlWriter = new XmlWellFormedWriter(xmlWriter, this);
			if (this.useAsync)
			{
				xmlWriter = new XmlAsyncCheckWriter(xmlWriter);
			}
			return xmlWriter;
		}

		// Token: 0x170001B2 RID: 434
		// (set) Token: 0x0600071D RID: 1821 RVA: 0x00021CA6 File Offset: 0x0001FEA6
		internal bool ReadOnly
		{
			set
			{
				this.isReadOnly = value;
			}
		}

		// Token: 0x0600071E RID: 1822 RVA: 0x00021CAF File Offset: 0x0001FEAF
		private void CheckReadOnly(string propertyName)
		{
			if (this.isReadOnly)
			{
				throw new XmlException("The '{0}' property is read only and cannot be set.", base.GetType().Name + "." + propertyName);
			}
		}

		// Token: 0x0600071F RID: 1823 RVA: 0x00021CDC File Offset: 0x0001FEDC
		private void Initialize()
		{
			this.encoding = Encoding.UTF8;
			this.omitXmlDecl = false;
			this.newLineHandling = NewLineHandling.Replace;
			this.newLineChars = Environment.NewLine;
			this.indent = TriState.Unknown;
			this.indentChars = "  ";
			this.newLineOnAttributes = false;
			this.closeOutput = false;
			this.namespaceHandling = NamespaceHandling.Default;
			this.conformanceLevel = ConformanceLevel.Document;
			this.checkCharacters = true;
			this.writeEndDocumentOnClose = true;
			this.outputMethod = XmlOutputMethod.Xml;
			this.cdataSections.Clear();
			this.mergeCDataSections = false;
			this.mediaType = null;
			this.docTypeSystem = null;
			this.docTypePublic = null;
			this.standalone = XmlStandalone.Omit;
			this.doNotEscapeUriAttributes = false;
			this.useAsync = false;
			this.isReadOnly = false;
		}

		// Token: 0x04000335 RID: 821
		private bool useAsync;

		// Token: 0x04000336 RID: 822
		private Encoding encoding;

		// Token: 0x04000337 RID: 823
		private bool omitXmlDecl;

		// Token: 0x04000338 RID: 824
		private NewLineHandling newLineHandling;

		// Token: 0x04000339 RID: 825
		private string newLineChars;

		// Token: 0x0400033A RID: 826
		private TriState indent;

		// Token: 0x0400033B RID: 827
		private string indentChars;

		// Token: 0x0400033C RID: 828
		private bool newLineOnAttributes;

		// Token: 0x0400033D RID: 829
		private bool closeOutput;

		// Token: 0x0400033E RID: 830
		private NamespaceHandling namespaceHandling;

		// Token: 0x0400033F RID: 831
		private ConformanceLevel conformanceLevel;

		// Token: 0x04000340 RID: 832
		private bool checkCharacters;

		// Token: 0x04000341 RID: 833
		private bool writeEndDocumentOnClose;

		// Token: 0x04000342 RID: 834
		private XmlOutputMethod outputMethod;

		// Token: 0x04000343 RID: 835
		private List<XmlQualifiedName> cdataSections = new List<XmlQualifiedName>();

		// Token: 0x04000344 RID: 836
		private bool doNotEscapeUriAttributes;

		// Token: 0x04000345 RID: 837
		private bool mergeCDataSections;

		// Token: 0x04000346 RID: 838
		private string mediaType;

		// Token: 0x04000347 RID: 839
		private string docTypeSystem;

		// Token: 0x04000348 RID: 840
		private string docTypePublic;

		// Token: 0x04000349 RID: 841
		private XmlStandalone standalone;

		// Token: 0x0400034A RID: 842
		private bool autoXmlDecl;

		// Token: 0x0400034B RID: 843
		private bool isReadOnly;
	}
}
