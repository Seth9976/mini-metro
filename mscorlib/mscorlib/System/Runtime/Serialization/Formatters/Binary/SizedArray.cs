using System;

namespace System.Runtime.Serialization.Formatters.Binary
{
	// Token: 0x0200050F RID: 1295
	[Serializable]
	internal sealed class SizedArray : ICloneable
	{
		// Token: 0x06002938 RID: 10552 RVA: 0x000A69D2 File Offset: 0x000A4BD2
		internal SizedArray()
		{
			this.objects = new object[16];
			this.negObjects = new object[4];
		}

		// Token: 0x06002939 RID: 10553 RVA: 0x000A69F3 File Offset: 0x000A4BF3
		internal SizedArray(int length)
		{
			this.objects = new object[length];
			this.negObjects = new object[length];
		}

		// Token: 0x0600293A RID: 10554 RVA: 0x000A6A14 File Offset: 0x000A4C14
		private SizedArray(SizedArray sizedArray)
		{
			this.objects = new object[sizedArray.objects.Length];
			sizedArray.objects.CopyTo(this.objects, 0);
			this.negObjects = new object[sizedArray.negObjects.Length];
			sizedArray.negObjects.CopyTo(this.negObjects, 0);
		}

		// Token: 0x0600293B RID: 10555 RVA: 0x000A6A71 File Offset: 0x000A4C71
		public object Clone()
		{
			return new SizedArray(this);
		}

		// Token: 0x17000595 RID: 1429
		internal object this[int index]
		{
			get
			{
				if (index < 0)
				{
					if (-index > this.negObjects.Length - 1)
					{
						return null;
					}
					return this.negObjects[-index];
				}
				else
				{
					if (index > this.objects.Length - 1)
					{
						return null;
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
				object obj = this.objects[index];
				this.objects[index] = value;
			}
		}

		// Token: 0x0600293E RID: 10558 RVA: 0x000A6B08 File Offset: 0x000A4D08
		internal void IncreaseCapacity(int index)
		{
			try
			{
				if (index < 0)
				{
					object[] array = new object[Math.Max(this.negObjects.Length * 2, -index + 1)];
					Array.Copy(this.negObjects, 0, array, 0, this.negObjects.Length);
					this.negObjects = array;
				}
				else
				{
					object[] array2 = new object[Math.Max(this.objects.Length * 2, index + 1)];
					Array.Copy(this.objects, 0, array2, 0, this.objects.Length);
					this.objects = array2;
				}
			}
			catch (Exception)
			{
				throw new SerializationException(Environment.GetResourceString("Invalid BinaryFormatter stream."));
			}
		}

		// Token: 0x04001592 RID: 5522
		internal object[] objects;

		// Token: 0x04001593 RID: 5523
		internal object[] negObjects;
	}
}
