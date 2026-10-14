using DynamicsImprovments.Content.Projectiles;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace DynamicsImprovments.Content.WeaponArts
{
	/// <summary>North Pole: Throw Spear that freezes what it hits.</summary>
	public class InstantFreeze : ThrowSpear
	{
		public override int Priority => 1;

		protected override int ProjectileType => ModContent.ProjectileType<FrostSpear>();

		public override bool AppliesTo(Item item) => item.type == ItemID.NorthPole;

		protected override void OnThrow(Player player, Vector2 direction)
		{
			// A puff of frost off the throwing hand.
			for (int i = 0; i < 10; i++)
			{
				Dust dust = Dust.NewDustPerfect(player.MountedCenter + direction * 16f, DustID.Frost,
					direction.RotatedByRandom(0.6f) * Main.rand.NextFloat(1f, 4f), 100, default, 1.2f);
				dust.noGravity = true;
			}
		}
	}

	/// <summary>Mushroom Spear: Throw Spear that confuses and leaves a trail of mushrooms.</summary>
	public class MushroomMadness : ThrowSpear
	{
		public override int Priority => 1;

		protected override int ProjectileType => ModContent.ProjectileType<MushroomSpearThrown>();

		public override bool AppliesTo(Item item) => item.type == ItemID.MushroomSpear;
	}
}
