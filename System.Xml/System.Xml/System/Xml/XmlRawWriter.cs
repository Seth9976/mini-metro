using System;

namespace System.Xml
{
	// Token: 0x02000045 RID: 69
	internal abstract class XmlRawWriter : XmlWriter
	{
		// Token: 0x060002A3 RID: 675 RVA: 0x00003640 File Offset: 0x00001840
		public override void WriteStartDocument()
		{
			throw new InvalidOperationException(Res.GetString("Operation is not valid due to the current state of the object."));
		}

		// Token: 0x060002A4 RID: 676 RVA: 0x00003060 File Offset: 0x00001260
		public override void WriteDocType(string name, string pubid, string sysid, string subset)
		{
		}

		// Token: 0x060002A5 RID: 677 RVA: 0x00003640 File Offset: 0x00001840
		public override void WriteEndElement()
		{
			throw new InvalidOperationException(Res.GetString("Operation is not valid due to the current state of the object."));
		}

		// Token: 0x060002A6 RID: 678 RVA: 0x00003640 File Offset: 0x00001840
		public override void WriteFullEndElement()
		{
			throw new InvalidOperationException(Res.GetString("Operation is not valid due to the current state of the object."));
		}

		// Token: 0x060002A7 RID: 679 RVA: 0x0000A069 File Offset: 0x00008269
		public override void WriteBase64(byte[] buffer, int index, int count)
		{
			if (this.base64Encoder == null)
			{
				this.base64Encoder = new XmlRawWriterBase64Encoder(this);
			}
			this.base64Encoder.Encode(buffer, index, count);
		}

		// Token: 0x060002A8 RID: 680 RVA: 0x00003640 File Offset: 0x00001840
		public override string LookupPrefix(string ns)
		{
			throw new InvalidOperationException(Res.GetString("Operation is not valid due to the current state of the object."));
		}

		// Token: 0x17000083 RID: 131
		// (get) Token: 0x060002A9 RID: 681 RVA: 0x00003640 File Offset: 0x00001840
		public override WriteState WriteState
		{
			get
			{
				throw new InvalidOperationException(Res.GetString("Operation is not valid due to the current state of the object."));
			}
		}

		// Token: 0x060002AA RID: 682 RVA: 0x00009B5D File Offset: 0x00007D5D
		public override void WriteCData(string text)
		{
			this.WriteString(text);
		}

		// Token: 0x060002AB RID: 683 RVA: 0x0000A08D File Offset: 0x0000828D
		public override void WriteCharEntity(char ch)
		{
			this.WriteString(new string(new char[] { ch }));
		}

		// Token: 0x060002AC RID: 684 RVA: 0x0000A0A4 File Offset: 0x000082A4
		public override void WriteSurrogateCharEntity(char lowChar, char highChar)
		{
			this.WriteString(new string(new char[] { lowChar, highChar }));
		}

		// Token: 0x060002AD RID: 685 RVA: 0x00009B5D File Offset: 0x00007D5D
		public override void WriteWhitespace(string ws)
		{
			this.WriteString(ws);
		}

		// Token: 0x060002AE RID: 686 RVA: 0x00006AA9 File Offset: 0x00004CA9
		public override void WriteChars(char[] buffer, int index, int count)
		{
			this.WriteString(new string(buffer, index, count));
		}

		// Token: 0x060002AF RID: 687 RVA: 0x00006AA9 File Offset: 0x00004CA9
		public override void WriteRaw(char[] buffer, int index, int count)
		{
			this.WriteString(new string(buffer, index, count));
		}

		// Token: 0x060002B0 RID: 688 RVA: 0x00009B5D File Offset: 0x00007D5D
		public override void WriteRaw(string data)
		{
			this.WriteString(data);
		}

		// Token: 0x060002B1 RID: 689 RVA: 0x00009B5D File Offset: 0x00007D5D
		public override void WriteValue(string value)
		{
			this.WriteString(value);
		}

		// Token: 0x060002B2 RID: 690 RVA: 0x00003640 File Offset: 0x00001840
		public override void WriteAttributes(XmlReader reader, bool defattr)
		{
			throw new InvalidOperationException(Res.GetString("Operation is not valid due to the current state of the object."));
		}

		// Token: 0x060002B3 RID: 691 RVA: 0x00003640 File Offset: 0x00001840
		public override void WriteNode(XmlReader reader, bool defattr)
		{
			throw new InvalidOperationException(Res.GetString("Operation is not valid due to the current state of the object."));
		}

		// Token: 0x17000084 RID: 132
		// (set) Token: 0x060002B4 RID: 692 RVA: 0x0000A0BF File Offset: 0x000082BF
		internal virtual IXmlNamespaceResolver NamespaceResolver
		{
			set
			{
				this.resolver = value;
			}
		}

		// Token: 0x060002B5 RID: 693 RVA: 0x00003060 File Offset: 0x00001260
		internal virtual void WriteXmlDeclaration(XmlStandalone standalone)
		{
		}

		// Token: 0x060002B6 RID: 694 RVA: 0x00003060 File Offset: 0x00001260
		internal virtual void WriteXmlDeclaration(string xmldecl)
		{
		}

		// Token: 0x060002B7 RID: 695
		internal abstract void StartElementContent();

		// Token: 0x060002B8 RID: 696 RVA: 0x00003060 File Offset: 0x00001260
		internal virtual void OnRootElement(ConformanceLevel conformanceLevel)
		{
		}

		// Token: 0x060002B9 RID: 697
		internal abstract void WriteEndElement(string prefix, string localName, string ns);

		// Token: 0x060002BA RID: 698 RVA: 0x0000A0C8 File Offset: 0x000082C8
		internal virtual void WriteFullEndElement(string prefix, string localName, string ns)
		{
			this.WriteEndElement(prefix, localName, ns);
		}

		// Token: 0x060002BB RID: 699
		internal abstract void WriteNamespaceDeclaration(string prefix, string ns);

		// Token: 0x17000085 RID: 133
		// (get) Token: 0x060002BC RID: 700 RVA: 0x00004CFD File Offset: 0x00002EFD
		internal virtual bool SupportsNamespaceDeclarationInChunks
		{
			get
			{
				return false;
			}
		}

		// Token: 0x060002BD RID: 701 RVA: 0x0000A0D3 File Offset: 0x000082D3
		internal virtual void WriteStartNamespaceDeclaration(string prefix)
		{
			throw new NotSupportedException();
		}

		// Token: 0x060002BE RID: 702 RVA: 0x0000A0D3 File Offset: 0x000082D3
		internal virtual void WriteEndNamespaceDeclaration()
		{
			throw new NotSupportedException();
		}

		// Token: 0x060002BF RID: 703 RVA: 0x0000A0DA File Offset: 0x000082DA
		internal virtual void WriteEndBase64()
		{
			this.base64Encoder.Flush();
		}

		// Token: 0x060002C0 RID: 704 RVA: 0x0000A0E7 File Offset: 0x000082E7
		internal virtual void Close(WriteState currentState)
		{
			this.Close();
		}

		// Token: 0x0400010B RID: 267
		protected XmlRawWriterBase64Encoder base64Encoder;

		// Token: 0x0400010C RID: 268
		protected IXmlNamespaceResolver resolver;
	}
}
