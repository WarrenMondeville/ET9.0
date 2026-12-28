using System;
using System.Collections.Generic;

namespace Lemon.Server
{
	public static partial class RealmGateAddressHelper
	{
		public static StartSceneConfig GetGate(int zone, string account)
		{
			ulong hash = (ulong)account.GetLongHashCode();

			List<StartSceneConfig> zoneGates = GetGates(zone);
			if (zoneGates.Count == 0)
			{
				return null;
			}

			return zoneGates[(int)(hash % (ulong)zoneGates.Count)];
		}

		public static StartSceneConfig GetGate(int zone, long accountId)
		{
			List<StartSceneConfig> zoneGates = GetGates(zone);
			if (zoneGates == null || zoneGates.Count == 0)
			{
				return null;
			}
			int index = (int)((accountId.GetHashCode() & 0x7fffffff) % zoneGates.Count);
			return zoneGates[index];
		}

		public static StartSceneConfig GetRealm(int zone)
		{
			List<StartSceneConfig> realms = GetRealms(zone);
			if (realms != null && realms.Count > 0)
			{
				return realms[0];
			}
			return StartSceneConfigCategory.Instance.GetBySceneName(zone, "Realm");
		}

		private static List<StartSceneConfig> GetGates(int zone)
		{
			List<StartSceneConfig> zoneGates = GetByType(zone, SceneType.Gate);
			if (zoneGates.Count == 0 && zone != 1)
			{
				Log.Warning($"no gate config in zone {zone}, fallback to zone 1");
				zoneGates = GetByType(1, SceneType.Gate);
			}
			return zoneGates;
		}

		private static List<StartSceneConfig> GetRealms(int zone)
		{
			List<StartSceneConfig> realms = GetByType(zone, SceneType.Realm);
			if (realms.Count == 0 && zone != 1)
			{
				Log.Warning($"no realm config in zone {zone}, fallback to zone 1");
				realms = GetByType(1, SceneType.Realm);
			}
			return realms;
		}

		private static List<StartSceneConfig> GetByType(int zone, int sceneType)
		{
			try
			{
				return StartSceneConfigCategory.Instance.GetBySceneType(zone, sceneType);
			}
			catch (KeyNotFoundException)
			{
				return new List<StartSceneConfig>();
			}
		}
	}
}
