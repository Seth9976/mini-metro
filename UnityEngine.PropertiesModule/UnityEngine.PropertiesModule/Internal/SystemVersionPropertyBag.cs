using System;
using UnityEngine;

namespace Unity.Properties.Internal
{
	// Token: 0x0200005C RID: 92
	internal class SystemVersionPropertyBag : ContainerPropertyBag<Version>
	{
		// Token: 0x060000DE RID: 222 RVA: 0x00003B23 File Offset: 0x00001D23
		public SystemVersionPropertyBag()
		{
			base.AddProperty<int>(new SystemVersionPropertyBag.MajorProperty());
			base.AddProperty<int>(new SystemVersionPropertyBag.MinorProperty());
			base.AddProperty<int>(new SystemVersionPropertyBag.BuildProperty());
			base.AddProperty<int>(new SystemVersionPropertyBag.RevisionProperty());
		}

		// Token: 0x0200005D RID: 93
		private class MajorProperty : Property<Version, int>
		{
			// Token: 0x060000DF RID: 223 RVA: 0x00003B5D File Offset: 0x00001D5D
			public MajorProperty()
			{
				base.AddAttribute(new MinAttribute(0f));
			}

			// Token: 0x17000046 RID: 70
			// (get) Token: 0x060000E0 RID: 224 RVA: 0x00003B78 File Offset: 0x00001D78
			public override string Name
			{
				get
				{
					return "Major";
				}
			}
		}

		// Token: 0x0200005E RID: 94
		private class MinorProperty : Property<Version, int>
		{
			// Token: 0x060000E1 RID: 225 RVA: 0x00003B5D File Offset: 0x00001D5D
			public MinorProperty()
			{
				base.AddAttribute(new MinAttribute(0f));
			}

			// Token: 0x17000047 RID: 71
			// (get) Token: 0x060000E2 RID: 226 RVA: 0x00003B7F File Offset: 0x00001D7F
			public override string Name
			{
				get
				{
					return "Minor";
				}
			}
		}

		// Token: 0x0200005F RID: 95
		private class BuildProperty : Property<Version, int>
		{
			// Token: 0x060000E3 RID: 227 RVA: 0x00003B5D File Offset: 0x00001D5D
			public BuildProperty()
			{
				base.AddAttribute(new MinAttribute(0f));
			}

			// Token: 0x17000048 RID: 72
			// (get) Token: 0x060000E4 RID: 228 RVA: 0x00003B86 File Offset: 0x00001D86
			public override string Name
			{
				get
				{
					return "Build";
				}
			}
		}

		// Token: 0x02000060 RID: 96
		private class RevisionProperty : Property<Version, int>
		{
			// Token: 0x060000E5 RID: 229 RVA: 0x00003B5D File Offset: 0x00001D5D
			public RevisionProperty()
			{
				base.AddAttribute(new MinAttribute(0f));
			}

			// Token: 0x17000049 RID: 73
			// (get) Token: 0x060000E6 RID: 230 RVA: 0x00003B8D File Offset: 0x00001D8D
			public override string Name
			{
				get
				{
					return "Revision";
				}
			}
		}
	}
}
