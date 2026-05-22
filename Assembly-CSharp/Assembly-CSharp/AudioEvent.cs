using System;
using System.Collections.Generic;
using UI;
using UnityEngine;

// Token: 0x020000C6 RID: 198
public class AudioEvent
{
	// Token: 0x06000648 RID: 1608 RVA: 0x0002ACFC File Offset: 0x00028EFC
	private AudioEvent(double dspTime, AudioEventType type)
	{
		this.Id = AudioEvent.nextId;
		AudioEvent.nextId++;
		this.Day = -1;
		this.Week = -1;
		this.UIEventType = UIEventType.None;
		this.GameScreen = GameScreen.None;
		this.NextScreen = false;
		this.Duration = -1f;
		this.DspTime = dspTime;
		this.Pan = 0.5f;
		this.Gain = 1f;
		this.Peep = null;
		this.Railcar = null;
		this.TrainIndex = -1;
		this.DanglingLinkCount = -1;
		this.LiveLinkCount = -1;
		this.MothballedLinkCount = -1;
		this.Station = null;
		this.StationType = StationType.NONE;
		this.Type = type;
		this.TimeScale = TimeScale.Single;
		this.IsPaused = false;
	}

	// Token: 0x06000649 RID: 1609 RVA: 0x0002ADC9 File Offset: 0x00028FC9
	private void SetTime(Clock clock)
	{
		this.Day = clock.Day;
		this.Week = clock.Week;
	}

	// Token: 0x0600064A RID: 1610 RVA: 0x0002ADE4 File Offset: 0x00028FE4
	public static AudioEvent CreateEvent(double dspTime, AudioEventType type, Clock clock = null, float pan = 0.5f, float gain = 1f, Line line = null, float duration = -1f)
	{
		AudioEvent audioEvent = new AudioEvent(dspTime, type);
		audioEvent.Pan = pan;
		audioEvent.Duration = duration;
		audioEvent.Gain = gain;
		audioEvent.Line = line;
		if (clock != null)
		{
			audioEvent.SetTime(clock);
		}
		return audioEvent;
	}

	// Token: 0x0600064B RID: 1611 RVA: 0x0002AE23 File Offset: 0x00029023
	public static AudioEvent CreateTimeScaleEvent(TimeScale timeScale, bool isPaused)
	{
		return new AudioEvent(AudioSystem.Instance.DspTime, AudioEventType.TimeScaleChanged)
		{
			TimeScale = timeScale,
			IsPaused = isPaused
		};
	}

	// Token: 0x0600064C RID: 1612 RVA: 0x0002AE48 File Offset: 0x00029048
	public static AudioEvent CreateAssetEvent(double dspTime, AudioEventType type, City city, AssetType assetType, Railcar existingRailcarAsset = null, Line existingLineAsset = null, Station existingStationAsset = null)
	{
		AudioEvent audioEvent = new AudioEvent(dspTime, type);
		audioEvent.SetTime(city.Clock);
		audioEvent.AssetType = assetType;
		audioEvent.Railcar = existingRailcarAsset;
		audioEvent.Station = existingStationAsset;
		audioEvent.Line = existingLineAsset;
		return audioEvent;
	}

	// Token: 0x0600064D RID: 1613 RVA: 0x0002AE7C File Offset: 0x0002907C
	public static AudioEvent CreateStationEvent(double dspTime, AudioEventType type, Station station, StationType overrideType = StationType.NONE)
	{
		AudioEvent audioEvent = new AudioEvent(dspTime, type);
		audioEvent.SetTime(station.City.Clock);
		audioEvent.Station = station;
		audioEvent.StationType = overrideType;
		audioEvent.Pan = station.Pan;
		audioEvent.Gain = station.Gain;
		audioEvent.IsStationOvercrowded = station.NumPeepsOverCapacity > 0;
		audioEvent.IsStationInterchange = station.IsInterchange;
		return audioEvent;
	}

