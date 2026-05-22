using System;
using System.Collections.Generic;

namespace System.Xml.Schema
{
	// Token: 0x02000246 RID: 582
	internal sealed class ValidationState
	{
		// Token: 0x04000BD1 RID: 3025
		public bool IsNill;

		// Token: 0x04000BD2 RID: 3026
		public bool IsDefault;

		// Token: 0x04000BD3 RID: 3027
		public bool NeedValidateChildren;

		// Token: 0x04000BD4 RID: 3028
		public bool CheckRequiredAttribute;

		// Token: 0x04000BD5 RID: 3029
		public bool ValidationSkipped;

		// Token: 0x04000BD6 RID: 3030
		public XmlSchemaContentProcessing ProcessContents;

		// Token: 0x04000BD7 RID: 3031
		public XmlSchemaValidity Validity;

		// Token: 0x04000BD8 RID: 3032
		public SchemaElementDecl ElementDecl;

		// Token: 0x04000BD9 RID: 3033
		public SchemaElementDecl ElementDeclBeforeXsi;

		// Token: 0x04000BDA RID: 3034
		public string LocalName;

		// Token: 0x04000BDB RID: 3035
		public string Namespace;

		// Token: 0x04000BDC RID: 3036
		public ConstraintStruct[] Constr;

		// Token: 0x04000BDD RID: 3037
		public StateUnion CurrentState;

		// Token: 0x04000BDE RID: 3038
		public bool HasMatched;

		// Token: 0x04000BDF RID: 3039
		public BitSet[] CurPos = new BitSet[2];

		// Token: 0x04000BE0 RID: 3040
		public BitSet AllElementsSet;

		// Token: 0x04000BE1 RID: 3041
		public List<RangePositionInfo> RunningPositions;

		// Token: 0x04000BE2 RID: 3042
		public bool TooComplex;
	}
}
