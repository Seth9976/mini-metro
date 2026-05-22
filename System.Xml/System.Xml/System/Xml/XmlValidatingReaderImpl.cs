using System;
using System.Collections.Generic;
using System.Xml.Schema;

namespace System.Xml
{
	// Token: 0x02000068 RID: 104
	internal sealed class XmlValidatingReaderImpl : XmlReader, IXmlLineInfo, IXmlNamespaceResolver
	{
		// Token: 0x0600060F RID: 1551 RVA: 0x0001DD98 File Offset: 0x0001BF98
		internal XmlValidatingReaderImpl(XmlReader reader, ValidationEventHandler settingsEventHandler, bool processIdentityConstraints)
		{
			XmlAsyncCheckReader xmlAsyncCheckReader = reader as XmlAsyncCheckReader;
			if (xmlAsyncCheckReader != null)
			{
				reader = xmlAsyncCheckReader.CoreReader;
			}
			this.outerReader = this;
			this.coreReader = reader;
			this.coreReaderImpl = reader as XmlTextReaderImpl;
			if (this.coreReaderImpl == null)
			{
				XmlTextReader xmlTextReader = reader as XmlTextReader;
				if (xmlTextReader != null)
				{
					this.coreReaderImpl = xmlTextReader.Impl;
				}
			}
			if (this.coreReaderImpl == null)
			{
				throw new ArgumentException(Res.GetString("The XmlReader passed in to construct this XmlValidatingReaderImpl must be an instance of a System.Xml.XmlTextReader."), "reader");
			}
			this.coreReaderImpl.XmlValidatingReaderCompatibilityMode = true;
			this.coreReaderNSResolver = reader as IXmlNamespaceResolver;
			this.processIdentityConstraints = processIdentityConstraints;
			this.schemaCollection = new XmlSchemaCollection(this.coreReader.NameTable);
			this.schemaCollection.XmlResolver = this.GetResolver();
			this.eventHandling = new XmlValidatingReaderImpl.ValidationEventHandling(this);
			if (settingsEventHandler != null)
			{
				this.eventHandling.AddHandler(settingsEventHandler);
			}
			this.coreReaderImpl.ValidationEventHandling = this.eventHandling;
			this.coreReaderImpl.OnDefaultAttributeUse = new XmlTextReaderImpl.OnDefaultAttributeUseDelegate(this.ValidateDefaultAttributeOnUse);
			this.validationType = ValidationType.DTD;
			this.SetupValidation(ValidationType.DTD);
		}

		// Token: 0x17000158 RID: 344
		// (get) Token: 0x06000610 RID: 1552 RVA: 0x0001DEB0 File Offset: 0x0001C0B0
		public override XmlReaderSettings Settings
		{
			get
			{
				XmlReaderSettings xmlReaderSettings;
				if (this.coreReaderImpl.V1Compat)
				{
					xmlReaderSettings = null;
				}
				else
				{
					xmlReaderSettings = this.coreReader.Settings;
				}
				if (xmlReaderSettings != null)
				{
					xmlReaderSettings = xmlReaderSettings.Clone();
				}
				else
				{
					xmlReaderSettings = new XmlReaderSettings();
				}
				xmlReaderSettings.ValidationType = ValidationType.DTD;
				if (!this.processIdentityConstraints)
				{
					xmlReaderSettings.ValidationFlags &= ~XmlSchemaValidationFlags.ProcessIdentityConstraints;
				}
				xmlReaderSettings.ReadOnly = true;
				return xmlReaderSettings;
			}
		}

		// Token: 0x17000159 RID: 345
		// (get) Token: 0x06000611 RID: 1553 RVA: 0x0001DF12 File Offset: 0x0001C112
		public override XmlNodeType NodeType
		{
			get
			{
				return this.coreReader.NodeType;
			}
		}

		// Token: 0x1700015A RID: 346
		// (get) Token: 0x06000612 RID: 1554 RVA: 0x0001DF1F File Offset: 0x0001C11F
		public override string Name
		{
			get
			{
				return this.coreReader.Name;
			}
		}

