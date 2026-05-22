using System;
using System.Collections.Generic;

// Token: 0x02000157 RID: 343
public class StationTypes
{
	// Token: 0x06000F4D RID: 3917 RVA: 0x00058249 File Offset: 0x00056449
	public static IEnumerable<StationType> Enumerator()
	{
		yield return StationType.CIRCLE;
		yield return StationType.TRIANGLE;
		yield return StationType.SQUARE;
		yield return StationType.CROSS;
		yield return StationType.DIAMOND;
		yield return StationType.EGG;
		yield return StationType.GEM;
		yield return StationType.PENTAGON;
		yield return StationType.STAR;
		yield return StationType.WEDGE;
		yield break;
	}

	// Token: 0x06000F4E RID: 3918 RVA: 0x00058252 File Offset: 0x00056452
	static StationTypes()
	{
		StationTypes.SetAllStationTypes();
		StationTypes.SetAllStationTypeIndices();
	}

	// Token: 0x06000F4F RID: 3919 RVA: 0x00058260 File Offset: 0x00056460
	public static void SetAllStationTypes()
	{
		List<StationType> list = new List<StationType>();
		foreach (StationType stationType in StationTypes.Enumerator())
		{
			list.Add(stationType);
		}
		StationTypes.allStationTypes = list.ToArray();
	}

	// Token: 0x06000F50 RID: 3920 RVA: 0x000582C0 File Offset: 0x000564C0
	public static void SetAllStationTypeIndices()
	{
		List<StationTypeIndex> list = new List<StationTypeIndex>();
		foreach (StationType stationType in StationTypes.Enumerator())
		{
			list.Add(StationTypes.GetIndexForStationType(stationType));
		}
		StationTypes.validStationTypeIndices = list.ToArray();
	}

	// Token: 0x06000F51 RID: 3921 RVA: 0x00058324 File Offset: 0x00056524
	public static StationTypeIndex GetIndexForStationType(StationType stationType)
	{
		if (stationType <= StationType.EGG)
		{
			if (stationType <= StationType.CROSS)
			{
				switch (stationType)
				{
				case StationType.CIRCLE:
					return StationTypeIndex.CIRCLE;
				case StationType.TRIANGLE:
					return StationTypeIndex.TRIANGLE;
				case StationType.REPLACEABLE:
					break;
				case StationType.SQUARE:
					return StationTypeIndex.SQUARE;
				default:
					if (stationType == StationType.CROSS)
					{
						return StationTypeIndex.CROSS;
					}
					break;
				}
			}
			else
			{
				if (stationType == StationType.DIAMOND)
				{
					return StationTypeIndex.DIAMOND;
				}
				if (stationType == StationType.EGG)
				{
					return StationTypeIndex.EGG;
				}
			}
		}
		else if (stationType <= StationType.PENTAGON)
		{
			if (stationType == StationType.GEM)
			{
				return StationTypeIndex.GEM;
			}
			if (stationType == StationType.PENTAGON)
			{
				return StationTypeIndex.PENTAGON;
			}
		}
		else
		{
			if (stationType == StationType.STAR)
			{
				return StationTypeIndex.STAR;
			}
			if (stationType == StationType.WEDGE)
			{
				return StationTypeIndex.WEDGE;
			}
		}
		return StationTypeIndex.NONE;
	}

	// Token: 0x06000F52 RID: 3922 RVA: 0x000583A4 File Offset: 0x000565A4
	public static StationType Parse(string stationType)
	{
		string text = stationType.ToLower();
		uint num = <PrivateImplementationDetails>.ComputeStringHash(text);
		if (num <= 1501368774U)
		{
			if (num <= 475544847U)
			{
				if (num != 63526728U)
				{
					if (num != 84037765U)
					{
						if (num == 475544847U)
						{
							if (text == "wedge")
							{
								return StationType.WEDGE;
							}
						}
					}
					else if (text == "triangle")
					{
						return StationType.TRIANGLE;
					}
				}
				else if (text == "standard")
				{
					return StationType.STANDARD;
				}
			}
			else if (num != 673280137U)
			{
				if (num != 703928475U)
				{
					if (num == 1501368774U)
					{
						if (text == "egg")
						{
							return StationType.EGG;
						}
					}
				}
				else if (text == "cross")
				{
					return StationType.CROSS;
				}
			}
			else if (text == "circle")
			{
				return StationType.CIRCLE;
			}
		}
		else if (num <= 3031831110U)
		{
			if (num != 1527558748U)
			{
				if (num != 2976845991U)
				{
					if (num == 3031831110U)
					{
						if (text == "square")
						{
							return StationType.SQUARE;
						}
					}
				}
				else if (text == "diamond")
				{
					return StationType.DIAMOND;
				}
			}
			else if (text == "gem")
			{
				return StationType.GEM;
			}
		}
		else if (num != 3510316913U)
		{
			if (num != 3592975033U)
			{
				if (num == 3644904752U)
				{
					if (text == "special")
					{
						return StationType.SPECIAL;
					}
				}
			}
			else if (text == "pentagon")
			{
				return StationType.PENTAGON;
			}
		}
		else if (text == "star")
		{
			return StationType.STAR;
		}
		return StationType.NONE;
	}

	// Token: 0x06000F53 RID: 3923 RVA: 0x00058568 File Offset: 0x00056768
	public static float GetKerning(StationType left, StationType right)
	{
		if (left > right)
		{
			StationType stationType = left;
			left = right;
			right = stationType;
		}
		if (left <= StationType.DIAMOND)
		{
			switch (left)
			{
			case StationType.CIRCLE:
				if (right == StationType.TRIANGLE)
				{
					return -0.1f;
				}
				if (right == StationType.CROSS)
				{
					return -0.05f;
				}
				return 0f;
			case StationType.TRIANGLE:
				if (right == StationType.WEDGE)
				{
					return -0.1f;
				}
				if (right == StationType.PENTAGON)
				{
					return -0.15f;
				}
				if (right == StationType.STAR)
				{
					return -0.15f;
				}
				if (right == StationType.DIAMOND)
				{
					return -0.12f;
				}
				if (right == StationType.CROSS)
				{
					return -0.1f;
				}
				return 0f;
			case StationType.REPLACEABLE:
				break;
			case StationType.SQUARE:
				if (right == StationType.CROSS)
				{
					return -0.05f;
				}
				return 0f;
			default:
				if (left == StationType.CROSS)
				{
					return 0f;
				}
				if (left == StationType.DIAMOND)
				{
					if (right == StationType.CROSS)
					{
						return -0.04f;
					}
					return 0f;
				}
				break;
			}
		}
		else if (left != StationType.PENTAGON)
		{
			if (left != StationType.STAR)
			{
				if (left == StationType.WEDGE)
				{
					if (right == StationType.PENTAGON)
					{
						return -0.05f;
					}
					if (right == StationType.DIAMOND)
					{
						return -0.05f;
					}
					if (right == StationType.STAR)
					{
						return -0.05f;
					}
					if (right == StationType.CROSS)
					{
						return -0.02f;
					}
					return 0f;
				}
			}
			else
			{
				if (right == StationType.DIAMOND)
				{
					return -0.05f;
				}
				return 0f;
			}
		}
		else
		{
			if (right == StationType.DIAMOND)
			{
				return 0f;
			}
			if (right == StationType.CROSS)
			{
				return -0.04f;
			}
			return 0f;
		}
		return 0f;
	}

	// Token: 0x0400083C RID: 2108
	public static StationType[] allStationTypes;

	// Token: 0x0400083D RID: 2109
	public static StationTypeIndex[] validStationTypeIndices;
}
