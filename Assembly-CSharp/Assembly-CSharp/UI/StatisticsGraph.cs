using System;
using System.Collections.Generic;
using Metro;
using UnityEngine;

namespace UI
{
	// Token: 0x02000394 RID: 916
	public class StatisticsGraph : Button
	{
		// Token: 0x06002592 RID: 9618 RVA: 0x000E670C File Offset: 0x000E490C
		public StatisticsGraph(Game game, Statistic statistic, ButtonContext context, Rect dimensions)
			: base(context)
		{
			base.AudioProfile = UIAudioProfile.StatisticsGraph;
			base.IsRadio = true;
			this.game = game;
			this.statistic = statistic;
			this.dimensions = dimensions;
			this.selectedPoint = -1;
			this.maxDataPoints = Mathf.Max(5, Mathf.CeilToInt(dimensions.width / 512f * 19f));
			if (this.maxDataPoints % 2 != 1)
			{
				this.maxDataPoints++;
			}
			base.EnableSingleTouch();
		}

		// Token: 0x06002593 RID: 9619 RVA: 0x000E67BA File Offset: 0x000E49BA
		public override void Release()
		{
			base.Release();
			base.DisableSingleTouch();
		}

		// Token: 0x06002594 RID: 9620 RVA: 0x000E67C8 File Offset: 0x000E49C8
		protected override bool IsEventSuppressed(UIEventType type)
		{
			return type == UIEventType.MouseOver || type == UIEventType.MouseOut;
		}

		// Token: 0x06002595 RID: 9621 RVA: 0x000E67D5 File Offset: 0x000E49D5
		protected override bool ContainsPoint(Vector2 point)
		{
			if (base.IsSelected)
			{
				return this.SquaredDistanceFromPoint(point) < 1500f;
			}
			return this.SquaredDistanceFromPoint(point) < 600f;
		}

		// Token: 0x06002596 RID: 9622 RVA: 0x000E67FC File Offset: 0x000E49FC
		public void Show()
		{
			if (this.points.Count == 0)
			{
				this.BuildGraph();
				this.pointDescription = new Label(this.game.City.Theme, new LocalizedString(LocaleDatabase.Instance.CurrentLocale, ""), FontDatabase.Helvetica18, Constants.BLACK, TextJustification.DontBreak, -1f, Main.Instance.Scene.MenuDetailPartitionId, 1, null);
				this.pointDescription.alignToPixel = true;
				this.pointDescription.isVisible = false;
				this.AddChild(this.pointDescription);
			}
		}

		// Token: 0x06002597 RID: 9623 RVA: 0x000E6890 File Offset: 0x000E4A90
		public void UpdateInput()
		{
			Vector2 localMousePosition = base.GetLocalMousePosition();
			int num = -1;
			float num2 = float.MaxValue;
			for (int i = 0; i < this.points.Count; i++)
			{
				float sqrMagnitude = (localMousePosition - this.points[i]).sqrMagnitude;
				if (sqrMagnitude < 1500f && (num == -1 || sqrMagnitude < num2))
				{
					num = i;
					num2 = sqrMagnitude;
				}
			}
			if (num == -1)
			{
				this.UnselectPoint();
				return;
			}
			this.SelectPoint(num);
		}

		// Token: 0x06002598 RID: 9624 RVA: 0x000E6908 File Offset: 0x000E4B08
		public override void HandleThemeChanged(Theme theme)
		{
			base.HandleThemeChanged(theme);
			if (this.pointDescription != null)
			{
				this.pointDescription.color = Constants.BLACK.GetColor(theme);
			}
		}

