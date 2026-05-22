using System;
using System.Collections.Generic;
using Metro;
using UnityEngine;

// Token: 0x02000257 RID: 599
public class MenuCity : IGameModeListener
{
	// Token: 0x17000717 RID: 1815
	// (get) Token: 0x06001A13 RID: 6675 RVA: 0x000AE8B2 File Offset: 0x000ACAB2
	public bool HasGame
	{
		get
		{
			return this.game != null;
		}
	}

	// Token: 0x06001A14 RID: 6676 RVA: 0x000AE8C0 File Offset: 0x000ACAC0
	public MenuCity(Menu menu)
	{
		this.menu = menu;
		this.city = new City(CityDatabase.Instance["menu"], null, 0, false, true);
		this.city.StartAudio(menu, true);
		this.city.Start(false);
		Futile.instance.camera.backgroundColor = this.city.Theme.BackgroundColor;
		this.layer = new GameLayer();
		this.city.CityLayer.container = this.layer;
	}

	// Token: 0x06001A15 RID: 6677 RVA: 0x000AE988 File Offset: 0x000ACB88
	public void Start()
	{
		if (Main.IsMobile)
		{
			Line line = this.AddLine("home.north", new LinkStopConfiguration(CardinalDirection.SOUTHEAST, 0), "flair.circle", new LinkStopConfiguration(CardinalDirection.NORTH, -1));
			this.AddLink(line, new LinkStopConfiguration(CardinalDirection.SOUTH, 1), "home.east", new LinkStopConfiguration(CardinalDirection.NORTHWEST, -1));
			this.AddLink(line, new LinkStopConfiguration(CardinalDirection.SOUTHEAST, 1), "city.classic", new LinkStopConfiguration(CardinalDirection.NORTHWEST, 0));
			this.GenerateCityButtonLocations(line);
			line.Start(LineDirection.FORWARDS, null, true, true, false);
			line.ApplyAsset(AssetType.Locomotive, new TrackPosition?(new TrackPosition(line[0].FirstTrack, 0f)), LineDirection.FORWARDS, null, false, false, false);
			line.ApplyAsset(AssetType.Locomotive, new TrackPosition?(new TrackPosition(line[3].LastTrack, line[3].LastTrack.Length * 0.1f)), LineDirection.BACKWARDS, null, false, false, false);
			this.namedLines[MenuLine.CITY] = line;
			line = this.AddLine("flair.far-north", new LinkStopConfiguration(CardinalDirection.SOUTH, 1), "flair.north", new LinkStopConfiguration(CardinalDirection.NORTHWEST, -1));
			this.AddLink(line, new LinkStopConfiguration(CardinalDirection.SOUTHEAST, 1), "flair.circle", new LinkStopConfiguration(CardinalDirection.NORTH, 1));
			this.AddLink(line, new LinkStopConfiguration(CardinalDirection.SOUTH, -1), "flair.southeast", new LinkStopConfiguration(CardinalDirection.NORTHWEST, 0));
			line.Start(LineDirection.FORWARDS, null, true, true, false);
			line.ApplyAsset(AssetType.Locomotive, null, LineDirection.BACKWARDS, null, false, false, false);
			line.ApplyAsset(AssetType.Locomotive, null, LineDirection.FORWARDS, null, false, false, false);
			this.namedLines[MenuLine.SECOND_MODE] = line;
			line = this.AddLine("options.farwest", new LinkStopConfiguration(CardinalDirection.NORTHEAST, 0), "options.west", new LinkStopConfiguration(CardinalDirection.WEST, 0));
			this.AddLink(line, new LinkStopConfiguration(CardinalDirection.EAST, 0), "options.circle", new LinkStopConfiguration(CardinalDirection.NORTHWEST, 0));
			this.AddLink(line, new LinkStopConfiguration(CardinalDirection.SOUTH, 0), "options.south", new LinkStopConfiguration(CardinalDirection.NORTHEAST, 0));
			line.Start(LineDirection.FORWARDS, null, true, true, false);
			line.ApplyAsset(AssetType.Locomotive, null, LineDirection.BACKWARDS, null, false, false, false);
			this.namedLines[MenuLine.THIRD_MODE] = line;
			line = this.AddLine("home.north", new LinkStopConfiguration(CardinalDirection.SOUTHWEST, 0), "options.west", new LinkStopConfiguration(CardinalDirection.EAST, 1));
			this.AddLink(line, new LinkStopConfiguration(CardinalDirection.WEST, -1), "options.farwest", new LinkStopConfiguration(CardinalDirection.NORTHEAST, 1));
			line.Start(LineDirection.FORWARDS, null, true, true, false);
			line.ApplyAsset(AssetType.Locomotive, null, LineDirection.BACKWARDS, null, false, false, false);
			line = this.AddLine("flair.east", new LinkStopConfiguration(CardinalDirection.SOUTHWEST, 0), "flair.circle", new LinkStopConfiguration(CardinalDirection.NORTH, 0));
			this.AddLink(line, new LinkStopConfiguration(CardinalDirection.SOUTH, 0), "home.east", new LinkStopConfiguration(CardinalDirection.NORTHWEST, 0));
			this.AddLink(line, new LinkStopConfiguration(CardinalDirection.SOUTHEAST, 0), "flair.terminus", new LinkStopConfiguration(CardinalDirection.WEST, 0));
			line.Start(LineDirection.FORWARDS, null, true, true, false);
			line.ApplyAsset(AssetType.Locomotive, null, LineDirection.BACKWARDS, null, false, false, false);
			line.ApplyAsset(AssetType.Locomotive, null, LineDirection.FORWARDS, null, false, false, false);
			line = this.AddLine("flair.far-north", new LinkStopConfiguration(CardinalDirection.SOUTH, 0), "flair.north", new LinkStopConfiguration(CardinalDirection.NORTHWEST, 0));
			this.AddLink(line, new LinkStopConfiguration(CardinalDirection.SOUTHEAST, 0), "city.profiles", new LinkStopConfiguration(CardinalDirection.NORTHWEST, 0));
			this.GenerateProfileCityButtonLocations(line);
			line.Start(LineDirection.FORWARDS, null, true, true, false);
			line.ApplyAsset(AssetType.Locomotive, null, LineDirection.BACKWARDS, null, false, false, false);
			line.SetColorIndex(this.city.Theme.LineCount - 2, false);
			line = this.AddLine("mode.onscreen", new LinkStopConfiguration(CardinalDirection.WEST, 0), "mode.offscreen", new LinkStopConfiguration(CardinalDirection.EAST, 0));
			line.TerminatorLengthScale = 0.7f;
			line.Start(LineDirection.FORWARDS, null, true, true, false);
			this.namedLines[MenuLine.MODE] = line;
		}
		else
		{
			Line line2 = this.AddLine("home.north", new LinkStopConfiguration(CardinalDirection.SOUTHEAST, 0), "home.circle", new LinkStopConfiguration(CardinalDirection.NORTH, 0));
			this.AddLink(line2, new LinkStopConfiguration(CardinalDirection.SOUTH, 0), "home.east", new LinkStopConfiguration(CardinalDirection.NORTHWEST, -1));
			this.AddLink(line2, new LinkStopConfiguration(CardinalDirection.SOUTHEAST, 1), "city.classic", new LinkStopConfiguration(CardinalDirection.NORTHWEST, 0));
			this.GenerateCityButtonLocations(line2);
			line2.Start(LineDirection.FORWARDS, null, true, true, false);
			line2.ApplyAsset(AssetType.Locomotive, new TrackPosition?(new TrackPosition(line2[0].FirstTrack, 0f)), LineDirection.FORWARDS, null, false, false, false);
			line2.ApplyAsset(AssetType.Locomotive, new TrackPosition?(new TrackPosition(line2[3].LastTrack, line2[3].LastTrack.Length * 0.1f)), LineDirection.BACKWARDS, null, false, false, false);
			this.namedLines[MenuLine.CITY] = line2;
			line2 = this.AddLine("flair.north", new LinkStopConfiguration(CardinalDirection.SOUTHEAST, 0), "flair.circle", new LinkStopConfiguration(CardinalDirection.NORTH, 0));
			this.AddLink(line2, new LinkStopConfiguration(CardinalDirection.SOUTH, 0), "home.east", new LinkStopConfiguration(CardinalDirection.NORTHWEST, 1));
			this.AddLink(line2, new LinkStopConfiguration(CardinalDirection.SOUTHEAST, -1), "flair.southeast", new LinkStopConfiguration(CardinalDirection.NORTH, 0));
			this.AddLink(line2, new LinkStopConfiguration(CardinalDirection.WEST, 0), "flair.south", new LinkStopConfiguration(CardinalDirection.NORTHEAST, 0));
			line2.Start(LineDirection.FORWARDS, null, true, true, false);
			line2.ApplyAsset(AssetType.Locomotive, null, LineDirection.BACKWARDS, null, false, false, false);
			line2.ApplyAsset(AssetType.Locomotive, null, LineDirection.FORWARDS, null, false, false, false);
			this.namedLines[MenuLine.SECOND_MODE] = line2;
			line2 = this.AddLine("options.farwest", new LinkStopConfiguration(CardinalDirection.NORTHEAST, 0), "options.west", new LinkStopConfiguration(CardinalDirection.WEST, 0));
			this.AddLink(line2, new LinkStopConfiguration(CardinalDirection.EAST, 0), "options.circle", new LinkStopConfiguration(CardinalDirection.NORTHWEST, 0));
			this.AddLink(line2, new LinkStopConfiguration(CardinalDirection.SOUTH, 0), "options.south", new LinkStopConfiguration(CardinalDirection.NORTHEAST, 0));
			line2.Start(LineDirection.FORWARDS, null, true, true, false);
			line2.ApplyAsset(AssetType.Locomotive, null, LineDirection.BACKWARDS, null, false, false, false);
			this.namedLines[MenuLine.THIRD_MODE] = line2;
			line2 = this.AddLine("home.north", new LinkStopConfiguration(CardinalDirection.SOUTH, 0), "options.west", new LinkStopConfiguration(CardinalDirection.NORTHEAST, 0));
			this.AddLink(line2, new LinkStopConfiguration(CardinalDirection.WEST, -1), "options.farwest", new LinkStopConfiguration(CardinalDirection.NORTHEAST, 1));
			line2.Start(LineDirection.FORWARDS, null, true, true, false);
			line2.ApplyAsset(AssetType.Locomotive, null, LineDirection.BACKWARDS, null, false, false, false);
			line2 = this.AddLine("flair.east", new LinkStopConfiguration(CardinalDirection.SOUTHWEST, 0), "flair.circle", new LinkStopConfiguration(CardinalDirection.NORTH, -1));
			this.AddLink(line2, new LinkStopConfiguration(CardinalDirection.SOUTH, 1), "home.east", new LinkStopConfiguration(CardinalDirection.NORTHWEST, 0));
			this.AddLink(line2, new LinkStopConfiguration(CardinalDirection.SOUTHEAST, 0), "flair.terminus", new LinkStopConfiguration(CardinalDirection.WEST, 0));
			line2.Start(LineDirection.FORWARDS, null, true, true, false);
			line2.ApplyAsset(AssetType.Locomotive, null, LineDirection.BACKWARDS, null, false, false, false);
			line2.ApplyAsset(AssetType.Locomotive, null, LineDirection.FORWARDS, null, false, false, false);
			line2 = this.AddLine("flair.terminus", new LinkStopConfiguration(CardinalDirection.SOUTHEAST, 0), "city.ugc", new LinkStopConfiguration(CardinalDirection.NORTHWEST, 0));
			this.GenerateUgcCityButtonLocations(line2);
			this.namedLines[MenuLine.UGCCITY] = line2;
			line2.Start(LineDirection.FORWARDS, null, true, true, false);
			line2.ApplyAsset(AssetType.Locomotive, null, LineDirection.BACKWARDS, null, false, false, false);
			line2 = this.AddLine("flair.north", new LinkStopConfiguration(CardinalDirection.SOUTHEAST, -1), "city.profiles", new LinkStopConfiguration(CardinalDirection.NORTHWEST, 0));
			this.GenerateProfileCityButtonLocations(line2);
			line2.Start(LineDirection.FORWARDS, null, true, true, false);
			line2.ApplyAsset(AssetType.Locomotive, null, LineDirection.BACKWARDS, null, false, false, false);
			line2.SetColorIndex(this.city.Theme.LineCount - 2, false);
			line2 = this.AddLine("mode.onscreen", new LinkStopConfiguration(CardinalDirection.WEST, 0), "mode.offscreen", new LinkStopConfiguration(CardinalDirection.EAST, 0));
			line2.Start(LineDirection.FORWARDS, null, true, true, false);
			this.namedLines[MenuLine.MODE] = line2;
		}
		for (int i = 0; i < this.city.LineCount; i++)
		{
			Line line3 = this.city.GetLine(i);
			for (int j = 0; j < line3.TrainCount; j++)
			{
				Train train = line3.GetTrain(j);
				AudioSystem.Instance.ScheduleEvent(AudioEvent.CreateRailcarEvent(AudioSystem.Instance.DspTime, AudioEventType.TrainDeparts, train.Locomotive, null, false));
			}
		}
		Profile.Instance.AddGameModeListener(this);
		this.UpdateLineColors(Profile.Instance.GameMode, false);
		this.city.CityLayer.IsTransformingStage = true;
	}

