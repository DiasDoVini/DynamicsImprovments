using System;
using DynamicsImprovments.Common.Tools;
using DynamicsImprovments.Common.WeaponArts;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Audio;
using Terraria.ID;

namespace DynamicsImprovments.Content.Projectiles
{
	/// <summary>
	/// The pickaxe art: the player bores forward, carving a three-tile-wide tunnel. Stronger
	/// pickaxes carry further, since the dash lasts longer.
	/// </summary>
	public class TunnelBore : HeldArtProjectile
	{
		private const float DashSpeed = 9f;
		private const int BaseTime = 18;

		// Tiles dug around the point just ahead of the player: 1 means a 3x3 opening.
		private const int Radius = 1;

		public override int Duration => BaseTime + PowerBonus;

		/// <summary>Stronger pickaxes bore for longer, so the tunnel gets deeper.</summary>
		private int PowerBonus => Math.Clamp(ArtItem.pick / 5, 0, 24);

		protected override void UpdateBlade()
		{
			Vector2 direction = AimAngle.ToRotationVector2();
			BladeAngle = AimAngle;
			Handle = HandPosition;

			if ((int)Timer % 6 == 1)
			{
				SoundEngine.PlaySound(SoundID.Dig, Owner.Center);
			}

			if (IsPhantom)
			{
				// A clone only mimes the dig: one tunnel per press is enough.
				MovePhantom(direction * DashSpeed);
				return;
			}

			if (Projectile.owner != Main.myPlayer)
			{
				return;
			}

			Owner.velocity = direction * DashSpeed;
			Owner.fallStart = (int)(Owner.position.Y / 16f);

			// Carve just ahead of the player so the tunnel opens up before they get there.
			Vector2 ahead = Owner.Center + direction * 28f;
			MiningHelper.MineArea(Owner, ahead.ToTileCoordinates(), Radius, ArtItem.pick);
		}
	}
}
