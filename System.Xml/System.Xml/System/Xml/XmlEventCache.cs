using System;
using System.Collections.Generic;
using System.Xml.Xsl.Runtime;

namespace System.Xml
{
	// Token: 0x02000041 RID: 65
	internal sealed class XmlEventCache : XmlRawWriter
	{
		// Token: 0x06000264 RID: 612 RVA: 0x00009622 File Offset: 0x00007822
		public XmlEventCache(string baseUri, bool hasRootNode)
		{
			this.baseUri = baseUri;
			this.hasRootNode = hasRootNode;
		}

		// Token: 0x06000265 RID: 613 RVA: 0x00009638 File Offset: 0x00007838
		public void EndEvents()
		{
			if (this.singleText.Count == 0)
			{
				this.AddEvent(XmlEventCache.XmlEventType.Unknown);
			}
		}

		// Token: 0x06000266 RID: 614 RVA: 0x00009650 File Offset: 0x00007850
		public void EventsToWriter(XmlWriter writer)
		{
			if (this.singleText.Count != 0)
			{
				writer.WriteString(this.singleText.GetResult());
				return;
			}
			XmlRawWriter xmlRawWriter = writer as XmlRawWriter;
			for (int i = 0; i < this.pages.Count; i++)
			{
				XmlEventCache.XmlEvent[] array = this.pages[i];
				for (int j = 0; j < array.Length; j++)
				{
					switch (array[j].EventType)
					{
					case XmlEventCache.XmlEventType.Unknown:
						return;
					case XmlEventCache.XmlEventType.DocType:
						writer.WriteDocType(array[j].String1, array[j].String2, array[j].String3, (string)array[j].Object);
						break;
					case XmlEventCache.XmlEventType.StartElem:
						writer.WriteStartElement(array[j].String1, array[j].String2, array[j].String3);
						break;
					case XmlEventCache.XmlEventType.StartAttr:
						writer.WriteStartAttribute(array[j].String1, array[j].String2, array[j].String3);
						break;
					case XmlEventCache.XmlEventType.EndAttr:
						writer.WriteEndAttribute();
						break;
					case XmlEventCache.XmlEventType.CData:
						writer.WriteCData(array[j].String1);
						break;
					case XmlEventCache.XmlEventType.Comment:
						writer.WriteComment(array[j].String1);
						break;
					case XmlEventCache.XmlEventType.PI:
						writer.WriteProcessingInstruction(array[j].String1, array[j].String2);
						break;
					case XmlEventCache.XmlEventType.Whitespace:
						writer.WriteWhitespace(array[j].String1);
						break;
					case XmlEventCache.XmlEventType.String:
						writer.WriteString(array[j].String1);
						break;
					case XmlEventCache.XmlEventType.Raw:
						writer.WriteRaw(array[j].String1);
						break;
					case XmlEventCache.XmlEventType.EntRef:
						writer.WriteEntityRef(array[j].String1);
						break;
					case XmlEventCache.XmlEventType.CharEnt:
						writer.WriteCharEntity((char)array[j].Object);
						break;
					case XmlEventCache.XmlEventType.SurrCharEnt:
					{
						char[] array2 = (char[])array[j].Object;
						writer.WriteSurrogateCharEntity(array2[0], array2[1]);
						break;
					}
					case XmlEventCache.XmlEventType.Base64:
					{
						byte[] array3 = (byte[])array[j].Object;
						writer.WriteBase64(array3, 0, array3.Length);
						break;
					}
					case XmlEventCache.XmlEventType.BinHex:
					{
						byte[] array3 = (byte[])array[j].Object;
						writer.WriteBinHex(array3, 0, array3.Length);
						break;
					}
					case XmlEventCache.XmlEventType.XmlDecl1:
						if (xmlRawWriter != null)
						{
							xmlRawWriter.WriteXmlDeclaration((XmlStandalone)array[j].Object);
						}
						break;
					case XmlEventCache.XmlEventType.XmlDecl2:
						if (xmlRawWriter != null)
						{
							xmlRawWriter.WriteXmlDeclaration(array[j].String1);
						}
						break;
					case XmlEventCache.XmlEventType.StartContent:
						if (xmlRawWriter != null)
						{
							xmlRawWriter.StartElementContent();
						}
						break;
					case XmlEventCache.XmlEventType.EndElem:
						if (xmlRawWriter != null)
						{
							xmlRawWriter.WriteEndElement(array[j].String1, array[j].String2, array[j].String3);
						}
						else
						{
							writer.WriteEndElement();
						}
						break;
					case XmlEventCache.XmlEventType.FullEndElem:
						if (xmlRawWriter != null)
						{
							xmlRawWriter.WriteFullEndElement(array[j].String1, array[j].String2, array[j].String3);
						}
						else
						{
							writer.WriteFullEndElement();
						}
						break;
					case XmlEventCache.XmlEventType.Nmsp:
						if (xmlRawWriter != null)
						{
							xmlRawWriter.WriteNamespaceDeclaration(array[j].String1, array[j].String2);
						}
						else
						{
							writer.WriteAttributeString("xmlns", array[j].String1, "http://www.w3.org/2000/xmlns/", array[j].String2);
						}
						break;
					case XmlEventCache.XmlEventType.EndBase64:
						if (xmlRawWriter != null)
						{
							xmlRawWriter.WriteEndBase64();
						}
						break;
					case XmlEventCache.XmlEventType.Close:
						writer.Close();
						break;
					case XmlEventCache.XmlEventType.Flush:
						writer.Flush();
						break;
					case XmlEventCache.XmlEventType.Dispose:
						((IDisposable)writer).Dispose();
						break;
					}
				}
			}
		}

