using System;
using System.IO;

// Token: 0x0200030A RID: 778
public class LinkArchive
{
	// Token: 0x17000816 RID: 2070
	// (get) Token: 0x06002089 RID: 8329 RVA: 0x000D47F2 File Offset: 0x000D29F2
	// (set) Token: 0x0600208A RID: 8330 RVA: 0x000D47FA File Offset: 0x000D29FA
	public int Id { get; set; }

	// Token: 0x17000817 RID: 2071
	// (get) Token: 0x0600208B RID: 8331 RVA: 0x000D4803 File Offset: 0x000D2A03
	// (set) Token: 0x0600208C RID: 8332 RVA: 0x000D480B File Offset: 0x000D2A0B
	public LinkState State { get; set; }

	// Token: 0x17000818 RID: 2072
	// (get) Token: 0x0600208D RID: 8333 RVA: 0x000D4814 File Offset: 0x000D2A14
	// (set) Token: 0x0600208E RID: 8334 RVA: 0x000D481C File Offset: 0x000D2A1C
	public LinkType Type { get; set; }

	// Token: 0x17000819 RID: 2073
	// (get) Token: 0x0600208F RID: 8335 RVA: 0x000D4825 File Offset: 0x000D2A25
	// (set) Token: 0x06002090 RID: 8336 RVA: 0x000D482D File Offset: 0x000D2A2D
	public bool HasCrossing { get; set; }

	// Token: 0x06002092 RID: 8338 RVA: 0x000D484A File Offset: 0x000D2A4A
	public void SetStop(int index, LinkStopArchive stop)
	{
		this.stops[index] = stop;
	}

	// Token: 0x06002093 RID: 8339 RVA: 0x000D4855 File Offset: 0x000D2A55
	public LinkStopArchive GetStop(int index)
	{
		return this.stops[index];
	}

	// Token: 0x06002094 RID: 8340 RVA: 0x000D485F File Offset: 0x000D2A5F
	public override bool Equals(object obj)
	{
		return obj != null && obj is LinkArchive && this.Equals(obj as LinkArchive);
	}

	// Token: 0x06002095 RID: 8341 RVA: 0x000D487C File Offset: 0x000D2A7C
	public bool Equals(LinkArchive obj)
	{
		return obj != null && this.Id == obj.Id && this.State == obj.State && this.HasCrossing == obj.HasCrossing && this.Type == obj.Type && !(this.stops[0] != obj.stops[0]) && !(this.stops[1] != obj.stops[1]);
	}

	// Token: 0x06002096 RID: 8342 RVA: 0x000D48FC File Offset: 0x000D2AFC
	public override int GetHashCode()
	{
		return this.Id.GetHashCode() ^ this.Type.GetHashCode() ^ this.State.GetHashCode() ^ this.HasCrossing.GetHashCode() ^ this.stops[0].GetHashCode() ^ this.stops[1].GetHashCode();
	}

	// Token: 0x06002097 RID: 8343 RVA: 0x000D496C File Offset: 0x000D2B6C
	public static bool operator ==(LinkArchive x, LinkArchive y)
	{
		return x.Equals(y);
	}

	// Token: 0x06002098 RID: 8344 RVA: 0x000D4975 File Offset: 0x000D2B75
	public static bool operator !=(LinkArchive x, LinkArchive y)
	{
		return !x.Equals(y);
	}

	// Token: 0x06002099 RID: 8345 RVA: 0x000D4984 File Offset: 0x000D2B84
	public bool ToStream(BinaryWriter writer)
	{
		writer.Write(this.Id);
		writer.Write((int)this.Type);
		writer.Write((int)this.State);
		writer.Write(this.HasCrossing);
		this.stops[0].ToStream(writer);
		this.stops[1].ToStream(writer);
		return true;
	}

	// Token: 0x0600209A RID: 8346 RVA: 0x000D49E0 File Offset: 0x000D2BE0
	public static LinkArchive FromStream(BinaryReader reader)
	{
		LinkArchive linkArchive = new LinkArchive();
		linkArchive.Id = reader.ReadInt32();
		linkArchive.Type = (LinkType)reader.ReadInt32();
		linkArchive.State = (LinkState)reader.ReadInt32();
		linkArchive.HasCrossing = reader.ReadBoolean();
		linkArchive.stops[0] = LinkStopArchive.FromStream(reader);
		linkArchive.stops[1] = LinkStopArchive.FromStream(reader);
		return linkArchive;
	}

	// Token: 0x040015F0 RID: 5616
	private LinkStopArchive[] stops = new LinkStopArchive[2];
}
