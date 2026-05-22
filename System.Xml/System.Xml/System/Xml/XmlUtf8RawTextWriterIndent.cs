using System;
using System.IO;

namespace System.Xml
{
	// Token: 0x02000066 RID: 102
	internal class XmlUtf8RawTextWriterIndent : XmlUtf8RawTextWriter
	{
		// Token: 0x060005E0 RID: 1504 RVA: 0x0001D8CA File Offset: 0x0001BACA
		public XmlUtf8RawTextWriterIndent(Stream stream, XmlWriterSettings settings)
			: base(stream, settings)
		{
			this.Init(settings);
		}

		// Token: 0x060005E1 RID: 1505 RVA: 0x0001D8DB File Offset: 0x0001BADB
		public override void WriteDocType(string name, string pubid, string sysid, string subset)
		{
			if (!this.mixedContent && this.textPos != this.bufPos)
			{
				this.WriteIndent();
			}
			base.WriteDocType(name, pubid, sysid, subset);
		}

		// Token: 0x060005E2 RID: 1506 RVA: 0x0001D904 File Offset: 0x0001BB04
		public override void WriteStartElement(string prefix, string localName, string ns)
		{
			if (!this.mixedContent && this.textPos != this.bufPos)
			{
				this.WriteIndent();
			}
			this.indentLevel++;
			this.mixedContentStack.PushBit(this.mixedContent);
			base.WriteStartElement(prefix, localName, ns);
		}

		// Token: 0x060005E3 RID: 1507 RVA: 0x0001D955 File Offset: 0x0001BB55
		internal override void StartElementContent()
		{
			if (this.indentLevel == 1 && this.conformanceLevel == ConformanceLevel.Document)
			{
				this.mixedContent = false;
			}
			else
			{
				this.mixedContent = this.mixedContentStack.PeekBit();
			}
			base.StartElementContent();
		}

		// Token: 0x060005E4 RID: 1508 RVA: 0x0001D989 File Offset: 0x0001BB89
		internal override void OnRootElement(ConformanceLevel currentConformanceLevel)
		{
			this.conformanceLevel = currentConformanceLevel;
		}

		// Token: 0x060005E5 RID: 1509 RVA: 0x0001D994 File Offset: 0x0001BB94
		internal override void WriteEndElement(string prefix, string localName, string ns)
		{
			this.indentLevel--;
			if (!this.mixedContent && this.contentPos != this.bufPos && this.textPos != this.bufPos)
			{
				this.WriteIndent();
			}
			this.mixedContent = this.mixedContentStack.PopBit();
			base.WriteEndElement(prefix, localName, ns);
		}

		// Token: 0x060005E6 RID: 1510 RVA: 0x0001D9F4 File Offset: 0x0001BBF4
		internal override void WriteFullEndElement(string prefix, string localName, string ns)
		{
			this.indentLevel--;
			if (!this.mixedContent && this.contentPos != this.bufPos && this.textPos != this.bufPos)
			{
				this.WriteIndent();
			}
			this.mixedContent = this.mixedContentStack.PopBit();
			base.WriteFullEndElement(prefix, localName, ns);
		}

		// Token: 0x060005E7 RID: 1511 RVA: 0x0001DA53 File Offset: 0x0001BC53
		public override void WriteStartAttribute(string prefix, string localName, string ns)
		{
			if (this.newLineOnAttributes)
			{
				this.WriteIndent();
			}
			base.WriteStartAttribute(prefix, localName, ns);
		}

		// Token: 0x060005E8 RID: 1512 RVA: 0x0001DA6C File Offset: 0x0001BC6C
		public override void WriteCData(string text)
		{
			this.mixedContent = true;
			base.WriteCData(text);
		}

		// Token: 0x060005E9 RID: 1513 RVA: 0x0001DA7C File Offset: 0x0001BC7C
		public override void WriteComment(string text)
		{
			if (!this.mixedContent && this.textPos != this.bufPos)
			{
				this.WriteIndent();
			}
			base.WriteComment(text);
		}

		// Token: 0x060005EA RID: 1514 RVA: 0x0001DAA1 File Offset: 0x0001BCA1
		public override void WriteProcessingInstruction(string target, string text)
		{
			if (!this.mixedContent && this.textPos != this.bufPos)
			{
				this.WriteIndent();
			}
			base.WriteProcessingInstruction(target, text);
		}

