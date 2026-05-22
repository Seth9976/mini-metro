using System;
using Metro;
using UI;
using UnityEngine;

// Token: 0x0200019D RID: 413
public class AssetBuilder
{
	// Token: 0x06001226 RID: 4646 RVA: 0x00068564 File Offset: 0x00066764
	public AssetBuilder(Game game)
	{
		this.game = game;
		this.iconContainer = new FContainer();
		this.iconContainer.alpha = (int)AssetBuilder.ASSET_ICON_ALPHA;
		this.game.City.CityLayer.AssetLayer.AddChild(this.iconContainer);
		this.IsEnabled = true;
	}

	// Token: 0x06001227 RID: 4647 RVA: 0x000685C0 File Offset: 0x000667C0
	public void HandleGameCityChanged()
	{
		this.game.City.CityLayer.AssetLayer.AddChild(this.iconContainer);
	}

	// Token: 0x06001228 RID: 4648 RVA: 0x000685E4 File Offset: 0x000667E4
	public void LateUpdate()
	{
		if (this.IsBuilding)
		{
			this.UpdateAssetPosition();
			float num = this.iconContainer.rotation;
			if (this.asset.Line != null)
			{
				bool flag = this.trackPosition.Track == null;
				this.trackPosition = this.asset.Line.GetPositionAtPoint(this.iconContainer.GetPosition());
				TrackCursor trackCursor = new TrackCursor(this.trackPosition, LineDirection.FORWARDS);
				Vector2 position = trackCursor.Move(-15f, DirectedTrack.Null, true).Position;
				Vector2 position2 = trackCursor.Move(30f, DirectedTrack.Null, true).Position;
				Vector2 vector = position - position2;
				num = Mathf.Atan2(vector.x, vector.y) * 57.29578f;
				float num2 = this.trackPosition.LinkDistance / this.trackPosition.Link.Length;
				if (flag)
				{
					this.trackDirection = ((num2 >= 0.5f) ? LineDirection.FORWARDS : LineDirection.BACKWARDS);
					num = ((this.trackDirection == LineDirection.FORWARDS) ? num : (num + 180f));
					this.isTweeningRotation = true;
				}
				else if (Asset.IsLocomotive(this.asset.Type))
				{
					if (this.trackDirection == LineDirection.FORWARDS)
					{
						if (num2 < 0.4f)
						{
							this.trackDirection = LineDirection.BACKWARDS;
							this.isTweeningRotation = true;
						}
					}
					else if (num2 > 0.6f)
					{
						this.trackDirection = LineDirection.FORWARDS;
						this.isTweeningRotation = true;
					}
					if (this.trackDirection == LineDirection.BACKWARDS)
					{
						num += 180f;
					}
				}
			}
			else
			{
				num = 0f;
				if (this.trackPosition.Track != null)
				{
					this.isTweeningRotation = true;
					this.trackPosition.Track = null;
				}
			}
			if (this.isTweeningRotation)
			{
				float degreeDelta = RXMath.GetDegreeDelta(this.iconContainer.rotation, num);
				if (Mathf.Abs(degreeDelta) < 5f)
				{
					this.iconContainer.rotation = num;
					this.isTweeningRotation = false;
				}
				else
				{
					this.iconContainer.rotation = this.iconContainer.rotation + degreeDelta * 0.25f;
				}
			}
			else
			{
				this.iconContainer.rotation = num;
			}
			if (this.asset.Type == AssetType.Carriage)
			{
				if (this.asset.Line == null)
				{
					if (this.closestTrain != null)
					{
						this.closestTrain.IsSelected = false;
						this.closestTrain = null;
						return;
					}
				}
				else
				{
					Train train = this.asset.Line.GetClosestTrain(this.trackPosition, (this.existingAsset != null) ? this.existingAsset.Train : null);
					if (train != this.closestTrain)
					{
						if (this.closestTrain != null)
						{
							this.closestTrain.IsSelected = false;
						}
						this.closestTrain = train;
						if (this.closestTrain != null)
						{
							this.closestTrain.IsSelected = true;
						}
					}
				}
			}
		}
	}