		// Token: 0x1700015B RID: 347
		// (get) Token: 0x06000613 RID: 1555 RVA: 0x0001DF2C File Offset: 0x0001C12C
		public override string LocalName
		{
			get
			{
				return this.coreReader.LocalName;
			}
		}

		// Token: 0x1700015C RID: 348
		// (get) Token: 0x06000614 RID: 1556 RVA: 0x0001DF39 File Offset: 0x0001C139
		public override string NamespaceURI
		{
			get
			{
				return this.coreReader.NamespaceURI;
			}
		}

		// Token: 0x1700015D RID: 349
		// (get) Token: 0x06000615 RID: 1557 RVA: 0x0001DF46 File Offset: 0x0001C146
		public override string Prefix
		{
			get
			{
				return this.coreReader.Prefix;
			}
		}

		// Token: 0x1700015E RID: 350
		// (get) Token: 0x06000616 RID: 1558 RVA: 0x0001DF53 File Offset: 0x0001C153
		public override bool HasValue
		{
			get
			{
				return this.coreReader.HasValue;
			}
		}

		// Token: 0x1700015F RID: 351
		// (get) Token: 0x06000617 RID: 1559 RVA: 0x0001DF60 File Offset: 0x0001C160
		public override string Value
		{
			get
			{
				return this.coreReader.Value;
			}
		}

		// Token: 0x17000160 RID: 352
		// (get) Token: 0x06000618 RID: 1560 RVA: 0x0001DF6D File Offset: 0x0001C16D
		public override int Depth
		{
			get
			{
				return this.coreReader.Depth;
			}
		}

		// Token: 0x17000161 RID: 353
		// (get) Token: 0x06000619 RID: 1561 RVA: 0x0001DF7A File Offset: 0x0001C17A
		public override string BaseURI
		{
			get
			{
				return this.coreReader.BaseURI;
			}
		}

		// Token: 0x17000162 RID: 354
		// (get) Token: 0x0600061A RID: 1562 RVA: 0x0001DF87 File Offset: 0x0001C187
		public override bool IsEmptyElement
		{
			get
			{
				return this.coreReader.IsEmptyElement;
			}
		}

		// Token: 0x17000163 RID: 355
		// (get) Token: 0x0600061B RID: 1563 RVA: 0x0001DF94 File Offset: 0x0001C194
		public override bool IsDefault
		{
			get
			{
				return this.coreReader.IsDefault;
			}
		}

		// Token: 0x17000164 RID: 356
		// (get) Token: 0x0600061C RID: 1564 RVA: 0x0001DFA1 File Offset: 0x0001C1A1
		public override char QuoteChar
		{
			get
			{
				return this.coreReader.QuoteChar;
			}
		}

		// Token: 0x17000165 RID: 357
		// (get) Token: 0x0600061D RID: 1565 RVA: 0x0001DFAE File Offset: 0x0001C1AE
		public override XmlSpace XmlSpace
		{
			get
			{
				return this.coreReader.XmlSpace;
			}
		}

		// Token: 0x17000166 RID: 358
		// (get) Token: 0x0600061E RID: 1566 RVA: 0x0001DFBB File Offset: 0x0001C1BB
		public override string XmlLang
		{
			get
			{
				return this.coreReader.XmlLang;
			}
		}

		// Token: 0x17000167 RID: 359
		// (get) Token: 0x0600061F RID: 1567 RVA: 0x0001DFC8 File Offset: 0x0001C1C8
		public override ReadState ReadState
		{
			get
			{
				if (this.parsingFunction != XmlValidatingReaderImpl.ParsingFunction.Init)
				{
					return this.coreReader.ReadState;
				}
				return ReadState.Initial;
			}
		}

		// Token: 0x17000168 RID: 360
		// (get) Token: 0x06000620 RID: 1568 RVA: 0x0001DFE0 File Offset: 0x0001C1E0
		public override bool EOF
		{
			get
			{
				return this.coreReader.EOF;
			}
		}

		// Token: 0x17000169 RID: 361
		// (get) Token: 0x06000621 RID: 1569 RVA: 0x0001DFED File Offset: 0x0001C1ED
		public override XmlNameTable NameTable
		{
			get
			{
				return this.coreReader.NameTable;
			}
		}

