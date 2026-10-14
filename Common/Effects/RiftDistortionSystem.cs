using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using ReLogic.Content;
using Terraria;
using Terraria.Graphics.Effects;
using Terraria.Graphics.Shaders;
using Terraria.ModLoader;

namespace DynamicsImprovments.Common.Effects
{
	/// <summary>
	/// Collects the rifts and slashes projectiles request each tick and hands them to one shared
	/// screen filter (Assets/Effects/DimensionalRift). Filters are global, so a filter per
	/// projectile could only show one of them at a time.
	/// </summary>
	public class RiftDistortionSystem : ModSystem
	{
		public const string FilterName = "DynamicsImprovments:DimensionalRift";

		// Must match MAX_RIFTS and MAX_SLASHES in DimensionalRift.fx.
		public const int MaxRifts = 4;
		public const int MaxSlashes = 24;

		private static readonly List<Vector4> pendingRifts = new();
		private static readonly List<(Vector4 Line, Vector4 Cut)> pendingSlashes = new();

		public static bool Available { get; private set; }

		/// <summary>A sphere of warped space for this tick only. Intensity goes from 0 to 1.</summary>
		public static void AddRift(Vector2 center, float radius, float intensity)
		{
			if (Available && radius > 0f && intensity > 0f && pendingRifts.Count < MaxRifts)
			{
				pendingRifts.Add(new Vector4(center, radius, intensity));
			}
		}

		/// <summary>
		/// A cut through space for this tick only: the image on each side slides <paramref name="shear"/>
		/// pixels along it, and a glowing line of <paramref name="width"/> half width marks it.
		/// </summary>
		public static void AddSlash(Vector2 center, float angle, float halfLength, float shear, float glow, float width)
		{
			if (Available && halfLength > 0f && pendingSlashes.Count < MaxSlashes)
			{
				pendingSlashes.Add((new Vector4(center, angle, halfLength), new Vector4(shear, glow, width, 0f)));
			}
		}

		public override void Load()
		{
			if (Main.dedServ)
			{
				return;
			}

			try
			{
				Asset<Effect> effect = ModContent.Request<Effect>("DynamicsImprovments/Assets/Effects/DimensionalRift", AssetRequestMode.ImmediateLoad);
				Filters.Scene[FilterName] = new Filter(new RiftShaderData(effect, "RiftPass"), EffectPriority.High);
				Available = true;
			}
			catch (Exception exception)
			{
				// The attack still works without the warp, so a driver that rejects the shader
				// should not take the whole mod down with it.
				Mod.Logger.Warn("Dimensional rift shader unavailable: " + exception.Message);
				Available = false;
			}
		}

		public override void Unload()
		{
			Available = false;
			pendingRifts.Clear();
			pendingSlashes.Clear();
			RiftShaderData.Clear();
		}

		public override void OnWorldUnload()
		{
			pendingRifts.Clear();
			pendingSlashes.Clear();
			RiftShaderData.Clear();

			if (Available && Filters.Scene[FilterName]?.IsActive() == true)
			{
				Filters.Scene.Deactivate(FilterName);
			}
		}

		public override void PostUpdateEverything()
		{
			if (!Available)
			{
				return;
			}

			RiftShaderData.Publish(pendingRifts, pendingSlashes);
			pendingRifts.Clear();
			pendingSlashes.Clear();

			Filter filter = Filters.Scene[FilterName];
			bool wanted = RiftShaderData.RiftCount > 0 || RiftShaderData.SlashCount > 0;

			if (wanted && !filter.IsActive())
			{
				Filters.Scene.Activate(FilterName, Main.LocalPlayer.Center);
			}
			else if (!wanted && filter.IsActive())
			{
				Filters.Scene.Deactivate(FilterName);
			}
		}

		private class RiftShaderData : ScreenShaderData
		{
			private static readonly Vector4[] rifts = new Vector4[MaxRifts];
			private static readonly Vector4[] lines = new Vector4[MaxSlashes];
			private static readonly Vector4[] cuts = new Vector4[MaxSlashes];

			private static readonly Vector4[] shiftedRifts = new Vector4[MaxRifts];
			private static readonly Vector4[] shiftedLines = new Vector4[MaxSlashes];

			public static int RiftCount { get; private set; }

			public static int SlashCount { get; private set; }

			public RiftShaderData(Asset<Effect> shader, string passName) : base(shader, passName)
			{
			}

			public static void Publish(List<Vector4> newRifts, List<(Vector4 Line, Vector4 Cut)> newSlashes)
			{
				RiftCount = newRifts.Count;
				SlashCount = newSlashes.Count;

				for (int i = 0; i < RiftCount; i++)
				{
					rifts[i] = newRifts[i];
				}

				for (int i = 0; i < SlashCount; i++)
				{
					lines[i] = newSlashes[i].Line;
					cuts[i] = newSlashes[i].Cut;
				}
			}

			public static void Clear()
			{
				RiftCount = 0;
				SlashCount = 0;
			}

			public override void Apply()
			{
				// The base class hands the shader uScreenPosition less offScreenRange, so world
				// positions must be shifted the same way.
				Vector4 shift = new(Main.offScreenRange, Main.offScreenRange, 0f, 0f);

				for (int i = 0; i < RiftCount; i++)
				{
					shiftedRifts[i] = rifts[i] - shift;
				}

				for (int i = 0; i < SlashCount; i++)
				{
					shiftedLines[i] = lines[i] - shift;
				}

				EffectParameterCollection parameters = Shader.Parameters;
				parameters["uRiftCount"]?.SetValue((float)RiftCount);
				parameters["uRift"]?.SetValue(shiftedRifts);
				parameters["uSlashCount"]?.SetValue((float)SlashCount);
				parameters["uSlashLine"]?.SetValue(shiftedLines);
				parameters["uSlashCut"]?.SetValue(cuts);
				base.Apply();
			}
		}
	}
}
