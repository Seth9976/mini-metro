using System;
using System.Xml.Schema;

namespace System.Xml.Serialization
{
	// Token: 0x02000154 RID: 340
	internal class XmlCountingReader : XmlReader, IXmlTextParser, IXmlLineInfo
	{
		// Token: 0x060010E9 RID: 4329 RVA: 0x0004D4CF File Offset: 0x0004B6CF
		internal XmlCountingReader(XmlReader xmlReader)
		{
			if (xmlReader == null)
			{
				throw new ArgumentNullException("xmlReader");
			}
			this.innerReader = xmlReader;
			this.advanceCount = 0;
		}

		// Token: 0x17000465 RID: 1125
		// (get) Token: 0x060010EA RID: 4330 RVA: 0x0004D4F3 File Offset: 0x0004B6F3
		internal int AdvanceCount
		{
			get
			{
				return this.advanceCount;
			}
		}

		// Token: 0x060010EB RID: 4331 RVA: 0x0004D4FB File Offset: 0x0004B6FB
		private void IncrementCount()
		{
			if (this.advanceCount == 2147483647)
			{
				this.advanceCount = 0;
				return;
			}
			this.advanceCount++;
		}

		// Token: 0x17000466 RID: 1126
		// (get) Token: 0x060010EC RID: 4332 RVA: 0x0004D520 File Offset: 0x0004B720
		public override XmlReaderSettings Settings
		{
			get
			{
				return this.innerReader.Settings;
			}
		}

		// Token: 0x17000467 RID: 1127
		// (get) Token: 0x060010ED RID: 4333 RVA: 0x0004D52D File Offset: 0x0004B72D
		public override XmlNodeType NodeType
		{
			get
			{
				return this.innerReader.NodeType;
			}
		}

		// Token: 0x17000468 RID: 1128
		// (get) Token: 0x060010EE RID: 4334 RVA: 0x0004D53A File Offset: 0x0004B73A
		public override string Name
		{
			get
			{
				return this.innerReader.Name;
			}
		}

		// Token: 0x17000469 RID: 1129
		// (get) Token: 0x060010EF RID: 4335 RVA: 0x0004D547 File Offset: 0x0004B747
		public override string LocalName
		{
			get
			{
				return this.innerReader.LocalName;
			}
		}

		// Token: 0x1700046A RID: 1130
		// (get) Token: 0x060010F0 RID: 4336 RVA: 0x0004D554 File Offset: 0x0004B754
		public override string NamespaceURI
		{
			get
			{
				return this.innerReader.NamespaceURI;
			}
		}

		// Token: 0x1700046B RID: 1131
		// (get) Token: 0x060010F1 RID: 4337 RVA: 0x0004D561 File Offset: 0x0004B761
		public override string Prefix
		{
			get
			{
				return this.innerReader.Prefix;
			}
		}

		// Token: 0x1700046C RID: 1132
		// (get) Token: 0x060010F2 RID: 4338 RVA: 0x0004D56E File Offset: 0x0004B76E
		public override bool HasValue
		{
			get
			{
				return this.innerReader.HasValue;
			}
		}

		// Token: 0x1700046D RID: 1133
		// (get) Token: 0x060010F3 RID: 4339 RVA: 0x0004D57B File Offset: 0x0004B77B
		public override string Value
		{
			get
			{
				return this.innerReader.Value;
			}
		}

		// Token: 0x1700046E RID: 1134
		// (get) Token: 0x060010F4 RID: 4340 RVA: 0x0004D588 File Offset: 0x0004B788
		public override int Depth
		{
			get
			{
				return this.innerReader.Depth;
			}
		}

		// Token: 0x1700046F RID: 1135
		// (get) Token: 0x060010F5 RID: 4341 RVA: 0x0004D595 File Offset: 0x0004B795
		public override string BaseURI
		{
			get
			{
				return this.innerReader.BaseURI;
			}
		}

		// Token: 0x17000470 RID: 1136
		// (get) Token: 0x060010F6 RID: 4342 RVA: 0x0004D5A2 File Offset: 0x0004B7A2
		public override bool IsEmptyElement
		{
			get
			{
				return this.innerReader.IsEmptyElement;
			}
		}

