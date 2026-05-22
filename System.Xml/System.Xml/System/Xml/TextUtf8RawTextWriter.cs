using System;
using System.IO;

namespace System.Xml
{
	// Token: 0x02000034 RID: 52
	internal class TextUtf8RawTextWriter : XmlUtf8RawTextWriter
	{
		// Token: 0x06000129 RID: 297 RVA: 0x00005B46 File Offset: 0x00003D46
		public TextUtf8RawTextWriter(Stream stream, XmlWriterSettings settings)
			: base(stream, settings)
		{
		}

		// Token: 0x0600012A RID: 298 RVA: 0x00003060 File Offset: 0x00001260
		internal override void WriteXmlDeclaration(XmlStandalone standalone)
		{
		}

		// Token: 0x0600012B RID: 299 RVA: 0x00003060 File Offset: 0x00001260
		internal override void WriteXmlDeclaration(string xmldecl)
		{
		}

		// Token: 0x0600012C RID: 300 RVA: 0x00003060 File Offset: 0x00001260
		public override void WriteDocType(string name, string pubid, string sysid, string subset)
		{
		}

		// Token: 0x0600012D RID: 301 RVA: 0x00003060 File Offset: 0x00001260
		public override void WriteStartElement(string prefix, string localName, string ns)
		{
		}

		// Token: 0x0600012E RID: 302 RVA: 0x00003060 File Offset: 0x00001260
		internal override void WriteEndElement(string prefix, string localName, string ns)
		{
		}

		// Token: 0x0600012F RID: 303 RVA: 0x00003060 File Offset: 0x00001260
		internal override void WriteFullEndElement(string prefix, string localName, string ns)
		{
		}

		// Token: 0x06000130 RID: 304 RVA: 0x00003060 File Offset: 0x00001260
		internal override void StartElementContent()
		{
		}

		// Token: 0x06000131 RID: 305 RVA: 0x00005B50 File Offset: 0x00003D50
		public override void WriteStartAttribute(string prefix, string localName, string ns)
		{
			this.inAttributeValue = true;
		}

		// Token: 0x06000132 RID: 306 RVA: 0x00005B59 File Offset: 0x00003D59
		public override void WriteEndAttribute()
		{
			this.inAttributeValue = false;
		}

		// Token: 0x06000133 RID: 307 RVA: 0x00003060 File Offset: 0x00001260
		internal override void WriteNamespaceDeclaration(string prefix, string ns)
		{
		}

		// Token: 0x1700003C RID: 60
		// (get) Token: 0x06000134 RID: 308 RVA: 0x00004CFD File Offset: 0x00002EFD
		internal override bool SupportsNamespaceDeclarationInChunks
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06000135 RID: 309 RVA: 0x00005B62 File Offset: 0x00003D62
		public override void WriteCData(string text)
		{
			base.WriteRaw(text);
		}

		// Token: 0x06000136 RID: 310 RVA: 0x00003060 File Offset: 0x00001260
		public override void WriteComment(string text)
		{
		}

		// Token: 0x06000137 RID: 311 RVA: 0x00003060 File Offset: 0x00001260
		public override void WriteProcessingInstruction(string name, string text)
		{
		}

		// Token: 0x06000138 RID: 312 RVA: 0x00003060 File Offset: 0x00001260
		public override void WriteEntityRef(string name)
		{
		}

		// Token: 0x06000139 RID: 313 RVA: 0x00003060 File Offset: 0x00001260
		public override void WriteCharEntity(char ch)
		{
		}

		// Token: 0x0600013A RID: 314 RVA: 0x00003060 File Offset: 0x00001260
		public override void WriteSurrogateCharEntity(char lowChar, char highChar)
		{
		}

		// Token: 0x0600013B RID: 315 RVA: 0x00005B6B File Offset: 0x00003D6B
		public override void WriteWhitespace(string ws)
		{
			if (!this.inAttributeValue)
			{
				base.WriteRaw(ws);
			}
		}

		// Token: 0x0600013C RID: 316 RVA: 0x00005B6B File Offset: 0x00003D6B
		public override void WriteString(string textBlock)
		{
			if (!this.inAttributeValue)
			{
				base.WriteRaw(textBlock);
			}
		}

		// Token: 0x0600013D RID: 317 RVA: 0x00005B7C File Offset: 0x00003D7C
		public override void WriteChars(char[] buffer, int index, int count)
		{
			if (!this.inAttributeValue)
			{
				base.WriteRaw(buffer, index, count);
			}
		}

		// Token: 0x0600013E RID: 318 RVA: 0x00005B7C File Offset: 0x00003D7C
		public override void WriteRaw(char[] buffer, int index, int count)
		{
			if (!this.inAttributeValue)
			{
				base.WriteRaw(buffer, index, count);
			}
		}

		// Token: 0x0600013F RID: 319 RVA: 0x00005B6B File Offset: 0x00003D6B
		public override void WriteRaw(string data)
		{
			if (!this.inAttributeValue)
			{
				base.WriteRaw(data);
			}
		}
	}
}
