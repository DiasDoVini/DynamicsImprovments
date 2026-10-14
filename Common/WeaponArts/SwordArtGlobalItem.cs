using DynamicsImprovments.Content.Projectiles;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace DynamicsImprovments.Common.WeaponArts
{
	/// <summary>
	/// Sword arts that change what an ordinary swing does while they last: the Starfury's step and
	/// the Light's Bane's wave both hang off the swing itself.
	/// </summary>
	public class SwordArtGlobalItem : GlobalItem
	{
		private const float StepRange = 8 * 16f;
		private const float StarDamage = 1.2f;
		private const float WaveSpeed = 13f;
		private const float WaveDamage = 0.8f;

		public override bool AppliesToEntity(Item item, bool lateInstantiation)
		{
			return item.type == ItemID.Starfury || item.type == ItemID.LightsBane;
		}

		public override bool? UseItem(Item item, Player player)
		{
			if (player.whoAmI != Main.myPlayer)
			{
				return null;
			}

			WeaponArtPlayer art = player.GetModPlayer<WeaponArtPlayer>();

			if (item.type == ItemID.Starfury && art.StarStep && art.TakeStep())
			{
				Step(player, item);
			}

			if (item.type == ItemID.LightsBane && art.DarkOmen)
			{
				Throw(player, item);
			}

			return null;
		}

		/// <summary>
		/// A hop toward the cursor, no further than the sword's own reach into open air, leaving one
		/// of the sword's stars where the player stood.
		/// </summary>
		private static void Step(Player player, Item item)
		{
			Vector2 from = player.MountedCenter;
			Vector2 toCursor = Main.MouseWorld - from;
			float distance = MathHelper.Min(toCursor.Length(), StepRange);
			Vector2 landing = player.position + toCursor.SafeNormalize(Vector2.UnitX) * distance;

			// Never step into a wall: back off until the ground lets the player stand there.
			while (distance > 16f && Collision.SolidCollision(landing, player.width, player.height))
			{
				distance -= 16f;
				landing = player.position + toCursor.SafeNormalize(Vector2.UnitX) * distance;
			}

			if (distance <= 16f)
			{
				return;
			}

			player.position = landing;
			player.fallStart = (int)(player.position.Y / 16f);

			Projectile.NewProjectile(player.GetSource_ItemUse(item), from, new Vector2(0f, -2f),
				item.shoot, (int)(player.GetWeaponDamage(item) * StarDamage), player.GetWeaponKnockback(item), player.whoAmI);

			SoundEngine.PlaySound(SoundID.Item9 with { Pitch = 0.4f }, from);

			if (Main.dedServ)
			{
				return;
			}

			// A line of light between where the player was and where they are now.
			for (int i = 0; i < 16; i++)
			{
				Vector2 at = Vector2.Lerp(from, player.MountedCenter, i / 16f);

				Dust trail = Dust.NewDustPerfect(at, DustID.YellowStarfish, Vector2.Zero, 100, default, 1.4f);
				trail.noGravity = true;
			}
		}

		/// <summary>A wave of shadow thrown off the blade, in whatever direction it was swung.</summary>
		private static void Throw(Player player, Item item)
		{
			Vector2 direction = (Main.MouseWorld - player.MountedCenter).SafeNormalize(Vector2.UnitX * player.direction);

			Projectile.NewProjectile(player.GetSource_ItemUse(item), player.MountedCenter, direction * WaveSpeed,
				ModContent.ProjectileType<ShadowWave>(), (int)(player.GetWeaponDamage(item) * WaveDamage),
				player.GetWeaponKnockback(item), player.whoAmI);
		}
	}
}
