using System;
using System.Collections.Generic;
using Metro;
using UnityEngine;

namespace UI
{
	// Token: 0x020003BF RID: 959
	internal class LeaderboardPanel : Panel
	{
		// Token: 0x06002787 RID: 10119 RVA: 0x000F262C File Offset: 0x000F082C
		public LeaderboardPanel(Theme theme, Leaderboard leaderboard)
			: base(theme, LeaderboardPanel.MARGIN * 2f + LeaderboardPanel.LeaderboardWidth, false, null)
		{
			if (LeaderboardPanel.HistogramNotchGeo == null)
			{
				FPath fpath = new FPath(4, true);
				fpath.SetPoint(0, new Vector2(-2f, 0f));
				fpath.SetPoint(1, new Vector2(2f, 0f));
				fpath.SetPoint(2, new Vector2(2f, -16f));
				fpath.SetPoint(3, new Vector2(-2f, -16f));
				LeaderboardPanel.HistogramNotchGeo = fpath.Fill(FFillType.TriangleFan, null, true);
				fpath.SetPoint(0, new Vector2(0f, 0f));
				fpath.SetPoint(1, new Vector2(LeaderboardPanel.LeaderboardWidth + LeaderboardPanel.MARGIN * 2f, 0f));
				fpath.SetPoint(2, new Vector2(LeaderboardPanel.LeaderboardWidth + LeaderboardPanel.MARGIN * 2f, -4f));
				fpath.SetPoint(3, new Vector2(0f, -4f));
				LeaderboardPanel.HistogramAxisGeo = fpath.Fill(FFillType.TriangleFan, null, true);
			}
			int menuGeoPartitionId = Main.Instance.Scene.MenuGeoPartitionId;
			for (int i = 0; i < LeaderboardPanel.HISTOGRAM_NOTCH_COUNT; i++)
			{
				FInstancedGeoSprite finstancedGeoSprite = new FInstancedGeoSprite(LeaderboardPanel.HistogramNotchGeo, menuGeoPartitionId, 0, FInstancedGeoShader.Standard);
				finstancedGeoSprite.color = LeaderboardPanel.HISTOGRAM_AXIS_COLOR;
				this.histogramNotchSprites.Add(finstancedGeoSprite);
				this.histogramNotchLabels.Add(new FLabel(LeaderboardPanel.NotchFont.GetFFont(LocaleDatabase.Instance.FallbackLocale), "0", TextDirection.LEFT_TO_RIGHT, menuGeoPartitionId, 0, null));
			}
			this.histogramAxisSprite = new FInstancedGeoSprite(LeaderboardPanel.HistogramAxisGeo, menuGeoPartitionId, 0, FInstancedGeoShader.Standard);
			this.histogramAxisSprite.color = LeaderboardPanel.HISTOGRAM_AXIS_COLOR;
			this.histogramYouLabel = new Label(theme, StringId.YOU, LeaderboardPanel.HeadingFont, Constants.BLACK, TextJustification.Center, -1f, menuGeoPartitionId, 0, null);
			this.histogramScoreLabel = new Label(theme, new LocalizedString(LocaleDatabase.Instance.CurrentLocale, ""), LeaderboardPanel.EntryFont, Constants.DARK_GREY, TextJustification.Center, -1f, menuGeoPartitionId, 0, null);
			this.histogramScorePercentileLabel = new Label(theme, new LocalizedString(LocaleDatabase.Instance.CurrentLocale, ""), LeaderboardPanel.PercentileFont, Constants.DARK_GREY, TextJustification.Center, -1f, menuGeoPartitionId, 0, null);
			this.selectedFilter = (LeaderboardFilter)0;
			this.currentlyShownFilter = (LeaderboardFilter)0;
			this.MeasurePanel();
			this.filterPanel = new Panel(theme, LeaderboardPanel.LeaderboardWidth, false, null);
			this.filterPanel.CreateButtonContext();
			this.filterPanel.x = 0f;
			this.filterPanel.y = -(this.headerRowHeight + this.entryRowHeight * (float)LeaderboardPanel.MaxNumRows + LeaderboardPanel.MODE_BUTTON_MARGIN);
			this.body.AddChild(this.filterPanel);
			this.minHistogramY = -(this.headerRowHeight + this.entryRowHeight * (float)(LeaderboardPanel.MaxNumRows - 1));
			this.maxHistogramY = -(this.headerRowHeight + this.entryRowHeight * 1.667f);
			this.buttonContext = new ButtonContext();
			this.ownsButtonContext = true;
			this.errorPanel = new Panel(theme, LeaderboardPanel.LeaderboardWidth, false, null);
			this.SetLeaderboard(leaderboard, -1);
		}

		// Token: 0x06002788 RID: 10120 RVA: 0x000F29CC File Offset: 0x000F0BCC
		public override void HandleThemeChanged(Theme theme)
		{
			base.HandleThemeChanged(theme);
			foreach (IconCircleRadioButton iconCircleRadioButton in this.filterButtons)
			{
				iconCircleRadioButton.HandleThemeChanged(theme);
			}
			foreach (FInstancedGeoSprite finstancedGeoSprite in this.histogramNotchSprites)
			{
				finstancedGeoSprite.color = LeaderboardPanel.HISTOGRAM_AXIS_COLOR;
			}
			this.histogramAxisSprite.color = LeaderboardPanel.HISTOGRAM_AXIS_COLOR;
			foreach (FLabel flabel in this.histogramNotchLabels)
			{
				flabel.color = LeaderboardPanel.HISTOGRAM_AXIS_COLOR;
			}
		}

		// Token: 0x06002789 RID: 10121 RVA: 0x000F2ACC File Offset: 0x000F0CCC
		public override void Release()
		{
			this.SetLeaderboard(null, -1);
			base.Release();
		}

		// Token: 0x170009BD RID: 2493
		// (get) Token: 0x0600278A RID: 10122 RVA: 0x000F2ADC File Offset: 0x000F0CDC
		public Leaderboard Leaderboard
		{
			get
			{
				return this.leaderboard;
			}
		}

		// Token: 0x0600278B RID: 10123 RVA: 0x000F2AE4 File Offset: 0x000F0CE4
		public void SetLeaderboard(Leaderboard newLeaderboard, int defaultScore = -1)
		{
			if (this.leaderboard != newLeaderboard)
			{
				if (this.leaderboard != null)
				{
					this.leaderboard.SignalChange -= this.OnLeaderboardChange;
					this.leaderboard.Histogram.StateChanged -= this.OnHistogramStateChanged;
				}
				this.leaderboard = newLeaderboard;
				if (this.leaderboard != null)
				{
					this.leaderboard.SignalChange += this.OnLeaderboardChange;
					this.leaderboard.Histogram.StateChanged += this.OnHistogramStateChanged;
				}
			}
			this.localPlayerScore = defaultScore;
			this.localPlayerRank = -1L;
			if (this.leaderboard != null)
			{
				this.BuildFilterButtons();
			}
		}

