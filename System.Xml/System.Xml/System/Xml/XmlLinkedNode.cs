using System;

namespace System.Xml
{
	/// <summary>Gets the node immediately preceding or following this node.</summary>
	// Token: 0x02000098 RID: 152
	public abstract class XmlLinkedNode : XmlNode
	{
		// Token: 0x06000914 RID: 2324 RVA: 0x000286EF File Offset: 0x000268EF
		internal XmlLinkedNode(XmlDocument doc)
			: base(doc)
		{
			this.next = null;
		}

		/// <summary>Gets the node immediately preceding this node.</summary>
		/// <returns>The preceding <see cref="T:System.Xml.XmlNode" /> or null if one does not exist.</returns>
		// Token: 0x17000274 RID: 628
		// (get) Token: 0x06000915 RID: 2325 RVA: 0x00028700 File Offset: 0x00026900
		public override XmlNode PreviousSibling
		{
			get
			{
				XmlNode parentNode = this.ParentNode;
				if (parentNode != null)
				{
					XmlNode xmlNode;
					XmlNode nextSibling;
					for (xmlNode = parentNode.FirstChild; xmlNode != null; xmlNode = nextSibling)
					{
						nextSibling = xmlNode.NextSibling;
						if (nextSibling == this)
						{
							break;
						}
					}
					return xmlNode;
				}
				return null;
			}
		}

		/// <summary>Gets the node immediately following this node.</summary>
		/// <returns>The <see cref="T:System.Xml.XmlNode" /> immediately following this node or null if one does not exist.</returns>
		// Token: 0x17000275 RID: 629
		// (get) Token: 0x06000916 RID: 2326 RVA: 0x00028734 File Offset: 0x00026934
		public override XmlNode NextSibling
		{
			get
			{
				XmlNode parentNode = this.ParentNode;
				if (parentNode != null && this.next != parentNode.FirstChild)
				{
					return this.next;
				}
				return null;
			}
		}

		// Token: 0x040003F4 RID: 1012
		internal XmlLinkedNode next;
	}
}
