using System;
using System.Collections.Generic;
using UnityEngine;

namespace Metro
{
	// Token: 0x020003F3 RID: 1011
	public class Resolution : IComparable<Resolution>, IEquatable<Resolution>
	{
		// Token: 0x06002969 RID: 10601 RVA: 0x000FC826 File Offset: 0x000FAA26
		public Resolution(Resolution resolution)
		{
			this.Width = resolution.width;
			this.Height = resolution.height;
		}

		// Token: 0x0600296A RID: 10602 RVA: 0x000FC848 File Offset: 0x000FAA48
		public Resolution(int width, int height)
		{
			this.Width = width;
			this.Height = height;
		}

		// Token: 0x0600296B RID: 10603 RVA: 0x000FC85E File Offset: 0x000FAA5E
		public int CompareTo(Resolution compareResolution)
		{
			if (compareResolution == null)
			{
				return 1;
			}
			if (this.Width == compareResolution.Width)
			{
				if (this.Height <= compareResolution.Height)
				{
					return -1;
				}
				return 1;
			}
			else
			{
				if (this.Width <= compareResolution.Width)
				{
					return -1;
				}
				return 1;
			}
		}

		// Token: 0x0600296C RID: 10604 RVA: 0x000FC896 File Offset: 0x000FAA96
		public override int GetHashCode()
		{
			return this.Width * 10000 + this.Height;
		}

		// Token: 0x0600296D RID: 10605 RVA: 0x000FC8AB File Offset: 0x000FAAAB
		public bool Equals(Resolution compareResolution)
		{
			return this.Width == compareResolution.Width && this.Height == compareResolution.Height;
		}

		// Token: 0x170009FD RID: 2557
		// (get) Token: 0x0600296E RID: 10606 RVA: 0x000FC8CB File Offset: 0x000FAACB
		// (set) Token: 0x0600296F RID: 10607 RVA: 0x000FC8D3 File Offset: 0x000FAAD3
		public int Width { get; private set; }

		// Token: 0x170009FE RID: 2558
		// (get) Token: 0x06002970 RID: 10608 RVA: 0x000FC8DC File Offset: 0x000FAADC
		// (set) Token: 0x06002971 RID: 10609 RVA: 0x000FC8E4 File Offset: 0x000FAAE4
		public int Height { get; private set; }

		// Token: 0x06002972 RID: 10610 RVA: 0x000FC8F0 File Offset: 0x000FAAF0
		public static List<Resolution> GetResolutions()
		{
			if (Resolution.resolutions.Count == 0)
			{
				if (Screen.resolutions.Length != 0 && Display.displays.Length != 0)
				{
					Debug.Log("Resolution: Rebuilding resolutions from Unity's list ({0} resolutions found).", new object[] { Screen.resolutions.Length });
					HashSet<Resolution> hashSet = new HashSet<Resolution>();
					foreach (Resolution resolution in Screen.resolutions)
					{
						Debug.Log("Resolution: Found {0}x{1}.", new object[] { resolution.width, resolution.height });
						if (resolution.width >= Resolution.MinWidth && resolution.height >= Resolution.MinHeight)
						{
							hashSet.Add(new Resolution(resolution));
						}
					}
					Resolution.resolutions.AddRange(hashSet);
				}
				if (Resolution.resolutions.Count == 0)
				{
					int activeDisplayIndex = NativeExtensions.getActiveDisplayIndex();
					if (activeDisplayIndex >= 0 && activeDisplayIndex < NativeExtensions.getDisplayCount())
					{
						Debug.Log("Resolution: Unity's list is invalid, adding native resolution.");
						int displayWidth = NativeExtensions.getDisplayWidth(activeDisplayIndex);
						int displayHeight = NativeExtensions.getDisplayHeight(activeDisplayIndex);
						if (displayWidth >= Resolution.MinWidth && displayHeight >= Resolution.MinHeight)
						{
							Resolution.resolutions.Add(new Resolution(displayWidth, displayHeight));
						}
					}
				}
				if (Resolution.resolutions.Count == 0)
				{
					Debug.Log("Resolution: Unity's list is invalid, adding fallback resolution.");
					Resolution.resolutions.Add(new Resolution(1024, 768));
				}
				Resolution.resolutions.Sort();
			}
			return Resolution.resolutions;
		}

		// Token: 0x06002973 RID: 10611 RVA: 0x000FCA65 File Offset: 0x000FAC65
		public static void ClearResolutions()
		{
			Resolution.resolutions.Clear();
		}

		// Token: 0x04001C64 RID: 7268
		public static int MinWidth = 800;

		// Token: 0x04001C65 RID: 7269
		public static int MinHeight = 600;

		// Token: 0x04001C66 RID: 7270
		private static List<Resolution> resolutions = new List<Resolution>();
	}
}
