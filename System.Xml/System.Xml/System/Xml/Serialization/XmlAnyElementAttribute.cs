using System;

namespace System.Xml.Serialization
{
	/// <summary>Specifies that the member (a field that returns an array of <see cref="T:System.Xml.XmlElement" /> or <see cref="T:System.Xml.XmlNode" /> objects) contains objects that represent any XML element that has no corresponding member in the object being serialized or deserialized.</summary>
	// Token: 0x02000149 RID: 329
	[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field | AttributeTargets.Parameter | AttributeTargets.ReturnValue, AllowMultiple = true)]
	public class XmlAnyElementAttribute : Attribute
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Xml.Serialization.XmlAnyElementAttribute" /> class.</summary>
		// Token: 0x06001054 RID: 4180 RVA: 0x0004AB5E File Offset: 0x00048D5E
		public XmlAnyElementAttribute()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Xml.Serialization.XmlAnyElementAttribute" /> class and specifies the XML element name generated in the XML document.</summary>
		/// <param name="name">The name of the XML element that the <see cref="T:System.Xml.Serialization.XmlSerializer" /> generates. </param>
		// Token: 0x06001055 RID: 4181 RVA: 0x0004AB6D File Offset: 0x00048D6D
		public XmlAnyElementAttribute(string name)
		{
			this.name = name;
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Xml.Serialization.XmlAnyElementAttribute" /> class and specifies the XML element name generated in the XML document and its XML namespace.</summary>
		/// <param name="name">The name of the XML element that the <see cref="T:System.Xml.Serialization.XmlSerializer" /> generates. </param>
		/// <param name="ns">The XML namespace of the XML element. </param>
		// Token: 0x06001056 RID: 4182 RVA: 0x0004AB83 File Offset: 0x00048D83
		public XmlAnyElementAttribute(string name, string ns)
		{
			this.name = name;
			this.ns = ns;
			this.nsSpecified = true;
		}

		/// <summary>Gets or sets the XML element name.</summary>
		/// <returns>The name of the XML element.</returns>
		/// <exception cref="T:System.InvalidOperationException">The element name of an array member does not match the element name specified by the <see cref="P:System.Xml.Serialization.XmlAnyElementAttribute.Name" /> property. </exception>
		// Token: 0x17000439 RID: 1081
		// (get) Token: 0x06001057 RID: 4183 RVA: 0x0004ABA7 File Offset: 0x00048DA7
		// (set) Token: 0x06001058 RID: 4184 RVA: 0x0004ABBD File Offset: 0x00048DBD
		public string Name
		{
			get
			{
				if (this.name != null)
				{
					return this.name;
				}
				return string.Empty;
			}
			set
			{
				this.name = value;
			}
		}

		/// <summary>Gets or sets the XML namespace generated in the XML document.</summary>
		/// <returns>An XML namespace.</returns>
		// Token: 0x1700043A RID: 1082
		// (get) Token: 0x06001059 RID: 4185 RVA: 0x0004ABC6 File Offset: 0x00048DC6
		// (set) Token: 0x0600105A RID: 4186 RVA: 0x0004ABCE File Offset: 0x00048DCE
		public string Namespace
		{
			get
			{
				return this.ns;
			}
			set
			{
				this.ns = value;
				this.nsSpecified = true;
			}
		}

		/// <summary>Gets or sets the explicit order in which the elements are serialized or deserialized.</summary>
		/// <returns>The order of the code generation.</returns>
		// Token: 0x1700043B RID: 1083
		// (get) Token: 0x0600105B RID: 4187 RVA: 0x0004ABDE File Offset: 0x00048DDE
		// (set) Token: 0x0600105C RID: 4188 RVA: 0x0004ABE6 File Offset: 0x00048DE6
		public int Order
		{
			get
			{
				return this.order;
			}
			set
			{
				if (value < 0)
				{
					throw new ArgumentException(Res.GetString("Negative values are prohibited."), "Order");
				}
				this.order = value;
			}
		}

		// Token: 0x1700043C RID: 1084
		// (get) Token: 0x0600105D RID: 4189 RVA: 0x0004AC08 File Offset: 0x00048E08
		internal bool NamespaceSpecified
		{
			get
			{
				return this.nsSpecified;
			}
		}

		// Token: 0x040006D0 RID: 1744
		private string name;

		// Token: 0x040006D1 RID: 1745
		private string ns;

		// Token: 0x040006D2 RID: 1746
		private int order = -1;

		// Token: 0x040006D3 RID: 1747
		private bool nsSpecified;
	}
}
