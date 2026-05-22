using System;
using System.Collections.Generic;

namespace System.Xml
{
	// Token: 0x0200002A RID: 42
	internal class QueryOutputWriter : XmlRawWriter
	{
		// Token: 0x060000DB RID: 219 RVA: 0x00004D04 File Offset: 0x00002F04
		public QueryOutputWriter(XmlRawWriter writer, XmlWriterSettings settings)
		{
			this.wrapped = writer;
			this.systemId = settings.DocTypeSystem;
			this.publicId = settings.DocTypePublic;
			if (settings.OutputMethod == XmlOutputMethod.Xml)
			{
				if (this.systemId != null)
				{
					this.outputDocType = true;
					this.checkWellFormedDoc = true;
				}
				if (settings.AutoXmlDeclaration && settings.Standalone == XmlStandalone.Yes)
				{
					this.checkWellFormedDoc = true;
				}
				if (settings.CDataSectionElements.Count > 0)
				{
					this.bitsCData = new BitStack();
					this.lookupCDataElems = new Dictionary<XmlQualifiedName, int>();
					this.qnameCData = new XmlQualifiedName();
					foreach (XmlQualifiedName xmlQualifiedName in settings.CDataSectionElements)
					{
						this.lookupCDataElems[xmlQualifiedName] = 0;
					}
					this.bitsCData.PushBit(false);
					return;
				}
			}
			else if (settings.OutputMethod == XmlOutputMethod.Html && (this.systemId != null || this.publicId != null))
			{
				this.outputDocType = true;
			}
		}

		// Token: 0x17000039 RID: 57
		// (set) Token: 0x060000DC RID: 220 RVA: 0x00004E1C File Offset: 0x0000301C
		internal override IXmlNamespaceResolver NamespaceResolver
		{
			set
			{
				this.resolver = value;
				this.wrapped.NamespaceResolver = value;
			}
		}

		// Token: 0x060000DD RID: 221 RVA: 0x00004E31 File Offset: 0x00003031
		internal override void WriteXmlDeclaration(XmlStandalone standalone)
		{
			this.wrapped.WriteXmlDeclaration(standalone);
		}

		// Token: 0x060000DE RID: 222 RVA: 0x00004E3F File Offset: 0x0000303F
		internal override void WriteXmlDeclaration(string xmldecl)
		{
			this.wrapped.WriteXmlDeclaration(xmldecl);
		}

		// Token: 0x060000DF RID: 223 RVA: 0x00004E4D File Offset: 0x0000304D
		public override void WriteDocType(string name, string pubid, string sysid, string subset)
		{
			if (this.publicId == null && this.systemId == null)
			{
				this.wrapped.WriteDocType(name, pubid, sysid, subset);
			}
		}

		// Token: 0x060000E0 RID: 224 RVA: 0x00004E70 File Offset: 0x00003070
		public override void WriteStartElement(string prefix, string localName, string ns)
		{
			this.EndCDataSection();
			if (this.checkWellFormedDoc)
			{
				if (this.depth == 0 && this.hasDocElem)
				{
					throw new XmlException("Document cannot have multiple document elements.", string.Empty);
				}
				this.depth++;
				this.hasDocElem = true;
			}
			if (this.outputDocType)
			{
				this.wrapped.WriteDocType((prefix.Length != 0) ? (prefix + ":" + localName) : localName, this.publicId, this.systemId, null);
				this.outputDocType = false;
			}
			this.wrapped.WriteStartElement(prefix, localName, ns);
			if (this.lookupCDataElems != null)
			{
				this.qnameCData.Init(localName, ns);
				this.bitsCData.PushBit(this.lookupCDataElems.ContainsKey(this.qnameCData));
			}
		}

		// Token: 0x060000E1 RID: 225 RVA: 0x00004F3D File Offset: 0x0000313D
		internal override void WriteEndElement(string prefix, string localName, string ns)
		{
			this.EndCDataSection();
			this.wrapped.WriteEndElement(prefix, localName, ns);
			if (this.checkWellFormedDoc)
			{
				this.depth--;
			}
			if (this.lookupCDataElems != null)
			{
				this.bitsCData.PopBit();
			}
		}

