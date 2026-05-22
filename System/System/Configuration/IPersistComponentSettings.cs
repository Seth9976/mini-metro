using System;

namespace System.Configuration
{
	/// <summary>Defines standard functionality for controls or libraries that store and retrieve application settings.</summary>
	/// <filterpriority>2</filterpriority>
	// Token: 0x02000143 RID: 323
	public interface IPersistComponentSettings
	{
		/// <summary>Gets or sets a value indicating whether the control should automatically persist its application settings properties.</summary>
		/// <returns>true if the control should automatically persist its state; otherwise, false.</returns>
		/// <filterpriority>2</filterpriority>
		// Token: 0x17000131 RID: 305
		// (get) Token: 0x0600067B RID: 1659
		// (set) Token: 0x0600067C RID: 1660
		bool SaveSettings { get; set; }

		/// <summary>Gets or sets the value of the application settings key for the current instance of the control.</summary>
		/// <returns>A <see cref="T:System.String" /> containing the settings key for the current instance of the control.</returns>
		/// <filterpriority>2</filterpriority>
		// Token: 0x17000132 RID: 306
		// (get) Token: 0x0600067D RID: 1661
		// (set) Token: 0x0600067E RID: 1662
		string SettingsKey { get; set; }

		/// <summary>Reads the control's application settings into their corresponding properties and updates the control's state.</summary>
		/// <filterpriority>2</filterpriority>
		// Token: 0x0600067F RID: 1663
		void LoadComponentSettings();

		/// <summary>Resets the control's application settings properties to their default values.</summary>
		/// <filterpriority>1</filterpriority>
		// Token: 0x06000680 RID: 1664
		void ResetComponentSettings();

		/// <summary>Persists the control's application settings properties.</summary>
		/// <filterpriority>2</filterpriority>
		// Token: 0x06000681 RID: 1665
		void SaveComponentSettings();
	}
}
