using System;

namespace System.Runtime.Serialization.Formatters.Binary
{
	// Token: 0x02000510 RID: 1296
	[Serializable]
	internal sealed class IntSizedArray : ICloneable
	{
		// Token: 0x0600293F RID: 10559 RVA: 0x000A6BAC File Offset: 0x000A4DAC
		public IntSizedArray()
		{
		}

		// Token: 0x06002940 RID: 10560 RVA: 0x000A6BD0 File Offset: 0x000A4DD0
		private IntSizedArray(IntSizedArray sizedArray)
		{
			this.objects = new int[sizedArray.objects.Length];
			sizedArray.objects.CopyTo(this.objects, 0);
			this.negObjects = new int[sizedArray.negObjects.Length];
			sizedArray.negObjects.CopyTo(this.negObjects, 0);
		}

		// Token: 0x06002941 RID: 10561 RVA: 0x000A6C46 File Offset: 0x000A4E46
		public object Clone()
		{
			return new IntSizedArray(this);
		}

		// Token: 0x17000596 RID: 1430
		internal int this[int index]
		{
			get
			{
				if (index < 0)
				{
					if (-index > this.negObjects.Length - 1)
					{
						return 0;
					}
					return this.negObjects[-index];
				}
				else
				{
					if (index > this.objects.Length - 1)
					{
						return 0;
					}
					return this.objects[index];
				}
			}
			set
			{
				if (index < 0)
				{
					if (-index > this.negObjects.Length - 1)
					{
						this.IncreaseCapacity(index);
					}
					this.negObjects[-index] = value;
					return;
				}
				if (index > this.objects.Length - 1)
				{
					this.IncreaseCapacity(index);
				}
				this.objects[index] = value;
			}
		}

		// Token: 0x06002944 RID: 10564 RVA: 0x000A6CD8 File Offset: 0x000A4ED8
		internal void IncreaseCapacity(int index)
		{
			try
			{
				if (index < 0)
				{
					int[] array = new int[Math.Max(this.negObjects.Length * 2, -index + 1)];
					Array.Copy(this.negObjects, 0, array, 0, this.negObjects.Length);
					this.negObjects = array;
				}
				else
				{
					int[] array2 = new int[Math.Max(this.objects.Length * 2, index + 1)];
					Array.Copy(this.objects, 0, array2, 0, this.objects.Length);
					this.objects = array2;
				}
			}
			catch (Exception)
			{
				throw new SerializationException(Environment.GetResourceString("Invalid BinaryFormatter stream."));
			}
		}

		// Token: 0x04001594 RID: 5524
		internal int[] objects = new int[16];

		// Token: 0x04001595 RID: 5525
		internal int[] negObjects = new int[4];
	}
}
