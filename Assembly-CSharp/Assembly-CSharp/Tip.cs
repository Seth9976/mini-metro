using System;

// Token: 0x0200021B RID: 539
public abstract class Tip : FContainer
{
	// Token: 0x06001771 RID: 6001 RVA: 0x00064C3F File Offset: 0x00062E3F
	public Tip()
	{
	}

	// Token: 0x06001772 RID: 6002 RVA: 0x0008CDBC File Offset: 0x0008AFBC
	public virtual void Release()
	{
		this.FadeOut(0.45f, 0f);
	}

	// Token: 0x06001773 RID: 6003 RVA: 0x0004C405 File Offset: 0x0004A605
	public void ReleaseInstantly()
	{
		base.RemoveFromContainer();
	}

	// Token: 0x06001774 RID: 6004
	public abstract bool Update(TimeInterval time);

	// Token: 0x06001775 RID: 6005 RVA: 0x00004B87 File Offset: 0x00002D87
	public virtual void HandleLineAdded(Line line)
	{
	}

	// Token: 0x06001776 RID: 6006 RVA: 0x00004B87 File Offset: 0x00002D87
	public virtual void HandleLineExtended(Line line)
	{
	}

	// Token: 0x06001777 RID: 6007 RVA: 0x00004B87 File Offset: 0x00002D87
	public virtual void HandleLinkStateChanged(Link link, LinkState newState)
	{
	}

	// Token: 0x06001778 RID: 6008 RVA: 0x00004B87 File Offset: 0x00002D87
	public virtual void HandleAssetApplied(bool isNewAsset)
	{
	}
}
