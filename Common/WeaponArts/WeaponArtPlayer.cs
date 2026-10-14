using System.Collections.Generic;
using DynamicsImprovments.Common.Effects;
using DynamicsImprovments.Common.Integration;
using DynamicsImprovments.Common.Tools;
using DynamicsImprovments.Content.Projectiles;
using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.GameInput;
using Terraria.Audio;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;
using Terraria.ModLoader.IO;

namespace DynamicsImprovments.Common.WeaponArts
{
	public class WeaponArtPlayer : ModPlayer
	{
		public int Cooldown;

		// Ticks left in an art that keeps the weapon in hand; normal attacks are blocked meanwhile.
		public int BusyTime;

		// Set every tick by the debug medallion: arts can be used back to back.
		public bool NoCooldown;

		// Set every tick by the buffs the summoner and drill arts apply.
		public bool Rallied;
		public bool Overdrive;

		// Set every tick by the fishing and Knockout Cannon arts.
		public bool FishingBoost;
		public bool Trauma;

		// Set every tick by the Piranha Gun art: the school it lets loose is far bigger.
		public bool PiranhaFrenzy;

		// Set every tick by the channelled magic art: the channel costs nothing and hits harder.
		public bool Trance;

		// Set every tick by the sword arts that last a while: the Starfury step, the Light's Bane wave
		// and the Blood Butcherer's thirst.
		public bool StarStep;
		public bool DarkOmen;
		public bool BloodThirst;

		// Set every tick by the iron guard: blows are turned aside and paid back.
		public bool Guarding;

		// Set every tick by the tool arts that show things: ore and traps, or the way to the gold.
		public bool OreSight;
		public bool GoldenNose;

		// Set every tick by the arts that put something else in the player's place.
		public bool HideBody;

		// Ticks left before the Starfury's step can carry the player again.
		private int stepCooldown;

		// Set every tick by the Arkhalis art.
		public bool FinalCut;

		// Set every tick by the War Emblem: without it the arts stay locked.
		public bool HasEmblem;

		/// <summary>Twin arts all at once, each performed by a clone, instead of one after the other.</summary>
		public bool SimultaneousArts;

		// How far apart the clones stand, across the aim.
		private const float CloneSpacing = 70f;

		// What the channelled magic art is worth while it lasts.
		private const float TranceDamage = 1.5f;

		// What the Blood Butcherer's thirst gives back per hit.
		private const float BloodThirstShare = 0.1f;
		private const int BloodThirstCap = 25;
		private const int BloodThirstBleedTime = 300;

		// The shortest gap between two hops of the Starfury's step.
		private const int StepInterval = 20;

		// How often and how far the tool sights look, in ticks and tiles.
		private const int SightInterval = 20;
		private const int SightRadius = 34;
		private const int NoseInterval = 12;
		private const int NoseRadius = 90;
		private const int NoseMotes = 5;

		// What the iron guard hands back, and how wide the answer cuts.
		private const float GuardPayback = 1.8f;
		private const float GuardCounterSpan = 150f;

		// What the Arkhalis art is worth while it lasts.
		private const float FinalCutAttackSpeed = 6f;
		private const float FinalCutDamage = 2f;

		// What the fishing art adds, and how long its hits confuse.
		// What the fishing art is worth: a share of the rod's own power, so a better rod answers better.
		// The wooden pole is 5 and the Golden Fishing Rod is 50, which lands between 10% and 100%.
		public const float FishingArtScale = 0.02f;

		// The power of the rod the call was made with.
		public int FishingBoostPower;
		private const int TraumaConfusionTime = 180;

		// Brief arm pose so the art reads as a throw/strike. Purely visual and local.
		private int poseTime;
		private float poseRotation;

		// Arts waiting their turn: the twin weapons MultiEquip lends us, fired one after another.
		private readonly List<Item> queuedArts = new();

		public override void ProcessTriggers(TriggersSet triggersSet)
		{
			if (WeaponArtSystem.JustPressed)
			{
				TryActivate();
			}

			if (HasEmblem && WeaponArtSystem.ToggleModeJustPressed)
			{
				ToggleMode();
			}
		}

