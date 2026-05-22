using System;
using Metro;

// Token: 0x0200015C RID: 348
public class LocomotiveDefinition
{
	// Token: 0x1700045D RID: 1117
	// (get) Token: 0x06000F8C RID: 3980 RVA: 0x000596AD File Offset: 0x000578AD
	// (set) Token: 0x06000F8D RID: 3981 RVA: 0x000596B5 File Offset: 0x000578B5
	public AssetType Type { get; private set; }

	// Token: 0x1700045E RID: 1118
	// (get) Token: 0x06000F8E RID: 3982 RVA: 0x000596BE File Offset: 0x000578BE
	// (set) Token: 0x06000F8F RID: 3983 RVA: 0x000596C6 File Offset: 0x000578C6
	public float Speed { get; private set; }

	// Token: 0x1700045F RID: 1119
	// (get) Token: 0x06000F90 RID: 3984 RVA: 0x000596CF File Offset: 0x000578CF
	// (set) Token: 0x06000F91 RID: 3985 RVA: 0x000596D7 File Offset: 0x000578D7
	public float Acceleration { get; private set; }

	// Token: 0x17000460 RID: 1120
	// (get) Token: 0x06000F92 RID: 3986 RVA: 0x000596E0 File Offset: 0x000578E0
	// (set) Token: 0x06000F93 RID: 3987 RVA: 0x000596E8 File Offset: 0x000578E8
	public float Deceleration { get; private set; }

	// Token: 0x17000461 RID: 1121
	// (get) Token: 0x06000F94 RID: 3988 RVA: 0x000596F1 File Offset: 0x000578F1
	// (set) Token: 0x06000F95 RID: 3989 RVA: 0x000596F9 File Offset: 0x000578F9
	public int Capacity { get; private set; }

	// Token: 0x06000F96 RID: 3990 RVA: 0x00059704 File Offset: 0x00057904
	public static LocomotiveDefinition FromJSON(TrainDefinition parent, JSON.Dictionary jsonDictionary)
	{
		if (jsonDictionary == null)
		{
			return null;
		}
		return new LocomotiveDefinition
		{
			parent = parent,
			Type = (AssetType)Enum.Parse(typeof(AssetType), jsonDictionary.GetString("type")),
			Speed = jsonDictionary.GetFloat("speed", 0f),
			Acceleration = jsonDictionary.GetFloat("acceleration", 0f),
			Deceleration = jsonDictionary.GetFloat("deceleration", 0f),
			Capacity = jsonDictionary.GetInt("capacity", parent.Capacity)
		};
	}

	// Token: 0x06000F97 RID: 3991 RVA: 0x000597A0 File Offset: 0x000579A0
	public static LocomotiveDefinition FromUGC(TrainDefinition parent, JSON.Dictionary jsonDictionary)
	{
		if (jsonDictionary == null)
		{
			return null;
		}
		LocomotiveDefinition locomotiveDefinition = new LocomotiveDefinition();
		locomotiveDefinition.parent = parent;
		string @string = jsonDictionary.GetString("type");
		if (@string != null)
		{
			try
			{
				locomotiveDefinition.Type = (AssetType)Enum.Parse(typeof(AssetType), @string);
				if (locomotiveDefinition.Type != AssetType.Locomotive && locomotiveDefinition.Type != AssetType.Shinkansen && locomotiveDefinition.Type != AssetType.Tram)
				{
					Debug.Log("LocomotiveDefinition.FromUGC: Failed to load invalid locomotive type {0}. Valid types are \"Locomotive\", \"Shinkansen\", and \"Tram\".");
					return null;
				}
				goto IL_0088;
			}
			catch (ArgumentException)
			{
				Debug.Log("LocomotiveDefinition.FromUGC: Failed to load invalid locomotive type {0}. Valid types are \"Locomotive\", \"Shinkansen\", and \"Tram\".");
				return null;
			}
			goto IL_007C;
			IL_0088:
			locomotiveDefinition.Speed = jsonDictionary.GetFloat("speed", 130f);
			if (locomotiveDefinition.Speed <= 0f)
			{
				Debug.Log("LocomotiveDefinition.FromUGC: Locomotive speed must be greater than 0.");
				locomotiveDefinition.Speed = 130f;
			}
			locomotiveDefinition.Acceleration = jsonDictionary.GetFloat("acceleration", 55f);
			if (locomotiveDefinition.Acceleration <= 0f)
			{
				Debug.Log("LocomotiveDefinition.FromUGC: Locomotive acceleration must be greater than 0.");
				locomotiveDefinition.Acceleration = 55f;
			}
			locomotiveDefinition.Deceleration = jsonDictionary.GetFloat("deceleration", 110f);
			if (locomotiveDefinition.Deceleration <= 0f)
			{
				Debug.Log("LocomotiveDefinition.FromUGC: Locomotive deceleration must be greater than 0.");
				locomotiveDefinition.Deceleration = 110f;
			}
			locomotiveDefinition.Capacity = jsonDictionary.GetInt("capacity", parent.Capacity);
			if (locomotiveDefinition.Capacity <= 0)
			{
				Debug.Log("LocomotiveDefinition.FromUGC: Locomotive capacity must be greater than 0.");
				locomotiveDefinition.Capacity = parent.Capacity;
			}
			return locomotiveDefinition;
		}
		IL_007C:
		Debug.Log("LocomotiveDefinition.FromUGC: Locomotive definition is missing a type.");
		return null;
	}

	// Token: 0x0400085B RID: 2139
	private TrainDefinition parent;
}
