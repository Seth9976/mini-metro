using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Unity.Cloud.UserReporting
{
	// Token: 0x02000350 RID: 848
	public class UserReport : UserReportPreview
	{
		// Token: 0x06002336 RID: 9014 RVA: 0x000DE9D4 File Offset: 0x000DCBD4
		public UserReport()
		{
			base.AggregateMetrics = new List<UserReportMetric>();
			this.Attachments = new List<UserReportAttachment>();
			this.ClientMetrics = new List<UserReportMetric>();
			this.DeviceMetadata = new List<UserReportNamedValue>();
			this.Events = new List<UserReportEvent>();
			this.Fields = new List<UserReportNamedValue>();
			this.Measures = new List<UserReportMeasure>();
			this.Screenshots = new List<UserReportScreenshot>();
		}

		// Token: 0x170008DB RID: 2267
		// (get) Token: 0x06002337 RID: 9015 RVA: 0x000DEA3F File Offset: 0x000DCC3F
		// (set) Token: 0x06002338 RID: 9016 RVA: 0x000DEA47 File Offset: 0x000DCC47
		public List<UserReportAttachment> Attachments { get; set; }

		// Token: 0x170008DC RID: 2268
		// (get) Token: 0x06002339 RID: 9017 RVA: 0x000DEA50 File Offset: 0x000DCC50
		// (set) Token: 0x0600233A RID: 9018 RVA: 0x000DEA58 File Offset: 0x000DCC58
		public List<UserReportMetric> ClientMetrics { get; set; }

		// Token: 0x170008DD RID: 2269
		// (get) Token: 0x0600233B RID: 9019 RVA: 0x000DEA61 File Offset: 0x000DCC61
		// (set) Token: 0x0600233C RID: 9020 RVA: 0x000DEA69 File Offset: 0x000DCC69
		public List<UserReportNamedValue> DeviceMetadata { get; set; }

		// Token: 0x170008DE RID: 2270
		// (get) Token: 0x0600233D RID: 9021 RVA: 0x000DEA72 File Offset: 0x000DCC72
		// (set) Token: 0x0600233E RID: 9022 RVA: 0x000DEA7A File Offset: 0x000DCC7A
		public List<UserReportEvent> Events { get; set; }

		// Token: 0x170008DF RID: 2271
		// (get) Token: 0x0600233F RID: 9023 RVA: 0x000DEA83 File Offset: 0x000DCC83
		// (set) Token: 0x06002340 RID: 9024 RVA: 0x000DEA8B File Offset: 0x000DCC8B
		public List<UserReportNamedValue> Fields { get; set; }

		// Token: 0x170008E0 RID: 2272
		// (get) Token: 0x06002341 RID: 9025 RVA: 0x000DEA94 File Offset: 0x000DCC94
		// (set) Token: 0x06002342 RID: 9026 RVA: 0x000DEA9C File Offset: 0x000DCC9C
		public List<UserReportMeasure> Measures { get; set; }

		// Token: 0x170008E1 RID: 2273
		// (get) Token: 0x06002343 RID: 9027 RVA: 0x000DEAA5 File Offset: 0x000DCCA5
		// (set) Token: 0x06002344 RID: 9028 RVA: 0x000DEAAD File Offset: 0x000DCCAD
		public List<UserReportScreenshot> Screenshots { get; set; }

		// Token: 0x06002345 RID: 9029 RVA: 0x000DEAB8 File Offset: 0x000DCCB8
		public UserReport Clone()
		{
			return new UserReport
			{
				AggregateMetrics = ((base.AggregateMetrics != null) ? base.AggregateMetrics.ToList<UserReportMetric>() : null),
				Attachments = ((this.Attachments != null) ? this.Attachments.ToList<UserReportAttachment>() : null),
				ClientMetrics = ((this.ClientMetrics != null) ? this.ClientMetrics.ToList<UserReportMetric>() : null),
				ContentLength = base.ContentLength,
				DeviceMetadata = ((this.DeviceMetadata != null) ? this.DeviceMetadata.ToList<UserReportNamedValue>() : null),
				Dimensions = base.Dimensions.ToList<UserReportNamedValue>(),
				Events = ((this.Events != null) ? this.Events.ToList<UserReportEvent>() : null),
				ExpiresOn = base.ExpiresOn,
				Fields = ((this.Fields != null) ? this.Fields.ToList<UserReportNamedValue>() : null),
				Identifier = base.Identifier,
				IPAddress = base.IPAddress,
				Measures = ((this.Measures != null) ? this.Measures.ToList<UserReportMeasure>() : null),
				ProjectIdentifier = base.ProjectIdentifier,
				ReceivedOn = base.ReceivedOn,
				Screenshots = ((this.Screenshots != null) ? this.Screenshots.ToList<UserReportScreenshot>() : null),
				Summary = base.Summary,
				Thumbnail = base.Thumbnail
			};
		}

		// Token: 0x06002346 RID: 9030 RVA: 0x000DEC1C File Offset: 0x000DCE1C
		public void Complete()
		{
			if (this.Screenshots.Count > 0)
			{
				base.Thumbnail = this.Screenshots[this.Screenshots.Count - 1];
			}
			Dictionary<string, UserReportMetric> dictionary = new Dictionary<string, UserReportMetric>();
			foreach (UserReportMeasure userReportMeasure in this.Measures)
			{
				foreach (UserReportMetric userReportMetric in userReportMeasure.Metrics)
				{
					if (!dictionary.ContainsKey(userReportMetric.Name))
					{
						UserReportMetric userReportMetric2 = default(UserReportMetric);
						userReportMetric2.Name = userReportMetric.Name;
						dictionary.Add(userReportMetric.Name, userReportMetric2);
					}
					UserReportMetric userReportMetric3 = dictionary[userReportMetric.Name];
					userReportMetric3.Sample(userReportMetric.Average);
					dictionary[userReportMetric.Name] = userReportMetric3;
				}
			}
			if (base.AggregateMetrics == null)
			{
				base.AggregateMetrics = new List<UserReportMetric>();
			}
			foreach (KeyValuePair<string, UserReportMetric> keyValuePair in dictionary)
			{
				base.AggregateMetrics.Add(keyValuePair.Value);
			}
			base.AggregateMetrics.Sort(new UserReport.UserReportMetricSorter());
		}

		// Token: 0x06002347 RID: 9031 RVA: 0x000DEDAC File Offset: 0x000DCFAC
		public void Fix()
		{
			base.AggregateMetrics = base.AggregateMetrics ?? new List<UserReportMetric>();
			this.Attachments = this.Attachments ?? new List<UserReportAttachment>();
			this.ClientMetrics = this.ClientMetrics ?? new List<UserReportMetric>();
			this.DeviceMetadata = this.DeviceMetadata ?? new List<UserReportNamedValue>();
			base.Dimensions = base.Dimensions ?? new List<UserReportNamedValue>();
			this.Events = this.Events ?? new List<UserReportEvent>();
			this.Fields = this.Fields ?? new List<UserReportNamedValue>();
			this.Measures = this.Measures ?? new List<UserReportMeasure>();
			this.Screenshots = this.Screenshots ?? new List<UserReportScreenshot>();
		}

		// Token: 0x06002348 RID: 9032 RVA: 0x000DEE78 File Offset: 0x000DD078
		public string GetDimensionsString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			for (int i = 0; i < base.Dimensions.Count; i++)
			{
				UserReportNamedValue userReportNamedValue = base.Dimensions[i];
				stringBuilder.Append(userReportNamedValue.Name);
				stringBuilder.Append(": ");
				stringBuilder.Append(userReportNamedValue.Value);
				if (i != base.Dimensions.Count - 1)
				{
					stringBuilder.Append(", ");
				}
			}
			return stringBuilder.ToString();
		}

		// Token: 0x06002349 RID: 9033 RVA: 0x000DEEF8 File Offset: 0x000DD0F8
		public void RemoveScreenshots(int maximumWidth, int maximumHeight, int totalBytes, int ignoreCount)
		{
			int num = 0;
			for (int i = this.Screenshots.Count; i > 0; i--)
			{
				if (i >= ignoreCount)
				{
					UserReportScreenshot userReportScreenshot = this.Screenshots[i];
					num += userReportScreenshot.DataBase64.Length;
					if (num > totalBytes)
					{
						break;
					}
					if (userReportScreenshot.Width > maximumWidth || userReportScreenshot.Height > maximumHeight)
					{
						this.Screenshots.RemoveAt(i);
					}
				}
			}
		}

		// Token: 0x0600234A RID: 9034 RVA: 0x000DEF64 File Offset: 0x000DD164
		public UserReportPreview ToPreview()
		{
			return new UserReportPreview
			{
				AggregateMetrics = ((base.AggregateMetrics != null) ? base.AggregateMetrics.ToList<UserReportMetric>() : null),
				ContentLength = base.ContentLength,
				Dimensions = ((base.Dimensions != null) ? base.Dimensions.ToList<UserReportNamedValue>() : null),
				ExpiresOn = base.ExpiresOn,
				Identifier = base.Identifier,
				IPAddress = base.IPAddress,
				ProjectIdentifier = base.ProjectIdentifier,
				ReceivedOn = base.ReceivedOn,
				Summary = base.Summary,
				Thumbnail = base.Thumbnail
			};
		}

		// Token: 0x02000351 RID: 849
		private class UserReportMetricSorter : IComparer<UserReportMetric>
		{
			// Token: 0x0600234B RID: 9035 RVA: 0x000DF00E File Offset: 0x000DD20E
			public int Compare(UserReportMetric x, UserReportMetric y)
			{
				return string.Compare(x.Name, y.Name, StringComparison.Ordinal);
			}
		}
	}
}
