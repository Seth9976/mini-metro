using System;
using System.Collections.Generic;
using System.IO;

// Token: 0x020000B4 RID: 180
public class RailcarArchive
{
	// Token: 0x170000FA RID: 250
	// (get) Token: 0x0600057E RID: 1406 RVA: 0x000166A7 File Offset: 0x000148A7
	// (set) Token: 0x0600057F RID: 1407 RVA: 0x000166AF File Offset: 0x000148AF
	public int Id { get; set; }

	// Token: 0x06000580 RID: 1408 RVA: 0x000166B8 File Offset: 0x000148B8
	public void AddPeep(PeepArchive peep)
	{
		this.peeps.Add(peep);
	}

	// Token: 0x06000581 RID: 1409 RVA: 0x000166C6 File Offset: 0x000148C6
	public PeepArchive GetPeep(int index)
	{
		return this.peeps[index];
	}

	// Token: 0x170000FB RID: 251
	// (get) Token: 0x06000582 RID: 1410 RVA: 0x000166D4 File Offset: 0x000148D4
	public int PeepCount
	{
		get
		{
			return this.peeps.Count;
		}
	}

	// Token: 0x06000583 RID: 1411 RVA: 0x000166E4 File Offset: 0x000148E4
	public bool ToStream(BinaryWriter writer)
	{
		writer.Write(this.Id);
		writer.Write(this.peeps.Count);
		for (int i = 0; i < this.peeps.Count; i++)
		{
			this.peeps[i].ToStream(writer);
		}
		return true;
	}

	// Token: 0x06000584 RID: 1412 RVA: 0x00016738 File Offset: 0x00014938
	public static RailcarArchive FromStream(BinaryReader reader)
	{
		RailcarArchive railcarArchive = new RailcarArchive();
		railcarArchive.Id = reader.ReadInt32();
		int num = reader.ReadInt32();
		for (int i = 0; i < num; i++)
		{
			railcarArchive.peeps.Add(PeepArchive.FromStream(reader));
		}
		return railcarArchive;
	}

	// Token: 0x04000306 RID: 774
	private List<PeepArchive> peeps = new List<PeepArchive>();
}
