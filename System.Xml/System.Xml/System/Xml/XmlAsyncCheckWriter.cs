using System;
using System.Threading.Tasks;

namespace System.Xml
{
	// Token: 0x0200003D RID: 61
	internal class XmlAsyncCheckWriter : XmlWriter
	{
		// Token: 0x060001D2 RID: 466 RVA: 0x000066BB File Offset: 0x000048BB
		public XmlAsyncCheckWriter(XmlWriter writer)
		{
			this.coreWriter = writer;
		}

		// Token: 0x060001D3 RID: 467 RVA: 0x000066D5 File Offset: 0x000048D5
		private void CheckAsync()
		{
			if (!this.lastTask.IsCompleted)
			{
				throw new InvalidOperationException(Res.GetString("An asynchronous operation is already in progress."));
			}
		}

		// Token: 0x060001D4 RID: 468 RVA: 0x000066F4 File Offset: 0x000048F4
		public override void WriteStartDocument()
		{
			this.CheckAsync();
			this.coreWriter.WriteStartDocument();
		}

		// Token: 0x060001D5 RID: 469 RVA: 0x00006707 File Offset: 0x00004907
		public override void WriteDocType(string name, string pubid, string sysid, string subset)
		{
			this.CheckAsync();
			this.coreWriter.WriteDocType(name, pubid, sysid, subset);
		}

		// Token: 0x060001D6 RID: 470 RVA: 0x0000671F File Offset: 0x0000491F
		public override void WriteStartElement(string prefix, string localName, string ns)
		{
			this.CheckAsync();
			this.coreWriter.WriteStartElement(prefix, localName, ns);
		}

		// Token: 0x060001D7 RID: 471 RVA: 0x00006735 File Offset: 0x00004935
		public override void WriteEndElement()
		{
			this.CheckAsync();
			this.coreWriter.WriteEndElement();
		}

		// Token: 0x060001D8 RID: 472 RVA: 0x00006748 File Offset: 0x00004948
		public override void WriteFullEndElement()
		{
			this.CheckAsync();
			this.coreWriter.WriteFullEndElement();
		}

		// Token: 0x060001D9 RID: 473 RVA: 0x0000675B File Offset: 0x0000495B
		public override void WriteStartAttribute(string prefix, string localName, string ns)
		{
			this.CheckAsync();
			this.coreWriter.WriteStartAttribute(prefix, localName, ns);
		}

		// Token: 0x060001DA RID: 474 RVA: 0x00006771 File Offset: 0x00004971
		public override void WriteEndAttribute()
		{
			this.CheckAsync();
			this.coreWriter.WriteEndAttribute();
		}

		// Token: 0x060001DB RID: 475 RVA: 0x00006784 File Offset: 0x00004984
		public override void WriteCData(string text)
		{
			this.CheckAsync();
			this.coreWriter.WriteCData(text);
		}

		// Token: 0x060001DC RID: 476 RVA: 0x00006798 File Offset: 0x00004998
		public override void WriteComment(string text)
		{
			this.CheckAsync();
			this.coreWriter.WriteComment(text);
		}

		// Token: 0x060001DD RID: 477 RVA: 0x000067AC File Offset: 0x000049AC
		public override void WriteProcessingInstruction(string name, string text)
		{
			this.CheckAsync();
			this.coreWriter.WriteProcessingInstruction(name, text);
		}

		// Token: 0x060001DE RID: 478 RVA: 0x000067C1 File Offset: 0x000049C1
		public override void WriteEntityRef(string name)
		{
			this.CheckAsync();
			this.coreWriter.WriteEntityRef(name);
		}

		// Token: 0x060001DF RID: 479 RVA: 0x000067D5 File Offset: 0x000049D5
		public override void WriteCharEntity(char ch)
		{
			this.CheckAsync();
			this.coreWriter.WriteCharEntity(ch);
		}

		// Token: 0x060001E0 RID: 480 RVA: 0x000067E9 File Offset: 0x000049E9
		public override void WriteWhitespace(string ws)
		{
			this.CheckAsync();
			this.coreWriter.WriteWhitespace(ws);
		}