		// Token: 0x0600278C RID: 10124 RVA: 0x000F2B94 File Offset: 0x000F0D94
		public void Update(TimeInterval time)
		{
			if (this.loadingIndicator != null)
			{
				this.timeSinceLoad += time.Delta;
				this.UpdateLoadingIndicator();
			}
			if (this.isHistogramAnimating && this.histogramVisibilityTime >= 0f)
			{
				this.isHistogramAnimating = false;
				this.histogramVisibilityTime += time.UnsyncedDelta;
				foreach (FGeoSprite fgeoSprite in this.histogramColumnSprites)
				{
					this.body.RemoveChild(fgeoSprite);
				}
				this.histogramColumnSprites.Clear();
				float num = LeaderboardPanel.LeaderboardWidth + LeaderboardPanel.MARGIN * 2f;
				CircadianColor circadianColor = Constants.DARK_GREY;
				FPath fpath = null;
				float num2 = 0f;
				CircadianColor circadianColor2 = LeaderboardPanel.LOCAL_COLOR;
				int num3 = -1;
				if (this.histogramPlayerX >= 0f)
				{
					num3 = Mathf.FloorToInt(26f * this.histogramPlayerX);
					num3 = Mathf.Clamp(num3, 0, 26);
					if (this.histogramVisibilityTime >= (float)num3 * 0.0289f)
					{
						this.localScoreVisibilityTime += time.UnsyncedDelta;
						float num4 = GoEaseExponential.EaseOut(Mathf.Max(0f, this.localScoreVisibilityTime), 0f, 1f, 0.45f);
						if (num4 < 1f)
						{
							circadianColor2 = new CircadianColor(Color32.Lerp(LeaderboardPanel.HISTOGRAM_COLUMN_COLOR.DayColor, circadianColor2.DayColor, num4), Color32.Lerp(LeaderboardPanel.HISTOGRAM_COLUMN_COLOR.NightColor, circadianColor2.NightColor, num4));
						}
					}
				}
				for (int i = 0; i < this.histogramColumnHeights.Count; i++)
				{
					float num5 = this.histogramVisibilityTime - (float)i * 0.0289f;
					float num6 = Mathf.Lerp(0.35f, 0.55f, this.histogramColumnHeights[i]);
					float num7 = GoEaseExponential.EaseOut(Mathf.Max(0f, num5), 0f, 1f, num6);
					this.isHistogramAnimating |= num7 < 1f;
					float num8 = (float)i / (float)this.histogramColumnHeights.Count * num;
					float num9 = (float)(i + 1) / (float)this.histogramColumnHeights.Count * num;
					float num10 = this.histogramColumnHeights[i] * num7;
					CircadianColor circadianColor3 = ((i == num3) ? circadianColor2 : LeaderboardPanel.HISTOGRAM_COLUMN_COLOR);
					if ((num10 <= 0f || circadianColor3 != circadianColor) && fpath != null)
					{
						this.AddHistogramColumnPathPoint(fpath, new Vector2(num8, this.minHistogramY));
						FGeoSprite fgeoSprite2 = new FGeoSprite(fpath.Fill(FFillType.Concave, null, true), Main.Instance.Scene.MenuDetailPartitionId, 0, null, -1, null);
						fgeoSprite2.color = circadianColor;
						this.body.AddChild(fgeoSprite2);
						this.histogramColumnSprites.Add(fgeoSprite2);
						fpath = null;
					}
					if (num10 > 0f)
					{
						if (fpath == null)
						{
							fpath = new FPath(true);
							this.AddHistogramColumnPathPoint(fpath, new Vector2(num8, this.minHistogramY));
						}
						float num11 = Mathf.Lerp(this.minHistogramY, this.maxHistogramY, num10);
						this.AddHistogramColumnPathPoint(fpath, new Vector2(num8, num11));
						this.AddHistogramColumnPathPoint(fpath, new Vector2(num9, num11));
						num2 = num9;
					}
					circadianColor = circadianColor3;
				}
				if (fpath != null)
				{
					this.AddHistogramColumnPathPoint(fpath, new Vector2(num2, this.minHistogramY));
					FGeoSprite fgeoSprite3 = new FGeoSprite(fpath.Fill(FFillType.Concave, null, true), Main.Instance.Scene.MenuGeoPartitionId, 0, null, -1, null);
					fgeoSprite3.color = circadianColor;
					this.body.AddChild(fgeoSprite3);
					this.histogramColumnSprites.Add(fgeoSprite3);
				}
				if (this.localScoreVisibilityTime > 0f)
				{
					int num12 = Mathf.CeilToInt(Mathf.Clamp01(GoEaseLinear.EaseNone(this.localScoreVisibilityTime, 0f, 1f, 0.2f)) * 255f);
					this.histogramYouLabel.alpha = num12;
					this.histogramScoreLabel.alpha = num12;
					this.histogramScorePercentileLabel.alpha = num12;
					float num13 = 0.04f;
					using (List<FInstancedGeoSprite>.Enumerator enumerator2 = this.histogramYouDotSprites.GetEnumerator())
					{
						while (enumerator2.MoveNext())
						{
							FNode fnode = enumerator2.Current;
							float num14 = GoEaseLinear.EaseNone(this.localScoreVisibilityTime - num13, 0f, 1f, 0.1f);
							fnode.scale = Mathf.Clamp01(num14 * 4.5f * 0.5f);
							this.isHistogramAnimating |= num14 < 1f;
							num13 += 0.04f;
						}
						goto IL_04E6;
					}
				}
				this.histogramYouLabel.alpha = 0;
				this.histogramScoreLabel.alpha = 0;
				this.histogramScorePercentileLabel.alpha = 0;
				foreach (FInstancedGeoSprite finstancedGeoSprite in this.histogramYouDotSprites)
				{
					finstancedGeoSprite.scale = 0f;
				}
			}
			IL_04E6:
			Leaderboard leaderboard = this.leaderboard;
			if (leaderboard == null)
			{
				return;
			}
			leaderboard.Histogram.CheckDataExpiry();
		}

		// Token: 0x0600278D RID: 10125 RVA: 0x000F30C4 File Offset: 0x000F12C4
		private void AddHistogramColumnPathPoint(FPath path, Vector2 point)
		{
			int count = path.count;
			if (count != 0 && path.GetPoint(count - 1) == point)
			{
				return;
			}
			path.AddPoint(point);
		}

		// Token: 0x0600278E RID: 10126 RVA: 0x000F30F4 File Offset: 0x000F12F4
		public void RefreshLeaderboard()
		{
			this.DrawPanel();
			this._histogramIsReadyToRefresh = true;
		}

		// Token: 0x170009BE RID: 2494
		// (set) Token: 0x0600278F RID: 10127 RVA: 0x000F3103 File Offset: 0x000F1303
		public int DefaultScore
		{
			set
			{
				this.localPlayerScore = value;
				this.DrawPanel();
			}
		}

