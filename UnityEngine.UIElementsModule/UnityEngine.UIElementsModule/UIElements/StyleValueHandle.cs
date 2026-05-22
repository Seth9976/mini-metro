using System;

namespace UnityEngine.UIElements
{
	// Token: 0x020002F8 RID: 760
	[Serializable]
	internal struct StyleValueHandle
	{
		// Token: 0x17000519 RID: 1305
		// (get) Token: 0x0600156A RID: 5482 RVA: 0x0005C048 File Offset: 0x0005A248
		// (set) Token: 0x0600156B RID: 5483 RVA: 0x0005C060 File Offset: 0x0005A260
		public StyleValueType valueType
		{
			get
			{
				return this.m_ValueType;
			}
			internal set
			{
				this.m_ValueType = value;
			}
		}

		// Token: 0x04000A9F RID: 2719
		[SerializeField]
		private StyleValueType m_ValueType;

		// Token: 0x04000AA0 RID: 2720
		[SerializeField]
		internal int valueIndex;
	}
}
