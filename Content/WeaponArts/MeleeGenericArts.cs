using DynamicsImprovments.Common.WeaponArts;
using DynamicsImprovments.Content.Projectiles;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace DynamicsImprovments.Content.WeaponArts
{
	/// <summary>Generic art for every yoyo: a guard of yoyos circling the player.</summary>
	public class Orbit : WeaponArt
	{
		private const int Yoyos = 3;
		private const float DamageMultiplier = 0.8f;

		public override bool AppliesTo(Item item)
		{
			return (item.type < ItemID.Sets.Yoyo.Length && ItemID.Sets.Yoyo[item.type]) || IsYoyoProjectile(item.shoot);
		}

		// Catches modded yoyos that reuse the vanilla yoyo AI but were not added to the set.
		private static bool IsYoyoProjectile(int type)
		{
			return type > ProjectileID.None
				&& ContentSamples.ProjectilesByType.TryGetValue(type, out Projectile sample)
				&& sample.aiStyle == ProjAIStyleID.Yoyo;
		}

		public override int GetCooldown(Player player, Item item) => 420;

		public override bool CanActivate(Player player, Item item)
		{
			return player.ownedProjectileCounts[ModContent.ProjectileType<OrbitingYoyo>()] == 0;
		}

		public override void Activate(Player player, Item item)
		{
			int damage = (int)(player.GetWeaponDamage(item) * DamageMultiplier);

			for (int i = 0; i < Yoyos; i++)
			{
				Projectile.NewProjectile(player.GetSource_ItemUse(item), player.Center, Vector2.Zero,
					ModContent.ProjectileType<OrbitingYoyo>(), damage, player.GetWeaponKnockback(item), player.whoAmI,
					item.type, MathHelper.TwoPi * i / Yoyos);
			}

			SoundEngine.PlaySound(SoundID.Item1 with { Pitch = 0.4f }, player.Center);
		}
	}

	/// <summary>Generic art for every flail: spin it overhead and slam the ground.</summary>
	public class SeismicSlam : WeaponArt
	{
		public override bool AppliesTo(Item item)
		{
			return item.damage > 0
				&& item.CountsAsClass(DamageClass.Melee)
				&& item.shoot > ProjectileID.None
				&& ContentSamples.ProjectilesByType.TryGetValue(item.shoot, out Projectile sample)
				&& sample.aiStyle == ProjAIStyleID.Flail;
		}

		public override int GetCooldown(Player player, Item item) => 150;

		public override void Activate(Player player, Item item)
		{
			StartHeldArt<FlailSlam>(player, item, 1.5f, 1.5f);
		}
	}

	/// <summary>Generic art for every boomerang: one that bounces from enemy to enemy.</summary>
	public class Ricochet : WeaponArt
	{
		private const float DamageMultiplier = 1.2f;

		public override bool AppliesTo(Item item)
		{
			return item.damage > 0
				&& item.CountsAsClass(DamageClass.Melee)
				&& item.shoot > ProjectileID.None
				&& ContentSamples.ProjectilesByType.TryGetValue(item.shoot, out Projectile sample)
				&& sample.aiStyle == ProjAIStyleID.Boomerang;
		}

		public override int GetCooldown(Player player, Item item) => 180;

		public override bool CanActivate(Player player, Item item)
		{
			return player.ownedProjectileCounts[ModContent.ProjectileType<RicochetBoomerang>()] == 0;
		}

		public override void Activate(Player player, Item item)
		{
			Vector2 direction = AimDirection(player);
			int damage = (int)(player.GetWeaponDamage(item) * DamageMultiplier);

			player.ChangeDir(direction.X >= 0f ? 1 : -1);

			Projectile.NewProjectile(player.GetSource_ItemUse(item), player.MountedCenter, direction * 15f,
				ModContent.ProjectileType<RicochetBoomerang>(), damage, player.GetWeaponKnockback(item), player.whoAmI, item.type);

			player.GetModPlayer<WeaponArtPlayer>().StartPose(direction, 12);
			SoundEngine.PlaySound(SoundID.Item1 with { Pitch = 0.2f }, player.Center);
		}
	}
}
