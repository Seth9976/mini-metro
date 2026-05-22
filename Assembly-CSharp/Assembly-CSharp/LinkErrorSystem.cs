using System;
using System.Collections.Generic;
using Metro;

// Token: 0x02000121 RID: 289
public class LinkErrorSystem
{
	// Token: 0x06000C16 RID: 3094 RVA: 0x00048904 File Offset: 0x00046B04
	public LinkErrorSystem(City city)
	{
		this.city = city;
	}

	// Token: 0x06000C17 RID: 3095 RVA: 0x0004892C File Offset: 0x00046B2C
	public void Reset()
	{
		for (int i = 0; i < this.errors.Count; i++)
		{
			List<LinkError> linkErrors = this.errors[i].linkErrors;
			for (int j = 0; j < linkErrors.Count; j++)
			{
				linkErrors[j].Release();
			}
		}
		this.errors.Clear();
		for (int k = 0; k < this.unlinkedErrors.Count; k++)
		{
			this.unlinkedErrors[k].Release();
		}
		this.unlinkedErrors.Clear();
	}

	// Token: 0x06000C18 RID: 3096 RVA: 0x000489BC File Offset: 0x00046BBC
	public void AddError(Link link, LinkError error)
	{
		error.IsActive = true;
		bool flag = true;
		if (link != null && link.State == LinkState.DANGLING)
		{
			for (int i = 0; i < this.errors.Count; i++)
			{
				if (this.errors[i].link != link && this.errors[i].link.State == LinkState.DANGLING)
				{
					using (List<LinkError>.Enumerator enumerator = this.errors[i].linkErrors.GetEnumerator())
					{
						while (enumerator.MoveNext())
						{
							if (enumerator.Current.IsActive)
							{
								flag = false;
								break;
							}
						}
					}
				}
			}
		}
		error.Link = link;
		List<LinkError> linkErrors = this.GetLinkErrors(link, true);
		for (int j = 0; j < linkErrors.Count; j++)
		{
			LinkError linkError = linkErrors[j];
			if (linkError.GetType() == error.GetType() && linkError.Station == error.Station)
			{
				linkErrors[j].Update(error);
				if (flag)
				{
					linkErrors[j].Show(this.city);
				}
				return;
			}
		}
		linkErrors.Add(error);
		if (flag)
		{
			error.Show(this.city);
		}
		if (this.city.Game != null)
		{
			this.city.Game.HandleLinkErrorAdded(error);
		}
	}

	// Token: 0x06000C19 RID: 3097 RVA: 0x00048B2C File Offset: 0x00046D2C
	public void RemoveError(Link link, Type errorType, Station station = null)
	{
		List<LinkError> linkErrors = this.GetLinkErrors(link, false);
		if (linkErrors == null)
		{
			return;
		}
		for (int i = 0; i < linkErrors.Count; i++)
		{
			if (linkErrors[i].GetType() == errorType && (station == null || linkErrors[i].Station == station))
			{
				linkErrors[i].Hide(this.city);
			}
		}
	}

	// Token: 0x06000C1A RID: 3098 RVA: 0x00048B90 File Offset: 0x00046D90
	public void RemoveErrors(Link link, Station station)
	{
		List<LinkError> linkErrors = this.GetLinkErrors(link, false);
		if (linkErrors == null)
		{
			return;
		}
		for (int i = 0; i < linkErrors.Count; i++)
		{
			if (linkErrors[i].Station == station)
			{
				linkErrors[i].Hide(this.city);
			}
		}
	}

	// Token: 0x06000C1B RID: 3099 RVA: 0x00048BDC File Offset: 0x00046DDC
	public void RemoveAllErrors(Link link)
	{
		List<LinkError> linkErrors = this.GetLinkErrors(link, false);
		if (linkErrors == null)
		{
			return;
		}
		for (int i = 0; i < linkErrors.Count; i++)
		{
			linkErrors[i].Hide(this.city);
		}
	}

	// Token: 0x06000C1C RID: 3100 RVA: 0x00048C19 File Offset: 0x00046E19
	public bool HasAnyErrors(Link link)
	{
		return this.GetLinkErrors(link, false) != null;
	}

	// Token: 0x06000C1D RID: 3101 RVA: 0x00048C26 File Offset: 0x00046E26
	public bool HasError(Link link, Type errorType)
	{
		return this.GetError(link, errorType) != null;
	}

	// Token: 0x06000C1E RID: 3102 RVA: 0x00048C34 File Offset: 0x00046E34
	public LinkError GetError(Link link, Type errorType)
	{
		List<LinkError> linkErrors = this.GetLinkErrors(link, false);
		if (linkErrors == null)
		{
			return null;
		}
		for (int i = 0; i < linkErrors.Count; i++)
		{
			LinkError linkError = linkErrors[i];
			if (!linkError.IsActive)
			{
				Debug.Log("Skipping inactive error of type {0}.", new object[] { linkError.GetType() });
			}
			else if (linkError.GetType() == errorType)
			{
				return linkError;
			}
		}
		return null;
	}

