using System;
using UnityEngine;

namespace Unity.Properties.Internal
{
	// Token: 0x02000034 RID: 52
	internal class ColorPropertyBag : ContainerPropertyBag<Color>
	{
		// Token: 0x06000098 RID: 152 RVA: 0x0000389B File Offset: 0x00001A9B
		public ColorPropertyBag()
		{
			base.AddProperty<float>(new ColorPropertyBag.RProperty());
			base.AddProperty<float>(new ColorPropertyBag.GProperty());
			base.AddProperty<float>(new ColorPropertyBag.BProperty());
			base.AddProperty<float>(new ColorPropertyBag.AProperty());
		}

		// Token: 0x02000035 RID: 53
		private class RProperty : Property<Color, float>
		{
			// Token: 0x17000028 RID: 40
			// (get) Token: 0x06000099 RID: 153 RVA: 0x000038D5 File Offset: 0x00001AD5
			public override string Name
			{
				get
				{
					return "r";
				}
			}
		}

		// Token: 0x02000036 RID: 54
		private class GProperty : Property<Color, float>
		{
			// Token: 0x17000029 RID: 41
			// (get) Token: 0x0600009B RID: 155 RVA: 0x000038E5 File Offset: 0x00001AE5
			public override string Name
			{
				get
				{
					return "g";
				}
			}
		}

		// Token: 0x02000037 RID: 55
		private class BProperty : Property<Color, float>
		{
			// Token: 0x1700002A RID: 42
			// (get) Token: 0x0600009D RID: 157 RVA: 0x000038EC File Offset: 0x00001AEC
			public override string Name
			{
				get
				{
					return "b";
				}
			}
		}

		// Token: 0x02000038 RID: 56
		private class AProperty : Property<Color, float>
		{
			// Token: 0x1700002B RID: 43
			// (get) Token: 0x0600009F RID: 159 RVA: 0x000038F3 File Offset: 0x00001AF3
			public override string Name
			{
				get
				{
					return "a";
				}
			}
		}
	}
}