	// Token: 0x0600064E RID: 1614 RVA: 0x0002AEE4 File Offset: 0x000290E4
	public static AudioEvent CreatePassengerEvent(double dspTime, AudioEventType type, City city, Peep peep, Station station, Railcar railcar = null, Line line = null, bool isTransfer = false)
	{
		AudioEvent audioEvent = new AudioEvent(dspTime, type);
		audioEvent.SetTime(city.Clock);
		audioEvent.Peep = peep;
		audioEvent.Station = station;
		if (station != null)
		{
			audioEvent.IsStationOvercrowded = station.NumPeepsOverCapacity > 0;
			audioEvent.IsStationInterchange = station.IsInterchange;
		}
		audioEvent.Railcar = railcar;
		if (line == null && railcar != null)
		{
			audioEvent.Line = railcar.Train.Line;
		}
		else
		{
			audioEvent.Line = line;
		}
		audioEvent.VisitedStationsCount = peep.VisitedStationsCount - 1;
		audioEvent.IsTransfer = isTransfer;
		audioEvent.Path = peep.CurrentPath;
		if (station != null)
		{
			audioEvent.Pan = station.Pan;
			audioEvent.Gain = station.Gain;
		}
		else
		{
			Vector2 vector = city.CityLayer.GlobalToLocal(peep.LocalToGlobal(Vector2.zero));
			audioEvent.Pan = city.GetPan(vector);
			audioEvent.Gain = city.GetGain(vector, -1f, -1f);
		}
		return audioEvent;
	}

	// Token: 0x0600064F RID: 1615 RVA: 0x0002AFE0 File Offset: 0x000291E0
	public static AudioEvent CreateLineEvent(double dspTime, LineChangeType type, Line line, Station station = null)
	{
		AudioEvent audioEvent = new AudioEvent(dspTime, AudioEventType.LineChanged);
		audioEvent.LineChangeType = type;
		audioEvent.SetTime(line.City.Clock);
		audioEvent.Pan = ((station == null) ? 0.5f : station.Pan);
		audioEvent.Line = line;
		audioEvent.IsLineLooping = line.IsLooping;
		audioEvent.IsLineBeingEdited = false;
		audioEvent.DanglingLinkCount = 0;
		audioEvent.LiveLinkCount = 0;
		audioEvent.MothballedLinkCount = 0;
		int num = 0;
		if (type != LineChangeType.Released)
		{
			for (int i = 0; i < line.Count; i++)
			{
				Link link = line[i];
				if (link.State == LinkState.DANGLING)
				{
					audioEvent.DanglingLinkCount++;
				}
				else if (link.State == LinkState.MOTHBALLED || link.IsPendingMothball)
				{
					audioEvent.MothballedLinkCount++;
				}
				else
				{
					audioEvent.LiveLinkCount++;
				}
				if (link.State == LinkState.DANGLING)
				{
					audioEvent.IsLineBeingEdited = true;
					num++;
				}
			}
			if (num > 1)
			{
				audioEvent.LiveLinkCount++;
			}
			audioEvent.stations = new List<StationAudioData>(line.Count + 1);
			Link firstLink = line.FirstLink;
			if (firstLink != null)
			{
				Link link2 = null;
				Station station2 = ((firstLink.Start.Station != null) ? firstLink.Start.Station : firstLink.End.Station);
				while (station2 != null)
				{
					bool flag = false;
					for (int j = 0; j < audioEvent.stations.Count; j++)
					{
						if (audioEvent.stations[j].Station == station2)
						{
							flag = true;
							break;
						}
					}
					if (flag)
					{
						break;
					}
					audioEvent.stations.Add(new StationAudioData(station2, audioEvent.stations.Count));
					bool flag2 = false;
					int k = 0;
					while (k < station2.LinkStops.Count)
					{
						Link link3 = station2.LinkStops[k].Link;
						if (link3.Line == line && link3 != link2 && link3.State != LinkState.MOTHBALLED && !link3.IsPendingMothball && !(link3 is Terminator))
						{
							if (link3.State != LinkState.DANGLING)
							{
								flag2 = true;
								link2 = link3;
								station2 = link3.GetStop(station2).OtherStop.Station;
								break;
							}
							station2 = null;
							if (audioEvent.DanglingLinkCount > 1)
							{
								for (int l = 0; l < line.Count; l++)
								{
									if (line[l].State == LinkState.DANGLING && line[l] != link3)
									{
										flag2 = true;
										link2 = line[l];
										station2 = ((link2.Start.Station != null) ? link2.Start.Station : link2.End.Station);
										break;
									}
								}
								break;
							}
							break;
						}
						else
						{
							k++;
						}
					}
					if (!flag2)
					{
						station2 = null;
					}
				}
			}
			for (int m = 0; m < line.Count; m++)
			{
				Link link4 = line[m];
				if (link4.State == LinkState.MOTHBALLED || link4.IsPendingMothball)
				{
					Station station3 = link4.Start.Station;
					Station station4 = link4.End.Station;
					for (int n = 0; n < audioEvent.stations.Count; n++)
					{
						if (audioEvent.stations[n].Station == station3)
						{
							station3 = null;
						}
						if (audioEvent.stations[n].Station == station4)
						{
							station4 = null;
						}
					}
					if (station3 != null)
					{
						audioEvent.stations.Add(new StationAudioData(station3, -1));
					}
					if (station4 != null)
					{
						audioEvent.stations.Add(new StationAudioData(station4, -1));
					}
				}
			}
		}
		return audioEvent;
	}

