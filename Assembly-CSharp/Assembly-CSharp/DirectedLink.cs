using System;
using System.Collections.Generic;

// Token: 0x02000112 RID: 274
public struct DirectedLink
{
	// Token: 0x06000B40 RID: 2880 RVA: 0x00043BCD File Offset: 0x00041DCD
	public DirectedLink(Link link, LineDirection direction = LineDirection.FORWARDS)
	{
		this.link = link;
		this.direction = direction;
	}

	// Token: 0x06000B41 RID: 2881 RVA: 0x00043BDD File Offset: 0x00041DDD
	public DirectedLink(DirectedLink directedLink)
	{
		this.link = directedLink.Link;
		this.direction = directedLink.Direction;
	}

	// Token: 0x170002E6 RID: 742
	// (get) Token: 0x06000B42 RID: 2882 RVA: 0x00043BF9 File Offset: 0x00041DF9
	public static DirectedLink Null
	{
		get
		{
			return new DirectedLink(null, LineDirection.FORWARDS);
		}
	}

	// Token: 0x170002E7 RID: 743
	// (get) Token: 0x06000B43 RID: 2883 RVA: 0x00043C02 File Offset: 0x00041E02
	public bool IsNull
	{
		get
		{
			return this.link == null;
		}
	}

	// Token: 0x06000B44 RID: 2884 RVA: 0x00043C0D File Offset: 0x00041E0D
	public void Remove()
	{
		this.link.Remove(true);
	}

	// Token: 0x06000B45 RID: 2885 RVA: 0x00043C1B File Offset: 0x00041E1B
	public DirectedLink AppendLink(bool connectLink = true)
	{
		return this.CreateDirectedLink(this.link.Line.AppendLink(this.link, this.Direction, connectLink));
	}

	// Token: 0x06000B46 RID: 2886 RVA: 0x00043C40 File Offset: 0x00041E40
	public void Reverse()
	{
		if (this.Direction == LineDirection.FORWARDS)
		{
			this.Direction = LineDirection.BACKWARDS;
			return;
		}
		this.Direction = LineDirection.FORWARDS;
	}

	// Token: 0x06000B47 RID: 2887 RVA: 0x00043C59 File Offset: 0x00041E59
	public TrackPosition GetTrackPosition(float distance)
	{
		if (this.Direction == LineDirection.BACKWARDS)
		{
			distance = this.Length - distance;
		}
		return this.link.GetTrackPosition(distance);
	}

	// Token: 0x06000B48 RID: 2888 RVA: 0x00043C7A File Offset: 0x00041E7A
	public TrackCursor PrepareTrackCursor(TrackPosition origin, LineDirection direction)
	{
		if (this.Direction == LineDirection.BACKWARDS)
		{
			direction = ((direction == LineDirection.FORWARDS) ? LineDirection.BACKWARDS : LineDirection.FORWARDS);
		}
		return new TrackCursor(origin, direction);
	}

	// Token: 0x06000B49 RID: 2889 RVA: 0x00043C98 File Offset: 0x00041E98
	public bool Traverse(List<DirectedLink> links, DirectedLink.LinkPredicate search)
	{
		if (links == null)
		{
			links = DirectedLink.defaultTraversal;
			links.Clear();
		}
		int num = -1;
		DirectedLink directedLink = new DirectedLink(this);
		for (;;)
		{
			links.Add(directedLink);
			bool flag = false;
			switch (search(directedLink))
			{
			case LinkTraversalResult.Success:
				flag = true;
				break;
			case LinkTraversalResult.Fallback:
				if (num == -1)
				{
					num = links.Count;
				}
				break;
			}
			if (flag)
			{
				return true;
			}
			DirectedLink nextLink = directedLink.NextLink;
			if (nextLink.IsNull || nextLink.Link is Terminator)
			{
				directedLink = new DirectedLink(directedLink);
				directedLink.Reverse();
			}
			else
			{
				directedLink = nextLink;
			}
			for (int i = 0; i < links.Count; i++)
			{
				if (links[i].Equals(directedLink))
				{
					goto Block_6;
				}
			}
		}
		Block_6:
		if (num > 0 && num <= links.Count)
		{
			links.RemoveRange(num, links.Count - num);
			return true;
		}
		return false;
	}

	// Token: 0x06000B4A RID: 2890 RVA: 0x00043D81 File Offset: 0x00041F81
	public bool TraverseAll(List<DirectedLink> links)
	{
		return this.Traverse(links, (DirectedLink link) => LinkTraversalResult.Continue);
	}

	// Token: 0x06000B4B RID: 2891 RVA: 0x00043DA9 File Offset: 0x00041FA9
	public override bool Equals(object obj)
	{
		if (!(obj is DirectedLink))
		{
			return false;
		}
		if (obj == null)
		{
			return this.IsNull;
		}
		return this.Equals((DirectedLink)obj);
	}

	// Token: 0x06000B4C RID: 2892 RVA: 0x00043DCB File Offset: 0x00041FCB
	public bool Equals(DirectedLink link)
	{
		if (this.IsNull)
		{
			return link.IsNull;
		}
		return !link.IsNull && this.link == link.link && this.direction == link.direction;
	}

	// Token: 0x06000B4D RID: 2893 RVA: 0x00043E04 File Offset: 0x00042004
	public override int GetHashCode()
	{
		return this.link.Id * ((this.direction == LineDirection.FORWARDS) ? 1 : (-1));
	}

	// Token: 0x170002E8 RID: 744
	// (get) Token: 0x06000B4E RID: 2894 RVA: 0x00043E1E File Offset: 0x0004201E
	// (set) Token: 0x06000B4F RID: 2895 RVA: 0x00043E2B File Offset: 0x0004202B
	public LinkState State
	{
		get
		{
			return this.link.State;
		}
		set
		{
			this.link.State = value;
		}
	}