		// Token: 0x060005EB RID: 1515 RVA: 0x0001DAC7 File Offset: 0x0001BCC7
		public override void WriteEntityRef(string name)
		{
			this.mixedContent = true;
			base.WriteEntityRef(name);
		}

		// Token: 0x060005EC RID: 1516 RVA: 0x0001DAD7 File Offset: 0x0001BCD7
		public override void WriteCharEntity(char ch)
		{
			this.mixedContent = true;
			base.WriteCharEntity(ch);
		}

		// Token: 0x060005ED RID: 1517 RVA: 0x0001DAE7 File Offset: 0x0001BCE7
		public override void WriteSurrogateCharEntity(char lowChar, char highChar)
		{
			this.mixedContent = true;
			base.WriteSurrogateCharEntity(lowChar, highChar);
		}

		// Token: 0x060005EE RID: 1518 RVA: 0x0001DAF8 File Offset: 0x0001BCF8
		public override void WriteWhitespace(string ws)
		{
			this.mixedContent = true;
			base.WriteWhitespace(ws);
		}

		// Token: 0x060005EF RID: 1519 RVA: 0x0001DB08 File Offset: 0x0001BD08
		public override void WriteString(string text)
		{
			this.mixedContent = true;
			base.WriteString(text);
		}

		// Token: 0x060005F0 RID: 1520 RVA: 0x0001DB18 File Offset: 0x0001BD18
		public override void WriteChars(char[] buffer, int index, int count)
		{
			this.mixedContent = true;
			base.WriteChars(buffer, index, count);
		}

		// Token: 0x060005F1 RID: 1521 RVA: 0x0001DB2A File Offset: 0x0001BD2A
		public override void WriteRaw(char[] buffer, int index, int count)
		{
			this.mixedContent = true;
			base.WriteRaw(buffer, index, count);
		}

		// Token: 0x060005F2 RID: 1522 RVA: 0x0001DB3C File Offset: 0x0001BD3C
		public override void WriteRaw(string data)
		{
			this.mixedContent = true;
			base.WriteRaw(data);
		}

		// Token: 0x060005F3 RID: 1523 RVA: 0x0001DB4C File Offset: 0x0001BD4C
		public override void WriteBase64(byte[] buffer, int index, int count)
		{
			this.mixedContent = true;
			base.WriteBase64(buffer, index, count);
		}

		// Token: 0x060005F4 RID: 1524 RVA: 0x0001DB60 File Offset: 0x0001BD60
		private void Init(XmlWriterSettings settings)
		{
			this.indentLevel = 0;
			this.indentChars = settings.IndentChars;
			this.newLineOnAttributes = settings.NewLineOnAttributes;
			this.mixedContentStack = new BitStack();
			if (this.checkCharacters)
			{
				if (this.newLineOnAttributes)
				{
					base.ValidateContentChars(this.indentChars, "IndentChars", true);
					base.ValidateContentChars(this.newLineChars, "NewLineChars", true);
					return;
				}
				base.ValidateContentChars(this.indentChars, "IndentChars", false);
				if (this.newLineHandling != NewLineHandling.Replace)
				{
					base.ValidateContentChars(this.newLineChars, "NewLineChars", false);
				}
			}
		}

		// Token: 0x060005F5 RID: 1525 RVA: 0x0001DBF8 File Offset: 0x0001BDF8
		private void WriteIndent()
		{
			base.RawText(this.newLineChars);
			for (int i = this.indentLevel; i > 0; i--)
			{
				base.RawText(this.indentChars);
			}
		}

		// Token: 0x04000280 RID: 640
		protected int indentLevel;

		// Token: 0x04000281 RID: 641
		protected bool newLineOnAttributes;

		// Token: 0x04000282 RID: 642
		protected string indentChars;

		// Token: 0x04000283 RID: 643
		protected bool mixedContent;

		// Token: 0x04000284 RID: 644
		private BitStack mixedContentStack;

		// Token: 0x04000285 RID: 645
		protected ConformanceLevel conformanceLevel;
	}
}
