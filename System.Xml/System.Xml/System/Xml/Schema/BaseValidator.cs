using System;
using System.Collections;
using System.Text;

namespace System.Xml.Schema
{
	// Token: 0x020001B3 RID: 435
	internal class BaseValidator
	{
		// Token: 0x060016CA RID: 5834 RVA: 0x00082F48 File Offset: 0x00081148
		public BaseValidator(BaseValidator other)
		{
			this.reader = other.reader;
			this.schemaCollection = other.schemaCollection;
			this.eventHandling = other.eventHandling;
			this.nameTable = other.nameTable;
			this.schemaNames = other.schemaNames;
			this.positionInfo = other.positionInfo;
			this.xmlResolver = other.xmlResolver;
			this.baseUri = other.baseUri;
			this.elementName = other.elementName;
		}

		// Token: 0x060016CB RID: 5835 RVA: 0x00082FC7 File Offset: 0x000811C7
		public BaseValidator(XmlValidatingReaderImpl reader, XmlSchemaCollection schemaCollection, IValidationEventHandling eventHandling)
		{
			this.reader = reader;
			this.schemaCollection = schemaCollection;
			this.eventHandling = eventHandling;
			this.nameTable = reader.NameTable;
			this.positionInfo = PositionInfo.GetPositionInfo(reader);
			this.elementName = new XmlQualifiedName();
		}

		// Token: 0x17000577 RID: 1399
		// (get) Token: 0x060016CC RID: 5836 RVA: 0x00083007 File Offset: 0x00081207
		public XmlValidatingReaderImpl Reader
		{
			get
			{
				return this.reader;
			}
		}

		// Token: 0x17000578 RID: 1400
		// (get) Token: 0x060016CD RID: 5837 RVA: 0x0008300F File Offset: 0x0008120F
		public XmlSchemaCollection SchemaCollection
		{
			get
			{
				return this.schemaCollection;
			}
		}

		// Token: 0x17000579 RID: 1401
		// (get) Token: 0x060016CE RID: 5838 RVA: 0x00083017 File Offset: 0x00081217
		public XmlNameTable NameTable
		{
			get
			{
				return this.nameTable;
			}
		}

		// Token: 0x1700057A RID: 1402
		// (get) Token: 0x060016CF RID: 5839 RVA: 0x00083020 File Offset: 0x00081220
		public SchemaNames SchemaNames
		{
			get
			{
				if (this.schemaNames != null)
				{
					return this.schemaNames;
				}
				if (this.schemaCollection != null)
				{
					this.schemaNames = this.schemaCollection.GetSchemaNames(this.nameTable);
				}
				else
				{
					this.schemaNames = new SchemaNames(this.nameTable);
				}
				return this.schemaNames;
			}
		}

		// Token: 0x1700057B RID: 1403
		// (get) Token: 0x060016D0 RID: 5840 RVA: 0x00083074 File Offset: 0x00081274
		public PositionInfo PositionInfo
		{
			get
			{
				return this.positionInfo;
			}
		}

		// Token: 0x1700057C RID: 1404
		// (get) Token: 0x060016D1 RID: 5841 RVA: 0x0008307C File Offset: 0x0008127C
		// (set) Token: 0x060016D2 RID: 5842 RVA: 0x00083084 File Offset: 0x00081284
		public XmlResolver XmlResolver
		{
			get
			{
				return this.xmlResolver;
			}
			set
			{
				this.xmlResolver = value;
			}
		}

		// Token: 0x1700057D RID: 1405
		// (get) Token: 0x060016D3 RID: 5843 RVA: 0x0008308D File Offset: 0x0008128D
		// (set) Token: 0x060016D4 RID: 5844 RVA: 0x00083095 File Offset: 0x00081295
		public Uri BaseUri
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

		// Token: 0x1700057E RID: 1406
		// (get) Token: 0x060016D5 RID: 5845 RVA: 0x0008309E File Offset: 0x0008129E
		public ValidationEventHandler EventHandler
		{
			get
			{
				return (ValidationEventHandler)this.eventHandling.EventHandler;
			}
		}

		// Token: 0x1700057F RID: 1407
		// (get) Token: 0x060016D6 RID: 5846 RVA: 0x000830B0 File Offset: 0x000812B0
		public SchemaInfo SchemaInfo
		{
			get
			{
				return this.schemaInfo;
			}
		}

		// Token: 0x17000580 RID: 1408
		// (set) Token: 0x060016D7 RID: 5847 RVA: 0x000830B8 File Offset: 0x000812B8
		public IDtdInfo DtdInfo
		{
			set
			{
				SchemaInfo schemaInfo = value as SchemaInfo;
				if (schemaInfo == null)
				{
					throw new XmlException("An internal error has occurred.", string.Empty);
				}
				this.schemaInfo = schemaInfo;
			}
		}

