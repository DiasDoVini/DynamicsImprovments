using DynamicsImprovments.Common.Effects;
using DynamicsImprovments.Common.WeaponArts;
using DynamicsImprovments.Content.Projectiles;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace DynamicsImprovments.Content.WeaponArts
{
	/// <summary>Grenade Launcher: the whole drum, walked across the ground.</summary>
	public class Bombardment : FamilyArt
	{
		private const int Shells = 6;
		private const float Step = 110f;
		private const float Radius = 120f;

		protected override WeaponTheme Theme => WeaponTheme.Jungle;

		protected override int Cooldown => 360;

		protected override float DamageMultiplier => 1.4f;

		protected override int[] Weapons => new int[] { ItemID.GrenadeLauncher };

		public override void Activate(Player player, Item item)
		{
			Vector2 direction = Face(player);

			for (int i = 1; i <= Shells; i++)
			{
				Zone(player, item, player.MountedCenter + direction * (i * Step), Radius, BuffID.OnFire, 0.9f);
			}

			ArtCamera.Shake(player.Center, 7f);
			Burst(player.MountedCenter, 20, 7f, DustID.Smoke);
			Sound(SoundID.Item62, player.Center);
		}
	}

	/// <summary>Venus Magnum: one round put through the whole line of them.</summary>
	public class MagnumRound : FamilyArt
	{
		private const float Speed = 34f;

		protected override WeaponTheme Theme => WeaponTheme.Jungle;

		protected override int Cooldown => 240;

		protected override float DamageMultiplier => 3f;

		protected override int[] Weapons => new int[] { ItemID.VenusMagnum };

		public override void Activate(Player player, Item item)
		{
			Vector2 direction = Face(player);

			int index = Bolt(player, item, player.MountedCenter, direction * Speed, 0f);

			if (index < Main.maxProjectiles)
			{
				Main.projectile[index].penetrate = -1;
				Main.projectile[index].timeLeft = 60;
				Main.projectile[index].netUpdate = true;
			}

			ArtCamera.Shake(player.Center, 5f);
			Burst(player.MountedCenter + direction * 30f, 14, 7f, DustID.GrassBlades);
			Sound(SoundID.Item36, player.Center);
		}
	}

	/// <summary>Nettle Burst: the bramble goes everywhere at once instead of one way.</summary>
	public class Bramble : FamilyArt
	{
		private const int Lines = 3;

		protected override WeaponTheme Theme => WeaponTheme.Jungle;

		protected override int Cooldown => 300;

		protected override float DamageMultiplier => 1.5f;

		protected override int[] Weapons => new int[] { ItemID.NettleBurst };

		public override bool CanActivate(Player player, Item item) => player.CheckMana(item);

		public override void Activate(Player player, Item item)
		{
			player.CheckMana(item, pay: true);

			Face(player);

			// Thorns out of the ground to both sides, and under the cursor as well.
			for (int i = 0; i < Lines; i++)
			{
				float way = i == 1 ? -1f : 1f;
				float x = i == 2 ? Main.MouseWorld.X : player.Bottom.X;

				Projectile.NewProjectile(player.GetSource_ItemUse(item), player.MountedCenter, Vector2.Zero,
					ModContent.ProjectileType<ThornRoots>(), Damage(player, item),
					player.GetWeaponKnockback(item), player.whoAmI, way, x, player.Bottom.Y);
			}

			Burst(player.MountedCenter, 22, 7f, DustID.GrassBlades);
			Sound(SoundID.Item8, player.Center);
		}
	}

	/// <summary>Leaf Blower: every leaf it has, all at once, in a wall.</summary>
	public class LeafStorm : FamilyArt
	{
		private const int Leaves = 20;
		private const float Speed = 18f;

		protected override WeaponTheme Theme => WeaponTheme.Chlorophyte;

		protected override int Cooldown => 330;

		protected override float DamageMultiplier => 1.1f;

		protected override int[] Weapons => new int[] { ItemID.LeafBlower };

		public override bool CanActivate(Player player, Item item) => player.CheckMana(item);

		public override void Activate(Player player, Item item)
		{
			player.CheckMana(item, pay: true);

			Vector2 direction = Face(player);

			for (int i = 0; i < Leaves; i++)
			{
				Vector2 velocity = direction.RotatedByRandom(0.7f) * Speed * Main.rand.NextFloat(0.7f, 1.3f);

				Bolt(player, item, player.MountedCenter, velocity, 1f, BuffID.Poisoned);
			}

			Burst(player.MountedCenter, 24, 8f, DustID.GrassBlades);
			Sound(SoundID.Item34, player.Center);
		}
	}

	/// <summary>Flower Pow: the flower is let off the vine and keeps swinging on its own.</summary>
	public class LooseFlower : FamilyArt
	{
		private const int Heads = 3;
		private const float Speed = 14f;

		protected override WeaponTheme Theme => WeaponTheme.Chlorophyte;

		protected override int Cooldown => 300;

		protected override float DamageMultiplier => 1.7f;

		protected override int[] Weapons => new int[] { ItemID.FlowerPow };

		public override void Activate(Player player, Item item)
		{
			Vector2 direction = Face(player);

			for (int i = 0; i < Heads; i++)
			{
				int index = Bolt(player, item, player.MountedCenter,
					direction.RotatedBy((i - 1) * 0.35f) * Speed, 3f, BuffID.Poisoned);

				if (index < Main.maxProjectiles)
				{
					Main.projectile[index].penetrate = -1;
					Main.projectile[index].timeLeft = 420;
					Main.projectile[index].netUpdate = true;
				}
			}

			Burst(player.MountedCenter, 18, 7f, DustID.GrassBlades);
			Sound(SoundID.Item1, player.Center);
		}
	}

	/// <summary>Wasp Gun / Pygmy Staff: the nest empties out for a while.</summary>
	public class JungleCall : FamilyArt
	{
		private const int Called = 6;
		private const int Lifetime = 20 * 60;

		protected override WeaponTheme Theme => WeaponTheme.Jungle;

		protected override int Cooldown => 480;

		protected override int[] Weapons => new int[] { ItemID.WaspGun, ItemID.PygmyStaff };

		public override bool CanActivate(Player player, Item item) => player.CheckMana(item);

		public override void Activate(Player player, Item item)
		{
			player.CheckMana(item, pay: true);

			Face(player);

			int summon = item.type == ItemID.PygmyStaff ? ProjectileID.Pygmy : ProjectileID.Wasp;

			for (int i = 0; i < Called; i++)
			{
				int index = Projectile.NewProjectile(player.GetSource_ItemUse(item),
					player.MountedCenter + Main.rand.NextVector2Circular(60f, 40f), Vector2.Zero,
					summon, Damage(player, item), player.GetWeaponKnockback(item), player.whoAmI);

				if (index < Main.maxProjectiles)
				{
					Main.projectile[index].minionSlots = 0f;
					Main.projectile[index].timeLeft = Lifetime;
					Main.projectile[index].netUpdate = true;
				}
			}

			Burst(player.MountedCenter, 22, 7f, DustID.JungleSpore);
			Sound(SoundID.Item44, player.Center);
		}
	}

	/// <summary>Possessed Hatchet: it goes hunting and does not come back until it is done.</summary>
	public class HuntingAxe : FamilyArt
	{
		private const int Axes = 5;
		private const float Speed = 17f;

		protected override WeaponTheme Theme => WeaponTheme.Beetle;

		protected override int Cooldown => 300;

		protected override float DamageMultiplier => 1.5f;

		protected override int[] Weapons => new int[] { ItemID.PossessedHatchet };

		public override void Activate(Player player, Item item)
		{
			Vector2 direction = Face(player);

			for (int i = 0; i < Axes; i++)
			{
				int index = Bolt(player, item, player.MountedCenter,
					direction.RotatedBy((i - 2) * 0.3f) * Speed, 1f);

				if (index < Main.maxProjectiles)
				{
					Main.projectile[index].penetrate = -1;
					Main.projectile[index].timeLeft = 480;
					Main.projectile[index].netUpdate = true;
				}
			}

			Burst(player.MountedCenter, 18, 7f, DustID.Stone);
			Sound(SoundID.Item1 with { Pitch = -0.2f }, player.Center);
		}
	}

	/// <summary>Heat Ray: the beam stops sweeping and simply stays on one place.</summary>
	public class HeatLance : FamilyArt
	{
		private const int Shots = 10;
		private const float Speed = 30f;

		protected override WeaponTheme Theme => WeaponTheme.Hellstone;

		protected override int Cooldown => 330;

		protected override float DamageMultiplier => 1.3f;

		protected override int[] Weapons => new int[] { ItemID.HeatRay };

		public override bool CanActivate(Player player, Item item) => player.CheckMana(item);

		public override void Activate(Player player, Item item)
		{
			player.CheckMana(item, pay: true);

			Vector2 direction = Face(player);

			for (int i = 0; i < Shots; i++)
			{
				int index = Bolt(player, item, player.MountedCenter + direction * (i * 20f),
					direction * Speed, 0f, BuffID.OnFire3);

				if (index < Main.maxProjectiles)
				{
					Main.projectile[index].penetrate = -1;
					Main.projectile[index].timeLeft = 40;
					Main.projectile[index].netUpdate = true;
				}
			}

			Burst(player.MountedCenter + direction * 30f, 16, 7f, DustID.Torch);
			Sound(SoundID.Item12, player.Center);
		}
	}

	/// <summary>Staff of Earth: the boulder stops being thrown and starts being dropped.</summary>
	public class Landslide : FamilyArt
	{
		private const int Rocks = 6;
		private const float Spread = 240f;

		protected override WeaponTheme Theme => WeaponTheme.Desert;

		protected override int Cooldown => 360;

		protected override float DamageMultiplier => 1.6f;

		protected override int[] Weapons => new int[] { ItemID.StaffofEarth };

		public override bool CanActivate(Player player, Item item) => player.CheckMana(item);

		public override void Activate(Player player, Item item)
		{
			player.CheckMana(item, pay: true);

			Face(player);

			Vector2 at = Main.MouseWorld;

			for (int i = 0; i < Rocks; i++)
			{
				Vector2 from = at + new Vector2(Main.rand.NextFloat(-Spread, Spread), -520f);

				Bolt(player, item, from, Vector2.UnitY * 18f, 2f);
			}

			ArtCamera.Shake(at, 8f);
			Burst(at, 24, 8f, DustID.Stone);
			Sound(SoundID.Item69, player.Center);
		}
	}

	/// <summary>Tsunami: all five arrows of it become fifteen.</summary>
	public class TidalVolley : FamilyArt
	{
		private const int Arrows = 15;
		private const float Speed = 21f;

		protected override WeaponTheme Theme => WeaponTheme.Marine;

		protected override int Cooldown => 300;

		protected override float DamageMultiplier => 1.2f;

		protected override int[] Weapons => new int[] { ItemID.Tsunami };

		public override void Activate(Player player, Item item)
		{
			Vector2 direction = Face(player);

			for (int i = 0; i < Arrows; i++)
			{
				Vector2 velocity = direction.RotatedBy((i - (Arrows - 1) / 2f) * 0.07f) * Speed;

				Bolt(player, item, player.MountedCenter, velocity, 0f);
			}

			Burst(player.MountedCenter, 22, 8f, DustID.Water);
			Sound(SoundID.Item5, player.Center);
		}
	}

	/// <summary>Razorblade Typhoon: the storm gathers on one spot instead of wandering.</summary>
	public class Typhoon : FamilyArt
	{
		private const float Radius = 230f;
		private const int Blades = 14;
		private const int Lifetime = 360;

		protected override WeaponTheme Theme => WeaponTheme.Marine;

		protected override int Cooldown => 390;

		protected override float DamageMultiplier => 1.3f;

		protected override int[] Weapons => new int[] { ItemID.RazorbladeTyphoon, ItemID.BubbleGun };

		public override bool CanActivate(Player player, Item item) => player.CheckMana(item);

		public override void Activate(Player player, Item item)
		{
			player.CheckMana(item, pay: true);

			Face(player);

			Vector2 at = Main.MouseWorld;
			int index = Zone(player, item, at, Radius);

			if (index < Main.maxProjectiles)
			{
				Main.projectile[index].timeLeft = Lifetime;
				Main.projectile[index].netUpdate = true;
			}

			for (int i = 0; i < Blades; i++)
			{
				Vector2 velocity = (MathHelper.TwoPi * i / Blades).ToRotationVector2() * 10f;

				Bolt(player, item, at, velocity, 1f, damageScale: 0.7f);
			}

			Burst(at, 26, 8f, DustID.Water);
			Sound(SoundID.Item84, player.Center);
		}
	}

	/// <summary>Tempest Staff: the whole shoal of sharks, for a while.</summary>
	public class SharkShoal : FamilyArt
	{
		private const int Sharks = 6;
		private const int Lifetime = 20 * 60;

		protected override WeaponTheme Theme => WeaponTheme.Marine;

		protected override int Cooldown => 480;

		protected override int[] Weapons => new int[] { ItemID.TempestStaff };

		public override bool CanActivate(Player player, Item item) => player.CheckMana(item);

		public override void Activate(Player player, Item item)
		{
			player.CheckMana(item, pay: true);

			Face(player);

			for (int i = 0; i < Sharks; i++)
			{
				int index = Projectile.NewProjectile(player.GetSource_ItemUse(item),
					player.MountedCenter + Main.rand.NextVector2Circular(60f, 40f), Vector2.Zero,
					ProjectileID.Tempest, Damage(player, item), player.GetWeaponKnockback(item), player.whoAmI);

				if (index < Main.maxProjectiles)
				{
					Main.projectile[index].minionSlots = 0f;
					Main.projectile[index].timeLeft = Lifetime;
					Main.projectile[index].netUpdate = true;
				}
			}

			Burst(player.MountedCenter, 22, 7f, DustID.Water);
			Sound(SoundID.Item44, player.Center);
		}
	}

	/// <summary>Piercing Starlight: the star is thrown rather than held, and it hunts.</summary>
	public class StarThrust : FamilyArt
	{
		private const int Stars = 5;
		private const float Speed = 28f;

		protected override WeaponTheme Theme => WeaponTheme.Nebula;

		protected override int Cooldown => 270;

		protected override float DamageMultiplier => 2f;

		protected override int[] Weapons => new int[] { ItemID.PiercingStarlight };

		public override void Activate(Player player, Item item)
		{
			Vector2 direction = Face(player);

			for (int i = 0; i < Stars; i++)
			{
				int index = Bolt(player, item, player.MountedCenter + direction * (i * 18f),
					direction.RotatedByRandom(0.08f) * Speed, 1f);

				if (index < Main.maxProjectiles)
				{
					Main.projectile[index].penetrate = 4;
					Main.projectile[index].netUpdate = true;
				}
			}

			Burst(player.MountedCenter, 20, 8f, DustID.RainbowMk2);
			Sound(SoundID.Item122, player.Center);
		}
	}

	/// <summary>Nightglow and Eventide: the empress's colours, thrown in a fan that closes in.</summary>
	public class PrismFan : FamilyArt
	{
		private const int Shots = 9;
		private const float Speed = 19f;

		protected override WeaponTheme Theme => WeaponTheme.Nebula;

		protected override int Cooldown => 330;

		protected override float DamageMultiplier => 1.4f;

		protected override int[] Weapons => new int[] { ItemID.FairyQueenMagicItem, ItemID.FairyQueenRangedItem };

		public override bool CanActivate(Player player, Item item) => item.mana <= 0 || player.CheckMana(item);

		public override void Activate(Player player, Item item)
		{
			if (item.mana > 0)
			{
				player.CheckMana(item, pay: true);
			}

			Vector2 direction = Face(player);

			for (int i = 0; i < Shots; i++)
			{
				Vector2 velocity = direction.RotatedBy((i - (Shots - 1) / 2f) * 0.18f) * Speed;

				Bolt(player, item, player.MountedCenter, velocity, 1f);
			}

			Burst(player.MountedCenter, 26, 8f, DustID.RainbowMk2);
			Sound(SoundID.Item122 with { Pitch = 0.3f }, player.Center);
		}
	}

	/// <summary>Terraprisma and Kaleidoscope: the empress's own, lent out in numbers.</summary>
	public class EmpressGuard : FamilyArt
	{
		private const int Blades = 6;
		private const int Lifetime = 20 * 60;

		protected override WeaponTheme Theme => WeaponTheme.Nebula;

		protected override int Cooldown => 540;

		protected override int[] Weapons => new int[] { ItemID.EmpressBlade, ItemID.RainbowWhip };

		public override void Activate(Player player, Item item)
		{
			Face(player);

			for (int i = 0; i < Blades; i++)
			{
				int index = Projectile.NewProjectile(player.GetSource_ItemUse(item),
					player.MountedCenter + Main.rand.NextVector2Circular(70f, 50f), Vector2.Zero,
					ProjectileID.EmpressBlade, Damage(player, item), player.GetWeaponKnockback(item), player.whoAmI);

				if (index < Main.maxProjectiles)
				{
					Main.projectile[index].minionSlots = 0f;
					Main.projectile[index].timeLeft = Lifetime;
					Main.projectile[index].netUpdate = true;
				}
			}

			Burst(player.MountedCenter, 26, 8f, DustID.RainbowMk2);
			Sound(SoundID.Item163, player.Center);
		}
	}

	/// <summary>S.D.M.G. and Celebration MK2: everything the barrel has, for one second.</summary>
	public class FullAuto : FamilyArt
	{
		private const int Shots = 16;
		private const float Speed = 26f;
		private const float Recoil = 5f;

		protected override WeaponTheme Theme => WeaponTheme.Luminite;

		protected override int Cooldown => 420;

		protected override float DamageMultiplier => 0.9f;

		protected override int[] Weapons => new int[] { ItemID.SDMG, ItemID.Celeb2 };

		public override void Activate(Player player, Item item)
		{
			Vector2 direction = Face(player);

			for (int i = 0; i < Shots; i++)
			{
				Bolt(player, item, player.MountedCenter + direction * (i * 6f),
					direction.RotatedByRandom(0.09f) * Speed, 0f);
			}

			if (!IsPhantomActivation)
			{
				player.velocity -= direction * Recoil;
			}

			ArtCamera.Shake(player.Center, 6f);
			Burst(player.MountedCenter, 22, 9f, DustID.Vortex);
			Sound(SoundID.Item38, player.Center);
		}
	}

	/// <summary>Lunar Flare Book: the flares come down in a wall rather than one at a time.</summary>
	public class FlareWall : FamilyArt
	{
		private const int Flares = 16;
		private const float Spread = 300f;

		protected override WeaponTheme Theme => WeaponTheme.Nebula;

		protected override int Cooldown => 390;

		protected override float DamageMultiplier => 1.2f;

		protected override int[] Weapons => new int[] { ItemID.LunarFlareBook };

		public override bool CanActivate(Player player, Item item) => player.CheckMana(item);

		public override void Activate(Player player, Item item)
		{
			player.CheckMana(item, pay: true);

			Face(player);

			Vector2 at = Main.MouseWorld;

			for (int i = 0; i < Flares; i++)
			{
				Vector2 from = at + new Vector2(Main.rand.NextFloat(-Spread, Spread), -620f - Main.rand.NextFloat(140f));

				Bolt(player, item, from, Vector2.UnitY * 24f, 0f);
			}

			Burst(at, 26, 8f, DustID.PurpleTorch);
			Sound(SoundID.Item122, player.Center);
		}
	}

	/// <summary>The lunar summon staves: the whole court, lent out at once.</summary>
	public class LunarCourt : FamilyArt
	{
		private const int Called = 5;
		private const int Lifetime = 20 * 60;

		protected override WeaponTheme Theme => WeaponTheme.Stardust;

		protected override int Cooldown => 540;

		protected override int[] Weapons => new int[] { ItemID.StardustCellStaff, ItemID.XenoStaff, ItemID.RavenStaff };

		public override bool CanActivate(Player player, Item item) => player.CheckMana(item);

		public override void Activate(Player player, Item item)
		{
			player.CheckMana(item, pay: true);

			Face(player);

			int summon = item.type switch
			{
				ItemID.XenoStaff => ProjectileID.UFOMinion,
				ItemID.RavenStaff => ProjectileID.Raven,
				_ => ProjectileID.StardustCellMinion,
			};

			for (int i = 0; i < Called; i++)
			{
				int index = Projectile.NewProjectile(player.GetSource_ItemUse(item),
					player.MountedCenter + Main.rand.NextVector2Circular(70f, 50f), Vector2.Zero,
					summon, Damage(player, item), player.GetWeaponKnockback(item), player.whoAmI);

				if (index < Main.maxProjectiles)
				{
					Main.projectile[index].minionSlots = 0f;
					Main.projectile[index].timeLeft = Lifetime;
					Main.projectile[index].netUpdate = true;
				}
			}

			Burst(player.MountedCenter, 24, 7f, DustID.AncientLight);
			Sound(SoundID.Item44, player.Center);
		}
	}

	/// <summary>Nebula Arcanum: the arcanum opens and the colours come out on their own.</summary>
	public class Arcanum : FamilyArt
	{
		private const int Orbs = 7;
		private const float Speed = 12f;

		protected override WeaponTheme Theme => WeaponTheme.Nebula;

		protected override int Cooldown => 390;

		protected override float DamageMultiplier => 1.5f;

		protected override int[] Weapons => new int[] { ItemID.NebulaArcanum, ItemID.NebulaBlaze };

		public override bool CanActivate(Player player, Item item) => player.CheckMana(item);

		public override void Activate(Player player, Item item)
		{
			player.CheckMana(item, pay: true);

			Face(player);

			for (int i = 0; i < Orbs; i++)
			{
				Vector2 velocity = (MathHelper.TwoPi * i / Orbs).ToRotationVector2() * Speed;

				int index = Bolt(player, item, player.MountedCenter, velocity, 1f);

				if (index < Main.maxProjectiles)
				{
					Main.projectile[index].timeLeft = 420;
					Main.projectile[index].netUpdate = true;
				}
			}

			Burst(player.MountedCenter, 28, 8f, DustID.PurpleTorch);
			Sound(SoundID.Item122 with { Pitch = -0.2f }, player.Center);
		}
	}
}
