using System;
using System.Collections.Generic;
using Metro;

// Token: 0x020000CA RID: 202
public static class Note
{
	// Token: 0x060006C9 RID: 1737 RVA: 0x0002C288 File Offset: 0x0002A488
	public static string Transpose(string note, int intervalDelta, bool bass = false)
	{
		List<string> list = new List<string>();
		if (bass)
		{
			for (int i = 0; i < Note.SCALE.Length; i++)
			{
				list.Add(Note.SCALE[i]);
			}
			return list[(list.Count + list.IndexOf(note) + intervalDelta) % list.Count];
		}
		list = new List<string>();
		for (int j = 2; j <= 5; j++)
		{
			for (int k = 0; k < Note.SCALE.Length; k++)
			{
				list.Add(Note.SCALE[k] + j.ToString());
			}
		}
		int num = list.IndexOf(note) + intervalDelta;
		if (num < 0)
		{
			num += Note.SCALE.Length;
			Debug.LogWarning("Note {0} is out of range. Replaced with {1}", new object[]
			{
				note,
				list[num]
			});
		}
		if (num > list.Count - 1)
		{
			num -= Note.SCALE.Length;
			Debug.LogWarning("Note {0} is out of range. Replaced with {1}", new object[]
			{
				note,
				list[num]
			});
		}
		return list[num];
	}

	// Token: 0x060006CA RID: 1738 RVA: 0x0002C38D File Offset: 0x0002A58D
	public static string RemoveOctave(string noteName)
	{
		if (noteName != null)
		{
			return noteName.Remove(noteName.Length - 1);
		}
		return null;
	}

	// Token: 0x04000405 RID: 1029
	public static readonly string[] SCALE = new string[]
	{
		"C", "C#", "D", "D#", "E", "F", "F#", "G", "G#", "A",
		"A#", "B"
	};
}
