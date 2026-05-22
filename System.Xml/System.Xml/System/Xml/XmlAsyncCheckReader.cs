using System;
using System.Threading.Tasks;
using System.Xml.Schema;

namespace System.Xml
{
	// Token: 0x02000038 RID: 56
	internal class XmlAsyncCheckReader : XmlReader
	{
		// Token: 0x17000047 RID: 71
		// (get) Token: 0x0600015A RID: 346 RVA: 0x00005D6D File Offset: 0x00003F6D
		internal XmlReader CoreReader
		{
			get
			{
				return this.coreReader;
			}
		}

		// Token: 0x0600015B RID: 347 RVA: 0x00005D78 File Offset: 0x00003F78
		public static XmlAsyncCheckReader CreateAsyncCheckWrapper(XmlReader reader)
		{
			if (reader is IXmlLineInfo)
			{
				if (!(reader is IXmlNamespaceResolver))
				{
					return new XmlAsyncCheckReaderWithLineInfo(reader);
				}
				if (reader is IXmlSchemaInfo)
				{
					return new XmlAsyncCheckReaderWithLineInfoNSSchema(reader);
				}
				return new XmlAsyncCheckReaderWithLineInfoNS(reader);
			}
			else
			{
				if (reader is IXmlNamespaceResolver)
				{
					return new XmlAsyncCheckReaderWithNS(reader);
				}
				return new XmlAsyncCheckReader(reader);
			}
		}

		// Token: 0x0600015C RID: 348 RVA: 0x00005DC7 File Offset: 0x00003FC7
		public XmlAsyncCheckReader(XmlReader reader)
		{
			this.coreReader = reader;
		}

		// Token: 0x0600015D RID: 349 RVA: 0x00005DE1 File Offset: 0x00003FE1
		private void CheckAsync()
		{
			if (!this.lastTask.IsCompleted)
			{
				throw new InvalidOperationException(Res.GetString("An asynchronous operation is already in progress."));
			}
		}

		// Token: 0x17000048 RID: 72
		// (get) Token: 0x0600015E RID: 350 RVA: 0x00005E00 File Offset: 0x00004000
		public override XmlReaderSettings Settings
		{
			get
			{
				XmlReaderSettings xmlReaderSettings = this.coreReader.Settings;
				if (xmlReaderSettings != null)
				{
					xmlReaderSettings = xmlReaderSettings.Clone();
				}
				else
				{
					xmlReaderSettings = new XmlReaderSettings();
				}
				xmlReaderSettings.Async = true;
				xmlReaderSettings.ReadOnly = true;
				return xmlReaderSettings;
			}
		}

		// Token: 0x17000049 RID: 73
		// (get) Token: 0x0600015F RID: 351 RVA: 0x00005E3A File Offset: 0x0000403A
		public override XmlNodeType NodeType
		{
			get
			{
				this.CheckAsync();
				return this.coreReader.NodeType;
			}
		}

		// Token: 0x1700004A RID: 74
		// (get) Token: 0x06000160 RID: 352 RVA: 0x00005E4D File Offset: 0x0000404D
		public override string Name
		{
			get
			{
				this.CheckAsync();
				return this.coreReader.Name;
			}
		}

		// Token: 0x1700004B RID: 75
		// (get) Token: 0x06000161 RID: 353 RVA: 0x00005E60 File Offset: 0x00004060
		public override string LocalName
		{
			get
			{
				this.CheckAsync();
				return this.coreReader.LocalName;
			}
		}

		// Token: 0x1700004C RID: 76
		// (get) Token: 0x06000162 RID: 354 RVA: 0x00005E73 File Offset: 0x00004073
		public override string NamespaceURI
		{
			get
			{
				this.CheckAsync();
				return this.coreReader.NamespaceURI;
			}
		}

		// Token: 0x1700004D RID: 77
		// (get) Token: 0x06000163 RID: 355 RVA: 0x00005E86 File Offset: 0x00004086
		public override string Prefix
		{
			get
			{
				this.CheckAsync();
				return this.coreReader.Prefix;
			}
		}