		// Token: 0x06002599 RID: 9625 RVA: 0x000E6930 File Offset: 0x000E4B30
		private void SelectPoint(int newSelectedPoint)
		{
			if (newSelectedPoint == this.selectedPoint)
			{
				return;
			}
			if (this.selectedPoint != -1)
			{
				Go.killAllTweensWithTarget(this.pointSprites[this.selectedPoint]);
				Go.to(this.pointSprites[this.selectedPoint], 0.2f, new GoTweenConfig().floatProp("scale", 7f, false).setEaseType(GoEaseType.SineInOut));
				Go.to(this.pointSprites[this.selectedPoint], 0.2f, new GoTweenConfig().intProp("alpha", 255, false).setEaseType(GoEaseType.SineInOut));
			}
			this.selectedPoint = newSelectedPoint;
			Go.killAllTweensWithTarget(this.pointSprites[this.selectedPoint]);
			Go.to(this.pointSprites[this.selectedPoint], 0.2f, new GoTweenConfig().floatProp("scale", 12f, false).setEaseType(GoEaseType.SineInOut));
			Go.to(this.pointSprites[this.selectedPoint], 0.2f, new GoTweenConfig().intProp("alpha", 255, false).setEaseType(GoEaseType.SineInOut));
			int num = Math.Min(this.selectedPoint * this.SamplingRate, this.NumDays);
			LocalizedString @string = LocaleDatabase.Instance.CurrentLocale.GetString(new StringKey(StringId.DAY_TITLE, new Dictionary<StringParameterId, string> { 
			{
				StringParameterId.DAY,
				(num + 1).ToString()
			} }));
			string valueAsString = this.GetValueAsString(num);
			StatisticDefinition statisticDefinition = this.game.Statistics.GetStatisticDefinition(this.statistic);
			LocalizedString string2 = LocaleDatabase.Instance.CurrentLocale.GetString(new StringKey(statisticDefinition.Descriptor, this.GetValue(num, true, Statistic.NONE), new Dictionary<StringParameterId, string> { 
			{
				StringParameterId.NUM,
				valueAsString
			} }));
			@string.localString = @string.localString + "\n" + string2.localString;
			this.pointDescription.SetText(@string);
			float num2 = 0f;
			if (this.selectedPoint > 0)
			{
				num2 = (this.points[this.selectedPoint] - this.points[this.selectedPoint - 1]).GetAngle();
			}
			float num3 = 0f;
			if (this.selectedPoint < this.points.Count - 1)
			{
				num3 = (this.points[this.selectedPoint] - this.points[this.selectedPoint + 1]).GetAngle();
			}
			FLabelAlignment flabelAlignment;
			Vector2 vector;
			if (this.selectedPoint != 0 && num2 < 10f)
			{
				flabelAlignment = FLabelAlignment.Right;
				vector = new Vector2(-20f, 30f);
			}
			else if (num3 < 0f || num3 > 170f)
			{
				flabelAlignment = FLabelAlignment.Left;
				vector = new Vector2(20f, 30f);
			}
			else if (this.selectedPoint != 0 && num2 > -10f)
			{
				flabelAlignment = FLabelAlignment.Right;
				vector = new Vector2(-20f, -30f);
			}
			else
			{
				flabelAlignment = FLabelAlignment.Left;
				vector = new Vector2(20f, -30f);
			}
			this.pointDescription.alignment = flabelAlignment;
			this.pointDescription.SetPosition(this.points[this.selectedPoint] + vector);
			this.pointDescription.isVisible = true;
		}

		// Token: 0x0600259A RID: 9626 RVA: 0x000E6C78 File Offset: 0x000E4E78
		private void UnselectPoint()
		{
			if (this.selectedPoint == -1)
			{
				return;
			}
			Go.killAllTweensWithTarget(this.pointSprites[this.selectedPoint]);
			Go.to(this.pointSprites[this.selectedPoint], 0.2f, new GoTweenConfig().floatProp("scale", 7f, false).setEaseType(GoEaseType.SineInOut));
			Go.to(this.pointSprites[this.selectedPoint], 0.2f, new GoTweenConfig().intProp("alpha", 255, false).setEaseType(GoEaseType.SineInOut));
			this.pointDescription.isVisible = false;
			this.selectedPoint = -1;
		}