		// Token: 0x06002790 RID: 10128 RVA: 0x000F3114 File Offset: 0x000F1314
		private void MeasurePanel()
		{
			base.Clear();
			base.BeginRow();
			base.AddText(StringId.RANK, LeaderboardPanel.HeadingFont, Constants.BLACK, TextHeight.LINE, 0f, 0f, true, TextJustification.DontBreak, 1);
			base.EndRow(null);
			base.AddLine(0f, LeaderboardPanel.HeaderLineTopMargin, LeaderboardPanel.HeaderLineBottomMargin);
			this.headerRowHeight = this.cursor;
			base.BeginRow();
			string text = "1234567890";
			base.AddText(new LocalizedString(LocaleDatabase.Instance.CurrentLocale, text), LeaderboardPanel.NumberFont, Constants.DARK_GREY, TextHeight.LINE, LeaderboardPanel.ENTRY_MARGIN, LeaderboardPanel.ENTRY_MARGIN, true, TextJustification.DontBreak);
			base.EndRow(null);
			this.entryRowHeight = this.cursor - this.headerRowHeight;
			base.Clear();
		}

		// Token: 0x06002791 RID: 10129 RVA: 0x000F31EC File Offset: 0x000F13EC
		private void BuildFilterButtons()
		{
			if (this.leaderboard == null)
			{
				return;
			}
			LeaderboardFilter leaderboardFilter = this.leaderboard.SupportedFilters;
			if (leaderboardFilter == this.supportedFilters)
			{
				return;
			}
			this.filterPanel.Clear();
			this.filterButtons.Clear();
			this.supportedFilters = leaderboardFilter;
			if (leaderboardFilter == LeaderboardFilter.Histogram || leaderboardFilter == LeaderboardFilter.PlayerCentred || leaderboardFilter == LeaderboardFilter.Friends || leaderboardFilter == LeaderboardFilter.Global)
			{
				this.selectedFilter = leaderboardFilter;
				this.currentlyShownFilter = leaderboardFilter;
				return;
			}
			if (leaderboardFilter.HasFlag(LeaderboardFilter.Histogram))
			{
				this.histogramButton = this.AddFilterButton(Icon.Type.HISTOGRAM, LeaderboardFilter.Histogram);
			}
			if (leaderboardFilter.HasFlag(LeaderboardFilter.Native))
			{
				Icon.Type type = Icon.Type.SURROUNDING_ENTRIES;
				this.nativeButton = this.AddFilterButton(type, LeaderboardFilter.Native);
				this.nativeButton.IsRadio = false;
			}
			if (leaderboardFilter.HasFlag(LeaderboardFilter.PlayerCentred))
			{
				this.surroundingScoresButton = this.AddFilterButton(Icon.Type.SURROUNDING_ENTRIES, LeaderboardFilter.PlayerCentred);
			}
			if (leaderboardFilter.HasFlag(LeaderboardFilter.Friends))
			{
				this.friendsButton = this.AddFilterButton(Icon.Type.FRIENDS, LeaderboardFilter.Friends);
			}
			if (leaderboardFilter.HasFlag(LeaderboardFilter.Global))
			{
				this.globalButton = this.AddFilterButton(Icon.Type.GLOBE, LeaderboardFilter.Global);
			}
			if (this.filterButtons.Count > 0)
			{
				this.filterButtons[0].IsSelected = true;
				if (this.nativeButton != null && this.filterButtons[0] != this.nativeButton)
				{
					this.nativeButton.IsSelected = false;
					this.nativeButton.HandleSelectedButtonChanged(this.filterButtons[0]);
				}
			}
		}

		// Token: 0x06002792 RID: 10130 RVA: 0x000F336C File Offset: 0x000F156C
		private IconCircleRadioButton AddFilterButton(Icon.Type iconType, LeaderboardFilter filter)
		{
			IconCircleRadioButton iconCircleRadioButton = new IconCircleRadioButton(new Icon(this.theme, iconType, Constants.WHITE, false, -1f, 1), this.filterPanel.ButtonContext);
			iconCircleRadioButton.SignalPress += delegate(Button button, FTouch touch)
			{
				this.SetFilter(filter);
			};
			iconCircleRadioButton.Color = Constants.WHITE;
			this.filterPanel.AddElement(iconCircleRadioButton, new Vector2(iconCircleRadioButton.Dimensions.width * 0.5f + LeaderboardPanel.MODE_BUTTON_MARGIN + (float)this.filterButtons.Count * (iconCircleRadioButton.Dimensions.width + LeaderboardPanel.MODE_BUTTON_MARGIN), -iconCircleRadioButton.Dimensions.height * 1.2f * 0.5f));
			this.filterButtons.Add(iconCircleRadioButton);
			if (this.selectedFilter == (LeaderboardFilter)0)
			{
				this.selectedFilter = filter;
				this.currentlyShownFilter = filter;
			}
			return iconCircleRadioButton;
		}

		// Token: 0x06002793 RID: 10131 RVA: 0x000F3468 File Offset: 0x000F1668
		private void SetFilter(LeaderboardFilter newFilter)
		{
			if (newFilter == LeaderboardFilter.Native)
			{
				global::Metro.Debug.Log(string.Format("LeaderboardPanel.SetFilter to {0}, opening native window instead of changing filter.", LeaderboardFilter.Native));
				Platform.Instance.ShowLeaderboardUI(this.leaderboard);
				return;
			}
			global::Metro.Debug.Log(string.Format("LeaderboardPanel.SetFilter to {0} from {1}.", newFilter, this.selectedFilter));
			if (this.selectedFilter == newFilter)
			{
				return;
			}
			this.selectedFilter = newFilter;
			this.DrawPanel();
		}

		// Token: 0x06002794 RID: 10132 RVA: 0x000F34DC File Offset: 0x000F16DC
		private void DrawPanel()
		{
			global::Metro.Debug.Log("LeaderboardPanel.DrawPanel");
			base.Clear();
			this.histogramVisibilityTime = -1f;
			this.localScoreVisibilityTime = -1f;
			this.isHistogramAnimating = false;
			this.histogramColumnSprites.Clear();
			this.body.AddChild(this.filterPanel);
			if (this.selectedFilter == LeaderboardFilter.Histogram)
			{
				this.DrawHistogram();
				return;
			}
			this.DrawLeaderboard();
		}

