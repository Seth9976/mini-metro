using System;
using System.IO;

namespace System.Xml
{
	// Token: 0x0200003E RID: 62
	internal class XmlAutoDetectWriter : XmlRawWriter
	{
		// Token: 0x060001F0 RID: 496 RVA: 0x00006930 File Offset: 0x00004B30
		private XmlAutoDetectWriter(XmlWriterSettings writerSettings)
		{
			this.writerSettings = writerSettings.Clone();
			this.writerSettings.ReadOnly = true;
			this.eventCache = new XmlEventCache(string.Empty, true);
		}

		// Token: 0x060001F1 RID: 497 RVA: 0x00006961 File Offset: 0x00004B61
		public XmlAutoDetectWriter(TextWriter textWriter, XmlWriterSettings writerSettings)
			: this(writerSettings)
		{
			this.textWriter = textWriter;
		}

		// Token: 0x060001F2 RID: 498 RVA: 0x00006971 File Offset: 0x00004B71
		public XmlAutoDetectWriter(Stream strm, XmlWriterSettings writerSettings)
			: this(writerSettings)
		{
			this.strm = strm;
		}

		// Token: 0x060001F3 RID: 499 RVA: 0x00006981 File Offset: 0x00004B81
		public override void WriteDocType(string name, string pubid, string sysid, string subset)
		{
			this.EnsureWrappedWriter(XmlOutputMethod.Xml);
			this.wrapped.WriteDocType(name, pubid, sysid, subset);
		}

		// Token: 0x060001F4 RID: 500 RVA: 0x0000699A File Offset: 0x00004B9A
		public override void WriteStartElement(string prefix, string localName, string ns)
		{
			if (this.wrapped == null)
			{
				if (ns.Length == 0 && XmlAutoDetectWriter.IsHtmlTag(localName))
				{
					this.CreateWrappedWriter(XmlOutputMethod.Html);
				}
				else
				{
					this.CreateWrappedWriter(XmlOutputMethod.Xml);
				}
			}
			this.wrapped.WriteStartElement(prefix, localName, ns);
		}

		// Token: 0x060001F5 RID: 501 RVA: 0x000069D2 File Offset: 0x00004BD2
		public override void WriteStartAttribute(string prefix, string localName, string ns)
		{
			this.EnsureWrappedWriter(XmlOutputMethod.Xml);
			this.wrapped.WriteStartAttribute(prefix, localName, ns);
		}

		// Token: 0x060001F6 RID: 502 RVA: 0x000069E9 File Offset: 0x00004BE9
		public override void WriteEndAttribute()
		{
			this.wrapped.WriteEndAttribute();
		}

		// Token: 0x060001F7 RID: 503 RVA: 0x000069F6 File Offset: 0x00004BF6
		public override void WriteCData(string text)
		{
			if (this.TextBlockCreatesWriter(text))
			{
				this.wrapped.WriteCData(text);
				return;
			}
			this.eventCache.WriteCData(text);
		}

		// Token: 0x060001F8 RID: 504 RVA: 0x00006A1A File Offset: 0x00004C1A
		public override void WriteComment(string text)
		{
			if (this.wrapped == null)
			{
				this.eventCache.WriteComment(text);
				return;
			}
			this.wrapped.WriteComment(text);
		}

		// Token: 0x060001F9 RID: 505 RVA: 0x00006A3D File Offset: 0x00004C3D
		public override void WriteProcessingInstruction(string name, string text)
		{
			if (this.wrapped == null)
			{
				this.eventCache.WriteProcessingInstruction(name, text);
				return;
			}
			this.wrapped.WriteProcessingInstruction(name, text);
		}

		// Token: 0x060001FA RID: 506 RVA: 0x00006A62 File Offset: 0x00004C62
		public override void WriteWhitespace(string ws)
		{
			if (this.wrapped == null)
			{
				this.eventCache.WriteWhitespace(ws);
				return;
			}
			this.wrapped.WriteWhitespace(ws);
		}

		// Token: 0x060001FB RID: 507 RVA: 0x00006A85 File Offset: 0x00004C85
		public override void WriteString(string text)
		{
			if (this.TextBlockCreatesWriter(text))
			{
				this.wrapped.WriteString(text);
				return;
			}
			this.eventCache.WriteString(text);
		}

		// Token: 0x060001FC RID: 508 RVA: 0x00006AA9 File Offset: 0x00004CA9
		public override void WriteChars(char[] buffer, int index, int count)
		{
			this.WriteString(new string(buffer, index, count));
		}