		private void TryActivate()
		{
			Item item = Player.HeldItem;

			if (!HasEmblem || Cooldown > 0 || BusyTime > 0 || Player.dead || Player.CCed || Player.noItems || Player.itemAnimation > 0)
			{
				return;
			}

			WeaponArt art = WeaponArtSystem.GetArt(item);

			if (art == null || !art.CanActivate(Player, item))
			{
				return;
			}

			art.Activate(Player, item);
			Cooldown = art.GetCooldown(Player, item);

			QueueTwinArts(item);
		}

		/// <summary>
		/// With MultiEquip installed, the other weapons of the same Order join in. In sequence mode
		/// their arts run one after the other; at once, each is performed by a clone beside the player.
		/// </summary>
		private void QueueTwinArts(Item item)
		{
			queuedArts.Clear();

			foreach (Item twin in MultiEquipApi.GetTwins(Player, item))
			{
				if (twin != null && !twin.IsAir && WeaponArtSystem.GetArt(twin) != null)
				{
					queuedArts.Add(twin);
				}
			}

			if (queuedArts.Count == 0)
			{
				return;
			}

			// Keep the floating copies out while their arts play.
			MultiEquipApi.SummonCompanions(Player, item, TwinArtWindow);

			if (!SimultaneousArts)
			{
				return;
			}

			for (int i = 0; i < queuedArts.Count; i++)
			{
				ActivateAsClone(queuedArts[i], CloneOffset(i));
			}

			queuedArts.Clear();
		}

		/// <summary>Runs an art as a clone standing <paramref name="offset"/> away from the player.</summary>
		private void ActivateAsClone(Item twin, Vector2 offset)
		{
			WeaponArt art = WeaponArtSystem.GetArt(twin);

			if (art == null || !art.CanActivate(Player, twin))
			{
				return;
			}

			WeaponArt.PhantomOffset = offset;

			try
			{
				art.Activate(Player, twin);
			}
			finally
			{
				WeaponArt.PhantomOffset = null;
			}
		}

		/// <summary>Clones line up to the sides of the aim, alternating left and right and stepping back.</summary>
		private Vector2 CloneOffset(int index)
		{
			Vector2 across = (WeaponArt.AimDirection(Player).ToRotation() + MathHelper.PiOver2).ToRotationVector2();
			float side = index % 2 == 0 ? 1f : -1f;
			float distance = CloneSpacing * (index / 2 + 1);

			return across * side * distance;
		}

		/// <summary>Roughly how long the whole chain lasts, for MultiEquip's copies.</summary>
		private int TwinArtWindow => 90 + queuedArts.Count * 60;

		/// <summary>Fires the next queued art as soon as the previous one is done.</summary>
		private void UpdateQueuedArts()
		{
			if (queuedArts.Count == 0 || BusyTime > 0 || Player.dead || Player.CCed || Player.noItems)
			{
				return;
			}

			Item twin = queuedArts[0];
			queuedArts.RemoveAt(0);

			WeaponArt art = WeaponArtSystem.GetArt(twin);

			if (art != null && art.CanActivate(Player, twin))
			{
				art.Activate(Player, twin);
			}
		}

		/// <summary>Switches between the twin arts running in sequence and all at once.</summary>
		private void ToggleMode()
		{
			SimultaneousArts = !SimultaneousArts;

			string key = SimultaneousArts ? "ModeSimultaneous" : "ModeSequential";
			Main.NewText(Language.GetTextValue("Mods.DynamicsImprovments.WeaponArts." + key), 255, 210, 120);
			SoundEngine.PlaySound(SoundID.MenuTick, Player.Center);
		}

		public override void SaveData(TagCompound tag)
		{
			tag["simultaneousArts"] = SimultaneousArts;
		}

		public override void LoadData(TagCompound tag)
		{
			SimultaneousArts = tag.GetBool("simultaneousArts");
		}

		public void StartPose(Vector2 direction, int time)
		{
			poseTime = time;
			poseRotation = direction.ToRotation() - MathHelper.PiOver2;
		}

		public override void ResetEffects()
		{
			// Every one of these is put back up by its buff each tick; forgetting one here leaves the
			// art running for good.
			NoCooldown = false;
			HasEmblem = false;
			Rallied = false;
			Overdrive = false;
			FishingBoost = false;
			Trauma = false;
			FinalCut = false;
			PiranhaFrenzy = false;
			Trance = false;
			StarStep = false;
			DarkOmen = false;
			BloodThirst = false;
			Guarding = false;
			OreSight = false;
			GoldenNose = false;
			HideBody = false;

			if (stepCooldown > 0)
			{
				stepCooldown--;
			}
		}