	// Token: 0x06000C1F RID: 3103 RVA: 0x00048C9C File Offset: 0x00046E9C
	public LinkError GetErrorForUnattachedStation(Link link)
	{
		List<LinkError> linkErrors = this.GetLinkErrors(link, false);
		if (linkErrors == null)
		{
			return null;
		}
		for (int i = 0; i < linkErrors.Count; i++)
		{
			if (linkErrors[i].IsActive)
			{
				Station station = linkErrors[i].Station;
				if (station != null && !(linkErrors[i].GetType() == DuplicateStation.Type) && station != link.Start.Station && station != link.End.Station)
				{
					return linkErrors[i];
				}
			}
		}
		return null;
	}

	// Token: 0x06000C20 RID: 3104 RVA: 0x00048D24 File Offset: 0x00046F24
	public void Update(City city, TimeInterval time)
	{
		int i = 0;
		int j;
		while (i < this.errors.Count)
		{
			List<LinkError> linkErrors = this.errors[i].linkErrors;
			j = 0;
			while (j < linkErrors.Count)
			{
				if (!linkErrors[j].Update(city, time))
				{
					linkErrors.RemoveAt(j);
				}
				else
				{
					j++;
				}
			}
			if (linkErrors.Count == 0)
			{
				this.errors.RemoveAt(i);
			}
			else
			{
				i++;
			}
		}
		j = 0;
		while (j < this.unlinkedErrors.Count)
		{
			if (!this.unlinkedErrors[j].Update(city, time))
			{
				this.unlinkedErrors[j].Hide(this.city);
				this.unlinkedErrors.RemoveAt(j);
			}
			else
			{
				j++;
			}
		}
	}

	// Token: 0x06000C21 RID: 3105 RVA: 0x00048DEC File Offset: 0x00046FEC
	public void Pulse()
	{
		for (int i = 0; i < this.errors.Count; i++)
		{
			List<LinkError> linkErrors = this.errors[i].linkErrors;
			for (int j = 0; j < linkErrors.Count; j++)
			{
				linkErrors[j].Pulse();
			}
		}
		for (int k = 0; k < this.unlinkedErrors.Count; k++)
		{
			this.unlinkedErrors[k].Pulse();
		}
	}

	// Token: 0x06000C22 RID: 3106 RVA: 0x00048E68 File Offset: 0x00047068
	public void HandleThemeChanged(Theme theme)
	{
		for (int i = 0; i < this.errors.Count; i++)
		{
			List<LinkError> linkErrors = this.errors[i].linkErrors;
			for (int j = 0; j < linkErrors.Count; j++)
			{
				linkErrors[j].HandleThemeChanged(theme);
			}
		}
		for (int k = 0; k < this.unlinkedErrors.Count; k++)
		{
			this.unlinkedErrors[k].HandleThemeChanged(theme);
		}
	}

	// Token: 0x06000C23 RID: 3107 RVA: 0x00048EE4 File Offset: 0x000470E4
	public bool AnyLinkErrors(Link link)
	{
		List<LinkError> linkErrors = this.GetLinkErrors(link, false);
		return linkErrors != null && linkErrors.Count > 0;
	}

	// Token: 0x06000C24 RID: 3108 RVA: 0x00048F08 File Offset: 0x00047108
	private List<LinkError> GetLinkErrors(Link link, bool create)
	{
		if (link == null)
		{
			return this.unlinkedErrors;
		}
		for (int i = 0; i < this.errors.Count; i++)
		{
			if (this.errors[i].link == link)
			{
				return this.errors[i].linkErrors;
			}
		}
		if (create)
		{
			LinkErrorSystem.InvalidLink invalidLink = new LinkErrorSystem.InvalidLink(link);
			this.errors.Add(invalidLink);
			return invalidLink.linkErrors;
		}
		return null;
	}

	// Token: 0x0400068A RID: 1674
	private City city;

	// Token: 0x0400068B RID: 1675
	private List<LinkErrorSystem.InvalidLink> errors = new List<LinkErrorSystem.InvalidLink>();

	// Token: 0x0400068C RID: 1676
	private List<LinkError> unlinkedErrors = new List<LinkError>();

	// Token: 0x02000122 RID: 290
	private struct InvalidLink
	{
		// Token: 0x06000C25 RID: 3109 RVA: 0x00048F7A File Offset: 0x0004717A
		public InvalidLink(Link link)
		{
			this.link = link;
			this.linkErrors = new List<LinkError>();
		}

		// Token: 0x0400068D RID: 1677
		public Link link;

		// Token: 0x0400068E RID: 1678
		public List<LinkError> linkErrors;
	}
}
