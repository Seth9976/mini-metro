using System;
using System.IO;
using Metro;
using UnityEngine;

// Token: 0x02000163 RID: 355
public class TransitionDefinition
{
	// Token: 0x170004A2 RID: 1186
	// (get) Token: 0x06001036 RID: 4150 RVA: 0x0005D733 File Offset: 0x0005B933
	// (set) Token: 0x06001037 RID: 4151 RVA: 0x0005D73B File Offset: 0x0005B93B
	public FPath Path { get; set; }

	// Token: 0x170004A3 RID: 1187
	// (get) Token: 0x06001038 RID: 4152 RVA: 0x0005D744 File Offset: 0x0005B944
	// (set) Token: 0x06001039 RID: 4153 RVA: 0x0005D74C File Offset: 0x0005B94C
	public float Duration { get; set; }

	// Token: 0x170004A4 RID: 1188
	// (get) Token: 0x0600103A RID: 4154 RVA: 0x0005D755 File Offset: 0x0005B955
	// (set) Token: 0x0600103B RID: 4155 RVA: 0x0005D75D File Offset: 0x0005B95D
	public float RotationDuration { get; set; }

	// Token: 0x0600103C RID: 4156 RVA: 0x0005D766 File Offset: 0x0005B966
	public bool ToStream(BinaryWriter writer)
	{
		this.Path.ToStream(writer);
		writer.Write(this.Duration);
		writer.Write(this.RotationDuration);
		return true;
	}

	// Token: 0x0600103D RID: 4157 RVA: 0x0005D78E File Offset: 0x0005B98E
	public static TransitionDefinition FromStream(BinaryReader reader)
	{
		return new TransitionDefinition
		{
			Path = FPath.FromStream(reader),
			Duration = reader.ReadSingle(),
			RotationDuration = reader.ReadSingle()
		};
	}

	// Token: 0x0600103E RID: 4158 RVA: 0x0005D7BC File Offset: 0x0005B9BC
	public static TransitionDefinition FromJSON(JSON.Dictionary dictionary)
	{
		TransitionDefinition transitionDefinition = new TransitionDefinition();
		JSON.Array array = dictionary.GetArray("points");
		FPath fpath = new FPath(array.Count, false);
		for (int i = 0; i < array.Count; i++)
		{
			JSON.Array array2 = array.GetArray(i);
			fpath.SetPoint(i, new Vector2(array2.GetFloat(0), array2.GetFloat(1)));
		}
		transitionDefinition.Path = fpath;
		transitionDefinition.Duration = (dictionary.ContainsKey("duration") ? dictionary.GetFloat("duration", 0f) : (-1f));
		transitionDefinition.RotationDuration = (dictionary.ContainsKey("rotationDuration") ? dictionary.GetFloat("rotationDuration", 0f) : 0.66f);
		return transitionDefinition;
	}

	// Token: 0x0600103F RID: 4159 RVA: 0x0005D87C File Offset: 0x0005BA7C
	public static TransitionDefinition FromUGC(JSON.Dictionary dictionary)
	{
		TransitionDefinition transitionDefinition = new TransitionDefinition();
		JSON.Array array = dictionary.GetArray("points");
		if (array == null)
		{
			return null;
		}
		FPath fpath = new FPath(array.Count, false);
		int num = 0;
		for (int i = 0; i < array.Count; i++)
		{
			JSON.Array array2 = array.GetArray(i);
			JSON.Array array3 = array.GetArray((i + 1) % array.Count);
			if (array2 == null || array2.Count < 2 || array3 == null || array3.Count < 2)
			{
				global::Metro.Debug.Log("TransitionDefinition.FromUGC: Transition path has an invalid point array. Each entry in a \"points\" array must be an array with two floats, corresponding to the x and y coordinates.");
				return null;
			}
			if (!Mathf.Approximately(array2.GetFloat(0), array3.GetFloat(0)) || !Mathf.Approximately(array2.GetFloat(1), array3.GetFloat(1)))
			{
				fpath.SetPoint(num, new Vector2(array2.GetFloat(0), array2.GetFloat(1)));
				num++;
			}
		}
		if (num < 2)
		{
			global::Metro.Debug.Log("TransitionDefinition.LoadPathUGC: Transition path needs at least two valid points");
			return null;
		}
		transitionDefinition.Path = fpath;
		transitionDefinition.Duration = (dictionary.ContainsKey("duration") ? dictionary.GetFloat("duration", 0f) : (-1f));
		if (transitionDefinition.Duration <= 0f)
		{
			transitionDefinition.Duration = -1f;
		}
		transitionDefinition.RotationDuration = (dictionary.ContainsKey("rotationDuration") ? dictionary.GetFloat("rotationDuration", 0f) : 0.66f);
		if (transitionDefinition.RotationDuration <= 0f)
		{
			transitionDefinition.RotationDuration = 0f;
		}
		return transitionDefinition;
	}
}