		// Token: 0x0600259B RID: 9627 RVA: 0x000E6D28 File Offset: 0x000E4F28
		private void BuildGraph()
		{
			float num = float.MaxValue;
			float num2 = float.MinValue;
			List<Statistic> statisticsSharingAxis = this.game.Statistics.GetStatisticsSharingAxis(this.statistic);
			for (int i = 0; i < this.NumGraphPoints; i++)
			{
				int num3 = Math.Min(i * this.SamplingRate, this.NumDays - 1);
				for (int j = 0; j < statisticsSharingAxis.Count; j++)
				{
					float value = this.GetValue(num3, true, statisticsSharingAxis[j]);
					num = Mathf.Min(value, num);
					num2 = Mathf.Max(value, num2);
				}
			}
			global::Metro.Debug.Log("StatisticsGraph: Building graph within rect ({0}, {1} -> {2}, {3}), {4} points over {5} days.", new object[]
			{
				this.dimensions.xMin,
				this.dimensions.xMax,
				this.dimensions.yMin,
				this.dimensions.yMax,
				this.NumGraphPoints,
				this.NumDays
			});
			for (int k = 0; k < this.NumGraphPoints; k++)
			{
				int num4 = Math.Min(k * this.SamplingRate, this.NumDays - 1);
				float num5 = this.dimensions.xMin + (this.dimensions.xMax - this.dimensions.xMin) * ((float)num4 / ((float)this.NumDays - 1f));
				float num6;
				if (num2 == num)
				{
					num6 = this.dimensions.yMin;
				}
				else
				{
					float value2 = this.GetValue(num4, true, Statistic.NONE);
					num6 = this.dimensions.yMin + (this.dimensions.yMax - this.dimensions.yMin) * ((value2 - num) / (num2 - num));
				}
				this.points.Add(new Vector2(num5, num6));
			}
			FPath fpath = new FPath(this.points.Count, false);
			for (int l = 0; l < this.points.Count; l++)
			{
				fpath.SetPoint(l, this.points[l]);
				FInstancedGeoSprite finstancedGeoSprite = new FInstancedGeoSprite(GeoFactory.Instance.UnitCircle, Main.Instance.Scene.MenuGeoPartitionId, 1, FInstancedGeoShader.Standard);
				finstancedGeoSprite.scale = 0f;
				finstancedGeoSprite.SetPosition(this.points[l]);
				this.AddChild(finstancedGeoSprite);
				this.pointSprites.Add(finstancedGeoSprite);
			}
			this.graph = new FInstancedGeoSprite(fpath.Stroke(new FSolidBrush(5f, -1f, -1f), FStrokePosition.CENTER, true, 0f, null, FStrokeAlphaFringeGeneration.All), Main.Instance.Scene.MenuGeoPartitionId, 1, FInstancedGeoShader.Standard);
			this.graph.alpha = 200;
			this.AddChild(this.graph);
		}

		// Token: 0x0600259C RID: 9628 RVA: 0x000E6FFC File Offset: 0x000E51FC
		public override void HandleSelectedChanged(bool isSelected)
		{
			if (base.isVisible)
			{
				if (!isSelected)
				{
					this.UnselectPoint();
				}
				int num = (isSelected ? 255 : 200);
				Go.killAllTweensWithTarget(this.graph);
				Go.to(this.graph, 0.2f, new GoTweenConfig().intProp("alpha", num, false).setEaseType(GoEaseType.SineInOut));
				float num2 = (isSelected ? 7f : 0f);
				for (int i = 0; i < this.pointSprites.Count; i++)
				{
					Go.killAllTweensWithTarget(this.pointSprites[i]);
					Go.to(this.pointSprites[i], 0.2f, new GoTweenConfig().floatProp("scale", num2, false).setEaseType(GoEaseType.SineInOut));
					Go.to(this.pointSprites[i], 0.2f, new GoTweenConfig().intProp("alpha", num, false).setEaseType(GoEaseType.SineInOut));
				}
				if (isSelected)
				{
					base.MoveToFront();
				}
			}
		}

		// Token: 0x0600259D RID: 9629 RVA: 0x000E70FC File Offset: 0x000E52FC
		public override void HandleOverChanged(bool isOver)
		{
			if (base.isVisible && !base.IsSelected)
			{
				int num = (isOver ? 255 : 200);
				Go.killAllTweensWithTarget(this.graph);
				Go.to(this.graph, 0.2f, new GoTweenConfig().intProp("alpha", num, false).setEaseType(GoEaseType.SineInOut));
				float num2 = (isOver ? 4.5f : 0f);
				int num3 = (isOver ? 255 : 0);
				for (int i = 0; i < this.pointSprites.Count; i++)
				{
					Go.killAllTweensWithTarget(this.pointSprites[i]);
					Go.to(this.pointSprites[i], 0.2f, new GoTweenConfig().floatProp("scale", num2, false).setEaseType(GoEaseType.SineInOut));
					Go.to(this.pointSprites[i], 0.2f, new GoTweenConfig().intProp("alpha", num3, false).setEaseType(GoEaseType.SineInOut));
				}
				if (isOver)
				{
					base.MoveToFront();
					return;
				}
				base.MoveToBack();
			}
		}

