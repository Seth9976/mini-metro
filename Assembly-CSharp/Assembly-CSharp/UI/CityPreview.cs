using System;
using System.Collections.Generic;
using UnityEngine;

namespace UI
{
	// Token: 0x020003A1 RID: 929
	public class CityPreview : FContainer
	{
		// Token: 0x0600266A RID: 9834 RVA: 0x000EB1DC File Offset: 0x000E93DC
		public CityPreview(CityDefinition cityDefinition, Vector2 dimensions, int layer)
		{
			this.cityDefinition = cityDefinition;
			this.background = new FInstancedGeoSprite(GeoFactory.Instance.UnitSquare, Main.Instance.Scene.MenuGeoPartitionId, layer, FInstancedGeoShader.Standard);
			this.background.scaleX = dimensions.x * 0.5f;
			this.background.scaleY = dimensions.y * 0.5f;
			this.background.color = cityDefinition.Theme.BackgroundColor;
			this.AddChild(this.background);
			this.cityContainer = new FContainer();
			this.cityContainer.scale = dimensions.x / 1f / cityDefinition.PreviewWindow.width;
			this.cityContainer.SetPosition(cityDefinition.PreviewWindow.center * -this.cityContainer.scale);
			this.AddChild(this.cityContainer);
			this.customObstacleSprites = new List<FInstancedGeoSprite>();
			this.customIslandSprites = new List<FInstancedGeoSprite>();
			if (!cityDefinition.IsUgc)
			{
				if (cityDefinition.PreviewObstacleBodyGeo != null)
				{
					this.obstacleBodySprite = new FInstancedGeoSprite(cityDefinition.PreviewObstacleBodyGeo, Main.Instance.Scene.MenuDetailPartitionId, layer, FInstancedGeoShader.Standard);
					this.cityContainer.AddChild(this.obstacleBodySprite);
				}
				if (cityDefinition.PreviewIslandBodyGeo != null)
				{
					this.islandBodySprite = new FInstancedGeoSprite(cityDefinition.PreviewIslandBodyGeo, Main.Instance.Scene.MenuDetailPartitionId, layer, FInstancedGeoShader.Standard);
					this.cityContainer.AddChild(this.islandBodySprite);
				}
				if (cityDefinition.PreviewObstacleEdgeGeo != null)
				{
					this.obstacleEdgeSprite = new FInstancedGeoSprite(cityDefinition.PreviewObstacleEdgeGeo, Main.Instance.Scene.MenuDetailPartitionId, layer, FInstancedGeoShader.Standard);
					this.cityContainer.AddChild(this.obstacleEdgeSprite);
				}
				for (int i = 0; i < cityDefinition.PreviewLineCount; i++)
				{
					FInstancedGeoSprite finstancedGeoSprite = new FInstancedGeoSprite(cityDefinition.GetPreviewLineGeo(i), Main.Instance.Scene.MenuDetailPartitionId, layer, FInstancedGeoShader.Standard);
					this.lineSprites.Add(finstancedGeoSprite);
					this.cityContainer.AddChild(finstancedGeoSprite);
				}
				FGeo fgeo = GeoFactory.Instance.CombineGeo(cityDefinition.PreviewStationFillGeo, cityDefinition.PreviewStationOutlineGeo);
				this.stationSprite = new FInstancedGeoSprite(fgeo, Main.Instance.Scene.MenuDetailPartitionId, layer, FInstancedGeoShader.SecondaryColor);
				this.cityContainer.AddChild(this.stationSprite);
				this.UpdateColors();
				return;
			}
			if (cityDefinition.HasCustomPreview)
			{
				List<Vector2> list = new List<Vector2>();
				list.Add(new Vector2(cityDefinition.PreviewWindow.x, cityDefinition.PreviewWindow.y));
				list.Add(new Vector2(cityDefinition.PreviewWindow.x + cityDefinition.PreviewWindow.width, cityDefinition.PreviewWindow.y));
				list.Add(new Vector2(cityDefinition.PreviewWindow.x + cityDefinition.PreviewWindow.width, cityDefinition.PreviewWindow.y + cityDefinition.PreviewWindow.width));
				list.Add(new Vector2(cityDefinition.PreviewWindow.x, cityDefinition.PreviewWindow.y + cityDefinition.PreviewWindow.width));
				for (int j = 0; j < cityDefinition.ObstacleCount; j++)
				{
					ObstacleDefinition obstacle = cityDefinition.GetObstacle(j);
					if (obstacle.InPreview && obstacle.IsVisual)
					{
						List<Vector2> list2 = new List<Vector2>();
						List<Vector2> list3 = new List<Vector2>();
						for (int k = 0; k < obstacle.Path.count; k++)
						{
							list2.Add(obstacle.Path.GetPoint(k));
						}
						for (int l = 0; l < list.Count; l++)
						{
							LineSegment lineSegment = new LineSegment(list[l], list[(l + 1) % list.Count]);
							list3 = list2;
							list2 = new List<Vector2>();
							for (int m = 0; m < list3.Count; m++)
							{
								Vector2 vector = list3[m];
								Vector2 vector2 = list3[(m + list3.Count - 1) % list3.Count];
								while (m < list3.Count && Mathf.Approximately(vector.x, vector2.x) && Mathf.Approximately(vector.y, vector2.y))
								{
									m++;
									vector2 = list3[(m + list3.Count - 1) % list3.Count];
								}
								LineSegment lineSegment2 = new LineSegment(vector2, vector);
								Vector2 vector3 = default(Vector2);
								Geometry.TryLineSegmentIntersection(lineSegment, lineSegment2, out vector3, true);
								bool flag = (lineSegment.End.x - lineSegment.Start.x) * (vector.y - lineSegment.Start.y) - (lineSegment.End.y - lineSegment.Start.y) * (vector.x - lineSegment.Start.x) > 0f;
								bool flag2 = (lineSegment.End.x - lineSegment.Start.x) * (vector2.y - lineSegment.Start.y) - (lineSegment.End.y - lineSegment.Start.y) * (vector2.x - lineSegment.Start.x) > 0f;
								if (flag)
								{
									if (!flag2)
									{
										list2.Add(vector3);
									}
									list2.Add(vector);
								}
								else if (flag2)
								{
									list2.Add(vector3);
								}
							}
						}
						if (list2.Count >= 3)
						{
							List<List<Vector2>> list4 = new List<List<Vector2>>();
							if (obstacle.FixInPreview)
							{
								for (int n = 0; n < list2.Count; n++)
								{
									Vector2 vector4 = list2[n % list2.Count];
									Vector2 vector5 = list2[(n + 1) % list2.Count];
									Vector2 vector6 = list2[(n + list2.Count - 1) % list2.Count];
									if (this.isPointOnPreviewEdge(vector4))
									{
										List<Vector2> list5 = new List<Vector2>();
										list5.Add(vector4);
										while (!this.isPointOnPreviewEdge(vector5))
										{
											list5.Add(vector5);
											n++;
											vector5 = list2[(n + 1) % list2.Count];
										}
										list5.Add(vector5);
										if (!Mathf.Approximately(vector4.x, vector5.x) && !Mathf.Approximately(vector4.y, vector5.y))
										{
											list5.Add(this.GetRelevantPreviewCorner(vector4, vector5));
										}
										list4.Add(list5);
									}
								}
							}
							if (list4.Count == 0)
							{
								list4.Add(list2);
							}
							for (int num = 0; num < list4.Count; num++)
							{
								if (list4[num].Count > 2)
								{
									List<Vector2> clockwisePolygon = this.getClockwisePolygon(list4[num]);
									FPath fpath = new FPath(clockwisePolygon.Count, true);
									for (int num2 = 0; num2 < clockwisePolygon.Count; num2++)
									{
										fpath.SetPoint(num2, clockwisePolygon[num2]);
									}
									FInstancedGeoSprite finstancedGeoSprite2 = new FInstancedGeoSprite(fpath.Fill(FFillType.Concave, null, true), Main.Instance.Scene.MenuDetailPartitionId, layer, FInstancedGeoShader.Standard);
									if (!obstacle.IsInverted)
									{
										this.customObstacleSprites.Add(finstancedGeoSprite2);
									}
									else
									{
										this.customIslandSprites.Add(finstancedGeoSprite2);
									}
									this.cityContainer.AddChild(finstancedGeoSprite2);
								}
							}
						}
					}
				}
				this.UpdateColors();
				for (int num3 = 0; num3 < cityDefinition.PreviewLineCount; num3++)
				{
					FInstancedGeoSprite finstancedGeoSprite3 = new FInstancedGeoSprite(cityDefinition.GetPreviewLineGeo(num3), Main.Instance.Scene.MenuDetailPartitionId, layer, FInstancedGeoShader.Standard);
					this.lineSprites.Add(finstancedGeoSprite3);
					this.cityContainer.AddChild(finstancedGeoSprite3);
				}
				if (cityDefinition.PreviewStationFillGeo != null && cityDefinition.PreviewStationOutlineGeo != null)
				{
					FGeo fgeo2 = GeoFactory.Instance.CombineGeo(cityDefinition.PreviewStationFillGeo, cityDefinition.PreviewStationOutlineGeo);
					this.stationSprite = new FInstancedGeoSprite(fgeo2, Main.Instance.Scene.MenuDetailPartitionId, layer, FInstancedGeoShader.SecondaryColor);
					this.cityContainer.AddChild(this.stationSprite);
				}
				this.UpdateColors();
			}
		}

