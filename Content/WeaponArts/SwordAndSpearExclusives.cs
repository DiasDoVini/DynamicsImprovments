using DynamicsImprovments.Common.WeaponArts;
using DynamicsImprovments.Content.Projectiles;
using Terraria;
using Terraria.ID;

namespace DynamicsImprovments.Content.WeaponArts
{
	/// <summary>Enchanted Sword: a five-move combo, each move sending a slash flying.</summary>
	public class HerosCombo : WeaponArt
	{
		public override int Priority => 1;

		public override bool AppliesTo(Item item) => item.type == ItemID.EnchantedSword;

		public override int GetCooldown(Player player, Item item) => 120;

		public override void Activate(Player player, Item item)
		{
			StartHeldArt<HeroComboProjectile>(player, item, 1f, 1f);
		}
	}

	/// <summary>Gungnir: hold to rise and charge, release to hurl the spear with a beam of light.</summary>
	public class ForcefulThrow : WeaponArt
	{
		public override int Priority => 1;

		public override bool AppliesTo(Item item) => item.type == ItemID.Gungnir;

		public override int GetCooldown(Player player, Item item) => 150;

		public override void Activate(Player player, Item item)
		{
			StartHeldArt<GungnirCharge>(player, item, 1f, 1f);
		}
	}

	/// <summary>Katana: blink forward through everything, leaving a trail of cuts behind.</summary>
	public class Iaijutsu : WeaponArt
	{
		public override int Priority => 1;

		public override bool AppliesTo(Item item) => item.type == ItemID.Katana;

		public override int GetCooldown(Player player, Item item) => 150;

		public override void Activate(Player player, Item item)
		{
			StartHeldArt<KatanaIai>(player, item, 0.8f, 1.5f);
		}
	}
}
