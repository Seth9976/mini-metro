using System;
using System.Collections.Generic;
using Metro;
using UnityEngine;

// Token: 0x02000117 RID: 279
public class Link : IMessageAnchor
{
	// Token: 0x06000B7A RID: 2938 RVA: 0x000441CC File Offset: 0x000423CC
	public Link(Line line, int id)
		: this(line, line.Type, LinkState.DANGLING, id, line.City.IsPreview ? Main.Instance.Scene.PreviewLinePartitionId : Main.Instance.Scene.DanglingLinePartitionId)
	{
	}

	// Token: 0x06000B7B RID: 2939 RVA: 0x0004420C File Offset: 0x0004240C
	public Link(Line line, LinkArchive archive)
		: this(line, archive.Type, archive.State, archive.Id, Main.Instance.Scene.StaticLinePartitionId)
	{
		this.hasCrossing = archive.HasCrossing;
		for (int i = 0; i < 2; i++)
		{
			this.GetStop(i).Configure(line.City.GetStationById(archive.GetStop(i).StationId), archive.GetStop(i).Configuration);
		}
		this.footprintDirty = true;
		this.spriteDirty = true;
		this.tracksDirty = true;
	}

	// Token: 0x170002FC RID: 764
	// (get) Token: 0x06000B7C RID: 2940 RVA: 0x0004429D File Offset: 0x0004249D
	public virtual FGeo CollatedGeo
	{
		get
		{
			if (this.sprite == null)
			{
				return null;
			}
			return this.sprite.CollatedGeo;
		}
	}

	// Token: 0x06000B7D RID: 2941 RVA: 0x000442B4 File Offset: 0x000424B4
	public virtual void Remove(bool tween = true)
	{
		this.line.RemoveLink(this, tween);
	}

	// Token: 0x06000B7E RID: 2942 RVA: 0x000442C4 File Offset: 0x000424C4
	public virtual void Release(bool tween = true)
	{
		this.RemoveAllErrors();
		LinkStop[] array = this.stops;
		for (int i = 0; i < array.Length; i++)
		{
			array[i].Release();
		}
		if (this.sprite != null)
		{
			if (this.State == LinkState.DANGLING)
			{
				tween = false;
			}
			this.sprite.Remove(tween);
		}
		if (this.State != LinkState.MOTHBALLED && !this.IsPendingMothball)
		{
			Game game = this.line.City.Game;
			if (game != null && this.hasCrossing)
			{
				game.AssetDatabase.ReleaseAsset(AssetType.Crossing);
			}
		}
		this.Line.City.DirtyConnectivity();
	}

	// Token: 0x06000B7F RID: 2943 RVA: 0x00044360 File Offset: 0x00042560
	public void Reverse()
	{
		LinkStop linkStop = this.stops[0];
		this.stops[0] = this.stops[1];
		this.stops[1] = linkStop;
		this.stops[0].Index = 0;
		this.stops[1].Index = 1;
		if (this.State == LinkState.MOTHBALLED)
		{
			for (int i = 0; i < 2; i++)
			{
				linkStop = this.stops[i];
				if (linkStop.ConnectedStop != null && linkStop.ConnectedStop.Link.State != LinkState.MOTHBALLED)
				{
					linkStop.ConnectedStop.RemoveConnection(linkStop.Connection);
					linkStop.RemoveConnection(linkStop.Connection);
				}
			}
		}
		this.footprintDirty = true;
		this.tracksDirty = true;
		for (int j = 0; j < this.trainsOnLink.Count; j++)
		{
			this.trainsOnLink[j].HandleLinkReversed();
		}
	}

	// Token: 0x06000B80 RID: 2944 RVA: 0x00044438 File Offset: 0x00042638
	public void Update()
	{
		if (this.tracksDirty)
		{
			this.GenerateTracks();
		}
		if (this.State == LinkState.ACTIVE && !this.isPendingMothball && this.colorTween != null && (this.colorTween.state == GoTweenState.Complete || this.colorTween.state == GoTweenState.Destroyed))
		{
			this.colorTween.destroy();
			this.colorTween = null;
			if (!this.Line.City.IsPreview)
			{
				this.sprite.PartitionId = Main.Instance.Scene.StaticLinePartitionId;
			}
		}
	}

	// Token: 0x06000B81 RID: 2945 RVA: 0x000444C8 File Offset: 0x000426C8
	public void LateUpdate()
	{
		if (this.spriteDirty)
		{
			this.WeldTracks();
			this.GenerateGeo(true);
			for (int i = 0; i < this.trainsOnLink.Count; i++)
			{
				this.trainsOnLink[i].HandleLinkTracksChanged();
			}
		}
	}

	// Token: 0x06000B82 RID: 2946 RVA: 0x00044514 File Offset: 0x00042714
	public void UpdateCrossings()
	{
		List<Vector2> linkIntersections = this.line.City.GetLinkIntersections(this.Footprint, this.IsReversed);
		this.crossings.Clear();
		for (int i = 0; i < linkIntersections.Count; i++)
		{
			TrackPosition closestTrackPosition = this.GetClosestTrackPosition(linkIntersections[i]);
			this.crossings.Add(closestTrackPosition);
		}
	}

	// Token: 0x06000B83 RID: 2947 RVA: 0x00044574 File Offset: 0x00042774
	public TrackPosition GetTrackPosition(float distance)
	{
		if (this.tracks.Count > 0)
		{
			return this.tracks[0].GetPosition(distance);
		}
		return new TrackPosition(null, 0f);
	}

	// Token: 0x06000B84 RID: 2948 RVA: 0x000445A4 File Offset: 0x000427A4
	public TrackPosition GetClosestTrackPosition(Vector2 position)
	{
		Track track = null;
		float num = 0f;
		for (int i = 0; i < this.tracks.Count; i++)
		{
			float distance = Geometry.GetDistance(this.tracks[i].Line, position);
			if (track == null || num > distance)
			{
				track = this.tracks[i];
				num = distance;
			}
		}
		if (track == null)
		{
			return new TrackPosition(null, 0f);
		}
		float closestPointOnLineSegment = Geometry.GetClosestPointOnLineSegment(track.Line, position);
		return new TrackPosition(track, closestPointOnLineSegment * track.Length);
	}