		// Token: 0x06000267 RID: 615 RVA: 0x00009A60 File Offset: 0x00007C60
		public override void WriteDocType(string name, string pubid, string sysid, string subset)
		{
			this.AddEvent(XmlEventCache.XmlEventType.DocType, name, pubid, sysid, subset);
		}

		// Token: 0x06000268 RID: 616 RVA: 0x00009A6E File Offset: 0x00007C6E
		public override void WriteStartElement(string prefix, string localName, string ns)
		{
			this.AddEvent(XmlEventCache.XmlEventType.StartElem, prefix, localName, ns);
		}

		// Token: 0x06000269 RID: 617 RVA: 0x00009A7A File Offset: 0x00007C7A
		public override void WriteStartAttribute(string prefix, string localName, string ns)
		{
			this.AddEvent(XmlEventCache.XmlEventType.StartAttr, prefix, localName, ns);
		}

		// Token: 0x0600026A RID: 618 RVA: 0x00009A86 File Offset: 0x00007C86
		public override void WriteEndAttribute()
		{
			this.AddEvent(XmlEventCache.XmlEventType.EndAttr);
		}

		// Token: 0x0600026B RID: 619 RVA: 0x00009A8F File Offset: 0x00007C8F
		public override void WriteCData(string text)
		{
			this.AddEvent(XmlEventCache.XmlEventType.CData, text);
		}

		// Token: 0x0600026C RID: 620 RVA: 0x00009A99 File Offset: 0x00007C99
		public override void WriteComment(string text)
		{
			this.AddEvent(XmlEventCache.XmlEventType.Comment, text);
		}

		// Token: 0x0600026D RID: 621 RVA: 0x00009AA3 File Offset: 0x00007CA3
		public override void WriteProcessingInstruction(string name, string text)
		{
			this.AddEvent(XmlEventCache.XmlEventType.PI, name, text);
		}

		// Token: 0x0600026E RID: 622 RVA: 0x00009AAE File Offset: 0x00007CAE
		public override void WriteWhitespace(string ws)
		{
			this.AddEvent(XmlEventCache.XmlEventType.Whitespace, ws);
		}

		// Token: 0x0600026F RID: 623 RVA: 0x00009AB8 File Offset: 0x00007CB8
		public override void WriteString(string text)
		{
			if (this.pages == null)
			{
				this.singleText.ConcatNoDelimiter(text);
				return;
			}
			this.AddEvent(XmlEventCache.XmlEventType.String, text);
		}

		// Token: 0x06000270 RID: 624 RVA: 0x00006AA9 File Offset: 0x00004CA9
		public override void WriteChars(char[] buffer, int index, int count)
		{
			this.WriteString(new string(buffer, index, count));
		}

		// Token: 0x06000271 RID: 625 RVA: 0x00006AB9 File Offset: 0x00004CB9
		public override void WriteRaw(char[] buffer, int index, int count)
		{
			this.WriteRaw(new string(buffer, index, count));
		}

		// Token: 0x06000272 RID: 626 RVA: 0x00009AD8 File Offset: 0x00007CD8
		public override void WriteRaw(string data)
		{
			this.AddEvent(XmlEventCache.XmlEventType.Raw, data);
		}

