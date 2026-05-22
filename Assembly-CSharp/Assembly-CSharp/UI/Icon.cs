using System;
using UnityEngine;

namespace UI
{
	// Token: 0x020003B2 RID: 946
	public class Icon : FContainer
	{
		// Token: 0x17000990 RID: 2448
		// (get) Token: 0x060026F6 RID: 9974 RVA: 0x000EE673 File Offset: 0x000EC873
		// (set) Token: 0x060026F7 RID: 9975 RVA: 0x000EE67B File Offset: 0x000EC87B
		public FNode Transform { get; set; }

		// Token: 0x17000991 RID: 2449
		// (get) Token: 0x060026F8 RID: 9976 RVA: 0x000EE684 File Offset: 0x000EC884
		// (set) Token: 0x060026F9 RID: 9977 RVA: 0x000EE68C File Offset: 0x000EC88C
		public int PartitionId { get; set; }

		// Token: 0x060026FA RID: 9978 RVA: 0x000EE698 File Offset: 0x000EC898
		public Icon(Theme theme, Icon.Type type, CircadianColor color, bool flip = false, float size = -1f, int layer = 1)
		{
			this.PartitionId = -1;
			this.type = type;
			this.color = color;
			this.SecondaryColor = Constants.BLACK;
			this.flip = flip;
			this.theme = theme;
			this.layer = layer;
			if (size > 0f)
			{
				this.Size = size;
			}
		}

		// Token: 0x060026FB RID: 9979 RVA: 0x000EE700 File Offset: 0x000EC900
		public Icon(Theme theme, CardinalDirection direction, CircadianColor color, float size = -1f, int layer = 1)
		{
			this.type = Icon.Type.ARROW;
			this.color = color;
			this.direction = direction;
			this.theme = theme;
			this.layer = layer;
			if (size > 0f)
			{
				this.Size = size;
			}
		}

		// Token: 0x060026FC RID: 9980 RVA: 0x000EE754 File Offset: 0x000EC954
		public Icon(Theme theme, StationType type, CircadianColor color, float size = -1f, int layer = 1)
		{
			this.type = Icon.Type.STATION;
			this.color = color;
			this.stationType = type;
			this.theme = theme;
			this.layer = layer;
			if (size > 0f)
			{
				this.Size = size;
			}
		}

		// Token: 0x060026FD RID: 9981 RVA: 0x000EE7A8 File Offset: 0x000EC9A8
		public Icon(Theme theme, AssetType type, CircadianColor color, CircadianColor secondaryColor, float size = -1f, int layer = 1)
		{
			this.type = Icon.Type.ASSET;
			this.color = color;
			this.SecondaryColor = secondaryColor;
			this.assetType = type;
			this.theme = theme;
			this.layer = layer;
			if (size > 0f)
			{
				this.Size = size;
			}
		}

		// Token: 0x17000992 RID: 2450
		// (get) Token: 0x060026FE RID: 9982 RVA: 0x000EE804 File Offset: 0x000ECA04
		public Icon.Type IconType
		{
			get
			{
				return this.type;
			}
		}