		// Token: 0x1700016A RID: 362
		// (get) Token: 0x06000622 RID: 1570 RVA: 0x0001DFFA File Offset: 0x0001C1FA
		public override int AttributeCount
		{
			get
			{
				return this.coreReader.AttributeCount;
			}
		}

		// Token: 0x06000623 RID: 1571 RVA: 0x0001E007 File Offset: 0x0001C207
		public override string GetAttribute(string name)
		{
			return this.coreReader.GetAttribute(name);
		}

		// Token: 0x06000624 RID: 1572 RVA: 0x0001E015 File Offset: 0x0001C215
		public override string GetAttribute(string localName, string namespaceURI)
		{
			return this.coreReader.GetAttribute(localName, namespaceURI);
		}

		// Token: 0x06000625 RID: 1573 RVA: 0x0001E024 File Offset: 0x0001C224
		public override string GetAttribute(int i)
		{
			return this.coreReader.GetAttribute(i);
		}

		// Token: 0x06000626 RID: 1574 RVA: 0x0001E032 File Offset: 0x0001C232
		public override bool MoveToAttribute(string name)
		{
			if (!this.coreReader.MoveToAttribute(name))
			{
				return false;
			}
			this.parsingFunction = XmlValidatingReaderImpl.ParsingFunction.Read;
			return true;
		}

		// Token: 0x06000627 RID: 1575 RVA: 0x0001E04C File Offset: 0x0001C24C
		public override bool MoveToAttribute(string localName, string namespaceURI)
		{
			if (!this.coreReader.MoveToAttribute(localName, namespaceURI))
			{
				return false;
			}
			this.parsingFunction = XmlValidatingReaderImpl.ParsingFunction.Read;
			return true;
		}

		// Token: 0x06000628 RID: 1576 RVA: 0x0001E067 File Offset: 0x0001C267
		public override void MoveToAttribute(int i)
		{
			this.coreReader.MoveToAttribute(i);
			this.parsingFunction = XmlValidatingReaderImpl.ParsingFunction.Read;
		}

		// Token: 0x06000629 RID: 1577 RVA: 0x0001E07C File Offset: 0x0001C27C
		public override bool MoveToFirstAttribute()
		{
			if (!this.coreReader.MoveToFirstAttribute())
			{
				return false;
			}
			this.parsingFunction = XmlValidatingReaderImpl.ParsingFunction.Read;
			return true;
		}

		// Token: 0x0600062A RID: 1578 RVA: 0x0001E095 File Offset: 0x0001C295
		public override bool MoveToNextAttribute()
		{
			if (!this.coreReader.MoveToNextAttribute())
			{
				return false;
			}
			this.parsingFunction = XmlValidatingReaderImpl.ParsingFunction.Read;
			return true;
		}

		// Token: 0x0600062B RID: 1579 RVA: 0x0001E0AE File Offset: 0x0001C2AE
		public override bool MoveToElement()
		{
			if (!this.coreReader.MoveToElement())
			{
				return false;
			}
			this.parsingFunction = XmlValidatingReaderImpl.ParsingFunction.Read;
			return true;
		}

		// Token: 0x0600062C RID: 1580 RVA: 0x0001E0C8 File Offset: 0x0001C2C8
		public override bool Read()
		{
			switch (this.parsingFunction)
			{
			case XmlValidatingReaderImpl.ParsingFunction.Read:
				break;
			case XmlValidatingReaderImpl.ParsingFunction.Init:
				this.parsingFunction = XmlValidatingReaderImpl.ParsingFunction.Read;
				if (this.coreReader.ReadState == ReadState.Interactive)
				{
					this.ProcessCoreReaderEvent();
					return true;
				}
				break;
			case XmlValidatingReaderImpl.ParsingFunction.ParseDtdFromContext:
				this.parsingFunction = XmlValidatingReaderImpl.ParsingFunction.Read;
				this.ParseDtdFromParserContext();
				break;
			case XmlValidatingReaderImpl.ParsingFunction.ResolveEntityInternally:
				this.parsingFunction = XmlValidatingReaderImpl.ParsingFunction.Read;
				this.ResolveEntityInternally();
				break;
			case XmlValidatingReaderImpl.ParsingFunction.InReadBinaryContent:
				this.parsingFunction = XmlValidatingReaderImpl.ParsingFunction.Read;
				this.readBinaryHelper.Finish();
				break;
			case XmlValidatingReaderImpl.ParsingFunction.ReaderClosed:
			case XmlValidatingReaderImpl.ParsingFunction.Error:
				return false;
			default:
				return false;
			}
			if (this.coreReader.Read())
			{
				this.ProcessCoreReaderEvent();
				return true;
			}
			this.validator.CompleteValidation();
			return false;
		}

