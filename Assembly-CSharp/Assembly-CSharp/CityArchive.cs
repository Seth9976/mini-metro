using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

// Token: 0x020000A8 RID: 168
public class CityArchive
{
	// Token: 0x060004E2 RID: 1250 RVA: 0x00014F9F File Offset: 0x0001319F
	public CityArchive(CityDefinition definition)
	{
		this.definition = definition;
	}

	// Token: 0x170000C2 RID: 194
	// (get) Token: 0x060004E3 RID: 1251 RVA: 0x00014FC4 File Offset: 0x000131C4
	public CityDefinition Definition
	{
		get
		{
			return this.definition;
		}
	}

	// Token: 0x170000C3 RID: 195
	// (get) Token: 0x060004E4 RID: 1252 RVA: 0x00014FCC File Offset: 0x000131CC
	// (set) Token: 0x060004E5 RID: 1253 RVA: 0x00014FD4 File Offset: 0x000131D4
	public CityPlannerArchive Planner
	{
		get
		{
			return this.planner;
		}
		set
		{
			this.planner = value;
		}
	}

	// Token: 0x170000C4 RID: 196
	// (get) Token: 0x060004E6 RID: 1254 RVA: 0x00014FDD File Offset: 0x000131DD
	// (set) Token: 0x060004E7 RID: 1255 RVA: 0x00014FE5 File Offset: 0x000131E5
	public float Time { get; set; }

	// Token: 0x170000C5 RID: 197
	// (get) Token: 0x060004E8 RID: 1256 RVA: 0x00014FEE File Offset: 0x000131EE
	// (set) Token: 0x060004E9 RID: 1257 RVA: 0x00014FF6 File Offset: 0x000131F6
	public Vector2 Origin { get; set; }

	// Token: 0x170000C6 RID: 198
	// (get) Token: 0x060004EA RID: 1258 RVA: 0x00014FFF File Offset: 0x000131FF
	// (set) Token: 0x060004EB RID: 1259 RVA: 0x00015007 File Offset: 0x00013207
	public Vector2 CityCentre { get; set; }

	// Token: 0x170000C7 RID: 199
	// (get) Token: 0x060004EC RID: 1260 RVA: 0x00015010 File Offset: 0x00013210
	// (set) Token: 0x060004ED RID: 1261 RVA: 0x00015018 File Offset: 0x00013218
	public int TripCount { get; set; }

	// Token: 0x060004EE RID: 1262 RVA: 0x00015021 File Offset: 0x00013221
	public void AddStation(StationArchive station)
	{
		this.stations.Add(station);
	}

	// Token: 0x060004EF RID: 1263 RVA: 0x0001502F File Offset: 0x0001322F
	public StationArchive GetStation(int index)
	{
		return this.stations[index];
	}

	// Token: 0x170000C8 RID: 200
	// (get) Token: 0x060004F0 RID: 1264 RVA: 0x0001503D File Offset: 0x0001323D
	public int StationCount
	{
		get
		{
			return this.stations.Count;
		}
	}

	// Token: 0x060004F1 RID: 1265 RVA: 0x0001504A File Offset: 0x0001324A
	public void AddLine(LineArchive line)
	{
		this.lines.Add(line);
	}

	// Token: 0x060004F2 RID: 1266 RVA: 0x00015058 File Offset: 0x00013258
	public LineArchive GetLine(int index)
	{
		return this.lines[index];
	}

	// Token: 0x170000C9 RID: 201
	// (get) Token: 0x060004F3 RID: 1267 RVA: 0x00015066 File Offset: 0x00013266
	public int LineCount
	{
		get
		{
			return this.lines.Count;
		}
	}

	// Token: 0x060004F4 RID: 1268 RVA: 0x00015074 File Offset: 0x00013274
	public bool ToStream(BinaryWriter writer)
	{
		writer.Write(this.definition.Id);
		this.planner.ToStream(writer);
		writer.Write(this.Time);
		writer.Write(this.Origin.x);
		writer.Write(this.Origin.y);
		writer.Write(this.CityCentre.x);
		writer.Write(this.CityCentre.y);
		writer.Write(this.TripCount);
		writer.Write(this.stations.Count);
		for (int i = 0; i < this.stations.Count; i++)
		{
			this.stations[i].ToStream(writer);
		}
		writer.Write(this.lines.Count);
		for (int j = 0; j < this.lines.Count; j++)
		{
			this.lines[j].ToStream(writer);
		}
		return true;
	}

	// Token: 0x060004F5 RID: 1269 RVA: 0x00015170 File Offset: 0x00013370
	public static CityArchive FromStream(BinaryReader reader)
	{
		string text = reader.ReadString();
		CityArchive cityArchive = new CityArchive(CityDatabase.Instance[text]);
		cityArchive.Planner = CityPlannerArchive.FromStream(reader);
		cityArchive.Time = reader.ReadSingle();
		cityArchive.Origin = new Vector2(reader.ReadSingle(), reader.ReadSingle());
		cityArchive.CityCentre = new Vector2(reader.ReadSingle(), reader.ReadSingle());
		cityArchive.TripCount = reader.ReadInt32();
		int num = reader.ReadInt32();
		cityArchive.stations = new List<StationArchive>(num);
		for (int i = 0; i < num; i++)
		{
			cityArchive.stations.Add(StationArchive.FromStream(reader));
		}
		int num2 = reader.ReadInt32();
		cityArchive.lines = new List<LineArchive>(num2);
		for (int j = 0; j < num2; j++)
		{
			cityArchive.lines.Add(LineArchive.FromStream(reader));
		}
		return cityArchive;
	}

	// Token: 0x040002BD RID: 701
	private CityDefinition definition;

	// Token: 0x040002BE RID: 702
	private CityPlannerArchive planner;

	// Token: 0x040002BF RID: 703
	private List<StationArchive> stations = new List<StationArchive>();

	// Token: 0x040002C0 RID: 704
	private List<LineArchive> lines = new List<LineArchive>();
}