		// Token: 0x17000993 RID: 2451
		// (get) Token: 0x060026FF RID: 9983 RVA: 0x000EE80C File Offset: 0x000ECA0C
		// (set) Token: 0x06002700 RID: 9984 RVA: 0x000EE814 File Offset: 0x000ECA14
		public float Size
		{
			get
			{
				return this.size;
			}
			set
			{
				if (this.size == value)
				{
					return;
				}
				this.size = value;
				if (this.size <= 0f)
				{
					base.RemoveAllChildren();
					this.geoContainer = null;
					return;
				}
				base.RemoveAllChildren();
				if (this.type == Icon.Type.ARROW)
				{
					FInstancedGeoSprite arrow = GeoFactory.Instance.GetArrow(this.size, this.direction, this.color.GetColor(this.theme), Main.Instance.Scene.MenuDetailPartitionId, this.layer);
					this.geoContainer = new FContainer();
					this.geoContainer.AddChild(arrow);
					this.AddChild(this.geoContainer);
					return;
				}
				if (this.type == Icon.Type.ARROWHEAD)
				{
					FInstancedGeoSprite arrowhead = GeoFactory.Instance.GetArrowhead(this.size, this.flip, this.color.GetColor(this.theme), Main.Instance.Scene.MenuDetailPartitionId, this.layer);
					this.geoContainer = new FContainer();
					this.geoContainer.AddChild(arrowhead);
					this.AddChild(this.geoContainer);
					return;
				}
				if (this.type == Icon.Type.CAMERA)
				{
					FInstancedGeoSprite camera = GeoFactory.Instance.GetCamera(this.size, this.color.GetColor(this.theme));
					this.geoContainer = new FContainer();
					this.geoContainer.AddChild(camera);
					this.AddChild(this.geoContainer);
					return;
				}
				if (this.type == Icon.Type.DISK)
				{
					FInstancedGeoSprite disk = GeoFactory.Instance.GetDisk(this.size, this.color.GetColor(this.theme));
					this.geoContainer = new FContainer();
					this.geoContainer.AddChild(disk);
					this.AddChild(this.geoContainer);
					return;
				}
				if (this.type == Icon.Type.GLOBE)
				{
					this.geoContainer = new FContainer();
					this.geoContainer.AddChild(GeoFactory.Instance.GetGlobe(this.size, this.color.GetColor(this.theme)));
					this.AddChild(this.geoContainer);
					return;
				}
				if (this.type == Icon.Type.FRIENDS)
				{
					FInstancedGeoSprite friends = GeoFactory.Instance.GetFriends(this.size, this.color.GetColor(this.theme));
					this.geoContainer = new FContainer();
					this.geoContainer.AddChild(friends);
					this.AddChild(this.geoContainer);
					return;
				}
				if (this.type == Icon.Type.HISTOGRAM)
				{
					FInstancedGeoSprite histogram = GeoFactory.Instance.GetHistogram(this.size, this.color.GetColor(this.theme));
					this.geoContainer = new FContainer();
					this.geoContainer.AddChild(histogram);
					this.AddChild(this.geoContainer);
					return;
				}
				if (this.type == Icon.Type.SURROUNDING_ENTRIES)
				{
					FInstancedGeoSprite surroundingEntries = GeoFactory.Instance.GetSurroundingEntries(this.size, this.color.GetColor(this.theme));
					this.geoContainer = new FContainer();
					this.geoContainer.AddChild(surroundingEntries);
					this.AddChild(this.geoContainer);
					return;
				}
				if (this.type == Icon.Type.MOVIE)
				{
					FInstancedGeoSprite movie = GeoFactory.Instance.GetMovie(this.size, this.color.GetColor(this.theme));
					this.geoContainer = new FContainer();
					this.geoContainer.AddChild(movie);
					this.AddChild(this.geoContainer);
					return;
				}
				if (this.type == Icon.Type.LEADERBOARD)
				{
					FInstancedGeoSprite leaderboard = GeoFactory.Instance.GetLeaderboard(this.size, this.color.GetColor(this.theme), this.BackgroundColor.GetColor(this.theme), this.PartitionId, this.layer);
					this.geoContainer = new FContainer();
					this.geoContainer.AddChild(leaderboard);
					this.AddChild(this.geoContainer);
					return;
				}
				if (this.type == Icon.Type.PADLOCK)
				{
					FInstancedGeoSprite padlockIcon = GeoFactory.Instance.GetPadlockIcon(true, new Vector2(0f, 0.08f), this.size, this.color.GetColor(this.theme), this.PartitionId, this.layer);
					this.geoContainer = new FContainer();
					this.geoContainer.AddChild(padlockIcon);
					this.AddChild(this.geoContainer);
					return;
				}
				if (this.type == Icon.Type.STATISTICS)
				{
					FInstancedGeoSprite statistics = GeoFactory.Instance.GetStatistics(this.size, this.color.GetColor(this.theme));
					this.geoContainer = new FContainer();
					this.geoContainer.AddChild(statistics);
					this.AddChild(this.geoContainer);
					return;
				}
				if (this.type == Icon.Type.SHARE)
				{
					FInstancedGeoSprite share = GeoFactory.Instance.GetShare(this.size, this.color.GetColor(this.theme));
					this.geoContainer = new FContainer();
					this.geoContainer.AddChild(share);
					this.AddChild(this.geoContainer);
					return;
				}
				if (this.type == Icon.Type.AUDIO_ON)
				{
					FInstancedGeoSprite audioOn = GeoFactory.Instance.GetAudioOn(this.size, this.color.GetColor(this.theme));
					this.geoContainer = new FContainer();
					this.geoContainer.AddChild(audioOn);
					this.AddChild(this.geoContainer);
					return;
				}
				if (this.type == Icon.Type.AUDIO_OFF)
				{
					this.geoContainer = new FContainer();
					this.geoContainer.AddChild(GeoFactory.Instance.GetAudioOff(this.size, this.color.GetColor(this.theme)));
					this.AddChild(this.geoContainer);
					return;
				}
				if (this.type == Icon.Type.DAY_MODE)
				{
					FInstancedGeoSprite dayMode = GeoFactory.Instance.GetDayMode(this.size, this.color.GetColor(this.theme));
					this.geoContainer = new FContainer();
					this.geoContainer.AddChild(dayMode);
					this.AddChild(this.geoContainer);
					return;
				}
				if (this.type == Icon.Type.NIGHT_MODE)
				{
					FInstancedGeoSprite nightMode = GeoFactory.Instance.GetNightMode(this.size, this.color.GetColor(this.theme));
					this.geoContainer = new FContainer();
					this.geoContainer.AddChild(nightMode);
					this.AddChild(this.geoContainer);
					return;
				}
				if (this.type == Icon.Type.ACHIEVEMENT)
				{
					FInstancedGeoSprite achievement = GeoFactory.Instance.GetAchievement(this.size, this.color.GetColor(this.theme), this.layer);
					this.geoContainer = new FContainer();
					this.geoContainer.AddChild(achievement);
					this.AddChild(this.geoContainer);
					return;
				}
				if (this.type == Icon.Type.GIF)
				{
					FInstancedGeoSprite gif = GeoFactory.Instance.GetGif(this.size, this.color.GetColor(this.theme), Main.Instance.Scene.MenuDetailPartitionId, 1);
					this.geoContainer = new FContainer();
					this.geoContainer.AddChild(gif);
					this.AddChild(this.geoContainer);
					return;
				}
				if (this.type == Icon.Type.STATION)
				{
					FInstancedGeoSprite finstancedGeoSprite = new FInstancedGeoSprite(GeoFactory.Instance.GetPeepGeo(this.stationType), Main.Instance.Scene.MenuDetailPartitionId, 1, FInstancedGeoShader.Standard);
					finstancedGeoSprite.scale *= this.size * 0.05f;
					finstancedGeoSprite.color = this.color;
					this.geoContainer = new FContainer();
					this.geoContainer.AddChild(finstancedGeoSprite);
					this.AddChild(this.geoContainer);
					return;
				}
				if (this.type == Icon.Type.EMAIL)
				{
					FInstancedGeoSprite email = GeoFactory.Instance.GetEmail(this.size, this.color.GetColor(this.theme), this.layer);
					this.geoContainer = new FContainer();
					this.geoContainer.AddChild(email);
					this.AddChild(this.geoContainer);
					return;
				}
				if (this.type == Icon.Type.FACEBOOK)
				{
					FInstancedGeoSprite facebook = GeoFactory.Instance.GetFacebook(this.size, this.color.GetColor(this.theme), this.layer);
					this.geoContainer = new FContainer();
					this.geoContainer.AddChild(facebook);
					this.AddChild(this.geoContainer);
					return;
				}
				if (this.type == Icon.Type.FORUM)
				{
					FInstancedGeoSprite forum = GeoFactory.Instance.GetForum(this.size, this.color.GetColor(this.theme), this.layer);
					this.geoContainer = new FContainer();
					this.geoContainer.AddChild(forum);
					this.AddChild(this.geoContainer);
					return;
				}
				if (this.type == Icon.Type.CIRCLE)
				{
					FInstancedGeoSprite finstancedGeoSprite2 = new FInstancedGeoSprite(GeoFactory.Instance.UnitCircleSmall, Main.Instance.Scene.MenuDetailPartitionId, this.layer, FInstancedGeoShader.Standard);
					finstancedGeoSprite2.color = this.color.GetColor(this.theme);
					finstancedGeoSprite2.scale = this.size * 0.5f;
					this.geoContainer = new FContainer();
					this.geoContainer.AddChild(finstancedGeoSprite2);
					this.AddChild(this.geoContainer);
					return;
				}
				if (this.type == Icon.Type.TWITTER)
				{
					FInstancedGeoSprite twitter = GeoFactory.Instance.GetTwitter(this.size, this.color.GetColor(this.theme), this.layer);
					this.geoContainer = new FContainer();
					this.geoContainer.AddChild(twitter);
					this.AddChild(this.geoContainer);
					return;
				}
				if (this.type == Icon.Type.DPC)
				{
					FInstancedGeoSprite dpc = GeoFactory.Instance.GetDPC(this.size, this.color.GetColor(this.theme), this.layer);
					this.geoContainer = new FContainer();
					this.geoContainer.AddChild(dpc);
					this.AddChild(this.geoContainer);
					return;
				}
				if (this.type == Icon.Type.MUTATE_STATION)
				{
					FInstancedGeoSprite stationChange = GeoFactory.Instance.GetStationChange(this.size, this.color.GetColor(this.theme), this.layer);
					this.geoContainer = new FContainer();
					this.geoContainer.AddChild(stationChange);
					this.AddChild(this.geoContainer);
					return;
				}
				if (this.type == Icon.Type.PASSENGER_LEVEL_1)
				{
					this.geoContainer = GeoFactory.Instance.GetPassengerLevel(this.size, this.color.GetColor(this.theme), this.layer, 0);
					this.AddChild(this.geoContainer);
					return;
				}
				if (this.type == Icon.Type.PASSENGER_LEVEL_2)
				{
					this.geoContainer = GeoFactory.Instance.GetPassengerLevel(this.size, this.color.GetColor(this.theme), this.layer, 1);
					this.AddChild(this.geoContainer);
					return;
				}
				if (this.type == Icon.Type.PASSENGER_LEVEL_3)
				{
					this.geoContainer = GeoFactory.Instance.GetPassengerLevel(this.size, this.color.GetColor(this.theme), this.layer, 3);
					this.AddChild(this.geoContainer);
					return;
				}
				if (this.type == Icon.Type.DELETE_CROSS)
				{
					FInstancedGeoSprite cross = GeoFactory.Instance.GetCross(this.size * 0.5f, Constants.PERSISTENT_WHITE, Main.Instance.Scene.MenuDetailPartitionId, this.layer);
					FInstancedGeoSprite finstancedGeoSprite3 = new FInstancedGeoSprite(GeoFactory.Instance.UnitCircleSmall, Main.Instance.Scene.MenuDetailPartitionId, this.layer, FInstancedGeoShader.Standard);
					finstancedGeoSprite3.color = this.color.GetColor(this.theme);
					finstancedGeoSprite3.scale = this.size * 0.5f;
					this.geoContainer = new FContainer();
					this.geoContainer.AddChild(finstancedGeoSprite3);
					this.geoContainer.AddChild(cross);
					this.AddChild(this.geoContainer);
					return;
				}
				if (this.type == Icon.Type.FAQ)
				{
					FInstancedGeoSprite faq = GeoFactory.Instance.GetFAQ(this.size, this.color.GetColor(this.theme));
					this.geoContainer = new FContainer();
					this.geoContainer.AddChild(faq);
					this.AddChild(this.geoContainer);
					return;
				}
				if (this.type == Icon.Type.TRAIN_BUTTON)
				{
					FInstancedGeoSprite finstancedGeoSprite4 = new FInstancedGeoSprite(GeoFactory.Instance.UnitCircleSmall, Main.Instance.Scene.MenuDetailPartitionId, this.layer, FInstancedGeoShader.Standard);
					finstancedGeoSprite4.color = this.color.GetColor(this.theme);
					finstancedGeoSprite4.scale = this.size * 0.5f;
					FInstancedGeoSprite assetIcon = GeoFactory.Instance.GetAssetIcon(AssetType.Locomotive, this.size, Constants.PERSISTENT_WHITE, Main.Instance.Scene.MenuDetailPartitionId, this.layer);
					assetIcon.scale = this.size * 0.5f;
					this.geoContainer = new FContainer();
					this.geoContainer.AddChild(finstancedGeoSprite4);
					this.geoContainer.AddChild(assetIcon);
					this.AddChild(this.geoContainer);
					return;
				}
				if (this.type == Icon.Type.LINE_BUTTON)
				{
					FInstancedGeoSprite finstancedGeoSprite5 = new FInstancedGeoSprite(GeoFactory.Instance.UnitCircleSmall, Main.Instance.Scene.MenuDetailPartitionId, this.layer, FInstancedGeoShader.Standard);
					finstancedGeoSprite5.color = this.color.GetColor(this.theme);
					finstancedGeoSprite5.scale = this.size * 0.5f;
					FInstancedGeoSprite assetIcon2 = GeoFactory.Instance.GetAssetIcon(AssetType.Line, this.size, Constants.PERSISTENT_WHITE, Main.Instance.Scene.MenuDetailPartitionId, this.layer);
					assetIcon2.scale = this.size * 0.5f;
					this.geoContainer = new FContainer();
					this.geoContainer.AddChild(finstancedGeoSprite5);
					this.geoContainer.AddChild(assetIcon2);
					this.AddChild(this.geoContainer);
					return;
				}
				if (this.type == Icon.Type.TOGGLE_ON)
				{
					FContainer toggleOn = GeoFactory.Instance.GetToggleOn(this.size, this.color.GetColor(this.theme), Constants.WHITE);
					this.geoContainer = new FContainer();
					this.geoContainer.AddChild(toggleOn);
					this.AddChild(this.geoContainer);
					return;
				}
				if (this.type == Icon.Type.TOGGLE_OFF)
				{
					FContainer toggleOff = GeoFactory.Instance.GetToggleOff(this.size, this.color.GetColor(this.theme), Constants.WHITE);
					this.geoContainer = new FContainer();
					this.geoContainer.AddChild(toggleOff);
					this.AddChild(this.geoContainer);
					return;
				}
				if (this.type == Icon.Type.CROSS)
				{
					FInstancedGeoSprite cross2 = GeoFactory.Instance.GetCross(this.size, this.color.GetColor(this.theme), Main.Instance.Scene.MenuDetailPartitionId, this.layer);
					this.geoContainer = new FContainer();
					this.geoContainer.AddChild(cross2);
					this.AddChild(this.geoContainer);
					return;
				}
				if (this.type == Icon.Type.TICK)
				{
					FGeoSprite tick = GeoFactory.Instance.GetTick(this.size, this.color.GetColor(this.theme), Main.Instance.Scene.MenuDetailPartitionId, this.layer);
					this.geoContainer = new FContainer();
					this.geoContainer.AddChild(tick);
					this.AddChild(this.geoContainer);
					return;
				}
				if (this.type == Icon.Type.ASSET)
				{
					FInstancedGeoSprite assetIcon3 = GeoFactory.Instance.GetAssetIcon(this.assetType, this.size, this.color.GetColor(this.theme), Main.Instance.Scene.MenuDetailPartitionId, this.layer);
					this.geoContainer = new FContainer();
					this.geoContainer.AddChild(assetIcon3);
					this.AddChild(this.geoContainer);
					return;
				}
				if (this.type == Icon.Type.PASSENGER)
				{
					FInstancedGeoSprite passenger = GeoFactory.Instance.GetPassenger(this.size * 1.1f, this.theme, Main.Instance.Scene.MenuDetailPartitionId, this.layer);
					passenger.x += this.size / 4f;
					this.geoContainer = new FContainer();
					this.geoContainer.AddChild(passenger);
					this.AddChild(this.geoContainer);
					return;
				}
				if (this.type == Icon.Type.TEA)
				{
					this.geoContainer = new FContainer();
					this.geoContainer.AddChild(GeoFactory.Instance.GetTea(this.size * 1.3f, this.color.GetColor(this.theme), Main.Instance.Scene.MenuDetailPartitionId, this.layer));
					this.AddChild(this.geoContainer);
					return;
				}
				if (this.type == Icon.Type.BAGUETTE)
				{
					FInstancedGeoSprite baguette = GeoFactory.Instance.GetBaguette(this.size * 1.3f, this.color.GetColor(this.theme), Main.Instance.Scene.MenuDetailPartitionId, this.layer);
					this.geoContainer = new FContainer();
					this.geoContainer.AddChild(baguette);
					this.AddChild(this.geoContainer);
					return;
				}
				if (this.type == Icon.Type.HOT_DOG)
				{
					FInstancedGeoSprite hotDog = GeoFactory.Instance.GetHotDog(this.size * 1.3f, this.color.GetColor(this.theme), Main.Instance.Scene.MenuDetailPartitionId, this.layer);
					this.geoContainer = new FContainer();
					this.geoContainer.AddChild(hotDog);
					this.AddChild(this.geoContainer);
					return;
				}
				if (this.type == Icon.Type.CLOCK)
				{
					this.geoContainer = GeoFactory.Instance.GetClockIcon(this.size, this.color.GetColor(this.theme), this.SecondaryColor, this.SecondaryColor, 1, this.layer);
					this.AddChild(this.geoContainer);
					return;
				}
				if (this.type == Icon.Type.CONTROLLER)
				{
					FInstancedGeoSprite playGamesController = GeoFactory.Instance.GetPlayGamesController(this.size, this.color.GetColor(this.theme), this.layer);
					this.geoContainer = new FContainer();
					if (playGamesController != null)
					{
						this.geoContainer.AddChild(playGamesController);
					}
					this.AddChild(this.geoContainer);
					return;
				}
				if (this.type == Icon.Type.DOWNLOAD_GIF)
				{
					this.geoContainer = new FContainer();
					this.geoContainer.AddChild(GeoFactory.Instance.GetDownloadGifIcon(this.size, this.color.GetColor(this.theme), Main.Instance.Scene.MenuDetailPartitionId));
					this.AddChild(this.geoContainer);
					return;
				}
				if (this.type == Icon.Type.UPLOAD_UGC)
				{
					this.geoContainer = new FContainer();
					this.geoContainer.AddChild(GeoFactory.Instance.GetUploadIcon(this.size, this.color.GetColor(this.theme), Main.Instance.Scene.MenuDetailPartitionId));
					this.AddChild(this.geoContainer);
					return;
				}
				if (this.type == Icon.Type.DOWNLOAD_UGC)
				{
					this.geoContainer = new FContainer();
					this.geoContainer.AddChild(GeoFactory.Instance.GetDownloadIcon(this.size, this.color.GetColor(this.theme), Main.Instance.Scene.MenuDetailPartitionId));
					this.AddChild(this.geoContainer);
					return;
				}
				if (this.type == Icon.Type.STEAM)
				{
					this.geoContainer = new FContainer();
					this.geoContainer.AddChild(GeoFactory.Instance.GetSteam(this.size, this.color.GetColor(this.theme), Main.Instance.Scene.MenuDetailPartitionId));
					this.AddChild(this.geoContainer);
					return;
				}
				if (this.type == Icon.Type.DELETE_RUBBISH_BIN)
				{
					FInstancedGeoSprite delete = GeoFactory.Instance.GetDelete(this.size * 0.5f, this.color.GetColor(this.theme), this.PartitionId, this.layer);
					this.geoContainer = new FContainer();
					this.geoContainer.AddChild(delete);
					this.AddChild(this.geoContainer);
					return;
				}
				if (this.type == Icon.Type.EDIT)
				{
					FInstancedGeoSprite edit = GeoFactory.Instance.GetEdit(this.size * 0.5f, this.color.GetColor(this.theme), this.PartitionId, this.layer);
					this.geoContainer = new FContainer();
					this.geoContainer.AddChild(edit);
					this.AddChild(this.geoContainer);
					return;
				}
				if (this.type == Icon.Type.FOLDER)
				{
					this.geoContainer = new FContainer();
					this.geoContainer.AddChild(GeoFactory.Instance.GetFolderIcon(this.size, this.color.GetColor(this.theme), Main.Instance.Scene.MenuDetailPartitionId));
					this.AddChild(this.geoContainer);
					return;
				}
				if (this.type == Icon.Type.CLOCK_SHORT)
				{
					this.geoContainer = new FContainer();
					this.geoContainer.AddChild(GeoFactory.Instance.GetClockShortIcon(this.size, this.color.GetColor(this.theme), Main.Instance.Scene.MenuDetailPartitionId));
					this.AddChild(this.geoContainer);
					return;
				}
				if (this.type == Icon.Type.CLOCK_LONG)
				{
					this.geoContainer = new FContainer();
					this.geoContainer.AddChild(GeoFactory.Instance.GetClockLongIcon(this.size, this.color.GetColor(this.theme), Main.Instance.Scene.MenuDetailPartitionId));
					this.AddChild(this.geoContainer);
					return;
				}
				if (this.type == Icon.Type.GIF_CAPTURE)
				{
					this.geoContainer = new FContainer();
					this.geoContainer.AddChild(GeoFactory.Instance.GetGif(this.size, this.color.GetColor(this.theme), Main.Instance.Scene.MenuDetailPartitionId, this.layer));
					this.AddChild(this.geoContainer);
					return;
				}
				if (this.type == Icon.Type.PERSON_HEAD)
				{
					this.geoContainer = new FContainer();
					this.geoContainer.AddChild(GeoFactory.Instance.GetPersonHeadIcon(this.size, this.color.GetColor(this.theme), Main.Instance.Scene.MenuDetailPartitionId));
					this.AddChild(this.geoContainer);
					return;
				}
				if (this.type == Icon.Type.TEXT)
				{
					this.geoContainer = new FContainer();
					this.geoContainer.AddChild(GeoFactory.Instance.GetTextIcon(this.size, this.color.GetColor(this.theme), Main.Instance.Scene.MenuDetailPartitionId));
					this.AddChild(this.geoContainer);
					return;
				}
				if (this.type == Icon.Type.PHOTO_FRAME)
				{
					this.geoContainer = new FContainer();
					this.geoContainer.AddChild(GeoFactory.Instance.GetPhotoFrameIcon(this.size, this.color.GetColor(this.theme), Main.Instance.Scene.MenuDetailPartitionId));
					this.AddChild(this.geoContainer);
					return;
				}
				if (this.type == Icon.Type.MOTORWAYS_PIN)
				{
					this.geoContainer = new FContainer();
					FInstancedGeoSprite motorwaysPin = GeoFactory.Instance.GetMotorwaysPin(this.size, this.color.GetColor(this.theme));
					this.geoContainer.AddChild(motorwaysPin);
					this.AddChild(this.geoContainer);
				}
			}
		}

