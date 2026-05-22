using System;
using System.Collections.Generic;
using System.IO;
using Metro;
using UnityEngine;

// Token: 0x020000FC RID: 252
public class CityAreaDefinition
{
	// Token: 0x0600096D RID: 2413 RVA: 0x000385B8 File Offset: 0x000367B8
	public CityAreaDefinition(int index = -1)
	{
		this.index = index;
		this.boundingBox = Rect.MinMaxRect(float.MaxValue, float.MaxValue, float.MinValue, float.MinValue);
	}

	// Token: 0x1700022C RID: 556
	// (get) Token: 0x0600096E RID: 2414 RVA: 0x00038612 File Offset: 0x00036812
	public Vector2[] Grid
	{
		get
		{
			return this.grid;
		}
	}

	// Token: 0x0600096F RID: 2415 RVA: 0x0003861C File Offset: 0x0003681C
	public bool Contains(Vector2 point)
	{
		if (!this.boundingBox.Contains(point))
		{
			return false;
		}
		for (int i = 0; i < this.triangles.Count; i++)
		{
			if (this.triangles[i].Contains(point))
			{
				return true;
			}
		}
		return false;
	}

	// Token: 0x06000970 RID: 2416 RVA: 0x00038668 File Offset: 0x00036868
	public float SquaredDistanceToPoint(Vector2 point)
	{
		float num = float.MaxValue;
		for (int i = 0; i < this.triangles.Count; i++)
		{
			float num2 = this.triangles[i].SquaredDistanceToPoint(point);
			num = Mathf.Min(num, num2);
		}
		return num;
	}

	// Token: 0x1700022D RID: 557
	// (get) Token: 0x06000971 RID: 2417 RVA: 0x000386AD File Offset: 0x000368AD
	// (set) Token: 0x06000972 RID: 2418 RVA: 0x000386B5 File Offset: 0x000368B5
	public int Index
	{
		get
		{
			return this.index;
		}
		set
		{
			this.index = value;
		}
	}

	// Token: 0x1700022E RID: 558
	// (get) Token: 0x06000973 RID: 2419 RVA: 0x000386BE File Offset: 0x000368BE
	public float Density
	{
		get
		{
			return this.density;
		}
	}

	// Token: 0x1700022F RID: 559
	// (get) Token: 0x06000974 RID: 2420 RVA: 0x000386C6 File Offset: 0x000368C6
	public Rect BoundingBox
	{
		get
		{
			return this.boundingBox;
		}
	}

	// Token: 0x06000975 RID: 2421 RVA: 0x000386D0 File Offset: 0x000368D0
	public float StationSpawnWeight(StationType type, int day)
	{
		foreach (StationSpawnDefinition stationSpawnDefinition in this.stationSpawns)
		{
			if ((stationSpawnDefinition.Type & type) != StationType.NONE && (stationSpawnDefinition.ActiveDay == -1 || stationSpawnDefinition.ActiveDay <= day))
			{
				return stationSpawnDefinition.Weight;
			}
		}
		return 0f;
	}

	// Token: 0x06000976 RID: 2422 RVA: 0x00038748 File Offset: 0x00036948
	public int MaxStationsOfType(StationType type, int day)
	{
		foreach (StationSpawnDefinition stationSpawnDefinition in this.stationSpawns)
		{
			if ((stationSpawnDefinition.Type & type) != StationType.NONE && (stationSpawnDefinition.ActiveDay == -1 || stationSpawnDefinition.ActiveDay <= day))
			{
				return stationSpawnDefinition.Maximum;
			}
		}
		return 0;
	}

	// Token: 0x06000977 RID: 2423 RVA: 0x000387BC File Offset: 0x000369BC
	public bool ToStream(BinaryWriter writer)
	{
		writer.Write(this.index);
		writer.Write(this.boundingBox.x);
		writer.Write(this.boundingBox.y);
		writer.Write(this.boundingBox.width);
		writer.Write(this.boundingBox.height);
		writer.Write(this.density);
		writer.Write(this.stationSpawns.Count);
		for (int i = 0; i < this.stationSpawns.Count; i++)
		{
			this.stationSpawns[i].ToStream(writer);
		}
		writer.Write(this.triangles.Count);
		for (int j = 0; j < this.triangles.Count; j++)
		{
			this.triangles[j].ToStream(writer);
		}
		writer.Write(this.grid.Length);
		for (int k = 0; k < this.grid.Length; k++)
		{
			writer.Write(this.grid[k].x);
			writer.Write(this.grid[k].y);
		}
		return true;
	}

