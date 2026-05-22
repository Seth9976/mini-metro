using System;

namespace UnityEngine.UIElements
{
	// Token: 0x0200031B RID: 795
	internal struct RuleMatcher
	{
		// Token: 0x060016D2 RID: 5842 RVA: 0x00061A0C File Offset: 0x0005FC0C
		public override string ToString()
		{
			return this.complexSelector.ToString();
		}

		// Token: 0x04000B38 RID: 2872
		public StyleSheet sheet;

		// Token: 0x04000B39 RID: 2873
		public StyleComplexSelector complexSelector;
	}
}
