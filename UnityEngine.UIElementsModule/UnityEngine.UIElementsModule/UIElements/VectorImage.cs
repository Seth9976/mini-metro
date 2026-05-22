using System;

namespace UnityEngine.UIElements
{
	// Token: 0x02000370 RID: 880
	[Serializable]
	public class VectorImage : ScriptableObject
	{
		// Token: 0x170005B3 RID: 1459
		// (get) Token: 0x06001814 RID: 6164 RVA: 0x0006608D File Offset: 0x0006428D
		public float width
		{
			get
			{
				return this.size.x;
			}
		}

		// Token: 0x170005B4 RID: 1460
		// (get) Token: 0x06001815 RID: 6165 RVA: 0x0006609A File Offset: 0x0006429A
		public float height
		{
			get
			{
				return this.size.y;
			}
		}

		// Token: 0x04000BE6 RID: 3046
		[SerializeField]
		internal int version = 0;

		// Token: 0x04000BE7 RID: 3047
		[SerializeField]
		internal Texture2D atlas = null;

		// Token: 0x04000BE8 RID: 3048
		[SerializeField]
		internal VectorImageVertex[] vertices = null;

		// Token: 0x04000BE9 RID: 3049
		[SerializeField]
		internal ushort[] indices = null;

		// Token: 0x04000BEA RID: 3050
		[SerializeField]
		internal GradientSettings[] settings = null;

		// Token: 0x04000BEB RID: 3051
		[SerializeField]
		internal Vector2 size = Vector2.zero;
	}
}
