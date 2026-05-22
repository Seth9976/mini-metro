using System;
using System.Collections.Generic;
using System.IO;
using Metro;
using UnityEngine;

// Token: 0x02000134 RID: 308
public class ObstacleDefinition
{
	// Token: 0x1700037C RID: 892
	// (get) Token: 0x06000D0E RID: 3342 RVA: 0x0004E1B4 File Offset: 0x0004C3B4
	// (set) Token: 0x06000D0F RID: 3343 RVA: 0x0004E1BC File Offset: 0x0004C3BC
	public FPath Path { get; set; }

	// Token: 0x1700037D RID: 893
	// (get) Token: 0x06000D10 RID: 3344 RVA: 0x0004E1C5 File Offset: 0x0004C3C5
	// (set) Token: 0x06000D11 RID: 3345 RVA: 0x0004E1CD File Offset: 0x0004C3CD
	public float CornerRadius { get; set; }

	// Token: 0x1700037E RID: 894
	// (get) Token: 0x06000D12 RID: 3346 RVA: 0x0004E1D6 File Offset: 0x0004C3D6
	// (set) Token: 0x06000D13 RID: 3347 RVA: 0x0004E1DE File Offset: 0x0004C3DE
	public bool InPreview { get; set; }

	// Token: 0x1700037F RID: 895
	// (get) Token: 0x06000D14 RID: 3348 RVA: 0x0004E1E7 File Offset: 0x0004C3E7
	// (set) Token: 0x06000D15 RID: 3349 RVA: 0x0004E1EF File Offset: 0x0004C3EF
	public bool IsInverted { get; set; }

	// Token: 0x17000380 RID: 896
	// (get) Token: 0x06000D16 RID: 3350 RVA: 0x0004E1F8 File Offset: 0x0004C3F8
	// (set) Token: 0x06000D17 RID: 3351 RVA: 0x0004E200 File Offset: 0x0004C400
	public bool IsTransitional { get; set; }

	// Token: 0x17000381 RID: 897
	// (get) Token: 0x06000D18 RID: 3352 RVA: 0x0004E209 File Offset: 0x0004C409
	// (set) Token: 0x06000D19 RID: 3353 RVA: 0x0004E211 File Offset: 0x0004C411
	public bool IsLogical { get; set; }

	// Token: 0x17000382 RID: 898
	// (get) Token: 0x06000D1A RID: 3354 RVA: 0x0004E21A File Offset: 0x0004C41A
	// (set) Token: 0x06000D1B RID: 3355 RVA: 0x0004E222 File Offset: 0x0004C422
	public bool IsVisual { get; set; }

	// Token: 0x17000383 RID: 899
	// (get) Token: 0x06000D1C RID: 3356 RVA: 0x0004E22B File Offset: 0x0004C42B
	// (set) Token: 0x06000D1D RID: 3357 RVA: 0x0004E233 File Offset: 0x0004C433
	public bool IsDecoration { get; set; }

	// Token: 0x17000384 RID: 900
	// (get) Token: 0x06000D1E RID: 3358 RVA: 0x0004E23C File Offset: 0x0004C43C
	// (set) Token: 0x06000D1F RID: 3359 RVA: 0x0004E244 File Offset: 0x0004C444
	public int Alpha { get; set; }

	// Token: 0x17000385 RID: 901
	// (get) Token: 0x06000D20 RID: 3360 RVA: 0x0004E24D File Offset: 0x0004C44D
	// (set) Token: 0x06000D21 RID: 3361 RVA: 0x0004E255 File Offset: 0x0004C455
	public bool HasOverrideColor { get; set; }

	// Token: 0x17000386 RID: 902
	// (get) Token: 0x06000D22 RID: 3362 RVA: 0x0004E25E File Offset: 0x0004C45E
	// (set) Token: 0x06000D23 RID: 3363 RVA: 0x0004E266 File Offset: 0x0004C466
	public CircadianColor OverrideColor { get; set; }

	// Token: 0x17000387 RID: 903
	// (get) Token: 0x06000D24 RID: 3364 RVA: 0x0004E26F File Offset: 0x0004C46F
	// (set) Token: 0x06000D25 RID: 3365 RVA: 0x0004E277 File Offset: 0x0004C477
	public bool HasOverrideOutline
	{
		get
		{
			return this.hasOverrideOutlineColor;
		}
		set
		{
			this.hasOverrideOutlineColor = value;
		}
	}