		// Token: 0x06002795 RID: 10133 RVA: 0x000F3548 File Offset: 0x000F1748
		private void DrawHistogram()
		{
			global::Metro.Debug.Log(string.Format("LeaderboardPanel.DrawHistogram with filter {0} in state {1}.", this.selectedFilter, this.leaderboard.Histogram.State));
			if (this.leaderboard == null)
			{
				global::Metro.Debug.LogWarning("Leaderboard is null!", Array.Empty<object>());
				return;
			}
			this.currentlyShownFilter = LeaderboardFilter.Histogram;
			switch (this.leaderboard.Histogram.State)
			{
			case HistogramState.NotReady:
				this.leaderboard.Histogram.RequestData();
				this.UpdateLoadingIndicator();
				this.RemoveErrorMessage();
				return;
			case HistogramState.Loading:
				this.UpdateLoadingIndicator();
				this.RemoveErrorMessage();
				return;
			case HistogramState.Error:
			{
				HistogramError error = this.leaderboard.Histogram.Error;
				if (error != HistogramError.ConnectionError)
				{
					if (error - HistogramError.RequestError > 2)
					{
						return;
					}
					this.RemoveLoadingIndicator();
					this.RemoveErrorMessage();
					this.SetFilter(LeaderboardFilter.Global);
					this.selectedFilter = LeaderboardFilter.Histogram;
					this.currentlyShownFilter = LeaderboardFilter.Global;
				}
				else
				{
					this.RemoveLoadingIndicator();
					if (!Platform.Instance.SuppressOfflineErrors)
					{
						this.AddErrorMessage(StringId.LEADERBOARD_CONNECTION_ERROR);
						return;
					}
				}
				return;
			}
			case HistogramState.Ready:
				this.RemoveLoadingIndicator();
				this.RemoveErrorMessage();
				break;
			}
			this.histogramVisibilityTime = 0f;
			this.isHistogramAnimating = true;
			List<int> buckets = this.leaderboard.Histogram.Buckets;
			while (buckets.Count < 54)
			{
				buckets.Add(global::UnityEngine.Random.Range(0, 200));
			}
			int count = buckets.Count;
			int bucketSize = this.leaderboard.Histogram.BucketSize;
			this.histogramMaxScore = (float)(bucketSize * count);
			float num = this.histogramMaxScore / 26f;
			this.histogramColumnHeights.Clear();
			float num2 = 0f;
			for (int i = 0; i < 26; i++)
			{
				float num3 = (float)i * num;
				float num4 = (float)(i + 1) * num;
				int num5 = Mathf.FloorToInt(num3 / (float)bucketSize);
				float num6 = num3 / (float)bucketSize - (float)num5;
				int num7 = Mathf.FloorToInt(num4 / (float)bucketSize);
				float num8 = num4 / (float)bucketSize - (float)num7;
				if (num7 >= count)
				{
					num7 = count - 1;
					num8 = 1f;
				}
				float num9 = (float)buckets[num5] * (1f - num6);
				for (int j = num5 + 1; j <= num7; j++)
				{
					num9 += (float)buckets[j];
				}
				num9 -= (float)buckets[num7] * (1f - num8);
				this.histogramColumnHeights.Add(num9);
				num2 = Mathf.Max(num9, num2);
			}
			for (int k = 0; k < this.histogramColumnHeights.Count; k++)
			{
				List<float> list = this.histogramColumnHeights;
				int num10 = k;
				list[num10] /= num2;
			}
			this.histogramAxisSprite.SetPosition(0f, this.minHistogramY);
			this.body.AddChild(this.histogramAxisSprite);
			int num11 = this.CalculateHistogramNotchIncrement(this.histogramMaxScore);
			float num12 = ((float)(num11 * (LeaderboardPanel.HISTOGRAM_NOTCH_COUNT - 1)) / this.histogramMaxScore * (LeaderboardPanel.LeaderboardWidth + LeaderboardPanel.MARGIN * 2f) - 4f) / (float)(LeaderboardPanel.HISTOGRAM_NOTCH_COUNT - 1);
			for (int l = 0; l < LeaderboardPanel.HISTOGRAM_NOTCH_COUNT; l++)
			{
				float num13 = 2f + (float)l * num12;
				this.histogramNotchSprites[l].SetPosition(num13, this.minHistogramY - 4f);
				this.body.AddChild(this.histogramNotchSprites[l]);
				string text = LocaleDatabase.Instance.CurrentLocale.FormatNumber(l * num11);
				this.histogramNotchLabels[l].anchorY = 1f;
				this.histogramNotchLabels[l].SetText(text, TextDirection.LEFT_TO_RIGHT);
				this.histogramNotchLabels[l].SetPosition(num13, this.minHistogramY - 4f - 16f);
				this.histogramNotchLabels[l].color = Constants.DARK_GREY;
				this.body.AddChild(this.histogramNotchLabels[l]);
			}
			this.DrawPlayerScore(this.leaderboard);
		}

		// Token: 0x06002796 RID: 10134 RVA: 0x000F395C File Offset: 0x000F1B5C
		private void DrawPlayerScore(Leaderboard leaderboard)
		{
			global::Metro.Debug.Log("LeaderboardPanel.DrawPlayerScore");
			if (this.histogramMaxScore <= 0f)
			{
				global::Metro.Debug.Log("Can't configure the player's histogram score if there is no histogram yet.");
				return;
			}
			foreach (FInstancedGeoSprite finstancedGeoSprite in this.histogramYouDotSprites)
			{
				this.body.RemoveChild(finstancedGeoSprite);
			}
			this.histogramYouDotSprites.Clear();
			LeaderboardEntry localEntry = leaderboard.GetLocalEntry();
			if (localEntry != null)
			{
				this.localPlayerScore = localEntry.Score;
			}
			else if (!leaderboard.IsDownloading)
			{
				int num = -1;
				if (leaderboard.CityId != null)
				{
					if (!Platform.Instance.HasPersistentLeaderboard)
					{
						num = Profile.Instance.GetCityProfile(leaderboard.CityId).GetStatistics(leaderboard.Mode).MaxTrips;
					}
				}
				else if (leaderboard.DailyChallengeId != null)
				{
					DailyChallengeResult dailyChallengeResult = Profile.Instance.GetDailyChallengeResult(leaderboard.DailyChallengeId);
					num = ((dailyChallengeResult != null) ? dailyChallengeResult.Score : (-1));
				}
				this.localPlayerScore = ((num > 0) ? num : (-1));
			}
			if (this.localPlayerScore >= 0)
			{
				this.histogramPlayerX = Mathf.Clamp01((float)this.localPlayerScore / this.histogramMaxScore);
				float num2 = this.histogramPlayerX * (LeaderboardPanel.LeaderboardWidth + LeaderboardPanel.MARGIN * 2f);
				this.histogramYouLabel.SetPosition(num2, 0f);
				this.histogramYouLabel.alpha = 0;
				this.body.AddChild(this.histogramYouLabel);
				this.histogramScoreLabel.SetText(LocaleDatabase.Instance.CurrentLocale.FormatNumber(this.localPlayerScore), TextDirection.LEFT_TO_RIGHT);
				this.histogramScoreLabel.SetPosition(num2, -(this.histogramYouLabel.textRect.height + LeaderboardPanel.ENTRY_MARGIN));
				this.histogramScoreLabel.alpha = 0;
				this.body.AddChild(this.histogramScoreLabel);
				long num3 = -1L;
				if (leaderboard.Histogram.ServiceId == leaderboard.ServiceId)
				{
					LeaderboardEntry localEntry2 = leaderboard.GetLocalEntry();
					if (localEntry2 != null && localEntry2.IsRanked && localEntry2.Score == this.localPlayerScore)
					{
						num3 = localEntry2.Rank;
					}
				}
				float num4 = -(this.histogramYouLabel.textRect.height + this.histogramScoreLabel.textRect.height + LeaderboardPanel.ENTRY_MARGIN * 2f);
				if (num3 > 0L && num3 < (long)this.leaderboard.Count)
				{
					this.histogramScorePercentileLabel.SetText(new LocalizedString(LocaleDatabase.Instance.CurrentLocale, this.GetPercentileString(num3, this.leaderboard.Count)));
					this.histogramScorePercentileLabel.SetPosition(num2, -(this.histogramYouLabel.textRect.height + this.histogramScoreLabel.textRect.height + LeaderboardPanel.ENTRY_MARGIN));
					this.histogramScorePercentileLabel.alpha = 0;
					this.body.AddChild(this.histogramScorePercentileLabel);
					num4 = -(this.histogramYouLabel.textRect.height + this.histogramScoreLabel.textRect.height + this.histogramScorePercentileLabel.textRect.height + LeaderboardPanel.ENTRY_MARGIN * 2f);
				}
				int i = 0;
				while (num4 > this.minHistogramY)
				{
					while (i >= this.histogramYouDotSprites.Count)
					{
						FInstancedGeoSprite finstancedGeoSprite2 = new FInstancedGeoSprite(GeoFactory.Instance.UnitCircleTiny, Main.Instance.Scene.MenuGeoPartitionId, 0, FInstancedGeoShader.Standard);
						finstancedGeoSprite2.scale = 0f;
						finstancedGeoSprite2.color = LeaderboardPanel.HISTOGRAM_AXIS_COLOR;
						this.histogramYouDotSprites.Add(finstancedGeoSprite2);
					}
					FInstancedGeoSprite finstancedGeoSprite3 = this.histogramYouDotSprites[i];
					finstancedGeoSprite3.SetPosition(num2, num4);
					this.body.AddChild(finstancedGeoSprite3);
					num4 -= 19f;
					i++;
				}
				this.localScoreVisibilityTime = 0f;
				this.isHistogramAnimating = true;
				return;
			}
			this.histogramPlayerX = -1f;
		}