	// Token: 0x06001229 RID: 4649 RVA: 0x00068890 File Offset: 0x00066A90
	public Asset NewAsset(AssetType type, int capacity, Vector2 touchPosition, Railcar existingAsset = null)
	{
		global::Metro.Debug.Log("AssetBuilder: NewAsset({0}, {1}, {2}, {3})", new object[] { type, capacity, touchPosition, existingAsset });
		if (this.game.LineBuilder.IsBuilding)
		{
			global::Metro.Debug.Log(" ... cancelled! (LineBuilder)");
			return null;
		}
		if (!this.IsEnabled)
		{
			return null;
		}
		if (this.game.IsScreenChangeScheduled)
		{
			global::Metro.Debug.Log(" ... cancelled! (Game.IsScreenChangeScheduled)");
			return null;
		}
		this.game.HasTouchOffset = true;
		this.ReleaseAsset();
		if (existingAsset == null)
		{
			this.asset = this.game.AssetDatabase.GetAsset(type);
			if (this.asset == null)
			{
				return null;
			}
			AssetButton button = this.game.HudScreen.AssetPanel.GetButton(type);
			if (button != null)
			{
				button.IsAssetReserved = true;
			}
		}
		else
		{
			this.asset = new Asset(type, existingAsset);
			this.existingAsset = existingAsset;
			this.existingAsset.State = RailcarState.MOTHBALLED;
		}
		this.game.HudScreen.AssetPanel.DeselectAllLines();
		Color32 color = global::UI.Constants.DARK_GREY.GetColor(this.game.City.Theme);
		FNode fnode;
		if (type == AssetType.Interchange)
		{
			fnode = GeoFactory.Instance.GetStationPreviewSprite(color, StationType.CIRCLE, Main.Instance.Scene.AssetPartitionId, 1);
		}
		else
		{
			fnode = GeoFactory.Instance.GetRailcarSprite(color, type, capacity, Asset.IsLocomotive(type), Main.Instance.Scene.AssetPartitionId, 1);
		}
		if ((Main.Instance.DeviceTraits & DeviceTraits.Tablet) == DeviceTraits.Tablet)
		{
			fnode.scale = 2.5f;
		}
		else if ((Main.Instance.DeviceTraits & DeviceTraits.Phone) == DeviceTraits.Phone)
		{
			fnode.scale = 4f;
		}
		this.iconContainer.AddChild(fnode);
		this.iconContainer.ScaleIn(0.65f, 0f);
		this.iconContainer.rotation = 0f;
		this.isTweeningRotation = false;
		if (this.game.HasTouchOffset)
		{
			touchPosition += this.game.TouchOffset;
		}
		this.HandleTouchMove(touchPosition);
		AudioSystem.Instance.ScheduleEvent(AudioEvent.CreateAssetEvent(AudioSystem.Instance.DspTime, AudioEventType.AssetDragged, this.game.City, type, existingAsset, null, null));
		Platform.Instance.PrepareHapticEngine();
		return this.asset;
	}

