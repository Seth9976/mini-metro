using System;
using System.Collections.Generic;
using Metro;
using UnityEngine;

// Token: 0x02000126 RID: 294
public class LinkStop
{
	// Token: 0x17000340 RID: 832
	// (get) Token: 0x06000C48 RID: 3144 RVA: 0x00049A6A File Offset: 0x00047C6A
	// (set) Token: 0x06000C49 RID: 3145 RVA: 0x00049A72 File Offset: 0x00047C72
	public int ConfigurationFrame { get; private set; }

	// Token: 0x06000C4A RID: 3146 RVA: 0x00049A7B File Offset: 0x00047C7B
	public LinkStop(Link link, int index)
	{
		this.link = link;
		this.index = index;
		this.ConfigurationFrame = -1;
	}

	// Token: 0x06000C4B RID: 3147 RVA: 0x00049AA4 File Offset: 0x00047CA4
	public void Release()
	{
		if (this.Station != null)
		{
			this.Station.RemoveLink(this);
		}
		if (this.connection != null)
		{
			this.connection.Release();
		}
		while (this.inboundConnections.Count > 0)
		{
			this.inboundConnections[0].Release();
		}
		this.link = null;
	}

	// Token: 0x06000C4C RID: 3148 RVA: 0x00049B00 File Offset: 0x00047D00
	public void Configure(Station station, LinkStopConfiguration configuration)
	{
		this.station = station;
		this.position = this.Station.Position;
		this.positionInitialized = true;
		this.configuration = configuration;
		this.platformInitialized = true;
		if (station != null)
		{
			station.AddLink(this);
		}
		this.ConfigurationFrame = Time.frameCount;
	}

	// Token: 0x06000C4D RID: 3149 RVA: 0x00049B50 File Offset: 0x00047D50
	public void MothballConnection()
	{
		if (this.connection == null)
		{
			return;
		}
		this.inboundConnections.Add(this.connection);
		this.connection = null;
		this.Link.HandleStopConnectionChanged(this);
	}

	// Token: 0x06000C4E RID: 3150 RVA: 0x00049B80 File Offset: 0x00047D80
	public void RestoreMothballedConnection()
	{
		if (this.inboundConnections.Count <= 0)
		{
			return;
		}
		this.connection = this.inboundConnections[this.inboundConnections.Count - 1];
		this.inboundConnections.RemoveAt(this.inboundConnections.Count - 1);
	}

	// Token: 0x06000C4F RID: 3151 RVA: 0x00049BD2 File Offset: 0x00047DD2
	public void AddInboundConnection(LinkConnection connection)
	{
		this.inboundConnections.Add(connection);
	}

	// Token: 0x06000C50 RID: 3152 RVA: 0x00049BE0 File Offset: 0x00047DE0
	public LinkConnection GetInboundConnection(int index)
	{
		return this.inboundConnections[index];
	}

	// Token: 0x17000341 RID: 833
	// (get) Token: 0x06000C51 RID: 3153 RVA: 0x00049BEE File Offset: 0x00047DEE
	public int InboundConnectionCount
	{
		get
		{
			return this.inboundConnections.Count;
		}
	}

	// Token: 0x06000C52 RID: 3154 RVA: 0x00049BFC File Offset: 0x00047DFC
	public void RemoveConnection(LinkConnection connection)
	{
		if (connection == this.connection)
		{
			if (connection != null)
			{
				Link link = this.Link;
			}
			this.connection = null;
		}
		if (this.inboundConnections.Contains(connection))
		{
			Link link2 = this.Link;
			this.inboundConnections.Remove(connection);
		}
		this.link.HandleStopConnectionChanged(this);
	}

	// Token: 0x06000C53 RID: 3155 RVA: 0x00049C54 File Offset: 0x00047E54
	public void HandleLinkStateChanged(LinkState newState)
	{
		if (newState == LinkState.MOTHBALLED)
		{
			if (this.connection == null)
			{
				this.RestoreMothballedConnection();
				return;
			}
			if (this.ConnectedStop.Link.State != LinkState.MOTHBALLED)
			{
				this.ConnectedStop.MothballConnection();
				return;
			}
		}
		else if (newState == LinkState.ACTIVE)
		{
			if (this.connection == null)
			{
				return;
			}
			if (this.ConnectedStop.Link.State != LinkState.ACTIVE)
			{
				return;
			}
			if (!this.connection.IsReciprocal)
			{
				global::Metro.Debug.Assert(this.ConnectedStop.Connection == null);
				this.ConnectedStop.Connection = this.connection;
			}
		}
	}

