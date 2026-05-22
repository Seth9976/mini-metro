using System;

namespace UnityEngine.TextCore.Text
{
	// Token: 0x02000041 RID: 65
	[Serializable]
	public class TextStyle
	{
		// Token: 0x17000051 RID: 81
		// (get) Token: 0x060001C1 RID: 449 RVA: 0x000217E0 File Offset: 0x0001F9E0
		public int hashCode
		{
			get
			{
				return this.m_HashCode;
			}
		}

		// Token: 0x17000052 RID: 82
		// (get) Token: 0x060001C2 RID: 450 RVA: 0x000217F8 File Offset: 0x0001F9F8
		public uint[] styleOpeningTagArray
		{
			get
			{
				return this.m_OpeningTagArray;
			}
		}

		// Token: 0x17000053 RID: 83
		// (get) Token: 0x060001C3 RID: 451 RVA: 0x00021810 File Offset: 0x0001FA10
		public uint[] styleClosingTagArray
		{
			get
			{
				return this.m_ClosingTagArray;
			}
		}

		// Token: 0x060001C4 RID: 452 RVA: 0x00021828 File Offset: 0x0001FA28
		internal TextStyle(string styleName, string styleOpeningDefinition, string styleClosingDefinition)
		{
			this.m_Name = styleName;
			this.m_HashCode = TextUtilities.GetHashCodeCaseInSensitive(styleName);
			this.m_OpeningDefinition = styleOpeningDefinition;
			this.m_ClosingDefinition = styleClosingDefinition;
			this.RefreshStyle();
		}

		// Token: 0x060001C5 RID: 453 RVA: 0x0002185C File Offset: 0x0001FA5C
		public void RefreshStyle()
		{
			this.m_HashCode = TextUtilities.GetHashCodeCaseInSensitive(this.m_Name);
			int length = this.m_OpeningDefinition.Length;
			this.m_OpeningTagArray = new uint[length];
			this.m_OpeningTagUnicodeArray = new uint[length];
			for (int i = 0; i < length; i++)
			{
				this.m_OpeningTagArray[i] = (uint)this.m_OpeningDefinition[i];
				this.m_OpeningTagUnicodeArray[i] = (uint)this.m_OpeningDefinition[i];
			}
			int length2 = this.m_ClosingDefinition.Length;
			this.m_ClosingTagArray = new uint[length2];
			this.m_ClosingTagUnicodeArray = new uint[length2];
			for (int j = 0; j < length2; j++)
			{
				this.m_ClosingTagArray[j] = (uint)this.m_ClosingDefinition[j];
				this.m_ClosingTagUnicodeArray[j] = (uint)this.m_ClosingDefinition[j];
			}
		}

		// Token: 0x0400038C RID: 908
		internal static TextStyle k_NormalStyle;

		// Token: 0x0400038D RID: 909
		[SerializeField]
		private string m_Name;

		// Token: 0x0400038E RID: 910
		[SerializeField]
		private int m_HashCode;

		// Token: 0x0400038F RID: 911
		[SerializeField]
		private string m_OpeningDefinition;

		// Token: 0x04000390 RID: 912
		[SerializeField]
		private string m_ClosingDefinition;

		// Token: 0x04000391 RID: 913
		[SerializeField]
		private uint[] m_OpeningTagArray;

		// Token: 0x04000392 RID: 914
		[SerializeField]
		private uint[] m_ClosingTagArray;

		// Token: 0x04000393 RID: 915
		[SerializeField]
		internal uint[] m_OpeningTagUnicodeArray;

		// Token: 0x04000394 RID: 916
		[SerializeField]
		internal uint[] m_ClosingTagUnicodeArray;
	}
}
