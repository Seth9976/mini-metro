using System;
using System.Collections.Generic;
using System.IO;
using Metro;
using UnityEngine;

// Token: 0x020000AC RID: 172
public class GameArchive : IStorable
{
	// Token: 0x170000CC RID: 204
	// (get) Token: 0x06000501 RID: 1281 RVA: 0x000153D7 File Offset: 0x000135D7
	// (set) Token: 0x06000502 RID: 1282 RVA: 0x000153DF File Offset: 0x000135DF
	public string DeviceId { get; set; }

	// Token: 0x170000CD RID: 205
	// (get) Token: 0x06000503 RID: 1283 RVA: 0x000153E8 File Offset: 0x000135E8
	// (set) Token: 0x06000504 RID: 1284 RVA: 0x000153F0 File Offset: 0x000135F0
	public string DeviceModel { get; set; }

	// Token: 0x170000CE RID: 206
	// (get) Token: 0x06000505 RID: 1285 RVA: 0x000153F9 File Offset: 0x000135F9
	// (set) Token: 0x06000506 RID: 1286 RVA: 0x00015401 File Offset: 0x00013601
	public GameArchiveMotive Motive { get; set; }

	// Token: 0x170000CF RID: 207
	// (get) Token: 0x06000507 RID: 1287 RVA: 0x0001540A File Offset: 0x0001360A
	// (set) Token: 0x06000508 RID: 1288 RVA: 0x00015412 File Offset: 0x00013612
	public GameMode Mode { get; set; }

	// Token: 0x170000D0 RID: 208
	// (get) Token: 0x06000509 RID: 1289 RVA: 0x0001541B File Offset: 0x0001361B
	// (set) Token: 0x0600050A RID: 1290 RVA: 0x00015423 File Offset: 0x00013623
	public CityArchive City { get; set; }

	// Token: 0x170000D1 RID: 209
	// (get) Token: 0x0600050B RID: 1291 RVA: 0x0001542C File Offset: 0x0001362C
	// (set) Token: 0x0600050C RID: 1292 RVA: 0x00015434 File Offset: 0x00013634
	public int DailyChallengeExpiry { get; set; }

	// Token: 0x170000D2 RID: 210
	// (get) Token: 0x0600050D RID: 1293 RVA: 0x0001543D File Offset: 0x0001363D
	// (set) Token: 0x0600050E RID: 1294 RVA: 0x00015445 File Offset: 0x00013645
	public bool IsFirstDailyChallengeAttempt { get; set; }

	// Token: 0x170000D3 RID: 211
	// (get) Token: 0x0600050F RID: 1295 RVA: 0x0001544E File Offset: 0x0001364E
	// (set) Token: 0x06000510 RID: 1296 RVA: 0x00015456 File Offset: 0x00013656
	public MovieArchive Movie { get; set; }

	// Token: 0x170000D4 RID: 212
	// (get) Token: 0x06000511 RID: 1297 RVA: 0x0001545F File Offset: 0x0001365F
	// (set) Token: 0x06000512 RID: 1298 RVA: 0x00015467 File Offset: 0x00013667
	public int Score { get; set; }

	// Token: 0x170000D5 RID: 213
	// (get) Token: 0x06000513 RID: 1299 RVA: 0x00015470 File Offset: 0x00013670
	// (set) Token: 0x06000514 RID: 1300 RVA: 0x00015478 File Offset: 0x00013678
	public int PeakRollingScore { get; set; }

	// Token: 0x170000D6 RID: 214
	// (get) Token: 0x06000515 RID: 1301 RVA: 0x00015481 File Offset: 0x00013681
	// (set) Token: 0x06000516 RID: 1302 RVA: 0x00015489 File Offset: 0x00013689
	public List<float> TimedScores { get; set; }

	// Token: 0x170000D7 RID: 215
	// (get) Token: 0x06000517 RID: 1303 RVA: 0x00015492 File Offset: 0x00013692
	// (set) Token: 0x06000518 RID: 1304 RVA: 0x0001549A File Offset: 0x0001369A
	public int NextMilestone { get; set; }

	// Token: 0x170000D8 RID: 216
	// (get) Token: 0x06000519 RID: 1305 RVA: 0x000154A3 File Offset: 0x000136A3
	// (set) Token: 0x0600051A RID: 1306 RVA: 0x000154AB File Offset: 0x000136AB
	public int PendingAssetCount { get; set; }