		// Token: 0x17000994 RID: 2452
		// (get) Token: 0x06002701 RID: 9985 RVA: 0x000EFF04 File Offset: 0x000EE104
		// (set) Token: 0x06002702 RID: 9986 RVA: 0x000EFF0C File Offset: 0x000EE10C
		public CircadianColor SecondaryColor { get; set; }

		// Token: 0x17000995 RID: 2453
		// (get) Token: 0x06002703 RID: 9987 RVA: 0x000EFF15 File Offset: 0x000EE115
		// (set) Token: 0x06002704 RID: 9988 RVA: 0x000EFF20 File Offset: 0x000EE120
		public CircadianColor Color
		{
			get
			{
				return this.color;
			}
			set
			{
				if (this.color == value)
				{
					return;
				}
				this.color = value;
				if (this.geoContainer != null)
				{
					for (int i = 0; i < this.geoContainer.GetChildCount(); i++)
					{
						FGeoSprite fgeoSprite = this.geoContainer.GetChildAt(i) as FGeoSprite;
						if (fgeoSprite != null)
						{
							fgeoSprite.color = ((this.theme != null) ? this.color.GetColor(this.theme) : this.color);
						}
						FInstancedGeoSprite finstancedGeoSprite = this.geoContainer.GetChildAt(i) as FInstancedGeoSprite;
						if (finstancedGeoSprite != null)
						{
							finstancedGeoSprite.color = ((this.theme != null) ? this.color.GetColor(this.theme) : this.color);
						}
					}
				}
			}
		}