	// Token: 0x06000650 RID: 1616 RVA: 0x0002B39C File Offset: 0x0002959C
	public static AudioEvent CreateRailcarEvent(double dspTime, AudioEventType type, Railcar railcar, Station station = null, bool arePeepsTransferring = false)
	{
		if (railcar == null || railcar.Train == null)
		{
			return null;
		}
		AudioEvent audioEvent = new AudioEvent(dspTime, type);
		audioEvent.SetTime(railcar.Train.City.Clock);
		audioEvent.Railcar = railcar;
		audioEvent.Line = railcar.Train.Line;
		audioEvent.ArePeepsTransferring = arePeepsTransferring;
		audioEvent.Station = station;
		if (station != null)
		{
			audioEvent.IsStationOvercrowded = station.NumPeepsOverCapacity > 0;
			audioEvent.IsStationInterchange = station.IsInterchange;
		}
		audioEvent.Pan = railcar.Pan;
		audioEvent.Gain = railcar.Gain;
		audioEvent.SetTrainIndex();
		return audioEvent;
	}

	// Token: 0x06000651 RID: 1617 RVA: 0x0002B438 File Offset: 0x00029638
	public static AudioEvent CreateUIEvent(UIEventType type, Element element = null, Clock clock = null, float duration = -1f, GameScreen gameScreen = GameScreen.None, bool nextScreen = false)
	{
		AudioEvent audioEvent = new AudioEvent(AudioSystem.Instance.DspTime, AudioEventType.UserInterface);
		audioEvent.UIEventType = type;
		audioEvent.UIElement = element;
		audioEvent.Duration = duration;
		audioEvent.GameScreen = gameScreen;
		audioEvent.NextScreen = nextScreen;
		if (clock != null)
		{
			audioEvent.SetTime(clock);
		}
		return audioEvent;
	}

	// Token: 0x06000652 RID: 1618 RVA: 0x0002B48C File Offset: 0x0002968C
	private void SetTrainIndex()
	{
		Train train = this.Train;
		Line line = this.Line;
		if (train == null || line == null)
		{
			return;
		}
		if (train.Locomotive.State != RailcarState.MOTHBALLED)
		{
			for (int i = 0; i < line.TrainCount; i++)
			{
				Train train2 = line.GetTrain(i);
				if (train2.Locomotive.State == RailcarState.MOTHBALLED && train2.Index == train.Index)
				{
					return;
				}
			}
		}
		this.TrainIndex = train.Index;
	}

	// Token: 0x17000146 RID: 326
	// (get) Token: 0x06000653 RID: 1619 RVA: 0x0002B500 File Offset: 0x00029700
	public City City
	{
		get
		{
			if (this.Line != null)
			{
				return this.Line.City;
			}
			if (this.Railcar != null)
			{
				return this.Railcar.Train.Line.City;
			}
			if (this.Station != null)
			{
				return this.Station.City;
			}
			return null;
		}
	}

	// Token: 0x17000147 RID: 327
	// (get) Token: 0x06000654 RID: 1620 RVA: 0x0002B554 File Offset: 0x00029754
	// (set) Token: 0x06000655 RID: 1621 RVA: 0x0002B55C File Offset: 0x0002975C
	public int Id { get; private set; }