	// Token: 0x170000D9 RID: 217
	// (get) Token: 0x0600051B RID: 1307 RVA: 0x000154B4 File Offset: 0x000136B4
	// (set) Token: 0x0600051C RID: 1308 RVA: 0x000154BC File Offset: 0x000136BC
	public int LastWeekAwardsProcessed { get; set; }

	// Token: 0x170000DA RID: 218
	// (get) Token: 0x0600051D RID: 1309 RVA: 0x000154C5 File Offset: 0x000136C5
	// (set) Token: 0x0600051E RID: 1310 RVA: 0x000154CD File Offset: 0x000136CD
	public string NextMapId { get; set; }

	// Token: 0x170000DB RID: 219
	// (get) Token: 0x0600051F RID: 1311 RVA: 0x000154D6 File Offset: 0x000136D6
	// (set) Token: 0x06000520 RID: 1312 RVA: 0x000154DE File Offset: 0x000136DE
	public bool ReachedEndZoom { get; set; }

	// Token: 0x170000DC RID: 220
	// (get) Token: 0x06000521 RID: 1313 RVA: 0x000154E7 File Offset: 0x000136E7
	// (set) Token: 0x06000522 RID: 1314 RVA: 0x000154EF File Offset: 0x000136EF
	public float ZoomStart { get; set; }

	// Token: 0x170000DD RID: 221
	// (get) Token: 0x06000523 RID: 1315 RVA: 0x000154F8 File Offset: 0x000136F8
	// (set) Token: 0x06000524 RID: 1316 RVA: 0x00015500 File Offset: 0x00013700
	public float ZoomEnd { get; set; }

	// Token: 0x170000DE RID: 222
	// (get) Token: 0x06000525 RID: 1317 RVA: 0x00015509 File Offset: 0x00013709
	// (set) Token: 0x06000526 RID: 1318 RVA: 0x00015511 File Offset: 0x00013711
	public float ZoomStartTime { get; set; }

	// Token: 0x170000DF RID: 223
	// (get) Token: 0x06000527 RID: 1319 RVA: 0x0001551A File Offset: 0x0001371A
	// (set) Token: 0x06000528 RID: 1320 RVA: 0x00015522 File Offset: 0x00013722
	public float ZoomEndTime { get; set; }

	// Token: 0x170000E0 RID: 224
	// (get) Token: 0x06000529 RID: 1321 RVA: 0x0001552B File Offset: 0x0001372B
	// (set) Token: 0x0600052A RID: 1322 RVA: 0x00015533 File Offset: 0x00013733
	public float ZoomEarlyCoefficient { get; set; }

	// Token: 0x170000E1 RID: 225
	// (get) Token: 0x0600052B RID: 1323 RVA: 0x0001553C File Offset: 0x0001373C
	// (set) Token: 0x0600052C RID: 1324 RVA: 0x00015544 File Offset: 0x00013744
	public float ZoomLateCoefficient { get; set; }

	// Token: 0x170000E2 RID: 226
	// (get) Token: 0x0600052D RID: 1325 RVA: 0x0001554D File Offset: 0x0001374D
	// (set) Token: 0x0600052E RID: 1326 RVA: 0x00015555 File Offset: 0x00013755
	public List<int> TotalAssets { get; set; }

	// Token: 0x170000E3 RID: 227
	// (get) Token: 0x0600052F RID: 1327 RVA: 0x0001555E File Offset: 0x0001375E
	// (set) Token: 0x06000530 RID: 1328 RVA: 0x00015566 File Offset: 0x00013766
	public StatisticsArchive StatisticsArchive { get; set; }

	// Token: 0x170000E4 RID: 228
	// (get) Token: 0x06000531 RID: 1329 RVA: 0x0001556F File Offset: 0x0001376F
	// (set) Token: 0x06000532 RID: 1330 RVA: 0x00015577 File Offset: 0x00013777
	public int[][] RestrictedAssetMinimum { get; set; }

	// Token: 0x170000E5 RID: 229
	// (get) Token: 0x06000533 RID: 1331 RVA: 0x00015580 File Offset: 0x00013780
	// (set) Token: 0x06000534 RID: 1332 RVA: 0x00015588 File Offset: 0x00013788
	public int[][] RestrictedAssetMaximum { get; set; }

	// Token: 0x170000E6 RID: 230
	// (get) Token: 0x06000535 RID: 1333 RVA: 0x00015591 File Offset: 0x00013791
	// (set) Token: 0x06000536 RID: 1334 RVA: 0x00015599 File Offset: 0x00013799
	public int HarmonyIndex { get; set; }