	// Token: 0x06000B85 RID: 2949 RVA: 0x0004462A File Offset: 0x0004282A
	public virtual bool Configure()
	{
		this.footprintDirty = true;
		return LinkBuilder.Instance.ConfigureLink(this);
	}

	// Token: 0x06000B86 RID: 2950 RVA: 0x00044640 File Offset: 0x00042840
	public bool ReserveCrossing()
	{
		if (this.Line.City.Definition.IsUgc && this.Line.City.Definition.AllowedTrains != null && this.Line.Index < this.Line.City.Definition.AllowedTrains.Count && this.Line.Index >= 0 && !this.Line.City.Definition.AllowedTrains[this.Line.Index].Contains(AssetType.Crossing) && this.Line.City.Game != null)
		{
			this.Line.City.Game.TipSystem.HandleCrossingsNotAllowed();
			return false;
		}
		if (this.hasCrossing)
		{
			return true;
		}
		Game game = this.Line.City.Game;
		if (game != null)
		{
			if (game.City.Definition.IsUgc && this.Line.City.Definition.PermanentLineDefinitions != null && this.Line.Index < this.Line.City.Definition.PermanentLineDefinitions.Count && this.Line.Index >= 0 && this.Line.Index < this.Line.City.Definition.PermanentLineDefinitions.Count && this.Line.City.Definition.PermanentLineDefinitions[this.Line.Index] != null)
			{
				game.AssetDatabase.AddAsset(AssetType.Crossing, true);
				game.HudScreen.AssetPanel.Restart();
			}
			if (game.AssetDatabase.GetAvailableAssets(AssetType.Crossing) <= 0)
			{
				return this.State == LinkState.DANGLING && this.CanCross;
			}
			game.AssetDatabase.ConsumeAsset(AssetType.Crossing, false);
		}
		this.hasCrossing = true;
		return true;
	}

	// Token: 0x06000B87 RID: 2951 RVA: 0x00044838 File Offset: 0x00042A38
	public void ReleaseCrossing()
	{
		if (this.hasCrossing)
		{
			Game game = this.Line.City.Game;
			if (game != null)
			{
				game.AssetDatabase.ReleaseAsset(AssetType.Crossing);
			}
			this.hasCrossing = false;
		}
	}

	// Token: 0x170002FD RID: 765
	// (get) Token: 0x06000B88 RID: 2952 RVA: 0x00044874 File Offset: 0x00042A74
	public bool HasCrossing
	{
		get
		{
			return this.hasCrossing;
		}
	}

	// Token: 0x170002FE RID: 766
	// (get) Token: 0x06000B89 RID: 2953 RVA: 0x0004487C File Offset: 0x00042A7C
	public bool CanCross
	{
		get
		{
			if (this.HasCrossing)
			{
				return true;
			}
			Game game = this.Line.City.Game;
			if (game == null)
			{
				return true;
			}
			int num = game.AssetDatabase.GetAvailableAssets(AssetType.Crossing);
			if (this.State == LinkState.DANGLING)
			{
				Link link = null;
				for (int i = 0; i < this.Line.Count; i++)
				{
					Link link2 = this.Line[i];
					if (link2 != this && link2.State == LinkState.DANGLING && link2.HasCrossing)
					{
						link = link2;
					}
				}
				if (link != null)
				{
					bool flag = this.Start.Station != null && this.End.Station != null;
					bool flag2 = link.Start.Station != null && link.End.Station != null;
					if (!flag && !flag2)
					{
						TrackSection crossingSection = this.Line.City.GetCrossingSection(this.FirstTrack, this.LastTrack, false);
						if (crossingSection != null && crossingSection.IsInfinite)
						{
							return true;
						}
					}
					if (!flag2 && flag && num <= 0)
					{
						link.ReleaseCrossing();
						this.ReserveCrossing();
						if (this.HasCrossing)
						{
							return true;
						}
						num = game.AssetDatabase.GetAvailableAssets(AssetType.Crossing);
					}
				}
			}
			return num > 0;
		}
	}

	// Token: 0x06000B8A RID: 2954 RVA: 0x000449B3 File Offset: 0x00042BB3
	public void AddError(LinkError error)
	{
		this.Line.City.LinkErrorSystem.AddError(this, error);
	}

	// Token: 0x170002FF RID: 767
	// (get) Token: 0x06000B8B RID: 2955 RVA: 0x000449CC File Offset: 0x00042BCC
	public bool HasAnyErrors
	{
		get
		{
			return this.Line.City.LinkErrorSystem.HasAnyErrors(this);
		}
	}

	// Token: 0x06000B8C RID: 2956 RVA: 0x000449E4 File Offset: 0x00042BE4
	public bool HasError(Type errorType)
	{
		return this.Line.City.LinkErrorSystem.HasError(this, errorType);
	}

	// Token: 0x06000B8D RID: 2957 RVA: 0x000449FD File Offset: 0x00042BFD
	public LinkError GetError(Type errorType)
	{
		return this.Line.City.LinkErrorSystem.GetError(this, errorType);
	}

	// Token: 0x17000300 RID: 768
	// (get) Token: 0x06000B8E RID: 2958 RVA: 0x00044A16 File Offset: 0x00042C16
	public LinkError GetErrorForUnattachedStation
	{
		get
		{
			return this.Line.City.LinkErrorSystem.GetErrorForUnattachedStation(this);
		}
	}

	// Token: 0x06000B8F RID: 2959 RVA: 0x00044A2E File Offset: 0x00042C2E
	public void RemoveError(Type errorType, Station station = null)
	{
		this.Line.City.LinkErrorSystem.RemoveError(this, errorType, station);
	}

	// Token: 0x06000B90 RID: 2960 RVA: 0x00044A48 File Offset: 0x00042C48
	public void RemoveErrors(Station station)
	{
		this.Line.City.LinkErrorSystem.RemoveErrors(this, station);
	}

	// Token: 0x06000B91 RID: 2961 RVA: 0x00044A61 File Offset: 0x00042C61
	public void RemoveAllErrors()
	{
		this.Line.City.LinkErrorSystem.RemoveAllErrors(this);
	}

	// Token: 0x17000301 RID: 769
	// (get) Token: 0x06000B92 RID: 2962 RVA: 0x00044A79 File Offset: 0x00042C79
	public int Id
	{
		get
		{
			return this.id;
		}
	}