		// Token: 0x1700004E RID: 78
		// (get) Token: 0x06000164 RID: 356 RVA: 0x00005E99 File Offset: 0x00004099
		public override bool HasValue
		{
			get
			{
				this.CheckAsync();
				return this.coreReader.HasValue;
			}
		}

		// Token: 0x1700004F RID: 79
		// (get) Token: 0x06000165 RID: 357 RVA: 0x00005EAC File Offset: 0x000040AC
		public override string Value
		{
			get
			{
				this.CheckAsync();
				return this.coreReader.Value;
			}
		}

		// Token: 0x17000050 RID: 80
		// (get) Token: 0x06000166 RID: 358 RVA: 0x00005EBF File Offset: 0x000040BF
		public override int Depth
		{
			get
			{
				this.CheckAsync();
				return this.coreReader.Depth;
			}
		}

		// Token: 0x17000051 RID: 81
		// (get) Token: 0x06000167 RID: 359 RVA: 0x00005ED2 File Offset: 0x000040D2
		public override string BaseURI
		{
			get
			{
				this.CheckAsync();
				return this.coreReader.BaseURI;
			}
		}

		// Token: 0x17000052 RID: 82
		// (get) Token: 0x06000168 RID: 360 RVA: 0x00005EE5 File Offset: 0x000040E5
		public override bool IsEmptyElement
		{
			get
			{
				this.CheckAsync();
				return this.coreReader.IsEmptyElement;
			}
		}

		// Token: 0x17000053 RID: 83
		// (get) Token: 0x06000169 RID: 361 RVA: 0x00005EF8 File Offset: 0x000040F8
		public override bool IsDefault
		{
			get
			{
				this.CheckAsync();
				return this.coreReader.IsDefault;
			}
		}

		// Token: 0x17000054 RID: 84
		// (get) Token: 0x0600016A RID: 362 RVA: 0x00005F0B File Offset: 0x0000410B
		public override char QuoteChar
		{
			get
			{
				this.CheckAsync();
				return this.coreReader.QuoteChar;
			}
		}

		// Token: 0x17000055 RID: 85
		// (get) Token: 0x0600016B RID: 363 RVA: 0x00005F1E File Offset: 0x0000411E
		public override XmlSpace XmlSpace
		{
			get
			{
				this.CheckAsync();
				return this.coreReader.XmlSpace;
			}
		}

		// Token: 0x17000056 RID: 86
		// (get) Token: 0x0600016C RID: 364 RVA: 0x00005F31 File Offset: 0x00004131
		public override string XmlLang
		{
			get
			{
				this.CheckAsync();
				return this.coreReader.XmlLang;
			}
		}

		// Token: 0x17000057 RID: 87
		// (get) Token: 0x0600016D RID: 365 RVA: 0x00005F44 File Offset: 0x00004144
		public override IXmlSchemaInfo SchemaInfo
		{
			get
			{
				this.CheckAsync();
				return this.coreReader.SchemaInfo;
			}
		}

		// Token: 0x17000058 RID: 88
		// (get) Token: 0x0600016E RID: 366 RVA: 0x00005F57 File Offset: 0x00004157
		public override Type ValueType
		{
			get
			{
				this.CheckAsync();
				return this.coreReader.ValueType;
			}
		}

		// Token: 0x0600016F RID: 367 RVA: 0x00005F6A File Offset: 0x0000416A
		public override object ReadContentAsObject()
		{
			this.CheckAsync();
			return this.coreReader.ReadContentAsObject();
		}

		// Token: 0x06000170 RID: 368 RVA: 0x00005F7D File Offset: 0x0000417D
		public override bool ReadContentAsBoolean()
		{
			this.CheckAsync();
			return this.coreReader.ReadContentAsBoolean();
		}

		// Token: 0x06000171 RID: 369 RVA: 0x00005F90 File Offset: 0x00004190
		public override DateTime ReadContentAsDateTime()
		{
			this.CheckAsync();
			return this.coreReader.ReadContentAsDateTime();
		}