		// Token: 0x06002705 RID: 9989 RVA: 0x000EFFE7 File Offset: 0x000EE1E7
		public void SetOverrideBackgroundColor(Color32 color)
		{
			this.OverrideBackgroundColor = new CircadianColor(color, false);
		}

		// Token: 0x17000996 RID: 2454
		// (get) Token: 0x06002706 RID: 9990 RVA: 0x000EFFF6 File Offset: 0x000EE1F6
		// (set) Token: 0x06002707 RID: 9991 RVA: 0x000EFFFE File Offset: 0x000EE1FE
		public CircadianColor OverrideBackgroundColor
		{
			get
			{
				return this.overrideBackgroundColor;
			}
			set
			{
				if (this.overrideBackgroundColor == value)
				{
					return;
				}
				this.overrideBackgroundColor = value;
				this.UpdateColor();
			}
		}

		// Token: 0x06002708 RID: 9992 RVA: 0x000F0018 File Offset: 0x000EE218
		public void UpdateAllColors(FContainer container, Color newColor)
		{
			if (this.type == Icon.Type.PASSENGER_LEVEL_1 || this.type == Icon.Type.PASSENGER_LEVEL_2 || this.type == Icon.Type.PASSENGER_LEVEL_3 || this.type == Icon.Type.LINE_BUTTON || this.type == Icon.Type.TRAIN_BUTTON || this.type == Icon.Type.DELETE_CROSS)
			{
				return;
			}
			for (int i = 0; i < container.GetChildCount(); i++)
			{
				Color color = newColor;
				if ((this.type == Icon.Type.TOGGLE_ON || this.type == Icon.Type.TOGGLE_OFF) && i == container.GetChildCount() - 1)
				{
					color = Constants.WHITE.GetColor(this.theme);
				}
				if ((this.type == Icon.Type.TEA || this.type == Icon.Type.CLOCK) && i > 0)
				{
					color = this.SecondaryColor.GetColor(this.theme);
				}
				FGeoSprite fgeoSprite = container.GetChildAt(i) as FGeoSprite;
				if (fgeoSprite != null)
				{
					fgeoSprite.color = color;
				}
				FInstancedGeoSprite finstancedGeoSprite = container.GetChildAt(i) as FInstancedGeoSprite;
				if (finstancedGeoSprite != null)
				{
					finstancedGeoSprite.color = color;
				}
				FContainer fcontainer = container.GetChildAt(i) as FContainer;
				if (fcontainer != null)
				{
					this.UpdateAllColors(fcontainer, newColor);
				}
			}
		}

