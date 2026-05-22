using System;

// Token: 0x02000119 RID: 281
public struct LinkConfigurationSearchState
{
	// Token: 0x06000BD1 RID: 3025 RVA: 0x000475C3 File Offset: 0x000457C3
	public LinkConfigurationSearchState(Link link, int anchorStopIndex, LinkStopConfiguration anchorConfiguration, LinkStopConfiguration incomingConfiguration)
	{
		this.link = link;
		this.anchorStopIndex = anchorStopIndex;
		this.anchorConfiguration = anchorConfiguration;
		this.incomingConfiguration = incomingConfiguration;
	}

	// Token: 0x0400066C RID: 1644
	public Link link;

	// Token: 0x0400066D RID: 1645
	public int anchorStopIndex;

	// Token: 0x0400066E RID: 1646
	public LinkStopConfiguration anchorConfiguration;

	// Token: 0x0400066F RID: 1647
	public LinkStopConfiguration incomingConfiguration;
}