		// Token: 0x060000E2 RID: 226 RVA: 0x00004F7D File Offset: 0x0000317D
		internal override void WriteFullEndElement(string prefix, string localName, string ns)
		{
			this.EndCDataSection();
			this.wrapped.WriteFullEndElement(prefix, localName, ns);
			if (this.checkWellFormedDoc)
			{
				this.depth--;
			}
			if (this.lookupCDataElems != null)
			{
				this.bitsCData.PopBit();
			}
		}

		// Token: 0x060000E3 RID: 227 RVA: 0x00004FBD File Offset: 0x000031BD
		internal override void StartElementContent()
		{
			this.wrapped.StartElementContent();
		}

		// Token: 0x060000E4 RID: 228 RVA: 0x00004FCA File Offset: 0x000031CA
		public override void WriteStartAttribute(string prefix, string localName, string ns)
		{
			this.inAttr = true;
			this.wrapped.WriteStartAttribute(prefix, localName, ns);
		}

		// Token: 0x060000E5 RID: 229 RVA: 0x00004FE1 File Offset: 0x000031E1
		public override void WriteEndAttribute()
		{
			this.inAttr = false;
			this.wrapped.WriteEndAttribute();
		}

		// Token: 0x060000E6 RID: 230 RVA: 0x00004FF5 File Offset: 0x000031F5
		internal override void WriteNamespaceDeclaration(string prefix, string ns)
		{
			this.wrapped.WriteNamespaceDeclaration(prefix, ns);
		}

		// Token: 0x1700003A RID: 58
		// (get) Token: 0x060000E7 RID: 231 RVA: 0x00005004 File Offset: 0x00003204
		internal override bool SupportsNamespaceDeclarationInChunks
		{
			get
			{
				return this.wrapped.SupportsNamespaceDeclarationInChunks;
			}
		}

		// Token: 0x060000E8 RID: 232 RVA: 0x00005011 File Offset: 0x00003211
		internal override void WriteStartNamespaceDeclaration(string prefix)
		{
			this.wrapped.WriteStartNamespaceDeclaration(prefix);
		}

		// Token: 0x060000E9 RID: 233 RVA: 0x0000501F File Offset: 0x0000321F
		internal override void WriteEndNamespaceDeclaration()
		{
			this.wrapped.WriteEndNamespaceDeclaration();
		}

		// Token: 0x060000EA RID: 234 RVA: 0x0000502C File Offset: 0x0000322C
		public override void WriteCData(string text)
		{
			this.wrapped.WriteCData(text);
		}

		// Token: 0x060000EB RID: 235 RVA: 0x0000503A File Offset: 0x0000323A
		public override void WriteComment(string text)
		{
			this.EndCDataSection();
			this.wrapped.WriteComment(text);
		}

		// Token: 0x060000EC RID: 236 RVA: 0x0000504E File Offset: 0x0000324E
		public override void WriteProcessingInstruction(string name, string text)
		{
			this.EndCDataSection();
			this.wrapped.WriteProcessingInstruction(name, text);
		}

		// Token: 0x060000ED RID: 237 RVA: 0x00005063 File Offset: 0x00003263
		public override void WriteWhitespace(string ws)
		{
			if (!this.inAttr && (this.inCDataSection || this.StartCDataSection()))
			{
				this.wrapped.WriteCData(ws);
				return;
			}
			this.wrapped.WriteWhitespace(ws);
		}

		// Token: 0x060000EE RID: 238 RVA: 0x00005096 File Offset: 0x00003296
		public override void WriteString(string text)
		{
			if (!this.inAttr && (this.inCDataSection || this.StartCDataSection()))
			{
				this.wrapped.WriteCData(text);
				return;
			}
			this.wrapped.WriteString(text);
		}