		// Token: 0x17000581 RID: 1409
		// (get) Token: 0x060016D8 RID: 5848 RVA: 0x00004CFD File Offset: 0x00002EFD
		public virtual bool PreserveWhitespace
		{
			get
			{
				return false;
			}
		}

		// Token: 0x060016D9 RID: 5849 RVA: 0x00003060 File Offset: 0x00001260
		public virtual void Validate()
		{
		}

		// Token: 0x060016DA RID: 5850 RVA: 0x00003060 File Offset: 0x00001260
		public virtual void CompleteValidation()
		{
		}

		// Token: 0x060016DB RID: 5851 RVA: 0x0000A0F7 File Offset: 0x000082F7
		public virtual object FindId(string name)
		{
			return null;
		}

		// Token: 0x060016DC RID: 5852 RVA: 0x000830E8 File Offset: 0x000812E8
		public void ValidateText()
		{
			if (this.context.NeedValidateChildren)
			{
				if (this.context.IsNill)
				{
					this.SendValidationEvent("Element '{0}' must have no character or element children.", XmlSchemaValidator.QNameString(this.context.LocalName, this.context.Namespace));
					return;
				}
				ContentValidator contentValidator = this.context.ElementDecl.ContentValidator;
				XmlSchemaContentType contentType = contentValidator.ContentType;
				if (contentType == XmlSchemaContentType.ElementOnly)
				{
					ArrayList arrayList = contentValidator.ExpectedElements(this.context, false);
					if (arrayList == null)
					{
						this.SendValidationEvent("The element {0} cannot contain text.", XmlSchemaValidator.BuildElementName(this.context.LocalName, this.context.Namespace));
					}
					else
					{
						this.SendValidationEvent("The element {0} cannot contain text. List of possible elements expected: {1}.", new string[]
						{
							XmlSchemaValidator.BuildElementName(this.context.LocalName, this.context.Namespace),
							XmlSchemaValidator.PrintExpectedElements(arrayList, false)
						});
					}
				}
				else if (contentType == XmlSchemaContentType.Empty)
				{
					this.SendValidationEvent("The element cannot contain text. Content model is empty.", string.Empty);
				}
				if (this.checkDatatype)
				{
					this.SaveTextValue(this.reader.Value);
				}
			}
		}

		// Token: 0x060016DD RID: 5853 RVA: 0x000831F8 File Offset: 0x000813F8
		public void ValidateWhitespace()
		{
			if (this.context.NeedValidateChildren)
			{
				int contentType = (int)this.context.ElementDecl.ContentValidator.ContentType;
				if (this.context.IsNill)
				{
					this.SendValidationEvent("Element '{0}' must have no character or element children.", XmlSchemaValidator.QNameString(this.context.LocalName, this.context.Namespace));
				}
				if (contentType == 1)
				{
					this.SendValidationEvent("The element cannot contain white space. Content model is empty.", string.Empty);
				}
				if (this.checkDatatype)
				{
					this.SaveTextValue(this.reader.Value);
				}
			}
		}

		// Token: 0x060016DE RID: 5854 RVA: 0x00083288 File Offset: 0x00081488
		private void SaveTextValue(string value)
		{
			if (this.textString.Length == 0)
			{
				this.textString = value;
				return;
			}
			if (!this.hasSibling)
			{
				this.textValue.Append(this.textString);
				this.hasSibling = true;
			}
			this.textValue.Append(value);
		}

		// Token: 0x060016DF RID: 5855 RVA: 0x000832D8 File Offset: 0x000814D8
		protected void SendValidationEvent(string code)
		{
			this.SendValidationEvent(code, string.Empty);
		}

		// Token: 0x060016E0 RID: 5856 RVA: 0x000832E6 File Offset: 0x000814E6
		protected void SendValidationEvent(string code, string[] args)
		{
			this.SendValidationEvent(new XmlSchemaException(code, args, this.reader.BaseURI, this.positionInfo.LineNumber, this.positionInfo.LinePosition));
		}

		// Token: 0x060016E1 RID: 5857 RVA: 0x00083316 File Offset: 0x00081516
		protected void SendValidationEvent(string code, string arg)
		{
			this.SendValidationEvent(new XmlSchemaException(code, arg, this.reader.BaseURI, this.positionInfo.LineNumber, this.positionInfo.LinePosition));
		}

		// Token: 0x060016E2 RID: 5858 RVA: 0x00083346 File Offset: 0x00081546
		protected void SendValidationEvent(XmlSchemaException e)
		{
			this.SendValidationEvent(e, XmlSeverityType.Error);
		}

		// Token: 0x060016E3 RID: 5859 RVA: 0x00083350 File Offset: 0x00081550
		protected void SendValidationEvent(string code, string msg, XmlSeverityType severity)
		{
			this.SendValidationEvent(new XmlSchemaException(code, msg, this.reader.BaseURI, this.positionInfo.LineNumber, this.positionInfo.LinePosition), severity);
		}

