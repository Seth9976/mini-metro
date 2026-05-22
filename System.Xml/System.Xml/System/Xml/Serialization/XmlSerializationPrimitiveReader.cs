using System;

namespace System.Xml.Serialization
{
	// Token: 0x02000128 RID: 296
	internal class XmlSerializationPrimitiveReader : XmlSerializationReader
	{
		// Token: 0x06000EC5 RID: 3781 RVA: 0x0004042C File Offset: 0x0003E62C
		internal object Read_string()
		{
			object obj = null;
			base.Reader.MoveToContent();
			if (base.Reader.NodeType == XmlNodeType.Element)
			{
				if (base.Reader.LocalName != this.id1_string || base.Reader.NamespaceURI != this.id2_Item)
				{
					throw base.CreateUnknownNodeException();
				}
				if (base.ReadNull())
				{
					obj = null;
				}
				else
				{
					obj = base.Reader.ReadElementString();
				}
			}
			else
			{
				base.UnknownNode(null);
			}
			return obj;
		}

		// Token: 0x06000EC6 RID: 3782 RVA: 0x000404A4 File Offset: 0x0003E6A4
		internal object Read_int()
		{
			object obj = null;
			base.Reader.MoveToContent();
			if (base.Reader.NodeType == XmlNodeType.Element)
			{
				if (base.Reader.LocalName != this.id3_int || base.Reader.NamespaceURI != this.id2_Item)
				{
					throw base.CreateUnknownNodeException();
				}
				obj = XmlConvert.ToInt32(base.Reader.ReadElementString());
			}
			else
			{
				base.UnknownNode(null);
			}
			return obj;
		}

		// Token: 0x06000EC7 RID: 3783 RVA: 0x0004051C File Offset: 0x0003E71C
		internal object Read_boolean()
		{
			object obj = null;
			base.Reader.MoveToContent();
			if (base.Reader.NodeType == XmlNodeType.Element)
			{
				if (base.Reader.LocalName != this.id4_boolean || base.Reader.NamespaceURI != this.id2_Item)
				{
					throw base.CreateUnknownNodeException();
				}
				obj = XmlConvert.ToBoolean(base.Reader.ReadElementString());
			}
			else
			{
				base.UnknownNode(null);
			}
			return obj;
		}

		// Token: 0x06000EC8 RID: 3784 RVA: 0x00040594 File Offset: 0x0003E794
		internal object Read_short()
		{
			object obj = null;
			base.Reader.MoveToContent();
			if (base.Reader.NodeType == XmlNodeType.Element)
			{
				if (base.Reader.LocalName != this.id5_short || base.Reader.NamespaceURI != this.id2_Item)
				{
					throw base.CreateUnknownNodeException();
				}
				obj = XmlConvert.ToInt16(base.Reader.ReadElementString());
			}
			else
			{
				base.UnknownNode(null);
			}
			return obj;
		}

		// Token: 0x06000EC9 RID: 3785 RVA: 0x0004060C File Offset: 0x0003E80C
		internal object Read_long()
		{
			object obj = null;
			base.Reader.MoveToContent();
			if (base.Reader.NodeType == XmlNodeType.Element)
			{
				if (base.Reader.LocalName != this.id6_long || base.Reader.NamespaceURI != this.id2_Item)
				{
					throw base.CreateUnknownNodeException();
				}
				obj = XmlConvert.ToInt64(base.Reader.ReadElementString());
			}
			else
			{
				base.UnknownNode(null);
			}
			return obj;
		}

		// Token: 0x06000ECA RID: 3786 RVA: 0x00040684 File Offset: 0x0003E884
		internal object Read_float()
		{
			object obj = null;
			base.Reader.MoveToContent();
			if (base.Reader.NodeType == XmlNodeType.Element)
			{
				if (base.Reader.LocalName != this.id7_float || base.Reader.NamespaceURI != this.id2_Item)
				{
					throw base.CreateUnknownNodeException();
				}
				obj = XmlConvert.ToSingle(base.Reader.ReadElementString());
			}
			else
			{
				base.UnknownNode(null);
			}
			return obj;
		}