	// Token: 0x06001A16 RID: 6678 RVA: 0x000AF19C File Offset: 0x000AD39C
	public void Release()
	{
		this.city.Release();
		this.layer.Release(true);
	}

	// Token: 0x06001A17 RID: 6679 RVA: 0x000AF1B5 File Offset: 0x000AD3B5
	public void Pulse(TimeInterval time)
	{
		this.city.Pulse(time);
	}

	// Token: 0x06001A18 RID: 6680 RVA: 0x000AF1C4 File Offset: 0x000AD3C4
	public bool StartTransition(string transitionId, bool reverse, Vector2 targetPosition, float targetRotation, float targetScale)
	{
		TransitionDefinition transitionDefinition = this.city.Definition.GetTransition(transitionId);
		if (transitionDefinition == null)
		{
			return false;
		}
		this.transition = new Transition(transitionDefinition.Path, reverse, this.Position, targetPosition, 0f, 0f, transitionDefinition.Duration, transitionDefinition.RotationDuration, false);
		this.transition.RotationStart = this.Rotation;
		this.transition.RotationEnd = targetRotation;
		this.transition.ScaleStart = this.Scale;
		this.transition.ScaleEnd = targetScale;
		AudioSystem.Instance.ScheduleEvent(AudioEvent.CreateUIEvent(UIEventType.Transition, null, null, this.transition.Duration, GameScreen.None, false));
		return true;
	}