		// Token: 0x0600062D RID: 1581 RVA: 0x0001E174 File Offset: 0x0001C374
		public override void Close()
		{
			this.coreReader.Close();
			this.parsingFunction = XmlValidatingReaderImpl.ParsingFunction.ReaderClosed;
		}

		// Token: 0x0600062E RID: 1582 RVA: 0x0001E188 File Offset: 0x0001C388
		public override string LookupNamespace(string prefix)
		{
			return this.coreReaderImpl.LookupNamespace(prefix);
		}

		// Token: 0x0600062F RID: 1583 RVA: 0x0001E196 File Offset: 0x0001C396
		public override bool ReadAttributeValue()
		{
			if (this.parsingFunction == XmlValidatingReaderImpl.ParsingFunction.InReadBinaryContent)
			{
				this.parsingFunction = XmlValidatingReaderImpl.ParsingFunction.Read;
				this.readBinaryHelper.Finish();
			}
			if (!this.coreReader.ReadAttributeValue())
			{
				return false;
			}
			this.parsingFunction = XmlValidatingReaderImpl.ParsingFunction.Read;
			return true;
		}

		// Token: 0x1700016B RID: 363
		// (get) Token: 0x06000630 RID: 1584 RVA: 0x000075BF File Offset: 0x000057BF
		public override bool CanReadBinaryContent
		{
			get
			{
				return true;
			}
		}

		// Token: 0x06000631 RID: 1585 RVA: 0x0001E1CC File Offset: 0x0001C3CC
		public override int ReadContentAsBase64(byte[] buffer, int index, int count)
		{
			if (this.ReadState != ReadState.Interactive)
			{
				return 0;
			}
			if (this.parsingFunction != XmlValidatingReaderImpl.ParsingFunction.InReadBinaryContent)
			{
				this.readBinaryHelper = ReadContentAsBinaryHelper.CreateOrReset(this.readBinaryHelper, this.outerReader);
			}
			this.parsingFunction = XmlValidatingReaderImpl.ParsingFunction.Read;
			int num = this.readBinaryHelper.ReadContentAsBase64(buffer, index, count);
			this.parsingFunction = XmlValidatingReaderImpl.ParsingFunction.InReadBinaryContent;
			return num;
		}

		// Token: 0x06000632 RID: 1586 RVA: 0x0001E220 File Offset: 0x0001C420
		public override int ReadContentAsBinHex(byte[] buffer, int index, int count)
		{
			if (this.ReadState != ReadState.Interactive)
			{
				return 0;
			}
			if (this.parsingFunction != XmlValidatingReaderImpl.ParsingFunction.InReadBinaryContent)
			{
				this.readBinaryHelper = ReadContentAsBinaryHelper.CreateOrReset(this.readBinaryHelper, this.outerReader);
			}
			this.parsingFunction = XmlValidatingReaderImpl.ParsingFunction.Read;
			int num = this.readBinaryHelper.ReadContentAsBinHex(buffer, index, count);
			this.parsingFunction = XmlValidatingReaderImpl.ParsingFunction.InReadBinaryContent;
			return num;
		}

		// Token: 0x06000633 RID: 1587 RVA: 0x0001E274 File Offset: 0x0001C474
		public override int ReadElementContentAsBase64(byte[] buffer, int index, int count)
		{
			if (this.ReadState != ReadState.Interactive)
			{
				return 0;
			}
			if (this.parsingFunction != XmlValidatingReaderImpl.ParsingFunction.InReadBinaryContent)
			{
				this.readBinaryHelper = ReadContentAsBinaryHelper.CreateOrReset(this.readBinaryHelper, this.outerReader);
			}
			this.parsingFunction = XmlValidatingReaderImpl.ParsingFunction.Read;
			int num = this.readBinaryHelper.ReadElementContentAsBase64(buffer, index, count);
			this.parsingFunction = XmlValidatingReaderImpl.ParsingFunction.InReadBinaryContent;
			return num;
		}