	// Token: 0x17000302 RID: 770
	// (get) Token: 0x06000B93 RID: 2963 RVA: 0x00044A81 File Offset: 0x00042C81
	// (set) Token: 0x06000B94 RID: 2964 RVA: 0x00044A89 File Offset: 0x00042C89
	public LinkType Type
	{
		get
		{
			return this.type;
		}
		set
		{
			if (this.type == value)
			{
				return;
			}
			if (this.State != LinkState.DANGLING)
			{
				global::Metro.Debug.LogWarning("Link: Unable to change link {0} to {1} as it is not dangling.", new object[] { this, value });
				return;
			}
			this.type = value;
		}
	}

	// Token: 0x06000B95 RID: 2965 RVA: 0x00044AC3 File Offset: 0x00042CC3
	public void AddTrain(Train train)
	{
		if (this.trainsOnLink.Contains(train))
		{
			return;
		}
		this.trainsOnLink.Add(train);
	}

	// Token: 0x06000B96 RID: 2966 RVA: 0x00044AE0 File Offset: 0x00042CE0
	public void RemoveTrain(Train train)
	{
		this.trainsOnLink.Remove(train);
	}

	// Token: 0x17000303 RID: 771
	// (get) Token: 0x06000B97 RID: 2967 RVA: 0x00044AEF File Offset: 0x00042CEF
	public bool AreRailcarsOnLink
	{
		get
		{
			return this.railcarsOnLink.Count > 0;
		}
	}

	// Token: 0x06000B98 RID: 2968 RVA: 0x00044AFF File Offset: 0x00042CFF
	public void AddRailcar(Railcar railcar)
	{
		this.railcarsOnLink.Add(railcar);
	}

	// Token: 0x06000B99 RID: 2969 RVA: 0x00044B0D File Offset: 0x00042D0D
	public void RemoveRailcar(Railcar railcar)
	{
		this.railcarsOnLink.Remove(railcar);
	}

	// Token: 0x06000B9A RID: 2970 RVA: 0x00044B1C File Offset: 0x00042D1C
	public bool GetCrossingPosition(out Vector2 crossingPosition)
	{
		if (!this.hasCrossingPosition)
		{
			crossingPosition = Vector2.zero;
			return false;
		}
		crossingPosition = this.crossingPosition;
		return true;
	}