	// Token: 0x06001A19 RID: 6681 RVA: 0x000AF278 File Offset: 0x000AD478
	public void SkipTransition()
	{
		if (this.transition != null)
		{
			this.transition.Skip();
			this.Position = this.transition.Position;
			this.Rotation = this.transition.Rotation;
			this.Scale = this.transition.Scale;
			if (this.game != null)
			{
				this.game.City.Fade = this.transition.Fade;
			}
			this.CompleteTransition();
		}
	}

	// Token: 0x06001A1A RID: 6682 RVA: 0x000AF2F4 File Offset: 0x000AD4F4
	public bool TransitionToGame(MenuOption fromOption, Game game)
	{
		bool flag = false;
		string text = null;
		Scenario scenario = game.Scenario;
		if (scenario != null)
		{
			text = string.Format("{0}-{1}", fromOption.ToString().ToLower(), scenario.Definition.Id);
			if (this.City.Definition.GetTransition(text) == null)
			{
				text = null;
			}
			else
			{
				flag = fromOption == MenuOption.Loading;
			}
		}
		if (text == null)
		{
			text = string.Format("{0}-game", fromOption.ToString().ToLower());
		}
		TransitionDefinition transitionDefinition = game.City.Definition.GetTransition(string.Format("{0}-game", fromOption.ToString().ToLower()));
		if (transitionDefinition == null)
		{
			transitionDefinition = game.City.Definition.GetTransition("menu-game");
		}
		if (transitionDefinition == null)
		{
			return false;
		}
		this.game = game;
		MenuCity.TransitionPath transitionPath = this.GenerateGameTransitionPath(text, transitionDefinition.Path, this.game.City, !flag);
		FPath path = transitionPath.Path;
		if (fromOption == MenuOption.Loading && Main.AspectRatioDelta < 1f)
		{
			Vector2 point = path.GetPoint(0);
			for (int i = 1; i < path.count; i++)
			{
				Vector2 vector = path.GetPoint(i) - point;
				Vector2 vector2 = point + vector / Main.AspectRatioDelta;
				path.SetPoint(i, vector2);
			}
		}
		Vector2 vector3 = this.Position + (path.GetPoint(path.count - 1) - path.GetPoint(0));
		if (this.game.City.Definition.FadeDuration <= 0f)
		{
			float num = 1.2f / game.City.CityLayer.scale;
			num = Mathf.Lerp(num, 1f, 0.5f);
			vector3 *= num;
		}
		this.transition = new Transition(path, false, this.Position, vector3, this.game.City.Definition.FadeOffset, this.game.City.Definition.FadeDuration, 4f, 0.66f, this.game.Mode == GameMode.SANDBOX);
		this.transition.RotationStart = this.Rotation;
		this.transition.RotationEnd = transitionPath.CityRotation;
		this.transition.ScaleStart = this.Scale;
		this.transition.ScaleEnd = (flag ? this.Scale : (1f / Main.Instance.AspectScale));
		this.game.HudScreen.Frame.IsLocked = true;
		this.game.City.IsInTransition = true;
		this.game.Layer.SetPosition(vector3);
		this.city.CityLayer.MenuLayer.AddChild(this.game.Layer);
		this.game.Layer.rotation = -transitionPath.CityRotation;
		if (flag)
		{
			this.game.Layer.scale = 1f / (this.Scale * Main.Instance.AspectScale);
			this.game.City.AreObstaclesVisible = false;
			this.city.CityLayer.TrainLayer.isVisible = false;
			this.city.CityLayer.LineLayer.isVisible = false;
			this.city.CityLayer.TerminatorLayer.isVisible = false;
			this.city.CityLayer.StationLayer.isVisible = false;
			this.city.CityLayer.DynamicStationLayer.isVisible = false;
			this.transition.Duration = 1.2f;
			this.isUpdatingGame = true;
		}
		if (this.game.City.Definition.FadeDuration > 0f)
		{
			this.game.City.Fade = 0f;
		}
		Main.Instance.PostFx.HandleThemeChanged(this.game.City.Theme, true);
		AudioSystem.Instance.ScheduleEvent(AudioEvent.CreateUIEvent(UIEventType.Transition, null, null, this.transition.Duration, GameScreen.None, false));
		this.city.FadeOutAudio();
		return true;
	}

