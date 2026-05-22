using System;
using System.IO;

// Token: 0x020000AE RID: 174
public class LinkStopArchive
{
	// Token: 0x170000F0 RID: 240
	// (get) Token: 0x06000558 RID: 1368 RVA: 0x00015EFC File Offset: 0x000140FC
	// (set) Token: 0x06000559 RID: 1369 RVA: 0x00015F04 File Offset: 0x00014104
	public int StationId { get; set; }

	// Token: 0x170000F1 RID: 241
	// (get) Token: 0x0600055A RID: 1370 RVA: 0x00015F0D File Offset: 0x0001410D
	// (set) Token: 0x0600055B RID: 1371 RVA: 0x00015F15 File Offset: 0x00014115
	public LinkStopConfiguration Configuration { get; set; }

	// Token: 0x170000F2 RID: 242
	// (get) Token: 0x0600055C RID: 1372 RVA: 0x00015F1E File Offset: 0x0001411E
	// (set) Token: 0x0600055D RID: 1373 RVA: 0x00015F26 File Offset: 0x00014126
	public int ConnectedLinkId { get; set; }

	// Token: 0x0600055E RID: 1374 RVA: 0x00015F2F File Offset: 0x0001412F
	public LinkStopArchive()
	{
		this.ConnectedLinkId = -1;
	}

	// Token: 0x0600055F RID: 1375 RVA: 0x00015F3E File Offset: 0x0001413E
	public override bool Equals(object obj)
	{
		return obj != null && obj is LinkStopArchive && this.Equals(obj as LinkStopArchive);
	}

	// Token: 0x06000560 RID: 1376 RVA: 0x00015F5C File Offset: 0x0001415C
	public bool Equals(LinkStopArchive obj)
	{
		return obj != null && this.StationId == obj.StationId && this.ConnectedLinkId == obj.ConnectedLinkId && this.Configuration.Direction == obj.Configuration.Direction && this.Configuration.Platform == obj.Configuration.Platform;
	}

	// Token: 0x06000561 RID: 1377 RVA: 0x00015FCC File Offset: 0x000141CC
	public override int GetHashCode()
	{
		return this.StationId.GetHashCode() ^ this.Configuration.GetHashCode() ^ this.ConnectedLinkId.GetHashCode();
	}

	// Token: 0x06000562 RID: 1378 RVA: 0x0001600B File Offset: 0x0001420B
	public static bool operator ==(LinkStopArchive x, LinkStopArchive y)
	{
		return x.Equals(y);
	}

	// Token: 0x06000563 RID: 1379 RVA: 0x00016014 File Offset: 0x00014214
	public static bool operator !=(LinkStopArchive x, LinkStopArchive y)
	{
		return !x.Equals(y);
	}

	// Token: 0x06000564 RID: 1380 RVA: 0x00016020 File Offset: 0x00014220
	public bool ToStream(BinaryWriter writer)
	{
		writer.Write(this.StationId);
		writer.Write((int)this.Configuration.Direction);
		writer.Write(this.Configuration.Platform);
		writer.Write(this.ConnectedLinkId);
		return true;
	}

	// Token: 0x06000565 RID: 1381 RVA: 0x0001606E File Offset: 0x0001426E
	public static LinkStopArchive FromStream(BinaryReader reader)
	{
		return new LinkStopArchive
		{
			StationId = reader.ReadInt32(),
			Configuration = new LinkStopConfiguration((CardinalDirection)reader.ReadInt32(), reader.ReadInt32()),
			ConnectedLinkId = reader.ReadInt32()
		};
	}
}