		// Token: 0x06000ECB RID: 3787 RVA: 0x000406FC File Offset: 0x0003E8FC
		internal object Read_double()
		{
			object obj = null;
			base.Reader.MoveToContent();
			if (base.Reader.NodeType == XmlNodeType.Element)
			{
				if (base.Reader.LocalName != this.id8_double || base.Reader.NamespaceURI != this.id2_Item)
				{
					throw base.CreateUnknownNodeException();
				}
				obj = XmlConvert.ToDouble(base.Reader.ReadElementString());
			}
			else
			{
				base.UnknownNode(null);
			}
			return obj;
		}

		// Token: 0x06000ECC RID: 3788 RVA: 0x00040774 File Offset: 0x0003E974
		internal object Read_decimal()
		{
			object obj = null;
			base.Reader.MoveToContent();
			if (base.Reader.NodeType == XmlNodeType.Element)
			{
				if (base.Reader.LocalName != this.id9_decimal || base.Reader.NamespaceURI != this.id2_Item)
				{
					throw base.CreateUnknownNodeException();
				}
				obj = XmlConvert.ToDecimal(base.Reader.ReadElementString());
			}
			else
			{
				base.UnknownNode(null);
			}
			return obj;
		}

		// Token: 0x06000ECD RID: 3789 RVA: 0x000407EC File Offset: 0x0003E9EC
		internal object Read_dateTime()
		{
			object obj = null;
			base.Reader.MoveToContent();
			if (base.Reader.NodeType == XmlNodeType.Element)
			{
				if (base.Reader.LocalName != this.id10_dateTime || base.Reader.NamespaceURI != this.id2_Item)
				{
					throw base.CreateUnknownNodeException();
				}
				obj = XmlSerializationReader.ToDateTime(base.Reader.ReadElementString());
			}
			else
			{
				base.UnknownNode(null);
			}
			return obj;
		}

		// Token: 0x06000ECE RID: 3790 RVA: 0x00040864 File Offset: 0x0003EA64
		internal object Read_unsignedByte()
		{
			object obj = null;
			base.Reader.MoveToContent();
			if (base.Reader.NodeType == XmlNodeType.Element)
			{
				if (base.Reader.LocalName != this.id11_unsignedByte || base.Reader.NamespaceURI != this.id2_Item)
				{
					throw base.CreateUnknownNodeException();
				}
				obj = XmlConvert.ToByte(base.Reader.ReadElementString());
			}
			else
			{
				base.UnknownNode(null);
			}
			return obj;
		}

		// Token: 0x06000ECF RID: 3791 RVA: 0x000408DC File Offset: 0x0003EADC
		internal object Read_byte()
		{
			object obj = null;
			base.Reader.MoveToContent();
			if (base.Reader.NodeType == XmlNodeType.Element)
			{
				if (base.Reader.LocalName != this.id12_byte || base.Reader.NamespaceURI != this.id2_Item)
				{
					throw base.CreateUnknownNodeException();
				}
				obj = XmlConvert.ToSByte(base.Reader.ReadElementString());
			}
			else
			{
				base.UnknownNode(null);
			}
			return obj;
		}

		// Token: 0x06000ED0 RID: 3792 RVA: 0x00040954 File Offset: 0x0003EB54
		internal object Read_unsignedShort()
		{
			object obj = null;
			base.Reader.MoveToContent();
			if (base.Reader.NodeType == XmlNodeType.Element)
			{
				if (base.Reader.LocalName != this.id13_unsignedShort || base.Reader.NamespaceURI != this.id2_Item)
				{
					throw base.CreateUnknownNodeException();
				}
				obj = XmlConvert.ToUInt16(base.Reader.ReadElementString());
			}
			else
			{
				base.UnknownNode(null);
			}
			return obj;
		}

