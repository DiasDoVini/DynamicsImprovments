using Microsoft.Xna.Framework;
using Terraria;
using Terraria.Graphics.CameraModifiers;
using Terraria.ModLoader;

namespace DynamicsImprovments.Common.Effects
{
	/// <summary>
	/// Holds the camera on one spot while an art throws the player somewhere else, so a blink does
	/// not whip the screen across the world and back. An art calls <see cref="Hold"/> every tick it
	/// wants the view kept; the moment it stops, the view eases back to the player on its own.
	/// </summary>
	public class ArtCamera : ModSystem
	{
		private const float BlendSpeed = 0.1f;

		private static Vector2? anchor;
		private static float blend;
		private static bool heldThisTick;

		public static void Hold(Vector2 worldPoint)
		{
			anchor = worldPoint;
			heldThisTick = true;
		}

		public override void PostUpdateEverything()
		{
			blend = MathHelper.Clamp(blend + (heldThisTick ? BlendSpeed : -BlendSpeed), 0f, 1f);
			heldThisTick = false;

			if (blend <= 0f)
			{
				anchor = null;
			}
		}

		/// <summary>
		/// A punch of the view away from a point, for the moment a heavy art lands. Strength is in
		/// pixels; anything past a dozen is a very big hit.
		/// </summary>
		public static void Shake(Vector2 from, float strength, int frames = 12)
		{
			if (Main.dedServ)
			{
				return;
			}

			Main.instance.CameraModifiers.Add(new PunchCameraModifier(from, Main.rand.NextVector2Unit(),
				strength, 8f, frames, 2000f));
		}

		public override void ModifyScreenPosition()
		{
			if (anchor is not Vector2 point || blend <= 0f)
			{
				return;
			}

			Vector2 held = point - new Vector2(Main.screenWidth, Main.screenHeight) * 0.5f;
			Main.screenPosition = Vector2.Lerp(Main.screenPosition, held, blend);
		}

		public override void OnWorldUnload()
		{
			anchor = null;
			blend = 0f;
			heldThisTick = false;
		}
	}
}
