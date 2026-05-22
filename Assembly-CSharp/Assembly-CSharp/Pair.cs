using System;

// Token: 0x0200028A RID: 650
public class Pair<T, U>
{
	// Token: 0x06001C8F RID: 7311 RVA: 0x000C539C File Offset: 0x000C359C
	public Pair(T first, U second)
	{
		this.first = first;
		this.second = second;
	}

	// Token: 0x17000751 RID: 1873
	// (get) Token: 0x06001C90 RID: 7312 RVA: 0x000C53B2 File Offset: 0x000C35B2
	public T First
	{
		get
		{
			return this.first;
		}
	}

	// Token: 0x17000752 RID: 1874
	// (get) Token: 0x06001C91 RID: 7313 RVA: 0x000C53BA File Offset: 0x000C35BA
	public U Second
	{
		get
		{
			return this.second;
		}
	}

	// Token: 0x040013EA RID: 5098
	private T first;

	// Token: 0x040013EB RID: 5099
	private U second;
}