		// Token: 0x06002797 RID: 10135 RVA: 0x000F3D74 File Offset: 0x000F1F74
		private int CalculateHistogramNotchIncrement(float maxScore)
		{
			int num = 0;
			foreach (int num2 in LeaderboardPanel.MAX_HISTOGRAM_NOTCH_MULTIPLES)
			{
				int num3 = Mathf.FloorToInt(maxScore / (float)num2) * num2;
				num = num3 / (LeaderboardPanel.HISTOGRAM_NOTCH_COUNT - 1);
				if ((float)num > maxScore - (float)num3)
				{
					break;
				}
			}
			return num;
		}

		// Token: 0x06002798 RID: 10136 RVA: 0x000F3DC0 File Offset: 0x000F1FC0
		private void DrawLeaderboard()
		{
			this.currentlyShownFilter = this.selectedFilter;
			this.histogramVisibilityTime = -1f;
			this.rowCount = 0;
			base.BeginRow();
			FLabel flabel = base.AddText(StringId.RANK, LeaderboardPanel.HeadingFont, Constants.BLACK, TextHeight.LINE, 0f, 0f, true, TextJustification.DontBreak, 1);
			flabel.x = LeaderboardPanel.MARGIN;
			float num = Mathf.Max(LeaderboardPanel.MinRankWidth, flabel.textRect.width + LeaderboardPanel.MARGIN);
			this.playerX = num + LeaderboardPanel.MARGIN;
			FLabel flabel2 = base.AddText(StringId.PLAYER, LeaderboardPanel.HeadingFont, Constants.BLACK, TextHeight.LINE, 0f, 0f, true, TextJustification.DontBreak, 1);
			flabel2.x = this.playerX;
			FLabel flabel3 = base.AddText(StringId.PASSENGERS, LeaderboardPanel.HeadingFont, Constants.BLACK, TextHeight.LINE, 0f, 0f, true, TextJustification.DontBreak, 1);
			flabel3.x = base.Dimensions.width - flabel3.textRect.width - LeaderboardPanel.MARGIN;
			base.EndRow(null);
			this.reverseText = LocaleDatabase.Instance.CurrentLocale.TextDirection == TextDirection.RIGHT_TO_LEFT;
			if (this.reverseText)
			{
				flabel.alignment = FLabelAlignment.Right;
				flabel.x = LeaderboardPanel.LeaderboardWidth + LeaderboardPanel.MARGIN;
				flabel2.alignment = FLabelAlignment.Right;
				this.playerX = LeaderboardPanel.LeaderboardWidth - num - LeaderboardPanel.MARGIN;
				flabel2.x = this.playerX;
				flabel3.alignment = FLabelAlignment.Right;
				flabel3.x = 0f + flabel3.textRect.width + LeaderboardPanel.MARGIN;
			}
			base.AddLine(0f, LeaderboardPanel.HeaderLineTopMargin, LeaderboardPanel.HeaderLineBottomMargin);
			if (this.Leaderboard != null)
			{
				if (Platform.Instance.LeaderboardState == PlatformLeaderboardState.NotSupported)
				{
					global::Metro.Debug.Log("LeaderboardPanel.DrawLeaderboard: not supported on this platform, drawing cached player entry.");
					this.RemoveLoadingIndicator();
					this.AddCachedLocalPlayerEntry();
					return;
				}
				if (Platform.Instance.LeaderboardState == PlatformLeaderboardState.NotLoggedIn || Platform.Instance.LeaderboardState == PlatformLeaderboardState.CannotLogIn)
				{
					global::Metro.Debug.Log("LeaderboardPanel.DrawLeaderboard: player is not logged in.");
					this.RemoveLoadingIndicator();
					this.AddCachedLocalPlayerEntry();
					base.SetBottomMargin(0f);
					base.Cursor = Mathf.Max(base.Cursor, 150f);
					Platform.Instance.AddLoginInterfaceToLeaderboard(this);
					return;
				}
				if (this.leaderboard.State == LeaderboardState.Error || Platform.Instance.LeaderboardState == PlatformLeaderboardState.NotAvailable)
				{
					global::Metro.Debug.Log("LeaderboardPanel.DrawLeaderboard: leaderboard error, drawing cached player entry.");
					this.RemoveLoadingIndicator();
					this.AddCachedLocalPlayerEntry();
					if (!Platform.Instance.SuppressOfflineErrors)
					{
						base.AddWhitespace(50f);
						this.AddErrorMessage(StringId.LEADERBOARD_CONNECTION_ERROR);
						return;
					}
				}
				else
				{
					if (this.leaderboard.State == LeaderboardState.Loading || this.leaderboard.State == LeaderboardState.Waiting)
					{
						global::Metro.Debug.Log("LeaderboardPanel.DrawLeaderboard: waiting for leaderboard load.");
						this.AddCachedLocalPlayerEntry();
						this.UpdateLoadingIndicator();
						return;
					}
					global::Metro.Debug.Log("LeaderboardPanel.DrawLeaderboard: all data present.");
					this.RemoveLoadingIndicator();
					bool flag = false;
					long num2 = -1L;
					List<LeaderboardEntry> filteredEntries = this.leaderboard.GetFilteredEntries(this.selectedFilter);
					int num3 = 0;
					while (num3 < filteredEntries.Count && num3 < LeaderboardPanel.MaxNumRows)
					{
						LeaderboardEntry leaderboardEntry = filteredEntries[num3];
						if (leaderboardEntry.Type == LeaderboardEntryType.LOCAL)
						{
							flag = true;
							this.localPlayerScore = leaderboardEntry.Score;
						}
						if (num3 < LeaderboardPanel.MaxNumRows - 1 || flag)
						{
							this.AddEntry(leaderboardEntry);
							num2 = leaderboardEntry.Rank;
						}
						num3++;
					}
					if (!flag)
					{
						LeaderboardEntry localEntry = this.Leaderboard.GetLocalEntry();
						if (localEntry != null)
						{
							this.localPlayerScore = localEntry.Score;
							this.localPlayerRank = localEntry.Rank;
						}
						if (num2 >= 0L && (this.localPlayerRank < 0L || this.localPlayerRank > num2 + 1L))
						{
							base.AddLine(0f, 0f, 0f);
						}
						this.AddLocalPlayerEntry();
					}
					if (this.leaderboard.IsDailyChallenge && !Platform.Instance.HasDailyLeaderboard && LocaleDatabase.Instance.CurrentLocale.HasString(StringId.DAILY_UPGRADE_REQUEST))
					{
						base.AddWhitespace(50f);
						this.AddErrorMessage(StringId.DAILY_UPGRADE_REQUEST);
					}
				}
			}
		}