	// Token: 0x17000342 RID: 834
	// (get) Token: 0x06000C54 RID: 3156 RVA: 0x00049CE5 File Offset: 0x00047EE5
	// (set) Token: 0x06000C55 RID: 3157 RVA: 0x00049CED File Offset: 0x00047EED
	public int Index
	{
		get
		{
			return this.index;
		}
		set
		{
			this.index = value;
		}
	}

	// Token: 0x17000343 RID: 835
	// (get) Token: 0x06000C56 RID: 3158 RVA: 0x00049CF6 File Offset: 0x00047EF6
	// (set) Token: 0x06000C57 RID: 3159 RVA: 0x00049D00 File Offset: 0x00047F00
	public Station Station
	{
		get
		{
			return this.station;
		}
		set
		{
			if (this.station == value)
			{
				return;
			}
			if (this.Station != null)
			{
				this.Station.RemoveLink(this);
			}
			this.station = value;
			Vector2 vector = this.position;
			this.position = this.Station.Position;
			this.positionInitialized = true;
			this.configuration.Platform = 0;
			this.platformInitialized = false;
			CardinalDirection direction = this.Direction;
			LinkStopConfiguration linkStopConfiguration = this.OtherStop.Configuration;
			if (!this.link.Configure())
			{
				this.station = null;
				this.position = vector;
				this.positionInitialized = true;
				this.Direction = direction;
				this.Platform = 0;
				this.platformInitialized = true;
				this.OtherStop.Configuration = linkStopConfiguration;
				return;
			}
			this.link.HandleStopStationChanged(this);
			this.ConfigurationFrame = Time.frameCount;
			if (this.Station != null)
			{
				this.Station.AddLink(this);
			}
		}
	}

	// Token: 0x06000C58 RID: 3160 RVA: 0x00049DE8 File Offset: 0x00047FE8
	public bool PseudoStationSet(Station value)
	{
		this.station = value;
		Vector2 vector = this.position;
		this.position = this.Station.Position;
		this.positionInitialized = true;
		this.configuration.Platform = 0;
		this.platformInitialized = false;
		CardinalDirection direction = this.Direction;
		LinkStopConfiguration linkStopConfiguration = this.OtherStop.Configuration;
		bool flag = this.link.Configure();
		this.station = null;
		this.position = vector;
		this.positionInitialized = true;
		this.Direction = direction;
		this.Platform = 0;
		this.platformInitialized = true;
		this.OtherStop.Configuration = linkStopConfiguration;
		return flag;
	}

	// Token: 0x17000344 RID: 836
	// (get) Token: 0x06000C59 RID: 3161 RVA: 0x00049E82 File Offset: 0x00048082
	// (set) Token: 0x06000C5A RID: 3162 RVA: 0x00049E8A File Offset: 0x0004808A
	public Vector2 Position
	{
		get
		{
			return this.position;
		}
		set
		{
			this.position = value;
			this.positionInitialized = true;
			this.link.HandleStopPositionChanged(this);
			this.link.Configure();
		}
	}

	// Token: 0x17000345 RID: 837
	// (get) Token: 0x06000C5B RID: 3163 RVA: 0x00049EB2 File Offset: 0x000480B2
	public bool IsPositionInitialized
	{
		get
		{
			return this.positionInitialized;
		}
	}

	// Token: 0x17000346 RID: 838
	// (get) Token: 0x06000C5C RID: 3164 RVA: 0x00049EBA File Offset: 0x000480BA
	// (set) Token: 0x06000C5D RID: 3165 RVA: 0x00049EC2 File Offset: 0x000480C2
	public LinkStopConfiguration Configuration
	{
		get
		{
			return this.configuration;
		}
		set
		{
			this.Direction = value.Direction;
			this.Platform = value.Platform;
		}
	}

	// Token: 0x17000347 RID: 839
	// (get) Token: 0x06000C5E RID: 3166 RVA: 0x00049EDE File Offset: 0x000480DE
	// (set) Token: 0x06000C5F RID: 3167 RVA: 0x00049EEB File Offset: 0x000480EB
	public int Platform
	{
		get
		{
			return this.configuration.Platform;
		}
		set
		{
			this.platformInitialized = true;
			if (this.configuration.Platform != value)
			{
				this.configuration.Platform = value;
				this.link.HandleStopPlatformChanged(this);
			}
		}
	}

	// Token: 0x17000348 RID: 840
	// (get) Token: 0x06000C60 RID: 3168 RVA: 0x00049F1A File Offset: 0x0004811A
	public bool IsPlatformInitialized
	{
		get
		{
			return this.platformInitialized;
		}
	}