	// Token: 0x06001A1B RID: 6683 RVA: 0x000AF734 File Offset: 0x000AD934
	public bool StartTransition(string transitionId, Game game)
	{
		TransitionDefinition transitionDefinition;
		if (game.Screen == GameScreen.Pause)
		{
			transitionDefinition = game.City.Definition.GetTransition("menu-pause");
		}
		else
		{
			transitionDefinition = game.City.Definition.GetTransition("game-menu");
			if (transitionDefinition == null)
			{
				transitionDefinition = game.City.Definition.GetTransition("menu-game");
			}
		}
		if (transitionDefinition == null)
		{
			return false;
		}
		MenuCity.TransitionPath transitionPath = this.GenerateGameTransitionPath(transitionId, transitionDefinition.Path, game.City, true);
		if (transitionPath.Path == null)
		{
			return false;
		}
		FPath path = transitionPath.Path;
		Vector2 vector = this.Position + (path.GetPoint(path.count - 1) - path.GetPoint(0));
		float num = 1f;
		if (game.City.CityLayer.scale < 1f)
		{
			num = game.City.CityLayer.scale;
			game.City.CityLayer.scale = 1f;
			game.City.CityLayer.SetPosition(game.City.CityLayer.GetPosition() / num);
		}
		this.game = game;
		this.game.City.IsInTransition = true;
		this.game.Layer.SetPosition(vector);
		this.city.CityLayer.MenuLayer.AddChild(this.game.Layer);
		this.game.Layer.rotation = -this.game.City.CityLayer.rotation - transitionPath.CityRotation;
		this.transition = new Transition(path, true, vector, this.Position, this.game.City.Definition.FadeOffset, this.game.City.Definition.FadeDuration, 4f, 0.66f, false);
		this.transition.RotationStart = -this.game.Layer.rotation;
		this.transition.RotationEnd = this.Rotation;
		this.transition.ScaleStart = num / Main.Instance.AspectScale;
		this.transition.ScaleEnd = this.Scale;
		AudioSystem.Instance.ScheduleEvent(AudioEvent.CreateUIEvent(UIEventType.Transition, null, null, this.transition.Duration, GameScreen.None, false));
		return true;
	}