		// Token: 0x060001FD RID: 509 RVA: 0x00006AB9 File Offset: 0x00004CB9
		public override void WriteRaw(char[] buffer, int index, int count)
		{
			this.WriteRaw(new string(buffer, index, count));
		}

		// Token: 0x060001FE RID: 510 RVA: 0x00006AC9 File Offset: 0x00004CC9
		public override void WriteRaw(string data)
		{
			if (this.TextBlockCreatesWriter(data))
			{
				this.wrapped.WriteRaw(data);
				return;
			}
			this.eventCache.WriteRaw(data);
		}

		// Token: 0x060001FF RID: 511 RVA: 0x00006AED File Offset: 0x00004CED
		public override void WriteEntityRef(string name)
		{
			this.EnsureWrappedWriter(XmlOutputMethod.Xml);
			this.wrapped.WriteEntityRef(name);
		}

		// Token: 0x06000200 RID: 512 RVA: 0x00006B02 File Offset: 0x00004D02
		public override void WriteCharEntity(char ch)
		{
			this.EnsureWrappedWriter(XmlOutputMethod.Xml);
			this.wrapped.WriteCharEntity(ch);
		}

		// Token: 0x06000201 RID: 513 RVA: 0x00006B17 File Offset: 0x00004D17
		public override void WriteSurrogateCharEntity(char lowChar, char highChar)
		{
			this.EnsureWrappedWriter(XmlOutputMethod.Xml);
			this.wrapped.WriteSurrogateCharEntity(lowChar, highChar);
		}

		// Token: 0x06000202 RID: 514 RVA: 0x00006B2D File Offset: 0x00004D2D
		public override void WriteBase64(byte[] buffer, int index, int count)
		{
			this.EnsureWrappedWriter(XmlOutputMethod.Xml);
			this.wrapped.WriteBase64(buffer, index, count);
		}

		// Token: 0x06000203 RID: 515 RVA: 0x00006B44 File Offset: 0x00004D44
		public override void WriteBinHex(byte[] buffer, int index, int count)
		{
			this.EnsureWrappedWriter(XmlOutputMethod.Xml);
			this.wrapped.WriteBinHex(buffer, index, count);
		}

		// Token: 0x06000204 RID: 516 RVA: 0x00006B5B File Offset: 0x00004D5B
		public override void Close()
		{
			this.EnsureWrappedWriter(XmlOutputMethod.Xml);
			this.wrapped.Close();
		}

		// Token: 0x06000205 RID: 517 RVA: 0x00006B6F File Offset: 0x00004D6F
		public override void Flush()
		{
			this.EnsureWrappedWriter(XmlOutputMethod.Xml);
			this.wrapped.Flush();
		}

		// Token: 0x06000206 RID: 518 RVA: 0x00006B83 File Offset: 0x00004D83
		public override void WriteValue(string value)
		{
			this.EnsureWrappedWriter(XmlOutputMethod.Xml);
			this.wrapped.WriteValue(value);
		}

		// Token: 0x17000070 RID: 112
		// (set) Token: 0x06000207 RID: 519 RVA: 0x00006B98 File Offset: 0x00004D98
		internal override IXmlNamespaceResolver NamespaceResolver
		{
			set
			{
				this.resolver = value;
				if (this.wrapped == null)
				{
					this.eventCache.NamespaceResolver = value;
					return;
				}
				this.wrapped.NamespaceResolver = value;
			}
		}

		// Token: 0x06000208 RID: 520 RVA: 0x00006BC2 File Offset: 0x00004DC2
		internal override void WriteXmlDeclaration(XmlStandalone standalone)
		{
			this.EnsureWrappedWriter(XmlOutputMethod.Xml);
			this.wrapped.WriteXmlDeclaration(standalone);
		}

		// Token: 0x06000209 RID: 521 RVA: 0x00006BD7 File Offset: 0x00004DD7
		internal override void WriteXmlDeclaration(string xmldecl)
		{
			this.EnsureWrappedWriter(XmlOutputMethod.Xml);
			this.wrapped.WriteXmlDeclaration(xmldecl);
		}

		// Token: 0x0600020A RID: 522 RVA: 0x00006BEC File Offset: 0x00004DEC
		internal override void StartElementContent()
		{
			this.wrapped.StartElementContent();
		}

