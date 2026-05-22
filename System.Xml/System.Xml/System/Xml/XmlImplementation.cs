using System;

namespace System.Xml
{
	/// <summary>Defines the context for a set of <see cref="T:System.Xml.XmlDocument" /> objects.</summary>
	// Token: 0x02000097 RID: 151
	public class XmlImplementation
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Xml.XmlImplementation" /> class.</summary>
		// Token: 0x06000910 RID: 2320 RVA: 0x000286C3 File Offset: 0x000268C3
		public XmlImplementation()
			: this(new NameTable())
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Xml.XmlImplementation" /> class with the <see cref="T:System.Xml.XmlNameTable" /> specified.</summary>
		/// <param name="nt">An <see cref="T:System.Xml.XmlNameTable" /> object.</param>
		// Token: 0x06000911 RID: 2321 RVA: 0x000286D0 File Offset: 0x000268D0
		public XmlImplementation(XmlNameTable nt)
		{
			this.nameTable = nt;
		}

		/// <summary>Creates a new <see cref="T:System.Xml.XmlDocument" />.</summary>
		/// <returns>The new XmlDocument object.</returns>
		// Token: 0x06000912 RID: 2322 RVA: 0x000286DF File Offset: 0x000268DF
		public virtual XmlDocument CreateDocument()
		{
			return new XmlDocument(this);
		}

		// Token: 0x17000273 RID: 627
		// (get) Token: 0x06000913 RID: 2323 RVA: 0x000286E7 File Offset: 0x000268E7
		internal XmlNameTable NameTable
		{
			get
			{
				return this.nameTable;
			}
		}

		// Token: 0x040003F3 RID: 1011
		private XmlNameTable nameTable;
	}
}
