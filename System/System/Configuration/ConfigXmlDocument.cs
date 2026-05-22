using System;
using System.Configuration.Internal;
using System.IO;
using System.Security;
using System.Security.Permissions;
using System.Xml;

namespace System.Configuration
{
	/// <summary>Wraps the corresponding <see cref="T:System.Xml.XmlDocument" /> type and also carries the necessary information for reporting file-name and line numbers. </summary>
	/// <filterpriority>2</filterpriority>
	// Token: 0x0200012F RID: 303
	public sealed class ConfigXmlDocument : XmlDocument, IConfigXmlNode, IConfigErrorInfo
	{
		/// <summary>Creates a configuration element attribute.</summary>
		/// <returns>The <see cref="P:System.Xml.Serialization.XmlAttributes.XmlAttribute" /> attribute.</returns>
		/// <param name="prefix">The prefix definition.</param>
		/// <param name="localName">The name that is used locally.</param>
		/// <param name="namespaceUri">The URL that is assigned to the namespace.</param>
		/// <filterpriority>2</filterpriority>
		// Token: 0x060005DE RID: 1502 RVA: 0x0001E253 File Offset: 0x0001C453
		public override XmlAttribute CreateAttribute(string prefix, string localName, string namespaceUri)
		{
			return new ConfigXmlDocument.ConfigXmlAttribute(this, prefix, localName, namespaceUri);
		}

		/// <summary>Creates an XML CData section.</summary>
		/// <returns>The <see cref="T:System.Xml.XmlCDataSection" /> value.</returns>
		/// <param name="data">The data to use.</param>
		/// <filterpriority>2</filterpriority>
		// Token: 0x060005DF RID: 1503 RVA: 0x0001E25E File Offset: 0x0001C45E
		public override XmlCDataSection CreateCDataSection(string data)
		{
			return new ConfigXmlDocument.ConfigXmlCDataSection(this, data);
		}

		/// <summary>Create an XML comment.</summary>
		/// <returns>The <see cref="T:System.Xml.XmlComment" /> value.</returns>
		/// <param name="data">The comment data.</param>
		/// <filterpriority>2</filterpriority>
		// Token: 0x060005E0 RID: 1504 RVA: 0x0001E267 File Offset: 0x0001C467
		public override XmlComment CreateComment(string data)
		{
			return new ConfigXmlDocument.ConfigXmlComment(this, data);
		}

		/// <summary>Creates a configuration element.</summary>
		/// <returns>The <see cref="T:System.Xml.XmlElement" /> value.</returns>
		/// <param name="prefix">The prefix definition.</param>
		/// <param name="localName">The name used locally.</param>
		/// <param name="namespaceUri">The namespace for the URL.</param>
		/// <filterpriority>2</filterpriority>
		// Token: 0x060005E1 RID: 1505 RVA: 0x0001E270 File Offset: 0x0001C470
		public override XmlElement CreateElement(string prefix, string localName, string namespaceUri)
		{
			return new ConfigXmlDocument.ConfigXmlElement(this, prefix, localName, namespaceUri);
		}

		/// <summary>Creates white spaces.</summary>
		/// <returns>The <see cref="T:System.Xml.XmlSignificantWhitespace" /> value.</returns>
		/// <param name="data">The data to use.</param>
		/// <filterpriority>2</filterpriority>
		// Token: 0x060005E2 RID: 1506 RVA: 0x0001E27B File Offset: 0x0001C47B
		public override XmlSignificantWhitespace CreateSignificantWhitespace(string data)
		{
			return base.CreateSignificantWhitespace(data);
		}

		/// <summary>Create a text node.</summary>
		/// <returns>The <see cref="T:System.Xml.XmlText" /> value.</returns>
		/// <param name="text">The text to use.</param>
		/// <filterpriority>2</filterpriority>
		// Token: 0x060005E3 RID: 1507 RVA: 0x0001E284 File Offset: 0x0001C484
		public override XmlText CreateTextNode(string text)
		{
			return new ConfigXmlDocument.ConfigXmlText(this, text);
		}

		/// <summary>Creates white space.</summary>
		/// <returns>The <see cref="T:System.Xml.XmlWhitespace" /> value.</returns>
		/// <param name="data">The data to use.</param>
		/// <filterpriority>2</filterpriority>
		// Token: 0x060005E4 RID: 1508 RVA: 0x0001E28D File Offset: 0x0001C48D
		public override XmlWhitespace CreateWhitespace(string data)
		{
			return base.CreateWhitespace(data);
		}

		/// <summary>Loads the configuration file.</summary>
		/// <param name="filename">The name of the file.</param>
		/// <filterpriority>2</filterpriority>
		// Token: 0x060005E5 RID: 1509 RVA: 0x0001E298 File Offset: 0x0001C498
		public override void Load(string filename)
		{
			XmlTextReader xmlTextReader = new XmlTextReader(filename);
			try
			{
				xmlTextReader.MoveToContent();
				this.LoadSingleElement(filename, xmlTextReader);
			}
			finally
			{
				xmlTextReader.Close();
			}
		}

