using System;
using System.Collections.Generic;
using System.IO;
using Metro;
using UnityEngine;

// Token: 0x020000FE RID: 254
public class CityDefinition
{
	// Token: 0x17000235 RID: 565
	// (get) Token: 0x0600098C RID: 2444 RVA: 0x00039758 File Offset: 0x00037958
	// (set) Token: 0x0600098D RID: 2445 RVA: 0x00039760 File Offset: 0x00037960
	public int StationSpawnCooldown { get; private set; }

	// Token: 0x17000236 RID: 566
	// (get) Token: 0x0600098E RID: 2446 RVA: 0x00039769 File Offset: 0x00037969
	public float MaxZoom
	{
		get
		{
			return this.StartZoom * 1.5f;
		}
	}

	// Token: 0x17000237 RID: 567
	// (get) Token: 0x0600098F RID: 2447 RVA: 0x00039777 File Offset: 0x00037977
	// (set) Token: 0x06000990 RID: 2448 RVA: 0x0003977F File Offset: 0x0003797F
	public float StartZoom { get; private set; }

	// Token: 0x17000238 RID: 568
	// (get) Token: 0x06000991 RID: 2449 RVA: 0x00039788 File Offset: 0x00037988
	// (set) Token: 0x06000992 RID: 2450 RVA: 0x00039790 File Offset: 0x00037990
	public float EndZoom { get; private set; }

	// Token: 0x17000239 RID: 569
	// (get) Token: 0x06000993 RID: 2451 RVA: 0x00039799 File Offset: 0x00037999
	// (set) Token: 0x06000994 RID: 2452 RVA: 0x000397A1 File Offset: 0x000379A1
	public float EarlyZoomCoefficient { get; private set; }

	// Token: 0x1700023A RID: 570
	// (get) Token: 0x06000995 RID: 2453 RVA: 0x000397AA File Offset: 0x000379AA
	// (set) Token: 0x06000996 RID: 2454 RVA: 0x000397B2 File Offset: 0x000379B2
	public float LateZoomCoefficient { get; private set; }

	// Token: 0x1700023B RID: 571
	// (get) Token: 0x06000997 RID: 2455 RVA: 0x000397BB File Offset: 0x000379BB
	// (set) Token: 0x06000998 RID: 2456 RVA: 0x000397C3 File Offset: 0x000379C3
	public int ZoomDelay { get; private set; }

	// Token: 0x1700023C RID: 572
	// (get) Token: 0x06000999 RID: 2457 RVA: 0x000397CC File Offset: 0x000379CC
	// (set) Token: 0x0600099A RID: 2458 RVA: 0x000397D4 File Offset: 0x000379D4
	public int ZoomDuration { get; private set; }

	// Token: 0x1700023D RID: 573
	// (get) Token: 0x0600099B RID: 2459 RVA: 0x000397DD File Offset: 0x000379DD
	// (set) Token: 0x0600099C RID: 2460 RVA: 0x000397E5 File Offset: 0x000379E5
	public int StationCapacity { get; private set; }

	// Token: 0x1700023E RID: 574
	// (get) Token: 0x0600099D RID: 2461 RVA: 0x000397EE File Offset: 0x000379EE
	// (set) Token: 0x0600099E RID: 2462 RVA: 0x000397F6 File Offset: 0x000379F6
	public int InterchangeCapacity { get; private set; }

	// Token: 0x1700023F RID: 575
	// (get) Token: 0x0600099F RID: 2463 RVA: 0x000397FF File Offset: 0x000379FF
	// (set) Token: 0x060009A0 RID: 2464 RVA: 0x00039807 File Offset: 0x00037A07
	public float StationSeparationScale { get; private set; }

	// Token: 0x17000240 RID: 576
	// (get) Token: 0x060009A1 RID: 2465 RVA: 0x00039810 File Offset: 0x00037A10
	// (set) Token: 0x060009A2 RID: 2466 RVA: 0x00039818 File Offset: 0x00037A18
	public bool IsEmbarkingQuick { get; private set; }

	// Token: 0x17000241 RID: 577
	// (get) Token: 0x060009A3 RID: 2467 RVA: 0x00039821 File Offset: 0x00037A21
	// (set) Token: 0x060009A4 RID: 2468 RVA: 0x00039829 File Offset: 0x00037A29
	public float PassengerSpawnScale { get; private set; }

	// Token: 0x060009A5 RID: 2469 RVA: 0x00039834 File Offset: 0x00037A34
	private CityDefinition()
	{
		for (int i = 0; i < 4; i++)
		{
			this.requiredAchievements.Add(new List<string>());
		}
		for (int j = 0; j < this.unlockableUpgrades.Length; j++)
		{
			this.unlockableUpgrades[j] = new List<UpgradeDefinition>();
		}
	}

	// Token: 0x17000242 RID: 578
	// (get) Token: 0x060009A6 RID: 2470 RVA: 0x00039934 File Offset: 0x00037B34
	// (set) Token: 0x060009A7 RID: 2471 RVA: 0x0003993C File Offset: 0x00037B3C
	public string Id { get; set; }

	// Token: 0x17000243 RID: 579
	// (get) Token: 0x060009A8 RID: 2472 RVA: 0x00039945 File Offset: 0x00037B45
	// (set) Token: 0x060009A9 RID: 2473 RVA: 0x0003994D File Offset: 0x00037B4D
	public string BaseCityId { get; private set; }

	// Token: 0x17000244 RID: 580
	// (get) Token: 0x060009AA RID: 2474 RVA: 0x00039956 File Offset: 0x00037B56
	// (set) Token: 0x060009AB RID: 2475 RVA: 0x0003995E File Offset: 0x00037B5E
	public CityDefinition AlternateCity { get; set; }

	// Token: 0x17000245 RID: 581
	// (get) Token: 0x060009AC RID: 2476 RVA: 0x00039967 File Offset: 0x00037B67
	// (set) Token: 0x060009AD RID: 2477 RVA: 0x0003996F File Offset: 0x00037B6F
	public string CacheId { get; set; }

	// Token: 0x17000246 RID: 582
	// (get) Token: 0x060009AE RID: 2478 RVA: 0x00039978 File Offset: 0x00037B78
	// (set) Token: 0x060009AF RID: 2479 RVA: 0x00039980 File Offset: 0x00037B80
	public string Version { get; set; }

	// Token: 0x17000247 RID: 583
	// (get) Token: 0x060009B0 RID: 2480 RVA: 0x00039989 File Offset: 0x00037B89
	public LocalizedString LocalizedName
	{
		get
		{
			if (this.IsUgc)
			{
				return this.CustomName;
			}
			return LocaleDatabase.Instance.CurrentLocale.GetString(this.NameId);
		}
	}

	// Token: 0x17000248 RID: 584
	// (get) Token: 0x060009B1 RID: 2481 RVA: 0x000399B4 File Offset: 0x00037BB4
	public bool HasLocalizedName
	{
		get
		{
			return this.LocalizedName.localString != this.LocalName.localString;
		}
	}

	// Token: 0x17000249 RID: 585
	// (get) Token: 0x060009B2 RID: 2482 RVA: 0x000399D4 File Offset: 0x00037BD4
	public LocalizedString LocalName
	{
		get
		{
			if (this.IsUgc)
			{
				return this.CustomLocalName;
			}
			Locale locale = LocaleDatabase.Instance.GetLocale(this.LocaleId);
			if (locale != null)
			{
				return locale.GetString(this.NameId);
			}
			return LocaleDatabase.Instance.FallbackLocale.GetString(this.NameId);
		}
	}

	// Token: 0x1700024A RID: 586
	// (get) Token: 0x060009B3 RID: 2483 RVA: 0x00039A30 File Offset: 0x00037C30
	// (set) Token: 0x060009B4 RID: 2484 RVA: 0x00039A38 File Offset: 0x00037C38
	public StringId NameId { get; private set; }

	// Token: 0x1700024B RID: 587
	// (get) Token: 0x060009B5 RID: 2485 RVA: 0x00039A41 File Offset: 0x00037C41
	// (set) Token: 0x060009B6 RID: 2486 RVA: 0x00039A49 File Offset: 0x00037C49
	public StringId DescriptionId { get; private set; }

	// Token: 0x1700024C RID: 588
	// (get) Token: 0x060009B7 RID: 2487 RVA: 0x00039A52 File Offset: 0x00037C52
	// (set) Token: 0x060009B8 RID: 2488 RVA: 0x00039A5A File Offset: 0x00037C5A
	public StringId CountryId { get; private set; }

	// Token: 0x1700024D RID: 589
	// (get) Token: 0x060009B9 RID: 2489 RVA: 0x00039A63 File Offset: 0x00037C63
	// (set) Token: 0x060009BA RID: 2490 RVA: 0x00039A6B File Offset: 0x00037C6B
	public string LeaderboardName { get; private set; }

	// Token: 0x1700024E RID: 590
	// (get) Token: 0x060009BB RID: 2491 RVA: 0x00039A74 File Offset: 0x00037C74
	// (set) Token: 0x060009BC RID: 2492 RVA: 0x00039A7C File Offset: 0x00037C7C
	public string LocaleId { get; private set; }

	// Token: 0x1700024F RID: 591
	// (get) Token: 0x060009BD RID: 2493 RVA: 0x00039A85 File Offset: 0x00037C85
	// (set) Token: 0x060009BE RID: 2494 RVA: 0x00039A8D File Offset: 0x00037C8D
	public Theme Theme { get; private set; }

	// Token: 0x17000250 RID: 592
	// (get) Token: 0x060009BF RID: 2495 RVA: 0x00039A96 File Offset: 0x00037C96
	// (set) Token: 0x060009C0 RID: 2496 RVA: 0x00039A9E File Offset: 0x00037C9E
	public int Order { get; private set; }

	// Token: 0x17000251 RID: 593
	// (get) Token: 0x060009C1 RID: 2497 RVA: 0x00039AA7 File Offset: 0x00037CA7
	// (set) Token: 0x060009C2 RID: 2498 RVA: 0x00039AAF File Offset: 0x00037CAF
	public bool IsDisabled { get; private set; }

	// Token: 0x17000252 RID: 594
	// (get) Token: 0x060009C3 RID: 2499 RVA: 0x00039AB8 File Offset: 0x00037CB8
	// (set) Token: 0x060009C4 RID: 2500 RVA: 0x00039AC0 File Offset: 0x00037CC0
	public Vector2 Origin { get; private set; }

	// Token: 0x17000253 RID: 595
	// (get) Token: 0x060009C5 RID: 2501 RVA: 0x00039AC9 File Offset: 0x00037CC9
	// (set) Token: 0x060009C6 RID: 2502 RVA: 0x00039AD1 File Offset: 0x00037CD1
	public Rect StartArea { get; private set; }

	// Token: 0x17000254 RID: 596
	// (get) Token: 0x060009C7 RID: 2503 RVA: 0x00039ADA File Offset: 0x00037CDA
	// (set) Token: 0x060009C8 RID: 2504 RVA: 0x00039AE2 File Offset: 0x00037CE2
	public float FadeDuration { get; private set; }

	// Token: 0x17000255 RID: 597
	// (get) Token: 0x060009C9 RID: 2505 RVA: 0x00039AEB File Offset: 0x00037CEB
	// (set) Token: 0x060009CA RID: 2506 RVA: 0x00039AF3 File Offset: 0x00037CF3
	public float FadeOffset { get; private set; }

	// Token: 0x17000256 RID: 598
	// (get) Token: 0x060009CB RID: 2507 RVA: 0x00039AFC File Offset: 0x00037CFC
	// (set) Token: 0x060009CC RID: 2508 RVA: 0x00039B04 File Offset: 0x00037D04
	public CrossingStyle CrossingStyle { get; private set; }