		// Token: 0x17000471 RID: 1137
		// (get) Token: 0x060010F7 RID: 4343 RVA: 0x0004D5AF File Offset: 0x0004B7AF
		public override bool IsDefault
		{
			get
			{
				return this.innerReader.IsDefault;
			}
		}

		// Token: 0x17000472 RID: 1138
		// (get) Token: 0x060010F8 RID: 4344 RVA: 0x0004D5BC File Offset: 0x0004B7BC
		public override char QuoteChar
		{
			get
			{
				return this.innerReader.QuoteChar;
			}
		}

		// Token: 0x17000473 RID: 1139
		// (get) Token: 0x060010F9 RID: 4345 RVA: 0x0004D5C9 File Offset: 0x0004B7C9
		public override XmlSpace XmlSpace
		{
			get
			{
				return this.innerReader.XmlSpace;
			}
		}

		// Token: 0x17000474 RID: 1140
		// (get) Token: 0x060010FA RID: 4346 RVA: 0x0004D5D6 File Offset: 0x0004B7D6
		public override string XmlLang
		{
			get
			{
				return this.innerReader.XmlLang;
			}
		}

		// Token: 0x17000475 RID: 1141
		// (get) Token: 0x060010FB RID: 4347 RVA: 0x0004D5E3 File Offset: 0x0004B7E3
		public override IXmlSchemaInfo SchemaInfo
		{
			get
			{
				return this.innerReader.SchemaInfo;
			}
		}

		// Token: 0x17000476 RID: 1142
		// (get) Token: 0x060010FC RID: 4348 RVA: 0x0004D5F0 File Offset: 0x0004B7F0
		public override Type ValueType
		{
			get
			{
				return this.innerReader.ValueType;
			}
		}

		// Token: 0x17000477 RID: 1143
		// (get) Token: 0x060010FD RID: 4349 RVA: 0x0004D5FD File Offset: 0x0004B7FD
		public override int AttributeCount
		{
			get
			{
				return this.innerReader.AttributeCount;
			}
		}

		// Token: 0x17000478 RID: 1144
		public override string this[int i]
		{
			get
			{
				return this.innerReader[i];
			}
		}

		// Token: 0x17000479 RID: 1145
		public override string this[string name]
		{
			get
			{
				return this.innerReader[name];
			}
		}

		// Token: 0x1700047A RID: 1146
		public override string this[string name, string namespaceURI]
		{
			get
			{
				return this.innerReader[name, namespaceURI];
			}
		}

		// Token: 0x1700047B RID: 1147
		// (get) Token: 0x06001101 RID: 4353 RVA: 0x0004D635 File Offset: 0x0004B835
		public override bool EOF
		{
			get
			{
				return this.innerReader.EOF;
			}
		}

		// Token: 0x1700047C RID: 1148
		// (get) Token: 0x06001102 RID: 4354 RVA: 0x0004D642 File Offset: 0x0004B842
		public override ReadState ReadState
		{
			get
			{
				return this.innerReader.ReadState;
			}
		}

		// Token: 0x1700047D RID: 1149
		// (get) Token: 0x06001103 RID: 4355 RVA: 0x0004D64F File Offset: 0x0004B84F
		public override XmlNameTable NameTable
		{
			get
			{
				return this.innerReader.NameTable;
			}
		}

		// Token: 0x1700047E RID: 1150
		// (get) Token: 0x06001104 RID: 4356 RVA: 0x0004D65C File Offset: 0x0004B85C
		public override bool CanResolveEntity
		{
			get
			{
				return this.innerReader.CanResolveEntity;
			}
		}

		// Token: 0x1700047F RID: 1151
		// (get) Token: 0x06001105 RID: 4357 RVA: 0x0004D669 File Offset: 0x0004B869
		public override bool CanReadBinaryContent
		{
			get
			{
				return this.innerReader.CanReadBinaryContent;
			}
		}

		// Token: 0x17000480 RID: 1152
		// (get) Token: 0x06001106 RID: 4358 RVA: 0x0004D676 File Offset: 0x0004B876
		public override bool CanReadValueChunk
		{
			get
			{
				return this.innerReader.CanReadValueChunk;
			}
		}

		// Token: 0x17000481 RID: 1153
		// (get) Token: 0x06001107 RID: 4359 RVA: 0x0004D683 File Offset: 0x0004B883
		public override bool HasAttributes
		{
			get
			{
				return this.innerReader.HasAttributes;
			}
		}