	// Token: 0x170002E9 RID: 745
	// (get) Token: 0x06000B50 RID: 2896 RVA: 0x00043E39 File Offset: 0x00042039
	public DirectedLink PreviousLink
	{
		get
		{
			return this.CreateDirectedLink((this.direction == LineDirection.FORWARDS) ? this.Link.PreviousLink : this.Link.NextLink);
		}
	}

	// Token: 0x170002EA RID: 746
	// (get) Token: 0x06000B51 RID: 2897 RVA: 0x00043E61 File Offset: 0x00042061
	public DirectedLink FirstLink
	{
		get
		{
			return this.CreateDirectedLink((this.direction == LineDirection.FORWARDS) ? this.Link.FirstLink : this.Link.LastLink);
		}
	}

	// Token: 0x170002EB RID: 747
	// (get) Token: 0x06000B52 RID: 2898 RVA: 0x00043E89 File Offset: 0x00042089
	public DirectedLink NextLink
	{
		get
		{
			return this.CreateDirectedLink((this.direction == LineDirection.FORWARDS) ? this.Link.NextLink : this.Link.PreviousLink);
		}
	}

	// Token: 0x170002EC RID: 748
	// (get) Token: 0x06000B53 RID: 2899 RVA: 0x00043EB1 File Offset: 0x000420B1
	public DirectedLink LastLink
	{
		get
		{
			return this.CreateDirectedLink((this.direction == LineDirection.FORWARDS) ? this.Link.LastLink : this.Link.FirstLink);
		}
	}

	// Token: 0x170002ED RID: 749
	// (get) Token: 0x06000B54 RID: 2900 RVA: 0x00043ED9 File Offset: 0x000420D9
	public DirectedTrack FirstTrack
	{
		get
		{
			return this.CreateDirectedTrack((this.direction == LineDirection.FORWARDS) ? this.Link.FirstTrack : this.Link.LastTrack);
		}
	}

	// Token: 0x170002EE RID: 750
	// (get) Token: 0x06000B55 RID: 2901 RVA: 0x00043F01 File Offset: 0x00042101
	public DirectedTrack LastTrack
	{
		get
		{
			return this.CreateDirectedTrack((this.direction == LineDirection.FORWARDS) ? this.Link.LastTrack : this.Link.FirstTrack);
		}
	}

	// Token: 0x170002EF RID: 751
	// (get) Token: 0x06000B56 RID: 2902 RVA: 0x00043F29 File Offset: 0x00042129
	public float Length
	{
		get
		{
			return this.link.Length;
		}
	}

	// Token: 0x170002F0 RID: 752
	// (get) Token: 0x06000B57 RID: 2903 RVA: 0x00043F36 File Offset: 0x00042136
	public LinkStop Start
	{
		get
		{
			if (this.direction != LineDirection.FORWARDS)
			{
				return this.Link.End;
			}
			return this.Link.Start;
		}
	}

	// Token: 0x170002F1 RID: 753
	// (get) Token: 0x06000B58 RID: 2904 RVA: 0x00043F57 File Offset: 0x00042157
	public LinkStop End
	{
		get
		{
			if (this.direction != LineDirection.FORWARDS)
			{
				return this.Link.Start;
			}
			return this.Link.End;
		}
	}

	// Token: 0x170002F2 RID: 754
	// (get) Token: 0x06000B59 RID: 2905 RVA: 0x00043F78 File Offset: 0x00042178
	// (set) Token: 0x06000B5A RID: 2906 RVA: 0x00043F80 File Offset: 0x00042180
	public LineDirection Direction
	{
		get
		{
			return this.direction;
		}
		set
		{
			this.direction = value;
		}
	}

	// Token: 0x170002F3 RID: 755
	// (get) Token: 0x06000B5B RID: 2907 RVA: 0x00043F89 File Offset: 0x00042189
	// (set) Token: 0x06000B5C RID: 2908 RVA: 0x00043F91 File Offset: 0x00042191
	public Link Link
	{
		get
		{
			return this.link;
		}
		set
		{
			this.link = value;
		}
	}

	// Token: 0x170002F4 RID: 756
	// (get) Token: 0x06000B5D RID: 2909 RVA: 0x00043F9A File Offset: 0x0004219A
	public Line Line
	{
		get
		{
			return this.link.Line;
		}
	}

	// Token: 0x06000B5E RID: 2910 RVA: 0x00043FA7 File Offset: 0x000421A7
	public override string ToString()
	{
		return string.Format("[DirectedLink: Link={0}, Direction={1}]", this.link, this.direction);
	}

	// Token: 0x06000B5F RID: 2911 RVA: 0x00043FC4 File Offset: 0x000421C4
	private DirectedLink CreateDirectedLink(Link link)
	{
		if (link == null)
		{
			return DirectedLink.Null;
		}
		return new DirectedLink(link, this.direction);
	}

	// Token: 0x06000B60 RID: 2912 RVA: 0x00043FDB File Offset: 0x000421DB
	private DirectedTrack CreateDirectedTrack(Track track)
	{
		if (track == null)
		{
			return DirectedTrack.Null;
		}
		return new DirectedTrack(track, this.direction);
	}

	// Token: 0x04000644 RID: 1604
	private Link link;

	// Token: 0x04000645 RID: 1605
	private LineDirection direction;

	// Token: 0x04000646 RID: 1606
	private static List<DirectedLink> defaultTraversal = new List<DirectedLink>(32);

	// Token: 0x02000113 RID: 275
	// (Invoke) Token: 0x06000B63 RID: 2915
	public delegate LinkTraversalResult LinkPredicate(DirectedLink link);
}