	// Token: 0x17000257 RID: 599
	// (get) Token: 0x060009CD RID: 2509 RVA: 0x00039B0D File Offset: 0x00037D0D
	// (set) Token: 0x060009CE RID: 2510 RVA: 0x00039B15 File Offset: 0x00037D15
	public bool IsUgc { get; private set; }

	// Token: 0x17000258 RID: 600
	// (get) Token: 0x060009CF RID: 2511 RVA: 0x00039B1E File Offset: 0x00037D1E
	// (set) Token: 0x060009D0 RID: 2512 RVA: 0x00039B26 File Offset: 0x00037D26
	public bool FromSteam { get; private set; }

	// Token: 0x17000259 RID: 601
	// (get) Token: 0x060009D1 RID: 2513 RVA: 0x00039B2F File Offset: 0x00037D2F
	// (set) Token: 0x060009D2 RID: 2514 RVA: 0x00039B37 File Offset: 0x00037D37
	public LocalizedString CustomName { get; private set; }

	// Token: 0x1700025A RID: 602
	// (get) Token: 0x060009D3 RID: 2515 RVA: 0x00039B40 File Offset: 0x00037D40
	// (set) Token: 0x060009D4 RID: 2516 RVA: 0x00039B48 File Offset: 0x00037D48
	public LocalizedString CustomDescription { get; private set; }

	// Token: 0x1700025B RID: 603
	// (get) Token: 0x060009D5 RID: 2517 RVA: 0x00039B51 File Offset: 0x00037D51
	// (set) Token: 0x060009D6 RID: 2518 RVA: 0x00039B59 File Offset: 0x00037D59
	public LocalizedString CustomLocalName { get; private set; }

	// Token: 0x1700025C RID: 604
	// (get) Token: 0x060009D7 RID: 2519 RVA: 0x00039B62 File Offset: 0x00037D62
	// (set) Token: 0x060009D8 RID: 2520 RVA: 0x00039B6A File Offset: 0x00037D6A
	public List<int> MaxLocomotivesPerLine { get; private set; }

	// Token: 0x060009D9 RID: 2521 RVA: 0x00039B74 File Offset: 0x00037D74
	public int InitialUpgradeCount(AssetType assetType)
	{
		int num = 0;
		for (int i = 0; i < this.initialUpgrades.Count; i++)
		{
			if (this.initialUpgrades[i] == assetType)
			{
				num++;
			}
		}
		return num;
	}

	// Token: 0x1700025D RID: 605
	// (get) Token: 0x060009DA RID: 2522 RVA: 0x00039BB0 File Offset: 0x00037DB0
	public List<List<AssetType>> AllowedTrains
	{
		get
		{
			if (!this.IsUgc && this.allowedTrains == null)
			{
				this.allowedTrains = new List<List<AssetType>>();
				for (int i = 0; i < 7; i++)
				{
					List<AssetType> list = new List<AssetType>();
					list.Add(AssetType.Locomotive);
					list.Add(AssetType.Tram);
					list.Add(AssetType.Shinkansen);
					list.Add(AssetType.Carriage);
					list.Add(AssetType.Crossing);
					this.allowedTrains.Add(list);
				}
			}
			return this.allowedTrains;
		}
	}

	// Token: 0x1700025E RID: 606
	// (get) Token: 0x060009DB RID: 2523 RVA: 0x00039C1F File Offset: 0x00037E1F
	// (set) Token: 0x060009DC RID: 2524 RVA: 0x00039C27 File Offset: 0x00037E27
	public List<LineDefinition> PermanentLineDefinitions { get; private set; }

	// Token: 0x1700025F RID: 607
	// (get) Token: 0x060009DD RID: 2525 RVA: 0x00039C30 File Offset: 0x00037E30
	public int PermanentLineCount
	{
		get
		{
			if (this.PermanentLineDefinitions == null)
			{
				return 0;
			}
			int num = 0;
			for (int i = 0; i < this.PermanentLineDefinitions.Count; i++)
			{
				if (this.PermanentLineDefinitions[i] != null)
				{
					num++;
				}
			}
			return num;
		}
	}

	// Token: 0x17000260 RID: 608
	// (get) Token: 0x060009DE RID: 2526 RVA: 0x00039C72 File Offset: 0x00037E72
	// (set) Token: 0x060009DF RID: 2527 RVA: 0x00039C7A File Offset: 0x00037E7A
	public List<List<AssetType>> PermanentLineAssets { get; private set; }

	// Token: 0x060009E0 RID: 2528 RVA: 0x00039C84 File Offset: 0x00037E84
	public int PermanentLineAssetCount(AssetType assetType)
	{
		if (this.PermanentLineAssets == null)
		{
			return 0;
		}
		int num = 0;
		for (int i = 0; i < this.PermanentLineAssets.Count; i++)
		{
			if (this.PermanentLineAssets[i] != null)
			{
				for (int j = 0; j < this.PermanentLineAssets[i].Count; j++)
				{
					if (this.PermanentLineAssets[i][j] == assetType)
					{
						num++;
					}
				}
			}
		}
		return num;
	}

	// Token: 0x17000261 RID: 609
	// (get) Token: 0x060009E1 RID: 2529 RVA: 0x00039CF7 File Offset: 0x00037EF7
	// (set) Token: 0x060009E2 RID: 2530 RVA: 0x00039CFF File Offset: 0x00037EFF
	public List<bool> CanEditLines { get; private set; }

	// Token: 0x17000262 RID: 610
	// (get) Token: 0x060009E3 RID: 2531 RVA: 0x00039D08 File Offset: 0x00037F08
	// (set) Token: 0x060009E4 RID: 2532 RVA: 0x00039D10 File Offset: 0x00037F10
	public List<bool> CanEditTrains { get; private set; }

	// Token: 0x17000263 RID: 611
	// (get) Token: 0x060009E5 RID: 2533 RVA: 0x00039D19 File Offset: 0x00037F19
	// (set) Token: 0x060009E6 RID: 2534 RVA: 0x00039D21 File Offset: 0x00037F21
	public List<List<UpgradeDefinition>> CustomUpgradeDefinitions { get; private set; }

	// Token: 0x17000264 RID: 612
	// (get) Token: 0x060009E7 RID: 2535 RVA: 0x00039D2A File Offset: 0x00037F2A
	// (set) Token: 0x060009E8 RID: 2536 RVA: 0x00039D32 File Offset: 0x00037F32
	public List<int> NumberUpgradeOptions { get; private set; }

	// Token: 0x17000265 RID: 613
	// (get) Token: 0x060009E9 RID: 2537 RVA: 0x00039D3B File Offset: 0x00037F3B
	// (set) Token: 0x060009EA RID: 2538 RVA: 0x00039D43 File Offset: 0x00037F43
	public bool UsesGrid { get; private set; }

	// Token: 0x17000266 RID: 614
	// (get) Token: 0x060009EB RID: 2539 RVA: 0x00039D4C File Offset: 0x00037F4C
	// (set) Token: 0x060009EC RID: 2540 RVA: 0x00039D54 File Offset: 0x00037F54
	public int LineCount { get; private set; }

	// Token: 0x17000267 RID: 615
	// (get) Token: 0x060009ED RID: 2541 RVA: 0x00039D5D File Offset: 0x00037F5D
	// (set) Token: 0x060009EE RID: 2542 RVA: 0x00039D65 File Offset: 0x00037F65
	public bool HidePermanentLines { get; private set; }

	// Token: 0x17000268 RID: 616
	// (get) Token: 0x060009EF RID: 2543 RVA: 0x00039D6E File Offset: 0x00037F6E
	// (set) Token: 0x060009F0 RID: 2544 RVA: 0x00039D76 File Offset: 0x00037F76
	public string AudioLoadoutId { get; private set; }

	// Token: 0x17000269 RID: 617
	// (get) Token: 0x060009F1 RID: 2545 RVA: 0x00039D7F File Offset: 0x00037F7F
	public AudioLoadout AudioLoadout
	{
		get
		{
			if (this.AudioLoadoutId == null)
			{
				return null;
			}
			return AudioSystem.Instance.Database.GetLoadout(this.AudioLoadoutId);
		}
	}

	// Token: 0x060009F2 RID: 2546 RVA: 0x00039DA0 File Offset: 0x00037FA0
	public string GetLeaderboardName(GameMode mode)
	{
		if (mode == GameMode.EXTREME)
		{
			return this.LeaderboardName + " (Extreme)";
		}
		return this.LeaderboardName;
	}

	// Token: 0x060009F3 RID: 2547 RVA: 0x00039DBD File Offset: 0x00037FBD
	public string GetLeaderboardId(GameMode mode)
	{
		return this.GetLeaderboardName(mode);
	}

	// Token: 0x060009F4 RID: 2548 RVA: 0x00039DC6 File Offset: 0x00037FC6
	public CityAreaDefinition GetCityArea(int index)
	{
		return this.cityAreas[index];
	}

	// Token: 0x1700026A RID: 618
	// (get) Token: 0x060009F5 RID: 2549 RVA: 0x00039DD4 File Offset: 0x00037FD4
	public int CityAreaCount
	{
		get
		{
			return this.cityAreas.Count;
		}
	}

	// Token: 0x060009F6 RID: 2550 RVA: 0x00039DE1 File Offset: 0x00037FE1
	public Vector2 GetPoint(string id)
	{
		return this.points[id];
	}

	// Token: 0x060009F7 RID: 2551 RVA: 0x00039DEF File Offset: 0x00037FEF
	public ObstacleDefinition GetObstacle(int index)
	{
		return this.obstacles[index];
	}

	// Token: 0x1700026B RID: 619
	// (get) Token: 0x060009F8 RID: 2552 RVA: 0x00039DFD File Offset: 0x00037FFD
	public int ObstacleCount
	{
		get
		{
			return this.obstacles.Count;
		}
	}

	// Token: 0x1700026C RID: 620
	// (get) Token: 0x060009F9 RID: 2553 RVA: 0x00039E0A File Offset: 0x0003800A
	public ObstacleHull ObstacleHull
	{
		get
		{
			return this.obstacleHull;
		}
	}

	// Token: 0x060009FA RID: 2554 RVA: 0x00039E12 File Offset: 0x00038012
	public StationDefinition GetStation(int index)
	{
		return this.stations[index];
	}

	// Token: 0x060009FB RID: 2555 RVA: 0x00039E20 File Offset: 0x00038020
	public StationDefinition GetStationByTag(string tag)
	{
		for (int i = 0; i < this.stations.Count; i++)
		{
			if (this.stations[i].Tag.Equals(tag))
			{
				return this.stations[i];
			}
		}
		return null;
	}

	// Token: 0x1700026D RID: 621
	// (get) Token: 0x060009FC RID: 2556 RVA: 0x00039E6A File Offset: 0x0003806A
	public int StationCount
	{
		get
		{
			return this.stations.Count;
		}
	}

	// Token: 0x060009FD RID: 2557 RVA: 0x00039E78 File Offset: 0x00038078
	public int StationTypeCount(StationType stationType)
	{
		int num = 0;
		for (int i = 0; i < this.stations.Count; i++)
		{
			if (this.stations[i].Type == stationType)
			{
				num++;
			}
		}
		return num;
	}

	// Token: 0x060009FE RID: 2558 RVA: 0x00039EB6 File Offset: 0x000380B6
	public UpgradeDefinition GetUnlockableUpgrade(int groupIndex, int upgradeIndex)
	{
		if (this.IsUgc && this.CustomUpgradeDefinitions != null)
		{
			return this.CustomUpgradeDefinitions[groupIndex][upgradeIndex];
		}
		return this.unlockableUpgrades[groupIndex][upgradeIndex];
	}