	// Token: 0x0600122A RID: 4650 RVA: 0x00068AD8 File Offset: 0x00066CD8
	public void ApplyAsset(Vector2 position)
	{
		global::Metro.Debug.Log("AssetBuilder: ApplyAsset({0})", new object[] { position });
		if (this.asset == null)
		{
			global::Metro.Debug.Log(" ... null asset.");
			return;
		}
		if (!this.IsEnabled)
		{
			return;
		}
		bool flag = true;
		if (this.asset.Type == AssetType.Carriage)
		{
			if (this.closestTrain != null && !this.game.CurrentAchievementPassesIfAssetAdded(AssetType.Carriage, this.closestTrain.Id, this.trackPosition.Position))
			{
				flag = false;
			}
		}
		else if (this.asset.Type == AssetType.Locomotive)
		{
			if (this.asset.Line != null && !this.game.CurrentAchievementPassesIfAssetAdded(AssetType.Locomotive, this.asset.Line.Index, this.trackPosition.Position))
			{
				flag = false;
			}
			if (this.asset.Line != null && this.asset.Railcar != null && !this.game.CurrentAchievementPassesIfCarriagesAddedToLine(this.asset.Line, this.asset.Railcar.Train.RailcarCount - 1, this.trackPosition.Position))
			{
				flag = false;
			}
		}
		if (flag && this.existingAsset != null && Asset.IsLocomotive(this.asset.Type) && this.trackPosition.Track != null)
		{
			DirectedLink link = this.existingAsset.Train.Link;
			DirectedLink nextLink = link.NextLink;
			if (nextLink.IsNull)
			{
				nextLink = new DirectedLink(link);
				nextLink.Reverse();
			}
			if (link.Link == this.trackPosition.Link && link.Direction == this.trackDirection)
			{
				global::Metro.Debug.Log(" ... cancelled, moved to existing link.");
				flag = false;
			}
			else if (nextLink.Link == this.trackPosition.Link && nextLink.Direction == this.trackDirection)
			{
				global::Metro.Debug.Log(" ... cancelled, moved to next link.");
				flag = false;
			}
		}
		if (flag)
		{
			if (this.errorLine != null && this.game.City.Definition.IsUgc && !this.game.City.Definition.AllowedTrains[this.errorLine.Index].Contains(this.asset.Type))
			{
				this.game.TipSystem.HandleCustomAssetNotAllowed(this.asset.Type);
			}
			if (Asset.IsLocomotive(this.asset.Type) && this.errorLine != null)
			{
				global::Metro.Debug.Log(" ... cancelled, capacity exceeded.");
				if (this.errorLine.ActiveTrainCount >= this.errorLine.MaxLocomotivesPerLine())
				{
					if (this.errorLine.MaxLocomotivesPerLine() == this.game.MaxLocomotivesPerRoute)
					{
						this.game.TipSystem.HandleLineCapacityExceeded();
					}
					else
					{
						this.game.TipSystem.HandleCustomLineCapacityExceeded(this.errorLine.Index);
					}
				}
				else if (this.game.City.Definition.IsUgc)
				{
					if (!this.game.City.Definition.CanEditTrains[this.errorLine.Index])
					{
						this.game.TipSystem.HandleAttemptEditPermanentLineTrains();
					}
					else if (!this.game.City.Definition.AllowedTrains[this.errorLine.Index].Contains(this.asset.Type))
					{
						this.game.TipSystem.HandleCustomAssetNotAllowed(this.asset.Type);
					}
				}
				else
				{
					this.game.TipSystem.HandleLineCarriageCapacityExceeded();
				}
			}
			if (this.asset.Type == AssetType.Carriage && this.errorLine != null)
			{
				if (this.game.City.Definition.IsUgc)
				{
					if (!this.game.City.Definition.CanEditTrains[this.errorLine.Index])
					{
						this.game.TipSystem.HandleAttemptEditPermanentLineTrains();
					}
					else if (!this.game.City.Definition.AllowedTrains[this.errorLine.Index].Contains(this.asset.Type))
					{
						this.game.TipSystem.HandleCustomAssetNotAllowed(this.asset.Type);
					}
					else
					{
						this.game.TipSystem.HandleLineCarriageCapacityExceeded();
					}
				}
				else
				{
					this.game.TipSystem.HandleLineCarriageCapacityExceeded();
				}
			}
			if (this.asset.Apply(new TrackPosition?(this.trackPosition), this.trackDirection, this.existingAsset))
			{
				global::Metro.Debug.Log(" ... success!");
				this.game.HandleAssetApplied(this.existingAsset == null);
			}
			else
			{
				global::Metro.Debug.Log(" ... cancelled, failed to apply asset.");
				flag = false;
			}
		}
		if (!flag)
		{
			if (this.existingAsset != null)
			{
				global::Metro.Debug.Log(" ... restoring original railcar.");
				this.existingAsset.State = RailcarState.ACTIVE;
			}
			else
			{
				AssetButton button = this.game.HudScreen.AssetPanel.GetButton(this.asset.Type);
				if (button != null)
				{
					button.IsAssetReserved = false;
				}
			}
			AudioSystem.Instance.ScheduleEvent(AudioEvent.CreateAssetEvent(AudioSystem.Instance.DspTime, AudioEventType.AssetReleased, this.game.City, this.asset.Type, this.existingAsset, null, null));
		}
		this.game.OnAssetApplied(this.asset.Type);
		this.asset = null;
		this.existingAsset = null;
		this.iconContainer.RemoveAllChildren();
		this.game.HasTouchOffset = false;
	}

