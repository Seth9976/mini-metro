using System;

namespace System.Xml
{
	// Token: 0x020000AA RID: 170
	internal class XmlUnspecifiedAttribute : XmlAttribute
	{
		// Token: 0x06000A48 RID: 2632 RVA: 0x0002D9D4 File Offset: 0x0002BBD4
		protected internal XmlUnspecifiedAttribute(string prefix, string localName, string namespaceURI, XmlDocument doc)
			: base(prefix, localName, namespaceURI, doc)
		{
		}

		// Token: 0x170002EB RID: 747
		// (get) Token: 0x06000A49 RID: 2633 RVA: 0x0002D9E1 File Offset: 0x0002BBE1
		public override bool Specified
		{
			get
			{
				return this.fSpecified;
			}
		}

		// Token: 0x06000A4A RID: 2634 RVA: 0x0002D9EC File Offset: 0x0002BBEC
		public override XmlNode CloneNode(bool deep)
		{
			XmlDocument ownerDocument = this.OwnerDocument;
			XmlUnspecifiedAttribute xmlUnspecifiedAttribute = (XmlUnspecifiedAttribute)ownerDocument.CreateDefaultAttribute(this.Prefix, this.LocalName, this.NamespaceURI);
			xmlUnspecifiedAttribute.CopyChildren(ownerDocument, this, true);
			xmlUnspecifiedAttribute.fSpecified = true;
			return xmlUnspecifiedAttribute;
		}

		// Token: 0x170002EC RID: 748
		// (set) Token: 0x06000A4B RID: 2635 RVA: 0x0002DA2D File Offset: 0x0002BC2D
		public override string InnerText
		{
			set
			{
				base.InnerText = value;
				this.fSpecified = true;
			}
		}

		// Token: 0x06000A4C RID: 2636 RVA: 0x0002DA3D File Offset: 0x0002BC3D
		public override XmlNode InsertBefore(XmlNode newChild, XmlNode refChild)
		{
			XmlNode xmlNode = base.InsertBefore(newChild, refChild);
			this.fSpecified = true;
			return xmlNode;
		}

		// Token: 0x06000A4D RID: 2637 RVA: 0x0002DA4E File Offset: 0x0002BC4E
		public override XmlNode InsertAfter(XmlNode newChild, XmlNode refChild)
		{
			XmlNode xmlNode = base.InsertAfter(newChild, refChild);
			this.fSpecified = true;
			return xmlNode;
		}

		// Token: 0x06000A4E RID: 2638 RVA: 0x0002DA5F File Offset: 0x0002BC5F
		public override XmlNode RemoveChild(XmlNode oldChild)
		{
			XmlNode xmlNode = base.RemoveChild(oldChild);
			this.fSpecified = true;
			return xmlNode;
		}

		// Token: 0x06000A4F RID: 2639 RVA: 0x0002DA6F File Offset: 0x0002BC6F
		public override XmlNode AppendChild(XmlNode newChild)
		{
			XmlNode xmlNode = base.AppendChild(newChild);
			this.fSpecified = true;
			return xmlNode;
		}

		// Token: 0x06000A50 RID: 2640 RVA: 0x0002DA7F File Offset: 0x0002BC7F
		public override void WriteTo(XmlWriter w)
		{
			if (this.fSpecified)
			{
				base.WriteTo(w);
			}
		}

		// Token: 0x06000A51 RID: 2641 RVA: 0x0002DA90 File Offset: 0x0002BC90
		internal void SetSpecified(bool f)
		{
			this.fSpecified = f;
		}

		// Token: 0x04000430 RID: 1072
		private bool fSpecified;
	}
}