		// Token: 0x17000997 RID: 2455
		// (get) Token: 0x06002709 RID: 9993 RVA: 0x000F0132 File Offset: 0x000EE332
		// (set) Token: 0x0600270A RID: 9994 RVA: 0x000F013A File Offset: 0x000EE33A
		public int BackgroundAlpha
		{
			get
			{
				return this.backgroundAlpha;
			}
			set
			{
				this.backgroundAlpha = value;
				this.UpdateAlpha(this.geoContainer);
			}
		}

		// Token: 0x0600270B RID: 9995 RVA: 0x000F0150 File Offset: 0x000EE350
		private void UpdateAlpha(FContainer container)
		{
			if (container != null)
			{
				for (int i = 0; i < container.GetChildCount(); i++)
				{
					if ((this.type == Icon.Type.ASSET || this.type == Icon.Type.TEA || this.type == Icon.Type.CLOCK) && i > 0)
					{
						return;
					}
					FContainer fcontainer = container.GetChildAt(i) as FContainer;
					if (fcontainer != null)
					{
						this.UpdateAlpha(fcontainer);
					}
					else
					{
						container.GetChildAt(i).alpha = this.backgroundAlpha;
					}
				}
			}
		}

		// Token: 0x0600270C RID: 9996 RVA: 0x000F01C0 File Offset: 0x000EE3C0
		public void UpdateColor()
		{
			if (this.geoContainer != null)
			{
				Color color = (this.theme.IsDark ? this.color.NightColor : this.color.DayColor);
				this.UpdateAllColors(this.geoContainer, color);
			}
		}