		// Token: 0x06002799 RID: 10137 RVA: 0x000F41DE File Offset: 0x000F23DE
		private void AddCachedLocalPlayerEntry()
		{
			if (this.localPlayerScore >= 0)
			{
				this.AddLocalPlayerEntry();
			}
		}

		// Token: 0x0600279A RID: 10138 RVA: 0x000F41F0 File Offset: 0x000F23F0
		private void AddLocalPlayerEntry()
		{
			LeaderboardEntry leaderboardEntry = new LeaderboardEntry("", LeaderboardEntryType.LOCAL, this.localPlayerScore, this.localPlayerRank);
			this.AddEntry(leaderboardEntry);
		}

		// Token: 0x0600279B RID: 10139 RVA: 0x000F4220 File Offset: 0x000F2420
		private bool AddEntry(LeaderboardEntry entry)
		{
			if (this.rowCount >= LeaderboardPanel.MaxNumRows)
			{
				global::Metro.Debug.Assert(false, "LeaderboardPanel: Attempt to add row {0} failed because this panel already has {1} rows.", new object[] { entry, this.rowCount });
				return false;
			}
			this.rowCount++;
			long rank = entry.Rank;
			global::Font font = LeaderboardPanel.EntryFont;
			LocalizedString @string = new LocalizedString(LocaleDatabase.Instance.CurrentLocale, entry.Name);
			if (entry.Type == LeaderboardEntryType.LOCAL)
			{
				@string = LocaleDatabase.Instance.CurrentLocale.GetString(StringId.YOU);
				font = LeaderboardPanel.LocalEntryFont;
				if (rank > 11L && this.leaderboard.Count > 10)
				{
					@string.localString = @string.localString + " " + this.GetPercentileString(rank, this.leaderboard.Count);
				}
			}
			base.BeginRow();
			string text = ((rank > 0L) ? rank.ToString() : "-");
			FLabel flabel = base.AddText(new LocalizedString(LocaleDatabase.Instance.CurrentLocale, text), LeaderboardPanel.NumberFont, Constants.DARK_GREY, TextHeight.LINE, LeaderboardPanel.ENTRY_MARGIN, LeaderboardPanel.ENTRY_MARGIN, true, TextJustification.DontBreak);
			if (this.reverseText)
			{
				flabel.x = LeaderboardPanel.LeaderboardWidth + LeaderboardPanel.MARGIN;
				flabel.alignment = FLabelAlignment.Right;
			}
			else
			{
				flabel.x = LeaderboardPanel.MARGIN;
			}
			FLabel flabel2 = base.AddText(@string, font, Constants.DARK_GREY, TextHeight.LINE, LeaderboardPanel.ENTRY_MARGIN, LeaderboardPanel.ENTRY_MARGIN, true, TextJustification.DontBreak);
			flabel2.x = this.playerX;
			flabel2.y -= LeaderboardPanel.NAME_Y_OFFSET;
			if (this.reverseText)
			{
				flabel2.alignment = FLabelAlignment.Right;
			}
			string text2 = ((entry.Score >= 0) ? string.Format("{0} ", entry.Score) : "- ");
			FLabel flabel3 = base.AddText(new LocalizedString(LocaleDatabase.Instance.CurrentLocale, text2), LeaderboardPanel.NumberFont, Constants.DARK_GREY, TextHeight.LINE, LeaderboardPanel.ENTRY_MARGIN, LeaderboardPanel.ENTRY_MARGIN, true, TextJustification.DontBreak);
			if (this.reverseText)
			{
				flabel3.alignment = FLabelAlignment.Left;
			}
			else
			{
				flabel3.x = base.Dimensions.width - flabel3.textRect.width - LeaderboardPanel.MARGIN;
			}
			Color32? color = null;
			if (entry.Type == LeaderboardEntryType.FRIEND)
			{
				color = new Color32?(LeaderboardPanel.FRIEND_COLOR);
			}
			else if (entry.Type == LeaderboardEntryType.LOCAL)
			{
				color = new Color32?(LeaderboardPanel.LOCAL_COLOR);
			}
			base.EndRow(color);
			return true;
		}

		// Token: 0x0600279C RID: 10140 RVA: 0x000F449C File Offset: 0x000F269C
		private string GetPercentileString(long entryRank, int rankCount)
		{
			float num = (float)entryRank / (float)rankCount * 100f;
			int num2 = Mathf.Clamp(Mathf.CeilToInt(num), 1, 100);
			int num3 = num2;
			StringId stringId = StringId.TOP_PERCENTILE;
			if (num > 5f)
			{
				num3 = Mathf.CeilToInt((float)num2 / 5f) * 5;
				if (num > 50f)
				{
					stringId = StringId.BOTTOM_PERCENTILE;
					num3 = 100 - num3 + 5;
				}
			}
			return string.Format((LocaleDatabase.Instance.CurrentLocale.TextDirection == TextDirection.LEFT_TO_RIGHT) ? "({0})" : "){0}(", LocaleDatabase.Instance.CurrentLocale.GetString(new StringKey(stringId, new Dictionary<StringParameterId, string> { 
			{
				StringParameterId.PERCENTILE,
				num3.ToString()
			} })).localString);
		}

