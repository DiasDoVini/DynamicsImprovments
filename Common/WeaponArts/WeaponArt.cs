using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;

namespace DynamicsImprovments.Common.WeaponArts
{
	/// <summary>
	/// An "Art of War": a special attack triggered by the Weapon Art keybind while holding a weapon.
	/// Generic arts cover a whole class of weapons (e.g. every spear); unique arts target specific
	/// items and should return a higher <see cref="Priority"/> so they win over the generic one.
	/// </summary>
	public abstract class WeaponArt : ModType, ILocalizedModType
	{
		public string LocalizationCategory => "WeaponArts";

		public LocalizedText DisplayName => this.GetLocalization(nameof(DisplayName), PrettyPrintName);

		public LocalizedText Description => this.GetLocalization(nameof(Description), () => "");

		/// <summary>When several arts apply to the same item, the highest priority is used.</summary>
		public virtual int Priority => 0;

		public abstract bool AppliesTo(Item item);

		/// <summary>Ticks before any art can be used again.</summary>
		public abstract int GetCooldown(Player player, Item item);

		public virtual bool CanActivate(Player player, Item item) => true;

		/// <summary>Runs on the owning client only; spawn synced entities (projectiles) from here.</summary>
		public abstract void Activate(Player player, Item item);

		/// <summary>
		/// While set, an art being activated belongs to a clone standing this far from the player, not to
		/// the player themselves. Arts that move the player skip that part; held arts hand it to the
		/// projectile they spawn.
		/// </summary>
		internal static Vector2? PhantomOffset;

		/// <summary>True while the art being activated is a clone's.</summary>
		protected static bool IsPhantomActivation => PhantomOffset.HasValue;

		internal static Vector2 AimDirection(Player player)
		{
			return (Main.MouseWorld - player.MountedCenter).SafeNormalize(Vector2.UnitX * player.direction);
		}

		/// <summary>
		/// Starts an art that keeps the weapon in hand, aimed at the cursor, and blocks normal attacks
		/// until it ends.
		/// </summary>
		protected static void StartHeldArt<T>(Player player, Item item, float damageMultiplier, float knockbackMultiplier)
			where T : HeldArtProjectile
		{
			int damage = (int)(player.GetWeaponDamage(item) * damageMultiplier);
			float knockback = player.GetWeaponKnockback(item) * knockbackMultiplier;
			float aim = AimDirection(player).ToRotation();

			int index = Projectile.NewProjectile(player.GetSource_ItemUse(item), player.MountedCenter, Vector2.Zero,
				ModContent.ProjectileType<T>(), damage, knockback, player.whoAmI, item.type, 0f, aim);

			if (PhantomOffset is Vector2 offset && index < Main.maxProjectiles && Main.projectile[index].ModProjectile is HeldArtProjectile phantom)
			{
				phantom.MakePhantom(offset);
			}

			// The projectile keeps this refreshed while alive; this covers the tick before its first update.
			player.GetModPlayer<WeaponArtPlayer>().BusyTime = 2;
		}

		protected sealed override void Register()
		{
			ModTypeLookup<WeaponArt>.Register(this);
			WeaponArtSystem.Arts.Add(this);
		}

		public sealed override void SetupContent()
		{
			// Touch the texts so their keys are registered for the localization files.
			_ = DisplayName;
			_ = Description;
			SetStaticDefaults();
		}
	}
}