		/// <summary>Loads a single configuration element.</summary>
		/// <param name="filename">The name of the file.</param>
		/// <param name="sourceReader">The source for the reader.</param>
		/// <filterpriority>2</filterpriority>
		// Token: 0x060005E6 RID: 1510 RVA: 0x0001E2D4 File Offset: 0x0001C4D4
		public void LoadSingleElement(string filename, XmlTextReader sourceReader)
		{
			this.fileName = filename;
			this.lineNumber = sourceReader.LineNumber;
			string text = sourceReader.ReadOuterXml();
			this.reader = new XmlTextReader(new StringReader(text), sourceReader.NameTable);
			this.Load(this.reader);
			this.reader.Close();
		}

		/// <summary>Gets the configuration file name.</summary>
		/// <returns>The configuration file name.</returns>
		/// <filterpriority>2</filterpriority>
		// Token: 0x17000105 RID: 261
		// (get) Token: 0x060005E7 RID: 1511 RVA: 0x0001E329 File Offset: 0x0001C529
		public string Filename
		{
			get
			{
				if (this.fileName != null && this.fileName.Length > 0 && SecurityManager.SecurityEnabled)
				{
					new FileIOPermission(FileIOPermissionAccess.PathDiscovery, this.fileName).Demand();
				}
				return this.fileName;
			}
		}

		/// <summary>Gets the current node line number.</summary>
		/// <returns>The line number for the current node.</returns>
		/// <filterpriority>2</filterpriority>
		// Token: 0x17000106 RID: 262
		// (get) Token: 0x060005E8 RID: 1512 RVA: 0x0001E35F File Offset: 0x0001C55F
		public int LineNumber
		{
			get
			{
				return this.lineNumber;
			}
		}

		/// <summary>Gets the configuration file name.</summary>
		/// <returns>The file name.</returns>
		// Token: 0x17000107 RID: 263
		// (get) Token: 0x060005E9 RID: 1513 RVA: 0x0001E367 File Offset: 0x0001C567
		string IConfigErrorInfo.Filename
		{
			get
			{
				return this.Filename;
			}
		}

		/// <summary>Gets the configuration line number.</summary>
		/// <returns>The line number.</returns>
		// Token: 0x17000108 RID: 264
		// (get) Token: 0x060005EA RID: 1514 RVA: 0x0001E36F File Offset: 0x0001C56F
		int IConfigErrorInfo.LineNumber
		{
			get
			{
				return this.LineNumber;
			}
		}

		// Token: 0x17000109 RID: 265
		// (get) Token: 0x060005EB RID: 1515 RVA: 0x0001E367 File Offset: 0x0001C567
		string IConfigXmlNode.Filename
		{
			get
			{
				return this.Filename;
			}
		}

		// Token: 0x1700010A RID: 266
		// (get) Token: 0x060005EC RID: 1516 RVA: 0x0001E36F File Offset: 0x0001C56F
		int IConfigXmlNode.LineNumber
		{
			get
			{
				return this.LineNumber;
			}
		}

		// Token: 0x04000540 RID: 1344
		private XmlTextReader reader;

		// Token: 0x04000541 RID: 1345
		private string fileName;

		// Token: 0x04000542 RID: 1346
		private int lineNumber;

		// Token: 0x02000130 RID: 304
		private class ConfigXmlAttribute : XmlAttribute, IConfigXmlNode, IConfigErrorInfo
		{
			// Token: 0x060005EE RID: 1518 RVA: 0x0001E37F File Offset: 0x0001C57F
			public ConfigXmlAttribute(ConfigXmlDocument document, string prefix, string localName, string namespaceUri)
				: base(prefix, localName, namespaceUri, document)
			{
				this.fileName = document.fileName;
				this.lineNumber = document.LineNumber;
			}

			// Token: 0x1700010B RID: 267
			// (get) Token: 0x060005EF RID: 1519 RVA: 0x0001E3A4 File Offset: 0x0001C5A4
			public string Filename
			{
				get
				{
					if (this.fileName != null && this.fileName.Length > 0 && SecurityManager.SecurityEnabled)
					{
						new FileIOPermission(FileIOPermissionAccess.PathDiscovery, this.fileName).Demand();
					}
					return this.fileName;
				}
			}

			// Token: 0x1700010C RID: 268
			// (get) Token: 0x060005F0 RID: 1520 RVA: 0x0001E3DA File Offset: 0x0001C5DA
			public int LineNumber
			{
				get
				{
					return this.lineNumber;
				}
			}

			// Token: 0x04000543 RID: 1347
			private string fileName;

			// Token: 0x04000544 RID: 1348
			private int lineNumber;
		}

		// Token: 0x02000131 RID: 305
		private class ConfigXmlCDataSection : XmlCDataSection, IConfigXmlNode, IConfigErrorInfo
		{
			// Token: 0x060005F1 RID: 1521 RVA: 0x0001E3E2 File Offset: 0x0001C5E2
			public ConfigXmlCDataSection(ConfigXmlDocument document, string data)
				: base(data, document)
			{
				this.fileName = document.fileName;
				this.lineNumber = document.LineNumber;
			}

