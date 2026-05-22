using System;
using System.Collections;

namespace System.Xml.Schema
{
	// Token: 0x020001B8 RID: 440
	internal sealed class ConstraintStruct
	{
		// Token: 0x17000588 RID: 1416
		// (get) Token: 0x06001703 RID: 5891 RVA: 0x00083AE0 File Offset: 0x00081CE0
		internal int TableDim
		{
			get
			{
				return this.tableDim;
			}
		}

		// Token: 0x06001704 RID: 5892 RVA: 0x00083AE8 File Offset: 0x00081CE8
		internal ConstraintStruct(CompiledIdentityConstraint constraint)
		{
			this.constraint = constraint;
			this.tableDim = constraint.Fields.Length;
			this.axisFields = new ArrayList();
			this.axisSelector = new SelectorActiveAxis(constraint.Selector, this);
			if (this.constraint.Role != CompiledIdentityConstraint.ConstraintRole.Keyref)
			{
				this.qualifiedTable = new Hashtable();
			}
		}

		// Token: 0x040008DE RID: 2270
		internal CompiledIdentityConstraint constraint;

		// Token: 0x040008DF RID: 2271
		internal SelectorActiveAxis axisSelector;

		// Token: 0x040008E0 RID: 2272
		internal ArrayList axisFields;

		// Token: 0x040008E1 RID: 2273
		internal Hashtable qualifiedTable;

		// Token: 0x040008E2 RID: 2274
		internal Hashtable keyrefTable;

		// Token: 0x040008E3 RID: 2275
		private int tableDim;
	}
}
