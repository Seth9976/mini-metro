using System;
using System.Linq;

namespace UnityEngine.UIElements
{
	// Token: 0x020002EF RID: 751
	[Serializable]
	internal class StyleSelector
	{
		// Token: 0x1700050E RID: 1294
		// (get) Token: 0x0600152E RID: 5422 RVA: 0x0005B438 File Offset: 0x00059638
		// (set) Token: 0x0600152F RID: 5423 RVA: 0x0005B450 File Offset: 0x00059650
		public StyleSelectorPart[] parts
		{
			get
			{
				return this.m_Parts;
			}
			internal set
			{
				this.m_Parts = value;
			}
		}

		// Token: 0x1700050F RID: 1295
		// (get) Token: 0x06001530 RID: 5424 RVA: 0x0005B45C File Offset: 0x0005965C
		// (set) Token: 0x06001531 RID: 5425 RVA: 0x0005B474 File Offset: 0x00059674
		public StyleSelectorRelationship previousRelationship
		{
			get
			{
				return this.m_PreviousRelationship;
			}
			internal set
			{
				this.m_PreviousRelationship = value;
			}
		}

		// Token: 0x06001532 RID: 5426 RVA: 0x0005B480 File Offset: 0x00059680
		public override string ToString()
		{
			return string.Join(", ", this.parts.Select((StyleSelectorPart p) => p.ToString()).ToArray<string>());
		}

		// Token: 0x04000A70 RID: 2672
		[SerializeField]
		private StyleSelectorPart[] m_Parts;

		// Token: 0x04000A71 RID: 2673
		[SerializeField]
		private StyleSelectorRelationship m_PreviousRelationship;

		// Token: 0x04000A72 RID: 2674
		internal int pseudoStateMask = -1;

		// Token: 0x04000A73 RID: 2675
		internal int negatedPseudoStateMask = -1;
	}
}
