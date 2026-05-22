using System;

namespace System.Runtime.Serialization.Formatters.Binary
{
	// Token: 0x02000514 RID: 1300
	internal sealed class NameInfo
	{
		// Token: 0x0600294D RID: 10573 RVA: 0x00003C4D File Offset: 0x00001E4D
		internal NameInfo()
		{
		}

		// Token: 0x0600294E RID: 10574 RVA: 0x000A6F20 File Offset: 0x000A5120
		internal void Init()
		{
			this.NIFullName = null;
			this.NIobjectId = 0L;
			this.NIassemId = 0L;
			this.NIprimitiveTypeEnum = InternalPrimitiveTypeE.Invalid;
			this.NItype = null;
			this.NIisSealed = false;
			this.NItransmitTypeOnObject = false;
			this.NItransmitTypeOnMember = false;
			this.NIisParentTypeOnObject = false;
			this.NIisArray = false;
			this.NIisArrayItem = false;
			this.NIarrayEnum = InternalArrayTypeE.Empty;
			this.NIsealedStatusChecked = false;
		}

		// Token: 0x17000597 RID: 1431
		// (get) Token: 0x0600294F RID: 10575 RVA: 0x000A6F8A File Offset: 0x000A518A
		public bool IsSealed
		{
			get
			{
				if (!this.NIsealedStatusChecked)
				{
					this.NIisSealed = this.NItype.IsSealed;
					this.NIsealedStatusChecked = true;
				}
				return this.NIisSealed;
			}
		}

		// Token: 0x17000598 RID: 1432
		// (get) Token: 0x06002950 RID: 10576 RVA: 0x000A6FB2 File Offset: 0x000A51B2
		// (set) Token: 0x06002951 RID: 10577 RVA: 0x000A6FD3 File Offset: 0x000A51D3
		public string NIname
		{
			get
			{
				if (this.NIFullName == null)
				{
					this.NIFullName = this.NItype.FullName;
				}
				return this.NIFullName;
			}
			set
			{
				this.NIFullName = value;
			}
		}

		// Token: 0x040015A4 RID: 5540
		internal string NIFullName;

		// Token: 0x040015A5 RID: 5541
		internal long NIobjectId;

		// Token: 0x040015A6 RID: 5542
		internal long NIassemId;

		// Token: 0x040015A7 RID: 5543
		internal InternalPrimitiveTypeE NIprimitiveTypeEnum;

		// Token: 0x040015A8 RID: 5544
		internal Type NItype;

		// Token: 0x040015A9 RID: 5545
		internal bool NIisSealed;

		// Token: 0x040015AA RID: 5546
		internal bool NIisArray;

		// Token: 0x040015AB RID: 5547
		internal bool NIisArrayItem;

		// Token: 0x040015AC RID: 5548
		internal bool NItransmitTypeOnObject;

		// Token: 0x040015AD RID: 5549
		internal bool NItransmitTypeOnMember;

		// Token: 0x040015AE RID: 5550
		internal bool NIisParentTypeOnObject;

		// Token: 0x040015AF RID: 5551
		internal InternalArrayTypeE NIarrayEnum;

		// Token: 0x040015B0 RID: 5552
		private bool NIsealedStatusChecked;
	}
}