	// Token: 0x0600122B RID: 4651 RVA: 0x00069084 File Offset: 0x00067284
	public void ReleaseAsset()
	{
		global::Metro.Debug.Log("AssetBuilder: ReleaseAsset()");
		if (this.asset == null)
		{
			global::Metro.Debug.Log(" ... null asset.");
			return;
		}
		AudioSystem.Instance.ScheduleEvent(AudioEvent.CreateAssetEvent(AudioSystem.Instance.DspTime, AudioEventType.AssetReleased, this.game.City, this.asset.Type, this.existingAsset, null, null));
		AssetButton button = this.game.HudScreen.AssetPanel.GetButton(this.asset.Type);
		if (button != null)
		{
			button.IsAssetReserved = false;
		}
		this.asset.Release();
		this.asset = null;
		this.game.HasTouchOffset = false;
		if (this.existingAsset != null)
		{
			this.existingAsset.State = RailcarState.ACTIVE;
			this.existingAsset = null;
		}
		this.iconContainer.RemoveAllChildren();
	}

	// Token: 0x0600122C RID: 4652 RVA: 0x0006915C File Offset: 0x0006735C
	public void HandleTouchMove(Vector2 position)
	{
		if (!this.IsBuilding || !this.IsEnabled)
		{
			return;
		}
		this.assetPosition = position;
		if (this.lastFramePreparedHaptic < Time.timeSinceLevelLoad - 1f)
		{
			Platform.Instance.PrepareHapticEngine();
			this.lastFramePreparedHaptic = Time.timeSinceLevelLoad;
		}
	}

	// Token: 0x0600122D RID: 4653 RVA: 0x000691AC File Offset: 0x000673AC
	public void HandleTouchEnded(Vector2 touchPosition)
	{
		if (!this.IsBuilding || !this.IsEnabled)
		{
			return;
		}
		if (this.asset.Line != null)
		{
			this.asset.Line.IsSelected = false;
		}
		this.ApplyAsset(this.game.City.CityLayer.GlobalToLocal(touchPosition));
		this.errorLine = null;
		if (this.closestTrain != null)
		{
			this.closestTrain.IsSelected = false;
		}
	}

	// Token: 0x0600122E RID: 4654 RVA: 0x00069220 File Offset: 0x00067420
	public void HandleTouchCanceled()
	{
		if (!this.IsBuilding || !this.IsEnabled)
		{
			return;
		}
		if (this.asset.Station != null)
		{
			this.asset.Station.HandleTouchOut(this.game, Vector2.zero);
		}
		if (this.asset.Line != null)
		{
			this.asset.Line.IsSelected = false;
		}
		this.ReleaseAsset();
		this.errorLine = null;
		if (this.closestTrain != null)
		{
			this.closestTrain.IsSelected = false;
		}
	}

	// Token: 0x0600122F RID: 4655 RVA: 0x000692A8 File Offset: 0x000674A8
	public void HandleLineTouchOver(Line line)
	{
		if (!this.IsBuilding || !this.IsEnabled)
		{
			return;
		}
		if (this.asset.CanBeAppliedToLine(line))
		{
			this.asset.Line = line;
			this.SetIconColor(this.game.City.Theme.GetLineColor(line.Index, false));
			line.IsSelected = true;
			AudioSystem.Instance.ScheduleEvent(AudioEvent.CreateAssetEvent(AudioSystem.Instance.DspTime, AudioEventType.AssetOver, this.game.City, this.asset.Type, null, line, null));
			Platform.Instance.TriggerHapticEvent(Platform.HapticEventType.AssetHover);
			return;
		}
		this.errorLine = line;
	}

	// Token: 0x06001230 RID: 4656 RVA: 0x00069354 File Offset: 0x00067554
	public void HandleLineTouchOut(Line line)
	{
		if (!this.IsBuilding || !this.IsEnabled)
		{
			return;
		}
		if (this.asset.Line == line)
		{
			AudioSystem.Instance.ScheduleEvent(AudioEvent.CreateAssetEvent(AudioSystem.Instance.DspTime, AudioEventType.AssetOut, this.game.City, this.asset.Type, null, line, null));
			this.asset.Line = null;
			this.SetIconColor(global::UI.Constants.DARK_GREY.GetColor(this.game.City.Theme));
			line.IsSelected = false;
		}
		this.errorLine = null;
	}