	// Token: 0x060009FF RID: 2559 RVA: 0x00039EEC File Offset: 0x000380EC
	public UpgradeDefinition GetUnlockableUpgrade(int groupIndex, AssetType assetType)
	{
		if (this.IsUgc && this.CustomUpgradeDefinitions != null)
		{
			for (int i = 0; i < this.CustomUpgradeDefinitions[groupIndex].Count; i++)
			{
				if (this.CustomUpgradeDefinitions[groupIndex][i].Type == assetType)
				{
					return this.CustomUpgradeDefinitions[groupIndex][i];
				}
			}
		}
		for (int j = 0; j < this.unlockableUpgrades[groupIndex].Count; j++)
		{
			if (this.unlockableUpgrades[groupIndex][j].Type == assetType)
			{
				return this.unlockableUpgrades[groupIndex][j];
			}
		}
		return null;
	}

	// Token: 0x06000A00 RID: 2560 RVA: 0x00039F90 File Offset: 0x00038190
	public int GetUnlockableUpgradeCount(int groupIndex)
	{
		if (this.IsUgc && this.CustomUpgradeDefinitions != null && this.CustomUpgradeDefinitions.Count > groupIndex)
		{
			return this.CustomUpgradeDefinitions[groupIndex].Count;
		}
		return this.unlockableUpgrades[groupIndex].Count;
	}

	// Token: 0x1700026E RID: 622
	// (get) Token: 0x06000A01 RID: 2561 RVA: 0x00039FCF File Offset: 0x000381CF
	public bool HasFerries
	{
		get
		{
			return this.hasFerries;
		}
	}

	// Token: 0x1700026F RID: 623
	// (get) Token: 0x06000A02 RID: 2562 RVA: 0x00039FD7 File Offset: 0x000381D7
	public List<ScheduleDefinition> StationSpawnSchedules
	{
		get
		{
			return this.stationSpawnSchedules;
		}
	}

	// Token: 0x17000270 RID: 624
	// (get) Token: 0x06000A03 RID: 2563 RVA: 0x00039FDF File Offset: 0x000381DF
	public List<StationType> SpecialStationSpawns
	{
		get
		{
			return this.specialStationSpawns;
		}
	}

	// Token: 0x17000271 RID: 625
	// (get) Token: 0x06000A04 RID: 2564 RVA: 0x00039FE7 File Offset: 0x000381E7
	// (set) Token: 0x06000A05 RID: 2565 RVA: 0x00039FEF File Offset: 0x000381EF
	public TrainDefinition TrainDefinition { get; private set; }

	// Token: 0x06000A06 RID: 2566 RVA: 0x00039FF8 File Offset: 0x000381F8
	public bool IsUnlocked(GameMode mode)
	{
		if (Main.IsExhibition)
		{
			return true;
		}
		if (this.requiredAchievements[(int)mode].Count == 0)
		{
			return true;
		}
		if (Main.IsRetailDemo)
		{
			return false;
		}
		for (int i = 0; i < this.requiredAchievements[(int)mode].Count; i++)
		{
			if (Profile.Instance.IsAchievementCompleted(this.requiredAchievements[(int)mode][i], false))
			{
				return true;
			}
		}
		return this.IsUgc;
	}

	// Token: 0x06000A07 RID: 2567 RVA: 0x0003A070 File Offset: 0x00038270
	public LocalizedString UnlockRequirements(GameMode mode)
	{
		Locale locale = LocaleDatabase.Instance.CurrentLocale;
		string text = "";
		if (Main.IsRetailDemo)
		{
			return locale.GetString(StringId.DEMO_DISABLED_FEATURE);
		}
		if (this.requiredAchievements[(int)mode].Count > 0)
		{
			AchievementType achievementType = AchievementType.Score;
			bool flag = false;
			bool flag2 = mode != GameMode.CLASSIC && mode != GameMode.EXTREME;
			int num = 0;
			int num2 = 0;
			List<string> list = new List<string>();
			StringId stringId = StringId.NONE;
			for (int i = 0; i < this.requiredAchievements[(int)mode].Count; i++)
			{
				AchievementDefinition achievementDefinition = AchievementDatabase.Instance[this.requiredAchievements[(int)mode][i]];
				list.Add(LocaleDatabase.Instance.CurrentLocale.DativeFormat(CityDatabase.Instance[achievementDefinition.CityId].LocalizedName.localString));
				if (achievementDefinition.RestrictionDescription != StringId.NONE)
				{
					stringId = achievementDefinition.RestrictionDescription;
				}
				flag = achievementDefinition.CityId == this.Id;
				achievementType = achievementDefinition.Type;
				if (achievementDefinition.Type == AchievementType.Score)
				{
					num = achievementDefinition.Score;
				}
				else
				{
					num2 = achievementDefinition.Day;
				}
			}
			Dictionary<StringParameterId, string> dictionary = new Dictionary<StringParameterId, string>();
			StringId stringId2;
			if (achievementType == AchievementType.Score)
			{
				stringId2 = (flag ? StringId.UNLOCK_REQUIREMENTS_SCORE_MODE : (flag2 ? StringId.UNLOCK_REQUIREMENTS_SCORE_CITY_MODE : StringId.UNLOCK_REQUIREMENTS_SCORE_CITY));
				dictionary[StringParameterId.SCORE] = num.ToString();
			}
			else if (num2 % 7 == 0)
			{
				stringId2 = (flag ? StringId.UNLOCK_REQUIREMENTS_WEEK_MODE : (flag2 ? StringId.UNLOCK_REQUIREMENTS_WEEK_CITY_MODE : StringId.UNLOCK_REQUIREMENTS_WEEK_CITY));
				dictionary[StringParameterId.WEEK] = (num2 / 7 + 1).ToString();
			}
			else
			{
				stringId2 = (flag ? StringId.UNLOCK_REQUIREMENTS_DAY_MODE : (flag2 ? StringId.UNLOCK_REQUIREMENTS_DAY_CITY_MODE : StringId.UNLOCK_REQUIREMENTS_DAY_CITY));
				dictionary[StringParameterId.DAY] = num2.ToString();
			}
			if (stringId2 == StringId.UNLOCK_REQUIREMENTS_SCORE_CITY || stringId2 == StringId.UNLOCK_REQUIREMENTS_WEEK_CITY || stringId2 == StringId.UNLOCK_REQUIREMENTS_DAY_CITY || stringId2 == StringId.UNLOCK_REQUIREMENTS_SCORE_CITY_MODE || stringId2 == StringId.UNLOCK_REQUIREMENTS_WEEK_CITY_MODE || stringId2 == StringId.UNLOCK_REQUIREMENTS_DAY_CITY_MODE)
			{
				string text2;
				if (list.Count == 1)
				{
					text2 = list[0];
				}
				else if (list.Count == 2)
				{
					text2 = LocaleDatabase.Instance.CurrentLocale.GetString(new StringKey(StringId.TWO_CITIES_FINAL, new Dictionary<StringParameterId, string>
					{
						{
							StringParameterId.ONE,
							list[0]
						},
						{
							StringParameterId.TWO,
							list[1]
						}
					})).localString;
				}
				else
				{
					text2 = list[0];
					list.RemoveAt(0);
					while (list.Count > 2)
					{
						text2 = LocaleDatabase.Instance.CurrentLocale.GetString(new StringKey(StringId.TWO_CITIES_LIST, new Dictionary<StringParameterId, string>
						{
							{
								StringParameterId.ONE,
								text2
							},
							{
								StringParameterId.TWO,
								list[0]
							}
						})).localString;
						list.RemoveAt(0);
					}
					text2 = LocaleDatabase.Instance.CurrentLocale.GetString(new StringKey(StringId.THREE_CITIES_FINAL, new Dictionary<StringParameterId, string>
					{
						{
							StringParameterId.ONE,
							text2
						},
						{
							StringParameterId.TWO,
							list[0]
						},
						{
							StringParameterId.THREE,
							list[1]
						}
					})).localString;
				}
				dictionary[StringParameterId.CITY] = text2;
			}
			if (flag2 || flag)
			{
				dictionary[StringParameterId.MODE] = LocaleDatabase.Instance.CurrentLocale.LocativeFormat(LocaleDatabase.Instance.CurrentLocale.GetNoun(new StringKey(StringId.CLASSIC, null)));
			}
			bool flag3 = true;
			if (LocaleDatabase.Instance.CurrentLocale.GetString(new StringKey(stringId2, null)).localString.Contains("{REQUIREMENT}"))
			{
				flag3 = false;
				if (stringId != StringId.NONE)
				{
					dictionary[StringParameterId.REQUIREMENT] = LocaleDatabase.Instance.CurrentLocale.GetString(new StringKey(stringId, null)).localString;
				}
				else
				{
					dictionary[StringParameterId.REQUIREMENT] = "";
				}
			}
			LocalizedString @string = LocaleDatabase.Instance.CurrentLocale.GetString(new StringKey(stringId2, dictionary));
			locale = @string.locale;
			text = @string.localString;
			if (flag3 && stringId != StringId.NONE)
			{
				if (text[text.Length - 1] == '.')
				{
					text = text.Substring(0, text.Length - 1);
				}
				text += LocaleDatabase.Instance.CurrentLocale.GetString(new StringKey(stringId, null)).localString;
			}
		}
		return new LocalizedString(locale, text);
	}