		// Token: 0x0600279D RID: 10141 RVA: 0x000F4554 File Offset: 0x000F2754
		private void UpdateLoadingIndicator()
		{
			if (this.loadingIndicator == null || Time.frameCount % 60 == 0)
			{
				global::Metro.Debug.Log("LeaderboardPanel.UpdateLoadingIndicator, {0}s elapsed", new object[] { this.timeSinceLoad });
			}
			if (this.loadingIndicator != null)
			{
				base.RemoveChild(this.loadingIndicator);
			}
			else
			{
				this.timeSinceLoad = 0f;
			}
			this.loadingIndicator = GeoFactory.Instance.GetLoadingIndicator(LeaderboardPanel.LoadingIndicatorSize, this.timeSinceLoad % 5f / 5f, Main.Instance.Scene.MenuGeoPartitionId, 1);
			this.loadingIndicator.color = base.Theme.UiGreyColor;
			this.loadingIndicator.SetPosition(0f, -280f);
			this.AddChild(this.loadingIndicator);
		}

		// Token: 0x0600279E RID: 10142 RVA: 0x000F462A File Offset: 0x000F282A
		private void RemoveLoadingIndicator()
		{
			if (this.loadingIndicator != null)
			{
				base.RemoveChild(this.loadingIndicator);
				this.loadingIndicator = null;
			}
		}

		// Token: 0x0600279F RID: 10143 RVA: 0x000F4648 File Offset: 0x000F2848
		private void OnLeaderboardChange(Leaderboard leaderboard)
		{
			global::Metro.Debug.Log(string.Format("LeaderboardPanel.OnLeaderboardChange to state {0} with local score? {1}, with selected filter: {2}, current filter: {3}, listening to refresh: {4}.", new object[]
			{
				(leaderboard != null) ? new LeaderboardState?(leaderboard.State) : null,
				(leaderboard != null) ? new bool?(leaderboard.HasLocalScore()) : null,
				this.selectedFilter,
				this.currentlyShownFilter,
				this._histogramIsReadyToRefresh
			}));
			if (this.currentlyShownFilter == LeaderboardFilter.Histogram)
			{
				if (this._histogramIsReadyToRefresh && leaderboard != null && leaderboard.State == LeaderboardState.Ready && leaderboard.HasLocalScore() && this.histogramVisibilityTime >= 0f)
				{
					this.DrawPlayerScore(leaderboard);
					return;
				}
			}
			else
			{
				this.DrawPanel();
			}
		}

		// Token: 0x060027A0 RID: 10144 RVA: 0x000F4718 File Offset: 0x000F2918
		private void OnHistogramStateChanged()
		{
			string text = "LeaderboardPanel.OnHistogramStateChanged to {0}, with selected filter: {1}, current filter: {2}, listening to refresh: {3}.";
			object[] array = new object[4];
			int num = 0;
			Leaderboard leaderboard = this.leaderboard;
			HistogramState? histogramState;
			if (leaderboard == null)
			{
				histogramState = null;
			}
			else
			{
				Histogram histogram = leaderboard.Histogram;
				histogramState = ((histogram != null) ? new HistogramState?(histogram.State) : null);
			}
			array[num] = histogramState;
			array[1] = this.selectedFilter;
			array[2] = this.currentlyShownFilter;
			array[3] = this._histogramIsReadyToRefresh;
			global::Metro.Debug.Log(string.Format(text, array));
			if (this.currentlyShownFilter == LeaderboardFilter.Histogram && this._histogramIsReadyToRefresh)
			{
				this.DrawPanel();
			}
		}

		// Token: 0x060027A1 RID: 10145 RVA: 0x000F47B8 File Offset: 0x000F29B8
		private void AddErrorMessage(StringId message)
		{
			this.errorPanel.Clear();
			Label label = this.errorPanel.AddText(message, LeaderboardPanel.MessageFont, Constants.BLACK, TextHeight.LINE, 0f, 0f, true, TextJustification.Center, 1);
			label.anchorX = 0.5f;
			label.x = this.errorPanel.Dimensions.width * 0.5f;
			this.errorPanel.x = (base.Dimensions.width - this.errorPanel.Dimensions.width) * 0.5f;
			this.errorPanel.y = -this.cursor;
			this.body.AddChild(this.errorPanel);
		}

		// Token: 0x060027A2 RID: 10146 RVA: 0x000F487D File Offset: 0x000F2A7D
		private void RemoveErrorMessage()
		{
			this.errorPanel.Clear();
		}

		// Token: 0x04001B11 RID: 6929
		private Leaderboard leaderboard;

		// Token: 0x04001B12 RID: 6930
		private FGeoSprite loadingIndicator;

		// Token: 0x04001B13 RID: 6931
		private Panel errorPanel;

		// Token: 0x04001B14 RID: 6932
		private float timeSinceLoad;

		// Token: 0x04001B15 RID: 6933
		private float headerRowHeight;

		// Token: 0x04001B16 RID: 6934
		private float entryRowHeight;

		// Token: 0x04001B17 RID: 6935
		private int rowCount;

		// Token: 0x04001B18 RID: 6936
		private float minHistogramY;

		// Token: 0x04001B19 RID: 6937
		private float maxHistogramY;

		// Token: 0x04001B1A RID: 6938
		private readonly List<float> histogramColumnHeights = new List<float>();

		// Token: 0x04001B1B RID: 6939
		private float histogramPlayerX;

		// Token: 0x04001B1C RID: 6940
		private float histogramVisibilityTime = -1f;

		// Token: 0x04001B1D RID: 6941
		private float localScoreVisibilityTime = -1f;

		// Token: 0x04001B1E RID: 6942
		private bool isHistogramAnimating;

		// Token: 0x04001B1F RID: 6943
		private readonly List<FGeoSprite> histogramColumnSprites = new List<FGeoSprite>();

		// Token: 0x04001B20 RID: 6944
		private readonly List<FInstancedGeoSprite> histogramNotchSprites = new List<FInstancedGeoSprite>();

		// Token: 0x04001B21 RID: 6945
		private readonly List<FLabel> histogramNotchLabels = new List<FLabel>();

		// Token: 0x04001B22 RID: 6946
		private readonly FInstancedGeoSprite histogramAxisSprite;

		// Token: 0x04001B23 RID: 6947
		private Label histogramYouLabel;

		// Token: 0x04001B24 RID: 6948
		private Label histogramScoreLabel;

		// Token: 0x04001B25 RID: 6949
		private Label histogramScorePercentileLabel;