	// Token: 0x06001A1C RID: 6684 RVA: 0x000AF989 File Offset: 0x000ADB89
	public Line GetLine(MenuLine line)
	{
		if (!this.namedLines.ContainsKey(line))
		{
			return null;
		}
		return this.namedLines[line];
	}

	// Token: 0x06001A1D RID: 6685 RVA: 0x000AF9A7 File Offset: 0x000ADBA7
	public List<Vector2> GetCityButtonLocations()
	{
		return this.cityButtonLocations;
	}

	// Token: 0x06001A1E RID: 6686 RVA: 0x000AF9AF File Offset: 0x000ADBAF
	public List<Vector2> GetUgcCityButtonLocations()
	{
		return this.ugcCityButtonLocations;
	}

	// Token: 0x06001A1F RID: 6687 RVA: 0x000AF9B7 File Offset: 0x000ADBB7
	public List<Vector2> GetProfileCityButtonLocations()
	{
		return this.profileCityButtonLocations;
	}

	// Token: 0x06001A20 RID: 6688 RVA: 0x000AF9C0 File Offset: 0x000ADBC0
	public void Update(TimeInterval time)
	{
		if (this.transition != null)
		{
			this.transition.Update(time);
			this.Position = this.transition.Position;
			this.Rotation = this.transition.Rotation;
			this.Scale = this.transition.Scale;
			if (this.game != null)
			{
				this.game.City.Fade = this.transition.Fade;
			}
			if (this.transition.IsComplete)
			{
				this.CompleteTransition();
			}
		}
		float num = time.Scale.ScaleTime(AudioSystem.Instance.PulseLatency);
		this.city.ScheduleAudioEvents(num);
		this.city.Update(time);
		if (this.isUpdatingGame)
		{
			this.game.Update(time.UnsyncedDelta);
		}
	}

	// Token: 0x06001A21 RID: 6689 RVA: 0x000AFA94 File Offset: 0x000ADC94
	private void CompleteTransition()
	{
		this.transition = null;
		if (this.game == null || this.game.IsOver)
		{
			this.menu.HandleTransitionCompleted();
		}
		if (this.game != null)
		{
			if (!this.game.IsOver)
			{
				Main.Instance.StartGame(this.game);
			}
			else
			{
				this.game.Release();
			}
			this.game = null;
			this.isUpdatingGame = false;
		}
	}

	// Token: 0x17000718 RID: 1816
	// (get) Token: 0x06001A22 RID: 6690 RVA: 0x000AFB08 File Offset: 0x000ADD08
	public GameLayer GameLayer
	{
		get
		{
			return this.layer;
		}
	}

