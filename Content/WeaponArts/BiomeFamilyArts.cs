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
	/// <summary>Thorn Chakram: thrown to a spot and left there, turning, throwing thorns off itself.</summary>
	public class ThornWheel : FamilyArt
	{
		private const int Thorns = 12;
		private const float Radius = 170f;
		private const int Lifetime = 240;

		protected override WeaponTheme Theme => WeaponTheme.Jungle;

		protected override int Cooldown => 300;

		protected override float DamageMultiplier => 1.4f;

		protected override int[] Weapons => new int[] { ItemID.ThornChakram };

		public override void Activate(Player player, Item item)
		{
			Vector2 direction = Face(player);
			Vector2 at = player.MountedCenter + direction * 150f;

			int index = Zone(player, item, at, Radius, BuffID.Poisoned);

			if (index < Main.maxProjectiles)
			{
				Main.projectile[index].timeLeft = Lifetime;
				Main.projectile[index].netUpdate = true;
			}

			// Thorns thrown off the rim as it turns.
			for (int i = 0; i < Thorns; i++)
			{
				Vector2 velocity = (MathHelper.TwoPi * i / Thorns).ToRotationVector2() * 11f;

				Bolt(player, item, at, velocity, 3f, BuffID.Poisoned, 0.6f);
			}

			Burst(at, 20, 7f, DustID.JungleSpore);
			Sound(SoundID.Item1, player.Center);
		}
	}

	/// <summary>Snapthorn: the lash goes into the ground, and the ground answers in thorns.</summary>
	public class VineLash : FamilyArt
	{
		protected override WeaponTheme Theme => WeaponTheme.Jungle;

		protected override int Cooldown => 240;

		protected override float DamageMultiplier => 1.6f;

		protected override int[] Weapons => new int[] { ItemID.ThornWhip };

		public override void Activate(Player player, Item item)
		{
			Vector2 direction = Face(player);
			float way = direction.X >= 0f ? 1f : -1f;

			Projectile.NewProjectile(player.GetSource_ItemUse(item), player.MountedCenter, Vector2.Zero,
				ModContent.ProjectileType<ThornRoots>(), Damage(player, item),
				player.GetWeaponKnockback(item), player.whoAmI, way, player.Bottom.X, player.Bottom.Y);

			Burst(player.MountedCenter, 18, 6f, DustID.GrassBlades);
			Sound(SoundID.Item152, player.Center);
		}
	}

	/// <summary>Hornet Staff: the whole nest comes out, and goes home again shortly after.</summary>
	public class HornetNest : FamilyArt
	{
		private const int Hornets = 5;
		private const int Lifetime = 20 * 60;

		protected override WeaponTheme Theme => WeaponTheme.Bee;

		protected override int Cooldown => 480;

		protected override int[] Weapons => new int[] { ItemID.HornetStaff };

		public override bool CanActivate(Player player, Item item) => player.CheckMana(item);

		public override void Activate(Player player, Item item)
		{
			player.CheckMana(item, pay: true);

			Face(player);

			for (int i = 0; i < Hornets; i++)
			{
				int index = Projectile.NewProjectile(player.GetSource_ItemUse(item),
					player.MountedCenter + Main.rand.NextVector2Circular(50f, 40f), Vector2.Zero,
					ProjectileID.Hornet, Damage(player, item), player.GetWeaponKnockback(item), player.whoAmI);

				if (index < Main.maxProjectiles)
				{
					Main.projectile[index].minionSlots = 0f;
					Main.projectile[index].timeLeft = Lifetime;
					Main.projectile[index].netUpdate = true;
				}
			}

			Burst(player.MountedCenter, 20, 6f, DustID.Honey);
			Sound(SoundID.Item97, player.Center);
		}
	}

	/// <summary>Bee Gun: a cloud of bees left hanging where it was pointed.</summary>
	public class Droning : FamilyArt
	{
		private const float Radius = 190f;
		private const int Bees = 10;

		protected override WeaponTheme Theme => WeaponTheme.Bee;

		protected override int Cooldown => 360;

		protected override float DamageMultiplier => 1.2f;

		protected override int[] Weapons => new int[] { ItemID.BeeGun };

		public override bool CanActivate(Player player, Item item) => player.CheckMana(item);

		public override void Activate(Player player, Item item)
		{
			player.CheckMana(item, pay: true);

			Vector2 direction = Face(player);
			Vector2 at = player.MountedCenter + direction * 160f;

			Zone(player, item, at, Radius, BuffID.Poisoned, 0.6f);

			for (int i = 0; i < Bees; i++)
			{
				Vector2 velocity = Main.rand.NextVector2Circular(7f, 7f);

				Projectile.NewProjectile(player.GetSource_ItemUse(item), at, velocity, player.beeType(),
					player.beeDamage(Damage(player, item)), player.beeKB(0f), player.whoAmI);
			}

			Burst(at, 22, 7f, DustID.Honey);
			Sound(SoundID.Item97, player.Center);
		}
	}

	/// <summary>The Bee's Knees: arrows that come apart into the hive halfway there.</summary>
	public class HoneyArrow : FamilyArt
	{
		private const int Arrows = 4;
		private const int BeesEach = 4;
		private const float Speed = 17f;

		protected override WeaponTheme Theme => WeaponTheme.Bee;

		protected override int Cooldown => 300;

		protected override float DamageMultiplier => 1.3f;

		protected override int[] Weapons => new int[] { ItemID.BeesKnees };

		public override void Activate(Player player, Item item)
		{
			Vector2 direction = Face(player);
			int damage = Damage(player, item);

			for (int i = 0; i < Arrows; i++)
			{
				Vector2 aim = direction.RotatedBy((i - (Arrows - 1) / 2f) * 0.16f);

				Bolt(player, item, player.MountedCenter, aim * Speed, 0f);

				for (int bee = 0; bee < BeesEach; bee++)
				{
					Projectile.NewProjectile(player.GetSource_ItemUse(item), player.MountedCenter,
						aim.RotatedByRandom(0.5f) * Main.rand.NextFloat(6f, 10f), player.beeType(),
						player.beeDamage(damage / 2), player.beeKB(0f), player.whoAmI);
				}
			}

			Burst(player.MountedCenter, 18, 6f, DustID.Honey);
			Sound(SoundID.Item5, player.Center);
		}
	}

	/// <summary>Marrow: ribs thrown so hard they ricochet off everything they meet.</summary>
	public class RibShot : FamilyArt
	{
		private const int Bones = 6;
		private const float Speed = 16f;

		protected override WeaponTheme Theme => WeaponTheme.Bone;

		protected override int Cooldown => 270;

		protected override float DamageMultiplier => 1.5f;

		protected override int[] Weapons => new int[] { ItemID.Marrow };

		public override void Activate(Player player, Item item)
		{
			Vector2 direction = Face(player);

			for (int i = 0; i < Bones; i++)
			{
				Vector2 velocity = direction.RotatedBy((i - (Bones - 1) / 2f) * 0.14f) * Speed;

				int index = Bolt(player, item, player.MountedCenter, velocity, 3f, BuffID.Frostburn);

				if (index < Main.maxProjectiles)
				{
					Main.projectile[index].penetrate = 4;
					Main.projectile[index].timeLeft = 300;
					Main.projectile[index].netUpdate = true;
				}
			}

			Burst(player.MountedCenter, 16, 6f, DustID.Bone);
			Sound(SoundID.Item5 with { Pitch = -0.2f }, player.Center);
		}
	}

	/// <summary>Bone Sword: the bones of whoever held it before come out and circle the holder.</summary>
	public class Ossuary : FamilyArt
	{
		private const int Bones = 8;
		private const float Speed = 13f;

		protected override WeaponTheme Theme => WeaponTheme.Bone;

		protected override int Cooldown => 300;

		protected override float DamageMultiplier => 1.5f;

		protected override int[] Weapons => new int[] { ItemID.BoneSword, ItemID.BloodyMachete };

		public override void Activate(Player player, Item item)
		{
			Face(player);

			// Out in a ring, and every one of them comes back round onto something.
			for (int i = 0; i < Bones; i++)
			{
				Vector2 velocity = (MathHelper.TwoPi * i / Bones).ToRotationVector2() * Speed;

				int index = Bolt(player, item, player.MountedCenter, velocity, 1f);

				if (index < Main.maxProjectiles)
				{
					Main.projectile[index].timeLeft = 300;
					Main.projectile[index].netUpdate = true;
				}
			}

			Burst(player.MountedCenter, 20, 7f, DustID.Bone);
			Sound(SoundID.Item2, player.Center);
		}
	}

	/// <summary>Blue Moon: the ball is swung so wide it drags everything nearby into the arc.</summary>
	public class MoonPull : FamilyArt
	{
		private const float Radius = 230f;
		private const float Pull = 6f;

		protected override WeaponTheme Theme => WeaponTheme.Bone;

		protected override int Cooldown => 330;

		protected override float DamageMultiplier => 1.8f;

		protected override int[] Weapons => new int[] { ItemID.BlueMoon };

		public override void Activate(Player player, Item item)
		{
			Face(player);

			Zone(player, item, player.MountedCenter, Radius, BuffID.Slow);

			foreach (NPC npc in Main.ActiveNPCs)
			{
				if (npc.friendly || npc.boss || npc.knockBackResist <= 0f)
				{
					continue;
				}

				Vector2 toward = player.MountedCenter - npc.Center;

				if (toward.Length() < Radius * 1.6f)
				{
					npc.velocity += toward.SafeNormalize(Vector2.Zero) * Pull * npc.knockBackResist;
					npc.netUpdate = true;
				}
			}

			ArtCamera.Shake(player.Center, 5f);
			Burst(player.MountedCenter, 24, 8f, DustID.Bone);
			Sound(SoundID.Item1 with { Pitch = -0.5f }, player.Center);
		}
	}

	/// <summary>Book of Skulls: a ring of skulls that closes in on whatever is in the middle.</summary>
	public class SkullRing : FamilyArt
	{
		private const int Skulls = 10;
		private const float Speed = 12f;

		protected override WeaponTheme Theme => WeaponTheme.Bone;

		protected override int Cooldown => 330;

		protected override float DamageMultiplier => 1.4f;

		protected override int[] Weapons => new int[] { ItemID.BookofSkulls };

		public override bool CanActivate(Player player, Item item) => player.CheckMana(item);

		public override void Activate(Player player, Item item)
		{
			player.CheckMana(item, pay: true);

			Face(player);

			Vector2 at = Main.MouseWorld;

			for (int i = 0; i < Skulls; i++)
			{
				float angle = MathHelper.TwoPi * i / Skulls;
				Vector2 from = at + angle.ToRotationVector2() * 320f;

				Bolt(player, item, from, -angle.ToRotationVector2() * Speed, 0f, BuffID.Confused);
			}

			Burst(at, 22, 7f, DustID.Bone);
			Sound(SoundID.Item8, player.Center);
		}
	}

	/// <summary>Ice Blade: the cold rolls off the blade as a wave that stops what it touches.</summary>
	public class FrostWave : FamilyArt
	{
		private const int Waves = 3;
		private const float Span = 200f;
		private const int FreezeTime = 60;

		protected override WeaponTheme Theme => WeaponTheme.Ice;

		protected override int Cooldown => 270;

		protected override float DamageMultiplier => 1.5f;

		protected override int[] Weapons => new int[] { ItemID.IceBlade };

		public override void Activate(Player player, Item item)
		{
			Vector2 direction = Face(player);

			for (int i = 0; i < Waves; i++)
			{
				Slash(player, item, direction.RotatedBy((i - 1) * 0.3f) * (8f + i * 2f), Span);
			}

			// Anything close enough to feel it is held where it stands.
			foreach (NPC npc in Main.ActiveNPCs)
			{
				if (!npc.friendly && Vector2.Distance(npc.Center, player.MountedCenter) < Span * 1.4f)
				{
					FreezeGlobalNPC.Freeze(npc, FreezeTime);
				}
			}

			Burst(player.MountedCenter, 20, 7f, DustID.Frost);
			Sound(SoundID.Item28, player.Center);
		}
	}

	/// <summary>Ice Boomerang: it keeps going, and everything it clips freezes over.</summary>
	public class FrozenReturn : FamilyArt
	{
		private const int Throws = 3;
		private const float Speed = 15f;

		protected override WeaponTheme Theme => WeaponTheme.Ice;

		protected override int Cooldown => 270;

		protected override float DamageMultiplier => 1.4f;

		protected override int[] Weapons => new int[] { ItemID.IceBoomerang };

		public override void Activate(Player player, Item item)
		{
			Vector2 direction = Face(player);

			for (int i = 0; i < Throws; i++)
			{
				Vector2 velocity = direction.RotatedBy((i - 1) * 0.4f) * Speed;

				int index = Bolt(player, item, player.MountedCenter, velocity, 3f, BuffID.Frostburn);

				if (index < Main.maxProjectiles)
				{
					Main.projectile[index].penetrate = -1;
					Main.projectile[index].timeLeft = 360;
					Main.projectile[index].netUpdate = true;
				}
			}

			Burst(player.MountedCenter, 16, 6f, DustID.Frost);
			Sound(SoundID.Item1, player.Center);
		}
	}

	/// <summary>Ice Bow: five arrows of ice, and the cold sticks to whatever they find.</summary>
	public class IceVolley : FamilyArt
	{
		private const int Arrows = 5;
		private const float Speed = 18f;
		private const int FreezeTime = 40;

		protected override WeaponTheme Theme => WeaponTheme.Ice;

		protected override int Cooldown => 240;

		protected override float DamageMultiplier => 1.4f;

		protected override int[] Weapons => new int[] { ItemID.IceBow };

		public override void Activate(Player player, Item item)
		{
			Vector2 direction = Face(player);

			for (int i = 0; i < Arrows; i++)
			{
				int index = Bolt(player, item, player.MountedCenter,
					direction.RotatedBy((i - 2) * 0.1f) * Speed, 0f, BuffID.Frostburn);

				if (index < Main.maxProjectiles)
				{
					ArtEmpowerment.Empower(index, 1.2f, freezeTime: FreezeTime);
				}
			}

			Burst(player.MountedCenter, 16, 6f, DustID.Frost);
			Sound(SoundID.Item5 with { Pitch = 0.3f }, player.Center);
		}
	}

	/// <summary>Frost Staff: a standing cold that anything walking into simply stops in.</summary>
	public class DeepCold : FamilyArt
	{
		private const float Radius = 210f;
		private const int Lifetime = 420;

		protected override WeaponTheme Theme => WeaponTheme.Ice;

		protected override int Cooldown => 420;

		protected override float DamageMultiplier => 1.1f;

		protected override int[] Weapons => new int[] { ItemID.FrostStaff };

		public override bool CanActivate(Player player, Item item) => player.CheckMana(item);

		public override void Activate(Player player, Item item)
		{
			player.CheckMana(item, pay: true);

			Face(player);

			int index = Zone(player, item, Main.MouseWorld, Radius, BuffID.Frostburn2);

			if (index < Main.maxProjectiles)
			{
				Main.projectile[index].timeLeft = Lifetime;
				Main.projectile[index].netUpdate = true;
			}

			Burst(Main.MouseWorld, 26, 8f, DustID.Frost);
			Sound(SoundID.Item28 with { Pitch = -0.2f }, player.Center);
		}
	}

	/// <summary>Cool Whip: the lash leaves a cloud of frost hanging where it cracked.</summary>
	public class FrostLash : FamilyArt
	{
		private const float Radius = 150f;
		private const int Clouds = 3;

		protected override WeaponTheme Theme => WeaponTheme.Ice;

		protected override int Cooldown => 270;

		protected override float DamageMultiplier => 1.2f;

		protected override int[] Weapons => new int[] { ItemID.CoolWhip };

		public override void Activate(Player player, Item item)
		{
			Vector2 direction = Face(player);

			for (int i = 1; i <= Clouds; i++)
			{
				Zone(player, item, player.MountedCenter + direction * (i * 140f), Radius, BuffID.Frostburn, 0.7f);
			}

			Burst(player.MountedCenter, 18, 6f, DustID.Frost);
			Sound(SoundID.Item152 with { Pitch = 0.3f }, player.Center);
		}
	}

	/// <summary>Mandible Blade: the jaws close, and what they catch is dragged back with them.</summary>
	public class Mandible : FamilyArt
	{
		private const float Reach = 320f;
		private const float Drag = 16f;

		protected override WeaponTheme Theme => WeaponTheme.Desert;

		protected override int Cooldown => 240;

		protected override float DamageMultiplier => 2f;

		protected override int[] Weapons => new int[] { ItemID.AntlionClaw };

		public override void Activate(Player player, Item item)
		{
			Vector2 direction = Face(player);

			foreach (NPC npc in Main.ActiveNPCs)
			{
				if (npc.friendly || npc.boss || npc.knockBackResist <= 0f
					|| Vector2.Distance(npc.Center, player.MountedCenter) > Reach)
				{
					continue;
				}

				// Bitten and hauled in, which is what a mandible is for.
				npc.velocity = (player.MountedCenter - npc.Center).SafeNormalize(Vector2.Zero) * Drag * npc.knockBackResist;
				npc.netUpdate = true;
			}

			Slash(player, item, direction * 9f, 180f);

			Burst(player.MountedCenter + direction * 40f, 18, 6f, DustID.Sand);
			Sound(SoundID.Item1 with { Pitch = -0.3f }, player.Center);
		}
	}

	/// <summary>Storm Spear: the thrust arrives as lightning does, all at once and in a line.</summary>
	public class LightningThrust : FamilyArt
	{
		private const float Speed = 34f;
		private const int Strikes = 3;

		protected override WeaponTheme Theme => WeaponTheme.Storm;

		protected override int Cooldown => 240;

		protected override float DamageMultiplier => 1.7f;

		protected override int[] Weapons => new int[] { ItemID.ThunderSpear };

		public override void Activate(Player player, Item item)
		{
			Vector2 direction = Face(player);

			for (int i = 0; i < Strikes; i++)
			{
				int index = Bolt(player, item, player.MountedCenter + direction * (10f + i * 26f),
					direction.RotatedByRandom(0.06f) * Speed, 0f);

				if (index < Main.maxProjectiles)
				{
					Main.projectile[index].penetrate = -1;
					Main.projectile[index].timeLeft = 20;
					Main.projectile[index].netUpdate = true;
				}
			}

			Burst(player.MountedCenter + direction * 40f, 16, 8f, DustID.Electric);
			Sound(SoundID.Item122, player.Center);
		}
	}

	/// <summary>Thunder Zapper: one spark that will not stop jumping between people.</summary>
	public class ChainSpark : FamilyArt
	{
		private const float Speed = 20f;
		private const int Jumps = 5;

		protected override WeaponTheme Theme => WeaponTheme.Storm;

		protected override int Cooldown => 270;

		protected override float DamageMultiplier => 1.6f;

		protected override int[] Weapons => new int[] { ItemID.ThunderStaff };

		public override bool CanActivate(Player player, Item item) => player.CheckMana(item);

		public override void Activate(Player player, Item item)
		{
			player.CheckMana(item, pay: true);

			Vector2 direction = Face(player);

			int index = Bolt(player, item, player.MountedCenter, direction * Speed, 1f);

			if (index < Main.maxProjectiles)
			{
				ArtEmpowerment.Empower(index, 1.3f, chainJumps: Jumps);
			}

			Burst(player.MountedCenter, 16, 7f, DustID.Electric);
			Sound(SoundID.Item122 with { Pitch = 0.3f }, player.Center);
		}
	}

	/// <summary>Nimbus Rod: the cloud stops raining and starts falling on people instead.</summary>
	public class Thunderhead : FamilyArt
	{
		private const float Radius = 200f;
		private const int Lifetime = 480;

		protected override WeaponTheme Theme => WeaponTheme.Sky;

		protected override int Cooldown => 420;

		protected override float DamageMultiplier => 1.2f;

		protected override int[] Weapons => new int[] { ItemID.NimbusRod };

		public override bool CanActivate(Player player, Item item) => player.CheckMana(item);

		public override void Activate(Player player, Item item)
		{
			player.CheckMana(item, pay: true);

			Face(player);

			int index = Zone(player, item, Main.MouseWorld, Radius, BuffID.Electrified);

			if (index < Main.maxProjectiles)
			{
				Main.projectile[index].timeLeft = Lifetime;
				Main.projectile[index].netUpdate = true;
			}

			Burst(Main.MouseWorld, 24, 7f, DustID.Cloud);
			Sound(SoundID.Item122 with { Pitch = -0.3f }, player.Center);
		}
	}

	/// <summary>Vilethorn: the whole hedge comes up at once instead of one spine at a time.</summary>
	public class VileHedge : FamilyArt
	{
		protected override WeaponTheme Theme => WeaponTheme.Corruption;

		protected override int Cooldown => 240;

		protected override float DamageMultiplier => 1.4f;

		protected override int[] Weapons => new int[] { ItemID.Vilethorn };

		public override bool CanActivate(Player player, Item item) => player.CheckMana(item);

		public override void Activate(Player player, Item item)
		{
			player.CheckMana(item, pay: true);

			Vector2 direction = Face(player);
			float way = direction.X >= 0f ? 1f : -1f;

			Projectile.NewProjectile(player.GetSource_ItemUse(item), player.MountedCenter, Vector2.Zero,
				ModContent.ProjectileType<ThornRoots>(), Damage(player, item),
				player.GetWeaponKnockback(item), player.whoAmI, way, player.Bottom.X, player.Bottom.Y);

			Burst(player.MountedCenter, 18, 6f, DustID.CorruptGibs);
			Sound(SoundID.Item8, player.Center);
		}
	}

	/// <summary>Ball O' Hurt: the ball is let go entirely and keeps going on its own.</summary>
	public class LooseBall : FamilyArt
	{
		private const int Balls = 4;
		private const float Speed = 14f;

		protected override WeaponTheme Theme => WeaponTheme.Corruption;

		protected override int Cooldown => 240;

		protected override float DamageMultiplier => 1.5f;

		protected override int[] Weapons => new int[] { ItemID.BallOHurt };

		public override void Activate(Player player, Item item)
		{
			Vector2 direction = Face(player);

			for (int i = 0; i < Balls; i++)
			{
				Vector2 velocity = direction.RotatedBy((i - (Balls - 1) / 2f) * 0.3f) * Speed;

				int index = Bolt(player, item, player.MountedCenter, velocity, 3f);

				if (index < Main.maxProjectiles)
				{
					Main.projectile[index].penetrate = -1;
					Main.projectile[index].timeLeft = 400;
					Main.projectile[index].netUpdate = true;
				}
			}

			Burst(player.MountedCenter, 16, 6f, DustID.CorruptGibs);
			Sound(SoundID.Item1 with { Pitch = -0.3f }, player.Center);
		}
	}

	/// <summary>The Rotted Fork: three prongs driven out at once, and they stay in.</summary>
	public class RottedProngs : FamilyArt
	{
		private const int Prongs = 3;
		private const float Speed = 26f;

		protected override WeaponTheme Theme => WeaponTheme.Crimson;

		protected override int Cooldown => 240;

		protected override float DamageMultiplier => 1.9f;

		protected override int[] Weapons => new int[] { ItemID.TheRottedFork };

		public override void Activate(Player player, Item item)
		{
			Vector2 direction = Face(player);

			for (int i = 0; i < Prongs; i++)
			{
				Vector2 from = player.MountedCenter + direction.RotatedBy(MathHelper.PiOver2) * ((i - 1) * 26f);

				int index = Bolt(player, item, from, direction * Speed, 0f, BuffID.Bleeding);

				if (index < Main.maxProjectiles)
				{
					Main.projectile[index].penetrate = 3;
					Main.projectile[index].timeLeft = 30;
					Main.projectile[index].netUpdate = true;
				}
			}

			Burst(player.MountedCenter + direction * 40f, 16, 6f, DustID.Blood);
			Sound(SoundID.Item1 with { Pitch = -0.2f }, player.Center);
		}
	}

	/// <summary>Crimson Rod: the cloud stops raining blood and starts feeding whoever called it.</summary>
	public class BloodCloud : FamilyArt
	{
		private const float Radius = 190f;
		private const int Lifetime = 420;
		private const int Heal = 2;
		private const int HealEvery = 30;

		protected override WeaponTheme Theme => WeaponTheme.Crimson;

		protected override int Cooldown => 420;

		protected override float DamageMultiplier => 1.2f;

		protected override int[] Weapons => new int[] { ItemID.CrimsonRod };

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

			// Standing under it is worth something to the one who called it.
			player.AddBuff(BuffID.RapidHealing, Lifetime);

			Burst(Main.MouseWorld, 24, 7f, DustID.Blood);
			Sound(SoundID.Item8 with { Pitch = -0.3f }, player.Center);
		}
	}
}