		// Token: 0x06000634 RID: 1588 RVA: 0x0001E2C8 File Offset: 0x0001C4C8
		public override int ReadElementContentAsBinHex(byte[] buffer, int index, int count)
		{
			if (this.ReadState != ReadState.Interactive)
			{
				return 0;
			}
			if (this.parsingFunction != XmlValidatingReaderImpl.ParsingFunction.InReadBinaryContent)
			{
				this.readBinaryHelper = ReadContentAsBinaryHelper.CreateOrReset(this.readBinaryHelper, this.outerReader);
			}
			this.parsingFunction = XmlValidatingReaderImpl.ParsingFunction.Read;
			int num = this.readBinaryHelper.ReadElementContentAsBinHex(buffer, index, count);
			this.parsingFunction = XmlValidatingReaderImpl.ParsingFunction.InReadBinaryContent;
			return num;
		}

		// Token: 0x1700016C RID: 364
		// (get) Token: 0x06000635 RID: 1589 RVA: 0x000075BF File Offset: 0x000057BF
		public override bool CanResolveEntity
		{
			get
			{
				return true;
			}
		}

		// Token: 0x06000636 RID: 1590 RVA: 0x0001E31C File Offset: 0x0001C51C
		public override void ResolveEntity()
		{
			if (this.parsingFunction == XmlValidatingReaderImpl.ParsingFunction.ResolveEntityInternally)
			{
				this.parsingFunction = XmlValidatingReaderImpl.ParsingFunction.Read;
			}
			this.coreReader.ResolveEntity();
		}

		// Token: 0x06000637 RID: 1591 RVA: 0x0001E339 File Offset: 0x0001C539
		internal void MoveOffEntityReference()
		{
			if (this.outerReader.NodeType == XmlNodeType.EntityReference && this.parsingFunction != XmlValidatingReaderImpl.ParsingFunction.ResolveEntityInternally && !this.outerReader.Read())
			{
				throw new InvalidOperationException(Res.GetString("Operation is not valid due to the current state of the object."));
			}
		}

		// Token: 0x06000638 RID: 1592 RVA: 0x0001E36F File Offset: 0x0001C56F
		public override string ReadString()
		{
			this.MoveOffEntityReference();
			return base.ReadString();
		}

		// Token: 0x06000639 RID: 1593 RVA: 0x000075BF File Offset: 0x000057BF
		public bool HasLineInfo()
		{
			return true;
		}

		// Token: 0x1700016D RID: 365
		// (get) Token: 0x0600063A RID: 1594 RVA: 0x0001E37D File Offset: 0x0001C57D
		public int LineNumber
		{
			get
			{
				return ((IXmlLineInfo)this.coreReader).LineNumber;
			}
		}

		// Token: 0x1700016E RID: 366
		// (get) Token: 0x0600063B RID: 1595 RVA: 0x0001E38F File Offset: 0x0001C58F
		public int LinePosition
		{
			get
			{
				return ((IXmlLineInfo)this.coreReader).LinePosition;
			}
		}

		// Token: 0x0600063C RID: 1596 RVA: 0x0001E3A1 File Offset: 0x0001C5A1
		IDictionary<string, string> IXmlNamespaceResolver.GetNamespacesInScope(XmlNamespaceScope scope)
		{
			return this.GetNamespacesInScope(scope);
		}

		// Token: 0x0600063D RID: 1597 RVA: 0x0000FDAF File Offset: 0x0000DFAF
		string IXmlNamespaceResolver.LookupNamespace(string prefix)
		{
			return this.LookupNamespace(prefix);
		}

		// Token: 0x0600063E RID: 1598 RVA: 0x0001E3AA File Offset: 0x0001C5AA
		string IXmlNamespaceResolver.LookupPrefix(string namespaceName)
		{
			return this.LookupPrefix(namespaceName);
		}

