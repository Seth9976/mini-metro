using System;

namespace UnityEngine.UIElements
{
	// Token: 0x020002F1 RID: 753
	[Serializable]
	internal struct StyleSelectorPart
	{
		// Token: 0x17000510 RID: 1296
		// (get) Token: 0x06001537 RID: 5431 RVA: 0x0005B500 File Offset: 0x00059700
		public string value
		{
			get
			{
				return this.m_Value;
			}
		}

		// Token: 0x17000511 RID: 1297
		// (get) Token: 0x06001538 RID: 5432 RVA: 0x0005B518 File Offset: 0x00059718
		// (set) Token: 0x06001539 RID: 5433 RVA: 0x0005B530 File Offset: 0x00059730
		public StyleSelectorType type
		{
			get
			{
				return this.m_Type;
			}
			internal set
			{
				this.m_Type = value;
			}
		}

		// Token: 0x0600153A RID: 5434 RVA: 0x0005B53C File Offset: 0x0005973C
		public override string ToString()
		{
			return UnityString.Format("[StyleSelectorPart: value={0}, type={1}]", new object[] { this.value, this.type });
		}

		// Token: 0x0600153B RID: 5435 RVA: 0x0005B578 File Offset: 0x00059778
		public static StyleSelectorPart CreateClass(string className)
		{
			return new StyleSelectorPart
			{
				m_Type = StyleSelectorType.Class,
				m_Value = className
			};
		}

		// Token: 0x0600153C RID: 5436 RVA: 0x0005B5A4 File Offset: 0x000597A4
		public static StyleSelectorPart CreateId(string Id)
		{
			return new StyleSelectorPart
			{
				m_Type = StyleSelectorType.ID,
				m_Value = Id
			};
		}

		// Token: 0x0600153D RID: 5437 RVA: 0x0005B5D0 File Offset: 0x000597D0
		public static StyleSelectorPart CreatePredicate(object predicate)
		{
			return new StyleSelectorPart
			{
				m_Type = StyleSelectorType.Predicate,
				tempData = predicate
			};
		}

		// Token: 0x04000A76 RID: 2678
		[SerializeField]
		private string m_Value;

		// Token: 0x04000A77 RID: 2679
		[SerializeField]
		private StyleSelectorType m_Type;

		// Token: 0x04000A78 RID: 2680
		internal object tempData;
	}
}
