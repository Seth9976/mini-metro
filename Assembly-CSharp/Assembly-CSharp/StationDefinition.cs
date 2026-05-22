using System;
using System.IO;
using Metro;
using UnityEngine;

// Token: 0x0200014F RID: 335
public class StationDefinition
{
	// Token: 0x1700043B RID: 1083
	// (get) Token: 0x06000F17 RID: 3863 RVA: 0x00057574 File Offset: 0x00055774
	// (set) Token: 0x06000F18 RID: 3864 RVA: 0x0005757C File Offset: 0x0005577C
	public string Tag { get; set; }

	// Token: 0x1700043C RID: 1084
	// (get) Token: 0x06000F19 RID: 3865 RVA: 0x00057585 File Offset: 0x00055785
	// (set) Token: 0x06000F1A RID: 3866 RVA: 0x0005758D File Offset: 0x0005578D
	public StationType Type { get; set; }

	// Token: 0x1700043D RID: 1085
	// (get) Token: 0x06000F1B RID: 3867 RVA: 0x00057596 File Offset: 0x00055796
	// (set) Token: 0x06000F1C RID: 3868 RVA: 0x0005759E File Offset: 0x0005579E
	public Vector2? Position { get; set; }

	// Token: 0x1700043E RID: 1086
	// (get) Token: 0x06000F1D RID: 3869 RVA: 0x000575A7 File Offset: 0x000557A7
	// (set) Token: 0x06000F1E RID: 3870 RVA: 0x000575AF File Offset: 0x000557AF
	public float Rotation { get; set; }

	// Token: 0x1700043F RID: 1087
	// (get) Token: 0x06000F1F RID: 3871 RVA: 0x000575B8 File Offset: 0x000557B8
	// (set) Token: 0x06000F20 RID: 3872 RVA: 0x000575C0 File Offset: 0x000557C0
	public bool IsGhost { get; set; }

	// Token: 0x17000440 RID: 1088
	// (get) Token: 0x06000F21 RID: 3873 RVA: 0x000575C9 File Offset: 0x000557C9
	// (set) Token: 0x06000F22 RID: 3874 RVA: 0x000575D1 File Offset: 0x000557D1
	public bool IsInterchange { get; private set; }

	// Token: 0x17000441 RID: 1089
	// (get) Token: 0x06000F23 RID: 3875 RVA: 0x000575DA File Offset: 0x000557DA
	// (set) Token: 0x06000F24 RID: 3876 RVA: 0x000575E2 File Offset: 0x000557E2
	public bool IsInvincible { get; private set; }

	// Token: 0x06000F25 RID: 3877 RVA: 0x000575EC File Offset: 0x000557EC
	public bool ToStream(BinaryWriter writer)
	{
		writer.Write(this.Tag);
		writer.Write((int)this.Type);
		if (this.Position != null)
		{
			writer.Write(true);
			writer.Write(this.Position.Value.x);
			writer.Write(this.Position.Value.y);
		}
		else
		{
			writer.Write(false);
		}
		writer.Write(this.Rotation);
		writer.Write(this.IsGhost);
		return true;
	}

	// Token: 0x06000F26 RID: 3878 RVA: 0x0005767C File Offset: 0x0005587C
	public static StationDefinition FromStream(BinaryReader reader)
	{
		StationDefinition stationDefinition = new StationDefinition();
		stationDefinition.Tag = reader.ReadString();
		stationDefinition.Type = (StationType)reader.ReadInt32();
		if (reader.ReadBoolean())
		{
			stationDefinition.Position = new Vector2?(new Vector2(reader.ReadSingle(), reader.ReadSingle()));
		}
		stationDefinition.Rotation = reader.ReadSingle();
		stationDefinition.IsGhost = reader.ReadBoolean();
		return stationDefinition;
	}

	// Token: 0x06000F27 RID: 3879 RVA: 0x000576E4 File Offset: 0x000558E4
	public static StationDefinition FromJSON(JSON.Dictionary dictionary)
	{
		StationDefinition stationDefinition = new StationDefinition();
		JSON.Array array = dictionary.GetArray("position");
		if (array != null)
		{
			stationDefinition.Position = new Vector2?(new Vector2(array.GetFloat(0), array.GetFloat(1)));
		}
		stationDefinition.Rotation = dictionary.GetFloat("rotation", 0f);
		stationDefinition.Tag = dictionary.GetString("tag");
		stationDefinition.Type = StationTypes.Parse(dictionary.GetString("type"));
		stationDefinition.IsInterchange = dictionary.GetBool("interchange");
		stationDefinition.IsInvincible = dictionary.GetBool("invincible");
		stationDefinition.IsGhost = dictionary.GetBool("ghost");
		return stationDefinition;
	}

	// Token: 0x06000F28 RID: 3880 RVA: 0x00057798 File Offset: 0x00055998
	public static StationDefinition FromUGC(JSON.Dictionary dictionary)
	{
		StationDefinition stationDefinition = new StationDefinition();
		JSON.Array array = dictionary.GetArray("position");
		if (array != null && array.Count >= 2)
		{
			stationDefinition.Position = new Vector2?(new Vector2(array.GetFloat(0), array.GetFloat(1)));
		}
		else if (array != null)
		{
			global::Metro.Debug.Log("StationDefinition.FromUGC: Station \"position\" array needs two points for x and y.");
		}
		stationDefinition.Rotation = dictionary.GetFloat("rotation", 0f);
		stationDefinition.Tag = dictionary.GetString("tag");
		string @string = dictionary.GetString("type");
		StationType stationType = StationTypes.Parse(@string);
		stationDefinition.Type = stationType;
		if (stationType.Equals(StationType.NONE))
		{
			global::Metro.Debug.Log("StationDefinition.FromUGC: {0} is not a valid station type. Defaulted to Circle", new object[] { @string });
			stationDefinition.Type = StationType.CIRCLE;
		}
		if (@string.ToLower().Equals("standard"))
		{
			global::Metro.Debug.Log("StationDefinition.FromUGC: {0} is not a valid station type. Defaulted to Circle", new object[] { @string });
			stationDefinition.Type = StationType.CIRCLE;
		}
		if (@string.ToLower().Equals("special"))
		{
			global::Metro.Debug.Log("StationDefinition.FromUGC: Initial station spawns should not be type \"SPECIAL\".Defaulted to \"PENTAGON\". Valid types are \"PENTAGON\", \"DIAMOND\", \"STAR\", \"CROSS\", \"EGG\", \"GEM\", and \"WEDGE\".");
			stationDefinition.Type = StationType.PENTAGON;
		}
		stationDefinition.IsInterchange = dictionary.GetBool("interchange");
		stationDefinition.IsInvincible = dictionary.GetBool("invincible");
		stationDefinition.IsGhost = dictionary.GetBool("ghost");
		return stationDefinition;
	}
}
