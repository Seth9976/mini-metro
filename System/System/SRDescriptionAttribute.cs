using System;
using System.ComponentModel;

namespace System
{
	// Token: 0x0200011C RID: 284
	[AttributeUsage(AttributeTargets.All)]
	internal class SRDescriptionAttribute : DescriptionAttribute
	{
		// Token: 0x06000579 RID: 1401 RVA: 0x0001C7FC File Offset: 0x0001A9FC
		public SRDescriptionAttribute(string description)
			: base(description)
		{
		}

		// Token: 0x170000F0 RID: 240
		// (get) Token: 0x0600057A RID: 1402 RVA: 0x0001C805 File Offset: 0x0001AA05
		public override string Description
		{
			get
			{
				if (!this.isReplaced)
				{
					this.isReplaced = true;
					base.DescriptionValue = global::Locale.GetText(base.DescriptionValue);
				}
				return base.DescriptionValue;
			}
		}

		// Token: 0x04000518 RID: 1304
		private bool isReplaced;
	}
}
