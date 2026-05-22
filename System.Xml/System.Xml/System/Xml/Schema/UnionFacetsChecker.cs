using System;
using System.Collections;

namespace System.Xml.Schema
{
	// Token: 0x02000228 RID: 552
	internal class UnionFacetsChecker : FacetsChecker
	{
		// Token: 0x060019BB RID: 6587 RVA: 0x0008CD7C File Offset: 0x0008AF7C
		internal override Exception CheckValueFacets(object value, XmlSchemaDatatype datatype)
		{
			RestrictionFacets restriction = datatype.Restriction;
			if ((((restriction != null && restriction.Flags != (RestrictionFlags)0) ? 1 : 0) & 16) != 0 && !this.MatchEnumeration(value, restriction.Enumeration, datatype))
			{
				return new XmlSchemaException("The Enumeration constraint failed.", string.Empty);
			}
			return null;
		}

		// Token: 0x060019BC RID: 6588 RVA: 0x0008CDC4 File Offset: 0x0008AFC4
		internal override bool MatchEnumeration(object value, ArrayList enumeration, XmlSchemaDatatype datatype)
		{
			for (int i = 0; i < enumeration.Count; i++)
			{
				if (datatype.Compare(value, enumeration[i]) == 0)
				{
					return true;
				}
			}
			return false;
		}
	}
}
