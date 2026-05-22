using System;
using System.Collections.Generic;
using System.Linq;

namespace UnityEngine.UIElements
{
	// Token: 0x0200035D RID: 861
	public class UxmlEnumeration : UxmlTypeRestriction
	{
		// Token: 0x17000596 RID: 1430
		// (get) Token: 0x060017AB RID: 6059 RVA: 0x00063EE0 File Offset: 0x000620E0
		// (set) Token: 0x060017AC RID: 6060 RVA: 0x00063EF8 File Offset: 0x000620F8
		public IEnumerable<string> values
		{
			get
			{
				return this.m_Values;
			}
			set
			{
				this.m_Values = value.ToList<string>();
			}
		}

		// Token: 0x060017AD RID: 6061 RVA: 0x00063F08 File Offset: 0x00062108
		public override bool Equals(UxmlTypeRestriction other)
		{
			UxmlEnumeration uxmlEnumeration = other as UxmlEnumeration;
			bool flag = uxmlEnumeration == null;
			return !flag && this.values.All(new Func<string, bool>(uxmlEnumeration.values.Contains<string>)) && this.values.Count<string>() == uxmlEnumeration.values.Count<string>();
		}

		// Token: 0x04000B93 RID: 2963
		private List<string> m_Values = new List<string>();
	}
}