		// Token: 0x06000ED1 RID: 3793 RVA: 0x000409CC File Offset: 0x0003EBCC
		internal object Read_unsignedInt()
		{
			object obj = null;
			base.Reader.MoveToContent();
			if (base.Reader.NodeType == XmlNodeType.Element)
			{
				if (base.Reader.LocalName != this.id14_unsignedInt || base.Reader.NamespaceURI != this.id2_Item)
				{
					throw base.CreateUnknownNodeException();
				}
				obj = XmlConvert.ToUInt32(base.Reader.ReadElementString());
			}
			else
			{
				base.UnknownNode(null);
			}
			return obj;
		}

		// Token: 0x06000ED2 RID: 3794 RVA: 0x00040A44 File Offset: 0x0003EC44
		internal object Read_unsignedLong()
		{
			object obj = null;
			base.Reader.MoveToContent();
			if (base.Reader.NodeType == XmlNodeType.Element)
			{
				if (base.Reader.LocalName != this.id15_unsignedLong || base.Reader.NamespaceURI != this.id2_Item)
				{
					throw base.CreateUnknownNodeException();
				}
				obj = XmlConvert.ToUInt64(base.Reader.ReadElementString());
			}
			else
			{
				base.UnknownNode(null);
			}
			return obj;
		}

		// Token: 0x06000ED3 RID: 3795 RVA: 0x00040ABC File Offset: 0x0003ECBC
		internal object Read_base64Binary()
		{
			object obj = null;
			base.Reader.MoveToContent();
			if (base.Reader.NodeType == XmlNodeType.Element)
			{
				if (base.Reader.LocalName != this.id16_base64Binary || base.Reader.NamespaceURI != this.id2_Item)
				{
					throw base.CreateUnknownNodeException();
				}
				if (base.ReadNull())
				{
					obj = null;
				}
				else
				{
					obj = base.ToByteArrayBase64(false);
				}
			}
			else
			{
				base.UnknownNode(null);
			}
			return obj;
		}

		// Token: 0x06000ED4 RID: 3796 RVA: 0x00040B30 File Offset: 0x0003ED30
		internal object Read_guid()
		{
			object obj = null;
			base.Reader.MoveToContent();
			if (base.Reader.NodeType == XmlNodeType.Element)
			{
				if (base.Reader.LocalName != this.id17_guid || base.Reader.NamespaceURI != this.id2_Item)
				{
					throw base.CreateUnknownNodeException();
				}
				obj = XmlConvert.ToGuid(base.Reader.ReadElementString());
			}
			else
			{
				base.UnknownNode(null);
			}
			return obj;
		}

		// Token: 0x06000ED5 RID: 3797 RVA: 0x00040BA8 File Offset: 0x0003EDA8
		internal object Read_TimeSpan()
		{
			object obj = null;
			base.Reader.MoveToContent();
			if (base.Reader.NodeType == XmlNodeType.Element)
			{
				if (base.Reader.LocalName != this.id19_TimeSpan || base.Reader.NamespaceURI != this.id2_Item)
				{
					throw base.CreateUnknownNodeException();
				}
				if (base.Reader.IsEmptyElement)
				{
					base.Reader.Skip();
					obj = default(TimeSpan);
				}
				else
				{
					obj = XmlConvert.ToTimeSpan(base.Reader.ReadElementString());
				}
			}
			else
			{
				base.UnknownNode(null);
			}
			return obj;
		}

		// Token: 0x06000ED6 RID: 3798 RVA: 0x00040C48 File Offset: 0x0003EE48
		internal object Read_char()
		{
			object obj = null;
			base.Reader.MoveToContent();
			if (base.Reader.NodeType == XmlNodeType.Element)
			{
				if (base.Reader.LocalName != this.id18_char || base.Reader.NamespaceURI != this.id2_Item)
				{
					throw base.CreateUnknownNodeException();
				}
				obj = XmlSerializationReader.ToChar(base.Reader.ReadElementString());
			}
			else
			{
				base.UnknownNode(null);
			}
			return obj;
		}

