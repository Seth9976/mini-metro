using System;

// Token: 0x020002C2 RID: 706
public interface IStorable
{
	// Token: 0x1700078F RID: 1935
	// (get) Token: 0x06001E5C RID: 7772
	// (set) Token: 0x06001E5D RID: 7773
	DateTime UtcTimestamp { get; set; }

	// Token: 0x17000790 RID: 1936
	// (get) Token: 0x06001E5E RID: 7774
	// (set) Token: 0x06001E5F RID: 7775
	bool IsAuthoritative { get; set; }
}
