using DynamicsImprovments.Common.Freeze;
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
	/// <summary>
	/// Generic art for magic that is kept going by holding it: for a while the channel costs no mana
	/// at all and bites half again as hard.
	/// </summary>
	public class TranceArt : WeaponArt
	{
		private const int BuffTime = 8 * 60;

		public override bool AppliesTo(Item item) => WeaponArtPlayer.IsChannelledMagic(item);

		public override int GetCooldown(Player player, Item item) => 600;

		public override void Activate(Player player, Item item)
		{
			player.AddBuff(ModContent.BuffType<Trance>(), BuffTime);

			SoundEngine.PlaySound(SoundID.Item29 with { Pitch = 0.4f }, player.Center);

			if (Main.dedServ)
			{
				return;
			}

			for (int i = 0; i < 26; i++)
			{
				Vector2 at = player.MountedCenter + Main.rand.NextVector2Circular(40f, 40f);

				Dust mana = Dust.NewDustPerfect(at, DustID.MagicMirror, (player.MountedCenter - at) * 0.06f, 100, default, 1.4f);
				mana.noGravity = true;
			}
		}
	}

	/// <summary>Magic Missile: three missiles steered together instead of the single one.</summary>
	public class GuidedSalvo : WeaponArt
	{
		private const int Missiles = 3;
		private const float DamageMultiplier = 1.5f;
		private const float Fan = 0.35f;
		private const float Speed = 11f;

		public override int Priority => 1;

		public override bool AppliesTo(Item item) => item.type == ItemID.MagicMissile;

		public override bool CanActivate(Player player, Item item) => player.CheckMana(item);

		public override int GetCooldown(Player player, Item item) => 300;

		public override void Activate(Player player, Item item)
		{
			player.CheckMana(item, pay: true);

			ChannelledArts.LaunchMissiles(player, item, Missiles, Fan, Speed, DamageMultiplier);
		}
	}

	/// <summary>Flamelash: one missile that sets light to everything it flies over.</summary>
	public class AshTrail : WeaponArt
	{
		private const float DamageMultiplier = 2f;
		private const float Speed = 11f;

		// How often the missile drops fire on the floor under it.
		private const int ScorchInterval = 24;

		public override int Priority => 1;

		public override bool AppliesTo(Item item) => item.type == ItemID.Flamelash;

		public override bool CanActivate(Player player, Item item) => player.CheckMana(item);

		public override int GetCooldown(Player player, Item item) => 300;

		public override void Activate(Player player, Item item)
		{
			player.CheckMana(item, pay: true);

			ChannelledArts.LaunchMissiles(player, item, 1, 0f, Speed, DamageMultiplier, ScorchInterval);
		}
	}

	/// <summary>Rainbow Rod: the rainbow splits into five that fan out and close back on the cursor.</summary>
	public class Prism : WeaponArt
	{
		private const int Rainbows = 5;
		private const float DamageMultiplier = 1.3f;
		private const float Fan = 1.1f;
		private const float Speed = 12f;

		public override int Priority => 1;

		public override bool AppliesTo(Item item) => item.type == ItemID.RainbowRod;

		public override bool CanActivate(Player player, Item item) => player.CheckMana(item);

		public override int GetCooldown(Player player, Item item) => 360;

		public override void Activate(Player player, Item item)
		{
			player.CheckMana(item, pay: true);

			ChannelledArts.LaunchMissiles(player, item, Rainbows, Fan, Speed, DamageMultiplier);
		}
	}

	/// <summary>Laser Machinegun: straight to full speed, with every shot bouncing onward.</summary>
	public class OpenBarrelArt : WeaponArt
	{
		private const float DamageMultiplier = 1.2f;

		public override int Priority => 1;

		public override bool AppliesTo(Item item) => item.type == ItemID.LaserMachinegun;

		public override bool CanActivate(Player player, Item item) => player.CheckMana(item);

		public override int GetCooldown(Player player, Item item) => 420;

		public override void Activate(Player player, Item item)
		{
			StartHeldArt<OpenBarrel>(player, item, DamageMultiplier, 1f);
		}
	}

	/// <summary>Charged Blaster Cannon: the charge is spent up front, and the beam digs in.</summary>
	public class Siege : WeaponArt
	{
		private const float DamageMultiplier = 0.9f;

		public override int Priority => 1;

		public override bool AppliesTo(Item item) => item.type == ItemID.ChargedBlasterCannon;

		public override bool CanActivate(Player player, Item item) => player.CheckMana(item);

		public override int GetCooldown(Player player, Item item) => 420;

		public override void Activate(Player player, Item item)
		{
			StartHeldArt<BlasterBeam>(player, item, DamageMultiplier, 1f);
		}
	}

	/// <summary>
	/// Medusa Head: one look that turns everything around the player to stone where it stands.
	/// </summary>
	public class StoneGaze : WeaponArt
	{
		private const float Radius = 420f;
		private const int StoneTime = 5 * 60;
		private const float DamageMultiplier = 2f;

		public override int Priority => 1;

		public override bool AppliesTo(Item item) => item.type == ItemID.MedusaHead;

		public override bool CanActivate(Player player, Item item) => player.CheckMana(item);

		public override int GetCooldown(Player player, Item item) => 480;

		public override void Activate(Player player, Item item)
		{
			player.CheckMana(item, pay: true);

			Projectile.NewProjectile(player.GetSource_ItemUse(item), player.MountedCenter, Vector2.Zero,
				ModContent.ProjectileType<LightBurst>(), (int)(player.GetWeaponDamage(item) * DamageMultiplier),
				player.GetWeaponKnockback(item), player.whoAmI, Radius);

			// Everything that met the gaze stops where it is.
			foreach (NPC npc in Main.ActiveNPCs)
			{
				if (!npc.friendly && !npc.dontTakeDamage && Vector2.Distance(npc.Center, player.MountedCenter) < Radius)
				{
					FreezeGlobalNPC.Freeze(npc, StoneTime);
				}
			}

			SoundEngine.PlaySound(SoundID.Item122, player.Center);
			player.GetModPlayer<WeaponArtPlayer>().StartPose(AimDirection(player), 16);
		}
	}

	/// <summary>Last Prism: twelve beams, each one burning an enemy of its own.</summary>
	public class TotalPrismArt : WeaponArt
	{
		private const float DamageMultiplier = 0.5f;

		public override int Priority => 1;

		public override bool AppliesTo(Item item) => item.type == ItemID.LastPrism;

		public override bool CanActivate(Player player, Item item) => player.CheckMana(item);

		public override int GetCooldown(Player player, Item item) => 600;

		public override void Activate(Player player, Item item)
		{
			StartHeldArt<TotalPrism>(player, item, DamageMultiplier, 1f);
		}
	}

	/// <summary>Shared by the three rods, which all throw the same kind of guided missile.</summary>
	internal static class ChannelledArts
	{
		internal static void LaunchMissiles(Player player, Item item, int count, float fan, float speed,
			float damageMultiplier, int scorchInterval = 0)
		{
			Vector2 direction = AimOf(player);
			int damage = (int)(player.GetWeaponDamage(item) * damageMultiplier);

			player.ChangeDir(direction.X >= 0f ? 1 : -1);

			for (int i = 0; i < count; i++)
			{
				float offset = count > 1 ? (i - (count - 1) / 2f) * (fan / count) * 2f : 0f;

				// The rod's own missile, with its own looks. Loose of the channel it hunts by itself.
				int index = Projectile.NewProjectile(player.GetSource_ItemUse(item), player.MountedCenter,
					direction.RotatedBy(offset) * speed, item.shoot, damage,
					player.GetWeaponKnockback(item), player.whoAmI);

				ArtEmpowerment.Empower(index, scorchInterval: scorchInterval);
			}

			player.GetModPlayer<WeaponArtPlayer>().StartPose(direction, 14);
			SoundEngine.PlaySound(item.UseSound, player.Center);
		}

		private static Vector2 AimOf(Player player)
		{
			return (Main.MouseWorld - player.MountedCenter).SafeNormalize(Vector2.UnitX * player.direction);
		}
	}
}