	// Token: 0x06000978 RID: 2424 RVA: 0x000388EC File Offset: 0x00036AEC
	public static CityAreaDefinition FromStream(BinaryReader reader)
	{
		CityAreaDefinition cityAreaDefinition = new CityAreaDefinition(reader.ReadInt32());
		cityAreaDefinition.boundingBox = new Rect(reader.ReadSingle(), reader.ReadSingle(), reader.ReadSingle(), reader.ReadSingle());
		cityAreaDefinition.density = reader.ReadSingle();
		int num = reader.ReadInt32();
		for (int i = 0; i < num; i++)
		{
			cityAreaDefinition.stationSpawns.Add(StationSpawnDefinition.FromStream(reader));
		}
		int num2 = reader.ReadInt32();
		for (int j = 0; j < num2; j++)
		{
			cityAreaDefinition.triangles.Add(Triangle.FromStream(reader));
		}
		int num3 = reader.ReadInt32();
		cityAreaDefinition.grid = new Vector2[num3];
		for (int k = 0; k < num3; k++)
		{
			cityAreaDefinition.grid[k].x = reader.ReadSingle();
			cityAreaDefinition.grid[k].y = reader.ReadSingle();
		}
		return cityAreaDefinition;
	}

	// Token: 0x06000979 RID: 2425 RVA: 0x000389D8 File Offset: 0x00036BD8
	public static CityAreaDefinition FromJSON(JSON.Dictionary jsonDictionary)
	{
		if (jsonDictionary == null)
		{
			return null;
		}
		CityAreaDefinition cityAreaDefinition = new CityAreaDefinition(-1);
		List<Vector2> list = new List<Vector2>();
		JSON.Array array = jsonDictionary.GetArray("paths");
		if (array != null)
		{
			for (int i = 0; i < array.Count; i++)
			{
				FPath fpath = CityAreaDefinition.LoadPath(array.GetDictionary(i));
				cityAreaDefinition.AddPath(list, fpath);
			}
		}
		else
		{
			FPath fpath2 = CityAreaDefinition.LoadPath(jsonDictionary);
			cityAreaDefinition.AddPath(list, fpath2);
		}
		cityAreaDefinition.grid = new Vector2[list.Count];
		for (int j = 0; j < list.Count; j++)
		{
			cityAreaDefinition.grid[j] = list[j];
		}
		if (jsonDictionary.ContainsKey("density"))
		{
			cityAreaDefinition.density = 1f / jsonDictionary.GetFloat("density", 0f);
		}
		JSON.Array array2 = jsonDictionary.GetArray("stationSpawns");
		if (array2 != null)
		{
			for (int k = 0; k < array2.Count; k++)
			{
				StationSpawnDefinition stationSpawnDefinition = StationSpawnDefinition.FromJSON(array2.GetDictionary(k));
				cityAreaDefinition.AddStationSpawn(stationSpawnDefinition);
			}
		}
		return cityAreaDefinition;
	}

	// Token: 0x0600097A RID: 2426 RVA: 0x00038AEC File Offset: 0x00036CEC
	public static CityAreaDefinition FromUGC(JSON.Dictionary jsonDictionary)
	{
		if (jsonDictionary == null)
		{
			return null;
		}
		CityAreaDefinition cityAreaDefinition = new CityAreaDefinition(-1);
		bool flag = false;
		List<Vector2> list = new List<Vector2>();
		JSON.Array array = jsonDictionary.GetArray("paths");
		if (array != null)
		{
			for (int i = 0; i < array.Count; i++)
			{
				FPath fpath = CityAreaDefinition.LoadPathUGC(array.GetDictionary(i));
				if (fpath != null)
				{
					cityAreaDefinition.AddPath(list, fpath);
					flag = true;
				}
			}
		}
		else
		{
			FPath fpath2 = CityAreaDefinition.LoadPathUGC(jsonDictionary);
			if (fpath2 != null)
			{
				cityAreaDefinition.AddPath(list, fpath2);
				flag = true;
			}
		}
		if (!flag)
		{
			return null;
		}
		cityAreaDefinition.grid = new Vector2[list.Count];
		for (int j = 0; j < list.Count; j++)
		{
			cityAreaDefinition.grid[j] = list[j];
		}
		if (jsonDictionary.ContainsKey("density"))
		{
			float num = jsonDictionary.GetFloat("density", 1f);
			if (num <= 0f)
			{
				global::Metro.Debug.Log("CityAreaDefinition.FromUGC: City area density may not be less than or equal to 0.");
				num = 1f;
			}
			cityAreaDefinition.density = 1f / num;
		}
		cityAreaDefinition.CountSpecialsTogether = jsonDictionary.GetBool("countSpecialsTogether") || jsonDictionary.GetBool("CountSpecialsTogether");
		JSON.Array array2 = jsonDictionary.GetArray("stationSpawns");
		if (array2 != null)
		{
			for (int k = 0; k < array2.Count; k++)
			{
				JSON.Dictionary dictionary = array2.GetDictionary(k);
				if (dictionary != null)
				{
					StationSpawnDefinition stationSpawnDefinition = StationSpawnDefinition.FromUGC(dictionary);
					cityAreaDefinition.AddStationSpawn(stationSpawnDefinition);
				}
			}
			if (cityAreaDefinition.stationSpawns.Count < 1)
			{
				global::Metro.Debug.Log("CityAreaDefinition.FromUGC: Failed to load any valid station spawns. Stations will not spawn in this area.");
			}
			return cityAreaDefinition;
		}
		global::Metro.Debug.Log("CityAreaDefinition.FromUGC: Failed to load city area \"stationSpawns\" array.");
		return null;
	}

