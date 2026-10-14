using System;
using DynamicsImprovments.Common.Effects;
using DynamicsImprovments.Content.Projectiles;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace DynamicsImprovments.Common.WeaponArts
{
	/// <summary>
	/// An art shared by every weapon made of the same stuff. The family says which weapons it covers
	/// and which colours it wears; the art itself is built out of the shapes in
	/// <see cref="ArtShape"/>, so a whole material costs one small file.
	/// </summary>
	public abstract class FamilyArt : WeaponArt
	{
		/// <summary>The weapons this family is made of.</summary>
		protected abstract int[] Weapons { get; }

		/// <summary>Which colours everything this art draws wears.</summary>
		protected abstract WeaponTheme Theme { get; }

		protected virtual int Cooldown => 300;

		protected virtual float DamageMultiplier => 1.5f;

		/// <summary>A family art always beats the generic art for its class.</summary>
		public override int Priority => 1;

		public override bool AppliesTo(Item item) => Array.IndexOf(Weapons, item.type) >= 0;

		public override int GetCooldown(Player player, Item item) => Cooldown;

		protected ArtPalette Palette => ArtPalette.Of(Theme);

		/// <summary>
		/// The colours this particular weapon wears. A family shares one art, but ebony and pearl are
		/// not the same colour of wood, so each weapon may lean its own way.
		/// </summary>
		protected virtual WeaponTheme ThemeFor(Item item) => Theme;

		/// <summary>Where the art is pointed, and the player turned to face it.</summary>
		protected static Vector2 Face(Player player)
		{
			Vector2 direction = AimDirection(player);

			player.ChangeDir(direction.X >= 0f ? 1 : -1);
			player.GetModPlayer<WeaponArtPlayer>().StartPose(direction, 14);

			return direction;
		}

		protected int Damage(Player player, Item item) => (int)(player.GetWeaponDamage(item) * DamageMultiplier);

		/// <summary>One of the family's cuts, thrown from the player.</summary>
		protected int Slash(Player player, Item item, Vector2 velocity, float span, float damageScale = 1f)
		{
			return Projectile.NewProjectile(player.GetSource_ItemUse(item), player.MountedCenter, velocity,
				ModContent.ProjectileType<ArtSlash>(), (int)(Damage(player, item) * damageScale),
				player.GetWeaponKnockback(item), player.whoAmI, (float)ThemeFor(item), span);
		}

		/// <summary>One of the family's shots. See <see cref="ArtBolt"/> for what behaviour means.</summary>
		protected int Bolt(Player player, Item item, Vector2 from, Vector2 velocity, float behaviour,
			int debuff = 0, float damageScale = 1f)
		{
			return Projectile.NewProjectile(player.GetSource_ItemUse(item), from, velocity,
				ModContent.ProjectileType<ArtBolt>(), (int)(Damage(player, item) * damageScale),
				player.GetWeaponKnockback(item), player.whoAmI, (float)ThemeFor(item), behaviour, debuff);
		}

		/// <summary>A patch of the family's weather, left standing somewhere.</summary>
		protected int Zone(Player player, Item item, Vector2 at, float radius, int debuff = 0, float damageScale = 1f)
		{
			return Projectile.NewProjectile(player.GetSource_ItemUse(item), at, Vector2.Zero,
				ModContent.ProjectileType<ArtZone>(), (int)(Damage(player, item) * damageScale),
				player.GetWeaponKnockback(item), player.whoAmI, (float)ThemeFor(item), radius, debuff);
		}

		/// <summary>A puff of the family's colours, for the moment the art goes off.</summary>
		protected void Burst(Vector2 at, int count = 24, float speed = 7f, int dust = DustID.AncientLight, WeaponTheme? theme = null)
		{
			if (Main.dedServ)
			{
				return;
			}

			for (int i = 0; i < count; i++)
			{
				Vector2 velocity = (MathHelper.TwoPi * i / count).ToRotationVector2() * Main.rand.NextFloat(speed * 0.4f, speed);

				Dust mote = Dust.NewDustPerfect(at, dust, velocity, 100, ArtPalette.Of(theme ?? Theme).Hot, 1.3f);
				mote.noGravity = true;
			}
		}

		protected static void Sound(SoundStyle style, Vector2 at) => SoundEngine.PlaySound(style, at);
	}
}