		// Token: 0x0600063F RID: 1599 RVA: 0x0001E3B3 File Offset: 0x0001C5B3
		internal IDictionary<string, string> GetNamespacesInScope(XmlNamespaceScope scope)
		{
			return this.coreReaderNSResolver.GetNamespacesInScope(scope);
		}

		// Token: 0x06000640 RID: 1600 RVA: 0x0001E3C1 File Offset: 0x0001C5C1
		internal string LookupPrefix(string namespaceName)
		{
			return this.coreReaderNSResolver.LookupPrefix(namespaceName);
		}

		// Token: 0x1700016F RID: 367
		// (get) Token: 0x06000641 RID: 1601 RVA: 0x0001E3CF File Offset: 0x0001C5CF
		internal ValidationType ValidationType
		{
			get
			{
				return this.validationType;
			}
		}

		// Token: 0x17000170 RID: 368
		// (get) Token: 0x06000642 RID: 1602 RVA: 0x0001E3D7 File Offset: 0x0001C5D7
		internal XmlSchemaCollection Schemas
		{
			get
			{
				return this.schemaCollection;
			}
		}

		// Token: 0x17000171 RID: 369
		// (get) Token: 0x06000643 RID: 1603 RVA: 0x0001E3DF File Offset: 0x0001C5DF
		internal bool Namespaces
		{
			get
			{
				return this.coreReaderImpl.Namespaces;
			}
		}

		// Token: 0x06000644 RID: 1604 RVA: 0x0001E3EC File Offset: 0x0001C5EC
		private void ParseDtdFromParserContext()
		{
			if (this.parserContext.DocTypeName == null || this.parserContext.DocTypeName.Length == 0)
			{
				return;
			}
			IDtdParser dtdParser = DtdParser.Create();
			XmlTextReaderImpl.DtdParserProxy dtdParserProxy = new XmlTextReaderImpl.DtdParserProxy(this.coreReaderImpl);
			IDtdInfo dtdInfo = dtdParser.ParseFreeFloatingDtd(this.parserContext.BaseURI, this.parserContext.DocTypeName, this.parserContext.PublicId, this.parserContext.SystemId, this.parserContext.InternalSubset, dtdParserProxy);
			this.coreReaderImpl.SetDtdInfo(dtdInfo);
			this.ValidateDtd();
		}

		// Token: 0x06000645 RID: 1605 RVA: 0x0001E47C File Offset: 0x0001C67C
		private void ValidateDtd()
		{
			IDtdInfo dtdInfo = this.coreReaderImpl.DtdInfo;
			if (dtdInfo != null)
			{
				switch (this.validationType)
				{
				case ValidationType.None:
				case ValidationType.DTD:
					break;
				case ValidationType.Auto:
					this.SetupValidation(ValidationType.DTD);
					break;
				default:
					return;
				}
				this.validator.DtdInfo = dtdInfo;
			}
		}

		// Token: 0x06000646 RID: 1606 RVA: 0x0001E4C8 File Offset: 0x0001C6C8
		private void ResolveEntityInternally()
		{
			int depth = this.coreReader.Depth;
			this.outerReader.ResolveEntity();
			while (this.outerReader.Read() && this.coreReader.Depth > depth)
			{
			}
		}

		// Token: 0x06000647 RID: 1607 RVA: 0x0001E508 File Offset: 0x0001C708
		private void SetupValidation(ValidationType valType)
		{
			this.validator = BaseValidator.CreateInstance(valType, this, this.schemaCollection, this.eventHandling, this.processIdentityConstraints);
			XmlResolver resolver = this.GetResolver();
			this.validator.XmlResolver = resolver;
			if (this.outerReader.BaseURI.Length > 0)
			{
				this.validator.BaseUri = ((resolver == null) ? new Uri(this.outerReader.BaseURI, UriKind.RelativeOrAbsolute) : resolver.ResolveUri(null, this.outerReader.BaseURI));
			}
			this.coreReaderImpl.ValidationEventHandling = ((this.validationType == ValidationType.None) ? null : this.eventHandling);
		}