	// Token: 0x06001231 RID: 4657 RVA: 0x000693F4 File Offset: 0x000675F4
	public void HandleStationTouchOver(Station station)
	{
		if (!this.IsBuilding || !this.IsEnabled)
		{
			return;
		}
		if (this.asset.CanBeAppliedToStation(station))
		{
			this.asset.Station = station;
			station.OnInterchangeTouchOver();
			AudioSystem.Instance.ScheduleEvent(AudioEvent.CreateAssetEvent(AudioSystem.Instance.DspTime, AudioEventType.AssetOver, this.game.City, this.asset.Type, null, null, station));
			Platform.Instance.TriggerHapticEvent(Platform.HapticEventType.AssetHover);
		}
	}

	// Token: 0x06001232 RID: 4658 RVA: 0x00069478 File Offset: 0x00067678
	public void HandleStationTouchOut(Station station)
	{
		if (!this.IsBuilding || !this.IsEnabled)
		{
			return;
		}
		if (this.asset.Station == station)
		{
			AudioSystem.Instance.ScheduleEvent(AudioEvent.CreateAssetEvent(AudioSystem.Instance.DspTime, AudioEventType.AssetOut, this.game.City, this.asset.Type, null, null, station));
			this.asset.Station = null;
			station.OnInterchangeTouchOut();
		}
	}

	// Token: 0x06001233 RID: 4659 RVA: 0x000694EE File Offset: 0x000676EE
	public void HandleGameOver()
	{
		this.HandleTouchCanceled();
	}

	// Token: 0x17000528 RID: 1320
	// (get) Token: 0x06001234 RID: 4660 RVA: 0x000694F6 File Offset: 0x000676F6
	public bool IsBuilding
	{
		get
		{
			return this.asset != null;
		}
	}

	// Token: 0x17000529 RID: 1321
	// (get) Token: 0x06001235 RID: 4661 RVA: 0x00069501 File Offset: 0x00067701
	// (set) Token: 0x06001236 RID: 4662 RVA: 0x00069509 File Offset: 0x00067709
	public bool IsEnabled { get; set; }

	// Token: 0x1700052A RID: 1322
	// (get) Token: 0x06001237 RID: 4663 RVA: 0x00069512 File Offset: 0x00067712
	public int TouchableType
	{
		get
		{
			if (this.asset == null)
			{
				return 15;
			}
			return this.asset.TouchableType;
		}
	}

	// Token: 0x1700052B RID: 1323
	// (get) Token: 0x06001238 RID: 4664 RVA: 0x0006952A File Offset: 0x0006772A
	public bool FavourSelectedLine
	{
		get
		{
			return this.TouchableType != 2;
		}
	}

	// Token: 0x06001239 RID: 4665 RVA: 0x00069538 File Offset: 0x00067738
	private void SetIconColor(Color32 color)
	{
		if (this.iconContainer != null)
		{
			for (int i = 0; i < this.iconContainer.GetChildCount(); i++)
			{
				FNode childAt = this.iconContainer.GetChildAt(i);
				Go.killAllTweensWithTarget(childAt);
				Go.to(childAt, 0.25f, new GoTweenConfig().color32Prop("color", color, false).setEaseType(GoEaseType.Linear));
			}
		}
	}

	// Token: 0x0600123A RID: 4666 RVA: 0x00069598 File Offset: 0x00067798
	private void UpdateAssetPosition()
	{
		Vector2 vector = this.game.City.CityLayer.AssetLayer.GlobalToLocal(this.assetPosition);
		this.iconContainer.SetPosition(vector);
	}

	// Token: 0x04000A87 RID: 2695
	private Game game;

	// Token: 0x04000A88 RID: 2696
	private Asset asset;

	// Token: 0x04000A89 RID: 2697
	private Railcar existingAsset;

	// Token: 0x04000A8A RID: 2698
	private Vector2 assetPosition;

	// Token: 0x04000A8B RID: 2699
	private TrackPosition trackPosition;

	// Token: 0x04000A8C RID: 2700
	private LineDirection trackDirection;

	// Token: 0x04000A8D RID: 2701
	private Train closestTrain;

	// Token: 0x04000A8E RID: 2702
	private FContainer iconContainer;

	// Token: 0x04000A8F RID: 2703
	private bool isTweeningRotation;

	// Token: 0x04000A90 RID: 2704
	private Line errorLine;

	// Token: 0x04000A91 RID: 2705
	private float lastFramePreparedHaptic;

	// Token: 0x04000A92 RID: 2706
	private static byte ASSET_ICON_ALPHA = 155;
}