	// Token: 0x06000B9B RID: 2971 RVA: 0x00044B40 File Offset: 0x00042D40
	public bool IsPositionOnCrossing(TrackPosition position)
	{
		for (int i = 0; i < this.crossings.Count; i++)
		{
			if (position.Link == this.crossings[i].Link && Math.Abs(position.LinkDistance - this.crossings[i].LinkDistance) < 30f)
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x17000304 RID: 772
	// (get) Token: 0x06000B9C RID: 2972 RVA: 0x00044BAB File Offset: 0x00042DAB
	public Line Line
	{
		get
		{
			return this.line;
		}
	}

	// Token: 0x17000305 RID: 773
	// (get) Token: 0x06000B9D RID: 2973 RVA: 0x00044BB3 File Offset: 0x00042DB3
	public Color32 Color
	{
		get
		{
			if (this.state == LinkState.MOTHBALLED || this.IsPendingMothball)
			{
				return this.line.MothballedColor;
			}
			return this.line.Color;
		}
	}

	// Token: 0x17000306 RID: 774
	// (get) Token: 0x06000B9E RID: 2974 RVA: 0x00044BDD File Offset: 0x00042DDD
	public Color32 PeepColor
	{
		get
		{
			return this.line.PeepColor;
		}
	}

	// Token: 0x06000B9F RID: 2975 RVA: 0x00044BEC File Offset: 0x00042DEC
	public virtual void UpdateColor(float duration = 0.45f)
	{
		if (this.sprite != null)
		{
			if (this.colorTween != null)
			{
				Go.removeTween(this.colorTween);
				this.colorTween = null;
			}
			if (duration > 0f)
			{
				this.colorTween = this.sprite.TweenToColor(this.Color, duration);
				return;
			}
			this.sprite.Color = this.Color;
		}
	}

	// Token: 0x17000307 RID: 775
	// (get) Token: 0x06000BA0 RID: 2976 RVA: 0x00044C4E File Offset: 0x00042E4E
	// (set) Token: 0x06000BA1 RID: 2977 RVA: 0x00044C58 File Offset: 0x00042E58
	public LinkState State
	{
		get
		{
			return this.state;
		}
		set
		{
			if (this.state != value)
			{
				if (this.state == LinkState.DANGLING)
				{
					this.sprite.Layer = this.Line.City.CityLayer.LineLayer;
					if (!this.Line.City.IsPreview)
					{
						this.sprite.PartitionId = Main.Instance.Scene.DynamicLinePartitionId;
					}
				}
				bool flag = value == LinkState.MOTHBALLED && (this.state & LinkState.LIVE) == (LinkState)0;
				bool flag2 = this.state != LinkState.DANGLING;
				bool flag3 = flag;
				this.state = value;
				LinkStop[] array = this.stops;
				for (int i = 0; i < array.Length; i++)
				{
					array[i].HandleLinkStateChanged(this.state);
				}
				if (flag)
				{
					this.Remove(flag2);
				}
				else if (value == LinkState.MOTHBALLED)
				{
					this.Line.City.DirtyConnectivity();
					this.UpdateColor(0.45f);
					this.sprite.MoveToBack();
					flag3 = !this.IsPendingMothball;
					if (!this.Line.City.IsPreview)
					{
						this.sprite.PartitionId = Main.Instance.Scene.DynamicLinePartitionId;
					}
				}
				else if (value == LinkState.ACTIVE)
				{
					this.Line.City.DirtyConnectivity();
					this.DirtyTracks(null);
					if (!this.Line.City.IsPreview)
					{
						this.sprite.PartitionId = Main.Instance.Scene.StaticLinePartitionId;
					}
				}
				if (flag3 && this.hasCrossing)
				{
					Game game = this.line.City.Game;
					if (game != null)
					{
						game.AssetDatabase.ReleaseAsset(AssetType.Crossing);
					}
				}
				this.Line.City.HandleLinkStateChanged(this, this.state);
			}
		}
	}

	// Token: 0x17000308 RID: 776
	// (get) Token: 0x06000BA2 RID: 2978 RVA: 0x00044E15 File Offset: 0x00043015
	// (set) Token: 0x06000BA3 RID: 2979 RVA: 0x00044E20 File Offset: 0x00043020
	public bool IsPendingMothball
	{
		get
		{
			return this.isPendingMothball;
		}
		set
		{
			if (this.isPendingMothball == value)
			{
				return;
			}
			this.isPendingMothball = value;
			this.UpdateColor(0.45f);
			if (this.isPendingMothball && !this.Line.City.IsPreview)
			{
				this.sprite.PartitionId = Main.Instance.Scene.DynamicLinePartitionId;
			}
			if (this.Line.IsLooping && this.Line.LoopLinkStop.Link == this)
			{
				Terminator terminator = this.Line.GetTerminator(0);
				if (terminator != null)
				{
					terminator.IsPendingMothball = value;
				}
			}
			Game game = this.Line.City.Game;
			if (game != null && this.HasCrossing && this.State != LinkState.MOTHBALLED)
			{
				if (this.isPendingMothball)
				{
					game.AssetDatabase.ReleaseAsset(AssetType.Crossing);
					return;
				}
				game.AssetDatabase.ConsumeAsset(AssetType.Crossing, false);
			}
		}
	}

	// Token: 0x17000309 RID: 777
	// (get) Token: 0x06000BA4 RID: 2980 RVA: 0x00044EFC File Offset: 0x000430FC
	public Link PreviousLink
	{
		get
		{
			if (this.Start.ConnectedStop != null)
			{
				return this.Start.ConnectedStop.Link;
			}
			return null;
		}
	}

	// Token: 0x1700030A RID: 778
	// (get) Token: 0x06000BA5 RID: 2981 RVA: 0x00044F20 File Offset: 0x00043120
	public Link FirstLink
	{
		get
		{
			Station loopStation = this.Line.LoopStation;
			Link link = this;
			Link link2 = link.PreviousLink;
			while ((loopStation == null || link.Start.Station != loopStation) && link2 != null && link2.Start.Station != null)
			{
				link = link2;
				link2 = link2.PreviousLink;
			}
			return link;
		}
	}

	// Token: 0x1700030B RID: 779
	// (get) Token: 0x06000BA6 RID: 2982 RVA: 0x00044F6F File Offset: 0x0004316F
	public Link NextLink
	{
		get
		{
			if (this.End.ConnectedStop != null)
			{
				return this.End.ConnectedStop.Link;
			}
			return null;
		}
	}

	// Token: 0x1700030C RID: 780
	// (get) Token: 0x06000BA7 RID: 2983 RVA: 0x00044F90 File Offset: 0x00043190
	public Link LastLink
	{
		get
		{
			Station loopStation = this.Line.LoopStation;
			Link link = this;
			Link link2 = link.NextLink;
			while ((loopStation != null || link.End.Station != loopStation) && link2 != null && link2.End.Station != null)
			{
				link = link2;
				link2 = link2.NextLink;
			}
			return link;
		}
	}

	// Token: 0x1700030D RID: 781
	// (get) Token: 0x06000BA8 RID: 2984 RVA: 0x00044FDF File Offset: 0x000431DF
	public Track FirstTrack
	{
		get
		{
			if (this.tracks.Count == 0)
			{
				return null;
			}
			return this.tracks[0];
		}
	}

	// Token: 0x1700030E RID: 782
	// (get) Token: 0x06000BA9 RID: 2985 RVA: 0x00044FFC File Offset: 0x000431FC
	public Track LastTrack
	{
		get
		{
			if (this.tracks.Count == 0)
			{
				return null;
			}
			return this.tracks[this.tracks.Count - 1];
		}
	}

	// Token: 0x1700030F RID: 783
	// (get) Token: 0x06000BAA RID: 2986 RVA: 0x00045025 File Offset: 0x00043225
	public float Length
	{
		get
		{
			return this.length;
		}
	}

	// Token: 0x17000310 RID: 784
	// (get) Token: 0x06000BAB RID: 2987 RVA: 0x00045030 File Offset: 0x00043230
	public float Distance
	{
		get
		{
			return (this.Start.Position - this.End.Position).magnitude;
		}
	}

	// Token: 0x17000311 RID: 785
	// (get) Token: 0x06000BAC RID: 2988 RVA: 0x00045060 File Offset: 0x00043260
	public bool IsStraight
	{
		get
		{
			return this.Start.Direction == Direction.Opposite(this.End.Direction);
		}
	}

	// Token: 0x06000BAD RID: 2989 RVA: 0x0004507F File Offset: 0x0004327F
	public LinkStop GetStop(int stopIndex)
	{
		return this.stops[stopIndex];
	}

	// Token: 0x06000BAE RID: 2990 RVA: 0x0004508C File Offset: 0x0004328C
	public LinkStop GetStop(Station station)
	{
		for (int i = 0; i < 2; i++)
		{
			if (this.stops[i].Station == station)
			{
				return this.stops[i];
			}
		}
		return null;
	}

	// Token: 0x17000312 RID: 786
	// (get) Token: 0x06000BAF RID: 2991 RVA: 0x000450BF File Offset: 0x000432BF
	public LinkStop Start
	{
		get
		{
			return this.stops[0];
		}
	}

	// Token: 0x17000313 RID: 787
	// (get) Token: 0x06000BB0 RID: 2992 RVA: 0x000450C9 File Offset: 0x000432C9
	public LinkStop End
	{
		get
		{
			return this.stops[1];
		}
	}

	// Token: 0x17000314 RID: 788
	// (get) Token: 0x06000BB1 RID: 2993 RVA: 0x000450D3 File Offset: 0x000432D3
	public LinkFootprint Footprint
	{
		get
		{
			if (this.footprintDirty)
			{
				this.footprint.Update(this);
			}
			return this.footprint;
		}
	}

	// Token: 0x17000315 RID: 789
	// (get) Token: 0x06000BB2 RID: 2994 RVA: 0x000450EF File Offset: 0x000432EF
	public bool IsReversed
	{
		get
		{
			return this.state == LinkState.DANGLING && this.End.Station != null;
		}
	}

	// Token: 0x17000316 RID: 790
	// (get) Token: 0x06000BB3 RID: 2995 RVA: 0x0004510A File Offset: 0x0004330A
	public bool IsValid
	{
		get
		{
			return this.errors.Count == 0;
		}
	}

	// Token: 0x17000317 RID: 791
	// (set) Token: 0x06000BB4 RID: 2996 RVA: 0x0004511A File Offset: 0x0004331A
	public bool IsVisible
	{
		set
		{
			if (this.sprite == null)
			{
				return;
			}
			this.sprite.isVisible = value;
		}
	}

	// Token: 0x06000BB5 RID: 2997 RVA: 0x00045131 File Offset: 0x00043331
	public void HandleStopStationChanged(LinkStop stop)
	{
		if (this.State == LinkState.DANGLING && this.Start.Station != null && this.End.Station != null)
		{
			this.State = LinkState.PENDING;
		}
		this.DirtyTracks(stop);
		this.footprintDirty = true;
	}

	// Token: 0x06000BB6 RID: 2998 RVA: 0x0004516B File Offset: 0x0004336B
	public void HandleStopPositionChanged(LinkStop stop)
	{
		this.DirtyTracks(stop);
		this.footprintDirty = true;
	}

	// Token: 0x06000BB7 RID: 2999 RVA: 0x0004516B File Offset: 0x0004336B
	public void HandleStopPlatformChanged(LinkStop stop)
	{
		this.DirtyTracks(stop);
		this.footprintDirty = true;
	}

	// Token: 0x06000BB8 RID: 3000 RVA: 0x0004516B File Offset: 0x0004336B
	public void HandleStopDirectionChanged(LinkStop stop)
	{
		this.DirtyTracks(stop);
		this.footprintDirty = true;
	}

	// Token: 0x06000BB9 RID: 3001 RVA: 0x0004517B File Offset: 0x0004337B
	public virtual void HandleStopConnectionChanged(LinkStop stop)
	{
		this.DirtyTracks(stop);
	}

	// Token: 0x06000BBA RID: 3002 RVA: 0x00045184 File Offset: 0x00043384
	public virtual void OnMessageShow()
	{
		this.sprite.PartitionId = Main.Instance.Scene.TipTargetPartitionId;
		for (int i = 0; i < 2; i++)
		{
			LinkStop stop = this.GetStop(i);
			if (stop != null && stop.Station != null)
			{
				if (this.stationsWhenAnchoringMessage == null)
				{
					this.stationsWhenAnchoringMessage = new List<Station>();
				}
				this.stationsWhenAnchoringMessage.Add(stop.Station);
				stop.Station.OnMessageShow();
			}
		}
	}

	// Token: 0x06000BBB RID: 3003 RVA: 0x000451FC File Offset: 0x000433FC
	public virtual void OnMessageHide()
	{
		this.sprite.PartitionId = Main.Instance.Scene.StaticLinePartitionId;
		if (this.stationsWhenAnchoringMessage != null)
		{
			foreach (Station station in this.stationsWhenAnchoringMessage)
			{
				station.OnMessageHide();
			}
			this.stationsWhenAnchoringMessage.Clear();
		}
	}

	// Token: 0x06000BBC RID: 3004 RVA: 0x0004527C File Offset: 0x0004347C
	public bool ConsumeAssets(bool snap)
	{
		Game game = this.Line.City.Game;
		if (game == null)
		{
			return false;
		}
		AssetDatabase assetDatabase = game.AssetDatabase;
		return this.State == LinkState.MOTHBALLED || !this.hasCrossing || assetDatabase.ConsumeAsset(AssetType.Crossing, snap);
	}

	// Token: 0x06000BBD RID: 3005 RVA: 0x000452C4 File Offset: 0x000434C4
	public LinkArchive CreateArchive()
	{
		if (this.State == LinkState.DANGLING || this.State == LinkState.PENDING)
		{
			return null;
		}
		LinkArchive linkArchive = new LinkArchive();
		linkArchive.Id = this.Id;
		linkArchive.Type = this.Type;
		linkArchive.State = this.State;
		linkArchive.HasCrossing = this.hasCrossing;
		for (int i = 0; i < 2; i++)
		{
			LinkStop stop = this.GetStop(i);
			LinkStopArchive linkStopArchive = new LinkStopArchive();
			linkStopArchive.StationId = stop.Station.Id;
			linkStopArchive.Configuration = stop.Configuration;
			if (stop.Connection != null)
			{
				linkStopArchive.ConnectedLinkId = stop.ConnectedStop.Link.Id;
			}
			linkArchive.SetStop(i, linkStopArchive);
		}
		return linkArchive;
	}

	// Token: 0x06000BBE RID: 3006 RVA: 0x0004537C File Offset: 0x0004357C
	public override string ToString()
	{
		string text = "-1";
		if (this.Start.Connection != null)
		{
			Link link = this.Start.Connection.GetOtherStop(this.Start).Link;
			text = string.Format("{0}", link.Id);
		}
		string text2 = "-1";
		if (this.End.Connection != null)
		{
			Link link2 = this.End.Connection.GetOtherStop(this.End).Link;
			text2 = string.Format("{0}", link2.id);
		}
		return string.Format("[Link: Id={0}, Start={1}, End={2}, State={3}, Prev={4}, Next={5}]", new object[]
		{
			this.id,
			this.Start.Position,
			this.End.Position,
			this.State,
			text,
			text2
		});
	}

	// Token: 0x06000BBF RID: 3007 RVA: 0x0004546D File Offset: 0x0004366D
	public void DirtyTracks()
	{
		this.tracksDirty = true;
	}

	// Token: 0x06000BC0 RID: 3008 RVA: 0x00045478 File Offset: 0x00043678
	private void DirtyTracks(LinkStop dirtyStop)
	{
		this.tracksDirty = true;
		for (int i = 0; i < 2; i++)
		{
			if (this.stops[i].ConnectedStop != null)
			{
				this.stops[i].ConnectedStop.Link.tracksDirty = true;
			}
			for (int j = 0; j < this.stops[i].InboundConnectionCount; j++)
			{
				this.stops[i].GetInboundConnection(j).GetOtherStop(this.stops[i]).Link.tracksDirty = true;
			}
		}
	}

	// Token: 0x06000BC1 RID: 3009 RVA: 0x00045500 File Offset: 0x00043700
	protected virtual void GenerateTracks()
	{
		for (int i = 0; i < this.tracks.Count; i++)
		{
			this.tracks[i].Remove();
		}
		this.tracks.Clear();
		if (!this.stops[0].IsPositionInitialized || !this.stops[1].IsPositionInitialized)
		{
			return;
		}
		if (Mathf.Approximately(this.Distance, 0f))
		{
			global::Metro.Debug.Assert(this.State == LinkState.DANGLING);
			this.sprite.Clear();
			this.spriteDirty = false;
			return;
		}
		List<Vector2> list = new List<Vector2>();
		if (this.Start.Direction == Direction.Opposite(this.End.Direction))
		{
			list.Add(this.Start.PlatformPosition);
			list.Add(this.End.PlatformPosition);
		}
		else
		{
			Vector2 vector = this.End.PlatformPosition - this.Start.PlatformPosition;
			Vector2 vector2 = Direction.ToVector(this.Start.Direction);
			Vector2 vector3;
			if (Direction.FromVector(vector) == this.Start.Direction)
			{
				vector3 = vector2.GetTangent();
			}
			else
			{
				vector3 = -Direction.ToVector(Direction.Opposite(this.End.Direction)).GetTangent();
			}
			float num = Vector2.Dot(vector3, vector);
			int num2 = -Math.Sign(num);
			num = Mathf.Abs(num);
			float num3 = 24f;
			if (this.Start.Station != null && this.End.Station != null)
			{
				num3 += (float)((num2 == 1) ? this.Start.Platform : this.End.Platform) * Line.LineWidth;
			}
			float num4 = Mathf.Cos(0.3926991f) * 24f;
			if (num < num4)
			{
				num3 *= num / num4;
			}
			float num5 = Mathf.Tan(0.3926991f) * num3;
			Vector2 vector4 = this.Footprint.Corner - vector2 * num5 - Direction.ToVector(this.Start.Direction).GetTangent() * num3 * (float)num2;
			float num6 = Direction.ToRadians(Direction.Rotate(this.Start.Direction, 2 * num2));
			float num7 = Direction.ToRadians(Direction.Rotate(this.End.Direction, -2 * num2));
			float radianDelta = RXMath.GetRadianDelta(num6, num7);
			list.Add(this.Start.PlatformPosition);
			if (num3 > 1f)
			{
				int num8 = Constants.CIRCLE_RESOLUTION / 8;
				for (int j = 0; j <= num8; j++)
				{
					float num9 = (float)j / (float)num8;
					float num10 = num6 + radianDelta * num9;
					list.Add(new Vector2(vector4.x + Mathf.Cos(num10) * num3, vector4.y + Mathf.Sin(num10) * num3));
				}
			}
			list.Add(this.End.PlatformPosition);
		}
		if (list.Count < 2)
		{
			global::Metro.Debug.Assert(false);
			return;
		}
		if (this.Start.Connection != null)
		{
			this.Start.Connection.SetWeld(this.Start, LineSegment.Null);
		}
		if (this.End.Connection != null)
		{
			this.End.Connection.SetWeld(this.End, LineSegment.Null);
		}
		float num11 = this.Start.WeldRadius;
		float num12 = this.End.WeldRadius;
		if (num11 + num12 > 0f && (list[0] - list[list.Count - 1]).sqrMagnitude < (num11 + num12) * (num11 + num12))
		{
			if (num11 > 0f)
			{
				Vector2 vector5 = list[0] - list[1];
				vector5.Normalize();
				this.Start.Connection.SetWeld(this.Start, new LineSegment(list[0], list[0] + vector5 * num11 * 0.5f));
				num11 = 0f;
			}
			if (num12 > 0f)
			{
				Vector2 vector6 = list[list.Count - 1] - list[list.Count - 2];
				vector6.Normalize();
				this.End.Connection.SetWeld(this.End, new LineSegment(list[list.Count - 1], list[list.Count - 1] + vector6 * num12 * 0.5f));
				num12 = 0f;
			}
		}
		Circle? circle = null;
		if (num11 > 0f)
		{
			circle = new Circle?(new Circle(list[0], num11));
		}
		Circle? circle2 = null;
		if (num12 > 0f)
		{
			circle2 = new Circle?(new Circle(list[list.Count - 1], num12));
		}
		Vector2 vector7 = list[0];
		int k = 1;
		while (k < list.Count)
		{
			Vector2 vector8 = list[k];
			if (circle == null)
			{
				goto IL_058C;
			}
			LineSegment lineSegment = new LineSegment(vector7, vector8);
			Geometry.CircleLineIntersection circleLineIntersection = Geometry.TryCircleLineSegmentIntersection(circle.Value, lineSegment);
			if (circleLineIntersection.count > 0)
			{
				vector7 = circleLineIntersection.GetIntersection(0);
				this.Start.Connection.SetWeld(this.Start, new LineSegment(circleLineIntersection.GetIntersection(0), circleLineIntersection.GetIntersection(0) + lineSegment.Direction * -num11 * 0.5f));
				circle = null;
				goto IL_058C;
			}
			vector7 = vector8;
			IL_0648:
			k++;
			continue;
			IL_058C:
			if (circle2 != null)
			{
				LineSegment lineSegment2 = new LineSegment(vector7, list[k]);
				Geometry.CircleLineIntersection circleLineIntersection2 = Geometry.TryCircleLineSegmentIntersection(circle2.Value, lineSegment2);
				if (circleLineIntersection2.count > 0)
				{
					this.tracks.Add(new Track(this, vector7, circleLineIntersection2.GetIntersection(0), false));
					this.End.Connection.SetWeld(this.End, new LineSegment(circleLineIntersection2.GetIntersection(0), circleLineIntersection2.GetIntersection(0) + lineSegment2.Direction * num12 * 0.5f));
					break;
				}
			}
			this.tracks.Add(new Track(this, vector7, vector8, false));
			vector7 = list[k];
			goto IL_0648;
		}
		for (int l = 0; l < 2; l++)
		{
			LinkStop linkStop;
			float num13;
			int num14;
			if (l == 0)
			{
				linkStop = this.Start;
				num13 = num11;
				num14 = -1;
			}
			else
			{
				linkStop = this.End;
				num13 = num12;
				num14 = 1;
			}
			for (int m = 0; m < linkStop.InboundConnectionCount; m++)
			{
				LinkConnection inboundConnection = linkStop.GetInboundConnection(m);
				inboundConnection.SetWeld(linkStop, LineSegment.Null);
				float weldRadius = inboundConnection.WeldRadius;
				global::Metro.Debug.Assert(weldRadius >= num13);
				if (weldRadius != 0f)
				{
					if (weldRadius == num13)
					{
						inboundConnection.SetWeld(linkStop, linkStop.Connection.GetWeld(linkStop));
					}
					else
					{
						Circle circle3 = new Circle(linkStop.PlatformPosition, weldRadius);
						for (int n = 0; n < this.tracks.Count; n++)
						{
							Track track = this.tracks[n];
							Geometry.CircleLineIntersection circleLineIntersection3 = Geometry.TryCircleLineSegmentIntersection(circle3, track.Line);
							if (circleLineIntersection3.count > 0)
							{
								float num15 = track.Line.GetParametricCoordinate(circleLineIntersection3.GetIntersection(0));
								Vector2 vector9;
								if (Mathf.Approximately(num15, 0f))
								{
									vector9 = track.Line.Start;
								}
								else if (Mathf.Approximately(num15, 1f) && n < this.tracks.Count - 1)
								{
									vector9 = track.Line.End;
									track = this.tracks[n + 1];
								}
								else
								{
									num15 = Mathf.Min(num15, 0.99f);
									this.tracks.RemoveAt(n);
									vector9 = circleLineIntersection3.GetIntersection(0);
									this.tracks.Insert(n, new Track(this, track.Line.Start, vector9, false));
									this.tracks.Insert(n + 1, new Track(this, vector9, track.Line.End, false));
									track = this.tracks[n + 1];
								}
								inboundConnection.SetWeld(linkStop, new LineSegment(vector9, vector9 + track.Line.Direction * weldRadius * (float)num14 * 0.5f));
								break;
							}
						}
					}
				}
			}
		}
		if (this.tracks.Count == 0)
		{
			global::Metro.Debug.Assert(false);
			return;
		}
		this.tracksDirty = false;
		this.spriteDirty = true;
		this.UpdateCrossings();
	}

	// Token: 0x06000BC2 RID: 3010 RVA: 0x00045DEC File Offset: 0x00043FEC
	private void WeldTracks()
	{
		int num = 0;
		int num2 = 0;
		if (this.Start.Connection != null)
		{
			Spline weldSpline = this.Start.Connection.GetWeldSpline(this.Start.ConnectedStop);
			if (weldSpline != null)
			{
				float num3 = 0.5f;
				int num4 = 5;
				if (!this.Start.Connection.IsReciprocal)
				{
					num4 = 9;
					num = (this.Start.Connection.IsContinuous ? (num4 / 2) : 0);
					num3 = 0f;
				}
				Vector2 vector = weldSpline.GetPointAt(num3);
				for (int i = 1; i < num4; i++)
				{
					float num5 = (float)i / 8f + num3;
					Vector2 pointAt = weldSpline.GetPointAt(num5);
					this.tracks.Insert(i - 1, new Track(this, vector, pointAt, true));
					vector = pointAt;
				}
			}
		}
		if (this.End.Connection != null)
		{
			Spline weldSpline2 = this.End.Connection.GetWeldSpline(this.End);
			if (weldSpline2 != null)
			{
				int num6 = 5;
				if (!this.End.Connection.IsReciprocal)
				{
					num6 = 9;
					num2 = (this.End.Connection.IsContinuous ? (num6 / 2) : 0);
				}
				Vector2 vector2 = weldSpline2.GetPointAt(0f);
				for (int j = 1; j < num6; j++)
				{
					float num7 = (float)j / 8f;
					Vector2 pointAt2 = weldSpline2.GetPointAt(num7);
					this.tracks.Add(new Track(this, vector2, pointAt2, true));
					vector2 = pointAt2;
				}
			}
		}
		if (num < this.tracks.Count)
		{
			this.tracks[num].Start = this.Start;
			if (num > 0)
			{
				this.tracks[num - 1].End = this.Start;
			}
		}
		if (num2 < this.tracks.Count)
		{
			this.tracks[this.tracks.Count - (num2 + 1)].End = this.End;
			if (num2 > 0)
			{
				this.tracks[this.tracks.Count - num2].Start = this.End;
			}
		}
	}

	// Token: 0x06000BC3 RID: 3011 RVA: 0x0004600C File Offset: 0x0004420C
	protected virtual void GenerateGeo(bool generateTunnels = true)
	{
		this.length = 0f;
		for (int i = 0; i < this.tracks.Count; i++)
		{
			if (i > 0)
			{
				this.tracks[i].PreviousTrack = this.tracks[i - 1];
			}
			if (i < this.tracks.Count - 1)
			{
				this.tracks[i].NextTrack = this.tracks[i + 1];
			}
			this.length += this.tracks[i].Length;
		}
		this.sprite.Clear();
		this.hasCrossingPosition = false;
		if (this.State == LinkState.DANGLING && this.Distance < 30f)
		{
			FPath fpath = new FPath(2, false);
			fpath.SetPoint(0, this.FirstTrack.Line.Start);
			fpath.SetPoint(1, this.LastTrack.Line.End);
			this.sprite.AddPath(fpath, true, false, false);
		}
		else
		{
			bool flag = this.Start.Station == null;
			List<TrackSection> list = (generateTunnels ? this.GenerateTrackSections() : null);
			if (list != null)
			{
				bool flag2 = true;
				bool flag3 = this.HasError(NoCrossing.Type);
				for (int j = 0; j < list.Count; j++)
				{
					TrackSection trackSection = list[j];
					TrackPosition startTrackPosition = trackSection.StartTrackPosition;
					TrackPosition endTrackPosition = trackSection.EndTrackPosition;
					if (trackSection.Length > 0f)
					{
						if (trackSection.IsCrossing)
						{
							this.hasCrossingPosition = true;
							this.crossingPosition = trackSection.Center;
						}
						FPath fpath2 = new FPath(false);
						fpath2.AddPoint(startTrackPosition.Position);
						for (Track track = startTrackPosition.Track; track != endTrackPosition.Track; track = ((!flag) ? track.NextTrack : track.PreviousTrack))
						{
							Vector2 vector = ((!flag) ? track.Line.End : track.Line.Start);
							if (fpath2.GetPoint(fpath2.count - 1) != vector)
							{
								fpath2.AddPoint(vector);
							}
						}
						if (fpath2.GetPoint(fpath2.count - 1) != endTrackPosition.Position)
						{
							fpath2.AddPoint(endTrackPosition.Position);
						}
						if (flag3 && trackSection.IsCrossing)
						{
							flag2 = false;
						}
						if (fpath2.count > 1)
						{
							this.sprite.AddPath(fpath2, trackSection.IsValid && flag2 && this.Line.Index >= 0, trackSection.IsCrossing, trackSection.IsNearUnconnectedStation);
						}
					}
				}
			}
			else
			{
				FPath fpath3 = new FPath(this.tracks.Count + 1, false);
				fpath3.SetPoint(0, this.FirstTrack.Line.Start);
				for (int k = 0; k < this.tracks.Count; k++)
				{
					fpath3.SetPoint(k + 1, this.tracks[k].Line.End);
				}
				this.sprite.AddPath(fpath3, this.Line.Index >= 0, false, false);
			}
		}
		this.spriteDirty = false;
	}

	// Token: 0x06000BC4 RID: 3012 RVA: 0x00046364 File Offset: 0x00044564
	private List<TrackSection> GenerateTrackSections()
	{
		List<TrackSection> list = null;
		bool flag = this.Start.Station == null;
		TrackSection crossingSection = this.Line.City.GetCrossingSection(this.FirstTrack, this.LastTrack, flag);
		List<TrackSection> list2 = ((this.State != LinkState.DANGLING) ? this.Line.City.GetAmbiguousSections(this.FirstTrack, this.LastTrack, flag) : null);
		List<TrackSection> list3 = null;
		if (crossingSection != null)
		{
			list3 = new List<TrackSection>();
			list3.Add(crossingSection);
		}
		if (list3 == null && list2 == null)
		{
			return null;
		}
		List<TrackSection> list4;
		if (list3 != null && list2 == null)
		{
			list4 = list3;
		}
		else if (list3 == null && list2 != null)
		{
			list4 = list2;
		}
		else
		{
			list4 = TrackSection.Merge(list3, list2, flag);
		}
		if (list4 != null)
		{
			list = new List<TrackSection>();
			TrackPosition trackPosition = (flag ? new TrackPosition(this.LastTrack, this.LastTrack.Length) : new TrackPosition(this.FirstTrack, 0f));
			if (list4[0].StartTrackPosition != trackPosition)
			{
				list.Add(new TrackSection
				{
					StartTrackPosition = trackPosition,
					EndTrackPosition = list4[0].StartTrackPosition
				});
			}
			for (int i = 0; i < list4.Count; i++)
			{
				TrackSection trackSection = list4[i];
				if (trackSection.IsInfinite)
				{
					trackSection.EndTrackPosition = (flag ? new TrackPosition(this.FirstTrack, 0f) : new TrackPosition(this.LastTrack, this.LastTrack.Length));
					list.Add(trackSection);
				}
				else
				{
					list.Add(trackSection);
					TrackSection trackSection2 = ((i + 1 < list4.Count) ? list4[i + 1] : null);
					if (trackSection2 == null || trackSection.EndTrackPosition != trackSection2.StartTrackPosition)
					{
						list.Add(new TrackSection
						{
							StartTrackPosition = trackSection.EndTrackPosition,
							EndTrackPosition = ((trackSection2 != null) ? trackSection2.StartTrackPosition : (flag ? new TrackPosition(this.FirstTrack, 0f) : new TrackPosition(this.LastTrack, this.LastTrack.Length)))
						});
					}
				}
			}
		}
		return list;
	}

	// Token: 0x06000BC5 RID: 3013 RVA: 0x00046598 File Offset: 0x00044798
	protected Link(Line line, LinkType type, LinkState state, int id, int partitionId)
	{
		this.footprint = new LinkFootprint(this);
		this.line = line;
		this.type = type;
		this.state = state;
		this.id = id;
		this.stops[0] = new LinkStop(this, 0);
		this.stops[1] = new LinkStop(this, 1);
		this.sprite = new LinkSprite((state == LinkState.DANGLING) ? this.line.City.CityLayer.DanglingLineLayer : this.line.City.CityLayer.LineLayer, this.Line.Theme, partitionId, line.City.IsPreview ? line.City.Definition.Order : (-1), this.Line.City.Layer);
		this.sprite.Color = this.Color;
	}

	// Token: 0x04000652 RID: 1618
	private Line line;

	// Token: 0x04000653 RID: 1619
	private LinkType type;

	// Token: 0x04000654 RID: 1620
	private LinkState state;

	// Token: 0x04000655 RID: 1621
	private bool isPendingMothball;

	// Token: 0x04000656 RID: 1622
	private LinkStop[] stops = new LinkStop[2];

	// Token: 0x04000657 RID: 1623
	private List<Track> tracks = new List<Track>();

	// Token: 0x04000658 RID: 1624
	private bool tracksDirty;

	// Token: 0x04000659 RID: 1625
	private float length;

	// Token: 0x0400065A RID: 1626
	private LinkFootprint footprint;

	// Token: 0x0400065B RID: 1627
	private bool footprintDirty;

	// Token: 0x0400065C RID: 1628
	protected LinkSprite sprite;

	// Token: 0x0400065D RID: 1629
	private GoTween colorTween;

	// Token: 0x0400065E RID: 1630
	private bool spriteDirty;

	// Token: 0x0400065F RID: 1631
	private List<Train> trainsOnLink = new List<Train>(8);

	// Token: 0x04000660 RID: 1632
	private List<Railcar> railcarsOnLink = new List<Railcar>(32);

	// Token: 0x04000661 RID: 1633
	private bool hasCrossing;

	// Token: 0x04000662 RID: 1634
	private bool hasCrossingPosition;

	// Token: 0x04000663 RID: 1635
	private Vector2 crossingPosition;

	// Token: 0x04000664 RID: 1636
	private List<TrackPosition> crossings = new List<TrackPosition>();

	// Token: 0x04000665 RID: 1637
	private List<LinkError> errors = new List<LinkError>();

	// Token: 0x04000666 RID: 1638
	private List<Station> stationsWhenAnchoringMessage;

	// Token: 0x04000667 RID: 1639
	private int id;
}
