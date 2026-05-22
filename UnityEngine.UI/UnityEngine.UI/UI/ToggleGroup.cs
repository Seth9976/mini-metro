using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine.EventSystems;

namespace UnityEngine.UI
{
	// Token: 0x0200006B RID: 107
	[AddComponentMenu("UI/Toggle Group", 31)]
	[DisallowMultipleComponent]
	public class ToggleGroup : UIBehaviour
	{
		// Token: 0x1700014D RID: 333
		// (get) Token: 0x060004B1 RID: 1201 RVA: 0x00014BFD File Offset: 0x00012DFD
		// (set) Token: 0x060004B2 RID: 1202 RVA: 0x00014C05 File Offset: 0x00012E05
		public bool allowSwitchOff
		{
			get
			{
				return this.m_AllowSwitchOff;
			}
			set
			{
				this.m_AllowSwitchOff = value;
			}
		}

		// Token: 0x060004B3 RID: 1203 RVA: 0x00014C0E File Offset: 0x00012E0E
		protected ToggleGroup()
		{
		}

		// Token: 0x060004B4 RID: 1204 RVA: 0x00014C21 File Offset: 0x00012E21
		protected override void Start()
		{
			this.EnsureValidState();
			base.Start();
		}

		// Token: 0x060004B5 RID: 1205 RVA: 0x00014C2F File Offset: 0x00012E2F
		protected override void OnEnable()
		{
			this.EnsureValidState();
			base.OnEnable();
		}

		// Token: 0x060004B6 RID: 1206 RVA: 0x00014C3D File Offset: 0x00012E3D
		private void ValidateToggleIsInGroup(Toggle toggle)
		{
			if (toggle == null || !this.m_Toggles.Contains(toggle))
			{
				throw new ArgumentException(string.Format("Toggle {0} is not part of ToggleGroup {1}", new object[] { toggle, this }));
			}
		}

		// Token: 0x060004B7 RID: 1207 RVA: 0x00014C74 File Offset: 0x00012E74
		public void NotifyToggleOn(Toggle toggle, bool sendCallback = true)
		{
			this.ValidateToggleIsInGroup(toggle);
			for (int i = 0; i < this.m_Toggles.Count; i++)
			{
				if (!(this.m_Toggles[i] == toggle))
				{
					if (sendCallback)
					{
						this.m_Toggles[i].isOn = false;
					}
					else
					{
						this.m_Toggles[i].SetIsOnWithoutNotify(false);
					}
				}
			}
		}

		// Token: 0x060004B8 RID: 1208 RVA: 0x00014CDB File Offset: 0x00012EDB
		public void UnregisterToggle(Toggle toggle)
		{
			if (this.m_Toggles.Contains(toggle))
			{
				this.m_Toggles.Remove(toggle);
			}
		}

		// Token: 0x060004B9 RID: 1209 RVA: 0x00014CF8 File Offset: 0x00012EF8
		public void RegisterToggle(Toggle toggle)
		{
			if (!this.m_Toggles.Contains(toggle))
			{
				this.m_Toggles.Add(toggle);
			}
		}

		// Token: 0x060004BA RID: 1210 RVA: 0x00014D14 File Offset: 0x00012F14
		public void EnsureValidState()
		{
			if (!this.allowSwitchOff && !this.AnyTogglesOn() && this.m_Toggles.Count != 0)
			{
				this.m_Toggles[0].isOn = true;
				this.NotifyToggleOn(this.m_Toggles[0], true);
			}
			IEnumerable<Toggle> enumerable = this.ActiveToggles();
			if (enumerable.Count<Toggle>() > 1)
			{
				Toggle firstActiveToggle = this.GetFirstActiveToggle();
				foreach (Toggle toggle in enumerable)
				{
					if (!(toggle == firstActiveToggle))
					{
						toggle.isOn = false;
					}
				}
			}
		}

		// Token: 0x060004BB RID: 1211 RVA: 0x00014DC0 File Offset: 0x00012FC0
		public bool AnyTogglesOn()
		{
			return this.m_Toggles.Find((Toggle x) => x.isOn) != null;
		}

		// Token: 0x060004BC RID: 1212 RVA: 0x00014DF2 File Offset: 0x00012FF2
		public IEnumerable<Toggle> ActiveToggles()
		{
			return this.m_Toggles.Where((Toggle x) => x.isOn);
		}

		// Token: 0x060004BD RID: 1213 RVA: 0x00014E20 File Offset: 0x00013020
		public Toggle GetFirstActiveToggle()
		{
			IEnumerable<Toggle> enumerable = this.ActiveToggles();
			if (enumerable.Count<Toggle>() <= 0)
			{
				return null;
			}
			return enumerable.First<Toggle>();
		}

		// Token: 0x060004BE RID: 1214 RVA: 0x00014E48 File Offset: 0x00013048
		public void SetAllTogglesOff(bool sendCallback = true)
		{
			bool allowSwitchOff = this.m_AllowSwitchOff;
			this.m_AllowSwitchOff = true;
			if (sendCallback)
			{
				for (int i = 0; i < this.m_Toggles.Count; i++)
				{
					this.m_Toggles[i].isOn = false;
				}
			}
			else
			{
				for (int j = 0; j < this.m_Toggles.Count; j++)
				{
					this.m_Toggles[j].SetIsOnWithoutNotify(false);
				}
			}
			this.m_AllowSwitchOff = allowSwitchOff;
		}

		// Token: 0x04000229 RID: 553
		[SerializeField]
		private bool m_AllowSwitchOff;

		// Token: 0x0400022A RID: 554
		protected List<Toggle> m_Toggles = new List<Toggle>();
	}
}