	// Token: 0x17000719 RID: 1817
	// (get) Token: 0x06001A23 RID: 6691 RVA: 0x000AFB10 File Offset: 0x000ADD10
	public City City
	{
		get
		{
			return this.city;
		}
	}

	// Token: 0x1700071A RID: 1818
	// (get) Token: 0x06001A24 RID: 6692 RVA: 0x000AFB18 File Offset: 0x000ADD18
	public CityLayer CityLayer
	{
		get
		{
			return this.city.CityLayer;
		}
	}

	// Token: 0x1700071B RID: 1819
	// (get) Token: 0x06001A25 RID: 6693 RVA: 0x000AFB25 File Offset: 0x000ADD25
	// (set) Token: 0x06001A26 RID: 6694 RVA: 0x000AFB2D File Offset: 0x000ADD2D
	public Vector2 Position
	{
		get
		{
			return this.position;
		}
		set
		{
			if (this.position == value)
			{
				return;
			}
			this.position = value;
			this.UpdateTransform();
		}
	}

	// Token: 0x1700071C RID: 1820
	// (get) Token: 0x06001A27 RID: 6695 RVA: 0x000AFB4B File Offset: 0x000ADD4B
	// (set) Token: 0x06001A28 RID: 6696 RVA: 0x000AFB5D File Offset: 0x000ADD5D
	public float Rotation
	{
		get
		{
			return this.city.CityLayer.rotation;
		}
		set
		{
			if (this.city.CityLayer.rotation == value)
			{
				return;
			}
			this.city.CityLayer.rotation = value;
			this.UpdateTransform();
		}
	}

	// Token: 0x1700071D RID: 1821
	// (get) Token: 0x06001A29 RID: 6697 RVA: 0x000AFB8A File Offset: 0x000ADD8A
	// (set) Token: 0x06001A2A RID: 6698 RVA: 0x000AFB92 File Offset: 0x000ADD92
	public float Scale
	{
		get
		{
			return this.scale;
		}
		set
		{
			if (this.scale == value)
			{
				return;
			}
			this.scale = value;
			this.city.CityLayer.SetScale(this.scale);
			this.UpdateTransform();
		}
	}

	// Token: 0x06001A2B RID: 6699 RVA: 0x000AFBC4 File Offset: 0x000ADDC4
	public Station GetHostStation(MenuOption option)
	{
		string text;
		if (option != MenuOption.City)
		{
			if (option != MenuOption.UgcCity)
			{
				if (option != MenuOption.SelectProfile)
				{
					return null;
				}
				text = "flair.north";
			}
			else
			{
				text = "city.ugc";
			}
		}
		else
		{
			text = "city.classic";
		}
		return this.city.GetStationByTag(text);
	}

	// Token: 0x06001A2C RID: 6700 RVA: 0x000AFC07 File Offset: 0x000ADE07
	public void HandleThemeChanged()
	{
		this.city.HandleThemeChanged();
	}

	// Token: 0x06001A2D RID: 6701 RVA: 0x000AFC14 File Offset: 0x000ADE14
	public void HandleGameModeChanged(GameMode newGameMode)
	{
		this.UpdateLineColors(newGameMode, true);
	}

	// Token: 0x06001A2E RID: 6702 RVA: 0x000AFC20 File Offset: 0x000ADE20
	private void UpdateLineColors(GameMode gameMode, bool tween)
	{
		this.GetLine(MenuLine.CITY).SetColorIndex((int)gameMode, tween);
		if (gameMode == GameMode.CLASSIC)
		{
			Line line = this.GetLine(MenuLine.UGCCITY);
			if (line != null)
			{
				line.SetColorIndex(5, tween);
			}
		}
		else
		{
			Line line2 = this.GetLine(MenuLine.UGCCITY);
			if (line2 != null)
			{
				line2.SetColorIndex((int)gameMode, tween);
			}
		}
		List<int> list = new List<int>(2);
		for (int i = 0; i < 3; i++)
		{
			if (gameMode != (GameMode)i)
			{
				list.Add(i);
			}
		}
		this.GetLine(MenuLine.SECOND_MODE).SetColorIndex(list[0], tween);
		this.GetLine(MenuLine.THIRD_MODE).SetColorIndex(list[1], tween);
	}

	// Token: 0x06001A2F RID: 6703 RVA: 0x000AFCB0 File Offset: 0x000ADEB0
	private Line AddLine(string startStationTag, LinkStopConfiguration startStationConfig, string endStationTag, LinkStopConfiguration endStationConfig)
	{
		Station stationByTag = this.city.GetStationByTag(startStationTag);
		Line line = this.city.AddLine(stationByTag, -1, true, null);
		Link link = line[0];
		link.End.Station = this.city.GetStationByTag(endStationTag);
		link.Start.Configuration = startStationConfig;
		link.End.Configuration = endStationConfig;
		return line;
	}