	// Token: 0x06000A08 RID: 2568 RVA: 0x0003A4C0 File Offset: 0x000386C0
	public bool IsDependentOnAchievement(GameMode mode, string achievementId)
	{
		for (int i = 0; i < this.requiredAchievements[(int)mode].Count; i++)
		{
			if (this.requiredAchievements[(int)mode][i] == achievementId)
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x06000A09 RID: 2569 RVA: 0x0003A506 File Offset: 0x00038706
	public bool RequiresAchievement(GameMode mode)
	{
		return this.requiredAchievements[(int)mode].Count > 0;
	}

	// Token: 0x17000272 RID: 626
	// (get) Token: 0x06000A0A RID: 2570 RVA: 0x0003A51C File Offset: 0x0003871C
	public FGeo PreviewObstacleBodyGeo
	{
		get
		{
			return this.previewObstacleBodyGeo;
		}
	}

	// Token: 0x17000273 RID: 627
	// (get) Token: 0x06000A0B RID: 2571 RVA: 0x0003A524 File Offset: 0x00038724
	public FGeo PreviewIslandBodyGeo
	{
		get
		{
			return this.previewIslandBodyGeo;
		}
	}

	// Token: 0x17000274 RID: 628
	// (get) Token: 0x06000A0C RID: 2572 RVA: 0x0003A52C File Offset: 0x0003872C
	public FGeo PreviewObstacleEdgeGeo
	{
		get
		{
			return this.previewObstacleEdgeGeo;
		}
	}

	// Token: 0x17000275 RID: 629
	// (get) Token: 0x06000A0D RID: 2573 RVA: 0x0003A534 File Offset: 0x00038734
	public FGeo PreviewStationFillGeo
	{
		get
		{
			return this.previewStationFillGeo;
		}
	}

	// Token: 0x17000276 RID: 630
	// (get) Token: 0x06000A0E RID: 2574 RVA: 0x0003A53C File Offset: 0x0003873C
	public FGeo PreviewStationOutlineGeo
	{
		get
		{
			return this.previewStationOutlineGeo;
		}
	}

	// Token: 0x06000A0F RID: 2575 RVA: 0x0003A544 File Offset: 0x00038744
	public FGeo GetPreviewLineGeo(int lineIndex)
	{
		if (this.previewLineGeos == null || lineIndex < 0 || lineIndex >= this.previewLineGeos.Count)
		{
			return null;
		}
		return this.previewLineGeos[lineIndex];
	}

	// Token: 0x06000A10 RID: 2576 RVA: 0x0003A56E File Offset: 0x0003876E
	public int GetPreviewLineIndex(int lineIndex)
	{
		if (this.previewLineIndices == null || lineIndex < 0 || lineIndex >= this.previewLineIndices.Count)
		{
			return -1;
		}
		return this.previewLineIndices[lineIndex];
	}

	// Token: 0x17000277 RID: 631
	// (get) Token: 0x06000A11 RID: 2577 RVA: 0x0003A598 File Offset: 0x00038798
	public int PreviewLineCount
	{
		get
		{
			return this.previewLineGeos.Count;
		}
	}

	// Token: 0x17000278 RID: 632
	// (get) Token: 0x06000A12 RID: 2578 RVA: 0x0003A5A5 File Offset: 0x000387A5
	public Rect PreviewWindow
	{
		get
		{
			return this.previewWindow;
		}
	}

	// Token: 0x17000279 RID: 633
	// (get) Token: 0x06000A13 RID: 2579 RVA: 0x0003A5AD File Offset: 0x000387AD
	public List<StationDefinition> PreviewStations
	{
		get
		{
			return this.previewStations;
		}
	}

	// Token: 0x1700027A RID: 634
	// (get) Token: 0x06000A14 RID: 2580 RVA: 0x0003A5B5 File Offset: 0x000387B5
	public List<LineDefinition> PreviewLines
	{
		get
		{
			return this.previewLines;
		}
	}

	// Token: 0x06000A15 RID: 2581 RVA: 0x0003A5BD File Offset: 0x000387BD
	public TransitionDefinition GetTransition(string transitionId)
	{
		if (this.transitions != null && this.transitions.ContainsKey(transitionId))
		{
			return this.transitions[transitionId];
		}
		return null;
	}

	// Token: 0x1700027B RID: 635
	// (get) Token: 0x06000A16 RID: 2582 RVA: 0x0003A5E3 File Offset: 0x000387E3
	private string StreamPath
	{
		get
		{
			return string.Format("{0}/Resources/Cities/{1}.bytes", Application.dataPath, this.CacheId);
		}
	}

	// Token: 0x06000A17 RID: 2583 RVA: 0x0003A5FA File Offset: 0x000387FA
	public Leaderboard GetLeaderboard(GameMode mode)
	{
		if (this.leaderboards.ContainsKey(mode))
		{
			return this.leaderboards[mode];
		}
		return null;
	}

	// Token: 0x06000A18 RID: 2584 RVA: 0x0003A618 File Offset: 0x00038818
	public void DownloadLeaderboardScores()
	{
		foreach (KeyValuePair<GameMode, Leaderboard> keyValuePair in this.leaderboards)
		{
			keyValuePair.Value.DownloadScores(false);
		}
	}

	// Token: 0x06000A19 RID: 2585 RVA: 0x0003A674 File Offset: 0x00038874
	public void AttachTransitionSprites(Color32 backgroundColor, CityLayer layer)
	{
		if (this.transitionSprites.Count == 0)
		{
			for (int i = 0; i < this.transitionGeos.Count; i++)
			{
				FGeoSprite fgeoSprite = new FGeoSprite(this.transitionGeos[i], Main.Instance.Scene.BackgroundPartitionId, 0, null, -1, null);
				this.transitionSprites.Add(fgeoSprite);
			}
		}
		for (int j = 0; j < this.transitionSprites.Count; j++)
		{
			FGeoSprite fgeoSprite2 = this.transitionSprites[j];
			fgeoSprite2.color = backgroundColor;
			layer.BackgroundLayer.AddChild(fgeoSprite2);
		}
	}

	// Token: 0x06000A1A RID: 2586 RVA: 0x0003A70C File Offset: 0x0003890C
	public void RegisterUpgrades(AssetDatabase assetDatabase)
	{
		for (int i = 0; i < this.initialUpgrades.Count; i++)
		{
			assetDatabase.AddAsset(this.initialUpgrades[i], true);
		}
	}

	// Token: 0x06000A1B RID: 2587 RVA: 0x0003A744 File Offset: 0x00038944
	public static CityDefinition Load(string cityFilename, bool ignoreBinary = false)
	{
		global::Metro.Debug.Log("CityDefinition: Loading {0}.", new object[] { cityFilename });
		TextAsset textAsset = null;
		if (!ignoreBinary)
		{
			textAsset = Resources.Load("Cities/" + cityFilename) as TextAsset;
		}
		if (textAsset == null)
		{
			return null;
		}
		CityDefinition cityDefinition = null;
		if (textAsset != null)
		{
			using (BinaryReader binaryReader = new BinaryReader(new MemoryStream(textAsset.bytes, false)))
			{
				binaryReader.ReadString();
				if (cityDefinition == null)
				{
					cityDefinition = CityDefinition.FromStream(binaryReader);
				}
			}
		}
		if (cityDefinition == null)
		{
			global::Metro.Debug.LogWarning("CityDefinition: Failed to load {0}.", new object[] { cityFilename });
		}
		return cityDefinition;
	}

	// Token: 0x06000A1C RID: 2588 RVA: 0x0003A7F0 File Offset: 0x000389F0
	public static CityDefinition FromStream(BinaryReader reader)
	{
		CityDefinition cityDefinition = new CityDefinition();
		cityDefinition.IsUgc = false;
		cityDefinition.Id = reader.ReadString();
		if (reader.ReadBoolean())
		{
			cityDefinition.BaseCityId = reader.ReadString();
		}
		cityDefinition.CacheId = reader.ReadString();
		cityDefinition.NameId = (StringId)reader.ReadInt32();
		cityDefinition.CountryId = (StringId)reader.ReadInt32();
		cityDefinition.DescriptionId = (StringId)reader.ReadInt32();
		if (reader.ReadBoolean())
		{
			cityDefinition.LeaderboardName = reader.ReadString();
		}
		if (reader.ReadBoolean())
		{
			cityDefinition.LocaleId = reader.ReadString();
		}
		cityDefinition.Theme = ThemeDatabase.Instance[reader.ReadString()];
		cityDefinition.Order = reader.ReadInt32();
		cityDefinition.IsDisabled = reader.ReadBoolean();
		for (int i = 0; i < 4; i++)
		{
			int num = reader.ReadInt32();
			for (int j = 0; j < num; j++)
			{
				cityDefinition.requiredAchievements[i].Add(reader.ReadString());
			}
		}
		cityDefinition.LineCount = reader.ReadInt32();
		cityDefinition.CrossingStyle = (CrossingStyle)reader.ReadInt32();
		cityDefinition.Origin = new Vector2(reader.ReadSingle(), reader.ReadSingle());
		cityDefinition.StartArea = new Rect(reader.ReadSingle(), reader.ReadSingle(), reader.ReadSingle(), reader.ReadSingle());
		cityDefinition.StartZoom = reader.ReadSingle();
		cityDefinition.EndZoom = reader.ReadSingle();
		cityDefinition.EarlyZoomCoefficient = reader.ReadSingle();
		cityDefinition.LateZoomCoefficient = reader.ReadSingle();
		cityDefinition.ZoomDelay = reader.ReadInt32();
		cityDefinition.ZoomDuration = reader.ReadInt32();
		cityDefinition.FadeOffset = reader.ReadSingle();
		cityDefinition.FadeDuration = reader.ReadSingle();
		int num2 = reader.ReadInt32();
		for (int k = 0; k < num2; k++)
		{
			cityDefinition.initialUpgrades.Add((AssetType)reader.ReadInt32());
		}
		for (int l = 0; l < 2; l++)
		{
			int num3 = reader.ReadInt32();
			for (int m = 0; m < num3; m++)
			{
				cityDefinition.unlockableUpgrades[l].Add(UpgradeDefinition.FromStream(reader));
			}
		}
		int num4 = reader.ReadInt32();
		for (int n = 0; n < num4; n++)
		{
			cityDefinition.stations.Add(StationDefinition.FromStream(reader));
		}
		int num5 = reader.ReadInt32();
		for (int num6 = 0; num6 < num5; num6++)
		{
			string text = reader.ReadString();
			cityDefinition.points[text] = new Vector2(reader.ReadSingle(), reader.ReadSingle());
		}
		cityDefinition.TrainDefinition = TrainDatabase.Instance[reader.ReadString()];
		cityDefinition.StationCapacity = reader.ReadInt32();
		cityDefinition.InterchangeCapacity = reader.ReadInt32();
		cityDefinition.StationSeparationScale = reader.ReadSingle();
		cityDefinition.IsEmbarkingQuick = reader.ReadBoolean();
		cityDefinition.PassengerSpawnScale = reader.ReadSingle();
		int num7 = reader.ReadInt32();
		if (num7 > 0)
		{
			cityDefinition.transitions = new Dictionary<string, TransitionDefinition>();
			for (int num8 = 0; num8 < num7; num8++)
			{
				string text2 = reader.ReadString();
				cityDefinition.transitions[text2] = TransitionDefinition.FromStream(reader);
			}
		}
		int num9 = reader.ReadInt32();
		for (int num10 = 0; num10 < num9; num10++)
		{
			cityDefinition.stationSpawnSchedules.Add(ScheduleDefinition.FromStream(reader));
		}
		int num11 = reader.ReadInt32();
		for (int num12 = 0; num12 < num11; num12++)
		{
			cityDefinition.specialStationSpawns.Add((StationType)reader.ReadInt32());
		}
		cityDefinition.StationSpawnCooldown = reader.ReadInt32();
		int num13 = reader.ReadInt32();
		for (int num14 = 0; num14 < num13; num14++)
		{
			cityDefinition.cityAreas.Add(CityAreaDefinition.FromStream(reader));
		}
		int num15 = reader.ReadInt32();
		for (int num16 = 0; num16 < num15; num16++)
		{
			cityDefinition.obstacles.Add(ObstacleDefinition.FromStream(reader, cityDefinition));
		}
		int num17 = reader.ReadInt32();
		for (int num18 = 0; num18 < num17; num18++)
		{
			cityDefinition.transitionGeos.Add(FGeo.FromStream(reader));
		}
		cityDefinition.AudioLoadoutId = reader.ReadString();
		cityDefinition.previewWindow = new Rect(reader.ReadSingle(), reader.ReadSingle(), reader.ReadSingle(), reader.ReadSingle());
		if (reader.ReadBoolean())
		{
			cityDefinition.previewObstacleBodyGeo = FGeo.FromStream(reader);
		}
		if (reader.ReadBoolean())
		{
			cityDefinition.previewIslandBodyGeo = FGeo.FromStream(reader);
		}
		if (reader.ReadBoolean())
		{
			cityDefinition.previewObstacleEdgeGeo = FGeo.FromStream(reader);
		}
		if (reader.ReadBoolean())
		{
			cityDefinition.previewStationFillGeo = FGeo.FromStream(reader);
		}
		if (reader.ReadBoolean())
		{
			cityDefinition.previewStationOutlineGeo = FGeo.FromStream(reader);
		}
		int num19 = reader.ReadInt32();
		for (int num20 = 0; num20 < num19; num20++)
		{
			cityDefinition.previewLineIndices.Add(reader.ReadInt32());
			cityDefinition.previewLineGeos.Add(FGeo.FromStream(reader));
		}
		cityDefinition.obstacleHull = ObstacleHull.FromStream(reader);
		cityDefinition.OnLoad();
		return cityDefinition;
	}

	// Token: 0x06000A1D RID: 2589 RVA: 0x0003ACC4 File Offset: 0x00038EC4
	public static CityDefinition FromUGC(JSON.Dictionary dictionary, string ugcId, bool fromSteam = false, string ugcPath = null, string leaderboardHash = null)
	{
		if (dictionary == null)
		{
			return null;
		}
		CityDefinition cityDefinition2;
		try
		{
			CityDefinition cityDefinition = new CityDefinition();
			cityDefinition.IsUgc = true;
			cityDefinition.FromSteam = fromSteam;
			cityDefinition.Id = string.Format("{0}-{1}", ugcId, dictionary.GetString("id"));
			global::Metro.Debug.Log("CityDefinition.FromUGC: Loading " + cityDefinition.Id + " from JSON.");
			cityDefinition.NameId = StringId.UGC_DEFAULT;
			cityDefinition.CountryId = StringId.UGC_DEFAULT;
			cityDefinition.DescriptionId = StringId.UGC_DEFAULT;
			cityDefinition.LeaderboardName = "ugc-" + ugcId + "-" + leaderboardHash;
			cityDefinition.LocaleId = (dictionary.ContainsKey("localeId") ? dictionary.GetString("localeId") : "en_US");
			if (LocaleDatabase.Instance.GetLocale(cityDefinition.LocaleId) == null)
			{
				cityDefinition.LocaleId = "en_US";
			}
			cityDefinition.CustomName = new LocalizedString(LocaleDatabase.Instance.GetLocale(cityDefinition.LocaleId), dictionary.ContainsKey("customName") ? dictionary.GetString("customName") : "My Map");
			string text = (dictionary.ContainsKey("customLocalNameLocale") ? dictionary.GetString("customLocalNameLocale") : cityDefinition.LocaleId);
			if (LocaleDatabase.Instance.GetLocale(text) == null)
			{
				text = "en_US";
			}
			cityDefinition.CustomLocalName = (dictionary.ContainsKey("customLocalName") ? new LocalizedString(LocaleDatabase.Instance.GetLocale(text), dictionary.GetString("customLocalName")) : cityDefinition.CustomName);
			cityDefinition.CustomDescription = new LocalizedString(LocaleDatabase.Instance.GetLocale(cityDefinition.LocaleId), dictionary.ContainsKey("customDescription") ? dictionary.GetString("customDescription") : "A new map.");
			string @string = dictionary.GetString("theme");
			if (@string != null)
			{
				cityDefinition.Theme = ThemeDatabase.Instance[@string];
				if (cityDefinition.Theme == null)
				{
					cityDefinition.Theme = ThemeDatabase.Instance[string.Format("{0}-{1}", ugcId, @string)];
				}
				if (cityDefinition.Theme == null)
				{
					global::Metro.Debug.Log("CityDefinition.FromUGC: Failed to find a theme named {0}. Using default theme.", new object[] { @string });
					cityDefinition.Theme = ThemeDatabase.Instance.MenuTheme;
				}
			}
			else
			{
				global::Metro.Debug.Log("CityDefinition.FromUGC: No \"theme\" field found. Using default theme.");
				cityDefinition.Theme = ThemeDatabase.Instance.MenuTheme;
			}
			cityDefinition.Order = 0;
			cityDefinition.IsDisabled = false;
			if (!dictionary.ContainsKey("lineCount"))
			{
				global::Metro.Debug.Log("CityDefinition.FromUGC: Failed to find \"lineCount\".");
				cityDefinition2 = null;
			}
			else
			{
				cityDefinition.LineCount = dictionary.GetInt("lineCount", 5);
				if (cityDefinition.LineCount < 1)
				{
					global::Metro.Debug.Log("CityDefinition.FromUGC: \"lineCount\" cannot be below 1.");
					cityDefinition.LineCount = 1;
				}
				if (cityDefinition.LineCount > 20)
				{
					global::Metro.Debug.Log("CityDefinition.FromUGC: \"lineCount\" cannot be higher than 20.");
					cityDefinition.LineCount = 20;
				}
				if (cityDefinition.Theme.LineCount < cityDefinition.LineCount)
				{
					global::Metro.Debug.Log("CityDefinition.FromUGC: Failed to find enough line colours for city {0} in theme {1}.", new object[]
					{
						cityDefinition.Id,
						cityDefinition.Theme.Name
					});
					cityDefinition2 = null;
				}
				else
				{
					cityDefinition.HidePermanentLines = dictionary.GetBool("hidePermanentLines") || dictionary.GetBool("hidepermanentlines");
					if (dictionary.ContainsKey("crossingStyle") && dictionary.GetString("crossingStyle").Equals("Bridge"))
					{
						cityDefinition.CrossingStyle = CrossingStyle.Bridge;
					}
					else
					{
						cityDefinition.CrossingStyle = CrossingStyle.Tunnel;
					}
					cityDefinition.Origin = new Vector2(0f, 0f);
					JSON.Array array = dictionary.GetArray("origin");
					if (array != null && array.Count >= 2)
					{
						cityDefinition.Origin = new Vector2((float)array.GetInt(0), (float)array.GetInt(1));
					}
					cityDefinition.StartArea = new Rect(0f, 0f, 0f, 0f);
					JSON.Dictionary dictionary2 = dictionary.GetDictionary("startArea");
					if (dictionary2 != null)
					{
						JSON.Array array2 = dictionary2.GetArray("rightBottom");
						JSON.Array array3 = dictionary2.GetArray("leftTop");
						if (array2 != null && array3 != null && array2.Count >= 2 && array3.Count >= 2)
						{
							cityDefinition.StartArea = new Rect(array2.GetFloat(0), array2.GetFloat(1), array3.GetFloat(0), array3.GetFloat(1));
						}
					}
					cityDefinition.StartZoom = 1.2f;
					cityDefinition.EndZoom = 0.8f;
					cityDefinition.EarlyZoomCoefficient = 1f;
					cityDefinition.LateZoomCoefficient = 1f;
					cityDefinition.ZoomDelay = 1;
					cityDefinition.ZoomDuration = 69;
					cityDefinition.FadeOffset = 0.25f;
					cityDefinition.FadeDuration = 0.25f;
					JSON.Dictionary dictionary3 = dictionary.GetDictionary("zoom");
					if (dictionary3 != null)
					{
						cityDefinition.StartZoom = dictionary3.GetFloat("start", 1.2f);
						if (cityDefinition.StartZoom <= 0f)
						{
							cityDefinition.StartZoom = 1f;
							global::Metro.Debug.Log("CityDefinition.FromUGC: Start zoom value cannot be less than or equal to 0.");
						}
						cityDefinition.EndZoom = dictionary3.GetFloat("end", 0.8f);
						if (cityDefinition.EndZoom <= 0f)
						{
							cityDefinition.EndZoom = 1f;
							global::Metro.Debug.Log("CityDefinition.FromUGC: End zoom value cannot be less than or equal to 0.");
						}
						cityDefinition.EarlyZoomCoefficient = dictionary3.GetFloat("earlyZoom", 1f);
						if (cityDefinition.EarlyZoomCoefficient <= 0f)
						{
							cityDefinition.EarlyZoomCoefficient = 1f;
							global::Metro.Debug.Log("CityDefinition.FromUGC: Early zoom coefficient cannot be less than or equal to 0.");
						}
						cityDefinition.LateZoomCoefficient = dictionary3.GetFloat("lateZoom", 1f);
						if (cityDefinition.LateZoomCoefficient <= 0f)
						{
							cityDefinition.LateZoomCoefficient = 1f;
							global::Metro.Debug.Log("CityDefinition.FromUGC: Late zoom coefficient cannot be less than or equal to 0.");
						}
						cityDefinition.ZoomDelay = dictionary3.GetInt("delay", 1);
						if (cityDefinition.ZoomDelay < 0)
						{
							cityDefinition.ZoomDelay = 0;
							global::Metro.Debug.Log("CityDefinition.FromUGC: Zoom delay cannot be less than 0.");
						}
						cityDefinition.ZoomDuration = dictionary3.GetInt("duration", 69);
						if (cityDefinition.ZoomDuration < 1)
						{
							cityDefinition.ZoomDuration = 1;
							global::Metro.Debug.Log("CityDefinition.FromUGC: Zoom duration cannot be less than 1.");
						}
					}
					JSON.Dictionary dictionary4 = dictionary.GetDictionary("fade");
					if (dictionary4 != null)
					{
						cityDefinition.FadeOffset = dictionary4.GetFloat("offset", 0.25f);
						if (cityDefinition.FadeOffset <= 0f)
						{
							cityDefinition.FadeOffset = 1f;
							global::Metro.Debug.Log("CityDefinition.FromUGC: Fade offset cannot be less than or equal to 0.");
						}
						cityDefinition.FadeDuration = dictionary4.GetFloat("duration", 0.25f);
						if (cityDefinition.FadeDuration <= 0f)
						{
							cityDefinition.FadeDuration = 1f;
							global::Metro.Debug.Log("CityDefinition.FromUGC: Fade duration cannot be less than or equal to 0.");
						}
					}
					JSON.Dictionary dictionary5 = dictionary.GetDictionary("upgrades");
					if (dictionary5 == null)
					{
						global::Metro.Debug.Log("CityDefinition.FromUGC: Failed to find \"upgrades\" dictionary in city.json");
						cityDefinition2 = null;
					}
					else
					{
						JSON.Array array4 = dictionary5.GetArray("initial");
						if (array4 != null)
						{
							for (int i = 0; i < array4.Count; i++)
							{
								string string2 = array4.GetString(i);
								if (string2 == null)
								{
									global::Metro.Debug.Log("CityDefinition.FromUGC: An initial upgrade is missing a type.Valid types are \"Line\", \"Locomotive\", \"Shinkansen\", \"Tram\", \"Carriage\", \"Interchange\", and \"Crossing\".");
								}
								else
								{
									try
									{
										AssetType assetType = (AssetType)Enum.Parse(typeof(AssetType), string2);
										if (assetType == AssetType.Bridge || assetType == AssetType.Ferry || assetType == AssetType.None || assetType == AssetType.Count)
										{
											global::Metro.Debug.Log("CityDefinition.FromUGC: {0} is not a valid type of initial upgrade. Valid types are \"Line\", \"Locomotive\", \"Shinkansen\", \"Tram\", \"Carriage\", \"Interchange\", and \"Crossing\".", new object[] { string2 });
										}
										else
										{
											cityDefinition.initialUpgrades.Add(assetType);
										}
									}
									catch (ArgumentException)
									{
										global::Metro.Debug.Log("CityDefinition.FromUGC: {0} is not a valid type of initial upgrade. Valid types are \"Line\", \"Locomotive\", \"Shinkansen\", \"Tram\", \"Carriage\", \"Interchange\", and \"Crossing\".", new object[] { string2 });
									}
								}
							}
						}
						else
						{
							global::Metro.Debug.Log("CityDefinition.FromUGC: Failed to find \"upgrades\".\"initial\" dictionary. Using default initial upgrades.");
							cityDefinition.initialUpgrades.Add(AssetType.Line);
							cityDefinition.initialUpgrades.Add(AssetType.Line);
							cityDefinition.initialUpgrades.Add(AssetType.Line);
							cityDefinition.initialUpgrades.Add(AssetType.Locomotive);
							cityDefinition.initialUpgrades.Add(AssetType.Locomotive);
							cityDefinition.initialUpgrades.Add(AssetType.Locomotive);
							cityDefinition.initialUpgrades.Add(AssetType.Bridge);
							cityDefinition.initialUpgrades.Add(AssetType.Bridge);
							cityDefinition.initialUpgrades.Add(AssetType.Bridge);
						}
						cityDefinition.NumberUpgradeOptions = new List<int>();
						cityDefinition.CustomUpgradeDefinitions = new List<List<UpgradeDefinition>>();
						JSON.Array array5 = dictionary5.GetArray("unlocks");
						if (array5 == null)
						{
							global::Metro.Debug.Log("CityDefinition.FromUGC: Failed to find \"upgrades\".\"unlocks\" dictionary.");
							cityDefinition2 = null;
						}
						else
						{
							for (int j = 0; j < array5.Count; j++)
							{
								JSON.Array array6 = array5.GetArray(j);
								if (array6 != null)
								{
									JSON.Array array7 = dictionary5.GetArray("numOptions");
									if (array7 != null && j < array7.Count)
									{
										cityDefinition.NumberUpgradeOptions.Add(Mathf.Max(1, array7.GetInt(j)));
									}
									else
									{
										cityDefinition.NumberUpgradeOptions.Add(2);
									}
									List<UpgradeDefinition> list = new List<UpgradeDefinition>();
									for (int k = 0; k < array6.Count; k++)
									{
										JSON.Dictionary dictionary6 = array6.GetDictionary(k);
										if (dictionary6 != null)
										{
											UpgradeDefinition upgradeDefinition = UpgradeDefinition.FromUGC(dictionary6);
											if (upgradeDefinition != null)
											{
												if (j < 2)
												{
													cityDefinition.unlockableUpgrades[j].Add(upgradeDefinition);
												}
												list.Add(upgradeDefinition);
											}
										}
									}
									if (list.Count <= 0)
									{
										global::Metro.Debug.Log("CityDefinition.FromUGC: Failed to find any valid upgrades in unlock array {0}.", new object[] { j });
										return null;
									}
									cityDefinition.CustomUpgradeDefinitions.Add(list);
								}
							}
							if (cityDefinition.CustomUpgradeDefinitions.Count <= 0)
							{
								global::Metro.Debug.Log("CityDefinition.FromUGC: Failed to find any valid valid upgrades");
								cityDefinition2 = null;
							}
							else
							{
								JSON.Array array8 = dictionary.GetArray("stations");
								if (array8 != null)
								{
									for (int l = 0; l < array8.Count; l++)
									{
										cityDefinition.stations.Add(StationDefinition.FromUGC(array8.GetDictionary(l)));
									}
								}
								JSON.Array array9 = dictionary.GetArray("lines");
								if (array9 != null)
								{
									cityDefinition.MaxLocomotivesPerLine = new List<int>();
									cityDefinition.allowedTrains = new List<List<AssetType>>();
									cityDefinition.PermanentLineDefinitions = new List<LineDefinition>();
									cityDefinition.PermanentLineAssets = new List<List<AssetType>>();
									cityDefinition.CanEditLines = new List<bool>();
									cityDefinition.CanEditTrains = new List<bool>();
									if (array9.Count > cityDefinition.LineCount)
									{
										global::Metro.Debug.Log("CityDefinition.FromUGC: City \"lineCount\" is {0} but you have {1} entries in \"lines\" array. Some lines in the array will not be playable unless lineCount increases.", new object[] { cityDefinition.LineCount, array9.Count });
									}
									else if (array9.Count < cityDefinition.LineCount)
									{
										global::Metro.Debug.Log("CityDefinition.FromUGC: City \"lineCount\" is {0} but you have {1} entries in \"lines\" array. Some lines will use default settings. Please add more line dictionaries to the array.", new object[] { cityDefinition.LineCount, array9.Count });
									}
									for (int m = 0; m < cityDefinition.LineCount; m++)
									{
										JSON.Dictionary dictionary7 = null;
										if (m < array9.Count)
										{
											dictionary7 = array9.GetDictionary(m);
										}
										List<AssetType> list2 = new List<AssetType>();
										JSON.Array array10 = null;
										if (dictionary7 != null)
										{
											array10 = dictionary7.GetArray("allowedTrains");
											if (array10 == null)
											{
												array10 = dictionary7.GetArray("allowedAssets");
											}
										}
										else
										{
											global::Metro.Debug.Log("CityDefinition.FromUGC: Failed to parse line dictionary for line {0}. Defaults will be used.", new object[] { m });
										}
										if (array10 != null)
										{
											for (int n = 0; n < array10.Count; n++)
											{
												string string3 = array10.GetString(n);
												if (string3 == null)
												{
													global::Metro.Debug.Log("CityDefinition.FromUGC: An allowed asset on a line is missing a type.");
												}
												else
												{
													try
													{
														AssetType assetType2 = (AssetType)Enum.Parse(typeof(AssetType), string3);
														if (assetType2 == AssetType.Bridge || assetType2 == AssetType.Ferry || assetType2 == AssetType.None || assetType2 == AssetType.Count)
														{
															global::Metro.Debug.Log("CityDefinition.FromUGC: {0} is not a valid type of allowed asset. Valid types are \"Line\", \"Locomotive\", \"Shinkansen\", \"Tram\", \"Carriage\", \"Interchange\", and \"Crossing\".", new object[] { string3 });
														}
														else
														{
															list2.Add(assetType2);
														}
													}
													catch (ArgumentException)
													{
														global::Metro.Debug.Log("CityDefinition.FromUGC: {0} is not a valid type of allowed asset.", new object[] { string3 });
													}
												}
											}
										}
										else
										{
											list2.Add(AssetType.Locomotive);
											list2.Add(AssetType.Shinkansen);
											list2.Add(AssetType.Tram);
											list2.Add(AssetType.Carriage);
											list2.Add(AssetType.Crossing);
										}
										if (list2.Count < 1)
										{
											global::Metro.Debug.Log("CityDefinition.FromUGC: Found no allowed assets on line {0}. Added defaults.", new object[] { m });
											list2.Add(AssetType.Locomotive);
											list2.Add(AssetType.Shinkansen);
											list2.Add(AssetType.Shinkansen);
											list2.Add(AssetType.Carriage);
											list2.Add(AssetType.Crossing);
										}
										if (!list2.Contains(AssetType.Locomotive) && !list2.Contains(AssetType.Shinkansen) && !list2.Contains(AssetType.Tram))
										{
											global::Metro.Debug.Log("CityDefinition.FromUGC: Found no allowed trains on line {0}.This line must include \"Locomotive\", \"Tram\", or \"Shinkansen\" in the allowed assets, or the player will not be able to run trains on it.", new object[] { m });
										}
										if (dictionary7 != null)
										{
											cityDefinition.MaxLocomotivesPerLine.Add(Mathf.Max(dictionary7.GetInt("maxTrains", 11 - cityDefinition.LineCount), 1));
										}
										else
										{
											cityDefinition.MaxLocomotivesPerLine.Add(11 - cityDefinition.LineCount);
										}
										bool flag = true;
										bool flag2 = true;
										bool flag3 = false;
										if (dictionary7 != null && dictionary7.ContainsKey("links"))
										{
											LineDefinition lineDefinition = LineDefinition.FromUGC(m, dictionary7, cityDefinition, false);
											if (lineDefinition != null)
											{
												flag = false;
												flag2 = false;
												flag3 = true;
												if (!list2.Contains(AssetType.Crossing))
												{
													global::Metro.Debug.Log("CityDefinition.FromUGC: Permanent lines must allow crossings. Added \"Crossing\" to allowed assets on line {0}.", new object[] { m });
													list2.Add(AssetType.Crossing);
												}
												cityDefinition.PermanentLineDefinitions.Insert(m, lineDefinition);
												cityDefinition.initialUpgrades.Add(AssetType.Line);
												List<AssetType> list3 = new List<AssetType>();
												JSON.Array array11 = dictionary7.GetArray("startAssets");
												if (array11 != null)
												{
													for (int num = 0; num < array11.Count; num++)
													{
														string string4 = array11.GetString(num);
														if (string4 == null)
														{
															global::Metro.Debug.Log("CityDefinition.FromUGC: A permanent line start asset is missing a type.", new object[] { string4 });
														}
														else
														{
															try
															{
																AssetType assetType3 = (AssetType)Enum.Parse(typeof(AssetType), string4);
																if (assetType3 == AssetType.Bridge || assetType3 == AssetType.Ferry || assetType3 == AssetType.None || assetType3 == AssetType.Count || assetType3 == AssetType.Line || assetType3 == AssetType.Interchange || assetType3 == AssetType.Crossing)
																{
																	global::Metro.Debug.Log("CityDefinition.FromUGC: {0} is not a valid type of initial asset for a permanent line. Valid types are, \"Locomotive\", \"Shinkansen\", \"Tram\", and \"Carriage\".", new object[] { string4 });
																}
																else if (!list2.Contains(assetType3))
																{
																	global::Metro.Debug.Log("CityDefinition.FromUGC: Attempt to add {0} as an initial asset on permanent line {1}, but asset is not in \"allowedAssets\" list.", new object[] { assetType3, m });
																}
																else
																{
																	list3.Add(assetType3);
																	cityDefinition.initialUpgrades.Add(assetType3);
																}
															}
															catch (ArgumentException)
															{
																global::Metro.Debug.Log("CityDefinition.FromUGC: {0} is not a valid type of asset for a permanent line.", new object[] { string4 });
															}
														}
													}
												}
												if (list3.Count < 1)
												{
													global::Metro.Debug.Log("CityDefinition.FromUGC: Could not find any start assets for permanent line {0}.", new object[] { m });
												}
												cityDefinition.PermanentLineAssets.Insert(m, list3);
											}
											else
											{
												global::Metro.Debug.Log("CityDefinition.FromUGC: Failed to load permanent line definition for line {0}.", new object[] { m });
											}
										}
										cityDefinition.allowedTrains.Add(list2);
										if (dictionary7 != null)
										{
											if (dictionary7.ContainsKey("canEdit"))
											{
												flag = dictionary7.GetBool("canEdit");
											}
											if (dictionary7.ContainsKey("canEditLine"))
											{
												flag = dictionary7.GetBool("canEditLine");
											}
											if (dictionary7.ContainsKey("canEditTrains"))
											{
												flag2 = dictionary7.GetBool("canEditTrains");
											}
										}
										if (flag && flag3)
										{
											global::Metro.Debug.Log("CityDefinition.FromUGC: Warning: Permanent line {0} is editable.", new object[] { m + 1 });
										}
										else if (!flag && !flag3)
										{
											global::Metro.Debug.Log("CityDefinition.FromUGC: Warning: Non-permanent line {0} is not editable.", new object[] { m + 1 });
										}
										if (!flag2 && !flag3)
										{
											global::Metro.Debug.Log("CityDefinition.FromUGC: Warning: Trains on non-permanent line {0} are not editable.", new object[] { m + 1 });
										}
										cityDefinition.CanEditLines.Add(flag);
										cityDefinition.CanEditTrains.Add(flag2);
									}
								}
								cityDefinition.TrainDefinition = TrainDatabase.Instance[dictionary.GetString("trainDefinition")];
								if (cityDefinition.TrainDefinition == null)
								{
									cityDefinition.TrainDefinition = TrainDatabase.Instance[string.Format("{0}-{1}", ugcId, dictionary.GetString("trainDefinition"))];
								}
								if (cityDefinition.TrainDefinition == null)
								{
									cityDefinition.TrainDefinition = TrainDatabase.Instance["default"];
								}
								cityDefinition.StationCapacity = dictionary.GetInt("stationCapacity", 6);
								if (cityDefinition.StationCapacity <= 0)
								{
									cityDefinition.StationCapacity = 6;
									global::Metro.Debug.Log("CityDefinition.FromUGC: Station capacity cannot be less than or equal to 0.");
								}
								cityDefinition.InterchangeCapacity = dictionary.GetInt("interchangeCapacity", 18);
								if (cityDefinition.InterchangeCapacity <= 0)
								{
									cityDefinition.InterchangeCapacity = 18;
									global::Metro.Debug.Log("CityDefinition.FromUGC: Interchange capacity cannot be less than or equal to 0.");
								}
								else if (cityDefinition.InterchangeCapacity <= cityDefinition.StationCapacity)
								{
									global::Metro.Debug.Log("CityDefinition.FromUGC: Interchange capacity should not be lower than or equal to station capacity.");
								}
								cityDefinition.StationSeparationScale = dictionary.GetFloat("stationSeparationScale", 1f);
								if (cityDefinition.StationSeparationScale <= 0f)
								{
									cityDefinition.StationSeparationScale = 1f;
									global::Metro.Debug.Log("CityDefinition.FromUGC: StationSeparationScale cannot be less than or equal to 0.");
								}
								cityDefinition.IsEmbarkingQuick = dictionary.ContainsKey("quickEmbark") && dictionary.GetBool("quickEmbark");
								cityDefinition.PassengerSpawnScale = dictionary.GetFloat("passengerSpawnScale", 1f);
								if (cityDefinition.PassengerSpawnScale <= 0f)
								{
									cityDefinition.PassengerSpawnScale = 1f;
									global::Metro.Debug.Log("CityDefinition.FromUGC: PassengerSpawnScale cannot be less than or equal to 0.");
								}
								cityDefinition.transitions = new Dictionary<string, TransitionDefinition>();
								JSON.Array array12 = dictionary.GetArray("transitions");
								if (array12 != null)
								{
									for (int num2 = 0; num2 < array12.Count; num2++)
									{
										JSON.Dictionary dictionary8 = array12.GetDictionary(num2);
										if (dictionary8 != null)
										{
											string string5 = dictionary8.GetString("id");
											if (string5 != null)
											{
												TransitionDefinition transitionDefinition = TransitionDefinition.FromUGC(dictionary8);
												if (transitionDefinition != null)
												{
													cityDefinition.transitions[string5] = transitionDefinition;
												}
											}
										}
									}
								}
								JSON.Dictionary dictionary9 = dictionary.GetDictionary("stationSpawns");
								cityDefinition.StationSpawnCooldown = 6;
								if (dictionary9 != null)
								{
									JSON.Array array13 = dictionary9.GetArray("schedule");
									if (array13 == null)
									{
										global::Metro.Debug.Log("CityDefinition.FromUGC: Failed to find \"stationSpawns\".\"schedule\" dictionary.");
										return null;
									}
									for (int num3 = 0; num3 < array13.Count; num3++)
									{
										JSON.Dictionary dictionary10 = array13.GetDictionary(num3);
										if (dictionary10 != null)
										{
											cityDefinition.stationSpawnSchedules.Add(ScheduleDefinition.FromUGC(dictionary10));
										}
									}
									JSON.Array array14 = dictionary9.GetArray("special");
									if (array14 != null)
									{
										for (int num4 = 0; num4 < array14.Count; num4++)
										{
											string string6 = array14.GetString(num4);
											StationType stationType = StationTypes.Parse(string6);
											if (!stationType.Equals(stationType & StationType.SPECIAL) || (string6 != null && string6.ToLower().Equals("special")))
											{
												global::Metro.Debug.Log("CityDefinition.FromUGC: {0} is not a valid type of special station. Defaulted to \"PENTAGON\". Valid types are \"PENTAGON\", \"DIAMOND\", \"STAR\", \"CROSS\", \"EGG\", \"GEM\", and \"WEDGE\".", new object[] { string6 });
												stationType = StationType.PENTAGON;
											}
											cityDefinition.specialStationSpawns.Add(stationType);
										}
										if (cityDefinition.specialStationSpawns.Count < 1)
										{
											global::Metro.Debug.Log("CityDefinition.FromUGC: Did not load any \"special\" station types.");
										}
									}
									else
									{
										global::Metro.Debug.Log("CityDefinition.FromUGC: Could not find \"stationSpawns\".\"special\" dictionary.");
									}
									cityDefinition.StationSpawnCooldown = dictionary9.GetInt("cooldown", 6);
									if (cityDefinition.StationSpawnCooldown < 0)
									{
										global::Metro.Debug.Log("CityDefinition.FromUGC: Station spawn cooldown cannot be less than 0.");
										cityDefinition.StationSpawnCooldown = 0;
									}
								}
								if (cityDefinition.StationSpawnSchedules.Count < 1)
								{
									global::Metro.Debug.Log("CityDefinition.FromUGC: Failed to load any valid schedules.");
									cityDefinition2 = null;
								}
								else
								{
									JSON.Array array15 = dictionary.GetArray("obstacles");
									if (array15 != null)
									{
										for (int num5 = 0; num5 < array15.Count; num5++)
										{
											ObstacleDefinition obstacleDefinition = ObstacleDefinition.FromUGC(cityDefinition, array15.GetDictionary(num5));
											if (obstacleDefinition != null)
											{
												cityDefinition.obstacles.Add(obstacleDefinition);
											}
										}
										cityDefinition.obstacleHull = ObstacleHull.FromUGC(array15);
									}
									JSON.Array array16 = dictionary.GetArray("cityAreas");
									if (array16 != null)
									{
										for (int num6 = 0; num6 < array16.Count; num6++)
										{
											JSON.Dictionary dictionary11 = array16.GetDictionary(num6);
											if (dictionary11 != null)
											{
												CityAreaDefinition cityAreaDefinition = CityAreaDefinition.FromUGC(dictionary11);
												if (cityAreaDefinition != null)
												{
													cityDefinition.cityAreas.Add(cityAreaDefinition);
													if (dictionary.GetBool("debugShowCityAreas") && !cityDefinition.FromSteam)
													{
														cityDefinition.obstacles.AddRange(ObstacleDefinition.FromCityArea(cityDefinition, dictionary11));
													}
												}
											}
										}
									}
									if (cityDefinition.cityAreas.Count < 1)
									{
										global::Metro.Debug.Log("CityDefinition.FromUGC: Failed to load any valid city areas. Stations will not be able to spawn.");
									}
									string string7 = dictionary.GetString("audioLoadoutId");
									if (string7 == null)
									{
										cityDefinition.AudioLoadoutId = "london";
									}
									else
									{
										cityDefinition.AudioLoadoutId = string7;
									}
									if (AudioSystem.Instance.Database.GetLoadout(cityDefinition.AudioLoadoutId) == null)
									{
										cityDefinition.AudioLoadoutId = string.Format("{0}-{1}", ugcId, cityDefinition.AudioLoadoutId);
									}
									if (AudioSystem.Instance.Database.GetLoadout(cityDefinition.AudioLoadoutId) == null)
									{
										cityDefinition.AudioLoadoutId = "london";
									}
									JSON.Dictionary dictionary12 = dictionary.GetDictionary("preview");
									if (dictionary12 != null)
									{
										cityDefinition.HidePermanentLines = cityDefinition.HidePermanentLines || dictionary12.GetBool("hidePermanentLines") || dictionary12.GetBool("hidepermanentlines");
										JSON.Dictionary dictionary13 = dictionary12.GetDictionary("window");
										if (dictionary13 != null)
										{
											Vector2 vector = default(Vector2);
											JSON.Array array17 = dictionary13.GetArray("position");
											if (array17 != null && array17.Count >= 2)
											{
												vector = new Vector2(array17.GetFloat(0), array17.GetFloat(1));
											}
											else
											{
												global::Metro.Debug.Log("CityDefinition.FromUGC: Preview window could not be parsed. Ensure the \"preview.window.position\" array exists and has two points for x and y.");
											}
											JSON.Array array18 = dictionary13.GetArray("size");
											if (array18 != null)
											{
												cityDefinition.previewWindow = new Rect(vector, new Vector2(array18.GetFloat(0), array18.GetFloat(0)));
											}
											else
											{
												float @float = dictionary13.GetFloat("size", 500f);
												if (@float <= 0f)
												{
													global::Metro.Debug.Log("CityDefinition.FromUGC: Preview size must be greater than 0.");
												}
												cityDefinition.previewWindow = new Rect(vector, new Vector2(@float, @float));
											}
											cityDefinition.HasCustomPreview = true;
											bool flag4 = true;
											JSON.Array array19 = dictionary12.GetArray("stations");
											if (array19 != null)
											{
												for (int num7 = 0; num7 < array19.Count; num7++)
												{
													JSON.Dictionary dictionary14 = array19.GetDictionary(num7);
													if (dictionary14 == null)
													{
														global::Metro.Debug.Log("CityDefinition.FromUGC: Preview station dictionary {0} could not be parsed.", new object[] { num7 });
													}
													else
													{
														StationDefinition stationDefinition = StationDefinition.FromUGC(dictionary14);
														if (stationDefinition == null)
														{
															global::Metro.Debug.Log("CityDefinition.FromUGC: Preview station {0} failed to load.", new object[] { num7 });
														}
														else
														{
															cityDefinition.previewStations.Add(stationDefinition);
															Vector2 valueOrDefault = stationDefinition.Position.GetValueOrDefault();
															Rect rect = cityDefinition.previewWindow;
															if ((true & (stationDefinition.Position != null)) && !cityDefinition.previewWindow.Contains(valueOrDefault))
															{
																flag4 = false;
															}
														}
													}
												}
											}
											HashSet<int> hashSet = new HashSet<int>();
											JSON.Array array20 = dictionary12.GetArray("lines");
											if (array20 != null)
											{
												for (int num8 = 0; num8 < array20.Count; num8++)
												{
													JSON.Dictionary dictionary15 = array20.GetDictionary(num8);
													if (dictionary15 == null)
													{
														global::Metro.Debug.Log("CityDefinition.FromUGC: Preview line dictionary {0} could not be parsed.", new object[] { num8 });
													}
													else
													{
														LineDefinition lineDefinition2 = LineDefinition.FromUGC(num8, dictionary15, cityDefinition, true);
														if (lineDefinition2 == null)
														{
															global::Metro.Debug.Log("CityDefinition.FromUGC: Preview line dictionary {0} failed to load.", new object[] { num8 });
														}
														else if (hashSet.Contains(lineDefinition2.LineIndex))
														{
															global::Metro.Debug.Log("CityDefinition.FromUGC: Failed to load preview line with index {0}. Cannot be initialized twice.", new object[] { lineDefinition2.LineIndex });
														}
														else
														{
															hashSet.Add(lineDefinition2.LineIndex);
															cityDefinition.previewLines.Add(lineDefinition2);
														}
													}
												}
											}
											if (!fromSteam || flag4)
											{
												City city = new City(cityDefinition, null, 1, true, true);
												cityDefinition.previewStationFillGeo = city.CollateStationFillGeo();
												cityDefinition.previewStationOutlineGeo = city.CollateStationOutlineGeo();
												cityDefinition.previewLineGeos = new List<FGeo>();
												for (int num9 = 0; num9 < cityDefinition.LineCount; num9++)
												{
													FGeo fgeo = city.CollateLineGeo(num9);
													if (fgeo == null)
													{
														break;
													}
													cityDefinition.previewLineIndices.Add(city.GetLine(num9).ColorIndex);
													cityDefinition.previewLineGeos.Add(fgeo);
												}
											}
										}
										else
										{
											global::Metro.Debug.Log("CityDefinition.FromUGC: Preview is missing \"window\" dictionary.");
										}
									}
									JSON.Dictionary dictionary16 = dictionary.GetDictionary("obstacleOptions");
									if (dictionary16 != null)
									{
										cityDefinition.RequireTunnelsInsideObstacles = dictionary16.GetBool("requireTunnelInsideObstacle") || dictionary16.GetBool("RequireTunnelInsideObstacle") || dictionary16.GetBool("requireCrossingInsideObstacle") || dictionary16.GetBool("RequireCrossingInsideObstacle") || dictionary16.GetBool("requireTunnelInObstacle") || dictionary16.GetBool("RequireTunnelInObstacle") || dictionary16.GetBool("requireCrossingInObstacle") || dictionary16.GetBool("RequireCrossingInObstacle");
										cityDefinition.AllowCreativeStationsInsideObstacles = dictionary16.GetBool("creativeStationsInsideObstacle") || dictionary16.GetBool("CreativeStationsInsideObstacle") || dictionary16.GetBool("creativeStationsInObstacle") || dictionary16.GetBool("CreativeStationsInObstacle");
									}
									cityDefinition.CustomAssetTitles = new Dictionary<AssetType, string>();
									cityDefinition.CustomAssetDescriptions = new Dictionary<AssetType, string>();
									cityDefinition.CustomAssetForceDescription = new List<AssetType>();
									JSON.Array array21 = dictionary.GetArray("assetNames");
									if (array21 != null)
									{
										for (int num10 = 0; num10 < array21.Count; num10++)
										{
											JSON.Dictionary dictionary17 = array21.GetDictionary(num10);
											string string8 = dictionary17.GetString("asset");
											if (string8 == null)
											{
												global::Metro.Debug.Log("CityDefinition.FromUGC: A custom asset name is missing a type.");
											}
											else
											{
												try
												{
													AssetType assetType4 = (AssetType)Enum.Parse(typeof(AssetType), string8);
													string string9 = dictionary17.GetString("title");
													if (string9 != null)
													{
														cityDefinition.CustomAssetTitles.Add(assetType4, string9);
													}
													string string10 = dictionary17.GetString("description");
													if (string10 != null)
													{
														cityDefinition.CustomAssetDescriptions.Add(assetType4, string10);
													}
													if (dictionary17.GetBool("forceDescription"))
													{
														cityDefinition.CustomAssetForceDescription.Add(assetType4);
													}
												}
												catch (ArgumentException)
												{
													global::Metro.Debug.Log("CityDefinition.FromUGC: {0} is not a valid type of asset to rename.", new object[] { string8 });
												}
											}
										}
									}
									cityDefinition.SteamItemInfo = new Dictionary<string, string>();
									if (fromSteam)
									{
										cityDefinition.SteamItemInfo["publishFieldId"] = ugcId;
									}
									else
									{
										string text2 = string.Format("{0}/{1}", ugcPath, "steam.json");
										cityDefinition.SteamItemInfo.Add("itemContent", ugcPath);
										cityDefinition.SteamItemInfo.Add("itemTitle", dictionary.GetString("customName"));
										cityDefinition.SteamItemInfo.Add("itemDescription", dictionary.GetString("customDescription"));
										if (File.Exists(text2))
										{
											object obj = JSON.LoadFromString(File.ReadAllText(text2)) as JSON.Dictionary;
											if (obj != null && obj is JSON.Dictionary)
											{
												JSON.Dictionary dictionary18 = obj as JSON.Dictionary;
												if (dictionary18.GetString("itemTitle") != null)
												{
													cityDefinition.SteamItemInfo["itemTitle"] = dictionary18.GetString("itemTitle");
												}
												if (dictionary18.GetString("itemDescription") != null)
												{
													cityDefinition.SteamItemInfo["itemDescription"] = dictionary18.GetString("itemDescription");
												}
												if (dictionary18.GetString("itemTags") != null)
												{
													cityDefinition.SteamItemInfo["itemTags"] = dictionary18.GetString("itemTags");
												}
												if (dictionary18.GetString("itemPreview") != null)
												{
													cityDefinition.SteamItemInfo["itemPreview"] = dictionary18.GetString("itemPreview");
												}
												if (dictionary18.GetString("itemChangelog") != null)
												{
													cityDefinition.SteamItemInfo["itemChangelog"] = dictionary18.GetString("itemChangelog");
												}
												if (dictionary18.GetString("publishFieldId") != null)
												{
													cityDefinition.SteamItemInfo["publishFieldId"] = dictionary18.GetString("publishFieldId");
												}
											}
											else if (File.ReadAllText(text2).Length < 3)
											{
												cityDefinition.WriteSteamJson();
											}
											else
											{
												global::Metro.Debug.Log("CityDefinition.FromUGC: Failed to read steam.json file. Check that your JSON is formatted correctly.");
											}
										}
										else
										{
											cityDefinition.WriteSteamJson();
										}
									}
									cityDefinition.OnLoad();
									cityDefinition2 = cityDefinition;
								}
							}
						}
					}
				}
			}
		}
		catch (Exception ex)
		{
			global::Metro.Debug.Log("CityDefinition.FromUGC: Encountered an unexpected error loading UGC city:");
			global::Metro.Debug.Log(ex.Message);
			global::Metro.Debug.Log(ex.StackTrace);
			cityDefinition2 = null;
		}
		return cityDefinition2;
	}

	// Token: 0x06000A1E RID: 2590 RVA: 0x0003C83C File Offset: 0x0003AA3C
	private string BasicPrettyPrint(string input)
	{
		return input.Replace("{", "{\n\t").Replace("}", "\n}").Replace("\",\"", "\",\n\t\"");
	}

	// Token: 0x06000A1F RID: 2591 RVA: 0x0003C86C File Offset: 0x0003AA6C
	private void WriteSteamJson()
	{
		if (this.IsUgc && !this.FromSteam && this.SteamItemInfo != null && this.SteamItemInfo["itemContent"] != null)
		{
			string text = string.Format("{0}/{1}", this.SteamItemInfo["itemContent"], "steam.json");
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			foreach (KeyValuePair<string, string> keyValuePair in this.SteamItemInfo)
			{
				if (!keyValuePair.Key.Equals("itemContent"))
				{
					dictionary[keyValuePair.Key] = keyValuePair.Value;
				}
			}
			File.WriteAllText(text, this.BasicPrettyPrint(Json.Serialize(dictionary)));
		}
	}

	// Token: 0x06000A20 RID: 2592 RVA: 0x0003C950 File Offset: 0x0003AB50
	public bool UpdateSteamJsonId(string id)
	{
		if (this.IsUgc && !this.FromSteam)
		{
			this.SteamItemInfo["publishFieldId"] = id;
			this.WriteSteamJson();
		}
		return false;
	}

	// Token: 0x06000A21 RID: 2593 RVA: 0x0003C97C File Offset: 0x0003AB7C
	private bool OnLoad()
	{
		for (int i = 0; i < this.initialUpgrades.Count; i++)
		{
			this.hasFerries |= this.initialUpgrades[i] == AssetType.Ferry;
		}
		for (int j = 0; j < this.unlockableUpgrades.Length; j++)
		{
			for (int k = 0; k < this.unlockableUpgrades[j].Count; k++)
			{
				this.hasFerries |= this.unlockableUpgrades[j][k].Type == AssetType.Ferry;
			}
		}
		if (!Main.IsBuilding && this.LeaderboardName != null)
		{
			this.leaderboards[GameMode.CLASSIC] = new Leaderboard(this, GameMode.CLASSIC);
			this.leaderboards[GameMode.EXTREME] = new Leaderboard(this, GameMode.EXTREME);
		}
		return true;
	}

	// Token: 0x06000A22 RID: 2594 RVA: 0x0003CA40 File Offset: 0x0003AC40
	private static void LoadUpgradesFromJSON(List<UpgradeDefinition> upgrades, JSON.Array upgradesJson)
	{
		if (upgradesJson == null)
		{
			return;
		}
		for (int i = 0; i < upgradesJson.Count; i++)
		{
			JSON.Dictionary dictionary = upgradesJson.GetDictionary(i);
			if (dictionary != null)
			{
				upgrades.Add(UpgradeDefinition.FromJSON(dictionary));
			}
		}
	}

	// Token: 0x04000575 RID: 1397
	private List<CityAreaDefinition> cityAreas = new List<CityAreaDefinition>();

	// Token: 0x04000576 RID: 1398
	private Dictionary<string, TransitionDefinition> transitions;

	// Token: 0x04000577 RID: 1399
	private List<FGeo> transitionGeos = new List<FGeo>();

	// Token: 0x04000578 RID: 1400
	private List<FGeoSprite> transitionSprites = new List<FGeoSprite>();

	// Token: 0x04000579 RID: 1401
	private List<ObstacleDefinition> obstacles = new List<ObstacleDefinition>();

	// Token: 0x0400057A RID: 1402
	private ObstacleHull obstacleHull;

	// Token: 0x0400057B RID: 1403
	private List<StationDefinition> stations = new List<StationDefinition>();

	// Token: 0x0400057C RID: 1404
	private List<AssetType> initialUpgrades = new List<AssetType>();

	// Token: 0x0400057D RID: 1405
	private List<UpgradeDefinition>[] unlockableUpgrades = new List<UpgradeDefinition>[2];

	// Token: 0x0400057E RID: 1406
	private bool hasFerries;

	// Token: 0x0400057F RID: 1407
	private Dictionary<string, Vector2> points = new Dictionary<string, Vector2>();

	// Token: 0x04000580 RID: 1408
	private List<ScheduleDefinition> stationSpawnSchedules = new List<ScheduleDefinition>();

	// Token: 0x04000581 RID: 1409
	private List<StationType> specialStationSpawns = new List<StationType>();

	// Token: 0x04000583 RID: 1411
	private Dictionary<GameMode, Leaderboard> leaderboards = new Dictionary<GameMode, Leaderboard>();

	// Token: 0x04000584 RID: 1412
	private List<List<string>> requiredAchievements = new List<List<string>>();

	// Token: 0x04000585 RID: 1413
	private Rect previewWindow;

	// Token: 0x04000586 RID: 1414
	private List<StationDefinition> previewStations = new List<StationDefinition>();

	// Token: 0x04000587 RID: 1415
	private List<LineDefinition> previewLines = new List<LineDefinition>();

	// Token: 0x04000588 RID: 1416
	private List<FGeo> previewLineGeos = new List<FGeo>();

	// Token: 0x04000589 RID: 1417
	private List<int> previewLineIndices = new List<int>();

	// Token: 0x0400058A RID: 1418
	private FGeo previewStationFillGeo;

	// Token: 0x0400058B RID: 1419
	private FGeo previewStationOutlineGeo;

	// Token: 0x0400058C RID: 1420
	private FGeo previewObstacleBodyGeo;

	// Token: 0x0400058D RID: 1421
	private FGeo previewIslandBodyGeo;

	// Token: 0x0400058E RID: 1422
	private FGeo previewObstacleEdgeGeo;

	// Token: 0x040005AE RID: 1454
	public Dictionary<string, string> SteamItemInfo;

	// Token: 0x040005AF RID: 1455
	public bool HasCustomPreview;

	// Token: 0x040005B4 RID: 1460
	private List<List<AssetType>> allowedTrains;

	// Token: 0x040005BB RID: 1467
	public Dictionary<AssetType, string> CustomAssetTitles;

	// Token: 0x040005BC RID: 1468
	public Dictionary<AssetType, string> CustomAssetDescriptions;

	// Token: 0x040005BD RID: 1469
	public List<AssetType> CustomAssetForceDescription;

	// Token: 0x040005BE RID: 1470
	public bool RequireTunnelsInsideObstacles;

	// Token: 0x040005BF RID: 1471
	public bool AllowCreativeStationsInsideObstacles;
}
