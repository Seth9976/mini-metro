using System;
using System.Xml.Schema;

namespace System.Xml
{
	// Token: 0x0200009B RID: 155
	internal sealed class XmlNameEx : XmlName
	{
		// Token: 0x06000943 RID: 2371 RVA: 0x0002A0BC File Offset: 0x000282BC
		internal XmlNameEx(string prefix, string localName, string ns, int hashCode, XmlDocument ownerDoc, XmlName next, IXmlSchemaInfo schemaInfo)
			: base(prefix, localName, ns, hashCode, ownerDoc, next)
		{
			this.SetValidity(schemaInfo.Validity);
			this.SetIsDefault(schemaInfo.IsDefault);
			this.SetIsNil(schemaInfo.IsNil);
			this.memberType = schemaInfo.MemberType;
			this.schemaType = schemaInfo.SchemaType;
			this.decl = ((schemaInfo.SchemaElement != null) ? schemaInfo.SchemaElement : schemaInfo.SchemaAttribute);
		}

		// Token: 0x17000283 RID: 643
		// (get) Token: 0x06000944 RID: 2372 RVA: 0x0002A138 File Offset: 0x00028338
		public override XmlSchemaValidity Validity
		{
			get
			{
				if (!this.ownerDoc.CanReportValidity)
				{
					return XmlSchemaValidity.NotKnown;
				}
				return (XmlSchemaValidity)(this.flags & 3);
			}
		}

		// Token: 0x17000284 RID: 644
		// (get) Token: 0x06000945 RID: 2373 RVA: 0x0002A151 File Offset: 0x00028351
		public override bool IsDefault
		{
			get
			{
				return (this.flags & 4) > 0;
			}
		}

		// Token: 0x17000285 RID: 645
		// (get) Token: 0x06000946 RID: 2374 RVA: 0x0002A15E File Offset: 0x0002835E
		public override bool IsNil
		{
			get
			{
				return (this.flags & 8) > 0;
			}
		}

		// Token: 0x17000286 RID: 646
		// (get) Token: 0x06000947 RID: 2375 RVA: 0x0002A16B File Offset: 0x0002836B
		public override XmlSchemaSimpleType MemberType
		{
			get
			{
				return this.memberType;
			}
		}

		// Token: 0x17000287 RID: 647
		// (get) Token: 0x06000948 RID: 2376 RVA: 0x0002A173 File Offset: 0x00028373
		public override XmlSchemaType SchemaType
		{
			get
			{
				return this.schemaType;
			}
		}

		// Token: 0x17000288 RID: 648
		// (get) Token: 0x06000949 RID: 2377 RVA: 0x0002A17B File Offset: 0x0002837B
		public override XmlSchemaElement SchemaElement
		{
			get
			{
				return this.decl as XmlSchemaElement;
			}
		}

		// Token: 0x17000289 RID: 649
		// (get) Token: 0x0600094A RID: 2378 RVA: 0x0002A188 File Offset: 0x00028388
		public override XmlSchemaAttribute SchemaAttribute
		{
			get
			{
				return this.decl as XmlSchemaAttribute;
			}
		}

		// Token: 0x0600094B RID: 2379 RVA: 0x0002A195 File Offset: 0x00028395
		public void SetValidity(XmlSchemaValidity value)
		{
			this.flags = (byte)(((int)this.flags & -4) | (int)((byte)value));
		}

		// Token: 0x0600094C RID: 2380 RVA: 0x0002A1AA File Offset: 0x000283AA
		public void SetIsDefault(bool value)
		{
			if (value)
			{
				this.flags |= 4;
				return;
			}
			this.flags = (byte)((int)this.flags & -5);
		}

		// Token: 0x0600094D RID: 2381 RVA: 0x0002A1CF File Offset: 0x000283CF
		public void SetIsNil(bool value)
		{
			if (value)
			{
				this.flags |= 8;
				return;
			}
			this.flags = (byte)((int)this.flags & -9);
		}

		// Token: 0x0600094E RID: 2382 RVA: 0x0002A1F4 File Offset: 0x000283F4
		public override bool Equals(IXmlSchemaInfo schemaInfo)
		{
			return schemaInfo != null && schemaInfo.Validity == (XmlSchemaValidity)(this.flags & 3) && schemaInfo.IsDefault == (this.flags & 4) > 0 && schemaInfo.IsNil == (this.flags & 8) > 0 && schemaInfo.MemberType == this.memberType && schemaInfo.SchemaType == this.schemaType && schemaInfo.SchemaElement == this.decl as XmlSchemaElement && schemaInfo.SchemaAttribute == this.decl as XmlSchemaAttribute;
		}

		// Token: 0x040003FF RID: 1023
		private byte flags;

		// Token: 0x04000400 RID: 1024
		private XmlSchemaSimpleType memberType;

		// Token: 0x04000401 RID: 1025
		private XmlSchemaType schemaType;

		// Token: 0x04000402 RID: 1026
		private object decl;
	}
}