		// Token: 0x060016E4 RID: 5860 RVA: 0x00083381 File Offset: 0x00081581
		protected void SendValidationEvent(string code, string[] args, XmlSeverityType severity)
		{
			this.SendValidationEvent(new XmlSchemaException(code, args, this.reader.BaseURI, this.positionInfo.LineNumber, this.positionInfo.LinePosition), severity);
		}

		// Token: 0x060016E5 RID: 5861 RVA: 0x000833B2 File Offset: 0x000815B2
		protected void SendValidationEvent(XmlSchemaException e, XmlSeverityType severity)
		{
			if (this.eventHandling != null)
			{
				this.eventHandling.SendEvent(e, severity);
				return;
			}
			if (severity == XmlSeverityType.Error)
			{
				throw e;
			}
		}

		// Token: 0x060016E6 RID: 5862 RVA: 0x000833D0 File Offset: 0x000815D0
		protected static void ProcessEntity(SchemaInfo sinfo, string name, object sender, ValidationEventHandler eventhandler, string baseUri, int lineNumber, int linePosition)
		{
			XmlSchemaException ex = null;
			SchemaEntity schemaEntity;
			if (!sinfo.GeneralEntities.TryGetValue(new XmlQualifiedName(name), out schemaEntity))
			{
				ex = new XmlSchemaException("Reference to an undeclared entity, '{0}'.", name, baseUri, lineNumber, linePosition);
			}
			else if (schemaEntity.NData.IsEmpty)
			{
				ex = new XmlSchemaException("Reference to an unparsed entity, '{0}'.", name, baseUri, lineNumber, linePosition);
			}
			if (ex == null)
			{
				return;
			}
			if (eventhandler != null)
			{
				eventhandler(sender, new ValidationEventArgs(ex));
				return;
			}
			throw ex;
		}

		// Token: 0x060016E7 RID: 5863 RVA: 0x00083440 File Offset: 0x00081640
		protected static void ProcessEntity(SchemaInfo sinfo, string name, IValidationEventHandling eventHandling, string baseUriStr, int lineNumber, int linePosition)
		{
			string text = null;
			SchemaEntity schemaEntity;
			if (!sinfo.GeneralEntities.TryGetValue(new XmlQualifiedName(name), out schemaEntity))
			{
				text = "Reference to an undeclared entity, '{0}'.";
			}
			else if (schemaEntity.NData.IsEmpty)
			{
				text = "Reference to an unparsed entity, '{0}'.";
			}
			if (text == null)
			{
				return;
			}
			XmlSchemaException ex = new XmlSchemaException(text, name, baseUriStr, lineNumber, linePosition);
			if (eventHandling != null)
			{
				eventHandling.SendEvent(ex, XmlSeverityType.Error);
				return;
			}
			throw ex;
		}

		// Token: 0x060016E8 RID: 5864 RVA: 0x000834A0 File Offset: 0x000816A0
		public static BaseValidator CreateInstance(ValidationType valType, XmlValidatingReaderImpl reader, XmlSchemaCollection schemaCollection, IValidationEventHandling eventHandling, bool processIdentityConstraints)
		{
			switch (valType)
			{
			case ValidationType.None:
				return new BaseValidator(reader, schemaCollection, eventHandling);
			case ValidationType.Auto:
				return new AutoValidator(reader, schemaCollection, eventHandling);
			case ValidationType.DTD:
				return new DtdValidator(reader, eventHandling, processIdentityConstraints);
			case ValidationType.XDR:
				return new XdrValidator(reader, schemaCollection, eventHandling);
			case ValidationType.Schema:
				return new XsdValidator(reader, schemaCollection, eventHandling);
			default:
				return null;
			}
		}

		// Token: 0x040008BF RID: 2239
		private XmlSchemaCollection schemaCollection;

		// Token: 0x040008C0 RID: 2240
		private IValidationEventHandling eventHandling;

		// Token: 0x040008C1 RID: 2241
		private XmlNameTable nameTable;

		// Token: 0x040008C2 RID: 2242
		private SchemaNames schemaNames;

		// Token: 0x040008C3 RID: 2243
		private PositionInfo positionInfo;

		// Token: 0x040008C4 RID: 2244
		private XmlResolver xmlResolver;

		// Token: 0x040008C5 RID: 2245
		private Uri baseUri;

		// Token: 0x040008C6 RID: 2246
		protected SchemaInfo schemaInfo;

		// Token: 0x040008C7 RID: 2247
		protected XmlValidatingReaderImpl reader;

		// Token: 0x040008C8 RID: 2248
		protected XmlQualifiedName elementName;

		// Token: 0x040008C9 RID: 2249
		protected ValidationState context;

		// Token: 0x040008CA RID: 2250
		protected StringBuilder textValue;

		// Token: 0x040008CB RID: 2251
		protected string textString;

		// Token: 0x040008CC RID: 2252
		protected bool hasSibling;

		// Token: 0x040008CD RID: 2253
		protected bool checkDatatype;
	}
}