		// Token: 0x06000648 RID: 1608 RVA: 0x0001E5AC File Offset: 0x0001C7AC
		private XmlResolver GetResolver()
		{
			XmlResolver resolver = this.coreReaderImpl.GetResolver();
			if (resolver == null && !this.coreReaderImpl.IsResolverSet && !XmlReaderSettings.EnableLegacyXmlSettings())
			{
				if (XmlValidatingReaderImpl.s_tempResolver == null)
				{
					XmlValidatingReaderImpl.s_tempResolver = new XmlUrlResolver();
				}
				return XmlValidatingReaderImpl.s_tempResolver;
			}
			return resolver;
		}

		// Token: 0x06000649 RID: 1609 RVA: 0x0001E5F4 File Offset: 0x0001C7F4
		private void ProcessCoreReaderEvent()
		{
			XmlNodeType nodeType = this.coreReader.NodeType;
			if (nodeType != XmlNodeType.EntityReference)
			{
				if (nodeType == XmlNodeType.DocumentType)
				{
					this.ValidateDtd();
					return;
				}
				if (nodeType == XmlNodeType.Whitespace && (this.coreReader.Depth > 0 || this.coreReaderImpl.FragmentType != XmlNodeType.Document) && this.validator.PreserveWhitespace)
				{
					this.coreReaderImpl.ChangeCurrentNodeType(XmlNodeType.SignificantWhitespace);
				}
			}
			else
			{
				this.parsingFunction = XmlValidatingReaderImpl.ParsingFunction.ResolveEntityInternally;
			}
			this.coreReaderImpl.InternalSchemaType = null;
			this.coreReaderImpl.InternalTypedValue = null;
			this.validator.Validate();
		}

		// Token: 0x17000172 RID: 370
		// (get) Token: 0x0600064A RID: 1610 RVA: 0x0001E685 File Offset: 0x0001C885
		// (set) Token: 0x0600064B RID: 1611 RVA: 0x0001E68D File Offset: 0x0001C88D
		internal BaseValidator Validator
		{
			get
			{
				return this.validator;
			}
			set
			{
				this.validator = value;
			}
		}

		// Token: 0x17000173 RID: 371
		// (get) Token: 0x0600064C RID: 1612 RVA: 0x0001E696 File Offset: 0x0001C896
		internal override XmlNamespaceManager NamespaceManager
		{
			get
			{
				return this.coreReaderImpl.NamespaceManager;
			}
		}

		// Token: 0x17000174 RID: 372
		// (get) Token: 0x0600064D RID: 1613 RVA: 0x0001E6A3 File Offset: 0x0001C8A3
		internal bool StandAlone
		{
			get
			{
				return this.coreReaderImpl.StandAlone;
			}
		}

		// Token: 0x17000175 RID: 373
		// (set) Token: 0x0600064E RID: 1614 RVA: 0x0001E6B0 File Offset: 0x0001C8B0
		internal object SchemaTypeObject
		{
			set
			{
				this.coreReaderImpl.InternalSchemaType = value;
			}
		}

		// Token: 0x17000176 RID: 374
		// (get) Token: 0x0600064F RID: 1615 RVA: 0x0001E6BE File Offset: 0x0001C8BE
		// (set) Token: 0x06000650 RID: 1616 RVA: 0x0001E6CB File Offset: 0x0001C8CB
		internal object TypedValueObject
		{
			get
			{
				return this.coreReaderImpl.InternalTypedValue;
			}
			set
			{
				this.coreReaderImpl.InternalTypedValue = value;
			}
		}

		// Token: 0x06000651 RID: 1617 RVA: 0x0001E6D9 File Offset: 0x0001C8D9
		internal bool AddDefaultAttribute(SchemaAttDef attdef)
		{
			return this.coreReaderImpl.AddDefaultAttributeNonDtd(attdef);
		}

		// Token: 0x17000177 RID: 375
		// (get) Token: 0x06000652 RID: 1618 RVA: 0x0001E6E7 File Offset: 0x0001C8E7
		internal override IDtdInfo DtdInfo
		{
			get
			{
				return this.coreReaderImpl.DtdInfo;
			}
		}

