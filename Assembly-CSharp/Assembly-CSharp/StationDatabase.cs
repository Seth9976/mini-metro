using System;
using System.Collections.Generic;

// Token: 0x0200014E RID: 334
public class StationDatabase
{
	// Token: 0x06000F12 RID: 3858 RVA: 0x00057152 File Offset: 0x00055352
	private StationDatabase()
	{
	}

	// Token: 0x06000F13 RID: 3859 RVA: 0x00057168 File Offset: 0x00055368
	private bool Load()
	{
		List<PeepSpawnType> list = new List<PeepSpawnType>();
		list.Add(new PeepSpawnType(7, DayType.WEEKDAY, StationType.SQUARE, 1f));
		list.Add(new PeepSpawnType(16, DayType.ANY, StationType.TRIANGLE, 1f));
		list.Add(new PeepSpawnType(11, DayType.WEEKEND, StationType.TRIANGLE, 0.75f));
		list.Add(new PeepSpawnType(10, DayType.ANY, StationType.CROSS, 0.25f));
		list.Add(new PeepSpawnType(14, DayType.WEEKEND, StationType.WEDGE, 0.5f));
		list.Add(new PeepSpawnType(9, DayType.WEEKEND, StationType.STAR, 0.25f));
		list.Add(new PeepSpawnType(11, DayType.WEEKEND, StationType.DIAMOND, 0.25f));
		list.Add(new PeepSpawnType(9, DayType.WEEKEND, StationType.GEM, 0.2f));
		list.Add(new PeepSpawnType(13, DayType.WEEKEND, StationType.GEM, 0.2f));
		list.Add(new PeepSpawnType(15, DayType.WEEKEND, StationType.EGG, 0.4f));
		this.schedules.Add(StationType.CIRCLE, new StationSchedule(list));
		List<PeepSpawnType> list2 = new List<PeepSpawnType>();
		list2.Add(new PeepSpawnType(18, DayType.ANY, StationType.CIRCLE, 1f));
		list2.Add(new PeepSpawnType(15, DayType.WEEKEND, StationType.CIRCLE, 0.75f));
		list2.Add(new PeepSpawnType(15, DayType.WEEKEND, StationType.STAR, 0.25f));
		list2.Add(new PeepSpawnType(9, DayType.WEEKEND, StationType.PENTAGON, 0.25f));
		this.schedules.Add(StationType.TRIANGLE, new StationSchedule(list2));
		List<PeepSpawnType> list3 = new List<PeepSpawnType>();
		list3.Add(new PeepSpawnType(17, DayType.WEEKDAY, StationType.CIRCLE, 1f));
		list3.Add(new PeepSpawnType(12, DayType.WEEKDAY, StationType.TRIANGLE, 0.5f));
		list3.Add(new PeepSpawnType(10, DayType.WEEKDAY, StationType.DIAMOND, 0.25f));
		list3.Add(new PeepSpawnType(13, DayType.WEEKDAY, StationType.PENTAGON, 0.25f));
		list.Add(new PeepSpawnType(11, DayType.WEEKDAY, StationType.GEM, 0.1f));
		this.schedules.Add(StationType.SQUARE, new StationSchedule(list3));
		List<PeepSpawnType> list4 = new List<PeepSpawnType>();
		list4.Add(new PeepSpawnType(9, DayType.WEEKDAY, StationType.TRIANGLE, 0.25f));
		list4.Add(new PeepSpawnType(14, DayType.WEEKDAY, StationType.SQUARE, 0.25f));
		this.schedules.Add(StationType.PENTAGON, new StationSchedule(list4));
		List<PeepSpawnType> list5 = new List<PeepSpawnType>();
		list5.Add(new PeepSpawnType(10, DayType.WEEKDAY, StationType.SQUARE, 0.5f));
		this.schedules.Add(StationType.DIAMOND, new StationSchedule(list5));
		List<PeepSpawnType> list6 = new List<PeepSpawnType>();
		list6.Add(new PeepSpawnType(12, DayType.WEEKDAY, StationType.TRIANGLE, 0.5f));
		list6.Add(new PeepSpawnType(15, DayType.WEEKEND, StationType.CIRCLE, 0.5f));
		this.schedules.Add(StationType.STAR, new StationSchedule(list6));
		List<PeepSpawnType> list7 = new List<PeepSpawnType>();
		list7.Add(new PeepSpawnType(4, DayType.ANY, StationType.CIRCLE, 0.25f));
		list7.Add(new PeepSpawnType(16, DayType.ANY, StationType.CIRCLE, 0.25f));
		this.schedules.Add(StationType.CROSS, new StationSchedule(list7));
		List<PeepSpawnType> list8 = new List<PeepSpawnType>();
		list8.Add(new PeepSpawnType(8, DayType.ANY, StationType.CIRCLE, 0.25f));
		list8.Add(new PeepSpawnType(16, DayType.ANY, StationType.CIRCLE, 0.25f));
		list8.Add(new PeepSpawnType(13, DayType.WEEKEND, StationType.CIRCLE, 0.5f));
		this.schedules.Add(StationType.WEDGE, new StationSchedule(list8));
		List<PeepSpawnType> list9 = new List<PeepSpawnType>();
		list8.Add(new PeepSpawnType(14, DayType.WEEKDAY, StationType.SQUARE, 0.1f));
		list8.Add(new PeepSpawnType(20, DayType.WEEKEND, StationType.CIRCLE, 0.4f));
		this.schedules.Add(StationType.GEM, new StationSchedule(list9));
		List<PeepSpawnType> list10 = new List<PeepSpawnType>();
		list10.Add(new PeepSpawnType(21, DayType.WEEKEND, StationType.CIRCLE, 2f));
		this.schedules.Add(StationType.EGG, new StationSchedule(list10));
		return true;
	}

	// Token: 0x06000F14 RID: 3860 RVA: 0x00057543 File Offset: 0x00055743
	public StationSchedule GetStationSchedule(StationType type)
	{
		return this.schedules[type];
	}

	// Token: 0x1700043A RID: 1082
	// (get) Token: 0x06000F15 RID: 3861 RVA: 0x00057551 File Offset: 0x00055751
	public static StationDatabase Instance
	{
		get
		{
			if (StationDatabase.instance == null)
			{
				StationDatabase.instance = new StationDatabase();
				StationDatabase.instance.Load();
			}
			return StationDatabase.instance;
		}
	}

	// Token: 0x04000808 RID: 2056
	private Dictionary<StationType, StationSchedule> schedules = new Dictionary<StationType, StationSchedule>();

	// Token: 0x04000809 RID: 2057
	private static StationDatabase instance;
}
