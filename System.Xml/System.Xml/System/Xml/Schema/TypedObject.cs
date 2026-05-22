using System;
using System.Globalization;

namespace System.Xml.Schema
{
	// Token: 0x020001BC RID: 444
	internal class TypedObject
	{
		// Token: 0x1700058B RID: 1419
		// (get) Token: 0x0600170E RID: 5902 RVA: 0x00083D3A File Offset: 0x00081F3A
		public int Dim
		{
			get
			{
				return this.dim;
			}
		}

		// Token: 0x1700058C RID: 1420
		// (get) Token: 0x0600170F RID: 5903 RVA: 0x00083D42 File Offset: 0x00081F42
		public bool IsList
		{
			get
			{
				return this.isList;
			}
		}

		// Token: 0x1700058D RID: 1421
		// (get) Token: 0x06001710 RID: 5904 RVA: 0x00083D4A File Offset: 0x00081F4A
		public bool IsDecimal
		{
			get
			{
				return this.dstruct.IsDecimal;
			}
		}

		// Token: 0x1700058E RID: 1422
		// (get) Token: 0x06001711 RID: 5905 RVA: 0x00083D57 File Offset: 0x00081F57
		public decimal[] Dvalue
		{
			get
			{
				return this.dstruct.Dvalue;
			}
		}

		// Token: 0x1700058F RID: 1423
		// (get) Token: 0x06001712 RID: 5906 RVA: 0x00083D64 File Offset: 0x00081F64
		public object Value
		{
			get
			{
				return this.ovalue;
			}
		}

		// Token: 0x17000590 RID: 1424
		// (get) Token: 0x06001713 RID: 5907 RVA: 0x00083D6C File Offset: 0x00081F6C
		public XmlSchemaDatatype Type
		{
			get
			{
				return this.xsdtype;
			}
		}

		// Token: 0x06001714 RID: 5908 RVA: 0x00083D74 File Offset: 0x00081F74
		public TypedObject(object obj, string svalue, XmlSchemaDatatype xsdtype)
		{
			this.ovalue = obj;
			this.svalue = svalue;
			this.xsdtype = xsdtype;
			if (xsdtype.Variety == XmlSchemaDatatypeVariety.List || xsdtype is Datatype_base64Binary || xsdtype is Datatype_hexBinary)
			{
				this.isList = true;
				this.dim = ((Array)obj).Length;
			}
		}

		// Token: 0x06001715 RID: 5909 RVA: 0x00083DD4 File Offset: 0x00081FD4
		public override string ToString()
		{
			return this.svalue;
		}

		// Token: 0x06001716 RID: 5910 RVA: 0x00083DDC File Offset: 0x00081FDC
		public void SetDecimal()
		{
			if (this.dstruct != null)
			{
				return;
			}
			XmlTypeCode typeCode = this.xsdtype.TypeCode;
			if (typeCode == XmlTypeCode.Decimal || typeCode - XmlTypeCode.Integer <= 12)
			{
				if (this.isList)
				{
					this.dstruct = new TypedObject.DecimalStruct(this.dim);
					for (int i = 0; i < this.dim; i++)
					{
						this.dstruct.Dvalue[i] = Convert.ToDecimal(((Array)this.ovalue).GetValue(i), NumberFormatInfo.InvariantInfo);
					}
				}
				else
				{
					this.dstruct = new TypedObject.DecimalStruct();
					this.dstruct.Dvalue[0] = Convert.ToDecimal(this.ovalue, NumberFormatInfo.InvariantInfo);
				}
				this.dstruct.IsDecimal = true;
				return;
			}
			if (this.isList)
			{
				this.dstruct = new TypedObject.DecimalStruct(this.dim);
				return;
			}
			this.dstruct = new TypedObject.DecimalStruct();
		}

		// Token: 0x06001717 RID: 5911 RVA: 0x00083EC4 File Offset: 0x000820C4
		private bool ListDValueEquals(TypedObject other)
		{
			for (int i = 0; i < this.Dim; i++)
			{
				if (this.Dvalue[i] != other.Dvalue[i])
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x06001718 RID: 5912 RVA: 0x00083F04 File Offset: 0x00082104
		public bool Equals(TypedObject other)
		{
			if (this.Dim != other.Dim)
			{
				return false;
			}
			if (this.Type != other.Type)
			{
				if (!this.Type.IsComparable(other.Type))
				{
					return false;
				}
				other.SetDecimal();
				this.SetDecimal();
				if (this.IsDecimal && other.IsDecimal)
				{
					return this.ListDValueEquals(other);
				}
			}
			if (this.IsList)
			{
				if (other.IsList)
				{
					return this.Type.Compare(this.Value, other.Value) == 0;
				}
				Array array = this.Value as Array;
				XmlAtomicValue[] array2 = array as XmlAtomicValue[];
				if (array2 != null)
				{
					return array2.Length == 1 && array2.GetValue(0).Equals(other.Value);
				}
				return array.Length == 1 && array.GetValue(0).Equals(other.Value);
			}
			else
			{
				if (!other.IsList)
				{
					return this.Value.Equals(other.Value);
				}
				Array array3 = other.Value as Array;
				XmlAtomicValue[] array4 = array3 as XmlAtomicValue[];
				if (array4 != null)
				{
					return array4.Length == 1 && array4.GetValue(0).Equals(this.Value);
				}
				return array3.Length == 1 && array3.GetValue(0).Equals(this.Value);
			}
		}

		// Token: 0x040008ED RID: 2285
		private TypedObject.DecimalStruct dstruct;

		// Token: 0x040008EE RID: 2286
		private object ovalue;

		// Token: 0x040008EF RID: 2287
		private string svalue;

		// Token: 0x040008F0 RID: 2288
		private XmlSchemaDatatype xsdtype;

		// Token: 0x040008F1 RID: 2289
		private int dim = 1;

		// Token: 0x040008F2 RID: 2290
		private bool isList;

		// Token: 0x020001BD RID: 445
		private class DecimalStruct
		{
			// Token: 0x17000591 RID: 1425
			// (get) Token: 0x06001719 RID: 5913 RVA: 0x0008404A File Offset: 0x0008224A
			// (set) Token: 0x0600171A RID: 5914 RVA: 0x00084052 File Offset: 0x00082252
			public bool IsDecimal
			{
				get
				{
					return this.isDecimal;
				}
				set
				{
					this.isDecimal = value;
				}
			}

			// Token: 0x17000592 RID: 1426
			// (get) Token: 0x0600171B RID: 5915 RVA: 0x0008405B File Offset: 0x0008225B
			public decimal[] Dvalue
			{
				get
				{
					return this.dvalue;
				}
			}

			// Token: 0x0600171C RID: 5916 RVA: 0x00084063 File Offset: 0x00082263
			public DecimalStruct()
			{
				this.dvalue = new decimal[1];
			}

			// Token: 0x0600171D RID: 5917 RVA: 0x00084077 File Offset: 0x00082277
			public DecimalStruct(int dim)
			{
				this.dvalue = new decimal[dim];
			}

			// Token: 0x040008F3 RID: 2291
			private bool isDecimal;

			// Token: 0x040008F4 RID: 2292
			private decimal[] dvalue;
		}
	}
}
