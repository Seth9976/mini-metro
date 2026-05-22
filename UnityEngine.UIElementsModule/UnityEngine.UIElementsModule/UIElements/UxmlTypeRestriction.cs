using System;

namespace UnityEngine.UIElements
{
	// Token: 0x0200035C RID: 860
	public abstract class UxmlTypeRestriction : IEquatable<UxmlTypeRestriction>
	{
		// Token: 0x060017A9 RID: 6057 RVA: 0x00063EC8 File Offset: 0x000620C8
		public virtual bool Equals(UxmlTypeRestriction other)
		{
			return this == other;
		}
	}
}