		// Token: 0x06000172 RID: 370 RVA: 0x00005FA3 File Offset: 0x000041A3
		public override double ReadContentAsDouble()
		{
			this.CheckAsync();
			return this.coreReader.ReadContentAsDouble();
		}

		// Token: 0x06000173 RID: 371 RVA: 0x00005FB6 File Offset: 0x000041B6
		public override int ReadContentAsInt()
		{
			this.CheckAsync();
			return this.coreReader.ReadContentAsInt();
		}

		// Token: 0x06000174 RID: 372 RVA: 0x00005FC9 File Offset: 0x000041C9
		public override long ReadContentAsLong()
		{
			this.CheckAsync();
			return this.coreReader.ReadContentAsLong();
		}

		// Token: 0x06000175 RID: 373 RVA: 0x00005FDC File Offset: 0x000041DC
		public override string ReadContentAsString()
		{
			this.CheckAsync();
			return this.coreReader.ReadContentAsString();
		}

		// Token: 0x06000176 RID: 374 RVA: 0x00005FEF File Offset: 0x000041EF
		public override object ReadContentAs(Type returnType, IXmlNamespaceResolver namespaceResolver)
		{
			this.CheckAsync();
			return this.coreReader.ReadContentAs(returnType, namespaceResolver);
		}

		// Token: 0x06000177 RID: 375 RVA: 0x00006004 File Offset: 0x00004204
		public override object ReadElementContentAsObject()
		{
			this.CheckAsync();
			return this.coreReader.ReadElementContentAsObject();
		}

		// Token: 0x06000178 RID: 376 RVA: 0x00006017 File Offset: 0x00004217
		public override object ReadElementContentAsObject(string localName, string namespaceURI)
		{
			this.CheckAsync();
			return this.coreReader.ReadElementContentAsObject(localName, namespaceURI);
		}

		// Token: 0x06000179 RID: 377 RVA: 0x0000602C File Offset: 0x0000422C
		public override bool ReadElementContentAsBoolean()
		{
			this.CheckAsync();
			return this.coreReader.ReadElementContentAsBoolean();
		}

		// Token: 0x0600017A RID: 378 RVA: 0x0000603F File Offset: 0x0000423F
		public override bool ReadElementContentAsBoolean(string localName, string namespaceURI)
		{
			this.CheckAsync();
			return this.coreReader.ReadElementContentAsBoolean(localName, namespaceURI);
		}

		// Token: 0x0600017B RID: 379 RVA: 0x00006054 File Offset: 0x00004254
		public override DateTime ReadElementContentAsDateTime()
		{
			this.CheckAsync();
			return this.coreReader.ReadElementContentAsDateTime();
		}

		// Token: 0x0600017C RID: 380 RVA: 0x00006067 File Offset: 0x00004267
		public override DateTime ReadElementContentAsDateTime(string localName, string namespaceURI)
		{
			this.CheckAsync();
			return this.coreReader.ReadElementContentAsDateTime(localName, namespaceURI);
		}

		// Token: 0x0600017D RID: 381 RVA: 0x0000607C File Offset: 0x0000427C
		public override double ReadElementContentAsDouble()
		{
			this.CheckAsync();
			return this.coreReader.ReadElementContentAsDouble();
		}

		// Token: 0x0600017E RID: 382 RVA: 0x0000608F File Offset: 0x0000428F
		public override double ReadElementContentAsDouble(string localName, string namespaceURI)
		{
			this.CheckAsync();
			return this.coreReader.ReadElementContentAsDouble(localName, namespaceURI);
		}

		// Token: 0x0600017F RID: 383 RVA: 0x000060A4 File Offset: 0x000042A4
		public override int ReadElementContentAsInt()
		{
			this.CheckAsync();
			return this.coreReader.ReadElementContentAsInt();
		}

		// Token: 0x06000180 RID: 384 RVA: 0x000060B7 File Offset: 0x000042B7
		public override int ReadElementContentAsInt(string localName, string namespaceURI)
		{
			this.CheckAsync();
			return this.coreReader.ReadElementContentAsInt(localName, namespaceURI);
		}