		// Token: 0x06001108 RID: 4360 RVA: 0x0004D690 File Offset: 0x0004B890
		public override void Close()
		{
			this.innerReader.Close();
		}

		// Token: 0x06001109 RID: 4361 RVA: 0x0004D69D File Offset: 0x0004B89D
		public override string GetAttribute(string name)
		{
			return this.innerReader.GetAttribute(name);
		}

		// Token: 0x0600110A RID: 4362 RVA: 0x0004D6AB File Offset: 0x0004B8AB
		public override string GetAttribute(string name, string namespaceURI)
		{
			return this.innerReader.GetAttribute(name, namespaceURI);
		}

		// Token: 0x0600110B RID: 4363 RVA: 0x0004D6BA File Offset: 0x0004B8BA
		public override string GetAttribute(int i)
		{
			return this.innerReader.GetAttribute(i);
		}

		// Token: 0x0600110C RID: 4364 RVA: 0x0004D6C8 File Offset: 0x0004B8C8
		public override bool MoveToAttribute(string name)
		{
			return this.innerReader.MoveToAttribute(name);
		}

		// Token: 0x0600110D RID: 4365 RVA: 0x0004D6D6 File Offset: 0x0004B8D6
		public override bool MoveToAttribute(string name, string ns)
		{
			return this.innerReader.MoveToAttribute(name, ns);
		}

		// Token: 0x0600110E RID: 4366 RVA: 0x0004D6E5 File Offset: 0x0004B8E5
		public override void MoveToAttribute(int i)
		{
			this.innerReader.MoveToAttribute(i);
		}

		// Token: 0x0600110F RID: 4367 RVA: 0x0004D6F3 File Offset: 0x0004B8F3
		public override bool MoveToFirstAttribute()
		{
			return this.innerReader.MoveToFirstAttribute();
		}

		// Token: 0x06001110 RID: 4368 RVA: 0x0004D700 File Offset: 0x0004B900
		public override bool MoveToNextAttribute()
		{
			return this.innerReader.MoveToNextAttribute();
		}

		// Token: 0x06001111 RID: 4369 RVA: 0x0004D70D File Offset: 0x0004B90D
		public override bool MoveToElement()
		{
			return this.innerReader.MoveToElement();
		}

		// Token: 0x06001112 RID: 4370 RVA: 0x0004D71A File Offset: 0x0004B91A
		public override string LookupNamespace(string prefix)
		{
			return this.innerReader.LookupNamespace(prefix);
		}

		// Token: 0x06001113 RID: 4371 RVA: 0x0004D728 File Offset: 0x0004B928
		public override bool ReadAttributeValue()
		{
			return this.innerReader.ReadAttributeValue();
		}

		// Token: 0x06001114 RID: 4372 RVA: 0x0004D735 File Offset: 0x0004B935
		public override void ResolveEntity()
		{
			this.innerReader.ResolveEntity();
		}

		// Token: 0x06001115 RID: 4373 RVA: 0x0004D742 File Offset: 0x0004B942
		public override bool IsStartElement()
		{
			return this.innerReader.IsStartElement();
		}

		// Token: 0x06001116 RID: 4374 RVA: 0x0004D74F File Offset: 0x0004B94F
		public override bool IsStartElement(string name)
		{
			return this.innerReader.IsStartElement(name);
		}

		// Token: 0x06001117 RID: 4375 RVA: 0x0004D75D File Offset: 0x0004B95D
		public override bool IsStartElement(string localname, string ns)
		{
			return this.innerReader.IsStartElement(localname, ns);
		}

		// Token: 0x06001118 RID: 4376 RVA: 0x0004D76C File Offset: 0x0004B96C
		public override XmlReader ReadSubtree()
		{
			return this.innerReader.ReadSubtree();
		}

		// Token: 0x06001119 RID: 4377 RVA: 0x0004D779 File Offset: 0x0004B979
		public override XmlNodeType MoveToContent()
		{
			return this.innerReader.MoveToContent();
		}

		// Token: 0x0600111A RID: 4378 RVA: 0x0004D786 File Offset: 0x0004B986
		public override bool Read()
		{
			this.IncrementCount();
			return this.innerReader.Read();
		}

