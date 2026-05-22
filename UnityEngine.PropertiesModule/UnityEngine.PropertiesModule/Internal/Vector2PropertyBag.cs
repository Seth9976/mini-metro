using System;
using UnityEngine;

namespace Unity.Properties.Internal
{
	// Token: 0x02000039 RID: 57
	internal class Vector2PropertyBag : ContainerPropertyBag<Vector2>
	{
		// Token: 0x060000A1 RID: 161 RVA: 0x000038FA File Offset: 0x00001AFA
		public Vector2PropertyBag()
		{
			base.AddProperty<float>(new Vector2PropertyBag.XProperty());
			base.AddProperty<float>(new Vector2PropertyBag.YProperty());
		}

		// Token: 0x0200003A RID: 58
		private class XProperty : Property<Vector2, float>
		{
			// Token: 0x1700002C RID: 44
			// (get) Token: 0x060000A2 RID: 162 RVA: 0x0000391C File Offset: 0x00001B1C
			public override string Name
			{
				get
				{
					return "x";
				}
			}
		}

		// Token: 0x0200003B RID: 59
		private class YProperty : Property<Vector2, float>
		{
			// Token: 0x1700002D RID: 45
			// (get) Token: 0x060000A4 RID: 164 RVA: 0x0000392C File Offset: 0x00001B2C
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