		// Token: 0x06000273 RID: 627 RVA: 0x00009AE3 File Offset: 0x00007CE3
		public override void WriteEntityRef(string name)
		{
			this.AddEvent(XmlEventCache.XmlEventType.EntRef, name);
		}

		// Token: 0x06000274 RID: 628 RVA: 0x00009AEE File Offset: 0x00007CEE
		public override void WriteCharEntity(char ch)
		{
			this.AddEvent(XmlEventCache.XmlEventType.CharEnt, ch);
		}

		// Token: 0x06000275 RID: 629 RVA: 0x00009B00 File Offset: 0x00007D00
		public override void WriteSurrogateCharEntity(char lowChar, char highChar)
		{
			char[] array = new char[] { lowChar, highChar };
			this.AddEvent(XmlEventCache.XmlEventType.SurrCharEnt, array);
		}

		// Token: 0x06000276 RID: 630 RVA: 0x00009B25 File Offset: 0x00007D25
		public override void WriteBase64(byte[] buffer, int index, int count)
		{
			this.AddEvent(XmlEventCache.XmlEventType.Base64, XmlEventCache.ToBytes(buffer, index, count));
		}

		// Token: 0x06000277 RID: 631 RVA: 0x00009B37 File Offset: 0x00007D37
		public override void WriteBinHex(byte[] buffer, int index, int count)
		{
			this.AddEvent(XmlEventCache.XmlEventType.BinHex, XmlEventCache.ToBytes(buffer, index, count));
		}

		// Token: 0x06000278 RID: 632 RVA: 0x00009B49 File Offset: 0x00007D49
		public override void Close()
		{
			this.AddEvent(XmlEventCache.XmlEventType.Close);
		}

		// Token: 0x06000279 RID: 633 RVA: 0x00009B53 File Offset: 0x00007D53
		public override void Flush()
		{
			this.AddEvent(XmlEventCache.XmlEventType.Flush);
		}

		// Token: 0x0600027A RID: 634 RVA: 0x00009B5D File Offset: 0x00007D5D
		public override void WriteValue(string value)
		{
			this.WriteString(value);
		}

		// Token: 0x0600027B RID: 635 RVA: 0x00009B68 File Offset: 0x00007D68
		protected override void Dispose(bool disposing)
		{
			try
			{
				if (disposing)
				{
					this.AddEvent(XmlEventCache.XmlEventType.Dispose);
				}
			}
			finally
			{
				base.Dispose(disposing);
			}
		}

		// Token: 0x0600027C RID: 636 RVA: 0x00009B9C File Offset: 0x00007D9C
		internal override void WriteXmlDeclaration(XmlStandalone standalone)
		{
			this.AddEvent(XmlEventCache.XmlEventType.XmlDecl1, standalone);
		}

		// Token: 0x0600027D RID: 637 RVA: 0x00009BAC File Offset: 0x00007DAC
		internal override void WriteXmlDeclaration(string xmldecl)
		{
			this.AddEvent(XmlEventCache.XmlEventType.XmlDecl2, xmldecl);
		}

		// Token: 0x0600027E RID: 638 RVA: 0x00009BB7 File Offset: 0x00007DB7
		internal override void StartElementContent()
		{
			this.AddEvent(XmlEventCache.XmlEventType.StartContent);
		}

		// Token: 0x0600027F RID: 639 RVA: 0x00009BC1 File Offset: 0x00007DC1
		internal override void WriteEndElement(string prefix, string localName, string ns)
		{
			this.AddEvent(XmlEventCache.XmlEventType.EndElem, prefix, localName, ns);
		}

		// Token: 0x06000280 RID: 640 RVA: 0x00009BCE File Offset: 0x00007DCE
		internal override void WriteFullEndElement(string prefix, string localName, string ns)
		{
			this.AddEvent(XmlEventCache.XmlEventType.FullEndElem, prefix, localName, ns);
		}

		// Token: 0x06000281 RID: 641 RVA: 0x00009BDB File Offset: 0x00007DDB
		internal override void WriteNamespaceDeclaration(string prefix, string ns)
		{
			this.AddEvent(XmlEventCache.XmlEventType.Nmsp, prefix, ns);
		}

		// Token: 0x06000282 RID: 642 RVA: 0x00009BE7 File Offset: 0x00007DE7
		internal override void WriteEndBase64()
		{
			this.AddEvent(XmlEventCache.XmlEventType.EndBase64);
		}