	// Token: 0x17000148 RID: 328
	// (get) Token: 0x06000656 RID: 1622 RVA: 0x0002B565 File Offset: 0x00029765
	// (set) Token: 0x06000657 RID: 1623 RVA: 0x0002B56D File Offset: 0x0002976D
	public AudioEventType Type { get; private set; }

	// Token: 0x17000149 RID: 329
	// (get) Token: 0x06000658 RID: 1624 RVA: 0x0002B576 File Offset: 0x00029776
	// (set) Token: 0x06000659 RID: 1625 RVA: 0x0002B57E File Offset: 0x0002977E
	public double DspTime { get; private set; }

	// Token: 0x1700014A RID: 330
	// (get) Token: 0x0600065A RID: 1626 RVA: 0x0002B587 File Offset: 0x00029787
	// (set) Token: 0x0600065B RID: 1627 RVA: 0x0002B58F File Offset: 0x0002978F
	public float Gain { get; private set; }

	// Token: 0x1700014B RID: 331
	// (get) Token: 0x0600065C RID: 1628 RVA: 0x0002B598 File Offset: 0x00029798
	// (set) Token: 0x0600065D RID: 1629 RVA: 0x0002B5A0 File Offset: 0x000297A0
	public float Pan { get; private set; }

	// Token: 0x1700014C RID: 332
	// (get) Token: 0x0600065E RID: 1630 RVA: 0x0002B5A9 File Offset: 0x000297A9
	// (set) Token: 0x0600065F RID: 1631 RVA: 0x0002B5B1 File Offset: 0x000297B1
	public int Day { get; private set; }

	// Token: 0x1700014D RID: 333
	// (get) Token: 0x06000660 RID: 1632 RVA: 0x0002B5BA File Offset: 0x000297BA
	// (set) Token: 0x06000661 RID: 1633 RVA: 0x0002B5C2 File Offset: 0x000297C2
	public int Week { get; private set; }

	// Token: 0x1700014E RID: 334
	// (get) Token: 0x06000662 RID: 1634 RVA: 0x0002B5CB File Offset: 0x000297CB
	// (set) Token: 0x06000663 RID: 1635 RVA: 0x0002B5D3 File Offset: 0x000297D3
	public TimeScale TimeScale { get; private set; }

	// Token: 0x1700014F RID: 335
	// (get) Token: 0x06000664 RID: 1636 RVA: 0x0002B5DC File Offset: 0x000297DC
	// (set) Token: 0x06000665 RID: 1637 RVA: 0x0002B5E4 File Offset: 0x000297E4
	public bool IsPaused { get; private set; }

	// Token: 0x17000150 RID: 336
	// (get) Token: 0x06000666 RID: 1638 RVA: 0x0002B5ED File Offset: 0x000297ED
	// (set) Token: 0x06000667 RID: 1639 RVA: 0x0002B5F5 File Offset: 0x000297F5
	public UIEventType UIEventType { get; private set; }

	// Token: 0x17000151 RID: 337
	// (get) Token: 0x06000668 RID: 1640 RVA: 0x0002B5FE File Offset: 0x000297FE
	// (set) Token: 0x06000669 RID: 1641 RVA: 0x0002B606 File Offset: 0x00029806
	public Element UIElement { get; private set; }

	// Token: 0x17000152 RID: 338
	// (get) Token: 0x0600066A RID: 1642 RVA: 0x0002B60F File Offset: 0x0002980F
	public UIAudioProfile UIAudioProfile
	{
		get
		{
			if (this.UIElement != null)
			{
				return this.UIElement.AudioProfile;
			}
			return UIAudioProfile.None;
		}
	}

	// Token: 0x17000153 RID: 339
	// (get) Token: 0x0600066B RID: 1643 RVA: 0x0002B626 File Offset: 0x00029826
	// (set) Token: 0x0600066C RID: 1644 RVA: 0x0002B62E File Offset: 0x0002982E
	public GameScreen GameScreen { get; private set; }