		// Token: 0x0600111B RID: 4379 RVA: 0x0004D799 File Offset: 0x0004B999
		public override void Skip()
		{
			this.IncrementCount();
			this.innerReader.Skip();
		}

		// Token: 0x0600111C RID: 4380 RVA: 0x0004D7AC File Offset: 0x0004B9AC
		public override string ReadInnerXml()
		{
			if (this.innerReader.NodeType != XmlNodeType.Attribute)
			{
				this.IncrementCount();
			}
			return this.innerReader.ReadInnerXml();
		}

		// Token: 0x0600111D RID: 4381 RVA: 0x0004D7CD File Offset: 0x0004B9CD
		public override string ReadOuterXml()
		{
			if (this.innerReader.NodeType != XmlNodeType.Attribute)
			{
				this.IncrementCount();
			}
			return this.innerReader.ReadOuterXml();
		}

		// Token: 0x0600111E RID: 4382 RVA: 0x0004D7EE File Offset: 0x0004B9EE
		public override object ReadContentAsObject()
		{
			this.IncrementCount();
			return this.innerReader.ReadContentAsObject();
		}

		// Token: 0x0600111F RID: 4383 RVA: 0x0004D801 File Offset: 0x0004BA01
		public override bool ReadContentAsBoolean()
		{
			this.IncrementCount();
			return this.innerReader.ReadContentAsBoolean();
		}

		// Token: 0x06001120 RID: 4384 RVA: 0x0004D814 File Offset: 0x0004BA14
		public override DateTime ReadContentAsDateTime()
		{
			this.IncrementCount();
			return this.innerReader.ReadContentAsDateTime();
		}

		// Token: 0x06001121 RID: 4385 RVA: 0x0004D827 File Offset: 0x0004BA27
		public override double ReadContentAsDouble()
		{
			this.IncrementCount();
			return this.innerReader.ReadContentAsDouble();
		}

		// Token: 0x06001122 RID: 4386 RVA: 0x0004D83A File Offset: 0x0004BA3A
		public override int ReadContentAsInt()
		{
			this.IncrementCount();
			return this.innerReader.ReadContentAsInt();
		}

		// Token: 0x06001123 RID: 4387 RVA: 0x0004D84D File Offset: 0x0004BA4D
		public override long ReadContentAsLong()
		{
			this.IncrementCount();
			return this.innerReader.ReadContentAsLong();
		}

		// Token: 0x06001124 RID: 4388 RVA: 0x0004D860 File Offset: 0x0004BA60
		public override string ReadContentAsString()
		{
			this.IncrementCount();
			return this.innerReader.ReadContentAsString();
		}

		// Token: 0x06001125 RID: 4389 RVA: 0x0004D873 File Offset: 0x0004BA73
		public override object ReadContentAs(Type returnType, IXmlNamespaceResolver namespaceResolver)
		{
			this.IncrementCount();
			return this.innerReader.ReadContentAs(returnType, namespaceResolver);
		}

		// Token: 0x06001126 RID: 4390 RVA: 0x0004D888 File Offset: 0x0004BA88
		public override object ReadElementContentAsObject()
		{
			this.IncrementCount();
			return this.innerReader.ReadElementContentAsObject();
		}

		// Token: 0x06001127 RID: 4391 RVA: 0x0004D89B File Offset: 0x0004BA9B
		public override object ReadElementContentAsObject(string localName, string namespaceURI)
		{
			this.IncrementCount();
			return this.innerReader.ReadElementContentAsObject(localName, namespaceURI);
		}

		// Token: 0x06001128 RID: 4392 RVA: 0x0004D8B0 File Offset: 0x0004BAB0
		public override bool ReadElementContentAsBoolean()
		{
			this.IncrementCount();
			return this.innerReader.ReadElementContentAsBoolean();
		}

		// Token: 0x06001129 RID: 4393 RVA: 0x0004D8C3 File Offset: 0x0004BAC3
		public override bool ReadElementContentAsBoolean(string localName, string namespaceURI)
		{
			this.IncrementCount();
			return this.innerReader.ReadElementContentAsBoolean(localName, namespaceURI);
		}

		// Token: 0x0600112A RID: 4394 RVA: 0x0004D8D8 File Offset: 0x0004BAD8
		public override DateTime ReadElementContentAsDateTime()
		{
			this.IncrementCount();
			return this.innerReader.ReadElementContentAsDateTime();
		}

