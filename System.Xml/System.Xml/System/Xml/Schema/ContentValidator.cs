using System;
using System.Collections;

namespace System.Xml.Schema
{
	// Token: 0x020001CE RID: 462
	internal class ContentValidator
	{
		// Token: 0x0600176D RID: 5997 RVA: 0x00084DC4 File Offset: 0x00082FC4
		public ContentValidator(XmlSchemaContentType contentType)
		{
			this.contentType = contentType;
			this.isEmptiable = true;
		}

		// Token: 0x0600176E RID: 5998 RVA: 0x00084DDA File Offset: 0x00082FDA
		protected ContentValidator(XmlSchemaContentType contentType, bool isOpen, bool isEmptiable)
		{
			this.contentType = contentType;
			this.isOpen = isOpen;
			this.isEmptiable = isEmptiable;
		}

		// Token: 0x170005AD RID: 1453
		// (get) Token: 0x0600176F RID: 5999 RVA: 0x00084DF7 File Offset: 0x00082FF7
		public XmlSchemaContentType ContentType
		{
			get
			{
				return this.contentType;
			}
		}

		// Token: 0x170005AE RID: 1454
		// (get) Token: 0x06001770 RID: 6000 RVA: 0x00084DFF File Offset: 0x00082FFF
		public bool PreserveWhitespace
		{
			get
			{
				return this.contentType == XmlSchemaContentType.TextOnly || this.contentType == XmlSchemaContentType.Mixed;
			}
		}

		// Token: 0x170005AF RID: 1455
		// (get) Token: 0x06001771 RID: 6001 RVA: 0x00084E14 File Offset: 0x00083014
		public virtual bool IsEmptiable
		{
			get
			{
				return this.isEmptiable;
			}
		}

		// Token: 0x170005B0 RID: 1456
		// (get) Token: 0x06001772 RID: 6002 RVA: 0x00084E1C File Offset: 0x0008301C
		// (set) Token: 0x06001773 RID: 6003 RVA: 0x00084E37 File Offset: 0x00083037
		public bool IsOpen
		{
			get
			{
				return this.contentType != XmlSchemaContentType.TextOnly && this.contentType != XmlSchemaContentType.Empty && this.isOpen;
			}
			set
			{
				this.isOpen = value;
			}
		}

		// Token: 0x06001774 RID: 6004 RVA: 0x00003060 File Offset: 0x00001260
		public virtual void InitValidation(ValidationState context)
		{
		}

		// Token: 0x06001775 RID: 6005 RVA: 0x00084E40 File Offset: 0x00083040
		public virtual object ValidateElement(XmlQualifiedName name, ValidationState context, out int errorCode)
		{
			if (this.contentType == XmlSchemaContentType.TextOnly || this.contentType == XmlSchemaContentType.Empty)
			{
				context.NeedValidateChildren = false;
			}
			errorCode = -1;
			return null;
		}

		// Token: 0x06001776 RID: 6006 RVA: 0x000075BF File Offset: 0x000057BF
		public virtual bool CompleteValidation(ValidationState context)
		{
			return true;
		}

		// Token: 0x06001777 RID: 6007 RVA: 0x0000A0F7 File Offset: 0x000082F7
		public virtual ArrayList ExpectedElements(ValidationState context, bool isRequiredOnly)
		{
			return null;
		}

		// Token: 0x06001778 RID: 6008 RVA: 0x0000A0F7 File Offset: 0x000082F7
		public virtual ArrayList ExpectedParticles(ValidationState context, bool isRequiredOnly, XmlSchemaSet schemaSet)
		{
			return null;
		}

		// Token: 0x06001779 RID: 6009 RVA: 0x00084E5E File Offset: 0x0008305E
		public static void AddParticleToExpected(XmlSchemaParticle p, XmlSchemaSet schemaSet, ArrayList particles)
		{
			ContentValidator.AddParticleToExpected(p, schemaSet, particles, false);
		}

		// Token: 0x0600177A RID: 6010 RVA: 0x00084E6C File Offset: 0x0008306C
		public static void AddParticleToExpected(XmlSchemaParticle p, XmlSchemaSet schemaSet, ArrayList particles, bool global)
		{
			if (!particles.Contains(p))
			{
				particles.Add(p);
			}
			XmlSchemaElement xmlSchemaElement = p as XmlSchemaElement;
			if (xmlSchemaElement != null && (global || !xmlSchemaElement.RefName.IsEmpty))
			{
				XmlSchemaSubstitutionGroup xmlSchemaSubstitutionGroup = (XmlSchemaSubstitutionGroup)schemaSet.SubstitutionGroups[xmlSchemaElement.QualifiedName];
				if (xmlSchemaSubstitutionGroup != null)
				{
					for (int i = 0; i < xmlSchemaSubstitutionGroup.Members.Count; i++)
					{
						XmlSchemaElement xmlSchemaElement2 = (XmlSchemaElement)xmlSchemaSubstitutionGroup.Members[i];
						if (!xmlSchemaElement.QualifiedName.Equals(xmlSchemaElement2.QualifiedName) && !particles.Contains(xmlSchemaElement2))
						{
							particles.Add(xmlSchemaElement2);
						}
					}
				}
			}
		}

		// Token: 0x04000912 RID: 2322
		private XmlSchemaContentType contentType;

		// Token: 0x04000913 RID: 2323
		private bool isOpen;

		// Token: 0x04000914 RID: 2324
		private bool isEmptiable;

		// Token: 0x04000915 RID: 2325
		public static readonly ContentValidator Empty = new ContentValidator(XmlSchemaContentType.Empty);

		// Token: 0x04000916 RID: 2326
		public static readonly ContentValidator TextOnly = new ContentValidator(XmlSchemaContentType.TextOnly, false, false);

		// Token: 0x04000917 RID: 2327
		public static readonly ContentValidator Mixed = new ContentValidator(XmlSchemaContentType.Mixed);

		// Token: 0x04000918 RID: 2328
		public static readonly ContentValidator Any = new ContentValidator(XmlSchemaContentType.Mixed, true, true);
	}
}