	// Token: 0x17000154 RID: 340
	// (get) Token: 0x0600066D RID: 1645 RVA: 0x0002B637 File Offset: 0x00029837
	// (set) Token: 0x0600066E RID: 1646 RVA: 0x0002B63F File Offset: 0x0002983F
	public bool NextScreen { get; private set; }

	// Token: 0x17000155 RID: 341
	// (get) Token: 0x0600066F RID: 1647 RVA: 0x0002B648 File Offset: 0x00029848
	// (set) Token: 0x06000670 RID: 1648 RVA: 0x0002B650 File Offset: 0x00029850
	public float Duration { get; private set; }

	// Token: 0x17000156 RID: 342
	// (get) Token: 0x06000671 RID: 1649 RVA: 0x0002B659 File Offset: 0x00029859
	// (set) Token: 0x06000672 RID: 1650 RVA: 0x0002B661 File Offset: 0x00029861
	public AssetType AssetType { get; private set; }

	// Token: 0x17000157 RID: 343
	// (get) Token: 0x06000673 RID: 1651 RVA: 0x0002B66A File Offset: 0x0002986A
	// (set) Token: 0x06000674 RID: 1652 RVA: 0x0002B672 File Offset: 0x00029872
	public Station Station { get; private set; }

	// Token: 0x17000158 RID: 344
	// (get) Token: 0x06000675 RID: 1653 RVA: 0x0002B67B File Offset: 0x0002987B
	public int StationId
	{
		get
		{
			if (this.Station == null)
			{
				return -1;
			}
			return this.Station.Id;
		}
	}

	// Token: 0x17000159 RID: 345
	// (get) Token: 0x06000676 RID: 1654 RVA: 0x0002B692 File Offset: 0x00029892
	// (set) Token: 0x06000677 RID: 1655 RVA: 0x0002B6B8 File Offset: 0x000298B8
	public StationType StationType
	{
		get
		{
			if (this._stationType != StationType.NONE)
			{
				return this._stationType;
			}
			if (this.Station == null)
			{
				return StationType.NONE;
			}
			return this.Station.Type;
		}
		private set
		{
			this._stationType = value;
		}
	}

	// Token: 0x1700015A RID: 346
	// (get) Token: 0x06000678 RID: 1656 RVA: 0x0002B6C1 File Offset: 0x000298C1
	// (set) Token: 0x06000679 RID: 1657 RVA: 0x0002B6C9 File Offset: 0x000298C9
	public bool IsStationOvercrowded { get; private set; }

	// Token: 0x1700015B RID: 347
	// (get) Token: 0x0600067A RID: 1658 RVA: 0x0002B6D2 File Offset: 0x000298D2
	// (set) Token: 0x0600067B RID: 1659 RVA: 0x0002B6DA File Offset: 0x000298DA
	public bool IsStationInterchange { get; private set; }

	// Token: 0x1700015C RID: 348
	// (get) Token: 0x0600067C RID: 1660 RVA: 0x0002B6E3 File Offset: 0x000298E3
	// (set) Token: 0x0600067D RID: 1661 RVA: 0x0002B6EB File Offset: 0x000298EB
	public Peep Peep { get; private set; }

	// Token: 0x1700015D RID: 349
	// (get) Token: 0x0600067E RID: 1662 RVA: 0x0002B6F4 File Offset: 0x000298F4
	public int PeepId
	{
		get
		{
			if (this.Peep == null)
			{
				return -1;
			}
			return this.Peep.Id;
		}
	}

	// Token: 0x1700015E RID: 350
	// (get) Token: 0x0600067F RID: 1663 RVA: 0x0002B70B File Offset: 0x0002990B
	public StationType PeepType
	{
		get
		{
			if (this.Peep == null)
			{
				return StationType.NONE;
			}
			return this.Peep.Type;
		}
	}

	// Token: 0x1700015F RID: 351
	// (get) Token: 0x06000680 RID: 1664 RVA: 0x0002B722 File Offset: 0x00029922
	// (set) Token: 0x06000681 RID: 1665 RVA: 0x0002B72A File Offset: 0x0002992A
	public AStarSearchResult Path { get; private set; }

	// Token: 0x17000160 RID: 352
	// (get) Token: 0x06000682 RID: 1666 RVA: 0x0002B733 File Offset: 0x00029933
	// (set) Token: 0x06000683 RID: 1667 RVA: 0x0002B73B File Offset: 0x0002993B
	public int VisitedStationsCount { get; private set; }