		// Token: 0x1700094D RID: 2381
		// (set) Token: 0x0600259E RID: 9630 RVA: 0x000E7214 File Offset: 0x000E5414
		public Color32 Color
		{
			set
			{
				if (this.graph != null)
				{
					this.graph.color = value;
				}
				for (int i = 0; i < this.pointSprites.Count; i++)
				{
					this.pointSprites[i].color = value;
				}
			}
		}

		// Token: 0x0600259F RID: 9631 RVA: 0x000E7260 File Offset: 0x000E5460
		public float SquaredDistanceFromPoint(Vector2 point)
		{
			float num = float.MaxValue;
			for (int i = 0; i < this.points.Count - 1; i++)
			{
				LineSegment lineSegment = new LineSegment(this.points[i], this.points[i + 1]);
				num = Mathf.Min(num, Geometry.GetSquaredDistance(lineSegment, point));
			}
			return num;
		}

		// Token: 0x1700094E RID: 2382
		// (get) Token: 0x060025A0 RID: 9632 RVA: 0x000E72BB File Offset: 0x000E54BB
		private int NumDays
		{
			get
			{
				return this.game.Statistics.GetNumDays();
			}
		}

		// Token: 0x1700094F RID: 2383
		// (get) Token: 0x060025A1 RID: 9633 RVA: 0x000E72D0 File Offset: 0x000E54D0
		private int SamplingRate
		{
			get
			{
				if (this.cachedSamplingRate != -1)
				{
					return this.cachedSamplingRate;
				}
				int num = 1;
				if (this.NumDays > this.maxDataPoints)
				{
					int num2 = (int)((float)(this.maxDataPoints + 1) * 0.5f);
					int num3 = (int)((float)(num2 + this.maxDataPoints) * 0.5f);
					int num4 = num3;
					int num5 = Math.Max(1, this.NumDays / num4);
					int num6 = this.NumDays - num5 * num4;
					int num7 = int.MaxValue;
					if (num6 < 0 || num6 > num5)
					{
						num5 = -1;
					}
					else if (num6 == 0)
					{
						num7 = 0;
					}
					else
					{
						num7 = num5 - num6;
					}
					for (int i = 1; i <= this.maxDataPoints - num3; i++)
					{
						for (int j = -1; j <= 1; j += 2)
						{
							int num8 = num3 + i * j;
							if (num8 >= num2 && num8 <= this.maxDataPoints)
							{
								int num9 = Math.Max(1, this.NumDays / num8);
								num6 = this.NumDays - num9 * num8;
								if (num6 >= 0 && num6 < num9)
								{
									int num10 = ((num6 == 0) ? 0 : (num9 - num6));
									if (num5 == -1 || num10 < num7)
									{
										num5 = num9;
										num7 = num10;
									}
								}
							}
						}
					}
					num = num5;
				}
				this.cachedSamplingRate = num;
				return num;
			}
		}

		// Token: 0x17000950 RID: 2384
		// (get) Token: 0x060025A2 RID: 9634 RVA: 0x000E7408 File Offset: 0x000E5608
		private int NumGraphPoints
		{
			get
			{
				int num = Mathf.CeilToInt((float)(this.NumDays - 1) / (float)this.SamplingRate);
				if (this.NumDays % this.SamplingRate != 0)
				{
					num++;
				}
				return num;
			}
		}