		// Token: 0x06000ED7 RID: 3799 RVA: 0x00040CC0 File Offset: 0x0003EEC0
		internal object Read_QName()
		{
			object obj = null;
			base.Reader.MoveToContent();
			if (base.Reader.NodeType == XmlNodeType.Element)
			{
				if (base.Reader.LocalName != this.id1_QName || base.Reader.NamespaceURI != this.id2_Item)
				{
					throw base.CreateUnknownNodeException();
				}
				if (base.ReadNull())
				{
					obj = null;
				}
				else
				{
					obj = base.ReadElementQualifiedName();
				}
			}
			else
			{
				base.UnknownNode(null);
			}
			return obj;
		}

		// Token: 0x06000ED8 RID: 3800 RVA: 0x00003060 File Offset: 0x00001260
		protected override void InitCallbacks()
		{
		}

		// Token: 0x06000ED9 RID: 3801 RVA: 0x00040D34 File Offset: 0x0003EF34
		protected override void InitIDs()
		{
			this.id4_boolean = base.Reader.NameTable.Add("boolean");
			this.id14_unsignedInt = base.Reader.NameTable.Add("unsignedInt");
			this.id15_unsignedLong = base.Reader.NameTable.Add("unsignedLong");
			this.id7_float = base.Reader.NameTable.Add("float");
			this.id10_dateTime = base.Reader.NameTable.Add("dateTime");
			this.id6_long = base.Reader.NameTable.Add("long");
			this.id9_decimal = base.Reader.NameTable.Add("decimal");
			this.id8_double = base.Reader.NameTable.Add("double");
			this.id17_guid = base.Reader.NameTable.Add("guid");
			if (LocalAppContextSwitches.EnableTimeSpanSerialization)
			{
				this.id19_TimeSpan = base.Reader.NameTable.Add("TimeSpan");
			}
			this.id2_Item = base.Reader.NameTable.Add("");
			this.id13_unsignedShort = base.Reader.NameTable.Add("unsignedShort");
			this.id18_char = base.Reader.NameTable.Add("char");
			this.id3_int = base.Reader.NameTable.Add("int");
			this.id12_byte = base.Reader.NameTable.Add("byte");
			this.id16_base64Binary = base.Reader.NameTable.Add("base64Binary");
			this.id11_unsignedByte = base.Reader.NameTable.Add("unsignedByte");
			this.id5_short = base.Reader.NameTable.Add("short");
			this.id1_string = base.Reader.NameTable.Add("string");
			this.id1_QName = base.Reader.NameTable.Add("QName");
		}

		// Token: 0x04000639 RID: 1593
		private string id4_boolean;

		// Token: 0x0400063A RID: 1594
		private string id14_unsignedInt;

		// Token: 0x0400063B RID: 1595
		private string id15_unsignedLong;

		// Token: 0x0400063C RID: 1596
		private string id7_float;

		// Token: 0x0400063D RID: 1597
		private string id10_dateTime;

		// Token: 0x0400063E RID: 1598
		private string id6_long;

		// Token: 0x0400063F RID: 1599
		private string id9_decimal;

		// Token: 0x04000640 RID: 1600
		private string id8_double;

		// Token: 0x04000641 RID: 1601
		private string id17_guid;

		// Token: 0x04000642 RID: 1602
		private string id19_TimeSpan;

		// Token: 0x04000643 RID: 1603
		private string id2_Item;

		// Token: 0x04000644 RID: 1604
		private string id13_unsignedShort;

		// Token: 0x04000645 RID: 1605
		private string id18_char;

		// Token: 0x04000646 RID: 1606
		private string id3_int;

		// Token: 0x04000647 RID: 1607
		private string id12_byte;

		// Token: 0x04000648 RID: 1608
		private string id16_base64Binary;

		// Token: 0x04000649 RID: 1609
		private string id11_unsignedByte;

		// Token: 0x0400064A RID: 1610
		private string id5_short;

		// Token: 0x0400064B RID: 1611
		private string id1_string;

		// Token: 0x0400064C RID: 1612
		private string id1_QName;
	}
}