		// Token: 0x06000181 RID: 385 RVA: 0x000060CC File Offset: 0x000042CC
		public override long ReadElementContentAsLong()
		{
			this.CheckAsync();
			return this.coreReader.ReadElementContentAsLong();
		}

		// Token: 0x06000182 RID: 386 RVA: 0x000060DF File Offset: 0x000042DF
		public override long ReadElementContentAsLong(string localName, string namespaceURI)
		{
			this.CheckAsync();
			return this.coreReader.ReadElementContentAsLong(localName, namespaceURI);
		}

		// Token: 0x06000183 RID: 387 RVA: 0x000060F4 File Offset: 0x000042F4
		public override string ReadElementContentAsString()
		{
			this.CheckAsync();
			return this.coreReader.ReadElementContentAsString();
		}

		// Token: 0x06000184 RID: 388 RVA: 0x00006107 File Offset: 0x00004307
		public override string ReadElementContentAsString(string localName, string namespaceURI)
		{
			this.CheckAsync();
			return this.coreReader.ReadElementContentAsString(localName, namespaceURI);
		}

		// Token: 0x06000185 RID: 389 RVA: 0x0000611C File Offset: 0x0000431C
		public override object ReadElementContentAs(Type returnType, IXmlNamespaceResolver namespaceResolver)
		{
			this.CheckAsync();
			return this.coreReader.ReadElementContentAs(returnType, namespaceResolver);
		}

		// Token: 0x06000186 RID: 390 RVA: 0x00006131 File Offset: 0x00004331
		public override object ReadElementContentAs(Type returnType, IXmlNamespaceResolver namespaceResolver, string localName, string namespaceURI)
		{
			this.CheckAsync();
			return this.coreReader.ReadElementContentAs(returnType, namespaceResolver, localName, namespaceURI);
		}

		// Token: 0x17000059 RID: 89
		// (get) Token: 0x06000187 RID: 391 RVA: 0x00006149 File Offset: 0x00004349
		public override int AttributeCount
		{
			get
			{
				this.CheckAsync();
				return this.coreReader.AttributeCount;
			}
		}

		// Token: 0x06000188 RID: 392 RVA: 0x0000615C File Offset: 0x0000435C
		public override string GetAttribute(string name)
		{
			this.CheckAsync();
			return this.coreReader.GetAttribute(name);
		}

		// Token: 0x06000189 RID: 393 RVA: 0x00006170 File Offset: 0x00004370
		public override string GetAttribute(string name, string namespaceURI)
		{
			this.CheckAsync();
			return this.coreReader.GetAttribute(name, namespaceURI);
		}

		// Token: 0x0600018A RID: 394 RVA: 0x00006185 File Offset: 0x00004385
		public override string GetAttribute(int i)
		{
			this.CheckAsync();
			return this.coreReader.GetAttribute(i);
		}

		// Token: 0x1700005A RID: 90
		public override string this[int i]
		{
			get
			{
				this.CheckAsync();
				return this.coreReader[i];
			}
		}

		// Token: 0x1700005B RID: 91
		public override string this[string name]
		{
			get
			{
				this.CheckAsync();
				return this.coreReader[name];
			}
		}

		// Token: 0x1700005C RID: 92
		public override string this[string name, string namespaceURI]
		{
			get
			{
				this.CheckAsync();
				return this.coreReader[name, namespaceURI];
			}
		}

		// Token: 0x0600018E RID: 398 RVA: 0x000061D6 File Offset: 0x000043D6
		public override bool MoveToAttribute(string name)
		{
			this.CheckAsync();
			return this.coreReader.MoveToAttribute(name);
		}

		// Token: 0x0600018F RID: 399 RVA: 0x000061EA File Offset: 0x000043EA
		public override bool MoveToAttribute(string name, string ns)
		{
			this.CheckAsync();
			return this.coreReader.MoveToAttribute(name, ns);
		}