	// Token: 0x170000E7 RID: 231
	// (get) Token: 0x06000537 RID: 1335 RVA: 0x000155A2 File Offset: 0x000137A2
	// (set) Token: 0x06000538 RID: 1336 RVA: 0x000155AA File Offset: 0x000137AA
	public int BassIndex { get; set; }

	// Token: 0x170000E8 RID: 232
	// (get) Token: 0x06000539 RID: 1337 RVA: 0x000155B3 File Offset: 0x000137B3
	// (set) Token: 0x0600053A RID: 1338 RVA: 0x000155BB File Offset: 0x000137BB
	public string ActiveChallengeAchievementId { get; set; }

	// Token: 0x0600053B RID: 1339 RVA: 0x000155C4 File Offset: 0x000137C4
	public GameArchive()
	{
		this.HarmonyIndex = 0;
		this.BassIndex = 0;
		this.UtcTimestamp = DateTime.UtcNow;
		this.DeviceId = Device.Id;
		this.DeviceModel = SystemInfo.deviceModel;
		this.ActiveChallengeAchievementId = "";
	}

	// Token: 0x0600053C RID: 1340 RVA: 0x00015614 File Offset: 0x00013814
	public bool ToStream(BinaryWriter writer)
	{
		long position = writer.BaseStream.Position;
		writer.Write(21);
		long position2 = writer.BaseStream.Position;
		long num = 0L;
		writer.Write(num);
		writer.Write(this.UtcTimestamp.ToBinary().ToString());
		writer.Write(this.DeviceId);
		writer.Write(this.DeviceModel);
		writer.Write((int)this.Motive);
		writer.Write((int)this.Mode);
		writer.Write(this.DailyChallengeExpiry);
		writer.Write(this.IsFirstDailyChallengeAttempt);
		this.City.ToStream(writer);
		this.Movie.ToStream(writer);
		writer.Write(this.Score);
		writer.Write(this.PeakRollingScore);
		writer.Write(this.TimedScores.Count);
		for (int i = 0; i < this.TimedScores.Count; i++)
		{
			writer.Write(this.TimedScores[i]);
		}
		writer.Write(this.NextMilestone);
		writer.Write(this.PendingAssetCount);
		writer.Write(this.LastWeekAwardsProcessed);
		writer.Write(this.NextMapId);
		writer.Write(this.ReachedEndZoom);
		writer.Write(this.ZoomStart);
		writer.Write(this.ZoomEnd);
		writer.Write(this.ZoomStartTime);
		writer.Write(this.ZoomEndTime);
		writer.Write(this.ZoomEarlyCoefficient);
		writer.Write(this.ZoomLateCoefficient);
		writer.Write(this.TotalAssets.Count);
		for (int j = 0; j < this.TotalAssets.Count; j++)
		{
			writer.Write(this.TotalAssets[j]);
		}
		this.StatisticsArchive.ToStream(writer);
		GameArchive.WriteRestrictedAssetArray(writer, this.RestrictedAssetMinimum);
		GameArchive.WriteRestrictedAssetArray(writer, this.RestrictedAssetMaximum);
		writer.Write(this.HarmonyIndex);
		writer.Write(this.BassIndex);
		writer.Write(this.ActiveChallengeAchievementId);
		long position3 = writer.BaseStream.Position;
		num = position3 - position;
		writer.Seek((int)position2, SeekOrigin.Begin);
		writer.Write(num);
		writer.Seek((int)position3, SeekOrigin.Begin);
		return true;
	}

