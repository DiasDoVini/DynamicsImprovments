using DynamicsImprovments.Common.WeaponArts;
using DynamicsImprovments.Content.Buffs;
using DynamicsImprovments.Content.Projectiles;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;
using Terraria.ModLoader;

namespace DynamicsImprovments.Content.WeaponArts
{
	/// <summary>Flairon: catch an enemy on the flail head and drown it in a bubble while held.</summary>
	public class WaterPrisonArt : WeaponArt
	{
		public override int Priority => 1;

		public override bool AppliesTo(Item item) => item.type == ItemID.Flairon;

		public override int GetCooldown(Player player, Item item) => 240;

		public override void Activate(Player player, Item item)
		{
			StartHeldArt<FlairSnare>(player, item, 1.4f, 1f);
		}
	}

	/// <summary>Flying Knife: five knives at the cursor's command instead of one.</summary>
	public class Swarm : WeaponArt
	{
		private const int Knives = 5;
		private const float DamageMultiplier = 0.9f;

		public override int Priority => 1;

		public override bool AppliesTo(Item item) => item.type == ItemID.FlyingKnife;

		public override int GetCooldown(Player player, Item item) => 360;

		public override bool CanActivate(Player player, Item item)
		{
			return player.ownedProjectileCounts[ModContent.ProjectileType<SwarmKnife>()] == 0;
		}

		public override void Activate(Player player, Item item)
		{
			Vector2 direction = AimDirection(player);
			int damage = (int)(player.GetWeaponDamage(item) * DamageMultiplier);

			player.ChangeDir(direction.X >= 0f ? 1 : -1);

			for (int i = 0; i < Knives; i++)
			{
				Vector2 velocity = direction.RotatedBy((i - (Knives - 1) / 2f) * 0.2f) * 16f;

				Projectile.NewProjectile(player.GetSource_ItemUse(item), player.MountedCenter, velocity,
					ModContent.ProjectileType<SwarmKnife>(), damage, player.GetWeaponKnockback(item), player.whoAmI, item.type, i);
			}

			player.GetModPlayer<WeaponArtPlayer>().StartPose(direction, 12);
			SoundEngine.PlaySound(SoundID.Item1 with { Pitch = 0.4f }, player.Center);
		}
	}

	/// <summary>Shadowflame Knife: eight knives that hunt on their own.</summary>
	public class ShadowSwarm : WeaponArt
	{
		public override int Priority => 1;

		public override bool AppliesTo(Item item) => item.type == ItemID.ShadowFlameKnife;

		public override int GetCooldown(Player player, Item item) => 300;

		public override void Activate(Player player, Item item)
		{
			StartHeldArt<ShadowflameVolley>(player, item, 1.1f, 1f);
		}
	}

	/// <summary>Terragrim: its cuts fly at the cursor for as long as the key is held.</summary>
	public class FlyingSlashes : WeaponArt
	{
		public override int Priority => 1;

		public override bool AppliesTo(Item item) => item.type == ItemID.Terragrim;

		public override int GetCooldown(Player player, Item item) => 300;

		public override void Activate(Player player, Item item)
		{
			StartHeldArt<TerragrimFlurry>(player, item, 0.9f, 1f);
		}
	}

	/// <summary>Arkhalis: two minutes of six times the speed and twice the bite.</summary>
	public class FinalCutArt : WeaponArt
	{
		private const int BuffTime = 2 * 60 * 60;

		public override int Priority => 1;

		public override bool AppliesTo(Item item) => item.type == ItemID.Arkhalis;

		public override int GetCooldown(Player player, Item item) => 5 * 60 * 60;

		public override void Activate(Player player, Item item)
		{
			player.AddBuff(ModContent.BuffType<FinalCut>(), BuffTime);
			SoundEngine.PlaySound(SoundID.Item29, player.Center);

			if (Main.dedServ)
			{
				return;
			}

			for (int i = 0; i < 24; i++)
			{
				Dust glint = Dust.NewDustPerfect(player.Center, DustID.SilverCoin, Main.rand.NextVector2Circular(6f, 6f), 0, default, 1.3f);
				glint.noGravity = true;
			}
		}
	}

	/// <summary>Solar Eruption: reach past the sky and pull a meteor down on the cursor.</summary>
	public class MeteorHunter : WeaponArt
	{
		public override int Priority => 1;

		public override bool AppliesTo(Item item) => item.type == ItemID.SolarEruption;

		public override int GetCooldown(Player player, Item item) => 420;

		public override void Activate(Player player, Item item)
		{
			StartHeldArt<SolarTether>(player, item, 3f, 2f);
		}
	}

	/// <summary>Daybreak: one spear, and ten more where it lands.</summary>
	public class Apocalypse : WeaponArt
	{
		private const float DamageMultiplier = 2f;

		public override int Priority => 1;

		public override bool AppliesTo(Item item) => item.type == ItemID.DayBreak;

		public override int GetCooldown(Player player, Item item) => 300;

		public override void Activate(Player player, Item item)
		{
			StartHeldArt<DaybreakCharge>(player, item, DamageMultiplier, 1f);
		}
	}

	/// <summary>Zenith: the blades it was forged from answer, circle, fly, and the sky rains swords.</summary>
	public class SwordBrothers : WeaponArt
	{
		public override int Priority => 1;

		public override bool AppliesTo(Item item) => item.type == ItemID.Zenith;

		public override int GetCooldown(Player player, Item item) => 600;

		public override bool CanActivate(Player player, Item item)
		{
			return player.ownedProjectileCounts[ModContent.ProjectileType<ZenithCircle>()] == 0;
		}

		public override void Activate(Player player, Item item)
		{
			StartHeldArt<ZenithCircle>(player, item, 2f, 1.5f);
		}
	}

	/// <summary>Phantom Phoenix: five birds at once instead of one.</summary>
	public class PhoenixNova : WeaponArt
	{
		private const int Phoenixes = 5;
		private const float DamageMultiplier = 1.2f;
		private const float Speed = 15f;

		public override int Priority => 1;

		public override bool AppliesTo(Item item) => item.type == ItemID.DD2PhoenixBow;

		public override int GetCooldown(Player player, Item item) => 300;

		public override void Activate(Player player, Item item)
		{
			Vector2 direction = AimDirection(player);
			int damage = (int)(player.GetWeaponDamage(item) * DamageMultiplier);
			int bird = ProjectileID.DD2PhoenixBowShot;

			player.ChangeDir(direction.X >= 0f ? 1 : -1);

			for (int i = 0; i < Phoenixes; i++)
			{
				Vector2 velocity = direction.RotatedBy((i - (Phoenixes - 1) / 2f) * 0.22f) * Speed;

				Projectile.NewProjectile(player.GetSource_ItemUse(item), player.MountedCenter, velocity,
					bird, damage, player.GetWeaponKnockback(item), player.whoAmI);
			}

			player.GetModPlayer<WeaponArtPlayer>().StartPose(direction, 12);
			SoundEngine.PlaySound(SoundID.Item20 with { Pitch = -0.2f }, player.Center);
		}
	}

	/// <summary>Phantasm: hold to gather one concentrated vortex shot, with a sniper's view.</summary>
	public class PhantomNote : WeaponArt
	{
		private const float DamageMultiplier = 2.5f;

		public override int Priority => 1;

		public override bool AppliesTo(Item item) => item.type == ItemID.Phantasm;

		public override int GetCooldown(Player player, Item item) => 300;

		public override void Activate(Player player, Item item)
		{
			StartHeldArt<PhantomCharge>(player, item, DamageMultiplier, 1.5f);
		}
	}
}
