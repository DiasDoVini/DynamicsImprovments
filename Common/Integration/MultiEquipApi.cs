using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ModLoader;

namespace DynamicsImprovments.Common.Integration
{
	/// <summary>
	/// Talks to the MultiEquip mod through Mod.Call, so this mod builds and runs with or without it.
	/// Everything here returns a harmless default when MultiEquip is missing or too old.
	/// <para/>
	/// The calls, all answered by MultiEquip:
	/// <list type="bullet">
	/// <item>"ApiVersion" -> int</item>
	/// <item>"MultiEquipActive", Player -> bool (module worn and the V toggle on)</item>
	/// <item>"GetOrderTwins", Player, Item -> Item[] (grid items of the same Order, amulet worn)</item>
	/// <item>"GetCompanionPosition", Player, Item -> Vector2? (where that item's copy floats)</item>
	/// <item>"SummonCompanions", Player, Item, int -> bool (show the copies for N ticks)</item>
	/// </list>
	/// </summary>
	public static class MultiEquipApi
	{
		public const int RequiredApiVersion = 1;

		private static readonly Item[] NoTwins = Array.Empty<Item>();

		private static Mod multiEquip;
		private static int apiVersion;

		/// <summary>True when MultiEquip is installed and speaks a version of the API we understand.</summary>
		public static bool Available => multiEquip != null && apiVersion >= RequiredApiVersion;

		public static void Load()
		{
			if (!ModLoader.TryGetMod("MultiEquip", out multiEquip))
			{
				return;
			}

			apiVersion = Call<int>("ApiVersion");

			if (apiVersion < RequiredApiVersion)
			{
				// Installed but older than the API this mod needs: treat it as absent.
				ModContent.GetInstance<DynamicsImprovments>().Logger.Info(
					$"MultiEquip found with API version {apiVersion}; {RequiredApiVersion} or newer is needed for Art of War integration.");
			}
		}

		public static void Unload()
		{
			multiEquip = null;
			apiVersion = 0;
		}

		/// <summary>
		/// True while the player is actually using MultiEquip, which takes the middle mouse button
		/// over for its own slots.
		/// </summary>
		public static bool IsActive(Player player)
		{
			return Available && player != null && Call<bool>("MultiEquipActive", player);
		}

		/// <summary>Other items of the same Order as the weapon: the ones whose copies fight alongside it.</summary>
		public static IReadOnlyList<Item> GetTwins(Player player, Item weapon)
		{
			if (!Available || player == null || weapon == null || weapon.IsAir)
			{
				return NoTwins;
			}

			return Call<Item[]>("GetOrderTwins", player, weapon) ?? NoTwins;
		}

		/// <summary>Where a twin's floating copy is, so its art can come from the copy instead of the player.</summary>
		public static Vector2? CompanionPosition(Player player, Item twin)
		{
			return Available ? Call<Vector2?>("GetCompanionPosition", player, twin) : null;
		}

		/// <summary>Asks MultiEquip to keep the copies out for a while, even though no item is being used.</summary>
		public static void SummonCompanions(Player player, Item weapon, int ticks)
		{
			if (Available)
			{
				Call<bool>("SummonCompanions", player, weapon, ticks);
			}
		}

		private static T Call<T>(params object[] args)
		{
			try
			{
				return multiEquip.Call(args) is T value ? value : default;
			}
			catch (Exception exception)
			{
				// A mismatched or broken API must never take the arts down with it.
				ModContent.GetInstance<DynamicsImprovments>().Logger.Warn($"MultiEquip call '{args[0]}' failed: {exception.Message}");
				return default;
			}
		}
	}
}
