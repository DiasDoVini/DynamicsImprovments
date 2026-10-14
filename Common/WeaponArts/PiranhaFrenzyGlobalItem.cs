using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace DynamicsImprovments.Common.WeaponArts
{
	/// <summary>
	/// While the Feeding Frenzy lasts, the Piranha Gun sends the whole school: every shot lets more
	/// fish out, up to ten in the water at once.
	/// </summary>
	public class PiranhaFrenzyGlobalItem : GlobalItem
	{
		private const int MaxPiranhas = 10;
		private const int ExtraPerShot = 3;
		private const float Spread = 0.35f;

		public override bool AppliesToEntity(Item item, bool lateInstantiation) => item.type == ItemID.PiranhaGun;

		public override bool Shoot(Item item, Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position,
			Vector2 velocity, int type, int damage, float knockback)
		{
			if (!player.GetModPlayer<WeaponArtPlayer>().PiranhaFrenzy)
			{
				return true;
			}

			// The shot itself still happens; these swim out alongside it, while there is room.
			for (int i = 0; i < ExtraPerShot; i++)
			{
				if (player.ownedProjectileCounts[type] + 1 >= MaxPiranhas)
				{
					break;
				}

				Projectile.NewProjectile(source, position, velocity.RotatedByRandom(Spread) * Main.rand.NextFloat(0.85f, 1.15f),
					type, damage, knockback, player.whoAmI);
			}

			return true;
		}
	}
}