	// Token: 0x06001A30 RID: 6704 RVA: 0x000AFD0F File Offset: 0x000ADF0F
	private void AddLink(Line line, LinkStopConfiguration startStationConfig, string endStationTag, LinkStopConfiguration endStationConfig)
	{
		this.AddLink(line, startStationConfig, this.city.GetStationByTag(endStationTag), endStationConfig);
	}

	// Token: 0x06001A31 RID: 6705 RVA: 0x000AFD28 File Offset: 0x000ADF28
	private void AddLink(Line line, LinkStopConfiguration startStationConfig, Station station, LinkStopConfiguration endStationConfig)
	{
		Link link = line[line.Count - 1];
		Link link2 = line.AppendLink(link, LineDirection.FORWARDS, true);
		link2.End.Station = station;
		link2.Start.Configuration = startStationConfig;
		link2.End.Configuration = endStationConfig;
	}

	// Token: 0x06001A32 RID: 6706 RVA: 0x000AFD74 File Offset: 0x000ADF74
	private void GenerateCityButtonLocations(Line line)
	{
		this.cityButtonLocations.Clear();
		Vector2 point = this.city.Definition.GetPoint("firstCityButton");
		this.cityButtonLocations.Add(point);
		int num = CityDatabase.Instance.Count;
		num = Mathf.Max(1, num);
		for (int i = 1; i < num; i++)
		{
			Vector2 vector = point + new Vector2(MenuCity.CityButtonSpacing * (float)i, MenuCity.CityButtonSpacing * (float)(-(float)i));
			this.cityButtonLocations.Add(vector);
		}
		Station station = this.city.AddStation(StationType.CIRCLE, 0, point + new Vector2(MenuCity.CityButtonSpacing * (float)num, -MenuCity.CityButtonSpacing * (float)num), false, -1, true);
		this.AddLink(line, new LinkStopConfiguration(CardinalDirection.SOUTHEAST, 0), station, new LinkStopConfiguration(CardinalDirection.NORTHWEST, 0));
	}

	// Token: 0x06001A33 RID: 6707 RVA: 0x000AFE50 File Offset: 0x000AE050
	private void GenerateUgcCityButtonLocations(Line line)
	{
		this.ugcCityButtonLocations.Clear();
		Vector2 point = this.city.Definition.GetPoint("firstUgcCityButton");
		this.ugcCityButtonLocations.Add(point);
		int num = CityDatabase.Instance.UgcCount;
		num = Mathf.Max(1, num);
		for (int i = 1; i < num; i++)
		{
			Vector2 vector = point + new Vector2(MenuCity.CityButtonSpacing * (float)i, MenuCity.CityButtonSpacing * (float)(-(float)i));
			this.ugcCityButtonLocations.Add(vector);
		}
		Station station = this.city.AddStation(StationType.CIRCLE, 0, point + new Vector2(MenuCity.CityButtonSpacing * (float)num, -MenuCity.CityButtonSpacing * (float)num), false, -1, true);
		this.AddLink(line, new LinkStopConfiguration(CardinalDirection.SOUTHEAST, 0), station, new LinkStopConfiguration(CardinalDirection.NORTHWEST, 0));
	}

	// Token: 0x06001A34 RID: 6708 RVA: 0x000AFF2C File Offset: 0x000AE12C
	private void GenerateProfileCityButtonLocations(Line line)
	{
		this.profileCityButtonLocations.Clear();
		Vector2 point = this.city.Definition.GetPoint("firstProfileCityButton");
		this.profileCityButtonLocations.Add(point);
		int num = 2;
		num = Mathf.Max(1, num);
		for (int i = 1; i < num; i++)
		{
			Vector2 vector = point + new Vector2(MenuCity.CityButtonSpacing * (float)i, MenuCity.CityButtonSpacing * (float)(-(float)i));
			this.profileCityButtonLocations.Add(vector);
		}
		Station station = this.city.AddStation(StationType.CIRCLE, 0, point + new Vector2(MenuCity.CityButtonSpacing * (float)num, -MenuCity.CityButtonSpacing * (float)num), false, -1, true);
		this.AddLink(line, new LinkStopConfiguration(CardinalDirection.SOUTHEAST, 0), station, new LinkStopConfiguration(CardinalDirection.NORTHWEST, 0));
	}