		// Token: 0x060000EF RID: 239 RVA: 0x000050C9 File Offset: 0x000032C9
		public override void WriteChars(char[] buffer, int index, int count)
		{
			if (!this.inAttr && (this.inCDataSection || this.StartCDataSection()))
			{
				this.wrapped.WriteCData(new string(buffer, index, count));
				return;
			}
			this.wrapped.WriteChars(buffer, index, count);
		}

		// Token: 0x060000F0 RID: 240 RVA: 0x00005105 File Offset: 0x00003305
		public override void WriteEntityRef(string name)
		{
			this.EndCDataSection();
			this.wrapped.WriteEntityRef(name);
		}

		// Token: 0x060000F1 RID: 241 RVA: 0x00005119 File Offset: 0x00003319
		public override void WriteCharEntity(char ch)
		{
			this.EndCDataSection();
			this.wrapped.WriteCharEntity(ch);
		}

		// Token: 0x060000F2 RID: 242 RVA: 0x0000512D File Offset: 0x0000332D
		public override void WriteSurrogateCharEntity(char lowChar, char highChar)
		{
			this.EndCDataSection();
			this.wrapped.WriteSurrogateCharEntity(lowChar, highChar);
		}

		// Token: 0x060000F3 RID: 243 RVA: 0x00005142 File Offset: 0x00003342
		public override void WriteRaw(char[] buffer, int index, int count)
		{
			if (!this.inAttr && (this.inCDataSection || this.StartCDataSection()))
			{
				this.wrapped.WriteCData(new string(buffer, index, count));
				return;
			}
			this.wrapped.WriteRaw(buffer, index, count);
		}

		// Token: 0x060000F4 RID: 244 RVA: 0x0000517E File Offset: 0x0000337E
		public override void WriteRaw(string data)
		{
			if (!this.inAttr && (this.inCDataSection || this.StartCDataSection()))
			{
				this.wrapped.WriteCData(data);
				return;
			}
			this.wrapped.WriteRaw(data);
		}

		// Token: 0x060000F5 RID: 245 RVA: 0x000051B1 File Offset: 0x000033B1
		public override void Close()
		{
			this.wrapped.Close();
			if (this.checkWellFormedDoc && !this.hasDocElem)
			{
				throw new XmlException("Document does not have a root element.", string.Empty);
			}
		}

		// Token: 0x060000F6 RID: 246 RVA: 0x000051DE File Offset: 0x000033DE
		public override void Flush()
		{
			this.wrapped.Flush();
		}

		// Token: 0x060000F7 RID: 247 RVA: 0x000051EB File Offset: 0x000033EB
		private bool StartCDataSection()
		{
			if (this.lookupCDataElems != null && this.bitsCData.PeekBit())
			{
				this.inCDataSection = true;
				return true;
			}
			return false;
		}

		// Token: 0x060000F8 RID: 248 RVA: 0x0000520C File Offset: 0x0000340C
		private void EndCDataSection()
		{
			this.inCDataSection = false;
		}

		// Token: 0x04000060 RID: 96
		private XmlRawWriter wrapped;

		// Token: 0x04000061 RID: 97
		private bool inCDataSection;

		// Token: 0x04000062 RID: 98
		private Dictionary<XmlQualifiedName, int> lookupCDataElems;

		// Token: 0x04000063 RID: 99
		private BitStack bitsCData;

		// Token: 0x04000064 RID: 100
		private XmlQualifiedName qnameCData;

		// Token: 0x04000065 RID: 101
		private bool outputDocType;

		// Token: 0x04000066 RID: 102
		private bool checkWellFormedDoc;

		// Token: 0x04000067 RID: 103
		private bool hasDocElem;

		// Token: 0x04000068 RID: 104
		private bool inAttr;

		// Token: 0x04000069 RID: 105
		private string systemId;

		// Token: 0x0400006A RID: 106
		private string publicId;

		// Token: 0x0400006B RID: 107
		private int depth;
	}
}
