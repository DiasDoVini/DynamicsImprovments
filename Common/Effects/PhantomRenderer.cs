using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.ModLoader;

namespace DynamicsImprovments.Common.Effects
{
	/// <summary>
	/// Draws a translucent copy of a player somewhere else on screen: the clone that performs an art
	/// with one of the twin weapons.
	/// <para/>
	/// It draws the player themselves, moved for the one call and put straight back. A blank Player
	/// filled in by CopyVisuals is not enough: what the game draws comes from fields like head, body
	/// and cHead, which are only filled while a player updates, so such a copy comes out bare.
	/// </summary>
	public class PhantomRenderer : ModSystem
	{
		/// <summary>
		/// Draws <paramref name="source"/> at <paramref name="center"/> facing <paramref name="direction"/>,
		/// with its front arm held at <paramref name="armRotation"/>. The weapon itself is drawn by the art.
		/// </summary>
		// True while a copy is being drawn. Drawing a player from inside a player draw tramples the
		// shared draw set the game builds for it, which throws while rendering the layers.
		private static bool drawing;

		public static void Draw(Player source, Vector2 center, int direction, float armRotation, float opacity)
		{
			if (Main.dedServ || drawing || opacity <= 0f || source.ShouldNotDraw)
			{
				return;
			}

			// Everything the pose touches, kept so the player is left exactly as it was found.
			Vector2 position = source.position;
			Vector2 velocity = source.velocity;
			int facing = source.direction;
			int itemAnimation = source.itemAnimation;
			int itemAnimationMax = source.itemAnimationMax;
			float itemRotation = source.itemRotation;
			int heldProj = source.heldProj;
			float fullRotation = source.fullRotation;
			Vector2 fullRotationOrigin = source.fullRotationOrigin;
			Player.CompositeArmData frontArm = source.compositeFrontArm;

			try
			{
				drawing = true;

				source.position = center - source.Size * 0.5f;
				source.velocity = Vector2.Zero;
				source.direction = direction;

				// No weapon in the clone's hands: the art draws the one it is using.
				source.itemAnimation = 0;
				source.itemAnimationMax = 0;
				source.itemRotation = 0f;
				source.heldProj = -1;

				source.fullRotation = 0f;
				source.fullRotationOrigin = source.Size * 0.5f;
				source.SetCompositeArmFront(true, Player.CompositeArmStretchAmount.Full, armRotation);

				// DrawPlayer runs its own batch, so close the projectile batch and open it again after,
				// with exactly the settings vanilla uses for projectiles. Anything else rescales the
				// sprites drawn after this one.
				Main.spriteBatch.End();

				Main.PlayerRenderer.DrawPlayer(Main.Camera, source, source.position, source.fullRotation, source.fullRotationOrigin, 1f - opacity);

				Main.spriteBatch.Begin(SpriteSortMode.Deferred, BlendState.AlphaBlend, Main.DefaultSamplerState,
					DepthStencilState.None, Main.Rasterizer, null, Main.Transform);
			}
			finally
			{
				drawing = false;

				source.position = position;
				source.velocity = velocity;
				source.direction = facing;
				source.itemAnimation = itemAnimation;
				source.itemAnimationMax = itemAnimationMax;
				source.itemRotation = itemRotation;
				source.heldProj = heldProj;
				source.fullRotation = fullRotation;
				source.fullRotationOrigin = fullRotationOrigin;
				source.compositeFrontArm = frontArm;
			}
		}
	}
}
