using System;
using System.Reflection;

namespace GAudio
{
	// Token: 0x0200041C RID: 1052
	public class GATFilterParam
	{
		// Token: 0x17000A55 RID: 2645
		// (get) Token: 0x06002A9A RID: 10906 RVA: 0x001003FE File Offset: 0x000FE5FE
		// (set) Token: 0x06002A9B RID: 10907 RVA: 0x00100406 File Offset: 0x000FE606
		public string ParamName { get; private set; }

		// Token: 0x17000A56 RID: 2646
		// (get) Token: 0x06002A9C RID: 10908 RVA: 0x0010040F File Offset: 0x000FE60F
		// (set) Token: 0x06002A9D RID: 10909 RVA: 0x00100417 File Offset: 0x000FE617
		public AGATMonoFilter Filter { get; private set; }

		// Token: 0x17000A57 RID: 2647
		// (get) Token: 0x06002A9E RID: 10910 RVA: 0x00100420 File Offset: 0x000FE620
		// (set) Token: 0x06002A9F RID: 10911 RVA: 0x00100439 File Offset: 0x000FE639
		public float ParamValue
		{
			get
			{
				return (float)this._propInfo.GetValue(this.Filter, null);
			}
			set
			{
				this._propInfo.SetValue(this.Filter, value, null);
			}
		}

		// Token: 0x06002AA0 RID: 10912 RVA: 0x00100454 File Offset: 0x000FE654
		public GATFilterParam(AGATMonoFilter filter, string paramName)
		{
			Type type = filter.GetType();
			this._propInfo = type.GetProperty(paramName, BindingFlags.Instance | BindingFlags.Public);
			if (this._propInfo == null)
			{
				throw new GATException("No such filter!");
			}
			this.Filter = filter;
		}

		// Token: 0x06002AA1 RID: 10913 RVA: 0x001004A0 File Offset: 0x000FE6A0
		public GATFilterParam(int trackNb, int slotNb, string paramName, GATPlayer player = null)
		{
			if (player == null)
			{
				player = GATManager.DefaultPlayer;
			}
			GATTrack track = player.GetTrack(trackNb);
			if (track == null)
			{
				throw new GATException("Track " + trackNb.ToString() + " does not exist.");
			}
			this.Filter = track.FiltersHandler.GetFilterAtSlot(slotNb);
			if (this.Filter == null)
			{
				throw new GATException("No filter found in slot " + slotNb.ToString() + " of track " + trackNb.ToString());
			}
			Type type = this.Filter.GetType();
			this._propInfo = type.GetProperty(paramName, BindingFlags.Instance | BindingFlags.Public);
			if (this._propInfo == null)
			{
				throw new GATException("No such filter!");
			}
		}

		// Token: 0x06002AA2 RID: 10914 RVA: 0x0010056C File Offset: 0x000FE76C
		public GATFilterParam(int slotNb, string paramName, GATPlayer player = null)
		{
			if (player == null)
			{
				player = GATManager.DefaultPlayer;
			}
			this.Filter = player.FiltersHandler.GetFilterAtSlot(slotNb);
			if (this.Filter == null)
			{
				throw new GATException("No filter found in slot " + slotNb.ToString() + " of player.");
			}
			Type type = this.Filter.GetType();
			this._propInfo = type.GetProperty(paramName, BindingFlags.Instance | BindingFlags.Public);
			if (this._propInfo == null)
			{
				throw new GATException("No such filter!");
			}
		}

		// Token: 0x04001D09 RID: 7433
		private PropertyInfo _propInfo;
	}
}