		// Token: 0x0600112B RID: 4395 RVA: 0x0004D8EB File Offset: 0x0004BAEB
		public override DateTime ReadElementContentAsDateTime(string localName, string namespaceURI)
		{
			this.IncrementCount();
			return this.innerReader.ReadElementContentAsDateTime(localName, namespaceURI);
		}

		// Token: 0x0600112C RID: 4396 RVA: 0x0004D900 File Offset: 0x0004BB00
		public override double ReadElementContentAsDouble()
		{
			this.IncrementCount();
			return this.innerReader.ReadElementContentAsDouble();
		}

		// Token: 0x0600112D RID: 4397 RVA: 0x0004D913 File Offset: 0x0004BB13
		public override double ReadElementContentAsDouble(string localName, string namespaceURI)
		{
			this.IncrementCount();
			return this.innerReader.ReadElementContentAsDouble(localName, namespaceURI);
		}

		// Token: 0x0600112E RID: 4398 RVA: 0x0004D928 File Offset: 0x0004BB28
		public override int ReadElementContentAsInt()
		{
			this.IncrementCount();
			return this.innerReader.ReadElementContentAsInt();
		}

		// Token: 0x0600112F RID: 4399 RVA: 0x0004D93B File Offset: 0x0004BB3B
		public override int ReadElementContentAsInt(string localName, string namespaceURI)
		{
			this.IncrementCount();
			return this.innerReader.ReadElementContentAsInt(localName, namespaceURI);
		}

		// Token: 0x06001130 RID: 4400 RVA: 0x0004D950 File Offset: 0x0004BB50
		public override long ReadElementContentAsLong()
		{
			this.IncrementCount();
			return this.innerReader.ReadElementContentAsLong();
		}

		// Token: 0x06001131 RID: 4401 RVA: 0x0004D963 File Offset: 0x0004BB63
		public override long ReadElementContentAsLong(string localName, string namespaceURI)
		{
			this.IncrementCount();
			return this.innerReader.ReadElementContentAsLong(localName, namespaceURI);
		}

		// Token: 0x06001132 RID: 4402 RVA: 0x0004D978 File Offset: 0x0004BB78
		public override string ReadElementContentAsString()
		{
			this.IncrementCount();
			return this.innerReader.ReadElementContentAsString();
		}

		// Token: 0x06001133 RID: 4403 RVA: 0x0004D98B File Offset: 0x0004BB8B
		public override string ReadElementContentAsString(string localName, string namespaceURI)
		{
			this.IncrementCount();
			return this.innerReader.ReadElementContentAsString(localName, namespaceURI);
		}

		// Token: 0x06001134 RID: 4404 RVA: 0x0004D9A0 File Offset: 0x0004BBA0
		public override object ReadElementContentAs(Type returnType, IXmlNamespaceResolver namespaceResolver)
		{
			this.IncrementCount();
			return this.innerReader.ReadElementContentAs(returnType, namespaceResolver);
		}

		// Token: 0x06001135 RID: 4405 RVA: 0x0004D9B5 File Offset: 0x0004BBB5
		public override object ReadElementContentAs(Type returnType, IXmlNamespaceResolver namespaceResolver, string localName, string namespaceURI)
		{
			this.IncrementCount();
			return this.innerReader.ReadElementContentAs(returnType, namespaceResolver, localName, namespaceURI);
		}

		// Token: 0x06001136 RID: 4406 RVA: 0x0004D9CD File Offset: 0x0004BBCD
		public override int ReadContentAsBase64(byte[] buffer, int index, int count)
		{
			this.IncrementCount();
			return this.innerReader.ReadContentAsBase64(buffer, index, count);
		}

		// Token: 0x06001137 RID: 4407 RVA: 0x0004D9E3 File Offset: 0x0004BBE3
		public override int ReadElementContentAsBase64(byte[] buffer, int index, int count)
		{
			this.IncrementCount();
			return this.innerReader.ReadElementContentAsBase64(buffer, index, count);
		}

		// Token: 0x06001138 RID: 4408 RVA: 0x0004D9F9 File Offset: 0x0004BBF9
		public override int ReadContentAsBinHex(byte[] buffer, int index, int count)
		{
			this.IncrementCount();
			return this.innerReader.ReadContentAsBinHex(buffer, index, count);
		}