	// Token: 0x17000388 RID: 904
	// (get) Token: 0x06000D26 RID: 3366 RVA: 0x0004E280 File Offset: 0x0004C480
	// (set) Token: 0x06000D27 RID: 3367 RVA: 0x0004E288 File Offset: 0x0004C488
	public CircadianColor OverrideOutlineColor { get; set; }

	// Token: 0x17000389 RID: 905
	// (get) Token: 0x06000D28 RID: 3368 RVA: 0x0004E291 File Offset: 0x0004C491
	// (set) Token: 0x06000D29 RID: 3369 RVA: 0x0004E299 File Offset: 0x0004C499
	public bool FixInPreview { get; set; }

	// Token: 0x06000D2A RID: 3370 RVA: 0x0004E2A2 File Offset: 0x0004C4A2
	private ObstacleDefinition(CityDefinition city)
	{
		this.city = city;
	}

	// Token: 0x1700038A RID: 906
	// (get) Token: 0x06000D2B RID: 3371 RVA: 0x0004E2B4 File Offset: 0x0004C4B4
	public FPath GeoPath
	{
		get
		{
			if (this.CornerRadius <= 0f)
			{
				return this.Path;
			}
			FPath fpath = new FPath(true);
			for (int i = 0; i < this.Path.count; i++)
			{
				LineSegment lineSegment = new LineSegment(this.Path.GetPoint((i == 0) ? (this.Path.count - 1) : (i - 1)), this.Path.GetPoint(i));
				LineSegment lineSegment2 = new LineSegment(this.Path.GetPoint(i), this.Path.GetPoint((i == this.Path.count - 1) ? 0 : (i + 1)));
				fpath.AddCorner(lineSegment, lineSegment2, this.CornerRadius);
			}
			return fpath;
		}
	}

	// Token: 0x1700038B RID: 907
	// (get) Token: 0x06000D2D RID: 3373 RVA: 0x0004E378 File Offset: 0x0004C578
	// (set) Token: 0x06000D2C RID: 3372 RVA: 0x0004E36C File Offset: 0x0004C56C
	public FGeo BodyGeo
	{
		get
		{
			if (this.bodyGeo == null)
			{
				this.bodyGeo = this.GeoPath.Fill(FFillType.Concave, null, this.city.Theme.WaterColor.OutlineWidth <= 0f);
				this.bodyGeo.Build();
			}
			return this.bodyGeo;
		}
		set
		{
			this.bodyGeo = value;
		}
	}

	// Token: 0x1700038C RID: 908
	// (get) Token: 0x06000D2F RID: 3375 RVA: 0x0004E3E4 File Offset: 0x0004C5E4
	// (set) Token: 0x06000D2E RID: 3374 RVA: 0x0004E3D8 File Offset: 0x0004C5D8
	public FGeo EdgeGeo
	{
		get
		{
			if (this.edgeGeo == null && this.city.Theme.WaterColor.OutlineWidth > 0f)
			{
				this.edgeGeo = this.GeoPath.Stroke(new FSolidBrush(this.city.Theme.WaterColor.OutlineWidth, -1f, -1f), FStrokePosition.CENTER, true, 0f, null, FStrokeAlphaFringeGeneration.All);
				this.edgeGeo.Build();
			}
			return this.edgeGeo;
		}
		set
		{
			this.edgeGeo = value;
		}
	}

	// Token: 0x06000D30 RID: 3376 RVA: 0x0004E46C File Offset: 0x0004C66C
	public ObstacleDefinition()
	{
		this.CornerRadius = -1f;
		this.Alpha = 255;
	}

	// Token: 0x06000D31 RID: 3377 RVA: 0x0004E48C File Offset: 0x0004C68C
	public bool ToStream(BinaryWriter writer)
	{
		this.Path.ToStream(writer);
		writer.Write(this.CornerRadius);
		writer.Write(this.IsInverted);
		writer.Write(this.IsTransitional);
		writer.Write(this.IsVisual);
		writer.Write(this.IsDecoration);
		writer.Write(this.Alpha);
		writer.Write(this.HasOverrideColor);
		CircadianColor.ToStream(writer, this.OverrideColor);
		writer.Write(this.HasOverrideOutline);
		CircadianColor.ToStream(writer, this.OverrideOutlineColor);
		if (this.IsVisual)
		{
			bool flag = this.city.Theme.WaterColor.OutlineWidth > 0f;
			FGeo fgeo = this.BodyGeo;
			FGeo fgeo2 = (flag ? this.EdgeGeo : null);
			if (fgeo == null || (flag && fgeo2 == null))
			{
				return false;
			}
			fgeo.ToStream(writer);
			if (fgeo2 != null)
			{
				fgeo2.ToStream(writer);
			}
		}
		return true;
	}

