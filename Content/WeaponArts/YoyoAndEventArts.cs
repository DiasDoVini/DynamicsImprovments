using DynamicsImprovments.Common.Effects;
using DynamicsImprovments.Common.Freeze;
using DynamicsImprovments.Common.WeaponArts;
using DynamicsImprovments.Content.Projectiles;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace DynamicsImprovments.Content.WeaponArts
{
	/// <summary>The Terrarian: the whole swarm let off the string at once.</summary>
	public class TerrarianSwarm : FamilyArt
	{
		private const int Companions = 10;
		private const float Speed = 14f;

		protected override WeaponTheme Theme => WeaponTheme.Luminite;

		protected override int Cooldown => 480;

		protected override float DamageMultiplier => 1.3f;

		protected override int[] Weapons => new int[] { ItemID.Terrarian };

		public override void Activate(Player player, Item item)
		{
			Face(player);

			for (int i = 0; i < Companions; i++)
			{
				Vector2 velocity = (MathHelper.TwoPi * i / Companions).ToRotationVector2() * Speed;

				int index = Bolt(player, item, player.MountedCenter, velocity, 1f);

				if (index < Main.maxProjectiles)
				{
					Main.projectile[index].penetrate = -1;
					Main.projectile[index].timeLeft = 600;
					Main.projectile[index].netUpdate = true;
				}
			}

			Burst(player.MountedCenter, 30, 9f, DustID.RainbowMk2);
			Sound(SoundID.Item84, player.Center);
		}
	}

	/// <summary>Kraken: the string goes out as a tentacle and hauls something back with it.</summary>
	public class Tentacles : FamilyArt
	{
		private const float Reach = 700f;
		private const int Grabs = 3;
		private const float Slam = 26f;

		protected override WeaponTheme Theme => WeaponTheme.Marine;

		protected override int Cooldown => 360;

		protected override float DamageMultiplier => 2f;

		protected override int[] Weapons => new int[] { ItemID.Kraken };

		public override void Activate(Player player, Item item)
		{
			Vector2 direction = Face(player);
			int taken = 0;

			foreach (NPC npc in Main.ActiveNPCs)
			{
				if (taken >= Grabs || npc.friendly || npc.dontTakeDamage
					|| Vector2.Distance(npc.Center, player.MountedCenter) > Reach)
				{
					continue;
				}

				// Dragged in and thrown down, which is what a tentacle is for.
				ArtMarkGlobalNPC.Launch(npc, (player.MountedCenter - npc.Center).SafeNormalize(Vector2.UnitY) * Slam,
					Damage(player, item), player.whoAmI);

				Slash(player, item, (npc.Center - player.MountedCenter).SafeNormalize(direction) * 8f, 160f, 0.8f);

				taken++;
			}

			ArtCamera.Shake(player.Center, 7f);
			Burst(player.MountedCenter, 24, 8f, DustID.Water);
			Sound(SoundID.Item84 with { Pitch = -0.4f }, player.Center);
		}
	}

	/// <summary>Valkyrie Yoyo: thrown so far it leaves a line of feathers hanging behind it.</summary>
	public class Valkyrie : FamilyArt
	{
		private const int Feathers = 9;
		private const float Speed = 20f;

		protected override WeaponTheme Theme => WeaponTheme.Hallowed;

		protected override int Cooldown => 300;

		protected override float DamageMultiplier => 1.4f;

		protected override int[] Weapons => new int[] { ItemID.ValkyrieYoyo };

		public override void Activate(Player player, Item item)
		{
			Vector2 direction = Face(player);

			int index = Bolt(player, item, player.MountedCenter, direction * Speed, 1f);

			if (index < Main.maxProjectiles)
			{
				Main.projectile[index].penetrate = -1;
				Main.projectile[index].timeLeft = 300;
				Main.projectile[index].netUpdate = true;
			}

			// Feathers shed along the flight, which fall on whatever is under them.
			for (int i = 1; i <= Feathers; i++)
			{
				Bolt(player, item, player.MountedCenter + direction * (i * 70f), Vector2.UnitY * 9f, 2f, damageScale: 0.5f);
			}

			Burst(player.MountedCenter, 20, 7f, DustID.AncientLight);
			Sound(SoundID.Item9, player.Center);
		}
	}

	/// <summary>Yelets: the string is let all the way out and swept across the whole room.</summary>
	public class LongChain : FamilyArt
	{
		private const int Sweeps = 5;
		private const float Span = 320f;

		protected override WeaponTheme Theme => WeaponTheme.Jungle;

		protected override int Cooldown => 300;

		protected override float DamageMultiplier => 1.5f;

		protected override int[] Weapons => new int[] { ItemID.Yelets };

		public override void Activate(Player player, Item item)
		{
			Vector2 direction = Face(player);

			for (int i = 0; i < Sweeps; i++)
			{
				Vector2 velocity = direction.RotatedBy((i - (Sweeps - 1) / 2f) * 0.5f) * 7f;

				Slash(player, item, velocity, Span);
			}

			Burst(player.MountedCenter, 22, 8f, DustID.GrassBlades);
			Sound(SoundID.Item1 with { Pitch = 0.2f }, player.Center);
		}
	}

	/// <summary>Amarok: the string ices over, and so does everything it is dragged through.</summary>
	public class FrozenString : FamilyArt
	{
		private const int Trail = 5;
		private const float Radius = 130f;
		private const int FreezeTime = 60;

		protected override WeaponTheme Theme => WeaponTheme.Ice;

		protected override int Cooldown => 330;

		protected override float DamageMultiplier => 1.4f;

		protected override int[] Weapons => new int[] { ItemID.Amarok };

		public override void Activate(Player player, Item item)
		{
			Vector2 direction = Face(player);

			for (int i = 1; i <= Trail; i++)
			{
				Zone(player, item, player.MountedCenter + direction * (i * 120f), Radius, BuffID.Frostburn, 0.7f);
			}

			foreach (NPC npc in Main.ActiveNPCs)
			{
				if (!npc.friendly && Vector2.Distance(npc.Center, player.MountedCenter) < Trail * 120f)
				{
					FreezeGlobalNPC.Freeze(npc, FreezeTime);
				}
			}

			Burst(player.MountedCenter, 24, 8f, DustID.Frost);
			Sound(SoundID.Item28, player.Center);
		}
	}

	/// <summary>Hive Five: the hive comes off the string and the swarm goes looking.</summary>
	public class FlyingHive : FamilyArt
	{
		private const int Bees = 16;

		protected override WeaponTheme Theme => WeaponTheme.Bee;

		protected override int Cooldown => 330;

		protected override float DamageMultiplier => 1.2f;

		protected override int[] Weapons => new int[] { ItemID.HiveFive };

		public override void Activate(Player player, Item item)
		{
			Vector2 direction = Face(player);
			Vector2 at = player.MountedCenter + direction * 120f;

			Zone(player, item, at, 170f, BuffID.Poisoned, 0.7f);

			for (int i = 0; i < Bees; i++)
			{
				Projectile.NewProjectile(player.GetSource_ItemUse(item), at, Main.rand.NextVector2Circular(8f, 8f),
					player.beeType(), player.beeDamage(Damage(player, item)), player.beeKB(0f), player.whoAmI);
			}

			Burst(at, 22, 7f, DustID.Honey);
			Sound(SoundID.Item97, player.Center);
		}
	}

	/// <summary>Sanguine Staff: the bats come off the ceiling all at once.</summary>
	public class BatFlight : FamilyArt
	{
		private const int Bats = 6;
		private const int Lifetime = 20 * 60;

		protected override WeaponTheme Theme => WeaponTheme.Crimson;

		protected override int Cooldown => 480;

		protected override int[] Weapons => new int[] { ItemID.SanguineStaff, ItemID.VampireFrogStaff };

		public override bool CanActivate(Player player, Item item) => player.CheckMana(item);

		public override void Activate(Player player, Item item)
		{
			player.CheckMana(item, pay: true);

			Face(player);

			int summon = item.type == ItemID.SanguineStaff ? ProjectileID.BatOfLight : ProjectileID.VampireFrog;

			for (int i = 0; i < Bats; i++)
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

			Burst(player.MountedCenter, 22, 7f, DustID.Blood);
			Sound(SoundID.Item44, player.Center);
		}
	}

	/// <summary>Bloody Tear: the moon answers, and what bleeds nearby feeds the one who called it.</summary>
	public class RedTide : FamilyArt
	{
		private const float Radius = 260f;
		private const int Lifetime = 420;

		protected override WeaponTheme Theme => WeaponTheme.Crimson;

		protected override int Cooldown => 420;

		protected override float DamageMultiplier => 1.3f;

		protected override int[] Weapons => new int[] { ItemID.SharpTears };

		public override bool CanActivate(Player player, Item item) => player.CheckMana(item);

		public override void Activate(Player player, Item item)
		{
			player.CheckMana(item, pay: true);

			Face(player);

			int index = Zone(player, item, Main.MouseWorld, Radius, BuffID.Bleeding);

			if (index < Main.maxProjectiles)
			{
				Main.projectile[index].timeLeft = Lifetime;
				Main.projectile[index].netUpdate = true;
			}

			player.AddBuff(BuffID.RapidHealing, Lifetime);

			Burst(Main.MouseWorld, 26, 8f, DustID.Blood);
			Sound(SoundID.Item8, player.Center);
		}
	}

	/// <summary>Drippler Crippler: the head comes off the handle and keeps on swinging.</summary>
	public class LooseHead : FamilyArt
	{
		private const int Heads = 4;
		private const float Speed = 15f;

		protected override WeaponTheme Theme => WeaponTheme.Crimson;

		protected override int Cooldown => 300;

		protected override float DamageMultiplier => 1.6f;

		protected override int[] Weapons => new int[] { ItemID.DripplerFlail };

		public override void Activate(Player player, Item item)
		{
			Vector2 direction = Face(player);

			for (int i = 0; i < Heads; i++)
			{
				Vector2 velocity = direction.RotatedBy((i - (Heads - 1) / 2f) * 0.3f) * Speed;

				int index = Bolt(player, item, player.MountedCenter, velocity, 3f, BuffID.Bleeding);

				if (index < Main.maxProjectiles)
				{
					Main.projectile[index].penetrate = -1;
					Main.projectile[index].timeLeft = 420;
					Main.projectile[index].netUpdate = true;
				}
			}

			Burst(player.MountedCenter, 18, 7f, DustID.Blood);
			Sound(SoundID.Item1 with { Pitch = -0.3f }, player.Center);
		}
	}

	/// <summary>Blood Rain Bow: the rain stops falling on the world and falls on one place instead.</summary>
	public class BloodFall : FamilyArt
	{
		private const int Drops = 14;
		private const float Spread = 280f;

		protected override WeaponTheme Theme => WeaponTheme.Crimson;

		protected override int Cooldown => 330;

		protected override float DamageMultiplier => 1.2f;

		protected override int[] Weapons => new int[] { ItemID.BloodRainBow };

		public override void Activate(Player player, Item item)
		{
			Face(player);

			Vector2 at = Main.MouseWorld;

			for (int i = 0; i < Drops; i++)
			{
				Vector2 from = at + new Vector2(Main.rand.NextFloat(-Spread, Spread), -600f - Main.rand.NextFloat(150f));

				Bolt(player, item, from, new Vector2(Main.rand.NextFloat(-2f, 2f), 22f), 0f, BuffID.Bleeding);
			}

			Burst(at, 20, 7f, DustID.Blood);
			Sound(SoundID.Item5 with { Pitch = -0.4f }, player.Center);
		}
	}

	/// <summary>Psycho Knife: gone from sight, and the first cut out of it is the one that counts.</summary>
	public class Terror : FamilyArt
	{
		private const int HiddenTime = 5 * 60;
		private const float StrikeDamage = 4f;

		protected override WeaponTheme Theme => WeaponTheme.Shadow;

		protected override int Cooldown => 480;

		protected override float DamageMultiplier => StrikeDamage;

		protected override int[] Weapons => new int[] { ItemID.PsychoKnife };

		public override void Activate(Player player, Item item)
		{
			Vector2 direction = Face(player);

			// Out of sight for a while, and everything nearby loses track of where you were.
			player.AddBuff(BuffID.Invisibility, HiddenTime);

			foreach (NPC npc in Main.ActiveNPCs)
			{
				if (!npc.friendly && !npc.boss && Vector2.Distance(npc.Center, player.MountedCenter) < 500f)
				{
					npc.AddBuff(BuffID.Confused, HiddenTime);
				}
			}

			Slash(player, item, direction * 10f, 170f);

			Burst(player.MountedCenter, 22, 7f, DustID.Shadowflame);
			Sound(SoundID.Item103, player.Center);
		}
	}

	/// <summary>Toxic Flask: the whole case of them, thrown at once.</summary>
	public class ToxicSpread : FamilyArt
	{
		private const int Flasks = 5;
		private const float Radius = 150f;

		protected override WeaponTheme Theme => WeaponTheme.Chlorophyte;

		protected override int Cooldown => 360;

		protected override float DamageMultiplier => 1.3f;

		protected override int[] Weapons => new int[] { ItemID.ToxicFlask };

		public override bool CanActivate(Player player, Item item) => player.CheckMana(item);

		public override void Activate(Player player, Item item)
		{
			player.CheckMana(item, pay: true);

			Face(player);

			for (int i = 0; i < Flasks; i++)
			{
				Vector2 at = Main.MouseWorld + Main.rand.NextVector2Circular(220f, 110f);

				Zone(player, item, at, Radius, BuffID.Venom, 0.8f);
			}

			Burst(Main.MouseWorld, 26, 8f, DustID.JungleSpore);
			Sound(SoundID.Item107, player.Center);
		}
	}

	/// <summary>Shadowflame weapons: the black fire spreads from whatever it sticks to.</summary>
	public class Shadowflame : FamilyArt
	{
		private const int Bolts = 8;
		private const float Speed = 15f;

		protected override WeaponTheme Theme => WeaponTheme.Shadow;

		protected override int Cooldown => 300;

		protected override float DamageMultiplier => 1.4f;

		protected override int[] Weapons => new int[] { ItemID.ShadowFlameBow, ItemID.ShadowFlameHexDoll };

		public override void Activate(Player player, Item item)
		{
			Vector2 direction = Face(player);

			for (int i = 0; i < Bolts; i++)
			{
				Vector2 velocity = direction.RotatedBy((i - (Bolts - 1) / 2f) * 0.15f) * Speed;

				int index = Bolt(player, item, player.MountedCenter, velocity, 1f, BuffID.ShadowFlame);

				if (index < Main.maxProjectiles)
				{
					ArtEmpowerment.Empower(index, 1.2f, chainJumps: 2);
				}
			}

			Burst(player.MountedCenter, 22, 7f, DustID.Shadowflame);
			Sound(SoundID.Item8 with { Pitch = -0.3f }, player.Center);
		}
	}

	/// <summary>Combat Wrench: thrown flat, so it comes back round to the hand that threw it.</summary>
	public class WrenchToss : FamilyArt
	{
		private const int Wrenches = 5;
		private const float Speed = 16f;

		protected override WeaponTheme Theme => WeaponTheme.Goblin;

		protected override int Cooldown => 240;

		protected override float DamageMultiplier => 1.5f;

		protected override int[] Weapons => new int[] { ItemID.CombatWrench };

		public override void Activate(Player player, Item item)
		{
			Vector2 direction = Face(player);

			for (int i = 0; i < Wrenches; i++)
			{
				Vector2 velocity = direction.RotatedBy((i - 2) * 0.25f) * Speed;

				int index = Bolt(player, item, player.MountedCenter, velocity, 3f, BuffID.BrokenArmor);

				if (index < Main.maxProjectiles)
				{
					Main.projectile[index].penetrate = -1;
					Main.projectile[index].timeLeft = 300;
					Main.projectile[index].netUpdate = true;
				}
			}

			Burst(player.MountedCenter, 16, 6f, DustID.Iron);
			Sound(SoundID.Item1, player.Center);
		}
	}
}
