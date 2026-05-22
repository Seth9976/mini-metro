using System;
using System.Collections.Generic;

// Token: 0x020002D0 RID: 720
public class StorableTypeHandlerRegistry
{
	// Token: 0x06001E88 RID: 7816 RVA: 0x000CC394 File Offset: 0x000CA594
	public void RegisterHandler<T>(IStorableTypeHandler storableTypeHandler) where T : IStorable
	{
		this._typeHandlers[typeof(T)] = storableTypeHandler;
	}

	// Token: 0x06001E89 RID: 7817 RVA: 0x000CC3AC File Offset: 0x000CA5AC
	public IStorableTypeHandler GetHandlerForType(Type storableType)
	{
		foreach (KeyValuePair<Type, IStorableTypeHandler> keyValuePair in this._typeHandlers)
		{
			if (keyValuePair.Key.IsAssignableFrom(storableType))
			{
				return keyValuePair.Value;
			}
		}
		return null;
	}

	// Token: 0x06001E8A RID: 7818 RVA: 0x000CC414 File Offset: 0x000CA614
	public IStorableTypeHandler GetHandlerForFilename(string filename, out string playerId, out string deviceId)
	{
		foreach (IStorableTypeHandler storableTypeHandler in this._typeHandlers.Values)
		{
			if (storableTypeHandler.IsFilenameRecognized(filename, out playerId, out deviceId))
			{
				return storableTypeHandler;
			}
		}
		playerId = null;
		deviceId = null;
		return null;
	}

	// Token: 0x06001E8B RID: 7819 RVA: 0x000CC480 File Offset: 0x000CA680
	public bool IsFilenameRecognized(string filename, out string playerId, out string deviceId)
	{
		return this.GetHandlerForFilename(filename, out playerId, out deviceId) != null;
	}

	// Token: 0x06001E8C RID: 7820 RVA: 0x000CC490 File Offset: 0x000CA690
	public bool IsFilenameRecognized(string filename)
	{
		string text;
		string text2;
		return this.IsFilenameRecognized(filename, out text, out text2);
	}

	// Token: 0x06001E8D RID: 7821 RVA: 0x000CC4A8 File Offset: 0x000CA6A8
	public IStorableTypeHandler GetHandlerForStorable(IStorable storable)
	{
		return this.GetHandlerForType(storable.GetType());
	}

	// Token: 0x06001E8E RID: 7822 RVA: 0x000CC4B6 File Offset: 0x000CA6B6
	public IStorableTypeHandler GetHandlerForType<T>()
	{
		return this.GetHandlerForType(typeof(T));
	}

	// Token: 0x17000792 RID: 1938
	// (get) Token: 0x06001E8F RID: 7823 RVA: 0x000CC4C8 File Offset: 0x000CA6C8
	public static StorableTypeHandlerRegistry Instance
	{
		get
		{
			if (StorableTypeHandlerRegistry.instance == null)
			{
				StorableTypeHandlerRegistry.instance = new StorableTypeHandlerRegistry();
				StorableTypeHandlerRegistry.instance.RegisterHandler<ProfileData>(new ProfileDataStorableTypeHandler());
				if (Platform.Instance.CanStoreArchivesInCloud)
				{
					StorableTypeHandlerRegistry.instance.RegisterHandler<GameArchive>(new GameArchiveStorableTypeHandler());
				}
			}
			return StorableTypeHandlerRegistry.instance;
		}
	}

	// Token: 0x040014DE RID: 5342
	private readonly Dictionary<Type, IStorableTypeHandler> _typeHandlers = new Dictionary<Type, IStorableTypeHandler>();

	// Token: 0x040014DF RID: 5343
	private static StorableTypeHandlerRegistry instance;
}