		// Token: 0x0600020B RID: 523 RVA: 0x00006BF9 File Offset: 0x00004DF9
		internal override void WriteEndElement(string prefix, string localName, string ns)
		{
			this.wrapped.WriteEndElement(prefix, localName, ns);
		}

		// Token: 0x0600020C RID: 524 RVA: 0x00006C09 File Offset: 0x00004E09
		internal override void WriteFullEndElement(string prefix, string localName, string ns)
		{
			this.wrapped.WriteFullEndElement(prefix, localName, ns);
		}

		// Token: 0x0600020D RID: 525 RVA: 0x00006C19 File Offset: 0x00004E19
		internal override void WriteNamespaceDeclaration(string prefix, string ns)
		{
			this.EnsureWrappedWriter(XmlOutputMethod.Xml);
			this.wrapped.WriteNamespaceDeclaration(prefix, ns);
		}

		// Token: 0x17000071 RID: 113
		// (get) Token: 0x0600020E RID: 526 RVA: 0x00006C2F File Offset: 0x00004E2F
		internal override bool SupportsNamespaceDeclarationInChunks
		{
			get
			{
				return this.wrapped.SupportsNamespaceDeclarationInChunks;
			}
		}

		// Token: 0x0600020F RID: 527 RVA: 0x00006C3C File Offset: 0x00004E3C
		internal override void WriteStartNamespaceDeclaration(string prefix)
		{
			this.EnsureWrappedWriter(XmlOutputMethod.Xml);
			this.wrapped.WriteStartNamespaceDeclaration(prefix);
		}

		// Token: 0x06000210 RID: 528 RVA: 0x00006C51 File Offset: 0x00004E51
		internal override void WriteEndNamespaceDeclaration()
		{
			this.wrapped.WriteEndNamespaceDeclaration();
		}

		// Token: 0x06000211 RID: 529 RVA: 0x00006C60 File Offset: 0x00004E60
		private static bool IsHtmlTag(string tagName)
		{
			return tagName.Length == 4 && (tagName[0] == 'H' || tagName[0] == 'h') && (tagName[1] == 'T' || tagName[1] == 't') && (tagName[2] == 'M' || tagName[2] == 'm') && (tagName[3] == 'L' || tagName[3] == 'l');
		}

		// Token: 0x06000212 RID: 530 RVA: 0x00006CD9 File Offset: 0x00004ED9
		private void EnsureWrappedWriter(XmlOutputMethod outMethod)
		{
			if (this.wrapped == null)
			{
				this.CreateWrappedWriter(outMethod);
			}
		}

		// Token: 0x06000213 RID: 531 RVA: 0x00006CEC File Offset: 0x00004EEC
		private bool TextBlockCreatesWriter(string textBlock)
		{
			if (this.wrapped == null)
			{
				if (XmlCharType.Instance.IsOnlyWhitespace(textBlock))
				{
					return false;
				}
				this.CreateWrappedWriter(XmlOutputMethod.Xml);
			}
			return true;
		}

		// Token: 0x06000214 RID: 532 RVA: 0x00006D1C File Offset: 0x00004F1C
		private void CreateWrappedWriter(XmlOutputMethod outMethod)
		{
			this.writerSettings.ReadOnly = false;
			this.writerSettings.OutputMethod = outMethod;
			if (outMethod == XmlOutputMethod.Html && this.writerSettings.IndentInternal == TriState.Unknown)
			{
				this.writerSettings.Indent = true;
			}
			this.writerSettings.ReadOnly = true;
			if (this.textWriter != null)
			{
				this.wrapped = ((XmlWellFormedWriter)XmlWriter.Create(this.textWriter, this.writerSettings)).RawWriter;
			}
			else
			{
				this.wrapped = ((XmlWellFormedWriter)XmlWriter.Create(this.strm, this.writerSettings)).RawWriter;
			}
			this.eventCache.EndEvents();
			this.eventCache.EventsToWriter(this.wrapped);
			if (this.onRemove != null)
			{
				this.onRemove(this.wrapped);
			}
		}

		// Token: 0x040000AF RID: 175
		private XmlRawWriter wrapped;

		// Token: 0x040000B0 RID: 176
		private OnRemoveWriter onRemove;

		// Token: 0x040000B1 RID: 177
		private XmlWriterSettings writerSettings;

		// Token: 0x040000B2 RID: 178
		private XmlEventCache eventCache;

		// Token: 0x040000B3 RID: 179
		private TextWriter textWriter;

		// Token: 0x040000B4 RID: 180
		private Stream strm;
	}
}