		// Token: 0x0600270D RID: 9997 RVA: 0x000F020D File Offset: 0x000EE40D
		public void HandleThemeChanged(Theme theme)
		{
			this.theme = theme;
			this.UpdateColor();
		}

		// Token: 0x17000998 RID: 2456
		// (get) Token: 0x0600270E RID: 9998 RVA: 0x000F021C File Offset: 0x000EE41C
		private CircadianColor BackgroundColor
		{
			get
			{
				if (this.overrideBackgroundColor != null)
				{
					return this.overrideBackgroundColor;
				}
				if (this.type == Icon.Type.CAMERA)
				{
					return Constants.BLUE;
				}
				if (this.type == Icon.Type.AUDIO_OFF)
				{
					return Constants.BLACK;
				}
				if (this.type == Icon.Type.DISK && (this.color == Constants.WHITE || this.color == Constants.PERSISTENT_WHITE))
				{
					return Constants.BLUE;
				}
				return Constants.WHITE;
			}
		}

		// Token: 0x04001A7B RID: 6779
		private Icon.Type type;

		// Token: 0x04001A7C RID: 6780
		private CardinalDirection direction;

		// Token: 0x04001A7D RID: 6781
		private StationType stationType;

		// Token: 0x04001A7E RID: 6782
		private AssetType assetType;