	// Token: 0x17000161 RID: 353
	// (get) Token: 0x06000684 RID: 1668 RVA: 0x0002B744 File Offset: 0x00029944
	// (set) Token: 0x06000685 RID: 1669 RVA: 0x0002B74C File Offset: 0x0002994C
	public int StationsUntilDisembarkCount { get; private set; }

	// Token: 0x17000162 RID: 354
	// (get) Token: 0x06000686 RID: 1670 RVA: 0x0002B755 File Offset: 0x00029955
	// (set) Token: 0x06000687 RID: 1671 RVA: 0x0002B75D File Offset: 0x0002995D
	public int StationsUntilDestinationCount { get; private set; }

	// Token: 0x17000163 RID: 355
	// (get) Token: 0x06000688 RID: 1672 RVA: 0x0002B766 File Offset: 0x00029966
	// (set) Token: 0x06000689 RID: 1673 RVA: 0x0002B76E File Offset: 0x0002996E
	public bool IsTransfer { get; private set; }

	// Token: 0x17000164 RID: 356
	// (get) Token: 0x0600068A RID: 1674 RVA: 0x0002B777 File Offset: 0x00029977
	// (set) Token: 0x0600068B RID: 1675 RVA: 0x0002B77F File Offset: 0x0002997F
	public Line Line
	{
		get
		{
			return this.line;
		}
		private set
		{
			this.line = value;
			this.lineIndex = ((this.line == null) ? (-1) : this.line.Index);
		}
	}

	// Token: 0x17000165 RID: 357
	// (get) Token: 0x0600068C RID: 1676 RVA: 0x0002B7A4 File Offset: 0x000299A4
	public float LineLength
	{
		get
		{
			if (this.Line == null)
			{
				return -1f;
			}
			float num = 0f;
			Link firstActiveLink = this.Line.FirstActiveLink;
			if (firstActiveLink != null)
			{
				Link link = firstActiveLink;
				while (link != null)
				{
					num += link.Length;
					link = link.NextLink;
					if (link == firstActiveLink)
					{
						link = null;
					}
				}
			}
			return num;
		}
	}

	// Token: 0x17000166 RID: 358
	// (get) Token: 0x0600068D RID: 1677 RVA: 0x0002B7F2 File Offset: 0x000299F2
	public int LineIndex
	{
		get
		{
			return this.lineIndex;
		}
	}

	// Token: 0x17000167 RID: 359
	// (get) Token: 0x0600068E RID: 1678 RVA: 0x0002B7FA File Offset: 0x000299FA
	// (set) Token: 0x0600068F RID: 1679 RVA: 0x0002B802 File Offset: 0x00029A02
	public int DanglingLinkCount { get; private set; }

	// Token: 0x17000168 RID: 360
	// (get) Token: 0x06000690 RID: 1680 RVA: 0x0002B80B File Offset: 0x00029A0B
	// (set) Token: 0x06000691 RID: 1681 RVA: 0x0002B813 File Offset: 0x00029A13
	public int LiveLinkCount { get; private set; }

	// Token: 0x17000169 RID: 361
	// (get) Token: 0x06000692 RID: 1682 RVA: 0x0002B81C File Offset: 0x00029A1C
	// (set) Token: 0x06000693 RID: 1683 RVA: 0x0002B824 File Offset: 0x00029A24
	public int MothballedLinkCount { get; private set; }

	// Token: 0x1700016A RID: 362
	// (get) Token: 0x06000694 RID: 1684 RVA: 0x0002B82D File Offset: 0x00029A2D
	// (set) Token: 0x06000695 RID: 1685 RVA: 0x0002B835 File Offset: 0x00029A35
	public bool IsLineLooping { get; set; }

	// Token: 0x1700016B RID: 363
	// (get) Token: 0x06000696 RID: 1686 RVA: 0x0002B83E File Offset: 0x00029A3E
	// (set) Token: 0x06000697 RID: 1687 RVA: 0x0002B846 File Offset: 0x00029A46
	public bool IsLineBeingEdited { get; set; }

