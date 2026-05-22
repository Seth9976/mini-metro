using System;

namespace UnityEngine.TextCore.Text
{
	// Token: 0x02000017 RID: 23
	[Serializable]
	public class SpriteCharacter : TextElement
	{
		// Token: 0x17000025 RID: 37
		// (get) Token: 0x060000D4 RID: 212 RVA: 0x00007BB4 File Offset: 0x00005DB4
		public string name
		{
			get
			{
				return this.m_Name;
			}
		}

		// Token: 0x060000D5 RID: 213 RVA: 0x00007BCC File Offset: 0x00005DCC
		public SpriteCharacter()
		{
			this.m_ElementType = TextElementType.Sprite;
		}

		// Token: 0x040000BE RID: 190
		[SerializeField]
		private string m_Name;
	}
}