	// Token: 0x0600053D RID: 1341 RVA: 0x00015858 File Offset: 0x00013A58
	public static GameArchive FromStream(BinaryReader reader)
	{
		try
		{
			long position = reader.BaseStream.Position;
			int num = reader.ReadInt32();
			if (num < 20)
			{
				global::Metro.Debug.Log("GameArchive: Expected at least version {0}, found {1}.", new object[] { 20, num });
				return null;
			}
			long num2 = reader.ReadInt64();
			GameArchive gameArchive = new GameArchive();
			string text = reader.ReadString();
			long num3;
			if (string.IsNullOrEmpty(text) || !long.TryParse(text, out num3))
			{
				global::Metro.Debug.LogWarning("GameArchive: Unable to parse timestamp {0} as binary timestamp.", new object[] { text });
				return null;
			}
			gameArchive.UtcTimestamp = DateTime.FromBinary(num3);
			gameArchive.DeviceId = reader.ReadString();
			gameArchive.DeviceModel = reader.ReadString();
			gameArchive.Motive = (GameArchiveMotive)reader.ReadInt32();
			gameArchive.Mode = (GameMode)reader.ReadInt32();
			gameArchive.DailyChallengeExpiry = reader.ReadInt32();
			gameArchive.IsFirstDailyChallengeAttempt = reader.ReadBoolean();
			gameArchive.City = CityArchive.FromStream(reader);
			gameArchive.Movie = MovieArchive.FromStream(reader);
			gameArchive.Score = reader.ReadInt32();
			gameArchive.PeakRollingScore = reader.ReadInt32();
			int num4 = reader.ReadInt32();
			gameArchive.TimedScores = new List<float>(num4);
			for (int i = 0; i < num4; i++)
			{
				gameArchive.TimedScores.Add(reader.ReadSingle());
			}
			gameArchive.NextMilestone = reader.ReadInt32();
			gameArchive.PendingAssetCount = reader.ReadInt32();
			if (num >= 21)
			{
				gameArchive.LastWeekAwardsProcessed = reader.ReadInt32();
			}
			gameArchive.NextMapId = reader.ReadString();
			gameArchive.ReachedEndZoom = reader.ReadBoolean();
			gameArchive.ZoomStart = reader.ReadSingle();
			gameArchive.ZoomEnd = reader.ReadSingle();
			gameArchive.ZoomStartTime = reader.ReadSingle();
			gameArchive.ZoomEndTime = reader.ReadSingle();
			gameArchive.ZoomEarlyCoefficient = reader.ReadSingle();
			gameArchive.ZoomLateCoefficient = reader.ReadSingle();
			int num5 = reader.ReadInt32();
			gameArchive.TotalAssets = new List<int>(num5);
			for (int j = 0; j < num5; j++)
			{
				gameArchive.TotalAssets.Add(reader.ReadInt32());
			}
			gameArchive.StatisticsArchive = StatisticsArchive.FromStream(reader);
			gameArchive.RestrictedAssetMinimum = GameArchive.ReadRestrictedAssetArray(reader);
			gameArchive.RestrictedAssetMaximum = GameArchive.ReadRestrictedAssetArray(reader);
			gameArchive.HarmonyIndex = reader.ReadInt32();
			gameArchive.BassIndex = reader.ReadInt32();
			gameArchive.ActiveChallengeAchievementId = reader.ReadString();
			long num6 = reader.BaseStream.Position - position;
			if (num6 != num2)
			{
				global::Metro.Debug.Log("GameArchive: Expected {0} bytes, read {1}.", new object[] { num2, num6 });
				return null;
			}
			return gameArchive;
		}
		catch (Exception ex)
		{
			global::Metro.Debug.Log("GameArchive: Failed to load.");
			global::Metro.Debug.Log(ex.ToString());
		}
		return null;
	}

	// Token: 0x0600053E RID: 1342 RVA: 0x00015B2C File Offset: 0x00013D2C
	private static void WriteRestrictedAssetArray(BinaryWriter writer, int[][] restrictedAssetCount)
	{
		for (int i = 0; i < 7; i++)
		{
			for (int j = 0; j < 5; j++)
			{
				writer.Write(restrictedAssetCount[i][j]);
			}
		}
	}

	// Token: 0x0600053F RID: 1343 RVA: 0x00015B5C File Offset: 0x00013D5C
	private static int[][] ReadRestrictedAssetArray(BinaryReader reader)
	{
		int[][] array = new int[7][];
		for (int i = 0; i < 7; i++)
		{
			array[i] = new int[5];
			for (int j = 0; j < 5; j++)
			{
				array[i][j] = reader.ReadInt32();
			}
		}
		return array;
	}

	// Token: 0x170000E9 RID: 233
	// (get) Token: 0x06000540 RID: 1344 RVA: 0x00015B9D File Offset: 0x00013D9D
	// (set) Token: 0x06000541 RID: 1345 RVA: 0x00015BA5 File Offset: 0x00013DA5
	public DateTime UtcTimestamp { get; set; }

	// Token: 0x170000EA RID: 234
	// (get) Token: 0x06000542 RID: 1346 RVA: 0x00015BAE File Offset: 0x00013DAE
	// (set) Token: 0x06000543 RID: 1347 RVA: 0x00015BB6 File Offset: 0x00013DB6
	public bool IsAuthoritative { get; set; }

	// Token: 0x040002EB RID: 747
	private const int OldestSupportedVersion = 20;

	// Token: 0x040002EC RID: 748
	private const int Version = 21;
}
