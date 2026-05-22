using System;

// Token: 0x020000C3 RID: 195
public struct AudioEventFilter
{
	// Token: 0x1700012B RID: 299
	// (get) Token: 0x0600061A RID: 1562 RVA: 0x0002A62E File Offset: 0x0002882E
	// (set) Token: 0x0600061B RID: 1563 RVA: 0x0002A636 File Offset: 0x00028836
	public AudioEventType Type { readonly get; set; }

	// Token: 0x1700012C RID: 300
	// (get) Token: 0x0600061C RID: 1564 RVA: 0x0002A63F File Offset: 0x0002883F
	// (set) Token: 0x0600061D RID: 1565 RVA: 0x0002A647 File Offset: 0x00028847
	public UIEventType UIEventType { readonly get; set; }

	// Token: 0x1700012D RID: 301
	// (get) Token: 0x0600061E RID: 1566 RVA: 0x0002A650 File Offset: 0x00028850
	// (set) Token: 0x0600061F RID: 1567 RVA: 0x0002A658 File Offset: 0x00028858
	public UIAudioProfile UIAudioProfile { readonly get; set; }

	// Token: 0x1700012E RID: 302
	// (get) Token: 0x06000620 RID: 1568 RVA: 0x0002A661 File Offset: 0x00028861
	// (set) Token: 0x06000621 RID: 1569 RVA: 0x0002A669 File Offset: 0x00028869
	public GameScreen GameScreen { readonly get; set; }

	// Token: 0x1700012F RID: 303
	// (get) Token: 0x06000622 RID: 1570 RVA: 0x0002A672 File Offset: 0x00028872
	// (set) Token: 0x06000623 RID: 1571 RVA: 0x0002A67A File Offset: 0x0002887A
	public int MinDayOfTheWeek { readonly get; set; }

	// Token: 0x17000130 RID: 304
	// (get) Token: 0x06000624 RID: 1572 RVA: 0x0002A683 File Offset: 0x00028883
	// (set) Token: 0x06000625 RID: 1573 RVA: 0x0002A68B File Offset: 0x0002888B
	public StationType StationType { readonly get; set; }

	// Token: 0x17000131 RID: 305
	// (get) Token: 0x06000626 RID: 1574 RVA: 0x0002A694 File Offset: 0x00028894
	// (set) Token: 0x06000627 RID: 1575 RVA: 0x0002A69C File Offset: 0x0002889C
	public StationType PeepType { readonly get; set; }

	// Token: 0x17000132 RID: 306
	// (get) Token: 0x06000628 RID: 1576 RVA: 0x0002A6A5 File Offset: 0x000288A5
	// (set) Token: 0x06000629 RID: 1577 RVA: 0x0002A6AD File Offset: 0x000288AD
	public bool IsTransfer { readonly get; set; }

	// Token: 0x17000133 RID: 307
	// (get) Token: 0x0600062A RID: 1578 RVA: 0x0002A6B6 File Offset: 0x000288B6
	// (set) Token: 0x0600062B RID: 1579 RVA: 0x0002A6BE File Offset: 0x000288BE
	public int LineIndex { readonly get; set; }

	// Token: 0x17000134 RID: 308
	// (get) Token: 0x0600062C RID: 1580 RVA: 0x0002A6C7 File Offset: 0x000288C7
	// (set) Token: 0x0600062D RID: 1581 RVA: 0x0002A6CF File Offset: 0x000288CF
	public LineChangeType LineChangeType { readonly get; set; }

	// Token: 0x17000135 RID: 309
	// (get) Token: 0x0600062E RID: 1582 RVA: 0x0002A6D8 File Offset: 0x000288D8
	// (set) Token: 0x0600062F RID: 1583 RVA: 0x0002A6E0 File Offset: 0x000288E0
	public int TrainIndex { readonly get; set; }

	// Token: 0x17000136 RID: 310
	// (get) Token: 0x06000630 RID: 1584 RVA: 0x0002A6E9 File Offset: 0x000288E9
	// (set) Token: 0x06000631 RID: 1585 RVA: 0x0002A6F1 File Offset: 0x000288F1
	public int RailcarId { readonly get; set; }

	// Token: 0x17000137 RID: 311
	// (get) Token: 0x06000632 RID: 1586 RVA: 0x0002A6FA File Offset: 0x000288FA
	// (set) Token: 0x06000633 RID: 1587 RVA: 0x0002A702 File Offset: 0x00028902
	public int RouteLength { readonly get; set; }

	// Token: 0x06000634 RID: 1588 RVA: 0x0002A70C File Offset: 0x0002890C
	public AudioEventFilter(AudioEventType type)
	{
		this = default(AudioEventFilter);
		this.Type = type;
		this.UIEventType = UIEventType.None;
		this.UIAudioProfile = UIAudioProfile.None;
		this.GameScreen = GameScreen.None;
		this.MinDayOfTheWeek = -1;
		this.StationType = StationType.NONE;
		this.PeepType = StationType.NONE;
		this.IsTransfer = false;
		this.LineIndex = -1;
		this.LineChangeType = LineChangeType.None;
		this.RouteLength = -1;
		this.TrainIndex = -1;
		this.RailcarId = -1;
	}

