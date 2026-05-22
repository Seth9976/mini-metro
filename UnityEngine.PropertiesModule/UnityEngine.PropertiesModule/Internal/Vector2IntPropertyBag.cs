using System;
using UnityEngine;

namespace Unity.Properties.Internal
{
	// Token: 0x02000045 RID: 69
	internal class Vector2IntPropertyBag : ContainerPropertyBag<Vector2Int>
	{
		// Token: 0x060000B6 RID: 182 RVA: 0x000039BB File Offset: 0x00001BBB
		public Vector2IntPropertyBag()
		{
			base.AddProperty<int>(new Vector2IntPropertyBag.XProperty());
			base.AddProperty<int>(new Vector2IntPropertyBag.YProperty());
		}

		// Token: 0x02000046 RID: 70
		private class XProperty : Property<Vector2Int, int>
		{
			// Token: 0x17000035 RID: 53
			// (get) Token: 0x060000B7 RID: 183 RVA: 0x0000391C File Offset: 0x00001B1C
			public override string Name
			{
				get
				{
					return "x";
				}
			}
		}

		// Token: 0x02000047 RID: 71
		private class YProperty : Property<Vector2Int, int>
		{
			// Token: 0x17000036 RID: 54
			// (get) Token: 0x060000B9 RID: 185 RVA: 0x0000392C File Offset: 0x00001B2C
			public override string Name
			{
				get
				{
					return "y";
				}
			}
		}
	}
}