		// Token: 0x04001A7F RID: 6783
		private CircadianColor color;

		// Token: 0x04001A80 RID: 6784
		private CircadianColor overrideBackgroundColor;

		// Token: 0x04001A81 RID: 6785
		private Theme theme;

		// Token: 0x04001A82 RID: 6786
		private int layer;

		// Token: 0x04001A83 RID: 6787
		private float size;

		// Token: 0x04001A84 RID: 6788
		private bool flip;

		// Token: 0x04001A85 RID: 6789
		private int backgroundAlpha = 255;

		// Token: 0x04001A86 RID: 6790
		private FContainer geoContainer;

		// Token: 0x020003B3 RID: 947
		public enum Type
		{
			// Token: 0x04001A89 RID: 6793
			ARROW,
			// Token: 0x04001A8A RID: 6794
			ARROWHEAD,
			// Token: 0x04001A8B RID: 6795
			CAMERA,
			// Token: 0x04001A8C RID: 6796
			DISK,
			// Token: 0x04001A8D RID: 6797
			FRIENDS,
			// Token: 0x04001A8E RID: 6798
			LEADERBOARD,
			// Token: 0x04001A8F RID: 6799
			MOVIE,
			// Token: 0x04001A90 RID: 6800
			PADLOCK,
			// Token: 0x04001A91 RID: 6801
			STATISTICS,
			// Token: 0x04001A92 RID: 6802
			SHARE,
			// Token: 0x04001A93 RID: 6803
			AUDIO_ON,
			// Token: 0x04001A94 RID: 6804
			AUDIO_OFF,
			// Token: 0x04001A95 RID: 6805
			DAY_MODE,
			// Token: 0x04001A96 RID: 6806
			NIGHT_MODE,
			// Token: 0x04001A97 RID: 6807
			ACHIEVEMENT,
			// Token: 0x04001A98 RID: 6808
			GIF,
			// Token: 0x04001A99 RID: 6809
			STATION,
			// Token: 0x04001A9A RID: 6810
			EMAIL,
			// Token: 0x04001A9B RID: 6811
			FACEBOOK,
			// Token: 0x04001A9C RID: 6812
			TWITTER,
			// Token: 0x04001A9D RID: 6813
			FORUM,
			// Token: 0x04001A9E RID: 6814
			NEWSLETTER,
			// Token: 0x04001A9F RID: 6815
			DPC,
			// Token: 0x04001AA0 RID: 6816
			MUTATE_STATION,
			// Token: 0x04001AA1 RID: 6817
			PASSENGER_LEVEL_1,
			// Token: 0x04001AA2 RID: 6818
			PASSENGER_LEVEL_2,
			// Token: 0x04001AA3 RID: 6819
			PASSENGER_LEVEL_3,
			// Token: 0x04001AA4 RID: 6820
			DELETE_CROSS,
			// Token: 0x04001AA5 RID: 6821
			FAQ,
			// Token: 0x04001AA6 RID: 6822
			TRAIN_BUTTON,
			// Token: 0x04001AA7 RID: 6823
			LINE_BUTTON,
			// Token: 0x04001AA8 RID: 6824
			TOGGLE_ON,
			// Token: 0x04001AA9 RID: 6825
			TOGGLE_OFF,
			// Token: 0x04001AAA RID: 6826
			CIRCLE,
			// Token: 0x04001AAB RID: 6827
			CROSS,
			// Token: 0x04001AAC RID: 6828
			TICK,
			// Token: 0x04001AAD RID: 6829
			ASSET,
			// Token: 0x04001AAE RID: 6830
			PASSENGER,
			// Token: 0x04001AAF RID: 6831
			TEA,
			// Token: 0x04001AB0 RID: 6832
			BAGUETTE,
			// Token: 0x04001AB1 RID: 6833
			HOT_DOG,
			// Token: 0x04001AB2 RID: 6834
			CLOCK,
			// Token: 0x04001AB3 RID: 6835
			CONTROLLER,
			// Token: 0x04001AB4 RID: 6836
			DOWNLOAD_GIF,
			// Token: 0x04001AB5 RID: 6837
			UPLOAD_UGC,
			// Token: 0x04001AB6 RID: 6838
			DOWNLOAD_UGC,
			// Token: 0x04001AB7 RID: 6839
			STEAM,
			// Token: 0x04001AB8 RID: 6840
			DELETE_RUBBISH_BIN,
			// Token: 0x04001AB9 RID: 6841
			EDIT,
			// Token: 0x04001ABA RID: 6842
			FOLDER,
			// Token: 0x04001ABB RID: 6843
			HISTOGRAM,
			// Token: 0x04001ABC RID: 6844
			SURROUNDING_ENTRIES,
			// Token: 0x04001ABD RID: 6845
			GLOBE,
			// Token: 0x04001ABE RID: 6846
			CLOCK_SHORT,
			// Token: 0x04001ABF RID: 6847
			CLOCK_LONG,
			// Token: 0x04001AC0 RID: 6848
			GIF_CAPTURE,
			// Token: 0x04001AC1 RID: 6849
			PERSON_HEAD,
			// Token: 0x04001AC2 RID: 6850
			TEXT,
			// Token: 0x04001AC3 RID: 6851
			PHOTO_FRAME,
			// Token: 0x04001AC4 RID: 6852
			MOTORWAYS_PIN
		}
	}
}