		// Token: 0x06000190 RID: 400 RVA: 0x000061FF File Offset: 0x000043FF
		public override void MoveToAttribute(int i)
		{
			this.CheckAsync();
			this.coreReader.MoveToAttribute(i);
		}

		// Token: 0x06000191 RID: 401 RVA: 0x00006213 File Offset: 0x00004413
		public override bool MoveToFirstAttribute()
		{
			this.CheckAsync();
			return this.coreReader.MoveToFirstAttribute();
		}

		// Token: 0x06000192 RID: 402 RVA: 0x00006226 File Offset: 0x00004426
		public override bool MoveToNextAttribute()
		{
			this.CheckAsync();
			return this.coreReader.MoveToNextAttribute();
		}

		// Token: 0x06000193 RID: 403 RVA: 0x00006239 File Offset: 0x00004439
		public override bool MoveToElement()
		{
			this.CheckAsync();
			return this.coreReader.MoveToElement();
		}

		// Token: 0x06000194 RID: 404 RVA: 0x0000624C File Offset: 0x0000444C
		public override bool ReadAttributeValue()
		{
			this.CheckAsync();
			return this.coreReader.ReadAttributeValue();
		}

		// Token: 0x06000195 RID: 405 RVA: 0x0000625F File Offset: 0x0000445F
		public override bool Read()
		{
			this.CheckAsync();
			return this.coreReader.Read();
		}

		// Token: 0x1700005D RID: 93
		// (get) Token: 0x06000196 RID: 406 RVA: 0x00006272 File Offset: 0x00004472
		public override bool EOF
		{
			get
			{
				this.CheckAsync();
				return this.coreReader.EOF;
			}
		}

		// Token: 0x06000197 RID: 407 RVA: 0x00006285 File Offset: 0x00004485
		public override void Close()
		{
			this.CheckAsync();
			this.coreReader.Close();
		}

		// Token: 0x1700005E RID: 94
		// (get) Token: 0x06000198 RID: 408 RVA: 0x00006298 File Offset: 0x00004498
		public override ReadState ReadState
		{
			get
			{
				this.CheckAsync();
				return this.coreReader.ReadState;
			}
		}

		// Token: 0x06000199 RID: 409 RVA: 0x000062AB File Offset: 0x000044AB
		public override void Skip()
		{
			this.CheckAsync();
			this.coreReader.Skip();
		}

		// Token: 0x1700005F RID: 95
		// (get) Token: 0x0600019A RID: 410 RVA: 0x000062BE File Offset: 0x000044BE
		public override XmlNameTable NameTable
		{
			get
			{
				this.CheckAsync();
				return this.coreReader.NameTable;
			}
		}

		// Token: 0x0600019B RID: 411 RVA: 0x000062D1 File Offset: 0x000044D1
		public override string LookupNamespace(string prefix)
		{
			this.CheckAsync();
			return this.coreReader.LookupNamespace(prefix);
		}

		// Token: 0x17000060 RID: 96
		// (get) Token: 0x0600019C RID: 412 RVA: 0x000062E5 File Offset: 0x000044E5
		public override bool CanResolveEntity
		{
			get
			{
				this.CheckAsync();
				return this.coreReader.CanResolveEntity;
			}
		}

		// Token: 0x0600019D RID: 413 RVA: 0x000062F8 File Offset: 0x000044F8
		public override void ResolveEntity()
		{
			this.CheckAsync();
			this.coreReader.ResolveEntity();
		}

		// Token: 0x17000061 RID: 97
		// (get) Token: 0x0600019E RID: 414 RVA: 0x0000630B File Offset: 0x0000450B
		public override bool CanReadBinaryContent
		{
			get
			{
				this.CheckAsync();
				return this.coreReader.CanReadBinaryContent;
			}
		}

		// Token: 0x0600019F RID: 415 RVA: 0x0000631E File Offset: 0x0000451E
		public override int ReadContentAsBase64(byte[] buffer, int index, int count)
		{
			this.CheckAsync();
			return this.coreReader.ReadContentAsBase64(buffer, index, count);
		}