		// Token: 0x060001E1 RID: 481 RVA: 0x000067FD File Offset: 0x000049FD
		public override void WriteString(string text)
		{
			this.CheckAsync();
			this.coreWriter.WriteString(text);
		}

		// Token: 0x060001E2 RID: 482 RVA: 0x00006811 File Offset: 0x00004A11
		public override void WriteSurrogateCharEntity(char lowChar, char highChar)
		{
			this.CheckAsync();
			this.coreWriter.WriteSurrogateCharEntity(lowChar, highChar);
		}

		// Token: 0x060001E3 RID: 483 RVA: 0x00006826 File Offset: 0x00004A26
		public override void WriteChars(char[] buffer, int index, int count)
		{
			this.CheckAsync();
			this.coreWriter.WriteChars(buffer, index, count);
		}

		// Token: 0x060001E4 RID: 484 RVA: 0x0000683C File Offset: 0x00004A3C
		public override void WriteRaw(char[] buffer, int index, int count)
		{
			this.CheckAsync();
			this.coreWriter.WriteRaw(buffer, index, count);
		}

		// Token: 0x060001E5 RID: 485 RVA: 0x00006852 File Offset: 0x00004A52
		public override void WriteRaw(string data)
		{
			this.CheckAsync();
			this.coreWriter.WriteRaw(data);
		}

		// Token: 0x060001E6 RID: 486 RVA: 0x00006866 File Offset: 0x00004A66
		public override void WriteBase64(byte[] buffer, int index, int count)
		{
			this.CheckAsync();
			this.coreWriter.WriteBase64(buffer, index, count);
		}

		// Token: 0x060001E7 RID: 487 RVA: 0x0000687C File Offset: 0x00004A7C
		public override void WriteBinHex(byte[] buffer, int index, int count)
		{
			this.CheckAsync();
			this.coreWriter.WriteBinHex(buffer, index, count);
		}

		// Token: 0x1700006F RID: 111
		// (get) Token: 0x060001E8 RID: 488 RVA: 0x00006892 File Offset: 0x00004A92
		public override WriteState WriteState
		{
			get
			{
				this.CheckAsync();
				return this.coreWriter.WriteState;
			}
		}

		// Token: 0x060001E9 RID: 489 RVA: 0x000068A5 File Offset: 0x00004AA5
		public override void Close()
		{
			this.CheckAsync();
			this.coreWriter.Close();
		}

		// Token: 0x060001EA RID: 490 RVA: 0x000068B8 File Offset: 0x00004AB8
		public override void Flush()
		{
			this.CheckAsync();
			this.coreWriter.Flush();
		}

		// Token: 0x060001EB RID: 491 RVA: 0x000068CB File Offset: 0x00004ACB
		public override string LookupPrefix(string ns)
		{
			this.CheckAsync();
			return this.coreWriter.LookupPrefix(ns);
		}

		// Token: 0x060001EC RID: 492 RVA: 0x000068DF File Offset: 0x00004ADF
		public override void WriteValue(string value)
		{
			this.CheckAsync();
			this.coreWriter.WriteValue(value);
		}

		// Token: 0x060001ED RID: 493 RVA: 0x000068F3 File Offset: 0x00004AF3
		public override void WriteAttributes(XmlReader reader, bool defattr)
		{
			this.CheckAsync();
			this.coreWriter.WriteAttributes(reader, defattr);
		}

		// Token: 0x060001EE RID: 494 RVA: 0x00006908 File Offset: 0x00004B08
		public override void WriteNode(XmlReader reader, bool defattr)
		{
			this.CheckAsync();
			this.coreWriter.WriteNode(reader, defattr);
		}

		// Token: 0x060001EF RID: 495 RVA: 0x0000691D File Offset: 0x00004B1D
		protected override void Dispose(bool disposing)
		{
			this.CheckAsync();
			this.coreWriter.Dispose();
		}

		// Token: 0x040000AD RID: 173
		private readonly XmlWriter coreWriter;

		// Token: 0x040000AE RID: 174
		private Task lastTask = AsyncHelper.DoneTask;
	}
}
