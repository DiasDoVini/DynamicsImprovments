using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace DynamicsImprovments.Common.WeaponArts
{
	/// <summary>
	/// Throwing weapons are their own ammo: there is no pouch to draw from, so an art that throws
	/// several at once has to take them out of the stack in hand itself.
	/// </summary>
	public static class ThrownWeapons
	{
		/// <summary>A consumable thrown weapon: shuriken, knife, javelin, snowball and the like.</summary>
		public static bool IsThrown(Item item)
		{
			return item.consumable
				&& item.damage > 0
				&& item.shoot > ProjectileID.None
				&& item.useAmmo == AmmoID.None
				&& item.noMelee
				&& item.createTile == -1
				&& !item.accessory
				&& !IsBomb(item)
				&& item.CountsAsClass(DamageClass.Ranged);
		}

		/// <summary>Bombs, dynamite and grenades: also thrown, but there the blast is the weapon.</summary>
		public static bool IsBomb(Item item)
		{
			return item.consumable
				&& item.shoot > ProjectileID.None
				&& item.type < ItemID.Sets.ItemsThatCountAsBombsForDemolitionistToSpawn.Length
				&& ItemID.Sets.ItemsThatCountAsBombsForDemolitionistToSpawn[item.type];
		}

		/// <summary>How many of them are left to throw, at most.</summary>
		public static int Available(Item item, int wanted) => System.Math.Min(wanted, System.Math.Max(item.stack, 0));

		/// <summary>
		/// Throws one out of the stack in hand and returns the projectile, or -1 when there is nothing
		/// left. A clone throws borrowed copies: it never empties the player's stack.
		/// </summary>
		public static int Throw(Player player, Item item, Vector2 from, Vector2 velocity, float damageMultiplier, bool free)
		{
			if (item.IsAir || (!free && item.stack <= 0))
			{
				return -1;
			}

			// Read everything off the item first: spending the last one turns it to air.
			int shoot = item.shoot;
			int damage = (int)(player.GetWeaponDamage(item) * damageMultiplier);
			float knockback = player.GetWeaponKnockback(item);
			var source = player.GetSource_ItemUse(item);

			if (!free)
			{
				item.stack--;

				if (item.stack <= 0)
				{
					item.TurnToAir();
				}
			}

			return Projectile.NewProjectile(source, from, velocity, shoot, damage, knockback, player.whoAmI);
		}
	}
}
