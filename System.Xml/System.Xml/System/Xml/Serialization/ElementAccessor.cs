using System;

namespace System.Xml.Serialization
{
	// Token: 0x02000106 RID: 262
	internal class ElementAccessor : Accessor
	{
		// Token: 0x17000377 RID: 887
		// (get) Token: 0x06000DBC RID: 3516 RVA: 0x0003DE0A File Offset: 0x0003C00A
		// (set) Token: 0x06000DBD RID: 3517 RVA: 0x0003DE12 File Offset: 0x0003C012
		internal bool IsSoap
		{
			get
			{
				return this.isSoap;
			}
			set
			{
				this.isSoap = value;
			}
		}

		// Token: 0x17000378 RID: 888
		// (get) Token: 0x06000DBE RID: 3518 RVA: 0x0003DE1B File Offset: 0x0003C01B
		// (set) Token: 0x06000DBF RID: 3519 RVA: 0x0003DE23 File Offset: 0x0003C023
		internal bool IsNullable
		{
			get
			{
				return this.nullable;
			}
			set
			{
				this.nullable = value;
			}
		}

		// Token: 0x17000379 RID: 889
		// (get) Token: 0x06000DC0 RID: 3520 RVA: 0x0003DE2C File Offset: 0x0003C02C
		// (set) Token: 0x06000DC1 RID: 3521 RVA: 0x0003DE34 File Offset: 0x0003C034
		internal bool IsUnbounded
		{
			get
			{
				return this.unbounded;
			}
			set
			{
				this.unbounded = value;
			}
		}

		// Token: 0x06000DC2 RID: 3522 RVA: 0x0003DE40 File Offset: 0x0003C040
		internal ElementAccessor Clone()
		{
			return new ElementAccessor
			{
				nullable = this.nullable,
				IsTopLevelInSchema = base.IsTopLevelInSchema,
				Form = base.Form,
				isSoap = this.isSoap,
				Name = this.Name,
				Default = base.Default,
				Namespace = base.Namespace,
				Mapping = base.Mapping,
				Any = base.Any
			};
		}

		// Token: 0x040005D5 RID: 1493
		private bool nullable;

		// Token: 0x040005D6 RID: 1494
		private bool isSoap;

		// Token: 0x040005D7 RID: 1495
		private bool unbounded;
	}
}