		// Token: 0x0600266B RID: 9835 RVA: 0x000EBA74 File Offset: 0x000E9C74
		private List<Vector2> getClockwisePolygon(List<Vector2> polygon)
		{
			float num = 0f;
			List<Vector2> list = new List<Vector2>();
			for (int i = 0; i < polygon.Count; i++)
			{
				num += (polygon[(i + 1) % polygon.Count].x - polygon[i % polygon.Count].x) * (polygon[(i + 1) % polygon.Count].y + polygon[i % polygon.Count].y);
				list.Insert(0, polygon[i]);
			}
			if (num < 0f)
			{
				return list;
			}
			return polygon;
		}

		// Token: 0x0600266C RID: 9836 RVA: 0x000EBB10 File Offset: 0x000E9D10
		private bool isPointOnPreviewEdge(Vector2 point)
		{
			return Mathf.Approximately(this.cityDefinition.PreviewWindow.x, point.x) || Mathf.Approximately(this.cityDefinition.PreviewWindow.x + this.cityDefinition.PreviewWindow.width, point.x) || Mathf.Approximately(this.cityDefinition.PreviewWindow.y, point.y) || Mathf.Approximately(this.cityDefinition.PreviewWindow.y + this.cityDefinition.PreviewWindow.width, point.y);
		}

