using System;
using UI;

// Token: 0x02000321 RID: 801
public class SubscriptionPlatform
{
	// Token: 0x060021E7 RID: 8679 RVA: 0x00004B87 File Offset: 0x00002D87
	public virtual void Start()
	{
	}

	// Token: 0x060021E8 RID: 8680 RVA: 0x00004B87 File Offset: 0x00002D87
	public virtual void Update()
	{
	}

	// Token: 0x060021E9 RID: 8681 RVA: 0x0002987E File Offset: 0x00027A7E
	public virtual Panel BuildHomeScreenPanel(Screen screen)
	{
		return null;
	}

	// Token: 0x060021EA RID: 8682 RVA: 0x000D9544 File Offset: 0x000D7744
	public virtual void ShowRoadblock(SubscriptionPlatform.RoadblockSubscriptionHandler onSubscribe)
	{
		onSubscribe();
	}

	// Token: 0x17000885 RID: 2181
	// (get) Token: 0x060021EB RID: 8683 RVA: 0x00003D18 File Offset: 0x00001F18
	public virtual bool HasFocus
	{
		get
		{
			return false;
		}
	}

	// Token: 0x060021EC RID: 8684 RVA: 0x00003D18 File Offset: 0x00001F18
	public virtual bool IsCityLocked(CityDefinition city, GameMode mode)
	{
		return false;
	}

	// Token: 0x060021ED RID: 8685 RVA: 0x00003D18 File Offset: 0x00001F18
	public virtual bool IsDailyChallengeLocked()
	{
		return false;
	}

	// Token: 0x02000322 RID: 802
	// (Invoke) Token: 0x060021F0 RID: 8688
	public delegate void RoadblockSubscriptionHandler();
}
