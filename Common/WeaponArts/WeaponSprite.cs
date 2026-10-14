using System;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;

namespace DynamicsImprovments.Common.WeaponArts
{
	/// <summary>
	/// The sprite a weapon shows while being used, plus the direction its tip points to in the texture.
	/// Spears and shortswords attack with a projectile whose sprite differs from the inventory icon, so
	/// that one is used when available; everything else uses the item sprite.
	/// </summary>
	public readonly struct WeaponSprite
	{
		public readonly Texture2D Texture;
		public readonly Rectangle Frame;
		public readonly float TipAngle;

		private WeaponSprite(Texture2D texture, Rectangle frame, float tipAngle)
		{
			Texture = texture;
			Frame = frame;
			TipAngle = tipAngle;
		}

		/// <summary>Distance from the handle to the tip along the blade, in pixels.</summary>
		public float Length => MathF.Abs(Frame.Width * MathF.Cos(TipAngle)) + MathF.Abs(Frame.Height * MathF.Sin(TipAngle));

		/// <summary>Client only: textures are not loaded on the server.</summary>
		public static WeaponSprite For(int itemType)
		{
			int shoot = ContentSamples.ItemsByType.TryGetValue(itemType, out Item item) ? item.shoot : ProjectileID.None;

			if (shoot > ProjectileID.None && ContentSamples.ProjectilesByType.TryGetValue(shoot, out Projectile sample))
			{
				if (sample.aiStyle == ProjAIStyleID.Spear)
				{
					return FromProjectile(shoot, -MathHelper.PiOver4 * 3f);
				}

				if (sample.aiStyle == ProjAIStyleID.ShortSword)
				{
					return FromProjectile(shoot, -MathHelper.PiOver4);
				}
			}

			Main.GetItemDrawFrame(itemType, out Texture2D texture, out Rectangle frame);
			return new WeaponSprite(texture, frame, -MathHelper.PiOver4);
		}

		/// <summary>A projectile's own sprite: what a weapon actually looks like while attacking.</summary>
		public static WeaponSprite Projectile(int projectileType, float tipAngle)
		{
			return FromProjectile(projectileType, tipAngle);
		}

		/// <summary>The sprite of whatever the item shoots, or the item itself when it shoots nothing.</summary>
		public static WeaponSprite Shot(int itemType, float tipAngle)
		{
			int shoot = ContentSamples.ItemsByType.TryGetValue(itemType, out Item item) ? item.shoot : ProjectileID.None;

			return shoot > ProjectileID.None ? FromProjectile(shoot, tipAngle) : ForItem(itemType, tipAngle);
		}

		/// <summary>The item sprite with a custom tip direction, e.g. 0 for bows, which face right.</summary>
		public static WeaponSprite ForItem(int itemType, float tipAngle)
		{
			Main.GetItemDrawFrame(itemType, out Texture2D texture, out Rectangle frame);
			return new WeaponSprite(texture, frame, tipAngle);
		}

		/// <summary>Blade length that also works on the server, where it falls back to the item's size.</summary>
		public static float LengthOf(int itemType)
		{
			if (!Main.dedServ)
			{
				return For(itemType).Length;
			}

			return ContentSamples.ItemsByType.TryGetValue(itemType, out Item item)
				? new Vector2(item.width, item.height).Length()
				: 48f;
		}

		private static WeaponSprite FromProjectile(int type, float tipAngle)
		{
			Main.instance.LoadProjectile(type);
			Texture2D texture = TextureAssets.Projectile[type].Value;
			return new WeaponSprite(texture, texture.Frame(1, Main.projFrames[type]), tipAngle);
		}

		/// <summary>Draws the weapon centred on a point rather than hanging off its handle.</summary>
		public void DrawCentered(Vector2 center, float angle, bool flip, Color color, float scale)
		{
			Draw(center - angle.ToRotationVector2() * (Length * scale * 0.5f), angle, flip, color, scale);
		}

		/// <summary>
		/// Draws the weapon with its handle at <paramref name="handle"/> and its tip pointing along
		/// <paramref name="angle"/>. <paramref name="flip"/> mirrors the sprite, which keeps it from
		/// being drawn upside down when it points to the left.
		/// </summary>
		public void Draw(Vector2 handle, float angle, bool flip, Color color, float scale)
		{
			float tip = flip ? MathHelper.Pi - TipAngle : TipAngle;
			Vector2 origin = Frame.Size() * 0.5f - tip.ToRotationVector2() * (Length * 0.5f);

			Main.EntitySpriteDraw(Texture, handle - Main.screenPosition, Frame, color, angle - tip, origin, scale,
				flip ? SpriteEffects.FlipHorizontally : SpriteEffects.None);
		}
	}
}