		// Token: 0x060001A0 RID: 416 RVA: 0x00006334 File Offset: 0x00004534
		public override int ReadElementContentAsBase64(byte[] buffer, int index, int count)
		{
			this.CheckAsync();
			return this.coreReader.ReadElementContentAsBase64(buffer, index, count);
		}

		// Token: 0x060001A1 RID: 417 RVA: 0x0000634A File Offset: 0x0000454A
		public override int ReadContentAsBinHex(byte[] buffer, int index, int count)
		{
			this.CheckAsync();
			return this.coreReader.ReadContentAsBinHex(buffer, index, count);
		}

		// Token: 0x060001A2 RID: 418 RVA: 0x00006360 File Offset: 0x00004560
		public override int ReadElementContentAsBinHex(byte[] buffer, int index, int count)
		{
			this.CheckAsync();
			return this.coreReader.ReadElementContentAsBinHex(buffer, index, count);
		}

		// Token: 0x17000062 RID: 98
		// (get) Token: 0x060001A3 RID: 419 RVA: 0x00006376 File Offset: 0x00004576
		public override bool CanReadValueChunk
		{
			get
			{
				this.CheckAsync();
				return this.coreReader.CanReadValueChunk;
			}
		}

		// Token: 0x060001A4 RID: 420 RVA: 0x00006389 File Offset: 0x00004589
		public override int ReadValueChunk(char[] buffer, int index, int count)
		{
			this.CheckAsync();
			return this.coreReader.ReadValueChunk(buffer, index, count);
		}

		// Token: 0x060001A5 RID: 421 RVA: 0x0000639F File Offset: 0x0000459F
		public override string ReadString()
		{
			this.CheckAsync();
			return this.coreReader.ReadString();
		}

		// Token: 0x060001A6 RID: 422 RVA: 0x000063B2 File Offset: 0x000045B2
		public override XmlNodeType MoveToContent()
		{
			this.CheckAsync();
			return this.coreReader.MoveToContent();
		}

		// Token: 0x060001A7 RID: 423 RVA: 0x000063C5 File Offset: 0x000045C5
		public override void ReadStartElement()
		{
			this.CheckAsync();
			this.coreReader.ReadStartElement();
		}

		// Token: 0x060001A8 RID: 424 RVA: 0x000063D8 File Offset: 0x000045D8
		public override void ReadStartElement(string name)
		{
			this.CheckAsync();
			this.coreReader.ReadStartElement(name);
		}

		// Token: 0x060001A9 RID: 425 RVA: 0x000063EC File Offset: 0x000045EC
		public override void ReadStartElement(string localname, string ns)
		{
			this.CheckAsync();
			this.coreReader.ReadStartElement(localname, ns);
		}

		// Token: 0x060001AA RID: 426 RVA: 0x00006401 File Offset: 0x00004601
		public override string ReadElementString()
		{
			this.CheckAsync();
			return this.coreReader.ReadElementString();
		}

		// Token: 0x060001AB RID: 427 RVA: 0x00006414 File Offset: 0x00004614
		public override string ReadElementString(string name)
		{
			this.CheckAsync();
			return this.coreReader.ReadElementString(name);
		}

		// Token: 0x060001AC RID: 428 RVA: 0x00006428 File Offset: 0x00004628
		public override string ReadElementString(string localname, string ns)
		{
			this.CheckAsync();
			return this.coreReader.ReadElementString(localname, ns);
		}

		// Token: 0x060001AD RID: 429 RVA: 0x0000643D File Offset: 0x0000463D
		public override void ReadEndElement()
		{
			this.CheckAsync();
			this.coreReader.ReadEndElement();
		}

		// Token: 0x060001AE RID: 430 RVA: 0x00006450 File Offset: 0x00004650
		public override bool IsStartElement()
		{
			this.CheckAsync();
			return this.coreReader.IsStartElement();
		}

		// Token: 0x060001AF RID: 431 RVA: 0x00006463 File Offset: 0x00004663
		public override bool IsStartElement(string name)
		{
			this.CheckAsync();
			return this.coreReader.IsStartElement(name);
		}