	// Token: 0x06000D32 RID: 3378 RVA: 0x0004E578 File Offset: 0x0004C778
	public static ObstacleDefinition FromStream(BinaryReader reader, CityDefinition city)
	{
		ObstacleDefinition obstacleDefinition = new ObstacleDefinition(city);
		obstacleDefinition.Path = FPath.FromStream(reader);
		obstacleDefinition.CornerRadius = reader.ReadSingle();
		obstacleDefinition.IsInverted = reader.ReadBoolean();
		obstacleDefinition.IsTransitional = reader.ReadBoolean();
		obstacleDefinition.IsVisual = reader.ReadBoolean();
		obstacleDefinition.IsDecoration = reader.ReadBoolean();
		obstacleDefinition.Alpha = reader.ReadInt32();
		obstacleDefinition.HasOverrideColor = reader.ReadBoolean();
		obstacleDefinition.OverrideColor = CircadianColor.FromStream(reader);
		obstacleDefinition.HasOverrideOutline = reader.ReadBoolean();
		obstacleDefinition.OverrideOutlineColor = CircadianColor.FromStream(reader);
		if (obstacleDefinition.IsVisual)
		{
			bool flag = city.Theme.WaterColor.OutlineWidth > 0f;
			obstacleDefinition.BodyGeo = FGeo.FromStream(reader);
			if (flag)
			{
				obstacleDefinition.EdgeGeo = FGeo.FromStream(reader);
			}
		}
		obstacleDefinition.FixInPreview = false;
		return obstacleDefinition;
	}

	// Token: 0x06000D33 RID: 3379 RVA: 0x0004E654 File Offset: 0x0004C854
	public static ObstacleDefinition FromJSON(CityDefinition city, JSON.Dictionary jsonDictionary)
	{
		ObstacleDefinition obstacleDefinition = new ObstacleDefinition(city);
		JSON.Array array = jsonDictionary.GetArray("points");
		FPath fpath = new FPath(array.Count, true);
		for (int i = 0; i < array.Count; i++)
		{
			JSON.Array array2 = array.GetArray(i);
			fpath.SetPoint(i, new Vector2(array2.GetFloat(0), array2.GetFloat(1)));
		}
		obstacleDefinition.Path = fpath;
		obstacleDefinition.IsInverted = jsonDictionary.GetBool("inverted");
		obstacleDefinition.IsTransitional = jsonDictionary.GetBool("transition");
		obstacleDefinition.IsLogical = jsonDictionary.GetBool("logical");
		obstacleDefinition.IsVisual = jsonDictionary.GetBool("visual");
		obstacleDefinition.InPreview = jsonDictionary.GetBool("inPreview");
		obstacleDefinition.IsDecoration = jsonDictionary.GetBool("decoration");
		if (jsonDictionary.ContainsKey("alpha"))
		{
			obstacleDefinition.Alpha = jsonDictionary.GetInt("alpha", 0);
		}
		else
		{
			obstacleDefinition.Alpha = 255;
		}
		if (jsonDictionary.ContainsKey("color"))
		{
			obstacleDefinition.OverrideColor = CircadianColor.FromJSON(jsonDictionary.GetDictionary("color"), true);
			obstacleDefinition.HasOverrideColor = true;
		}
		else
		{
			obstacleDefinition.OverrideColor = null;
			obstacleDefinition.HasOverrideColor = false;
		}
		if (jsonDictionary.ContainsKey("outlineColor"))
		{
			CircadianColor circadianColor = CircadianColor.FromJSON(jsonDictionary.GetDictionary("outlineColor"), true);
			if (circadianColor != null)
			{
				obstacleDefinition.OverrideOutlineColor = circadianColor;
				obstacleDefinition.HasOverrideOutline = true;
			}
		}
		if (jsonDictionary.ContainsKey("cornerRadius"))
		{
			obstacleDefinition.CornerRadius = jsonDictionary.GetFloat("cornerRadius", 0f);
		}
		else
		{
			obstacleDefinition.CornerRadius = -1f;
		}
		return obstacleDefinition;
	}