		// Token: 0x060025A3 RID: 9635 RVA: 0x000E7440 File Offset: 0x000E5640
		private float GetValue(int day, bool smoothed = true, Statistic statistic = Statistic.NONE)
		{
			if (statistic == Statistic.NONE)
			{
				statistic = this.statistic;
			}
			StatisticDefinition statisticDefinition = this.game.Statistics.GetStatisticDefinition(statistic);
			float num = 0f;
			if (statistic == this.statistic && this.cachedValues.ContainsKey(day))
			{
				num = this.cachedValues[day];
			}
			else
			{
				int num2 = 0;
				for (int i = (int)((float)this.SamplingRate * -0.5f); i < Math.Max((int)((float)this.SamplingRate * 0.5f), 1); i++)
				{
					int num3 = day + i;
					if (num3 >= 0 && num3 < this.NumDays)
					{
						if (statisticDefinition.AggregationType == AggregationType.AVERAGE)
						{
							num2++;
							num += this.game.Statistics.GetStatistic(statistic, num3);
						}
						else
						{
							num = Math.Max(num, this.game.Statistics.GetStatistic(statistic, num3));
						}
					}
				}
				if (statisticDefinition.AggregationType == AggregationType.AVERAGE)
				{
					num /= (float)num2;
				}
				if (statistic == this.statistic && !this.cachedValues.ContainsKey(day))
				{
					this.cachedValues.Add(day, num);
				}
			}
			if (smoothed)
			{
				int smoothingSize = statisticDefinition.SmoothingSize;
				int num4 = 1;
				for (int j = smoothingSize * -1; j <= smoothingSize; j++)
				{
					int num5 = day + j * this.SamplingRate;
					if (num5 >= 0 && num5 < this.NumDays)
					{
						num += this.GetValue(num5, false, statistic);
						num4++;
					}
				}
				num /= (float)num4;
				num = (float)Math.Round((double)num, this.game.Statistics.GetStatisticDefinition(statistic).DecimalPlaces);
			}
			return num;
		}

		// Token: 0x060025A4 RID: 9636 RVA: 0x000E75C4 File Offset: 0x000E57C4
		public string GetValueAsString(int day)
		{
			float value = this.GetValue(day, true, Statistic.NONE);
			string text3;
			if (this.game.Statistics.GetStatisticDefinition(this.statistic).Unit == Unit.TIME)
			{
				int num = Mathf.FloorToInt(value);
				int num2 = Math.Min(59, Mathf.FloorToInt((value - (float)num) * 60f));
				string text = num.ToString();
				string text2 = num2.ToString();
				while (text2.Length < 2)
				{
					text2 = "0" + text2;
				}
				text3 = text + ":" + text2;
			}
			else
			{
				string text4 = "F" + this.game.Statistics.GetStatisticDefinition(this.statistic).DecimalPlaces.ToString();
				text3 = value.ToString(text4);
				if (text3.Contains("."))
				{
					while (text3.Length > 1 && text3[text3.Length - 1] == '0')
					{
						text3 = text3.Substring(0, text3.Length - 1);
					}
					if (text3[text3.Length - 1] == '.')
					{
						text3 = text3.Substring(0, text3.Length - 1);
					}
				}
			}
			return text3;
		}

		// Token: 0x04001953 RID: 6483
		private Game game;

		// Token: 0x04001954 RID: 6484
		private Statistic statistic;

		// Token: 0x04001955 RID: 6485
		private Rect dimensions;

		// Token: 0x04001956 RID: 6486
		private List<Vector2> points = new List<Vector2>();

		// Token: 0x04001957 RID: 6487
		private Dictionary<int, float> cachedValues = new Dictionary<int, float>();

		// Token: 0x04001958 RID: 6488
		private FInstancedGeoSprite graph;

		// Token: 0x04001959 RID: 6489
		private List<FInstancedGeoSprite> pointSprites = new List<FInstancedGeoSprite>();

		// Token: 0x0400195A RID: 6490
		private Label pointDescription;

		// Token: 0x0400195B RID: 6491
		private int selectedPoint;

		// Token: 0x0400195C RID: 6492
		private int maxDataPoints;

		// Token: 0x0400195D RID: 6493
		private int cachedSamplingRate = -1;

		// Token: 0x0400195E RID: 6494
		private const float POINT_SIZE = 7f;

		// Token: 0x0400195F RID: 6495
		private const float HOVERED_POINT_SIZE = 4.5f;

		// Token: 0x04001960 RID: 6496
		private const float SELECTED_POINT_SIZE = 12f;

		// Token: 0x04001961 RID: 6497
		private const float SQUARED_HOVER_DISTANCE = 600f;

		// Token: 0x04001962 RID: 6498
		private const float SQUARED_MAX_SELECTION_DISTANCE = 1500f;

		// Token: 0x04001963 RID: 6499
		private const int DESELECTED_ALPHA = 200;

		// Token: 0x04001964 RID: 6500
		private const float TWEEN_TIME = 0.2f;
	}
}