		// Token: 0x06000283 RID: 643 RVA: 0x00009BF4 File Offset: 0x00007DF4
		private void AddEvent(XmlEventCache.XmlEventType eventType)
		{
			int num = this.NewEvent();
			this.pageCurr[num].InitEvent(eventType);
		}

		// Token: 0x06000284 RID: 644 RVA: 0x00009C1C File Offset: 0x00007E1C
		private void AddEvent(XmlEventCache.XmlEventType eventType, string s1)
		{
			int num = this.NewEvent();
			this.pageCurr[num].InitEvent(eventType, s1);
		}

		// Token: 0x06000285 RID: 645 RVA: 0x00009C44 File Offset: 0x00007E44
		private void AddEvent(XmlEventCache.XmlEventType eventType, string s1, string s2)
		{
			int num = this.NewEvent();
			this.pageCurr[num].InitEvent(eventType, s1, s2);
		}

		// Token: 0x06000286 RID: 646 RVA: 0x00009C6C File Offset: 0x00007E6C
		private void AddEvent(XmlEventCache.XmlEventType eventType, string s1, string s2, string s3)
		{
			int num = this.NewEvent();
			this.pageCurr[num].InitEvent(eventType, s1, s2, s3);
		}

		// Token: 0x06000287 RID: 647 RVA: 0x00009C98 File Offset: 0x00007E98
		private void AddEvent(XmlEventCache.XmlEventType eventType, string s1, string s2, string s3, object o)
		{
			int num = this.NewEvent();
			this.pageCurr[num].InitEvent(eventType, s1, s2, s3, o);
		}

		// Token: 0x06000288 RID: 648 RVA: 0x00009CC4 File Offset: 0x00007EC4
		private void AddEvent(XmlEventCache.XmlEventType eventType, object o)
		{
			int num = this.NewEvent();
			this.pageCurr[num].InitEvent(eventType, o);
		}

		// Token: 0x06000289 RID: 649 RVA: 0x00009CEC File Offset: 0x00007EEC
		private int NewEvent()
		{
			if (this.pages == null)
			{
				this.pages = new List<XmlEventCache.XmlEvent[]>();
				this.pageCurr = new XmlEventCache.XmlEvent[32];
				this.pages.Add(this.pageCurr);
				if (this.singleText.Count != 0)
				{
					this.pageCurr[0].InitEvent(XmlEventCache.XmlEventType.String, this.singleText.GetResult());
					this.pageSize++;
					this.singleText.Clear();
				}
			}
			else if (this.pageSize >= this.pageCurr.Length)
			{
				this.pageCurr = new XmlEventCache.XmlEvent[this.pageSize * 2];
				this.pages.Add(this.pageCurr);
				this.pageSize = 0;
			}
			int num = this.pageSize;
			this.pageSize = num + 1;
			return num;
		}

		// Token: 0x0600028A RID: 650 RVA: 0x00009DBC File Offset: 0x00007FBC
		private static byte[] ToBytes(byte[] buffer, int index, int count)
		{
			if (index != 0 || count != buffer.Length)
			{
				if (buffer.Length - index > count)
				{
					count = buffer.Length - index;
				}
				byte[] array = new byte[count];
				Array.Copy(buffer, index, array, 0, count);
				return array;
			}
			return buffer;
		}

		// Token: 0x040000DB RID: 219
		private List<XmlEventCache.XmlEvent[]> pages;

		// Token: 0x040000DC RID: 220
		private XmlEventCache.XmlEvent[] pageCurr;

		// Token: 0x040000DD RID: 221
		private int pageSize;

		// Token: 0x040000DE RID: 222
		private bool hasRootNode;

		// Token: 0x040000DF RID: 223
		private StringConcat singleText;

		// Token: 0x040000E0 RID: 224
		private string baseUri;