		// Token: 0x06001139 RID: 4409 RVA: 0x0004DA0F File Offset: 0x0004BC0F
		public override int ReadElementContentAsBinHex(byte[] buffer, int index, int count)
		{
			this.IncrementCount();
			return this.innerReader.ReadElementContentAsBinHex(buffer, index, count);
		}

		// Token: 0x0600113A RID: 4410 RVA: 0x0004DA25 File Offset: 0x0004BC25
		public override int ReadValueChunk(char[] buffer, int index, int count)
		{
			this.IncrementCount();
			return this.innerReader.ReadValueChunk(buffer, index, count);
		}

		// Token: 0x0600113B RID: 4411 RVA: 0x0004DA3B File Offset: 0x0004BC3B
		public override string ReadString()
		{
			this.IncrementCount();
			return this.innerReader.ReadString();
		}

		// Token: 0x0600113C RID: 4412 RVA: 0x0004DA4E File Offset: 0x0004BC4E
		public override void ReadStartElement()
		{
			this.IncrementCount();
			this.innerReader.ReadStartElement();
		}

		// Token: 0x0600113D RID: 4413 RVA: 0x0004DA61 File Offset: 0x0004BC61
		public override void ReadStartElement(string name)
		{
			this.IncrementCount();
			this.innerReader.ReadStartElement(name);
		}

		// Token: 0x0600113E RID: 4414 RVA: 0x0004DA75 File Offset: 0x0004BC75
		public override void ReadStartElement(string localname, string ns)
		{
			this.IncrementCount();
			this.innerReader.ReadStartElement(localname, ns);
		}

		// Token: 0x0600113F RID: 4415 RVA: 0x0004DA8A File Offset: 0x0004BC8A
		public override string ReadElementString()
		{
			this.IncrementCount();
			return this.innerReader.ReadElementString();
		}

		// Token: 0x06001140 RID: 4416 RVA: 0x0004DA9D File Offset: 0x0004BC9D
		public override string ReadElementString(string name)
		{
			this.IncrementCount();
			return this.innerReader.ReadElementString(name);
		}

		// Token: 0x06001141 RID: 4417 RVA: 0x0004DAB1 File Offset: 0x0004BCB1
		public override string ReadElementString(string localname, string ns)
		{
			this.IncrementCount();
			return this.innerReader.ReadElementString(localname, ns);
		}

		// Token: 0x06001142 RID: 4418 RVA: 0x0004DAC6 File Offset: 0x0004BCC6
		public override void ReadEndElement()
		{
			this.IncrementCount();
			this.innerReader.ReadEndElement();
		}

		// Token: 0x06001143 RID: 4419 RVA: 0x0004DAD9 File Offset: 0x0004BCD9
		public override bool ReadToFollowing(string name)
		{
			this.IncrementCount();
			return this.ReadToFollowing(name);
		}

		// Token: 0x06001144 RID: 4420 RVA: 0x0004DAE8 File Offset: 0x0004BCE8
		public override bool ReadToFollowing(string localName, string namespaceURI)
		{
			this.IncrementCount();
			return this.innerReader.ReadToFollowing(localName, namespaceURI);
		}

		// Token: 0x06001145 RID: 4421 RVA: 0x0004DAFD File Offset: 0x0004BCFD
		public override bool ReadToDescendant(string name)
		{
			this.IncrementCount();
			return this.innerReader.ReadToDescendant(name);
		}

		// Token: 0x06001146 RID: 4422 RVA: 0x0004DB11 File Offset: 0x0004BD11
		public override bool ReadToDescendant(string localName, string namespaceURI)
		{
			this.IncrementCount();
			return this.innerReader.ReadToDescendant(localName, namespaceURI);
		}

		// Token: 0x06001147 RID: 4423 RVA: 0x0004DB26 File Offset: 0x0004BD26
		public override bool ReadToNextSibling(string name)
		{
			this.IncrementCount();
			return this.innerReader.ReadToNextSibling(name);
		}

		// Token: 0x06001148 RID: 4424 RVA: 0x0004DB3A File Offset: 0x0004BD3A
		public override bool ReadToNextSibling(string localName, string namespaceURI)
		{
			this.IncrementCount();
			return this.innerReader.ReadToNextSibling(localName, namespaceURI);
		}