	// Token: 0x06000635 RID: 1589 RVA: 0x0002A77C File Offset: 0x0002897C
	public AudioEventFilter(UIEventType type, UIAudioProfile audioProfile = UIAudioProfile.None, GameScreen gameScreen = GameScreen.None)
	{
		this = default(AudioEventFilter);
		this.Type = AudioEventType.UserInterface;
		this.UIAudioProfile = audioProfile;
		this.UIEventType = type;
		this.GameScreen = gameScreen;
		this.MinDayOfTheWeek = -1;
		this.StationType = StationType.NONE;
		this.PeepType = StationType.NONE;
		this.IsTransfer = false;
		this.LineIndex = -1;
		this.LineChangeType = LineChangeType.None;
		this.RouteLength = -1;
		this.TrainIndex = -1;
		this.RailcarId = -1;
	}

	// Token: 0x06000636 RID: 1590 RVA: 0x0002A7F0 File Offset: 0x000289F0
	public bool IsEventFiltered(AudioEvent audioEvent)
	{
		return (this.Type & audioEvent.Type) != AudioEventType.None && (this.UIEventType == UIEventType.None || (this.UIEventType & audioEvent.UIEventType) != UIEventType.None) && (this.UIAudioProfile == UIAudioProfile.None || (this.UIAudioProfile & audioEvent.UIAudioProfile) != UIAudioProfile.None) && (this.GameScreen == GameScreen.None || this.GameScreen == audioEvent.GameScreen) && (this.MinDayOfTheWeek < 0 || this.MinDayOfTheWeek <= audioEvent.Day % 7) && (this.StationType == StationType.NONE || (this.StationType & audioEvent.StationType) != StationType.NONE) && (this.PeepType == StationType.NONE || (this.PeepType & audioEvent.PeepType) != StationType.NONE) && (!this.IsTransfer || audioEvent.IsTransfer) && (this.LineIndex == -1 || this.LineIndex == audioEvent.LineIndex) && (this.LineChangeType == LineChangeType.None || (this.LineChangeType & audioEvent.LineChangeType) != LineChangeType.None) && (this.RouteLength == -1 || this.RouteLength == audioEvent.StationsUntilDestinationCount) && (this.RailcarId == -1 || this.RailcarId == audioEvent.RailcarId) && (this.TrainIndex == -1 || this.TrainIndex == audioEvent.TrainIndex);
	}

	// Token: 0x06000637 RID: 1591 RVA: 0x0002A938 File Offset: 0x00028B38
	public static AudioEventFilter FromJSON(JSON.Dictionary jsonFilter)
	{
		AudioEventFilter audioEventFilter = new AudioEventFilter(AudioEventType.None);
		if (jsonFilter == null)
		{
			return audioEventFilter;
		}
		string @string = jsonFilter.GetString("type");
		if (@string == null)
		{
			return audioEventFilter;
		}
		audioEventFilter.Type = (AudioEventType)Enum.Parse(typeof(AudioEventType), @string);
		if (jsonFilter.ContainsKey("uiEventType"))
		{
			audioEventFilter.UIEventType = (UIEventType)Enum.Parse(typeof(UIEventType), jsonFilter.GetString("uiEventType"));
		}
		if (jsonFilter.ContainsKey("uiProfile"))
		{
			audioEventFilter.UIAudioProfile = (UIAudioProfile)Enum.Parse(typeof(UIAudioProfile), jsonFilter.GetString("uiProfile"));
		}
		if (jsonFilter.ContainsKey("gameScreen"))
		{
			audioEventFilter.GameScreen = (GameScreen)Enum.Parse(typeof(GameScreen), jsonFilter.GetString("gameScreen"));
		}
		if (jsonFilter.ContainsKey("minDayOfTheWeek"))
		{
			audioEventFilter.MinDayOfTheWeek = jsonFilter.GetInt("minDayOfTheWeek", 0);
		}
		if (jsonFilter.ContainsKey("stationType"))
		{
			audioEventFilter.StationType = (StationType)Enum.Parse(typeof(StationType), jsonFilter.GetString("stationType"));
		}
		if (jsonFilter.ContainsKey("peepType"))
		{
			audioEventFilter.PeepType = (StationType)Enum.Parse(typeof(StationType), jsonFilter.GetString("peepType"));
		}
		if (jsonFilter.ContainsKey("isTransfer"))
		{
			audioEventFilter.IsTransfer = jsonFilter.GetBool("isTransfer");
		}
		if (jsonFilter.ContainsKey("lineIndex"))
		{
			audioEventFilter.LineIndex = jsonFilter.GetInt("lineIndex", 0);
		}
		if (jsonFilter.ContainsKey("lineChangeType"))
		{
			audioEventFilter.LineChangeType = (LineChangeType)Enum.Parse(typeof(LineChangeType), jsonFilter.GetString("lineChangeType"));
		}
		if (jsonFilter.ContainsKey("trainIndex"))
		{
			audioEventFilter.TrainIndex = jsonFilter.GetInt("trainIndex", 0);
		}
		if (jsonFilter.ContainsKey("railcarId"))
		{
			audioEventFilter.RailcarId = jsonFilter.GetInt("railcarId", 0);
		}
		if (jsonFilter.ContainsKey("routeLength"))
		{
			audioEventFilter.RouteLength = jsonFilter.GetInt("routeLength", 0);
		}
		return audioEventFilter;
	}
}
