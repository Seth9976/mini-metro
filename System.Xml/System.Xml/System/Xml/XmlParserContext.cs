using System;
using System.Text;

namespace System.Xml
{
	/// <summary>Provides all the context information required by the <see cref="T:System.Xml.XmlReader" /> to parse an XML fragment.</summary>
	// Token: 0x02000044 RID: 68
	public class XmlParserContext
	{
		/// <summary>Initializes a new instance of the XmlParserContext class with the specified <see cref="T:System.Xml.XmlNameTable" />, <see cref="T:System.Xml.XmlNamespaceManager" />, base URI, xml:lang, xml:space, and document type values.</summary>
		/// <param name="nt">The <see cref="T:System.Xml.XmlNameTable" /> to use to atomize strings. If this is null, the name table used to construct the <paramref name="nsMgr" /> is used instead. For more information about atomized strings, see <see cref="T:System.Xml.XmlNameTable" />. </param>
		/// <param name="nsMgr">The <see cref="T:System.Xml.XmlNamespaceManager" /> to use for looking up namespace information, or null. </param>
		/// <param name="docTypeName">The name of the document type declaration. </param>
		/// <param name="pubId">The public identifier. </param>
		/// <param name="sysId">The system identifier. </param>
		/// <param name="internalSubset">The internal DTD subset. The DTD subset is used for entity resolution, not for document validation.</param>
		/// <param name="baseURI">The base URI for the XML fragment (the location from which the fragment was loaded). </param>
		/// <param name="xmlLang">The xml:lang scope. </param>
		/// <param name="xmlSpace">An <see cref="T:System.Xml.XmlSpace" /> value indicating the xml:space scope. </param>
		/// <exception cref="T:System.Xml.XmlException">
		///   <paramref name="nt" /> is not the same XmlNameTable used to construct <paramref name="nsMgr" />. </exception>
		// Token: 0x06000296 RID: 662 RVA: 0x00009EA4 File Offset: 0x000080A4
		public XmlParserContext(XmlNameTable nt, XmlNamespaceManager nsMgr, string docTypeName, string pubId, string sysId, string internalSubset, string baseURI, string xmlLang, XmlSpace xmlSpace)
			: this(nt, nsMgr, docTypeName, pubId, sysId, internalSubset, baseURI, xmlLang, xmlSpace, null)
		{
		}

		/// <summary>Initializes a new instance of the XmlParserContext class with the specified <see cref="T:System.Xml.XmlNameTable" />, <see cref="T:System.Xml.XmlNamespaceManager" />, base URI, xml:lang, xml:space, encoding, and document type values.</summary>
		/// <param name="nt">The <see cref="T:System.Xml.XmlNameTable" /> to use to atomize strings. If this is null, the name table used to construct the <paramref name="nsMgr" /> is used instead. For more information about atomized strings, see <see cref="T:System.Xml.XmlNameTable" />. </param>
		/// <param name="nsMgr">The <see cref="T:System.Xml.XmlNamespaceManager" /> to use for looking up namespace information, or null. </param>
		/// <param name="docTypeName">The name of the document type declaration. </param>
		/// <param name="pubId">The public identifier. </param>
		/// <param name="sysId">The system identifier. </param>
		/// <param name="internalSubset">The internal DTD subset. The DTD is used for entity resolution, not for document validation.</param>
		/// <param name="baseURI">The base URI for the XML fragment (the location from which the fragment was loaded). </param>
		/// <param name="xmlLang">The xml:lang scope. </param>
		/// <param name="xmlSpace">An <see cref="T:System.Xml.XmlSpace" /> value indicating the xml:space scope. </param>
		/// <param name="enc">An <see cref="T:System.Text.Encoding" /> object indicating the encoding setting. </param>
		/// <exception cref="T:System.Xml.XmlException">
		///   <paramref name="nt" /> is not the same XmlNameTable used to construct <paramref name="nsMgr" />. </exception>
		// Token: 0x06000297 RID: 663 RVA: 0x00009EC8 File Offset: 0x000080C8
		public XmlParserContext(XmlNameTable nt, XmlNamespaceManager nsMgr, string docTypeName, string pubId, string sysId, string internalSubset, string baseURI, string xmlLang, XmlSpace xmlSpace, Encoding enc)
		{
			if (nsMgr != null)
			{
				if (nt == null)
				{
					this._nt = nsMgr.NameTable;
				}
				else
				{
					if (nt != nsMgr.NameTable)
					{
						throw new XmlException("Not the same name table.", string.Empty);
					}
					this._nt = nt;
				}
			}
			else
			{
				this._nt = nt;
			}
			this._nsMgr = nsMgr;
			this._docTypeName = ((docTypeName == null) ? string.Empty : docTypeName);
			this._pubId = ((pubId == null) ? string.Empty : pubId);
			this._sysId = ((sysId == null) ? string.Empty : sysId);
			this._internalSubset = ((internalSubset == null) ? string.Empty : internalSubset);
			this._baseURI = ((baseURI == null) ? string.Empty : baseURI);
			this._xmlLang = ((xmlLang == null) ? string.Empty : xmlLang);
			this._xmlSpace = xmlSpace;
			this._encoding = enc;
		}