		// Token: 0x06000653 RID: 1619 RVA: 0x0001E6F4 File Offset: 0x0001C8F4
		internal void ValidateDefaultAttributeOnUse(IDtdDefaultAttributeInfo defaultAttribute, XmlTextReaderImpl coreReader)
		{
			SchemaAttDef schemaAttDef = defaultAttribute as SchemaAttDef;
			if (schemaAttDef == null)
			{
				return;
			}
			if (!schemaAttDef.DefaultValueChecked)
			{
				SchemaInfo schemaInfo = coreReader.DtdInfo as SchemaInfo;
				if (schemaInfo == null)
				{
					return;
				}
				DtdValidator.CheckDefaultValue(schemaAttDef, schemaInfo, this.eventHandling, coreReader.BaseURI);
			}
		}

		// Token: 0x04000287 RID: 647
		private XmlReader coreReader;

		// Token: 0x04000288 RID: 648
		private XmlTextReaderImpl coreReaderImpl;

		// Token: 0x04000289 RID: 649
		private IXmlNamespaceResolver coreReaderNSResolver;

		// Token: 0x0400028A RID: 650
		private ValidationType validationType;

		// Token: 0x0400028B RID: 651
		private BaseValidator validator;

		// Token: 0x0400028C RID: 652
		private XmlSchemaCollection schemaCollection;

		// Token: 0x0400028D RID: 653
		private bool processIdentityConstraints;

		// Token: 0x0400028E RID: 654
		private XmlValidatingReaderImpl.ParsingFunction parsingFunction = XmlValidatingReaderImpl.ParsingFunction.Init;

		// Token: 0x0400028F RID: 655
		private XmlValidatingReaderImpl.ValidationEventHandling eventHandling;

		// Token: 0x04000290 RID: 656
		private XmlParserContext parserContext;

		// Token: 0x04000291 RID: 657
		private ReadContentAsBinaryHelper readBinaryHelper;

		// Token: 0x04000292 RID: 658
		private XmlReader outerReader;

		// Token: 0x04000293 RID: 659
		private static XmlResolver s_tempResolver;

		// Token: 0x02000069 RID: 105
		private enum ParsingFunction
		{
			// Token: 0x04000295 RID: 661
			Read,
			// Token: 0x04000296 RID: 662
			Init,
			// Token: 0x04000297 RID: 663
			ParseDtdFromContext,
			// Token: 0x04000298 RID: 664
			ResolveEntityInternally,
			// Token: 0x04000299 RID: 665
			InReadBinaryContent,
			// Token: 0x0400029A RID: 666
			ReaderClosed,
			// Token: 0x0400029B RID: 667
			Error,
			// Token: 0x0400029C RID: 668
			None
		}

		// Token: 0x0200006A RID: 106
		internal class ValidationEventHandling : IValidationEventHandling
		{
			// Token: 0x06000654 RID: 1620 RVA: 0x0001E737 File Offset: 0x0001C937
			internal ValidationEventHandling(XmlValidatingReaderImpl reader)
			{
				this.reader = reader;
			}

			// Token: 0x17000178 RID: 376
			// (get) Token: 0x06000655 RID: 1621 RVA: 0x0001E746 File Offset: 0x0001C946
			object IValidationEventHandling.EventHandler
			{
				get
				{
					return this.eventHandler;
				}
			}

			// Token: 0x06000656 RID: 1622 RVA: 0x0001E74E File Offset: 0x0001C94E
			void IValidationEventHandling.SendEvent(Exception exception, XmlSeverityType severity)
			{
				if (this.eventHandler != null)
				{
					this.eventHandler(this.reader, new ValidationEventArgs((XmlSchemaException)exception, severity));
					return;
				}
				if (this.reader.ValidationType != ValidationType.None && severity == XmlSeverityType.Error)
				{
					throw exception;
				}
			}

			// Token: 0x06000657 RID: 1623 RVA: 0x0001E788 File Offset: 0x0001C988
			internal void AddHandler(ValidationEventHandler handler)
			{
				this.eventHandler = (ValidationEventHandler)Delegate.Combine(this.eventHandler, handler);
			}

			// Token: 0x0400029D RID: 669
			private XmlValidatingReaderImpl reader;

			// Token: 0x0400029E RID: 670
			private ValidationEventHandler eventHandler;
		}
	}
}
