using System;
using System.Reflection;

namespace System.Xml.Serialization
{
	// Token: 0x02000107 RID: 263
	internal class ChoiceIdentifierAccessor : Accessor
	{
		// Token: 0x1700037A RID: 890
		// (get) Token: 0x06000DC4 RID: 3524 RVA: 0x0003DEC6 File Offset: 0x0003C0C6
		// (set) Token: 0x06000DC5 RID: 3525 RVA: 0x0003DECE File Offset: 0x0003C0CE
		internal string MemberName
		{
			get
			{
				return this.memberName;
			}
			set
			{
				this.memberName = value;
			}
		}

		// Token: 0x1700037B RID: 891
		// (get) Token: 0x06000DC6 RID: 3526 RVA: 0x0003DED7 File Offset: 0x0003C0D7
		// (set) Token: 0x06000DC7 RID: 3527 RVA: 0x0003DEDF File Offset: 0x0003C0DF
		internal string[] MemberIds
		{
			get
			{
				return this.memberIds;
			}
			set
			{
				this.memberIds = value;
			}
		}

		// Token: 0x1700037C RID: 892
		// (get) Token: 0x06000DC8 RID: 3528 RVA: 0x0003DEE8 File Offset: 0x0003C0E8
		// (set) Token: 0x06000DC9 RID: 3529 RVA: 0x0003DEF0 File Offset: 0x0003C0F0
		internal MemberInfo MemberInfo
		{
			get
			{
				return this.memberInfo;
			}
			set
			{
				this.memberInfo = value;
			}
		}

		// Token: 0x040005D8 RID: 1496
		private string memberName;

		// Token: 0x040005D9 RID: 1497
		private string[] memberIds;

		// Token: 0x040005DA RID: 1498
		private MemberInfo memberInfo;
	}
}
