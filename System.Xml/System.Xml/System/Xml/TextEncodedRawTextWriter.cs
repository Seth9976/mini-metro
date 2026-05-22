using System;
using System.IO;

namespace System.Xml
{
	// Token: 0x02000033 RID: 51
	internal class TextEncodedRawTextWriter : XmlEncodedRawTextWriter
	{
		// Token: 0x06000111 RID: 273 RVA: 0x00005AF3 File Offset: 0x00003CF3
		public TextEncodedRawTextWriter(TextWriter writer, XmlWriterSettings settings)
			: base(writer, settings)
		{
		}

		// Token: 0x06000112 RID: 274 RVA: 0x00005AFD File Offset: 0x00003CFD
		public TextEncodedRawTextWriter(Stream stream, XmlWriterSettings settings)
			: base(stream, settings)
		{
		}

		// Token: 0x06000113 RID: 275 RVA: 0x00003060 File Offset: 0x00001260
		internal override void WriteXmlDeclaration(XmlStandalone standalone)
		{
		}

		// Token: 0x06000114 RID: 276 RVA: 0x00003060 File Offset: 0x00001260
		internal override void WriteXmlDeclaration(string xmldecl)
		{
		}

		// Token: 0x06000115 RID: 277 RVA: 0x00003060 File Offset: 0x00001260
		public override void WriteDocType(string name, string pubid, string sysid, string subset)
		{
		}

		// Token: 0x06000116 RID: 278 RVA: 0x00003060 File Offset: 0x00001260
		public override void WriteStartElement(string prefix, string localName, string ns)
		{
		}

		// Token: 0x06000117 RID: 279 RVA: 0x00003060 File Offset: 0x00001260
		internal override void WriteEndElement(string prefix, string localName, string ns)
		{
		}

		// Token: 0x06000118 RID: 280 RVA: 0x00003060 File Offset: 0x00001260
		internal override void WriteFullEndElement(string prefix, string localName, string ns)
		{
		}

		// Token: 0x06000119 RID: 281 RVA: 0x00003060 File Offset: 0x00001260
		internal override void StartElementContent()
		{
		}

		// Token: 0x0600011A RID: 282 RVA: 0x00005B07 File Offset: 0x00003D07
		public override void WriteStartAttribute(string prefix, string localName, string ns)
		{
			this.inAttributeValue = true;
		}

		// Token: 0x0600011B RID: 283 RVA: 0x00005B10 File Offset: 0x00003D10
		public override void WriteEndAttribute()
		{
			this.inAttributeValue = false;
		}

		// Token: 0x0600011C RID: 284 RVA: 0x00003060 File Offset: 0x00001260
		internal override void WriteNamespaceDeclaration(string prefix, string ns)
		{
		}

		// Token: 0x1700003B RID: 59
		// (get) Token: 0x0600011D RID: 285 RVA: 0x00004CFD File Offset: 0x00002EFD
		internal override bool SupportsNamespaceDeclarationInChunks
		{
			get
			{
				return false;
			}
		}

		// Token: 0x0600011E RID: 286 RVA: 0x00005B19 File Offset: 0x00003D19
		public override void WriteCData(string text)
		{
			base.WriteRaw(text);
		}

		// Token: 0x0600011F RID: 287 RVA: 0x00003060 File Offset: 0x00001260
		public override void WriteComment(string text)
		{
		}

		// Token: 0x06000120 RID: 288 RVA: 0x00003060 File Offset: 0x00001260
		public override void WriteProcessingInstruction(string name, string text)
		{
		}

		// Token: 0x06000121 RID: 289 RVA: 0x00003060 File Offset: 0x00001260
		public override void WriteEntityRef(string name)
		{
		}

		// Token: 0x06000122 RID: 290 RVA: 0x00003060 File Offset: 0x00001260
		public override void WriteCharEntity(char ch)
		{
		}

		// Token: 0x06000123 RID: 291 RVA: 0x00003060 File Offset: 0x00001260
		public override void WriteSurrogateCharEntity(char lowChar, char highChar)
		{
		}

		// Token: 0x06000124 RID: 292 RVA: 0x00005B22 File Offset: 0x00003D22
		public override void WriteWhitespace(string ws)
		{
			if (!this.inAttributeValue)
			{
				base.WriteRaw(ws);
			}
		}

		// Token: 0x06000125 RID: 293 RVA: 0x00005B22 File Offset: 0x00003D22
		public override void WriteString(string textBlock)
		{
			if (!this.inAttributeValue)
			{
				base.WriteRaw(textBlock);
			}
		}

		// Token: 0x06000126 RID: 294 RVA: 0x00005B33 File Offset: 0x00003D33
		public override void WriteChars(char[] buffer, int index, int count)
		{
			if (!this.inAttributeValue)
			{
				base.WriteRaw(buffer, index, count);
			}
		}

		// Token: 0x06000127 RID: 295 RVA: 0x00005B33 File Offset: 0x00003D33
		public override void WriteRaw(char[] buffer, int index, int count)
		{
			if (!this.inAttributeValue)
			{
				base.WriteRaw(buffer, index, count);
			}
		}

		// Token: 0x06000128 RID: 296 RVA: 0x00005B22 File Offset: 0x00003D22
		public override void WriteRaw(string data)
		{
			if (!this.inAttributeValue)
			{
				base.WriteRaw(data);
			}
		}
	}
}