	// Token: 0x1700016C RID: 364
	// (get) Token: 0x06000698 RID: 1688 RVA: 0x0002B84F File Offset: 0x00029A4F
	public bool IsLineActive
	{
		get
		{
			return this.LiveLinkCount + this.DanglingLinkCount > 0;
		}
	}

	// Token: 0x1700016D RID: 365
	// (get) Token: 0x06000699 RID: 1689 RVA: 0x0002B861 File Offset: 0x00029A61
	public bool IsLineMothballed
	{
		get
		{
			return !this.IsLineActive;
		}
	}

	// Token: 0x1700016E RID: 366
	// (get) Token: 0x0600069A RID: 1690 RVA: 0x0002B86C File Offset: 0x00029A6C
	public bool IsLineDead
	{
		get
		{
			return !this.IsLineActive && this.MothballedLinkCount == 0;
		}
	}

	// Token: 0x1700016F RID: 367
	// (get) Token: 0x0600069B RID: 1691 RVA: 0x0002B881 File Offset: 0x00029A81
	public int StationCount
	{
		get
		{
			if (this.stations != null)
			{
				return this.stations.Count;
			}
			return -1;
		}
	}

	// Token: 0x0600069C RID: 1692 RVA: 0x0002B898 File Offset: 0x00029A98
	public StationAudioData GetStation(int stationIndex)
	{
		if (this.stations == null || stationIndex < 0 || stationIndex >= this.StationCount)
		{
			return new StationAudioData(null, -1);
		}
		return this.stations[stationIndex];
	}

	// Token: 0x17000170 RID: 368
	// (get) Token: 0x0600069D RID: 1693 RVA: 0x0002B8C3 File Offset: 0x00029AC3
	// (set) Token: 0x0600069E RID: 1694 RVA: 0x0002B8CB File Offset: 0x00029ACB
	public LineChangeType LineChangeType { get; private set; }

	// Token: 0x17000171 RID: 369
	// (get) Token: 0x0600069F RID: 1695 RVA: 0x0002B8D4 File Offset: 0x00029AD4
	public int TrainCount
	{
		get
		{
			if (this.Line == null)
			{
				return -1;
			}
			return this.Line.TrainCount;
		}
	}

	// Token: 0x17000172 RID: 370
	// (get) Token: 0x060006A0 RID: 1696 RVA: 0x0002B8EB File Offset: 0x00029AEB
	// (set) Token: 0x060006A1 RID: 1697 RVA: 0x0002B8F3 File Offset: 0x00029AF3
	public Railcar Railcar { get; private set; }

	// Token: 0x17000173 RID: 371
	// (get) Token: 0x060006A2 RID: 1698 RVA: 0x0002B8FC File Offset: 0x00029AFC
	public int RailcarId
	{
		get
		{
			if (this.Railcar == null)
			{
				return -1;
			}
			return this.Railcar.Id;
		}
	}

	// Token: 0x17000174 RID: 372
	// (get) Token: 0x060006A3 RID: 1699 RVA: 0x0002B913 File Offset: 0x00029B13
	public Train Train
	{
		get
		{
			if (this.Railcar == null)
			{
				return null;
			}
			return this.Railcar.Train;
		}
	}

	// Token: 0x17000175 RID: 373
	// (get) Token: 0x060006A4 RID: 1700 RVA: 0x0002B92C File Offset: 0x00029B2C
	public int TrainId
	{
		get
		{
			Train train = this.Train;
			if (train == null)
			{
				return -1;
			}
			return train.Id;
		}
	}

	// Token: 0x17000176 RID: 374
	// (get) Token: 0x060006A5 RID: 1701 RVA: 0x0002B94B File Offset: 0x00029B4B
	// (set) Token: 0x060006A6 RID: 1702 RVA: 0x0002B953 File Offset: 0x00029B53
	public int TrainIndex { get; private set; }

	// Token: 0x17000177 RID: 375
	// (get) Token: 0x060006A7 RID: 1703 RVA: 0x0002B95C File Offset: 0x00029B5C
	public int TrainLength
	{
		get
		{
			Train train = this.Train;
			if (train == null)
			{
				return -1;
			}
			return train.RailcarCount;
		}
	}