		// Token: 0x0600266D RID: 9837 RVA: 0x000EBBCC File Offset: 0x000E9DCC
		private Vector2 GetRelevantPreviewCorner(Vector2 pointA, Vector2 pointB)
		{
			Vector2 vector = default(Vector2);
			if (Mathf.Approximately(pointA.x, this.cityDefinition.PreviewWindow.x) || Mathf.Approximately(pointB.x, this.cityDefinition.PreviewWindow.x))
			{
				vector.x = this.cityDefinition.PreviewWindow.x;
			}
			else
			{
				vector.x = this.cityDefinition.PreviewWindow.x + this.cityDefinition.PreviewWindow.width;
			}
			if (Mathf.Approximately(pointA.y, this.cityDefinition.PreviewWindow.y) || Mathf.Approximately(pointB.y, this.cityDefinition.PreviewWindow.y))
			{
				vector.y = this.cityDefinition.PreviewWindow.y;
			}
			else
			{
				vector.y = this.cityDefinition.PreviewWindow.y + this.cityDefinition.PreviewWindow.width;
			}
			return vector;
		}

		// Token: 0x0600266E RID: 9838 RVA: 0x000EBCF6 File Offset: 0x000E9EF6
		public void HandleThemeChanged()
		{
			this.background.color = this.cityDefinition.Theme.BackgroundColor;
			this.UpdateColors();
		}

		// Token: 0x17000973 RID: 2419
		// (set) Token: 0x0600266F RID: 9839 RVA: 0x000EBD1E File Offset: 0x000E9F1E
		public float TopographyAlpha
		{
			set
			{
				if (this.topographyAlpha == value)
				{
					return;
				}
				this.topographyAlpha = value;
				this.UpdateColors();
			}
		}

