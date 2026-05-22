using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using UnityEngine;

// Token: 0x020000FB RID: 251
public class CityArea
{
	// Token: 0x06000958 RID: 2392 RVA: 0x00037FFC File Offset: 0x000361FC
	public CityArea(CityAreaDefinition definition, float dmzRadius, int capacity = -1)
	{
		this.definition = definition;
		this.grid = definition.Grid;
		this.filteredGrid = new Vector2[this.grid.Length];
		this.dmzRadius = dmzRadius * this.definition.Density;
		this.StationCapacity = capacity;
	}

	// Token: 0x17000226 RID: 550
	// (get) Token: 0x06000959 RID: 2393 RVA: 0x00038071 File Offset: 0x00036271
	public CityAreaDefinition Definition
	{
		get
		{
			return this.definition;
		}
	}

	// Token: 0x0600095A RID: 2394 RVA: 0x00038079 File Offset: 0x00036279
	public void Reset()
	{
		this.stations.Clear();
		this.dmzCount = 0;
	}

	// Token: 0x0600095B RID: 2395 RVA: 0x0003808D File Offset: 0x0003628D
	public float StationSpawnWeight(StationType type, int day)
	{
		return this.definition.StationSpawnWeight(type, day);
	}

	// Token: 0x0600095C RID: 2396 RVA: 0x0003809C File Offset: 0x0003629C
	public Station CreateStation(City city, StationType type, int hour, bool tween)
	{
		Vector2 vector;
		if (this.filteredGridCount > 0)
		{
			int num = city.Game.Random.Range(0, this.filteredGridCount);
			vector = this.filteredGrid[num];
		}
		else
		{
			if (this.fallbackIndex < 0)
			{
				return null;
			}
			vector = this.grid[this.fallbackIndex];
		}
		Station station = city.AddStation(type, hour, vector, tween, -1, false);
		this.stations.Add(station);
		return station;
	}

	// Token: 0x0600095D RID: 2397 RVA: 0x00038114 File Offset: 0x00036314
	public Station ReplaceStation(City city, StationType type, int hour, bool tween)
	{
		Station station = null;
		List<Station> replaceableStations = this.GetReplaceableStations();
		if (replaceableStations.Count > 0)
		{
			float num = 0f;
			for (int i = 0; i < replaceableStations.Count; i++)
			{
				num += replaceableStations[i].Centrality;
			}
			float num2 = city.Game.Random.Range(num);
			for (int j = 0; j < replaceableStations.Count; j++)
			{
				num2 -= replaceableStations[j].Centrality;
				if (num2 <= 0f)
				{
					station = replaceableStations[j];
					break;
				}
			}
			if (station == null)
			{
				station = replaceableStations[replaceableStations.Count - 1];
			}
			station.ScheduleTypeChange(type, hour);
		}
		return station;
	}

	// Token: 0x0600095E RID: 2398 RVA: 0x000381C6 File Offset: 0x000363C6
	public void AddDMZ(Vector2 origin, StationType type = StationType.NONE)
	{
		this.dmzs[this.dmzCount] = origin;
		this.dmzCount++;
	}

	// Token: 0x0600095F RID: 2399 RVA: 0x000381E8 File Offset: 0x000363E8
	public void RemoveDMZ(Vector2 origin)
	{
		for (int i = this.dmzCount - 1; i >= 0; i--)
		{
			if (this.dmzs[i] == origin)
			{
				for (int j = i + 1; j < this.dmzCount; j++)
				{
					this.dmzs[j - 1] = this.dmzs[j];
				}
				this.dmzCount--;
				return;
			}
		}
	}

	// Token: 0x06000960 RID: 2400 RVA: 0x00038258 File Offset: 0x00036458
	public int FilterPositions(City city, bool inCentre, float time, bool generateFallback = false)
	{
		Rect rect = (inCentre ? city.GetCentrePlayableArea(time) : city.GetPlayableArea(time));
		Rect pauseArea = city.GetPauseArea(time);
		Rect clockArea = city.GetClockArea(time);
		float num = this.dmzRadius;
		if (inCentre)
		{
			num = Mathf.Min(rect.width, rect.height) * 0.6f;
		}
		GCHandle gchandle = GCHandle.Alloc(this.filteredGrid, GCHandleType.Pinned);
		GCHandle gchandle2 = GCHandle.Alloc(this.grid, GCHandleType.Pinned);
		GCHandle gchandle3 = GCHandle.Alloc(this.dmzs, GCHandleType.Pinned);
		NativeExtensions.filterPositions(gchandle.AddrOfPinnedObject(), out this.filteredGridCount, out this.fallbackIndex, out this.fallbackDistance, gchandle2.AddrOfPinnedObject(), this.grid.Length, gchandle3.AddrOfPinnedObject(), this.dmzCount, num, inCentre, generateFallback, rect.x, rect.y, rect.width, rect.height, pauseArea.x, pauseArea.y, pauseArea.width, pauseArea.height, clockArea.x, clockArea.y, clockArea.width, clockArea.height);
		gchandle.Free();
		gchandle2.Free();
		gchandle3.Free();
		return this.filteredGridCount;
	}

