using System;
using Unity.Profiling;
using Unity.Profiling.LowLevel;
using Unity.Profiling.LowLevel.Unsafe;
using UnityEngine.Scripting;

namespace UnityEngine.Profiling
{
	// Token: 0x02000163 RID: 355
	[UsedByNativeCode]
	public sealed class Recorder
	{
		// Token: 0x0600079C RID: 1948 RVA: 0x0000E0C8 File Offset: 0x0000C2C8
		internal Recorder()
		{
		}

		// Token: 0x0600079D RID: 1949 RVA: 0x00011F10 File Offset: 0x00010110
		internal Recorder(ProfilerRecorderHandle handle)
		{
			bool flag = !handle.Valid;
			if (!flag)
			{
				this.m_RecorderCPU = new ProfilerRecorder(handle, 1, (ProfilerRecorderOptions)153);
				bool flag2 = (ProfilerRecorderHandle.GetDescription(handle).Flags & MarkerFlags.SampleGPU) > MarkerFlags.Default;
				if (flag2)
				{
					this.m_RecorderGPU = new ProfilerRecorder(handle, 1, (ProfilerRecorderOptions)217);
				}
			}
		}

		// Token: 0x0600079E RID: 1950 RVA: 0x00011F74 File Offset: 0x00010174
		~Recorder()
		{
			this.m_RecorderCPU.Dispose();
			this.m_RecorderGPU.Dispose();
		}

		// Token: 0x17000177 RID: 375
		// (set) Token: 0x0600079F RID: 1951 RVA: 0x00011FB8 File Offset: 0x000101B8
		public bool enabled
		{
			set
			{
				this.SetEnabled(value);
			}
		}

		// Token: 0x17000178 RID: 376
		// (get) Token: 0x060007A0 RID: 1952 RVA: 0x00011FC4 File Offset: 0x000101C4
		public long elapsedNanoseconds
		{
			get
			{
				bool flag = !this.m_RecorderCPU.Valid;
				long num;
				if (flag)
				{
					num = 0L;
				}
				else
				{
					num = this.m_RecorderCPU.LastValue;
				}
				return num;
			}
		}

		// Token: 0x060007A1 RID: 1953 RVA: 0x00011FF8 File Offset: 0x000101F8
		private void SetEnabled(bool state)
		{
			if (state)
			{
				this.m_RecorderCPU.Start();
				bool valid = this.m_RecorderGPU.Valid;
				if (valid)
				{
					this.m_RecorderGPU.Start();
				}
			}
			else
			{
				this.m_RecorderCPU.Stop();
				bool valid2 = this.m_RecorderGPU.Valid;
				if (valid2)
				{
					this.m_RecorderGPU.Stop();
				}
			}
		}

		// Token: 0x0400055B RID: 1371
		internal static Recorder s_InvalidRecorder = new Recorder();

		// Token: 0x0400055C RID: 1372
		private ProfilerRecorder m_RecorderCPU;

		// Token: 0x0400055D RID: 1373
		private ProfilerRecorder m_RecorderGPU;
	}
}