		// Token: 0x17000974 RID: 2420
		// (set) Token: 0x06002670 RID: 9840 RVA: 0x000EBD37 File Offset: 0x000E9F37
		public float LineAlpha
		{
			set
			{
				if (this.lineAlpha == value)
				{
					return;
				}
				this.lineAlpha = value;
				this.UpdateColors();
			}
		}

		// Token: 0x06002671 RID: 9841 RVA: 0x000EBD50 File Offset: 0x000E9F50
		private void UpdateColors()
		{
			int num = (int)(this.topographyAlpha * 255f);
			this.background.alpha = num;
			CircadianColor backgroundColor = ThemeDatabase.Instance.MenuTheme.BackgroundColor;
			Theme theme = this.cityDefinition.Theme;
			if (this.lineSprites != null)
			{
				for (int i = 0; i < this.lineSprites.Count; i++)
				{
					FInstancedGeoSprite finstancedGeoSprite = this.lineSprites[i];
					int previewLineIndex = this.cityDefinition.GetPreviewLineIndex(i);
					finstancedGeoSprite.color = Color32.Lerp(backgroundColor, theme.GetLineColor(previewLineIndex, false), this.lineAlpha);
				}
			}
			if (this.stationSprite != null)
			{
				this.stationSprite.secondaryColor = Color32.Lerp(backgroundColor, theme.StationColor.InternalColor, this.lineAlpha);
				this.stationSprite.color = Color32.Lerp(backgroundColor, theme.StationColor.OutlineColor, this.lineAlpha);
			}
			if (this.obstacleBodySprite != null)
			{
				this.obstacleBodySprite.color = theme.WaterColor.InternalColor;
				this.obstacleBodySprite.alpha = (int)(this.topographyAlpha * 255f);
			}
			if (this.islandBodySprite != null)
			{
				this.islandBodySprite.color = theme.BackgroundColor;
				this.islandBodySprite.alpha = (int)(this.topographyAlpha * 255f);
			}
			if (this.obstacleEdgeSprite != null)
			{
				this.obstacleEdgeSprite.color = theme.WaterColor.OutlineColor;
				this.obstacleEdgeSprite.alpha = (int)(this.topographyAlpha * 255f);
			}
			for (int j = 0; j < this.customObstacleSprites.Count; j++)
			{
				this.customObstacleSprites[j].color = theme.WaterColor.InternalColor;
				this.customObstacleSprites[j].alpha = (int)(this.topographyAlpha * 255f);
			}
			for (int k = 0; k < this.customIslandSprites.Count; k++)
			{
				this.customIslandSprites[k].color = theme.BackgroundColor;
				this.customIslandSprites[k].alpha = (int)(this.topographyAlpha * 255f);
			}
		}

		// Token: 0x040019E9 RID: 6633
		private CityDefinition cityDefinition;

		// Token: 0x040019EA RID: 6634
		private FContainer cityContainer;

		// Token: 0x040019EB RID: 6635
		private FInstancedGeoSprite background;

		// Token: 0x040019EC RID: 6636
		private FInstancedGeoSprite stationSprite;

		// Token: 0x040019ED RID: 6637
		private List<FInstancedGeoSprite> lineSprites = new List<FInstancedGeoSprite>();

		// Token: 0x040019EE RID: 6638
		private FInstancedGeoSprite obstacleBodySprite;

		// Token: 0x040019EF RID: 6639
		private FInstancedGeoSprite islandBodySprite;

		// Token: 0x040019F0 RID: 6640
		private FInstancedGeoSprite obstacleEdgeSprite;

		// Token: 0x040019F1 RID: 6641
		private float topographyAlpha = 1f;

		// Token: 0x040019F2 RID: 6642
		private float lineAlpha = 1f;

		// Token: 0x040019F3 RID: 6643
		private List<FInstancedGeoSprite> customObstacleSprites;

		// Token: 0x040019F4 RID: 6644
		private List<FInstancedGeoSprite> customIslandSprites;
	}
}