		// Token: 0x060001B0 RID: 432 RVA: 0x00006477 File Offset: 0x00004677
		public override bool IsStartElement(string localname, string ns)
		{
			this.CheckAsync();
			return this.coreReader.IsStartElement(localname, ns);
		}

		// Token: 0x060001B1 RID: 433 RVA: 0x0000648C File Offset: 0x0000468C
		public override bool ReadToFollowing(string name)
		{
			this.CheckAsync();
			return this.coreReader.ReadToFollowing(name);
		}

		// Token: 0x060001B2 RID: 434 RVA: 0x000064A0 File Offset: 0x000046A0
		public override bool ReadToFollowing(string localName, string namespaceURI)
		{
			this.CheckAsync();
			return this.coreReader.ReadToFollowing(localName, namespaceURI);
		}

		// Token: 0x060001B3 RID: 435 RVA: 0x000064B5 File Offset: 0x000046B5
		public override bool ReadToDescendant(string name)
		{
			this.CheckAsync();
			return this.coreReader.ReadToDescendant(name);
		}

		// Token: 0x060001B4 RID: 436 RVA: 0x000064C9 File Offset: 0x000046C9
		public override bool ReadToDescendant(string localName, string namespaceURI)
		{
			this.CheckAsync();
			return this.coreReader.ReadToDescendant(localName, namespaceURI);
		}

		// Token: 0x060001B5 RID: 437 RVA: 0x000064DE File Offset: 0x000046DE
		public override bool ReadToNextSibling(string name)
		{
			this.CheckAsync();
			return this.coreReader.ReadToNextSibling(name);
		}

		// Token: 0x060001B6 RID: 438 RVA: 0x000064F2 File Offset: 0x000046F2
		public override bool ReadToNextSibling(string localName, string namespaceURI)
		{
			this.CheckAsync();
			return this.coreReader.ReadToNextSibling(localName, namespaceURI);
		}

		// Token: 0x060001B7 RID: 439 RVA: 0x00006507 File Offset: 0x00004707
		public override string ReadInnerXml()
		{
			this.CheckAsync();
			return this.coreReader.ReadInnerXml();
		}

		// Token: 0x060001B8 RID: 440 RVA: 0x0000651A File Offset: 0x0000471A
		public override string ReadOuterXml()
		{
			this.CheckAsync();
			return this.coreReader.ReadOuterXml();
		}

		// Token: 0x060001B9 RID: 441 RVA: 0x0000652D File Offset: 0x0000472D
		public override XmlReader ReadSubtree()
		{
			this.CheckAsync();
			return XmlAsyncCheckReader.CreateAsyncCheckWrapper(this.coreReader.ReadSubtree());
		}

		// Token: 0x17000063 RID: 99
		// (get) Token: 0x060001BA RID: 442 RVA: 0x00006545 File Offset: 0x00004745
		public override bool HasAttributes
		{
			get
			{
				this.CheckAsync();
				return this.coreReader.HasAttributes;
			}
		}

		// Token: 0x060001BB RID: 443 RVA: 0x00006558 File Offset: 0x00004758
		protected override void Dispose(bool disposing)
		{
			this.CheckAsync();
			this.coreReader.Dispose();
		}

		// Token: 0x17000064 RID: 100
		// (get) Token: 0x060001BC RID: 444 RVA: 0x0000656B File Offset: 0x0000476B
		internal override XmlNamespaceManager NamespaceManager
		{
			get
			{
				this.CheckAsync();
				return this.coreReader.NamespaceManager;
			}
		}

		// Token: 0x17000065 RID: 101
		// (get) Token: 0x060001BD RID: 445 RVA: 0x0000657E File Offset: 0x0000477E
		internal override IDtdInfo DtdInfo
		{
			get
			{
				this.CheckAsync();
				return this.coreReader.DtdInfo;
			}
		}

		// Token: 0x040000A7 RID: 167
		private readonly XmlReader coreReader;

		// Token: 0x040000A8 RID: 168
		private Task lastTask = AsyncHelper.DoneTask;
	}
}
