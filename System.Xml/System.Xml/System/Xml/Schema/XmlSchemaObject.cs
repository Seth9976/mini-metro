using System;
using System.Xml.Serialization;

namespace System.Xml.Schema
{
	/// <summary>Represents the root class for the Xml schema object model hierarchy and serves as a base class for classes such as the <see cref="T:System.Xml.Schema.XmlSchema" /> class.</summary>
	// Token: 0x0200028F RID: 655
	public abstract class XmlSchemaObject
	{
		/// <summary>Gets or sets the line number in the file to which the schema element refers.</summary>
		/// <returns>The line number.</returns>
		// Token: 0x170007CB RID: 1995
		// (get) Token: 0x06001E0F RID: 7695 RVA: 0x000A6C3D File Offset: 0x000A4E3D
		// (set) Token: 0x06001E10 RID: 7696 RVA: 0x000A6C45 File Offset: 0x000A4E45
		[XmlIgnore]
		public int LineNumber
		{
			get
			{
				return this.lineNum;
			}
			set
			{
				this.lineNum = value;
			}
		}

		/// <summary>Gets or sets the line position in the file to which the schema element refers.</summary>
		/// <returns>The line position.</returns>
		// Token: 0x170007CC RID: 1996
		// (get) Token: 0x06001E11 RID: 7697 RVA: 0x000A6C4E File Offset: 0x000A4E4E
		// (set) Token: 0x06001E12 RID: 7698 RVA: 0x000A6C56 File Offset: 0x000A4E56
		[XmlIgnore]
		public int LinePosition
		{
			get
			{
				return this.linePos;
			}
			set
			{
				this.linePos = value;
			}
		}

		/// <summary>Gets or sets the source location for the file that loaded the schema.</summary>
		/// <returns>The source location (URI) for the file.</returns>
		// Token: 0x170007CD RID: 1997
		// (get) Token: 0x06001E13 RID: 7699 RVA: 0x000A6C5F File Offset: 0x000A4E5F
		// (set) Token: 0x06001E14 RID: 7700 RVA: 0x000A6C67 File Offset: 0x000A4E67
		[XmlIgnore]
		public string SourceUri
		{
			get
			{
				return this.sourceUri;
			}
			set
			{
				this.sourceUri = value;
			}
		}

		/// <summary>Gets or sets the parent of this <see cref="T:System.Xml.Schema.XmlSchemaObject" />.</summary>
		/// <returns>The parent <see cref="T:System.Xml.Schema.XmlSchemaObject" /> of this <see cref="T:System.Xml.Schema.XmlSchemaObject" />.</returns>
		// Token: 0x170007CE RID: 1998
		// (get) Token: 0x06001E15 RID: 7701 RVA: 0x000A6C70 File Offset: 0x000A4E70
		// (set) Token: 0x06001E16 RID: 7702 RVA: 0x000A6C78 File Offset: 0x000A4E78
		[XmlIgnore]
		public XmlSchemaObject Parent
		{
			get
			{
				return this.parent;
			}
			set
			{
				this.parent = value;
			}
		}

		/// <summary>Gets or sets the <see cref="T:System.Xml.Serialization.XmlSerializerNamespaces" /> to use with this schema object.</summary>
		/// <returns>The <see cref="T:System.Xml.Serialization.XmlSerializerNamespaces" /> property for the schema object.</returns>
		// Token: 0x170007CF RID: 1999
		// (get) Token: 0x06001E17 RID: 7703 RVA: 0x000A6C81 File Offset: 0x000A4E81
		// (set) Token: 0x06001E18 RID: 7704 RVA: 0x000A6C9C File Offset: 0x000A4E9C
		[XmlNamespaceDeclarations]
		public XmlSerializerNamespaces Namespaces
		{
			get
			{
				if (this.namespaces == null)
				{
					this.namespaces = new XmlSerializerNamespaces();
				}
				return this.namespaces;
			}
			set
			{
				this.namespaces = value;
			}
		}

		// Token: 0x06001E19 RID: 7705 RVA: 0x00003060 File Offset: 0x00001260
		internal virtual void OnAdd(XmlSchemaObjectCollection container, object item)
		{
		}

		// Token: 0x06001E1A RID: 7706 RVA: 0x00003060 File Offset: 0x00001260
		internal virtual void OnRemove(XmlSchemaObjectCollection container, object item)
		{
		}

		// Token: 0x06001E1B RID: 7707 RVA: 0x00003060 File Offset: 0x00001260
		internal virtual void OnClear(XmlSchemaObjectCollection container)
		{
		}

		// Token: 0x170007D0 RID: 2000
		// (get) Token: 0x06001E1C RID: 7708 RVA: 0x0000A0F7 File Offset: 0x000082F7
		// (set) Token: 0x06001E1D RID: 7709 RVA: 0x00003060 File Offset: 0x00001260
		[XmlIgnore]
		internal virtual string IdAttribute
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		// Token: 0x06001E1E RID: 7710 RVA: 0x00003060 File Offset: 0x00001260
		internal virtual void SetUnhandledAttributes(XmlAttribute[] moreAttributes)
		{
		}

		// Token: 0x06001E1F RID: 7711 RVA: 0x00003060 File Offset: 0x00001260
		internal virtual void AddAnnotation(XmlSchemaAnnotation annotation)
		{
		}

		// Token: 0x170007D1 RID: 2001
		// (get) Token: 0x06001E20 RID: 7712 RVA: 0x0000A0F7 File Offset: 0x000082F7
		// (set) Token: 0x06001E21 RID: 7713 RVA: 0x00003060 File Offset: 0x00001260
		[XmlIgnore]
		internal virtual string NameAttribute
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		// Token: 0x170007D2 RID: 2002
		// (get) Token: 0x06001E22 RID: 7714 RVA: 0x000A6CA5 File Offset: 0x000A4EA5
		// (set) Token: 0x06001E23 RID: 7715 RVA: 0x000A6CAD File Offset: 0x000A4EAD
		[XmlIgnore]
		internal bool IsProcessing
		{
			get
			{
				return this.isProcessing;
			}
			set
			{
				this.isProcessing = value;
			}
		}

		// Token: 0x06001E24 RID: 7716 RVA: 0x000A6CB6 File Offset: 0x000A4EB6
		internal virtual XmlSchemaObject Clone()
		{
			return (XmlSchemaObject)base.MemberwiseClone();
		}

		// Token: 0x04000D27 RID: 3367
		private int lineNum;

		// Token: 0x04000D28 RID: 3368
		private int linePos;

		// Token: 0x04000D29 RID: 3369
		private string sourceUri;

		// Token: 0x04000D2A RID: 3370
		private XmlSerializerNamespaces namespaces;

		// Token: 0x04000D2B RID: 3371
		private XmlSchemaObject parent;

		// Token: 0x04000D2C RID: 3372
		private bool isProcessing;
	}
}
