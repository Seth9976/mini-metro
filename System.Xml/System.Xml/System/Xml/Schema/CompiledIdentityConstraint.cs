using System;

namespace System.Xml.Schema
{
	// Token: 0x020001B6 RID: 438
	internal class CompiledIdentityConstraint
	{
		// Token: 0x17000585 RID: 1413
		// (get) Token: 0x060016FD RID: 5885 RVA: 0x0008398D File Offset: 0x00081B8D
		public CompiledIdentityConstraint.ConstraintRole Role
		{
			get
			{
				return this.role;
			}
		}

		// Token: 0x17000586 RID: 1414
		// (get) Token: 0x060016FE RID: 5886 RVA: 0x00083995 File Offset: 0x00081B95
		public Asttree Selector
		{
			get
			{
				return this.selector;
			}
		}

		// Token: 0x17000587 RID: 1415
		// (get) Token: 0x060016FF RID: 5887 RVA: 0x0008399D File Offset: 0x00081B9D
		public Asttree[] Fields
		{
			get
			{
				return this.fields;
			}
		}

		// Token: 0x06001700 RID: 5888 RVA: 0x000839A5 File Offset: 0x00081BA5
		private CompiledIdentityConstraint()
		{
		}

		// Token: 0x06001701 RID: 5889 RVA: 0x000839C4 File Offset: 0x00081BC4
		public CompiledIdentityConstraint(XmlSchemaIdentityConstraint constraint, XmlNamespaceManager nsmgr)
		{
			this.name = constraint.QualifiedName;
			try
			{
				this.selector = new Asttree(constraint.Selector.XPath, false, nsmgr);
			}
			catch (XmlSchemaException ex)
			{
				ex.SetSource(constraint.Selector);
				throw ex;
			}
			XmlSchemaObjectCollection xmlSchemaObjectCollection = constraint.Fields;
			this.fields = new Asttree[xmlSchemaObjectCollection.Count];
			for (int i = 0; i < xmlSchemaObjectCollection.Count; i++)
			{
				try
				{
					this.fields[i] = new Asttree(((XmlSchemaXPath)xmlSchemaObjectCollection[i]).XPath, true, nsmgr);
				}
				catch (XmlSchemaException ex2)
				{
					ex2.SetSource(constraint.Fields[i]);
					throw ex2;
				}
			}
			if (constraint is XmlSchemaUnique)
			{
				this.role = CompiledIdentityConstraint.ConstraintRole.Unique;
				return;
			}
			if (constraint is XmlSchemaKey)
			{
				this.role = CompiledIdentityConstraint.ConstraintRole.Key;
				return;
			}
			this.role = CompiledIdentityConstraint.ConstraintRole.Keyref;
			this.refer = ((XmlSchemaKeyref)constraint).Refer;
		}

		// Token: 0x040008D4 RID: 2260
		internal XmlQualifiedName name = XmlQualifiedName.Empty;

		// Token: 0x040008D5 RID: 2261
		private CompiledIdentityConstraint.ConstraintRole role;

		// Token: 0x040008D6 RID: 2262
		private Asttree selector;

		// Token: 0x040008D7 RID: 2263
		private Asttree[] fields;

		// Token: 0x040008D8 RID: 2264
		internal XmlQualifiedName refer = XmlQualifiedName.Empty;

		// Token: 0x040008D9 RID: 2265
		public static readonly CompiledIdentityConstraint Empty = new CompiledIdentityConstraint();

		// Token: 0x020001B7 RID: 439
		public enum ConstraintRole
		{
			// Token: 0x040008DB RID: 2267
			Unique,
			// Token: 0x040008DC RID: 2268
			Key,
			// Token: 0x040008DD RID: 2269
			Keyref
		}
	}
}
