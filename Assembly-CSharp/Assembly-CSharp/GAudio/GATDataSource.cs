using System;

namespace GAudio
{
	// Token: 0x0200042C RID: 1068
	public class GATDataSource : IDisposable
	{
		// Token: 0x06002B46 RID: 11078 RVA: 0x001024A4 File Offset: 0x001006A4
		public GATDataSource(GATData data)
		{
			this.SetData(data);
		}

		// Token: 0x06002B47 RID: 11079 RVA: 0x001024B3 File Offset: 0x001006B3
		public void Seek(int samplePos)
		{
			this._nextIndex = (double)samplePos;
			if (samplePos >= this._data.Count)
			{
				this._nextIndex = 0.0;
			}
		}

		// Token: 0x17000A81 RID: 2689
		// (get) Token: 0x06002B48 RID: 11080 RVA: 0x001024DA File Offset: 0x001006DA
		public int Length
		{
			get
			{
				return this._data.Count;
			}
		}

		// Token: 0x06002B49 RID: 11081 RVA: 0x001024E7 File Offset: 0x001006E7
		public void SetData(GATData data)
		{
			this._nextIndex = 0.0;
			if (this._data != null)
			{
				this._data.Release();
			}
			this._data = data;
			if (data != null)
			{
				data.Retain();
			}
		}

		// Token: 0x17000A82 RID: 2690
		// (get) Token: 0x06002B4A RID: 11082 RVA: 0x0010251B File Offset: 0x0010071B
		public int NextIndex
		{
			get
			{
				return (int)this._nextIndex;
			}
		}

		// Token: 0x06002B4B RID: 11083 RVA: 0x00102524 File Offset: 0x00100724
		public int GetResampledData(GATData target, int targetLength, int offsetInTarget, double pitch, ref bool endOfData)
		{
			double num = this._nextIndex + pitch * (double)(targetLength - 1);
			int num2 = (int)num;
			int num3 = Math.Sign(pitch);
			if (num - (double)num2 > 0.0)
			{
				num2 += num3;
			}
			if (num2 >= this._data.Count - 1)
			{
				targetLength = (int)(((double)(this._data.Count - 1) - this._nextIndex) / pitch);
				if (this._data.ParentArray != null)
				{
					target.ResampleCopyFrom(this._data.ParentArray, this._nextIndex + (double)this._data.MemOffset, targetLength, offsetInTarget, pitch);
				}
				else
				{
					target.ResampleCopyFrom(this._data.ParentArray16, this._nextIndex + (double)this._data.MemOffset, targetLength, offsetInTarget, pitch);
				}
				endOfData = true;
				return targetLength;
			}
			if (num2 < 0)
			{
				targetLength = -(int)((this._nextIndex - 1.0) / pitch) + 1;
				if (this._data.ParentArray != null)
				{
					target.ResampleCopyFrom(this._data.ParentArray, this._nextIndex + (double)this._data.MemOffset, targetLength, offsetInTarget, pitch);
				}
				else
				{
					target.ResampleCopyFrom(this._data.ParentArray16, this._nextIndex + (double)this._data.MemOffset, targetLength, offsetInTarget, pitch);
				}
				endOfData = true;
				return targetLength;
			}
			if (this._data.ParentArray != null)
			{
				target.ResampleCopyFrom(this._data.ParentArray, this._nextIndex + (double)this._data.MemOffset, targetLength, offsetInTarget, pitch);
			}
			else
			{
				target.ResampleCopyFrom(this._data.ParentArray16, this._nextIndex + (double)this._data.MemOffset, targetLength, offsetInTarget, pitch);
			}
			this._nextIndex = num + pitch;
			return targetLength;
		}

		// Token: 0x06002B4C RID: 11084 RVA: 0x001026E8 File Offset: 0x001008E8
		public int GetData(GATData target, int targetLength, int offsetInTarget, bool reverse = false)
		{
			int num = (int)this._nextIndex;
			int num2 = (reverse ? (-1) : 1);
			int num3 = num + targetLength * num2;
			if (num3 >= this._data.Count)
			{
				targetLength = this._data.Count - num;
			}
			else if (num3 < 0)
			{
				targetLength = num + 1;
				num3 = 0;
			}
			if (!reverse)
			{
				if (this._data.ParentArray != null)
				{
					target.CopyFrom(this._data.ParentArray, offsetInTarget, num + this._data.MemOffset, targetLength);
				}
				else
				{
					target.CopyFrom(this._data.ParentArray16, offsetInTarget, num + this._data.MemOffset, targetLength);
				}
			}
			else
			{
				if (this._data.ParentArray != null)
				{
					target.CopyFrom(this._data.ParentArray, offsetInTarget, num3 + this._data.MemOffset, targetLength);
				}
				else
				{
					target.CopyFrom(this._data.ParentArray16, offsetInTarget, num3 + this._data.MemOffset, targetLength);
				}
				target.Reverse(offsetInTarget, targetLength);
			}
			this._nextIndex = (double)num3;
			return targetLength;
		}

		// Token: 0x06002B4D RID: 11085 RVA: 0x001027EB File Offset: 0x001009EB
		public void Dispose()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
		}

		// Token: 0x06002B4E RID: 11086 RVA: 0x001027FA File Offset: 0x001009FA
		protected virtual void Dispose(bool explicitly)
		{
			if (this._disposed)
			{
				return;
			}
			if (this._data != null)
			{
				this._data.Release();
			}
			this._disposed = true;
		}

		// Token: 0x06002B4F RID: 11087 RVA: 0x00102820 File Offset: 0x00100A20
		~GATDataSource()
		{
			this.Dispose(false);
		}

		// Token: 0x04001D47 RID: 7495
		private GATData _data;

		// Token: 0x04001D48 RID: 7496
		private double _nextIndex;

		// Token: 0x04001D49 RID: 7497
		private bool _disposed;
	}
}