	// Token: 0x06000D34 RID: 3380 RVA: 0x0004E7F0 File Offset: 0x0004C9F0
	private static List<Vector2> GetClockwiseSegments(JSON.Array array)
	{
		if (array == null)
		{
			return null;
		}
		float num = 0f;
		List<Vector2> list = new List<Vector2>();
		for (int i = 0; i < array.Count; i++)
		{
			JSON.Array array2 = array.GetArray(i);
			JSON.Array array3 = array.GetArray((i + 1) % array.Count);
			if (array2 == null || array3 == null || array2.Count < 2 || array3.Count < 2)
			{
				global::Metro.Debug.Log("ObstacleDefinition.FromUGC: Obstacle path contains an invalid point array. Each entry in a \"points\" array must be an array with two floats, corresponding to the x and y coordinates.");
				return null;
			}
			if (!Mathf.Approximately(array2.GetFloat(0), array3.GetFloat(0)) || !Mathf.Approximately(array2.GetFloat(1), array3.GetFloat(1)))
			{
				list.Add(new Vector2(array2.GetFloat(0), array2.GetFloat(1)));
				num += (array3.GetFloat(0) - array2.GetFloat(0)) * (array3.GetFloat(1) + array2.GetFloat(1));
			}
		}
		List<Vector2> list2 = new List<Vector2>();
		if (num > 0f)
		{
			for (int j = 0; j < list.Count; j++)
			{
				list2.Add(list[j]);
			}
			return list2;
		}
		if (num < 0f)
		{
			for (int k = list.Count - 1; k >= 0; k--)
			{
				list2.Add(list[k]);
			}
			return list2;
		}
		return null;
	}

	// Token: 0x06000D35 RID: 3381 RVA: 0x0004E944 File Offset: 0x0004CB44
	public static ObstacleDefinition FromUGC(CityDefinition city, JSON.Dictionary jsonDictionary)
	{
		ObstacleDefinition obstacleDefinition = new ObstacleDefinition(city);
		List<Vector2> clockwiseSegments = ObstacleDefinition.GetClockwiseSegments(jsonDictionary.GetArray("points"));
		if (clockwiseSegments == null)
		{
			global::Metro.Debug.Log("ObstacleDefinition.FromUGC: Failed to instantiate obstacle.");
			return null;
		}
		if (clockwiseSegments.Count < 3)
		{
			global::Metro.Debug.Log("ObstacleDefinition.FromUGC: Failed to instantiate obstacle with fewer than three points.");
			return null;
		}
		FPath fpath = new FPath(clockwiseSegments.Count, true);
		for (int i = 0; i < clockwiseSegments.Count; i++)
		{
			fpath.SetPoint(i, clockwiseSegments[i]);
		}
		obstacleDefinition.Path = fpath;
		obstacleDefinition.IsInverted = jsonDictionary.GetBool("inverted");
		obstacleDefinition.IsTransitional = jsonDictionary.GetBool("transition");
		obstacleDefinition.IsLogical = jsonDictionary.GetBool("logical");
		obstacleDefinition.IsVisual = jsonDictionary.GetBool("visual");
		obstacleDefinition.InPreview = jsonDictionary.GetBool("inPreview");
		obstacleDefinition.IsDecoration = jsonDictionary.GetBool("decoration");
		obstacleDefinition.Alpha = jsonDictionary.GetInt("alpha", 255);
		if (obstacleDefinition.Alpha < 0)
		{
			global::Metro.Debug.Log("ObstacleDefinition.FromUGC: Obstacle alpha must be greater than 0.");
			obstacleDefinition.Alpha = 0;
		}
		else if (obstacleDefinition.Alpha > 255)
		{
			global::Metro.Debug.Log("ObstacleDefinition.FromUGC: Obstacle alpha must be less than 255.");
			obstacleDefinition.Alpha = 255;
		}
		obstacleDefinition.OverrideColor = null;
		obstacleDefinition.HasOverrideColor = false;
		if (jsonDictionary.ContainsKey("color"))
		{
			CircadianColor circadianColor = CircadianColor.FromJSON(jsonDictionary.GetDictionary("color"), true);
			if (circadianColor != null)
			{
				obstacleDefinition.OverrideColor = circadianColor;
				obstacleDefinition.HasOverrideColor = true;
			}
		}
		if (jsonDictionary.ContainsKey("outlineColor"))
		{
			CircadianColor circadianColor2 = CircadianColor.FromJSON(jsonDictionary.GetDictionary("outlineColor"), true);
			if (circadianColor2 != null)
			{
				obstacleDefinition.OverrideOutlineColor = circadianColor2;
				obstacleDefinition.HasOverrideOutline = true;
			}
		}
		if (jsonDictionary.ContainsKey("cornerRadius"))
		{
			obstacleDefinition.CornerRadius = jsonDictionary.GetFloat("cornerRadius", -1f);
			if (obstacleDefinition.CornerRadius <= 0f && obstacleDefinition.CornerRadius != -1f)
			{
				global::Metro.Debug.Log("ObstacleDefinition.FromUGC: Obstacle radius must be greater than 0, or -1 for no cornering.");
				obstacleDefinition.CornerRadius = -1f;
			}
		}
		else
		{
			obstacleDefinition.CornerRadius = -1f;
		}
		obstacleDefinition.FixInPreview = jsonDictionary.GetBool("fixInPreview") || jsonDictionary.GetBool("fixPreview") || jsonDictionary.GetBool("invertInPreview") || jsonDictionary.GetBool("invertPreview") || jsonDictionary.GetBool("fixinpreview") || jsonDictionary.GetBool("fixpreview") || jsonDictionary.GetBool("invertinpreview") || jsonDictionary.GetBool("invertpreview");
		if (obstacleDefinition.IsVisual && !city.IsUgc)
		{
			obstacleDefinition.BodyGeo = fpath.Fill(FFillType.Concave, null, true);
			obstacleDefinition.BodyGeo.Build();
		}
		return obstacleDefinition;
	}