	// Token: 0x17000178 RID: 376
	// (get) Token: 0x060006A8 RID: 1704 RVA: 0x0002B97B File Offset: 0x00029B7B
	// (set) Token: 0x060006A9 RID: 1705 RVA: 0x0002B983 File Offset: 0x00029B83
	public bool ArePeepsTransferring { get; private set; }

	// Token: 0x17000179 RID: 377
	// (get) Token: 0x060006AA RID: 1706 RVA: 0x0002B98C File Offset: 0x00029B8C
	public int PeepCount
	{
		get
		{
			Train train = this.Train;
			if (train == null)
			{
				return -1;
			}
			return train.PeepCount;
		}
	}

	// Token: 0x060006AB RID: 1707 RVA: 0x0002B9AC File Offset: 0x00029BAC
	public PeepAudioData GetPeep(int peepIndex)
	{
		Train train = this.Train;
		if (train == null)
		{
			return new PeepAudioData(null, null);
		}
		for (int i = 0; i < train.RailcarCount; i++)
		{
			Railcar railcar = train.GetRailcar(i);
			if (peepIndex < railcar.PeepCount)
			{
				return new PeepAudioData(railcar.GetPeep(peepIndex), railcar);
			}
			peepIndex -= railcar.PeepCount;
		}
		return new PeepAudioData(null, null);
	}

	// Token: 0x060006AC RID: 1708 RVA: 0x0002BA0C File Offset: 0x00029C0C
	public override string ToString()
	{
		string text = string.Format("[AudioEvent: Type={0}, DspTime={1}, Pan={2}, Day={3}, Week={4}, Id={5}", new object[] { this.Type, this.DspTime, this.Pan, this.Day, this.Week, this.Id });
		if (this.Peep != null)
		{
			text += string.Format(", Peep={0}, VisitedStationsCount={1}, StationsUntilDisembarkCount={2}, StationsUntilDestinationCount={3}, IsTransfer={4}", new object[] { this.Peep, this.VisitedStationsCount, this.StationsUntilDisembarkCount, this.StationsUntilDestinationCount, this.IsTransfer });
		}
		if (this.Railcar != null)
		{
			text += string.Format(", RailcarId={0}", this.RailcarId);
		}
		if (this.TrainIndex != -1)
		{
			text += string.Format(", TrainIndex={0}", this.TrainIndex);
		}
		if (this.Station != null)
		{
			text += string.Format(", StationId={0}", this.StationId);
		}
		if (this.StationType != StationType.NONE)
		{
			text += string.Format(", StationType={0}, IsStationOvercrowded={1}, IsStationInterchange={2}", this.StationType, this.IsStationOvercrowded, this.IsStationInterchange);
		}
		if (this.Line != null)
		{
			text += string.Format(", LineChangeType={0}, LineIndex={1}, IsLineLooping={2}, IsLineBeingEdited={3}, StationCount={4}, DanglingLinkCount={5}, LiveLinkCount={6}, MothballedLinkCount={7}", new object[] { this.LineChangeType, this.LineIndex, this.IsLineLooping, this.IsLineBeingEdited, this.StationCount, this.DanglingLinkCount, this.LiveLinkCount, this.MothballedLinkCount });
		}
		if (this.UIEventType != UIEventType.None)
		{
			text += string.Format(", UIEventType={0}, Element={1}, AudioProfile={2}, Duration={3}", new object[] { this.UIEventType, this.UIElement, this.UIAudioProfile, this.Duration });
		}
		if (this.Type == AudioEventType.TimeScaleChanged)
		{
			text += string.Format(", TimeScale={0}, IsPaused={1}", this.TimeScale, this.IsPaused);
		}
		if (this.Type == AudioEventType.TrainStopping)
		{
			text += string.Format(", ArePeepsTransferring={0}", this.ArePeepsTransferring);
		}
		return text + "]";
	}

	// Token: 0x040003CF RID: 975
	private List<StationAudioData> stations;

	// Token: 0x040003D0 RID: 976
	private Line line;

	// Token: 0x040003D1 RID: 977
	private int lineIndex = -1;

	// Token: 0x040003D3 RID: 979
	private static int nextId = 1;

	// Token: 0x040003F4 RID: 1012
	private StationType _stationType;
}
