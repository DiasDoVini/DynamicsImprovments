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
	/// <summary>Generic art for magic staffs: hold to pour mana in, release for an overcharged spell.</summary>
	public class Overcharge : WeaponArt
	{
		public override bool AppliesTo(Item item)
		{
			return IsMagicWeapon(item) && item.type < Item.staff.Length && Item.staff[item.type];
		}

		internal static bool IsMagicWeapon(Item item)
		{
			return item.damage > 0
				&& item.mana > 0
				&& item.shoot > ProjectileID.None
				&& item.CountsAsClass(DamageClass.Magic)
				// Channelled magic has an art of its own; a hidden weapon sprite is no reason to miss out.
				&& !item.channel;
		}

		public override bool CanActivate(Player player, Item item) => player.CheckMana(item);

		public override int GetCooldown(Player player, Item item) => 150;

		public override void Activate(Player player, Item item)
		{
			StartHeldArt<MagicOvercharge>(player, item, 1f, 1f);
		}
	}

	/// <summary>Generic art for magic books: pages circle the player, casting the book's spell.</summary>
	public class PageStorm : WeaponArt
	{
		private const int Pages = 4;
		private const int ManaCost = 4; // times the book's own cost
		private const float DamageMultiplier = 0.6f;

		public override bool AppliesTo(Item item)
		{
			return Overcharge.IsMagicWeapon(item) && (item.type >= Item.staff.Length || !Item.staff[item.type]);
		}

		public override bool CanActivate(Player player, Item item) => player.CheckMana(item, item.mana * ManaCost);

		public override int GetCooldown(Player player, Item item) => 300;

		public override void Activate(Player player, Item item)
		{
			player.CheckMana(item, item.mana * ManaCost, pay: true);

			int damage = (int)(player.GetWeaponDamage(item) * DamageMultiplier);

			for (int i = 0; i < Pages; i++)
			{
				Projectile.NewProjectile(player.GetSource_ItemUse(item), player.Center, Vector2.Zero,
					ModContent.ProjectileType<SpellPage>(), damage, player.GetWeaponKnockback(item), player.whoAmI,
					item.type, MathHelper.TwoPi * i / Pages);
			}

			SoundEngine.PlaySound(SoundID.Item8 with { Pitch = 0.3f }, player.Center);
		}
	}

	/// <summary>Generic art for summon staffs: every minion charges the cursor, hitting harder.</summary>
	public class Rally : WeaponArt
	{
		private const float DashSpeed = 18f;
		private const int BuffTime = 5 * 60;

		public override bool AppliesTo(Item item)
		{
			return item.damage > 0 && item.shoot > ProjectileID.None && !item.sentry && item.CountsAsClass(DamageClass.Summon);
		}

		public override int GetCooldown(Player player, Item item) => 300;

		public override void Activate(Player player, Item item)
		{
			player.AddBuff(ModContent.BuffType<Rallied>(), BuffTime);

			Vector2 target = Main.MouseWorld;

			foreach (Projectile minion in Main.ActiveProjectiles)
			{
				if (minion.owner != player.whoAmI || !minion.minion)
				{
					continue;
				}

				minion.velocity = (target - minion.Center).SafeNormalize(Vector2.UnitX) * DashSpeed;
				minion.netUpdate = true;
			}

			SoundEngine.PlaySound(SoundID.Item44, player.Center);

			if (!Main.dedServ)
			{
				for (int i = 0; i < 20; i++)
				{
					Dust dust = Dust.NewDustPerfect(target, DustID.ShadowbeamStaff, Main.rand.NextVector2Circular(5f, 5f), 0, default, 1.3f);
					dust.noGravity = true;
				}
			}
		}
	}

	/// <summary>Generic art for whips: reel a light enemy in, or pull yourself to a heavy one.</summary>
	public class Lasso : WeaponArt
	{
		public override bool AppliesTo(Item item)
		{
			return item.damage > 0 && item.shoot > ProjectileID.None && item.CountsAsClass(DamageClass.SummonMeleeSpeed);
		}

		public override int GetCooldown(Player player, Item item) => 150;

		public override void Activate(Player player, Item item)
		{
			Vector2 direction = AimDirection(player);

			player.ChangeDir(direction.X >= 0f ? 1 : -1);

			Projectile.NewProjectile(player.GetSource_ItemUse(item), player.MountedCenter, direction * 26f,
				ModContent.ProjectileType<LassoProjectile>(), player.GetWeaponDamage(item), 0f, player.whoAmI, item.type);

			player.GetModPlayer<WeaponArtPlayer>().StartPose(direction, 12);
			SoundEngine.PlaySound(SoundID.Item152, player.Center);
		}
	}
}