		/// <summary>
		/// The Starfury's step is hung off the swing itself, which can come round more than once in
		/// the same animation; this keeps it to one hop at a time.
		/// </summary>
		public bool TakeStep()
		{
			if (stepCooldown > 0)
			{
				return false;
			}

			stepCooldown = StepInterval;

			return true;
		}

		/// <summary>
		/// Behind the iron guard nothing lands: the blow is turned aside and thrown straight back at
		/// whatever tried it.
		/// </summary>
		public override bool FreeDodge(Player.HurtInfo info)
		{
			if (!Guarding)
			{
				return false;
			}

			Counter(info);

			return true;
		}

		/// <summary>The answer to a blow that was turned aside.</summary>
		private void Counter(Player.HurtInfo info)
		{
			Vector2 back = new Vector2(info.HitDirection, -0.2f).SafeNormalize(Vector2.UnitX);

			SoundEngine.PlaySound(SoundID.Item37 with { Pitch = 0.3f }, Player.Center);
			ArtCamera.Shake(Player.Center, 6f, 8);

			if (Player.whoAmI == Main.myPlayer)
			{
				// Worth what the blow would have been, and then some.
				int damage = (int)(info.Damage * GuardPayback);

				Projectile.NewProjectile(Player.GetSource_Misc("WeaponArt"), Player.MountedCenter, back * 9f,
					ModContent.ProjectileType<ArtSlash>(), damage, 6f, Player.whoAmI,
					(float)WeaponTheme.Iron, GuardCounterSpan);
			}

			if (Main.dedServ)
			{
				return;
			}

			for (int i = 0; i < 20; i++)
			{
				Dust spark = Dust.NewDustPerfect(Player.MountedCenter + back * 16f, DustID.Iron,
					back.RotatedByRandom(0.8f) * Main.rand.NextFloat(3f, 8f), 100, default, 1.3f);
				spark.noGravity = true;
			}
		}

		/// <summary>Arts that put something else in the player's place hide the player themselves.</summary>
		public override void HideDrawLayers(PlayerDrawSet drawInfo)
		{
			if (!HideBody)
			{
				return;
			}

			foreach (PlayerDrawLayer layer in PlayerDrawLayerLoader.Layers)
			{
				layer.Hide();
			}
		}

		public override void PostUpdate()
		{
			if (NoCooldown)
			{
				Cooldown = 0;
			}

			UpdateQueuedArts();

			// The cooldown only runs once the art is over, so holding a charge does not eat into it.
			if (BusyTime > 0)
			{
				BusyTime--;
			}
			else if (Cooldown > 0)
			{
				Cooldown--;
			}
		}

		public override bool CanUseItem(Item item) => BusyTime <= 0;

		public override void PostUpdateEquips()
		{
			if (FinalCut)
			{
				Player.GetAttackSpeed(DamageClass.Generic) *= FinalCutAttackSpeed;
			}
		}

		public override void ModifyWeaponDamage(Item item, ref StatModifier damage)
		{
			if (FinalCut)
			{
				damage *= FinalCutDamage;
			}

			if (Trance && IsChannelledMagic(item))
			{
				damage *= TranceDamage;
			}
		}

		public override void ModifyManaCost(Item item, ref float reduce, ref float mult)
		{
			// Deep in the channel the mana simply stops being spent.
			if (Trance && IsChannelledMagic(item))
			{
				mult = 0f;
			}
		}

		/// <summary>A magic weapon that is kept going by holding it, which is what the trance feeds on.</summary>
		internal static bool IsChannelledMagic(Item item)
		{
			return item.channel && item.mana > 0 && item.damage > 0 && item.CountsAsClass(DamageClass.Magic);
		}

		public override void GetFishingLevel(Item fishingRod, Item bait, ref float fishingLevel)
		{
			if (FishingBoost)
			{
				fishingLevel *= 1f + FishingBoostPower * FishingArtScale;
			}
		}