	// Token: 0x17000227 RID: 551
	// (get) Token: 0x06000961 RID: 2401 RVA: 0x00038384 File Offset: 0x00036584
	public int FilteredPositionCount
	{
		get
		{
			return this.filteredGridCount;
		}
	}

	// Token: 0x06000962 RID: 2402 RVA: 0x0003838C File Offset: 0x0003658C
	public List<Station> GetReplaceableStations()
	{
		List<Station> list = new List<Station>();
		foreach (StationType stationType in new List<StationType>(new StationType[]
		{
			StationType.CIRCLE,
			StationType.TRIANGLE,
			StationType.SQUARE
		}))
		{
			if ((stationType & StationType.REPLACEABLE) != StationType.NONE)
			{
				List<Station> stationsOfType = this.GetStationsOfType(stationType);
				if (stationsOfType.Count > 1)
				{
					list.AddRange(stationsOfType);
				}
			}
		}
		return list;
	}

	// Token: 0x06000963 RID: 2403 RVA: 0x0003840C File Offset: 0x0003660C
	public int GetNumStationsOfType(StationType type)
	{
		int num = 0;
		foreach (Station station in this.stations)
		{
			if ((station.Type & type) != StationType.NONE)
			{
				num++;
			}
			else if (this.definition.CountSpecialsTogether && (station.Type & StationType.SPECIAL) != StationType.NONE && (StationType.SPECIAL & type) != StationType.NONE)
			{
				num++;
			}
		}
		return num;
	}

	// Token: 0x06000964 RID: 2404 RVA: 0x00038494 File Offset: 0x00036694
	public List<Station> GetStationsOfType(StationType type)
	{
		List<Station> list = new List<Station>();
		foreach (Station station in this.stations)
		{
			if ((station.Type & type) != StationType.NONE)
			{
				list.Add(station);
			}
		}
		return list;
	}

	// Token: 0x06000965 RID: 2405 RVA: 0x000384F8 File Offset: 0x000366F8
	public bool CanSpawnStationOfType(StationType type, int day)
	{
		int num = this.definition.MaxStationsOfType(type, day);
		return num == -1 || this.GetNumStationsOfType(type) < num;
	}

	// Token: 0x06000966 RID: 2406 RVA: 0x00038523 File Offset: 0x00036723
	public bool NeverSpawnStationsOfType(StationType type, int day)
	{
		return this.definition.MaxStationsOfType(type, day) == 0;
	}

	// Token: 0x06000967 RID: 2407 RVA: 0x00038538 File Offset: 0x00036738
	public void ShowGrid()
	{
		for (int i = 0; i < this.grid.Length; i++)
		{
			Main.Instance.Scene.CityDebugView.SetSquare(this.grid[i], 5f, Color.red, -1);
		}
	}

	// Token: 0x17000228 RID: 552
	// (get) Token: 0x06000968 RID: 2408 RVA: 0x00038584 File Offset: 0x00036784
	public bool HasFallbackPosition
	{
		get
		{
			return this.fallbackIndex >= 0;
		}
	}

	// Token: 0x17000229 RID: 553
	// (get) Token: 0x06000969 RID: 2409 RVA: 0x00038592 File Offset: 0x00036792
	public float FallbackDistance
	{
		get
		{
			return this.fallbackDistance;
		}
	}

	// Token: 0x1700022A RID: 554
	// (get) Token: 0x0600096A RID: 2410 RVA: 0x0003859A File Offset: 0x0003679A
	// (set) Token: 0x0600096B RID: 2411 RVA: 0x000385A2 File Offset: 0x000367A2
	public int StationCapacity { get; set; }

	// Token: 0x1700022B RID: 555
	// (get) Token: 0x0600096C RID: 2412 RVA: 0x000385AB File Offset: 0x000367AB
	public int StationCount
	{
		get
		{
			return this.stations.Count;
		}
	}

	// Token: 0x0400055E RID: 1374
	private CityAreaDefinition definition;

	// Token: 0x0400055F RID: 1375
	private Vector2[] grid;

	// Token: 0x04000560 RID: 1376
	private Vector2[] filteredGrid;

	// Token: 0x04000561 RID: 1377
	private int filteredGridCount;

	// Token: 0x04000562 RID: 1378
	private int fallbackIndex = -1;

	// Token: 0x04000563 RID: 1379
	private float fallbackDistance;

	// Token: 0x04000564 RID: 1380
	private Vector2[] dmzs = new Vector2[256];

	// Token: 0x04000565 RID: 1381
	private int dmzCount;

	// Token: 0x04000566 RID: 1382
	private float dmzRadius;

	// Token: 0x04000567 RID: 1383
	private List<Station> stations = new List<Station>();
}