		// Token: 0x06001149 RID: 4425 RVA: 0x0004DB50 File Offset: 0x0004BD50
		protected override void Dispose(bool disposing)
		{
			try
			{
				if (disposing)
				{
					IDisposable disposable = this.innerReader;
					if (disposable != null)
					{
						disposable.Dispose();
					}
				}
			}
			finally
			{
				base.Dispose(disposing);
			}
		}

		// Token: 0x17000482 RID: 1154
		// (get) Token: 0x0600114A RID: 4426 RVA: 0x0004DB8C File Offset: 0x0004BD8C
		// (set) Token: 0x0600114B RID: 4427 RVA: 0x0004DBC8 File Offset: 0x0004BDC8
		bool IXmlTextParser.Normalized
		{
			get
			{
				XmlTextReader xmlTextReader = this.innerReader as XmlTextReader;
				if (xmlTextReader == null)
				{
					IXmlTextParser xmlTextParser = this.innerReader as IXmlTextParser;
					return xmlTextParser != null && xmlTextParser.Normalized;
				}
				return xmlTextReader.Normalization;
			}
			set
			{
				XmlTextReader xmlTextReader = this.innerReader as XmlTextReader;
				if (xmlTextReader == null)
				{
					IXmlTextParser xmlTextParser = this.innerReader as IXmlTextParser;
					if (xmlTextParser != null)
					{
						xmlTextParser.Normalized = value;
						return;
					}
				}
				else
				{
					xmlTextReader.Normalization = value;
				}
			}
		}

		// Token: 0x17000483 RID: 1155
		// (get) Token: 0x0600114C RID: 4428 RVA: 0x0004DC04 File Offset: 0x0004BE04
		// (set) Token: 0x0600114D RID: 4429 RVA: 0x0004DC40 File Offset: 0x0004BE40
		WhitespaceHandling IXmlTextParser.WhitespaceHandling
		{
			get
			{
				XmlTextReader xmlTextReader = this.innerReader as XmlTextReader;
				if (xmlTextReader != null)
				{
					return xmlTextReader.WhitespaceHandling;
				}
				IXmlTextParser xmlTextParser = this.innerReader as IXmlTextParser;
				if (xmlTextParser != null)
				{
					return xmlTextParser.WhitespaceHandling;
				}
				return WhitespaceHandling.None;
			}
			set
			{
				XmlTextReader xmlTextReader = this.innerReader as XmlTextReader;
				if (xmlTextReader == null)
				{
					IXmlTextParser xmlTextParser = this.innerReader as IXmlTextParser;
					if (xmlTextParser != null)
					{
						xmlTextParser.WhitespaceHandling = value;
						return;
					}
				}
				else
				{
					xmlTextReader.WhitespaceHandling = value;
				}
			}
		}

		// Token: 0x0600114E RID: 4430 RVA: 0x0004DC7C File Offset: 0x0004BE7C
		bool IXmlLineInfo.HasLineInfo()
		{
			IXmlLineInfo xmlLineInfo = this.innerReader as IXmlLineInfo;
			return xmlLineInfo != null && xmlLineInfo.HasLineInfo();
		}

		// Token: 0x17000484 RID: 1156
		// (get) Token: 0x0600114F RID: 4431 RVA: 0x0004DCA0 File Offset: 0x0004BEA0
		int IXmlLineInfo.LineNumber
		{
			get
			{
				IXmlLineInfo xmlLineInfo = this.innerReader as IXmlLineInfo;
				if (xmlLineInfo != null)
				{
					return xmlLineInfo.LineNumber;
				}
				return 0;
			}
		}

		// Token: 0x17000485 RID: 1157
		// (get) Token: 0x06001150 RID: 4432 RVA: 0x0004DCC4 File Offset: 0x0004BEC4
		int IXmlLineInfo.LinePosition
		{
			get
			{
				IXmlLineInfo xmlLineInfo = this.innerReader as IXmlLineInfo;
				if (xmlLineInfo != null)
				{
					return xmlLineInfo.LinePosition;
				}
				return 0;
			}
		}

		// Token: 0x04000705 RID: 1797
		private XmlReader innerReader;

		// Token: 0x04000706 RID: 1798
		private int advanceCount;
	}
}
