using DynamicsImprovments.Common.WeaponArts;
using DynamicsImprovments.Content.Projectiles;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace DynamicsImprovments.Content.WeaponArts
{
	/// <summary>
	/// Muramasa's own art, overriding the longsword one: a quick draw that opens a sphere of cut
	/// space at the cursor, limited to three times the player's reach.
	/// </summary>
	public class DimensionalSlash : WeaponArt
	{
		// How many times the player's building reach the rift can open at.
		private const float ReachMultiplier = 3f;

		public override int Priority => 1;

		public override bool AppliesTo(Item item) => item.type == ItemID.Muramasa;

		public override int GetCooldown(Player player, Item item) => 180;

		public override void Activate(Player player, Item item)
		{
			int damage = player.GetWeaponDamage(item);

			StartHeldArt<IaidoDraw>(player, item, 0f, 0f);
			Projectile.NewProjectile(player.GetSource_ItemUse(item), RiftTarget(player), Vector2.Zero,
				ModContent.ProjectileType<DimensionalRift>(), damage, player.GetWeaponKnockback(item), player.whoAmI);

			SoundEngine.PlaySound(SoundID.Item1 with { Pitch = 0.6f }, player.Center);
		}

		/// <summary>The cursor, pulled back inside a box <see cref="ReachMultiplier"/> times the player's building reach.</summary>
		private static Vector2 RiftTarget(Player player)
		{
			float rangeX = ((Player.tileRangeX + player.blockRange) * 16f + player.width * 0.5f) * ReachMultiplier;
			float rangeY = ((Player.tileRangeY + player.blockRange) * 16f + player.height * 0.5f) * ReachMultiplier;
			Vector2 offset = Vector2.Clamp(Main.MouseWorld - player.Center, new Vector2(-rangeX, -rangeY), new Vector2(rangeX, rangeY));

			return player.Center + offset;
		}
	}
}