	// Token: 0x06001A35 RID: 6709 RVA: 0x000B0000 File Offset: 0x000AE200
	private MenuCity.TransitionPath GenerateGameTransitionPath(string menuPathId, FPath cityPath, City city, bool doFixup = true)
	{
		TransitionDefinition transitionDefinition = this.city.Definition.GetTransition(menuPathId);
		if (transitionDefinition == null && menuPathId.Equals("ugccity-game"))
		{
			transitionDefinition = this.city.Definition.GetTransition("city-game");
		}
		if (transitionDefinition == null || cityPath == null)
		{
			global::Metro.Debug.LogWarning("Failed to GenerateGameTransitionPath() for menuPathId {0}", new object[] { menuPathId });
			return new MenuCity.TransitionPath(null, 0f);
		}
		float num = city.CityLayer.scale;
		if ((Main.Instance.DeviceTraits & DeviceTraits.Phone) != (DeviceTraits)0)
		{
			num *= 1.5f;
		}
		else
		{
			num *= 1.2f;
		}
		FPath fpath = new FPath(cityPath.count, false);
		for (int i = 0; i < cityPath.count; i++)
		{
			fpath.SetPoint(i, cityPath.GetPoint(i) * num);
		}
		Vector2 vector = Vector2.zero;
		if (doFixup)
		{
			vector = -city.CityLayer.GetPosition() / city.CityLayer.scale - fpath.GetPoint(fpath.count - 1);
		}
		for (int j = fpath.count - 2; j < fpath.count; j++)
		{
			fpath.SetPoint(j, fpath.GetPoint(j) + vector);
		}
		FPath fpath2 = new FPath(false);
		FPath path = transitionDefinition.Path;
		vector = this.Position - path.GetPoint(0);
		for (int k = 0; k < path.count - 1; k++)
		{
			fpath2.AddPoint(path.GetPoint(k) + vector);
		}
		Vector2 vector2 = path.GetPoint(path.count - 1) - path.GetPoint(path.count - 2);
		float num2 = Mathf.Atan2(vector2.y, vector2.x);
		Vector2 vector3 = fpath.GetPoint(1) - fpath.GetPoint(0);
		float num3 = Mathf.Atan2(vector3.y, vector3.x);
		float num4 = (num2 - num3) * 57.29578f;
		float num5 = Mathf.Max(vector2.magnitude, vector3.magnitude);
		Vector2 vector4 = fpath2.GetPoint(fpath2.count - 1) + vector2 / vector2.magnitude * num5;
		fpath2.AddPoint(vector4);
		for (int l = 2; l < fpath.count; l++)
		{
			Vector2 vector5 = fpath.GetPoint(l);
			vector5 -= fpath.GetPoint(1);
			vector5 = vector5.GetRotatedVector(num4);
			fpath2.AddPoint(vector5 + vector4);
		}
		return new MenuCity.TransitionPath(fpath2, num4);
	}

	// Token: 0x06001A36 RID: 6710 RVA: 0x000B029D File Offset: 0x000AE49D
	private void UpdateTransform()
	{
		this.city.MoveTo(this.Position.GetRotatedVector(-this.Rotation), true);
	}

	// Token: 0x040011E7 RID: 4583
	private static DeviceVariable<float> CityButtonSpacing = new DeviceVariable<float>(new float[] { 128f, 156f });

	// Token: 0x040011E8 RID: 4584
	private Menu menu;

	// Token: 0x040011E9 RID: 4585
	private City city;

	// Token: 0x040011EA RID: 4586
	private GameLayer layer;

	// Token: 0x040011EB RID: 4587
	private List<Vector2> cityButtonLocations = new List<Vector2>();

	// Token: 0x040011EC RID: 4588
	private List<Vector2> ugcCityButtonLocations = new List<Vector2>();

	// Token: 0x040011ED RID: 4589
	private List<Vector2> profileCityButtonLocations = new List<Vector2>();

	// Token: 0x040011EE RID: 4590
	private Dictionary<MenuLine, Line> namedLines = new Dictionary<MenuLine, Line>();

	// Token: 0x040011EF RID: 4591
	private Transition transition;

	// Token: 0x040011F0 RID: 4592
	private Game game;

	// Token: 0x040011F1 RID: 4593
	private bool isUpdatingGame;

	// Token: 0x040011F2 RID: 4594
	private Vector2 position;

	// Token: 0x040011F3 RID: 4595
	private float scale;

	// Token: 0x02000258 RID: 600
	private struct TransitionPath
	{
		// Token: 0x1700071E RID: 1822
		// (get) Token: 0x06001A38 RID: 6712 RVA: 0x000B02DF File Offset: 0x000AE4DF
		// (set) Token: 0x06001A39 RID: 6713 RVA: 0x000B02E7 File Offset: 0x000AE4E7
		public FPath Path { readonly get; private set; }

		// Token: 0x1700071F RID: 1823
		// (get) Token: 0x06001A3A RID: 6714 RVA: 0x000B02F0 File Offset: 0x000AE4F0
		// (set) Token: 0x06001A3B RID: 6715 RVA: 0x000B02F8 File Offset: 0x000AE4F8
		public float CityRotation { readonly get; private set; }

		// Token: 0x06001A3C RID: 6716 RVA: 0x000B0301 File Offset: 0x000AE501
		public TransitionPath(FPath path, float cityRotation)
		{
			this = default(MenuCity.TransitionPath);
			this.Path = path;
			this.CityRotation = cityRotation;
		}
	}
}