		// Token: 0x02000042 RID: 66
		private enum XmlEventType
		{
			// Token: 0x040000E2 RID: 226
			Unknown,
			// Token: 0x040000E3 RID: 227
			DocType,
			// Token: 0x040000E4 RID: 228
			StartElem,
			// Token: 0x040000E5 RID: 229
			StartAttr,
			// Token: 0x040000E6 RID: 230
			EndAttr,
			// Token: 0x040000E7 RID: 231
			CData,
			// Token: 0x040000E8 RID: 232
			Comment,
			// Token: 0x040000E9 RID: 233
			PI,
			// Token: 0x040000EA RID: 234
			Whitespace,
			// Token: 0x040000EB RID: 235
			String,
			// Token: 0x040000EC RID: 236
			Raw,
			// Token: 0x040000ED RID: 237
			EntRef,
			// Token: 0x040000EE RID: 238
			CharEnt,
			// Token: 0x040000EF RID: 239
			SurrCharEnt,
			// Token: 0x040000F0 RID: 240
			Base64,
			// Token: 0x040000F1 RID: 241
			BinHex,
			// Token: 0x040000F2 RID: 242
			XmlDecl1,
			// Token: 0x040000F3 RID: 243
			XmlDecl2,
			// Token: 0x040000F4 RID: 244
			StartContent,
			// Token: 0x040000F5 RID: 245
			EndElem,
			// Token: 0x040000F6 RID: 246
			FullEndElem,
			// Token: 0x040000F7 RID: 247
			Nmsp,
			// Token: 0x040000F8 RID: 248
			EndBase64,
			// Token: 0x040000F9 RID: 249
			Close,
			// Token: 0x040000FA RID: 250
			Flush,
			// Token: 0x040000FB RID: 251
			Dispose
		}

		// Token: 0x02000043 RID: 67
		private struct XmlEvent
		{
			// Token: 0x0600028B RID: 651 RVA: 0x00009DF5 File Offset: 0x00007FF5
			public void InitEvent(XmlEventCache.XmlEventType eventType)
			{
				this.eventType = eventType;
			}

			// Token: 0x0600028C RID: 652 RVA: 0x00009DFE File Offset: 0x00007FFE
			public void InitEvent(XmlEventCache.XmlEventType eventType, string s1)
			{
				this.eventType = eventType;
				this.s1 = s1;
			}

			// Token: 0x0600028D RID: 653 RVA: 0x00009E0E File Offset: 0x0000800E
			public void InitEvent(XmlEventCache.XmlEventType eventType, string s1, string s2)
			{
				this.eventType = eventType;
				this.s1 = s1;
				this.s2 = s2;
			}

			// Token: 0x0600028E RID: 654 RVA: 0x00009E25 File Offset: 0x00008025
			public void InitEvent(XmlEventCache.XmlEventType eventType, string s1, string s2, string s3)
			{
				this.eventType = eventType;
				this.s1 = s1;
				this.s2 = s2;
				this.s3 = s3;
			}

			// Token: 0x0600028F RID: 655 RVA: 0x00009E44 File Offset: 0x00008044
			public void InitEvent(XmlEventCache.XmlEventType eventType, string s1, string s2, string s3, object o)
			{
				this.eventType = eventType;
				this.s1 = s1;
				this.s2 = s2;
				this.s3 = s3;
				this.o = o;
			}

			// Token: 0x06000290 RID: 656 RVA: 0x00009E6B File Offset: 0x0000806B
			public void InitEvent(XmlEventCache.XmlEventType eventType, object o)
			{
				this.eventType = eventType;
				this.o = o;
			}

			// Token: 0x17000073 RID: 115
			// (get) Token: 0x06000291 RID: 657 RVA: 0x00009E7B File Offset: 0x0000807B
			public XmlEventCache.XmlEventType EventType
			{
				get
				{
					return this.eventType;
				}
			}

			// Token: 0x17000074 RID: 116
			// (get) Token: 0x06000292 RID: 658 RVA: 0x00009E83 File Offset: 0x00008083
			public string String1
			{
				get
				{
					return this.s1;
				}
			}

			// Token: 0x17000075 RID: 117
			// (get) Token: 0x06000293 RID: 659 RVA: 0x00009E8B File Offset: 0x0000808B
			public string String2
			{
				get
				{
					return this.s2;
				}
			}

			// Token: 0x17000076 RID: 118
			// (get) Token: 0x06000294 RID: 660 RVA: 0x00009E93 File Offset: 0x00008093
			public string String3
			{
				get
				{
					return this.s3;
				}
			}

			// Token: 0x17000077 RID: 119
			// (get) Token: 0x06000295 RID: 661 RVA: 0x00009E9B File Offset: 0x0000809B
			public object Object
			{
				get
				{
					return this.o;
				}
			}

			// Token: 0x040000FC RID: 252
			private XmlEventCache.XmlEventType eventType;

			// Token: 0x040000FD RID: 253
			private string s1;

			// Token: 0x040000FE RID: 254
			private string s2;

			// Token: 0x040000FF RID: 255
			private string s3;

			// Token: 0x04000100 RID: 256
			private object o;
		}
	}
}