		public override void OnHitNPC(NPC target, NPC.HitInfo hit, int damageDone)
		{
			if (Trauma)
			{
				target.AddBuff(BuffID.Confused, TraumaConfusionTime);
			}

			if (BloodThirst)
			{
				Drink(target, damageDone);
			}
		}

		/// <summary>A share of the wound comes back as life, while the thirst lasts.</summary>
		private void Drink(NPC target, int damageDone)
		{
			int healed = (int)MathHelper.Clamp(damageDone * BloodThirstShare, 1f, BloodThirstCap);

			Player.statLife = System.Math.Min(Player.statLife + healed, Player.statLifeMax2);
			Player.HealEffect(healed);

			target.AddBuff(BuffID.Bleeding, BloodThirstBleedTime);

			if (Main.netMode == NetmodeID.MultiplayerClient)
			{
				NetMessage.SendData(MessageID.PlayerLifeMana, number: Player.whoAmI);
			}
		}

		public override void PostUpdateMiscEffects()
		{
			MineWide();
			ShowOre();
			SmellGold();
		}

		/// <summary>
		/// The hallowed pick's light: every few ticks it puts a mote on the ore nearby, on anything
		/// waiting to go off, and on whatever is moving in the dark.
		/// </summary>
		private void ShowOre()
		{
			if (!OreSight || Main.dedServ || Player.whoAmI != Main.myPlayer || Main.GameUpdateCount % SightInterval != 0)
			{
				return;
			}

			foreach (Point ore in MiningHelper.FindOre(Player.Center.ToTileCoordinates(), SightRadius))
			{
				Dust mote = Dust.NewDustPerfect(ore.ToWorldCoordinates(), DustID.AncientLight, Vector2.Zero, 120,
					new Color(255, 240, 170), 0.9f);
				mote.noGravity = true;
			}

			foreach (Point trap in MiningHelper.FindTraps(Player.Center.ToTileCoordinates(), SightRadius))
			{
				Dust warning = Dust.NewDustPerfect(trap.ToWorldCoordinates(), DustID.AncientLight, Vector2.Zero, 120,
					new Color(255, 90, 90), 1.1f);
				warning.noGravity = true;
			}

			foreach (NPC npc in Main.ActiveNPCs)
			{
				if (!npc.friendly && Vector2.Distance(npc.Center, Player.Center) < SightRadius * 16f)
				{
					Dust seen = Dust.NewDustPerfect(npc.Top, DustID.AncientLight, Vector2.Zero, 120,
						new Color(255, 150, 90), 1.2f);
					seen.noGravity = true;
				}
			}
		}

		/// <summary>The gold pick's nose: a line of motes pointing at the nearest gold there is.</summary>
		private void SmellGold()
		{
			if (!GoldenNose || Main.dedServ || Player.whoAmI != Main.myPlayer || Main.GameUpdateCount % NoseInterval != 0)
			{
				return;
			}

			if (MiningHelper.NearestGold(Player.Center.ToTileCoordinates(), NoseRadius) is not Point gold)
			{
				return;
			}

			Vector2 toward = (gold.ToWorldCoordinates() - Player.Center).SafeNormalize(Vector2.Zero);

			for (int i = 1; i <= NoseMotes; i++)
			{
				Dust arrow = Dust.NewDustPerfect(Player.Center + toward * (i * 26f), DustID.GoldCoin, Vector2.Zero,
					100, default, 1.1f);
				arrow.noGravity = true;
			}
		}

		/// <summary>
		/// While Overdrive lasts, mining with a pick also clears the ring of tiles around the target,
		/// turning it into a 3x3 dig. Runs on the mining player's own client only.
		/// </summary>
		private void MineWide()
		{
			if (!Overdrive || Player.whoAmI != Main.myPlayer || !Player.controlUseItem || Player.itemAnimation <= 0)
			{
				return;
			}

			Item held = Player.HeldItem;

			if (held.pick <= 0)
			{
				return;
			}

			MiningHelper.MineArea(Player, new Point(Player.tileTargetX, Player.tileTargetY), 1, held.pick);
		}

		public override void PostItemCheck()
		{
			if (poseTime > 0)
			{
				poseTime--;
				Player.SetCompositeArmFront(true, Player.CompositeArmStretchAmount.Full, poseRotation);
			}
		}
	}
}