		// Token: 0x04001B26 RID: 6950
		private readonly List<FInstancedGeoSprite> histogramYouDotSprites = new List<FInstancedGeoSprite>();

		// Token: 0x04001B27 RID: 6951
		private Panel filterPanel;

		// Token: 0x04001B28 RID: 6952
		private LeaderboardFilter supportedFilters;

		// Token: 0x04001B29 RID: 6953
		private LeaderboardFilter selectedFilter;

		// Token: 0x04001B2A RID: 6954
		private LeaderboardFilter currentlyShownFilter;

		// Token: 0x04001B2B RID: 6955
		private IconCircleRadioButton histogramButton;

		// Token: 0x04001B2C RID: 6956
		private IconCircleRadioButton nativeButton;

		// Token: 0x04001B2D RID: 6957
		private IconCircleRadioButton surroundingScoresButton;

		// Token: 0x04001B2E RID: 6958
		private IconCircleRadioButton friendsButton;

		// Token: 0x04001B2F RID: 6959
		private IconCircleRadioButton globalButton;

		// Token: 0x04001B30 RID: 6960
		private List<IconCircleRadioButton> filterButtons = new List<IconCircleRadioButton>();

		// Token: 0x04001B31 RID: 6961
		private static FGeo HistogramAxisGeo;

		// Token: 0x04001B32 RID: 6962
		private static FGeo HistogramNotchGeo;

		// Token: 0x04001B33 RID: 6963
		private const float HistogramNotchWidth = 4f;

		// Token: 0x04001B34 RID: 6964
		private const float HistogramNotchHeight = 16f;

		// Token: 0x04001B35 RID: 6965
		private const float HistogramDotSize = 4.5f;

		// Token: 0x04001B36 RID: 6966
		private const float HistogramDotSpacing = 19f;

		// Token: 0x04001B37 RID: 6967
		private bool _histogramIsReadyToRefresh;

		// Token: 0x04001B38 RID: 6968
		private static global::Font HeadingFont = FontDatabase.Helvetica24Bold;

		// Token: 0x04001B39 RID: 6969
		private static global::Font EntryFont = FontDatabase.Helvetica24D;

		// Token: 0x04001B3A RID: 6970
		private static global::Font LocalEntryFont = FontDatabase.Helvetica24;

		// Token: 0x04001B3B RID: 6971
		private static global::Font NotchFont = FontDatabase.HelveticaNeue18;

		// Token: 0x04001B3C RID: 6972
		private static global::Font PercentileFont = FontDatabase.Helvetica18;

		// Token: 0x04001B3D RID: 6973
		public static DeviceVariable<global::Font> MessageFont = new DeviceVariable<global::Font>(new global::Font[]
		{
			FontDatabase.Helvetica24,
			FontDatabase.Helvetica28
		});

		// Token: 0x04001B3E RID: 6974
		private static global::Font NumberFont = FontDatabase.HelveticaNeue24;

		// Token: 0x04001B3F RID: 6975
		private static float ENTRY_MARGIN = 5f;

		// Token: 0x04001B40 RID: 6976
		private static float MARGIN = 15f;

		// Token: 0x04001B41 RID: 6977
		private static float MODE_BUTTON_MARGIN = 10f;

		// Token: 0x04001B42 RID: 6978
		private static float NAME_Y_OFFSET = (LeaderboardPanel.NumberFont.GetFFont(LocaleDatabase.Instance.CurrentLocale).lineHeight - LeaderboardPanel.EntryFont.GetFFont(LocaleDatabase.Instance.CurrentLocale).lineHeight) / 2f + 2f;

		// Token: 0x04001B43 RID: 6979
		private static float MinRankWidth = 95f;

		// Token: 0x04001B44 RID: 6980
		public static float LeaderboardWidth = 620f;

		// Token: 0x04001B45 RID: 6981
		private static float HeaderLineTopMargin = 1f;

		// Token: 0x04001B46 RID: 6982
		private static float HeaderLineBottomMargin = 1f;

		// Token: 0x04001B47 RID: 6983
		private const int HISTOGRAM_COLUMN_COUNT = 26;

		// Token: 0x04001B48 RID: 6984
		private const float HISTOGRAM_MIN_COLUMN_TWEEN_DURATION = 0.35f;

		// Token: 0x04001B49 RID: 6985
		private const float HISTOGRAM_MAX_COLUMN_TWEEN_DURATION = 0.55f;

		// Token: 0x04001B4A RID: 6986
		private const float HISTOGRAM_COLUMN_TWEEN_DELAY = 0.0289f;

		// Token: 0x04001B4B RID: 6987
		private const float HISTOGRAM_PLAYER_SCORE_COLOR_TWEEN_DURATION = 0.45f;

		// Token: 0x04001B4C RID: 6988
		private const float HISTOGRAM_PLAYER_SCORE_ALPHA_TWEEN_DURATION = 0.2f;

		// Token: 0x04001B4D RID: 6989
		private const float HISTOGRAM_PLAYER_SCORE_DOT_TWEEN_DURATION = 0.1f;

		// Token: 0x04001B4E RID: 6990
		private const float HISTOGRAM_PLAYER_SCORE_DOT_TWEEN_DELAY = 0.04f;

		// Token: 0x04001B4F RID: 6991
		private static readonly int[] MAX_HISTOGRAM_NOTCH_MULTIPLES = new int[] { 500, 250, 150, 50 };

		// Token: 0x04001B50 RID: 6992
		private static int HISTOGRAM_NOTCH_COUNT = 6;

		// Token: 0x04001B51 RID: 6993
		private static CircadianColor HISTOGRAM_AXIS_COLOR = Constants.DARK_GREY;

		// Token: 0x04001B52 RID: 6994
		private static CircadianColor HISTOGRAM_COLUMN_COLOR = Constants.DARK_GREY;

		// Token: 0x04001B53 RID: 6995
		private static CircadianColor LOCAL_COLOR = new CircadianColor(new Color32(250, 207, 203, byte.MaxValue), new Color32(52, 91, 138, byte.MaxValue));

		// Token: 0x04001B54 RID: 6996
		private static CircadianColor FRIEND_COLOR = new CircadianColor(new Color32(249, 222, 220, byte.MaxValue), new Color32(48, 64, 84, byte.MaxValue));

		// Token: 0x04001B55 RID: 6997
		private static DeviceVariable<float> LoadingIndicatorSize = new DeviceVariable<float>(new float[] { 30f, 70f });

		// Token: 0x04001B56 RID: 6998
		private static int MaxNumRows = 11;

		// Token: 0x04001B57 RID: 6999
		private float histogramMaxScore;

		// Token: 0x04001B58 RID: 7000
		private float playerX;

		// Token: 0x04001B59 RID: 7001
		private bool reverseText;

		// Token: 0x04001B5A RID: 7002
		private int localPlayerScore = -1;

		// Token: 0x04001B5B RID: 7003
		private long localPlayerRank = -1L;
	}
}