	// Token: 0x17000349 RID: 841
	// (get) Token: 0x06000C61 RID: 3169 RVA: 0x00049F24 File Offset: 0x00048124
	public Vector2 PlatformPosition
	{
		get
		{
			if (this.Platform == 0)
			{
				return this.position;
			}
			Vector2 tangent = global::Direction.ToVector(this.Direction).GetTangent();
			return this.position + tangent * (float)this.Platform * Line.LineWidth;
		}
	}

	// Token: 0x1700034A RID: 842
	// (get) Token: 0x06000C62 RID: 3170 RVA: 0x00049F73 File Offset: 0x00048173
	// (set) Token: 0x06000C63 RID: 3171 RVA: 0x00049F80 File Offset: 0x00048180
	public CardinalDirection Direction
	{
		get
		{
			return this.configuration.Direction;
		}
		set
		{
			if (this.configuration.Direction != value)
			{
				this.configuration.Direction = value;
				this.configuration.Platform = 0;
				this.platformInitialized = false;
				this.link.HandleStopDirectionChanged(this);
			}
		}
	}

	// Token: 0x1700034B RID: 843
	// (get) Token: 0x06000C64 RID: 3172 RVA: 0x00049FBB File Offset: 0x000481BB
	public LinkStop OtherStop
	{
		get
		{
			return this.link.GetStop(1 - this.index);
		}
	}

	// Token: 0x1700034C RID: 844
	// (get) Token: 0x06000C65 RID: 3173 RVA: 0x00049FD0 File Offset: 0x000481D0
	public Link Link
	{
		get
		{
			return this.link;
		}
	}

	// Token: 0x1700034D RID: 845
	// (get) Token: 0x06000C66 RID: 3174 RVA: 0x00049FD8 File Offset: 0x000481D8
	// (set) Token: 0x06000C67 RID: 3175 RVA: 0x00049FE0 File Offset: 0x000481E0
	public LinkConnection Connection
	{
		get
		{
			return this.connection;
		}
		set
		{
			this.connection = value;
			if (this.inboundConnections.Contains(value))
			{
				this.inboundConnections.Remove(value);
			}
			if (this.link != null)
			{
				this.link.HandleStopConnectionChanged(this);
			}
		}
	}

	// Token: 0x1700034E RID: 846
	// (get) Token: 0x06000C68 RID: 3176 RVA: 0x0004A018 File Offset: 0x00048218
	public bool HasPendingConnection
	{
		get
		{
			if (this.connection != null)
			{
				return true;
			}
			if (this.station == null)
			{
				return false;
			}
			for (int i = 0; i < this.station.LinkStops.Count; i++)
			{
				LinkStop linkStop = this.station.LinkStops[i];
				if (linkStop != this && linkStop.Link.Line == this.Link.Line && linkStop.Index != this.Index && (linkStop.Link.State == LinkState.ACTIVE || linkStop.Link.State == LinkState.PENDING) && !linkStop.Link.IsPendingMothball && !(linkStop.Link is Terminator))
				{
					return true;
				}
			}
			return false;
		}
	}

	// Token: 0x1700034F RID: 847
	// (get) Token: 0x06000C69 RID: 3177 RVA: 0x0004A0CC File Offset: 0x000482CC
	public LinkStop ConnectedStop
	{
		get
		{
			if (this.connection == null)
			{
				return null;
			}
			return this.connection.GetOtherStop(this);
		}
	}

	// Token: 0x17000350 RID: 848
	// (get) Token: 0x06000C6A RID: 3178 RVA: 0x0004A0E4 File Offset: 0x000482E4
	public float WeldRadius
	{
		get
		{
			if (this.connection == null)
			{
				return 0f;
			}
			return this.connection.WeldRadius;
		}
	}

	// Token: 0x040006A6 RID: 1702
	private Link link;

	// Token: 0x040006A7 RID: 1703
	private int index;

	// Token: 0x040006A8 RID: 1704
	private Station station;

	// Token: 0x040006A9 RID: 1705
	private Vector2 position;

	// Token: 0x040006AA RID: 1706
	private bool positionInitialized;

	// Token: 0x040006AB RID: 1707
	private LinkStopConfiguration configuration;

	// Token: 0x040006AC RID: 1708
	private bool platformInitialized;

	// Token: 0x040006AD RID: 1709
	private LinkConnection connection;

	// Token: 0x040006AE RID: 1710
	private List<LinkConnection> inboundConnections = new List<LinkConnection>();
}