	// Token: 0x0600097B RID: 2427 RVA: 0x00038C84 File Offset: 0x00036E84
	private static FPath LoadPath(JSON.Dictionary pathDictionary)
	{
		JSON.Array array = pathDictionary.GetArray("points");
		FPath fpath = new FPath(array.Count, true);
		for (int i = 0; i < array.Count; i++)
		{
			JSON.Array array2 = array.GetArray(i);
			fpath.SetPoint(i, new Vector2(array2.GetFloat(0), array2.GetFloat(1)));
		}
		return fpath;
	}

	// Token: 0x0600097C RID: 2428 RVA: 0x00038CE0 File Offset: 0x00036EE0
	private static FPath LoadPathUGC(JSON.Dictionary pathDictionary)
	{
		JSON.Array array = pathDictionary.GetArray("points");
		if (array == null)
		{
			global::Metro.Debug.Log("CityAreaDefinition.LoadPathUGC: Failed to find \"points\" array in a city area.");
			return null;
		}
		FPath fpath = new FPath(array.Count, true);
		int num = 0;
		for (int i = 0; i < array.Count; i++)
		{
			JSON.Array array2 = array.GetArray(i);
			JSON.Array array3 = array.GetArray((i + 1) % array.Count);
			if (array2 == null || array2.Count < 2 || array3 == null || array3.Count < 2)
			{
				global::Metro.Debug.Log("CityAreaDefinition.LoadPathUGC: City area path has an invalid point array. Each entry in a \"points\" array must be an array with two floats, corresponding to the x and y coordinates.");
				return null;
			}
			if (!Mathf.Approximately(array2.GetFloat(0), array3.GetFloat(0)) || !Mathf.Approximately(array2.GetFloat(1), array3.GetFloat(1)))
			{
				fpath.SetPoint(num, new Vector2(array2.GetFloat(0), array2.GetFloat(1)));
				num++;
			}
		}
		if (num < 3)
		{
			global::Metro.Debug.Log("CityAreaDefinition.LoadPathUGC: City area path needs at least three valid points");
			return null;
		}
		return fpath;
	}

	// Token: 0x0600097D RID: 2429 RVA: 0x00038DD4 File Offset: 0x00036FD4
	private bool AddPath(List<Vector2> grid, FPath path)
	{
		List<Triangle> list = path.Triangulate();
		if (list == null)
		{
			return false;
		}
		this.triangles.AddRange(list);
		Rect rect = new Rect(float.MaxValue, float.MaxValue, float.MinValue, float.MinValue);
		for (int i = 0; i < list.Count; i++)
		{
			Triangle triangle = list[i];
			for (int j = 0; j < 3; j++)
			{
				rect.xMin = Mathf.Min(rect.xMin, triangle.GetPoint(j).x);
				rect.xMax = Mathf.Max(rect.xMax, triangle.GetPoint(j).x);
				rect.yMin = Mathf.Min(rect.yMin, triangle.GetPoint(j).y);
				rect.yMax = Mathf.Max(rect.yMax, triangle.GetPoint(j).y);
			}
		}
		this.boundingBox.xMin = Mathf.Min(this.boundingBox.xMin, rect.xMin);
		this.boundingBox.xMax = Mathf.Max(this.boundingBox.xMax, rect.xMax);
		this.boundingBox.yMin = Mathf.Min(this.boundingBox.yMin, rect.yMin);
		this.boundingBox.yMax = Mathf.Max(this.boundingBox.yMax, rect.yMax);
		int num = Mathf.CeilToInt(rect.xMin / 50f);
		int num2 = Mathf.CeilToInt(rect.yMin / 50f);
		int num3 = Mathf.FloorToInt(rect.xMax / 50f);
		int num4 = Mathf.FloorToInt(rect.yMax / 50f);
		for (int k = num2; k <= num4; k++)
		{
			for (int l = num; l <= num3; l++)
			{
				Vector2 vector = new Vector2((float)l * 50f, (float)k * 50f);
				if (this.Contains(vector) && !grid.Contains(vector))
				{
					grid.Add(vector);
				}
			}
		}
		return true;
	}

	// Token: 0x0600097E RID: 2430 RVA: 0x00038FFD File Offset: 0x000371FD
	private bool AddStationSpawn(StationSpawnDefinition stationSpawn)
	{
		this.stationSpawns.Add(stationSpawn);
		return true;
	}

	// Token: 0x04000569 RID: 1385
	private int index;

	// Token: 0x0400056A RID: 1386
	private Rect boundingBox;

	// Token: 0x0400056B RID: 1387
	private float density = 1f;

	// Token: 0x0400056C RID: 1388
	private List<StationSpawnDefinition> stationSpawns = new List<StationSpawnDefinition>();

	// Token: 0x0400056D RID: 1389
	private List<Triangle> triangles = new List<Triangle>();

	// Token: 0x0400056E RID: 1390
	private Vector2[] grid;

	// Token: 0x0400056F RID: 1391
	public bool CountSpecialsTogether;
}