		/// <summary>Gets the <see cref="T:System.Xml.XmlNameTable" /> used to atomize strings. For more information on atomized strings, see <see cref="T:System.Xml.XmlNameTable" />.</summary>
		/// <returns>The XmlNameTable.</returns>
		// Token: 0x17000078 RID: 120
		// (get) Token: 0x06000298 RID: 664 RVA: 0x00009FE1 File Offset: 0x000081E1
		public XmlNameTable NameTable
		{
			get
			{
				return this._nt;
			}
		}

		/// <summary>Gets or sets the <see cref="T:System.Xml.XmlNamespaceManager" />.</summary>
		/// <returns>The XmlNamespaceManager.</returns>
		// Token: 0x17000079 RID: 121
		// (get) Token: 0x06000299 RID: 665 RVA: 0x00009FE9 File Offset: 0x000081E9
		public XmlNamespaceManager NamespaceManager
		{
			get
			{
				return this._nsMgr;
			}
		}

		/// <summary>Gets or sets the name of the document type declaration.</summary>
		/// <returns>The name of the document type declaration.</returns>
		// Token: 0x1700007A RID: 122
		// (get) Token: 0x0600029A RID: 666 RVA: 0x00009FF1 File Offset: 0x000081F1
		public string DocTypeName
		{
			get
			{
				return this._docTypeName;
			}
		}

		/// <summary>Gets or sets the public identifier.</summary>
		/// <returns>The public identifier.</returns>
		// Token: 0x1700007B RID: 123
		// (get) Token: 0x0600029B RID: 667 RVA: 0x00009FF9 File Offset: 0x000081F9
		public string PublicId
		{
			get
			{
				return this._pubId;
			}
		}

		/// <summary>Gets or sets the system identifier.</summary>
		/// <returns>The system identifier.</returns>
		// Token: 0x1700007C RID: 124
		// (get) Token: 0x0600029C RID: 668 RVA: 0x0000A001 File Offset: 0x00008201
		public string SystemId
		{
			get
			{
				return this._sysId;
			}
		}

		/// <summary>Gets or sets the base URI.</summary>
		/// <returns>The base URI to use to resolve the DTD file.</returns>
		// Token: 0x1700007D RID: 125
		// (get) Token: 0x0600029D RID: 669 RVA: 0x0000A009 File Offset: 0x00008209
		public string BaseURI
		{
			get
			{
				return this._baseURI;
			}
		}

		/// <summary>Gets or sets the internal DTD subset.</summary>
		/// <returns>The internal DTD subset. For example, this property returns everything between the square brackets &lt;!DOCTYPE doc [...]&gt;.</returns>
		// Token: 0x1700007E RID: 126
		// (get) Token: 0x0600029E RID: 670 RVA: 0x0000A011 File Offset: 0x00008211
		public string InternalSubset
		{
			get
			{
				return this._internalSubset;
			}
		}

		/// <summary>Gets or sets the current xml:lang scope.</summary>
		/// <returns>The current xml:lang scope. If there is no xml:lang in scope, String.Empty is returned.</returns>
		// Token: 0x1700007F RID: 127
		// (get) Token: 0x0600029F RID: 671 RVA: 0x0000A019 File Offset: 0x00008219
		public string XmlLang
		{
			get
			{
				return this._xmlLang;
			}
		}

		/// <summary>Gets or sets the current xml:space scope.</summary>
		/// <returns>An <see cref="T:System.Xml.XmlSpace" /> value indicating the xml:space scope.</returns>
		// Token: 0x17000080 RID: 128
		// (get) Token: 0x060002A0 RID: 672 RVA: 0x0000A021 File Offset: 0x00008221
		public XmlSpace XmlSpace
		{
			get
			{
				return this._xmlSpace;
			}
		}

		/// <summary>Gets or sets the encoding type.</summary>
		/// <returns>An <see cref="T:System.Text.Encoding" /> object indicating the encoding type.</returns>
		// Token: 0x17000081 RID: 129
		// (get) Token: 0x060002A1 RID: 673 RVA: 0x0000A029 File Offset: 0x00008229
		public Encoding Encoding
		{
			get
			{
				return this._encoding;
			}
		}

		// Token: 0x17000082 RID: 130
		// (get) Token: 0x060002A2 RID: 674 RVA: 0x0000A031 File Offset: 0x00008231
		internal bool HasDtdInfo
		{
			get
			{
				return this._internalSubset != string.Empty || this._pubId != string.Empty || this._sysId != string.Empty;
			}
		}

		// Token: 0x04000101 RID: 257
		private XmlNameTable _nt;

		// Token: 0x04000102 RID: 258
		private XmlNamespaceManager _nsMgr;

		// Token: 0x04000103 RID: 259
		private string _docTypeName = string.Empty;

		// Token: 0x04000104 RID: 260
		private string _pubId = string.Empty;

		// Token: 0x04000105 RID: 261
		private string _sysId = string.Empty;

		// Token: 0x04000106 RID: 262
		private string _internalSubset = string.Empty;

		// Token: 0x04000107 RID: 263
		private string _xmlLang = string.Empty;

		// Token: 0x04000108 RID: 264
		private XmlSpace _xmlSpace;

		// Token: 0x04000109 RID: 265
		private string _baseURI = string.Empty;

		// Token: 0x0400010A RID: 266
		private Encoding _encoding;
	}
}