			// Token: 0x1700010D RID: 269
			// (get) Token: 0x060005F2 RID: 1522 RVA: 0x0001E404 File Offset: 0x0001C604
			public string Filename
			{
				get
				{
					if (this.fileName != null && this.fileName.Length > 0 && SecurityManager.SecurityEnabled)
					{
						new FileIOPermission(FileIOPermissionAccess.PathDiscovery, this.fileName).Demand();
					}
					return this.fileName;
				}
			}

			// Token: 0x1700010E RID: 270
			// (get) Token: 0x060005F3 RID: 1523 RVA: 0x0001E43A File Offset: 0x0001C63A
			public int LineNumber
			{
				get
				{
					return this.lineNumber;
				}
			}

			// Token: 0x04000545 RID: 1349
			private string fileName;

			// Token: 0x04000546 RID: 1350
			private int lineNumber;
		}

		// Token: 0x02000132 RID: 306
		private class ConfigXmlComment : XmlComment, IConfigXmlNode
		{
			// Token: 0x060005F4 RID: 1524 RVA: 0x0001E442 File Offset: 0x0001C642
			public ConfigXmlComment(ConfigXmlDocument document, string comment)
				: base(comment, document)
			{
				this.fileName = document.fileName;
				this.lineNumber = document.LineNumber;
			}

			// Token: 0x1700010F RID: 271
			// (get) Token: 0x060005F5 RID: 1525 RVA: 0x0001E464 File Offset: 0x0001C664
			public string Filename
			{
				get
				{
					if (this.fileName != null && this.fileName.Length > 0 && SecurityManager.SecurityEnabled)
					{
						new FileIOPermission(FileIOPermissionAccess.PathDiscovery, this.fileName).Demand();
					}
					return this.fileName;
				}
			}

			// Token: 0x17000110 RID: 272
			// (get) Token: 0x060005F6 RID: 1526 RVA: 0x0001E49A File Offset: 0x0001C69A
			public int LineNumber
			{
				get
				{
					return this.lineNumber;
				}
			}

			// Token: 0x04000547 RID: 1351
			private string fileName;

			// Token: 0x04000548 RID: 1352
			private int lineNumber;
		}

		// Token: 0x02000133 RID: 307
		private class ConfigXmlElement : XmlElement, IConfigXmlNode, IConfigErrorInfo
		{
			// Token: 0x060005F7 RID: 1527 RVA: 0x0001E4A2 File Offset: 0x0001C6A2
			public ConfigXmlElement(ConfigXmlDocument document, string prefix, string localName, string namespaceUri)
				: base(prefix, localName, namespaceUri, document)
			{
				this.fileName = document.fileName;
				this.lineNumber = document.LineNumber;
			}

			// Token: 0x17000111 RID: 273
			// (get) Token: 0x060005F8 RID: 1528 RVA: 0x0001E4C7 File Offset: 0x0001C6C7
			public string Filename
			{
				get
				{
					if (this.fileName != null && this.fileName.Length > 0 && SecurityManager.SecurityEnabled)
					{
						new FileIOPermission(FileIOPermissionAccess.PathDiscovery, this.fileName).Demand();
					}
					return this.fileName;
				}
			}

			// Token: 0x17000112 RID: 274
			// (get) Token: 0x060005F9 RID: 1529 RVA: 0x0001E4FD File Offset: 0x0001C6FD
			public int LineNumber
			{
				get
				{
					return this.lineNumber;
				}
			}

			// Token: 0x04000549 RID: 1353
			private string fileName;

			// Token: 0x0400054A RID: 1354
			private int lineNumber;
		}

		// Token: 0x02000134 RID: 308
		private class ConfigXmlText : XmlText, IConfigXmlNode, IConfigErrorInfo
		{
			// Token: 0x060005FA RID: 1530 RVA: 0x0001E505 File Offset: 0x0001C705
			public ConfigXmlText(ConfigXmlDocument document, string data)
				: base(data, document)
			{
				this.fileName = document.fileName;
				this.lineNumber = document.LineNumber;
			}

			// Token: 0x17000113 RID: 275
			// (get) Token: 0x060005FB RID: 1531 RVA: 0x0001E527 File Offset: 0x0001C727
			public string Filename
			{
				get
				{
					if (this.fileName != null && this.fileName.Length > 0 && SecurityManager.SecurityEnabled)
					{
						new FileIOPermission(FileIOPermissionAccess.PathDiscovery, this.fileName).Demand();
					}
					return this.fileName;
				}
			}

			// Token: 0x17000114 RID: 276
			// (get) Token: 0x060005FC RID: 1532 RVA: 0x0001E55D File Offset: 0x0001C75D
			public int LineNumber
			{
				get
				{
					return this.lineNumber;
				}
			}

			// Token: 0x0400054B RID: 1355
			private string fileName;

			// Token: 0x0400054C RID: 1356
			private int lineNumber;
		}
	}
}