	// Token: 0x06000D36 RID: 3382 RVA: 0x0004EBF0 File Offset: 0x0004CDF0
	public static List<ObstacleDefinition> FromCityArea(CityDefinition city, JSON.Dictionary jsonDictionary)
	{
		List<ObstacleDefinition> list = new List<ObstacleDefinition>();
		JSON.Array array = jsonDictionary.GetArray("paths");
		if (array != null)
		{
			for (int i = 0; i < array.Count; i++)
			{
				ObstacleDefinition obstacleDefinition = new ObstacleDefinition(city);
				JSON.Array array2 = array.GetDictionary(i).GetArray("points");
				FPath fpath = new FPath(array2.Count, true);
				float num = 0f;
				List<Vector2> list2 = new List<Vector2>();
				for (int j = 0; j < array2.Count; j++)
				{
					JSON.Array array3 = array2.GetArray(j);
					JSON.Array array4 = array2.GetArray((j + 1) % array2.Count);
					list2.Add(new Vector2(array3.GetFloat(0), array3.GetFloat(1)));
					num += (array4.GetFloat(0) - array3.GetFloat(0)) * (array4.GetFloat(1) + array3.GetFloat(1));
				}
				if (num > 0f)
				{
					for (int k = 0; k < list2.Count; k++)
					{
						fpath.SetPoint(k, list2[k]);
					}
				}
				else
				{
					for (int l = list2.Count; l > 0; l--)
					{
						fpath.SetPoint(list2.Count - l, list2[l - 1]);
					}
				}
				obstacleDefinition.Path = fpath;
				obstacleDefinition.IsInverted = false;
				obstacleDefinition.IsTransitional = false;
				obstacleDefinition.IsLogical = false;
				obstacleDefinition.IsVisual = true;
				obstacleDefinition.InPreview = false;
				obstacleDefinition.IsDecoration = true;
				obstacleDefinition.Alpha = 255;
				Color32 color = city.Theme.WaterColor.InternalColor.DayColor.CloneWithMultipliedAlpha(127);
				Color32 color2 = city.Theme.WaterColor.InternalColor.NightColor.CloneWithMultipliedAlpha(127);
				obstacleDefinition.OverrideColor = new CircadianColor(color, color2);
				obstacleDefinition.HasOverrideColor = true;
				obstacleDefinition.CornerRadius = -1f;
				obstacleDefinition.FixInPreview = false;
				obstacleDefinition.BodyGeo = fpath.Fill(FFillType.Concave, null, true);
				list.Add(obstacleDefinition);
			}
		}
		return list;
	}

	// Token: 0x040006F1 RID: 1777
	private CityDefinition city;

	// Token: 0x040006F2 RID: 1778
	private FGeo bodyGeo;

	// Token: 0x040006F3 RID: 1779
	private FGeo edgeGeo;

	// Token: 0x040006F4 RID: 1780
	private bool hasOverrideOutlineColor;
}
