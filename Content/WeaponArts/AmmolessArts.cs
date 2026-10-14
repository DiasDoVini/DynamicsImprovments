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
	/// Generic art for ranged weapons that need no ammo at all: with nothing to spend, the art just
	/// lets the weapon run, firing its own shot fifteen times over.
	/// </summary>
	public class FreeFire : WeaponArt
	{
		/// <summary>A ranged weapon that makes its own shots: no pouch, no stack, no cost.</summary>
		internal static bool IsAmmoless(Item item)
		{
			return item.damage > 0
				&& item.shoot > ProjectileID.None
				&& item.useAmmo == AmmoID.None
				&& !item.consumable
				&& item.useStyle == ItemUseStyleID.Shoot
				&& item.CountsAsClass(DamageClass.Ranged)
				&& item.fishingPole <= 0;
		}

		public override bool AppliesTo(Item item) => IsAmmoless(item);

		public override int GetCooldown(Player player, Item item) => 300;

		public override void Activate(Player player, Item item)
		{
			StartHeldArt<FreeFireBurst>(player, item, 1f, 1f);
		}
	}

	/// <summary>
	/// Harpoon: what a harpoon is actually for. In an enemy the line drags the enemy back; in the
	/// ground it drags the player over instead.
	/// </summary>
	public class Grapple : WeaponArt
	{
		private const float DamageMultiplier = 2.5f;
		private const float Speed = 24f;

		public override int Priority => 1;

		public override bool AppliesTo(Item item) => item.type == ItemID.Harpoon;

		public override int GetCooldown(Player player, Item item) => 180;

		public override bool CanActivate(Player player, Item item)
		{
			return player.ownedProjectileCounts[ModContent.ProjectileType<HarpoonHook>()] == 0;
		}

		public override void Activate(Player player, Item item)
		{
			Vector2 direction = AimDirection(player);

			player.ChangeDir(direction.X >= 0f ? 1 : -1);

			Projectile.NewProjectile(player.GetSource_ItemUse(item), player.MountedCenter + direction * 20f, direction * Speed,
				ModContent.ProjectileType<HarpoonHook>(), (int)(player.GetWeaponDamage(item) * DamageMultiplier),
				player.GetWeaponKnockback(item) * 2f, player.whoAmI);

			player.GetModPlayer<WeaponArtPlayer>().StartPose(direction, 14);
			SoundEngine.PlaySound(SoundID.Item1, player.Center);
		}
	}

	/// <summary>
	/// Piranha Gun: the school answers all at once. While it lasts, every shot lets more fish out,
	/// up to ten of them latched on at the same time.
	/// </summary>
	public class Frenzy : WeaponArt
	{
		private const int BuffTime = 12 * 60;

		public override int Priority => 1;

		public override bool AppliesTo(Item item) => item.type == ItemID.PiranhaGun;

		public override int GetCooldown(Player player, Item item) => 600;

		public override void Activate(Player player, Item item)
		{
			player.AddBuff(ModContent.BuffType<FeedingFrenzy>(), BuffTime);

			Vector2 direction = AimDirection(player);

			player.ChangeDir(direction.X >= 0f ? 1 : -1);
			player.GetModPlayer<WeaponArtPlayer>().StartPose(direction, 16);

			SoundEngine.PlaySound(SoundID.Item95, player.Center);

			if (Main.dedServ)
			{
				return;
			}

			for (int i = 0; i < 30; i++)
			{
				Dust water = Dust.NewDustPerfect(player.MountedCenter + Main.rand.NextVector2Circular(30f, 30f), DustID.Water,
					Main.rand.NextVector2Circular(5f, 5f), 100, default, 1.5f);
				water.noGravity = true;
			}
		}
	}

	/// <summary>
	/// Toxikarp: a whole tide of bubbles at once, and gas left hanging wherever each one bursts.
	/// </summary>
	public class ToxicTide : WeaponArt
	{
		private const int Bubbles = 10;
		private const float Fan = 0.7f;
		private const float DamageMultiplier = 1.3f;

		public override int Priority => 1;

		public override bool AppliesTo(Item item) => item.type == ItemID.Toxikarp;

		public override int GetCooldown(Player player, Item item) => 420;

		public override void Activate(Player player, Item item)
		{
			Vector2 direction = AimDirection(player);
			Vector2 from = player.MountedCenter + direction * 24f;
			int damage = (int)(player.GetWeaponDamage(item) * DamageMultiplier);

			player.ChangeDir(direction.X >= 0f ? 1 : -1);

			for (int i = 0; i < Bubbles; i++)
			{
				Vector2 velocity = direction.RotatedBy((i - (Bubbles - 1) / 2f) * (Fan / Bubbles) * 2f)
					* item.shootSpeed * Main.rand.NextFloat(0.7f, 1.3f);

				Projectile.NewProjectile(player.GetSource_ItemUse(item), from, velocity,
					ModContent.ProjectileType<ToxicBurst>(), damage, player.GetWeaponKnockback(item), player.whoAmI);
			}

			player.GetModPlayer<WeaponArtPlayer>().StartPose(direction, 14);
			SoundEngine.PlaySound(item.UseSound, player.Center);
		}
	}

	/// <summary>
	/// Painter's Paintball Gun: a painting tool wearing a gun's clothes. One press coats a whole
	/// round of blocks and walls around the cursor.
	/// </summary>
	public class CoatOfPaint : WeaponArt
	{
		private const int Radius = 12;
		private const int PaintSpent = 12;

		public override int Priority => 1;

		public override bool AppliesTo(Item item) => item.type == ItemID.PainterPaintballGun;

		public override int GetCooldown(Player player, Item item) => 300;

		public override void Activate(Player player, Item item)
		{
			// The paint in the bag decides the colour; with none, the gun does what it always does.
			int slot = FindPaint(player);
			byte color = slot >= 0 ? player.inventory[slot].paint : (byte)0;

			Paint(Main.MouseWorld, color, player);

			if (slot >= 0)
			{
				Spend(player, slot);
			}

			Vector2 direction = AimDirection(player);

			player.ChangeDir(direction.X >= 0f ? 1 : -1);
			player.GetModPlayer<WeaponArtPlayer>().StartPose(direction, 14);

			SoundEngine.PlaySound(SoundID.Item1, player.Center);
		}

		/// <summary>Everything within reach of the cursor gets a coat.</summary>
		private static void Paint(Vector2 target, byte color, Player player)
		{
			Point center = target.ToTileCoordinates();

			for (int x = -Radius; x <= Radius; x++)
			{
				for (int y = -Radius; y <= Radius; y++)
				{
					int tileX = center.X + x;
					int tileY = center.Y + y;

					if (x * x + y * y > Radius * Radius || !WorldGen.InWorld(tileX, tileY, 10))
					{
						continue;
					}

					// Without paint of its own the gun keeps throwing whatever colour comes out.
					byte shade = color > PaintID.None ? color : (byte)Main.rand.Next(PaintID.RedPaint, PaintID.ShadowPaint);

					WorldGen.paintTile(tileX, tileY, shade, broadCast: true);
					WorldGen.paintWall(tileX, tileY, shade, broadCast: true);
				}
			}

			if (!Main.dedServ)
			{
				for (int i = 0; i < 40; i++)
				{
					Vector2 at = target + Main.rand.NextVector2Circular(Radius * 16f, Radius * 16f);

					Dust splatter = Dust.NewDustPerfect(at, DustID.Confetti, Vector2.Zero, 100, default, 1.3f);
					splatter.noGravity = true;
				}
			}
		}

		/// <summary>The first paint in the bag, or -1 when there is none.</summary>
		private static int FindPaint(Player player)
		{
			for (int i = 0; i < Main.InventorySlotsTotal; i++)
			{
				if (player.inventory[i].stack > 0 && player.inventory[i].paint > PaintID.None)
				{
					return i;
				}
			}

			return -1;
		}

		/// <summary>A coat that wide costs a dozen buckets.</summary>
		private static void Spend(Player player, int slot)
		{
			if (IsPhantomActivation)
			{
				return;
			}

			player.inventory[slot].stack -= PaintSpent;

			if (player.inventory[slot].stack <= 0)
			{
				player.inventory[slot].TurnToAir();
			}
		}
	}

	/// <summary>
	/// Confetti Gun: it deals no damage at all, so the art does not pretend otherwise. One enormous
	/// burst that leaves everything nearby too dizzy to fight straight.
	/// </summary>
	public class Party : WeaponArt
	{
		private const int Confetti = 50;
		private const float Radius = 420f;
		private const int ConfusionTime = 6 * 60;
		private const int LuckTime = 30 * 60;

		public override int Priority => 1;

		public override bool AppliesTo(Item item) => item.type == ItemID.ConfettiGun;

		public override int GetCooldown(Player player, Item item) => 600;

		public override void Activate(Player player, Item item)
		{
			for (int i = 0; i < Confetti; i++)
			{
				Vector2 velocity = (MathHelper.TwoPi * i / Confetti).ToRotationVector2().RotatedByRandom(0.2f)
					* Main.rand.NextFloat(4f, 13f);

				Projectile.NewProjectile(player.GetSource_ItemUse(item), player.MountedCenter, velocity,
					ProjectileID.ConfettiGun, 0, 0f, player.whoAmI);
			}

			// Nobody fights well in the middle of a party.
			foreach (NPC npc in Main.ActiveNPCs)
			{
				if (!npc.friendly && !npc.boss && Vector2.Distance(npc.Center, player.MountedCenter) < Radius)
				{
					npc.AddBuff(BuffID.Confused, ConfusionTime);
				}
			}

			player.AddBuff(BuffID.Lucky, LuckTime);

			SoundEngine.PlaySound(SoundID.Item92, player.Center);
			player.GetModPlayer<WeaponArtPlayer>().StartPose(AimDirection(player), 16);
		}
	}
}
