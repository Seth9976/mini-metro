using System;
using System.Globalization;
using PlayFab.Internal;

namespace PlayFab.Json
{
	// Token: 0x0200003A RID: 58
	public class SimpleJsonInstance : ISerializerPlugin, IPlayFabPlugin
	{
		// Token: 0x060003AA RID: 938 RVA: 0x0001363E File Offset: 0x0001183E
		public T DeserializeObject<T>(string json)
		{
			return PlayFabSimpleJson.DeserializeObject<T>(json, SimpleJsonInstance.ApiSerializerStrategy);
		}

		// Token: 0x060003AB RID: 939 RVA: 0x0001364B File Offset: 0x0001184B
		public T DeserializeObject<T>(string json, object jsonSerializerStrategy)
		{
			return PlayFabSimpleJson.DeserializeObject<T>(json, (IJsonSerializerStrategy)jsonSerializerStrategy);
		}

		// Token: 0x060003AC RID: 940 RVA: 0x00013659 File Offset: 0x00011859
		public object DeserializeObject(string json)
		{
			return PlayFabSimpleJson.DeserializeObject(json, typeof(object), SimpleJsonInstance.ApiSerializerStrategy);
		}

		// Token: 0x060003AD RID: 941 RVA: 0x00013670 File Offset: 0x00011870
		public string SerializeObject(object json)
		{
			return PlayFabSimpleJson.SerializeObject(json, SimpleJsonInstance.ApiSerializerStrategy);
		}

		// Token: 0x060003AE RID: 942 RVA: 0x0001367D File Offset: 0x0001187D
		public string SerializeObject(object json, object jsonSerializerStrategy)
		{
			return PlayFabSimpleJson.SerializeObject(json, (IJsonSerializerStrategy)jsonSerializerStrategy);
		}

		// Token: 0x04000348 RID: 840
		public static SimpleJsonInstance.PlayFabSimpleJsonCuztomization ApiSerializerStrategy = new SimpleJsonInstance.PlayFabSimpleJsonCuztomization();

		// Token: 0x0200003B RID: 59
		public class PlayFabSimpleJsonCuztomization : PocoJsonSerializerStrategy
		{
			// Token: 0x060003B1 RID: 945 RVA: 0x00013698 File Offset: 0x00011898
			public override object DeserializeObject(object value, Type type)
			{
				string text = value as string;
				if (text == null)
				{
					return base.DeserializeObject(value, type);
				}
				Type underlyingType = Nullable.GetUnderlyingType(type);
				if (underlyingType != null)
				{
					return this.DeserializeObject(value, underlyingType);
				}
				if (type.GetTypeInfo().IsEnum)
				{
					return Enum.Parse(type, (string)value, true);
				}
				double num;
				if (type == typeof(DateTime))
				{
					DateTime dateTime;
					if (DateTime.TryParseExact(text, PlayFabUtil._defaultDateTimeFormats, CultureInfo.InvariantCulture, PlayFabUtil.DateTimeStyles, out dateTime))
					{
						return dateTime;
					}
				}
				else if (type == typeof(DateTimeOffset))
				{
					DateTimeOffset dateTimeOffset;
					if (DateTimeOffset.TryParseExact(text, PlayFabUtil._defaultDateTimeFormats, CultureInfo.InvariantCulture, PlayFabUtil.DateTimeStyles, out dateTimeOffset))
					{
						return dateTimeOffset;
					}
				}
				else if (type == typeof(TimeSpan) && double.TryParse(text, out num))
				{
					return TimeSpan.FromSeconds(num);
				}
				return base.DeserializeObject(value, type);
			}

			// Token: 0x060003B2 RID: 946 RVA: 0x00013784 File Offset: 0x00011984
			protected override bool TrySerializeKnownTypes(object input, out object output)
			{
				if (input.GetType().GetTypeInfo().IsEnum)
				{
					output = input.ToString();
					return true;
				}
				if (input is DateTime)
				{
					output = ((DateTime)input).ToString(PlayFabUtil._defaultDateTimeFormats[2], CultureInfo.InvariantCulture);
					return true;
				}
				if (input is DateTimeOffset)
				{
					output = ((DateTimeOffset)input).ToString(PlayFabUtil._defaultDateTimeFormats[2], CultureInfo.InvariantCulture);
					return true;
				}
				if (input is TimeSpan)
				{
					output = ((TimeSpan)input).TotalSeconds;
					return true;
				}
				return base.TrySerializeKnownTypes(input, out output);
			}
		}
	}
}
