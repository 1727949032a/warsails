using System;
using TaleWorlds.CampaignSystem.CharacterDevelopment;
using TaleWorlds.Core;

namespace NavalDLC.CharacterDevelopment
{
	// Token: 0x02000142 RID: 322
	public class NavalPerks
	{
		// Token: 0x17000397 RID: 919
		// (get) Token: 0x06001482 RID: 5250 RVA: 0x0008B3D9 File Offset: 0x000895D9
		private static NavalPerks Instance
		{
			get
			{
				return NavalDLCManager.Instance.NavalPerks;
			}
		}

		// Token: 0x06001483 RID: 5251 RVA: 0x0008B3E5 File Offset: 0x000895E5
		public NavalPerks()
		{
			this.RegisterAll();
			this.InitializeAll();
		}

		// Token: 0x06001484 RID: 5252 RVA: 0x0008B3FC File Offset: 0x000895FC
		private void RegisterAll()
		{
			this._rollingThunder = this.Create("RollingThunder");
			this._piratesProwess = this.Create("PiratesProwess");
			this._forceful = this.Create("Forceful");
			this._bruteForce = this.Create("BruteForce");
			this._axeOfTheNorthwind = this.Create("AxeOfTheNorthwind");
			this._sunnyDisposition = this.Create("SunnyDisposition");
			this._enemyOfTheWood = this.Create("EnemyOfTheWood");
			this._navalFightingTraining = this.Create("NavalFightingTraining");
			this._terrorOfTheSeas = this.Create("TerrorOfTheSeas");
			this._rallyingCry = this.Create("RallyingCry");
			this._shatteringBlow = this.Create("ShatteringBlow");
			this._shatteringVolley = this.Create("ShatteringVolley");
			this._arr = this.Create("Arr");
			this._pirateHunter = this.Create("PirateHunter");
			this._boardingMaster = this.Create("BoardingMaster");
			this._homeTurfAdvantage = this.Create("HomeTurfAdvantage");
			this._mightyBlows = this.Create("MightyBlows");
			this._crewOfSpears = this.Create("CrewOfSpears");
			this._theSkysFury = this.Create("TheSkysFury");
			this._warriorsMight = this.Create("WarriorsMight");
			this._merchantPrince = this.Create("MerchantPrince");
			this._masterShipwright = this.Create("MasterShipwright");
			this._streamlinedOperations = this.Create("StreamlinedOperations");
			this._wellStocked = this.Create("WellStocked");
			this._navalHorde = this.Create("NavalHorde");
			this._optimization = this.Create("Optimization");
			this._gildedPurse = this.Create("GildedPurse");
			this._veteransWisdom = this.Create("VeteransWisdom");
			this._shipwrightsInsight = this.Create("ShipwrightsInsight");
			this._specialArrows = this.Create("SpecialArrows");
			this._smoothOperator = this.Create("SmoothOperator");
			this._accuracyTraining = this.Create("Accuracytraining");
			this._efficientCaptain = this.Create("EfficientCaptain");
			this._popularCaptain = this.Create("PopularCaptain");
			this._portAuthority = this.Create("PortAuthority");
			this._blessingsOfTheSea = this.Create("BlessingsOfTheSea");
			this._shipwrightsHand = this.Create("ShipwrightsHand");
			this._salvage = this.Create("Salvage");
			this._merchantFleet = this.Create("MerchantFleet");
			this._resilience = this.Create("Resilience");
			this._navalBombardment = this.Create("NavalBombardment");
			this._masterAngler = this.Create("MasterAngler");
			this._oldSaltsTouch = this.Create("OldSaltsTouch");
			this._ghostShip = this.Create("GhostShip");
			this._windRider = this.Create("WindRider");
			this._riverRaider = this.Create("RiverRaider");
			this._nightRaider = this.Create("NightRaider");
			this._windborne = this.Create("Windborne");
			this._shockAndAwe = this.Create("ShockAndAwe");
			this._theHelmsmansShield = this.Create("TheHelmsmansShield");
			this._ravenEye = this.Create("RavenEye");
			this._crowdOnTheSail = this.Create("ButterflysSting");
			this._nimbleSurge = this.Create("NimbleSurge");
			this._unflinching = this.Create("Unflinching");
			this._shoreMaster = this.Create("ShoreMaster");
			this._fleetCommander = this.Create("FleetCommander");
			this._chainToOars = this.Create("ChainToOars");
			this._stormrider = this.Create("Stormrider");
			this._masterAndCommander = this.Create("MasterAndCommander");
			this._theCorsairsEdge = this.Create("TheCorsairsEdge");
			this._seaborneFortress = this.Create("SeaborneFortress");
			this._commodore = this.Create("Commodore");
		}

		// Token: 0x06001485 RID: 5253 RVA: 0x0008B828 File Offset: 0x00089A28
		private void InitializeAll()
		{
			this._rollingThunder.Initialize("{=AtNKfDDP}Rolling Thunder", NavalSkills.Mariner, NavalPerks.GetTierCost(1), this._piratesProwess, "{=aYaJGhh9}{VALUE}% accuracy penalty from ship roll.", 12, -0.3f, 1, "{=mbcN7l2f}{VALUE}% conformity gain for pirate prisoners in your party while at sea.", 5, 0.5f, 1, 65535, 65535);
			this._piratesProwess.Initialize("{=csEbtEj5}Pirate's Prowess", NavalSkills.Mariner, NavalPerks.GetTierCost(1), this._rollingThunder, "{=7MtEpwKM}{VALUE}% melee weapon handling.", 12, 0.25f, 1, "{=bNZPW3qe}{VALUE}% loot from defeated merchant convoys.", 5, 0.3f, 1, 65535, 65535);
			this._forceful.Initialize("{=4f7RcvYj}Forceful", NavalSkills.Mariner, NavalPerks.GetTierCost(2), this._bruteForce, "{=F1CJo2wX}{VALUE}% shield hitpoints.", 12, 0.3f, 1, "{=yfpyCOuu}{VALUE}% damage to shields dealt by crew.", 13, 0.3f, 1, 65535, 0);
			this._bruteForce.Initialize("{=DLcRb2jH}Brute Force", NavalSkills.Mariner, NavalPerks.GetTierCost(2), this._forceful, "{=Jbc2m29I}{VALUE}% kicking and bashing damage.", 12, 0.5f, 1, "{=kbkKPD3A}{VALUE}% melee knock back dealt by crew.", 13, 0.5f, 1, 65535, 4);
			this._axeOfTheNorthwind.Initialize("{=mhzGQYl9}Axe of the North Wind", NavalSkills.Mariner, NavalPerks.GetTierCost(3), this._sunnyDisposition, "{=SlnKlVOl}{VALUE}% damage dealt by axes.", 12, 0.2f, 1, "{=8STt46ci}{VALUE} morale for mariner troops at start of battle.", 5, 20f, 0, 65535, 65535);
			this._sunnyDisposition.Initialize("{=MKOmGiqt}Sunny Disposition", NavalSkills.Mariner, NavalPerks.GetTierCost(3), this._axeOfTheNorthwind, "{=VB9rTE73}{VALUE}% damage dealt by swords.", 12, 0.2f, 1, "{=BYY8MiFe}{VALUE} morale for regular troops at start of battle.", 5, 20f, 0, 65535, 65535);
			this._enemyOfTheWood.Initialize("{=Tf7zOvfL}Enemy of the Wood", NavalSkills.Mariner, NavalPerks.GetTierCost(4), this._navalFightingTraining, "{=McqgoySh}{VALUE} morale to enemy for each ship destroyed in battle.", 4, -10f, 0, "{=6YsSNwTW}{VALUE}% fire damage dealt by your ship and crew to enemy sails.", 13, 0.25f, 1, 65535, 0);
			this._navalFightingTraining.Initialize("{=cvOhFtKn}Naval Fighting Training", NavalSkills.Mariner, NavalPerks.GetTierCost(4), this._enemyOfTheWood, "{=pRTSU12h}{VALUE}% to xp gained by party companions after each naval battle.", 5, 0.1f, 1, "{=F8cJJlZn}{VALUE}% Increase to militia veterancy in coastal settlements.", 3, 0.1f, 1, 65535, 65535);
			this._terrorOfTheSeas.Initialize("{=nUUAag3J}Terror of the Seas", NavalSkills.Mariner, NavalPerks.GetTierCost(5), this._rallyingCry, "{=VAFEpyau}{VALUE}% to morale loss suffered by enemy ships in battle.", 5, 0.2f, 1, "{=hMFAmWkE}{VALUE}% melee damage taken by crew while on enemy ships.", 13, -0.1f, 1, 65535, 0);
			this._rallyingCry.Initialize("{=5S1QiUvh}Rallying Cry", NavalSkills.Mariner, NavalPerks.GetTierCost(5), this._terrorOfTheSeas, "{=GTY1d7RX}{VALUE}% morale boost for crew while on own ship.", 13, 0.2f, 1, "{=GX5M0gbo}{VALUE}% melee damage taken by crew while on own ships.", 13, -0.1f, 1, 0, 0);
			this._shatteringBlow.Initialize("{=mbaYZ0QB}Shattering Blow", NavalSkills.Mariner, NavalPerks.GetTierCost(6), this._shatteringVolley, "{=MUsv10MO}{VALUE}% armor penetration for melee weapons.", 12, 0.5f, 1, "{=vmBVfzVL}{VALUE}% armor penetration for melee weapons wielded by crew.", 13, 0.5f, 1, 65535, 4);
			this._shatteringVolley.Initialize("{=InUgc3PT}Shattering Volley", NavalSkills.Mariner, NavalPerks.GetTierCost(6), this._shatteringBlow, "{=pKk0fKba}{VALUE}% armor penetration for ranged weapons.", 12, 0.5f, 1, "{=MzQBOs13}{VALUE}% armor penetration for ranged weapons wielded by crew.", 13, 0.5f, 1, 65535, 8);
			this._arr.Initialize("{=OlvwVG3b}Arr!", NavalSkills.Mariner, NavalPerks.GetTierCost(7), this._pirateHunter, "{=Sa7FPVnT}Surrendering pirate parties can be recruited.", 12, 0f, 0, "{=eHg3h3j7}{VALUE}% xp gain after each battle for mariner troops under character's command.", 13, 0.15f, 1, 65535, 0);
			this._pirateHunter.Initialize("{=qlMgDT7y}Pirate Hunter", NavalSkills.Mariner, NavalPerks.GetTierCost(7), this._arr, "{=HnyLGFbu}{VALUE}% bonus when crew is sent to confront pirates.", 5, 0.2f, 1, "{=sIOdlPOA}{VALUE}% xp gain after each battle for regular troops under character's command.", 13, 0.1f, 1, 65535, 0);
			this._boardingMaster.Initialize("{=gkJ1fRSM}Boarding Master", NavalSkills.Mariner, NavalPerks.GetTierCost(8), this._homeTurfAdvantage, "{=HAbSFYFz}{VALUE}% melee damage dealt by character when fighting on other ships.", 12, 0.15f, 1, "{=pR8afW3c}{VALUE}% melee damage dealt by crew when fighting on other ships.", 13, 0.15f, 1, 65535, 4);
			this._homeTurfAdvantage.Initialize("{=n5g7EvDQ}Home Turf Advantage", NavalSkills.Mariner, NavalPerks.GetTierCost(8), this._boardingMaster, "{=RLrenzWj}{VALUE}% melee damage dealt by character when fighting on own ship.", 12, 0.2f, 1, "{=8Qp9IKuG}{VALUE}% melee damage dealt by crew when fighting on own ship.", 13, 0.2f, 1, 65535, 4);
			this._mightyBlows.Initialize("{=RSMwW4mr}Mighty Blows", NavalSkills.Mariner, NavalPerks.GetTierCost(9), this._crewOfSpears, "{=YbAddajR}Better cleave with two handed weapons swings. (Two handed weapons lose {VALUE}% less damage when they cut through the first opponent.)", 12, -0.5f, 1, "{=fjettvEU}{VALUE}% melee damage dealt by crew armed with two-handed weapons.", 13, 0.15f, 1, 65535, 64);
			this._crewOfSpears.Initialize("{=BDp8MzPJ}Crew of Spears", NavalSkills.Mariner, NavalPerks.GetTierCost(9), this._mightyBlows, "{=IQhRdMoc}Impale shields with thrown javelins, and throwing axes deals damage after if they break a shield.", 12, 0f, 0, "{=wMwRA172}{VALUE}% ranged damage dealt by crew armed with throwing weapons.", 13, 0.15f, 1, 65535, 512);
			this._theSkysFury.Initialize("{=fS6ZrhCH}The Sky's Fury", NavalSkills.Mariner, NavalPerks.GetTierCost(10), this._warriorsMight, "{=aP1gxbRF}{VALUE}% ranged damage dealt by character.", 12, 0.15f, 1, "{=MHC4pkJE}{VALUE}% to bow and crossbow damage dealt by crew.", 13, 0.15f, 1, 65535, 1280);
			this._warriorsMight.Initialize("{=CuNzwLc3}Warrior's Might", NavalSkills.Mariner, NavalPerks.GetTierCost(10), this._theSkysFury, "{=H7Hs2E3D}{VALUE}% melee damage dealt by character.", 12, 0.2f, 1, "{=KvGLih9i}{VALUE}% to throwing damage dealt by crew.", 13, 0.2f, 1, 65535, 512);
			this._merchantPrince.Initialize("{=P79raYEW}Merchant Prince", NavalSkills.Boatswain, NavalPerks.GetTierCost(1), this._masterShipwright, "{=UL4LyWhF}{VALUE}% to ship repair cost", 5, -0.3f, 1, "{=bQ5iyRiM}{VALUE} denars for each ship bought or sold in governed settlement.", 3, 500f, 0, 65535, 65535);
			this._masterShipwright.Initialize("{=DQ7KWQJq}Master Shipwright", NavalSkills.Boatswain, NavalPerks.GetTierCost(1), this._merchantPrince, "{=R0akt6jI}{VALUE}% to cost of ship upgrades", 5, -0.3f, 1, "{=WvBaUVAr}{VALUE} denars from each ship repaired at governed settlement", 3, 30f, 0, 65535, 65535);
			this._streamlinedOperations.Initialize("{=oUtZ27Id}Streamlined Operations", NavalSkills.Boatswain, NavalPerks.GetTierCost(2), this._wellStocked, "{=Trsw67ag}{VALUE}% ballista reload time.", 13, 0.1f, 1, "{=ZWOY78k2}{VALUE}% to shipyard production rate in governed settlement.", 3, 0.2f, 1, 0, 65535);
			this._wellStocked.Initialize("{=ReTUWtie}Well Stocked", NavalSkills.Boatswain, NavalPerks.GetTierCost(2), this._streamlinedOperations, "{=Myea2YPh}{VALUE}% ammunition per stack for crew under command.", 13, 0.3f, 1, "{=4XCAUAee}{VALUE} extra ammunition per stack for thrown weapons of the crew.", 13, 2f, 0, 0, 512);
			this._navalHorde.Initialize("{=1uWha4cw}Naval Horde", NavalSkills.Boatswain, NavalPerks.GetTierCost(3), this._optimization, "{=1aCQf9Xf}{VALUE}% to wages for cavalry troops while at sea.", 5, -0.3f, 1, "{=9Hsd1fuX}{VALUE}% to weight of mounts when in ship's cargo.", 5, -0.3f, 1, 65535, 65535);
			this._optimization.Initialize("{=ON5j1Gwp}Optimization", NavalSkills.Boatswain, NavalPerks.GetTierCost(3), this._navalHorde, "{=KVrphJkB}{VALUE}% to wages of non-mariner troops while at sea.", 5, -0.1f, 1, "{=wdnSjdLE}{VALUE}% to weight of pack animals and livestock when in ship's cargo", 5, -0.3f, 1, 65535, 65535);
			this._gildedPurse.Initialize("{=tXOmhbFz}Gilded Purse", NavalSkills.Boatswain, NavalPerks.GetTierCost(4), this._veteransWisdom, "{=xI8UK8Wp}{VALUE}% to chance of capturing ships after battle.", 5, 0.25f, 1, "{=bUXtraYH}{VALUE}% to weight of trade goods in ship's cargo.", 5, -0.15f, 1, 65535, 65535);
			this._veteransWisdom.Initialize("{=Nlz7g0GX}Veteran's Wisdom", NavalSkills.Boatswain, NavalPerks.GetTierCost(4), this._gildedPurse, "{=ziKgHMqy}Daily bonus of {VALUE}x character level xp to companions.", 5, 10f, 0, "{=jzwCbxni}{VALUE}% overburden penalty for ships with too much cargo.", 5, -0.2f, 1, 65535, 65535);
			this._shipwrightsInsight.Initialize("{=6gQTNK1Q}Shipwright's Insight", NavalSkills.Boatswain, NavalPerks.GetTierCost(5), this._specialArrows, "{=fEiCOPxK}{VALUE}% damage to hulls of enemy ships dealt by ballista.", 13, 0.3f, 1, "{=9WinSM8I}{VALUE}% extra ammo for crew.", 13, 0.25f, 1, 0, 0);
			this._specialArrows.Initialize("{=sSwzYLVp}Special Arrows", NavalSkills.Boatswain, NavalPerks.GetTierCost(5), this._shipwrightsInsight, "{=KqEZ5bht}{VALUE} armor for low-tier troops.", 13, 5f, 0, "{=8kHlbgJZ}{VALUE}% damage dealt by crew to enemy sails.", 13, 0.4f, 1, 0, 0);
			this._smoothOperator.Initialize("{=k5xfZsXE}Smooth Operator", NavalSkills.Boatswain, NavalPerks.GetTierCost(6), this._accuracyTraining, "{=elLNH0Ys}{VALUE} ammo for ballista.", 13, 5f, 0, "{=JLP7pNIv}{VALUE}% food consumption at sea.", 5, -0.3f, 1, 0, 65535);
			this._accuracyTraining.Initialize("{=09T5s6fh}Accuracy Training", NavalSkills.Boatswain, NavalPerks.GetTierCost(6), this._smoothOperator, "{=TAcbw7Ac}{VALUE}% damage dealt to shields with ranged weapons wielded by crew.", 13, 0.3f, 1, "{=MDDAbNbX}{VALUE} militia in coastal towns and villages.", 3, 2f, 0, 8, 65535);
			this._efficientCaptain.Initialize("{=bb4nRJwq}Efficient Captain", NavalSkills.Boatswain, NavalPerks.GetTierCost(7), this._popularCaptain, "{=OFa86K25}{VALUE}% upgrade cost for mariner troops.", 5, -0.3f, 1, "{=VbWCb1JQ}{VALUE} morale for the party while waiting in a port.", 5, 5f, 0, 65535, 65535);
			this._popularCaptain.Initialize("{=di0OsDy8}Popular Captain", NavalSkills.Boatswain, NavalPerks.GetTierCost(7), this._efficientCaptain, "{=V4ornHeA}{VALUE}% recruitment cost for mariner troops.", 5, -0.3f, 1, "{=oIWHDTkm}{VALUE}% combat deck size for the ship under the character's command.", 13, 0.1f, 1, 65535, 0);
			this._portAuthority.Initialize("{=MATYHBox}Port Authority", NavalSkills.Boatswain, NavalPerks.GetTierCost(8), this._blessingsOfTheSea, "{=2mzGeKT1}{VALUE} ship to command limit.", 5, 1f, 0, "{=dW9eIKTx}{VALUE}% to production of walrus ivory and whale oil at villages of the governed settlement.", 3, 0.15f, 1, 65535, 65535);
			this._blessingsOfTheSea.Initialize("{=eeY1vDcp}Blessings Of The Sea", NavalSkills.Boatswain, NavalPerks.GetTierCost(8), this._portAuthority, "{=2mzGeKT1}{VALUE} ship to command limit.", 5, 1f, 0, "{=astRi69P}{VALUE}% to production of fish at villages governed of the governed settlement.", 3, 0.25f, 1, 65535, 65535);
			this._shipwrightsHand.Initialize("{=2DY8xbnU}Shipwright's Hand", NavalSkills.Boatswain, NavalPerks.GetTierCost(9), this._salvage, "{=MsFlwAwg}Discarded ships repair party ships.", 5, 0f, 0, "{=XSAXjPX3}{VALUE} recruit to garrison for each merchant convoy entering port.", 3, 1f, 0, 65535, 65535);
			this._salvage.Initialize("{=LkaTaAyq}Salvage", NavalSkills.Boatswain, NavalPerks.GetTierCost(9), this._shipwrightsHand, "{=0zuAboaA}Discarded ships provide influence.", 5, 0f, 0, "{=L7uvT9VN}{VALUE} denars gained for each merchant convoy entering port", 3, 40f, 0, 65535, 65535);
			this._merchantFleet.Initialize("{=0xz4b4wl}Merchant Fleet", NavalSkills.Boatswain, NavalPerks.GetTierCost(10), this._resilience, "{=Iu7QpMVa}{VALUE} to command limit of ships in battle.", 5, 1f, 0, "{=JfZESBwx}{VALUE} influence gained for each ship built in the governed settlement.", 3, 5f, 0, 65535, 65535);
			this._resilience.Initialize("{=9mNUfKMo}Resilience", NavalSkills.Boatswain, NavalPerks.GetTierCost(10), this._merchantFleet, "{=qVyf6an2}{VALUE}% of the health points lost in a battle are recovered after a victory.", 12, 0.3f, 1, "{=KkCqaWLc}{VALUE}% to troops' healing rate while at sea.", 5, 0.3f, 1, 65535, 65535);
			this._navalBombardment.Initialize("{=21meODRf}Naval Bombardment", NavalSkills.Boatswain, NavalPerks.GetTierCost(11), null, "{=61FfgHSc}Shipboard ballistas fire during sieges", 5, 0f, 0, "", 0, 0f, -1, 65535, 65535);
			this._masterAngler.Initialize("{=DWBiOEdQ}Master Angler", NavalSkills.Shipmaster, NavalPerks.GetTierCost(1), this._oldSaltsTouch, "{=DrNqwl3D}{VALUE}% chance per hour of campaign time to catch fish while sailing on campaign map.", 5, 0.25f, 1, "{=CHCbc79h}{VALUE}% to catch brought in by fishing boats from settlements.", 3, 0.15f, 1, 65535, 65535);
			this._oldSaltsTouch.Initialize("{=vcyysBJb}Old Salt's Touch", NavalSkills.Shipmaster, NavalPerks.GetTierCost(1), this._masterAngler, "{=l6P2ivTu}{VALUE}% to travel speed at sea.", 5, 0.02f, 1, "{=1UIq6BRz}{VALUE}% to swimming endurance of crew", 13, 0.3f, 1, 65535, 0);
			this._ghostShip.Initialize("{=Sya9pgBv}Ghost Ship", NavalSkills.Shipmaster, NavalPerks.GetTierCost(2), this._windRider, "{=nTPPc5CT}{VALUE}% fewer troops lost when running a blockade and {VALUE}% chance to avoid leaving ships behind when escaping engagements.", 5, 0.2f, 1, "{=B9AfUcsl}{VALUE}% to campaign map speed of town's fishing boats.", 3, 0.2f, 1, 65535, 65535);
			this._windRider.Initialize("{=bIFiogWa}Wind Rider", NavalSkills.Shipmaster, NavalPerks.GetTierCost(2), this._ghostShip, "{=kIb7qvy8}{VALUE}% to deck movement penalty.", 12, -0.5f, 1, "{=m2ZMZ27i}{VALUE}% to deck movement penalty for crew.", 13, -0.5f, 1, 65535, 0);
			this._riverRaider.Initialize("{=46X8OsCn}River Raider", NavalSkills.Shipmaster, NavalPerks.GetTierCost(3), this._nightRaider, "{=fMe3Yas2}{VALUE}% to coastal movement speed penalty.", 5, -0.03f, 1, "{=XbbSGawE}{VALUE}% to chance of capturing enemy troops as prisoners.", 5, 0.1f, 1, 65535, 0);
			this._nightRaider.Initialize("{=MQlcI2bf}Night Raider", NavalSkills.Shipmaster, NavalPerks.GetTierCost(3), this._riverRaider, "{=CRSaWc9S}{VALUE}% to night spotting range penalty on campaign map.", 5, -0.5f, 1, "{=tYqawD5G}{VALUE} fish per day produced by coastal villages.", 3, 5f, 0, 65535, 65535);
			this._windborne.Initialize("{=49NFcwEM}Windborne", NavalSkills.Shipmaster, NavalPerks.GetTierCost(4), this._shockAndAwe, "{=6JZ8ZAqD}{VALUE}% to sail forces in missions.", 13, 0.2f, 1, "{=dnCVmLuI}{VALUE}% to duration of disorganized state while at sea.", 5, -0.5f, 1, 0, 65535);
			this._shockAndAwe.Initialize("{=M1RMMBzF}Shock and Awe", NavalSkills.Shipmaster, NavalPerks.GetTierCost(4), this._windborne, "{=nxYOlJuf}{VALUE}% morale boost when ship rams enemy ship.", 13, 0.3f, 1, "{=YEpGBEOb}{VALUE}% to speed on campaign map when against the wind.", 5, 0.1f, 1, 0, 65535);
			this._theHelmsmansShield.Initialize("{=nO4nrVeF}The Helmsman's Shield", NavalSkills.Shipmaster, NavalPerks.GetTierCost(5), this._ravenEye, "{=IEQgidZB}{VALUE}% to ranged damage suffered by character while steering the ship.", 12, -0.5f, 1, "{=ZV0bkXpX}{VALUE} prosperity for each fishing boat returning to port.", 3, 1f, 0, 65535, 65535);
			this._ravenEye.Initialize("{=NMgbVLbx}Raven Eye", NavalSkills.Shipmaster, NavalPerks.GetTierCost(5), this._theHelmsmansShield, "{=zEJLYSYa}{VALUE}% to spotting range on campaign map.", 5, 0.2f, 1, "{=5bFACRPa}{VALUE} loyalty for each fishing boat returning to port.", 3, 1f, 0, 65535, 65535);
			this._crowdOnTheSail.Initialize("{=ERXsv9oW}Crowd on the Sail", NavalSkills.Shipmaster, NavalPerks.GetTierCost(6), this._nimbleSurge, "{=qC0VbVsB}{VALUE}% to campaign map travel speed when running before the wind.", 5, 0.1f, 1, "{=alTcdq2M}{VALUE}% to hearth growth rate in coastal villages", 3, 0.1f, 1, 65535, 65535);
			this._nimbleSurge.Initialize("{=pbUiTokr}Nimble Surge", NavalSkills.Shipmaster, NavalPerks.GetTierCost(6), this._crowdOnTheSail, "{=MgNvqdV5}{VALUE}% to campaign map travel speed ", 5, 0.05f, 1, "{=5fwthk1U}{VALUE} building material in settlement for each merchant convoy visiting port", 3, 1f, 0, 65535, 65535);
			this._unflinching.Initialize("{=WdFTSzc1}Unflinching", NavalSkills.Shipmaster, NavalPerks.GetTierCost(7), this._shoreMaster, "{=K7hL8TgJ}{VALUE}% to disembarkation speed.", 5, 1f, 1, "", 0, 0f, -1, 65535, 65535);
			this._shoreMaster.Initialize("{=YluQBFDG}Shore Master", NavalSkills.Shipmaster, NavalPerks.GetTierCost(7), this._unflinching, "{=qhsfjbv6}{VALUE}% to ship recall time.", 5, -0.5f, 1, "{=mbT5BIx3}{VALUE}% to fleet size penalty for campaign map movement", 5, -0.3f, 1, 65535, 65535);
			this._fleetCommander.Initialize("{=ZJyEHWfa}Fleet Commander", NavalSkills.Shipmaster, NavalPerks.GetTierCost(8), this._chainToOars, "{=mbT5BIx3}{VALUE}% to fleet size penalty for campaign map movement", 5, -0.3f, 1, "{=F4zoUlg1}{VALUE}% to skeleton crew requirement for any ship in party", 5, -0.2f, 1, 65535, 65535);
			this._chainToOars.Initialize("{=R1izgjgK}Chain to Oars", NavalSkills.Shipmaster, NavalPerks.GetTierCost(8), this._fleetCommander, "{=vSJEt7l8}{VALUE}% to oar force in mission", 13, 0.2f, 1, "{=vRjKbjOa}Prisoners help meet skeleton crew requirement", 5, 0f, 0, 0, 65535);
			this._stormrider.Initialize("{=uLPXg0qS}Stormrider", NavalSkills.Shipmaster, NavalPerks.GetTierCost(9), this._masterAndCommander, "{=EAlm5gSh}{VALUE} xp gained by each troop once per day when entering storms", 5, 30f, 0, "{=2mzGeKT1}{VALUE} ship to command limit.", 5, 1f, 0, 65535, 65535);
			this._masterAndCommander.Initialize("{=tivTy0RA}Master and commander", NavalSkills.Shipmaster, NavalPerks.GetTierCost(9), this._stormrider, "{=dGZAPFdQ}{VALUE} xp gained by each troop per hour at sea", 5, 1f, 0, "{=2mzGeKT1}{VALUE} ship to command limit.", 5, 1f, 0, 65535, 65535);
			this._theCorsairsEdge.Initialize("{=JvwosrT8}The Corsair's Edge", NavalSkills.Shipmaster, NavalPerks.GetTierCost(10), this._seaborneFortress, "{=QUI46tx7}{VALUE}% damage when wielding one-handed weapons at sea", 12, 0.1f, 1, "{=DRb8Us5b}{VALUE} fishing boat produced by each coastal settlement.", 3, 1f, 0, 65535, 65535);
			this._seaborneFortress.Initialize("{=Dyy3HcUI}Seaborne Fortress", NavalSkills.Shipmaster, NavalPerks.GetTierCost(10), this._theCorsairsEdge, "{=kAajH6yd}{VALUE}% to damage sustained by ships when crew is sent to confront the enemies.", 5, -0.1f, 1, "{=OszgWi0t}{VALUE}% to ranged damage taken by crew if not boarded.", 13, -0.2f, 1, 65535, 0);
			this._commodore.Initialize("{=NbZeB1RT}Commodore", NavalSkills.Shipmaster, NavalPerks.GetTierCost(11), null, "{=1g9TufnU}Flagship figurehead provides bonus to all allied ships.", 4, 0f, 0, "", 0, 0f, -1, 65535, 65535);
		}

		// Token: 0x06001486 RID: 5254 RVA: 0x0008C833 File Offset: 0x0008AA33
		private PerkObject Create(string stringId)
		{
			return Game.Current.ObjectManager.RegisterPresumedObject<PerkObject>(new PerkObject(stringId));
		}

		// Token: 0x06001487 RID: 5255 RVA: 0x0008C84A File Offset: 0x0008AA4A
		private static int GetTierCost(int tierIndex)
		{
			return NavalPerks.TierSkillRequirements[tierIndex - 1];
		}

		// Token: 0x04000A89 RID: 2697
		private static readonly int[] TierSkillRequirements = new int[]
		{
			25,
			50,
			75,
			100,
			125,
			150,
			175,
			200,
			225,
			250,
			275,
			300
		};

		// Token: 0x04000A8A RID: 2698
		private PerkObject _rollingThunder;

		// Token: 0x04000A8B RID: 2699
		private PerkObject _piratesProwess;

		// Token: 0x04000A8C RID: 2700
		private PerkObject _forceful;

		// Token: 0x04000A8D RID: 2701
		private PerkObject _bruteForce;

		// Token: 0x04000A8E RID: 2702
		private PerkObject _axeOfTheNorthwind;

		// Token: 0x04000A8F RID: 2703
		private PerkObject _sunnyDisposition;

		// Token: 0x04000A90 RID: 2704
		private PerkObject _enemyOfTheWood;

		// Token: 0x04000A91 RID: 2705
		private PerkObject _navalFightingTraining;

		// Token: 0x04000A92 RID: 2706
		private PerkObject _terrorOfTheSeas;

		// Token: 0x04000A93 RID: 2707
		private PerkObject _rallyingCry;

		// Token: 0x04000A94 RID: 2708
		private PerkObject _shatteringBlow;

		// Token: 0x04000A95 RID: 2709
		private PerkObject _shatteringVolley;

		// Token: 0x04000A96 RID: 2710
		private PerkObject _arr;

		// Token: 0x04000A97 RID: 2711
		private PerkObject _pirateHunter;

		// Token: 0x04000A98 RID: 2712
		private PerkObject _boardingMaster;

		// Token: 0x04000A99 RID: 2713
		private PerkObject _homeTurfAdvantage;

		// Token: 0x04000A9A RID: 2714
		private PerkObject _mightyBlows;

		// Token: 0x04000A9B RID: 2715
		private PerkObject _crewOfSpears;

		// Token: 0x04000A9C RID: 2716
		private PerkObject _theSkysFury;

		// Token: 0x04000A9D RID: 2717
		private PerkObject _warriorsMight;

		// Token: 0x04000A9E RID: 2718
		private PerkObject _merchantPrince;

		// Token: 0x04000A9F RID: 2719
		private PerkObject _masterShipwright;

		// Token: 0x04000AA0 RID: 2720
		private PerkObject _streamlinedOperations;

		// Token: 0x04000AA1 RID: 2721
		private PerkObject _wellStocked;

		// Token: 0x04000AA2 RID: 2722
		private PerkObject _navalHorde;

		// Token: 0x04000AA3 RID: 2723
		private PerkObject _optimization;

		// Token: 0x04000AA4 RID: 2724
		private PerkObject _gildedPurse;

		// Token: 0x04000AA5 RID: 2725
		private PerkObject _veteransWisdom;

		// Token: 0x04000AA6 RID: 2726
		private PerkObject _shipwrightsInsight;

		// Token: 0x04000AA7 RID: 2727
		private PerkObject _specialArrows;

		// Token: 0x04000AA8 RID: 2728
		private PerkObject _smoothOperator;

		// Token: 0x04000AA9 RID: 2729
		private PerkObject _accuracyTraining;

		// Token: 0x04000AAA RID: 2730
		private PerkObject _efficientCaptain;

		// Token: 0x04000AAB RID: 2731
		private PerkObject _popularCaptain;

		// Token: 0x04000AAC RID: 2732
		private PerkObject _portAuthority;

		// Token: 0x04000AAD RID: 2733
		private PerkObject _blessingsOfTheSea;

		// Token: 0x04000AAE RID: 2734
		private PerkObject _shipwrightsHand;

		// Token: 0x04000AAF RID: 2735
		private PerkObject _salvage;

		// Token: 0x04000AB0 RID: 2736
		private PerkObject _merchantFleet;

		// Token: 0x04000AB1 RID: 2737
		private PerkObject _resilience;

		// Token: 0x04000AB2 RID: 2738
		private PerkObject _navalBombardment;

		// Token: 0x04000AB3 RID: 2739
		private PerkObject _masterAngler;

		// Token: 0x04000AB4 RID: 2740
		private PerkObject _oldSaltsTouch;

		// Token: 0x04000AB5 RID: 2741
		private PerkObject _ghostShip;

		// Token: 0x04000AB6 RID: 2742
		private PerkObject _windRider;

		// Token: 0x04000AB7 RID: 2743
		private PerkObject _riverRaider;

		// Token: 0x04000AB8 RID: 2744
		private PerkObject _nightRaider;

		// Token: 0x04000AB9 RID: 2745
		private PerkObject _windborne;

		// Token: 0x04000ABA RID: 2746
		private PerkObject _shockAndAwe;

		// Token: 0x04000ABB RID: 2747
		private PerkObject _theHelmsmansShield;

		// Token: 0x04000ABC RID: 2748
		private PerkObject _ravenEye;

		// Token: 0x04000ABD RID: 2749
		private PerkObject _crowdOnTheSail;

		// Token: 0x04000ABE RID: 2750
		private PerkObject _nimbleSurge;

		// Token: 0x04000ABF RID: 2751
		private PerkObject _unflinching;

		// Token: 0x04000AC0 RID: 2752
		private PerkObject _shoreMaster;

		// Token: 0x04000AC1 RID: 2753
		private PerkObject _fleetCommander;

		// Token: 0x04000AC2 RID: 2754
		private PerkObject _chainToOars;

		// Token: 0x04000AC3 RID: 2755
		private PerkObject _stormrider;

		// Token: 0x04000AC4 RID: 2756
		private PerkObject _masterAndCommander;

		// Token: 0x04000AC5 RID: 2757
		private PerkObject _theCorsairsEdge;

		// Token: 0x04000AC6 RID: 2758
		private PerkObject _seaborneFortress;

		// Token: 0x04000AC7 RID: 2759
		private PerkObject _commodore;

		// Token: 0x02000256 RID: 598
		public class Mariner
		{
			// Token: 0x170003D2 RID: 978
			// (get) Token: 0x060019EA RID: 6634 RVA: 0x000A8B3E File Offset: 0x000A6D3E
			public static PerkObject RollingThunder
			{
				get
				{
					return NavalPerks.Instance._rollingThunder;
				}
			}

			// Token: 0x170003D3 RID: 979
			// (get) Token: 0x060019EB RID: 6635 RVA: 0x000A8B4A File Offset: 0x000A6D4A
			public static PerkObject PiratesProwess
			{
				get
				{
					return NavalPerks.Instance._piratesProwess;
				}
			}

			// Token: 0x170003D4 RID: 980
			// (get) Token: 0x060019EC RID: 6636 RVA: 0x000A8B56 File Offset: 0x000A6D56
			public static PerkObject Forceful
			{
				get
				{
					return NavalPerks.Instance._forceful;
				}
			}

			// Token: 0x170003D5 RID: 981
			// (get) Token: 0x060019ED RID: 6637 RVA: 0x000A8B62 File Offset: 0x000A6D62
			public static PerkObject BruteForce
			{
				get
				{
					return NavalPerks.Instance._bruteForce;
				}
			}

			// Token: 0x170003D6 RID: 982
			// (get) Token: 0x060019EE RID: 6638 RVA: 0x000A8B6E File Offset: 0x000A6D6E
			public static PerkObject AxeOfTheNorthwind
			{
				get
				{
					return NavalPerks.Instance._axeOfTheNorthwind;
				}
			}

			// Token: 0x170003D7 RID: 983
			// (get) Token: 0x060019EF RID: 6639 RVA: 0x000A8B7A File Offset: 0x000A6D7A
			public static PerkObject SunnyDisposition
			{
				get
				{
					return NavalPerks.Instance._sunnyDisposition;
				}
			}

			// Token: 0x170003D8 RID: 984
			// (get) Token: 0x060019F0 RID: 6640 RVA: 0x000A8B86 File Offset: 0x000A6D86
			public static PerkObject EnemyOfTheWood
			{
				get
				{
					return NavalPerks.Instance._enemyOfTheWood;
				}
			}

			// Token: 0x170003D9 RID: 985
			// (get) Token: 0x060019F1 RID: 6641 RVA: 0x000A8B92 File Offset: 0x000A6D92
			public static PerkObject NavalFightingTraining
			{
				get
				{
					return NavalPerks.Instance._navalFightingTraining;
				}
			}

			// Token: 0x170003DA RID: 986
			// (get) Token: 0x060019F2 RID: 6642 RVA: 0x000A8B9E File Offset: 0x000A6D9E
			public static PerkObject TerrorOfTheSeas
			{
				get
				{
					return NavalPerks.Instance._terrorOfTheSeas;
				}
			}

			// Token: 0x170003DB RID: 987
			// (get) Token: 0x060019F3 RID: 6643 RVA: 0x000A8BAA File Offset: 0x000A6DAA
			public static PerkObject RallyingCry
			{
				get
				{
					return NavalPerks.Instance._rallyingCry;
				}
			}

			// Token: 0x170003DC RID: 988
			// (get) Token: 0x060019F4 RID: 6644 RVA: 0x000A8BB6 File Offset: 0x000A6DB6
			public static PerkObject ShatteringBlow
			{
				get
				{
					return NavalPerks.Instance._shatteringBlow;
				}
			}

			// Token: 0x170003DD RID: 989
			// (get) Token: 0x060019F5 RID: 6645 RVA: 0x000A8BC2 File Offset: 0x000A6DC2
			public static PerkObject ShatteringVolley
			{
				get
				{
					return NavalPerks.Instance._shatteringVolley;
				}
			}

			// Token: 0x170003DE RID: 990
			// (get) Token: 0x060019F6 RID: 6646 RVA: 0x000A8BCE File Offset: 0x000A6DCE
			public static PerkObject Arr
			{
				get
				{
					return NavalPerks.Instance._arr;
				}
			}

			// Token: 0x170003DF RID: 991
			// (get) Token: 0x060019F7 RID: 6647 RVA: 0x000A8BDA File Offset: 0x000A6DDA
			public static PerkObject PirateHunter
			{
				get
				{
					return NavalPerks.Instance._pirateHunter;
				}
			}

			// Token: 0x170003E0 RID: 992
			// (get) Token: 0x060019F8 RID: 6648 RVA: 0x000A8BE6 File Offset: 0x000A6DE6
			public static PerkObject BoardingMaster
			{
				get
				{
					return NavalPerks.Instance._boardingMaster;
				}
			}

			// Token: 0x170003E1 RID: 993
			// (get) Token: 0x060019F9 RID: 6649 RVA: 0x000A8BF2 File Offset: 0x000A6DF2
			public static PerkObject HomeTurfAdvantage
			{
				get
				{
					return NavalPerks.Instance._homeTurfAdvantage;
				}
			}

			// Token: 0x170003E2 RID: 994
			// (get) Token: 0x060019FA RID: 6650 RVA: 0x000A8BFE File Offset: 0x000A6DFE
			public static PerkObject MightyBlows
			{
				get
				{
					return NavalPerks.Instance._mightyBlows;
				}
			}

			// Token: 0x170003E3 RID: 995
			// (get) Token: 0x060019FB RID: 6651 RVA: 0x000A8C0A File Offset: 0x000A6E0A
			public static PerkObject CrewOfSpears
			{
				get
				{
					return NavalPerks.Instance._crewOfSpears;
				}
			}

			// Token: 0x170003E4 RID: 996
			// (get) Token: 0x060019FC RID: 6652 RVA: 0x000A8C16 File Offset: 0x000A6E16
			public static PerkObject TheSkysFury
			{
				get
				{
					return NavalPerks.Instance._theSkysFury;
				}
			}

			// Token: 0x170003E5 RID: 997
			// (get) Token: 0x060019FD RID: 6653 RVA: 0x000A8C22 File Offset: 0x000A6E22
			public static PerkObject WarriorsMight
			{
				get
				{
					return NavalPerks.Instance._warriorsMight;
				}
			}
		}

		// Token: 0x02000257 RID: 599
		public class Boatswain
		{
			// Token: 0x170003E6 RID: 998
			// (get) Token: 0x060019FF RID: 6655 RVA: 0x000A8C36 File Offset: 0x000A6E36
			public static PerkObject MerchantPrince
			{
				get
				{
					return NavalPerks.Instance._merchantPrince;
				}
			}

			// Token: 0x170003E7 RID: 999
			// (get) Token: 0x06001A00 RID: 6656 RVA: 0x000A8C42 File Offset: 0x000A6E42
			public static PerkObject MasterShipwright
			{
				get
				{
					return NavalPerks.Instance._masterShipwright;
				}
			}

			// Token: 0x170003E8 RID: 1000
			// (get) Token: 0x06001A01 RID: 6657 RVA: 0x000A8C4E File Offset: 0x000A6E4E
			public static PerkObject StreamlinedOperations
			{
				get
				{
					return NavalPerks.Instance._streamlinedOperations;
				}
			}

			// Token: 0x170003E9 RID: 1001
			// (get) Token: 0x06001A02 RID: 6658 RVA: 0x000A8C5A File Offset: 0x000A6E5A
			public static PerkObject WellStocked
			{
				get
				{
					return NavalPerks.Instance._wellStocked;
				}
			}

			// Token: 0x170003EA RID: 1002
			// (get) Token: 0x06001A03 RID: 6659 RVA: 0x000A8C66 File Offset: 0x000A6E66
			public static PerkObject NavalHorde
			{
				get
				{
					return NavalPerks.Instance._navalHorde;
				}
			}

			// Token: 0x170003EB RID: 1003
			// (get) Token: 0x06001A04 RID: 6660 RVA: 0x000A8C72 File Offset: 0x000A6E72
			public static PerkObject Optimization
			{
				get
				{
					return NavalPerks.Instance._optimization;
				}
			}

			// Token: 0x170003EC RID: 1004
			// (get) Token: 0x06001A05 RID: 6661 RVA: 0x000A8C7E File Offset: 0x000A6E7E
			public static PerkObject GildedPurse
			{
				get
				{
					return NavalPerks.Instance._gildedPurse;
				}
			}

			// Token: 0x170003ED RID: 1005
			// (get) Token: 0x06001A06 RID: 6662 RVA: 0x000A8C8A File Offset: 0x000A6E8A
			public static PerkObject VeteransWisdom
			{
				get
				{
					return NavalPerks.Instance._veteransWisdom;
				}
			}

			// Token: 0x170003EE RID: 1006
			// (get) Token: 0x06001A07 RID: 6663 RVA: 0x000A8C96 File Offset: 0x000A6E96
			public static PerkObject ShipwrightsInsight
			{
				get
				{
					return NavalPerks.Instance._shipwrightsInsight;
				}
			}

			// Token: 0x170003EF RID: 1007
			// (get) Token: 0x06001A08 RID: 6664 RVA: 0x000A8CA2 File Offset: 0x000A6EA2
			public static PerkObject SpecialArrows
			{
				get
				{
					return NavalPerks.Instance._specialArrows;
				}
			}

			// Token: 0x170003F0 RID: 1008
			// (get) Token: 0x06001A09 RID: 6665 RVA: 0x000A8CAE File Offset: 0x000A6EAE
			public static PerkObject SmoothOperator
			{
				get
				{
					return NavalPerks.Instance._smoothOperator;
				}
			}

			// Token: 0x170003F1 RID: 1009
			// (get) Token: 0x06001A0A RID: 6666 RVA: 0x000A8CBA File Offset: 0x000A6EBA
			public static PerkObject AccuracyTraining
			{
				get
				{
					return NavalPerks.Instance._accuracyTraining;
				}
			}

			// Token: 0x170003F2 RID: 1010
			// (get) Token: 0x06001A0B RID: 6667 RVA: 0x000A8CC6 File Offset: 0x000A6EC6
			public static PerkObject EfficientCaptain
			{
				get
				{
					return NavalPerks.Instance._efficientCaptain;
				}
			}

			// Token: 0x170003F3 RID: 1011
			// (get) Token: 0x06001A0C RID: 6668 RVA: 0x000A8CD2 File Offset: 0x000A6ED2
			public static PerkObject PopularCaptain
			{
				get
				{
					return NavalPerks.Instance._popularCaptain;
				}
			}

			// Token: 0x170003F4 RID: 1012
			// (get) Token: 0x06001A0D RID: 6669 RVA: 0x000A8CDE File Offset: 0x000A6EDE
			public static PerkObject PortAuthority
			{
				get
				{
					return NavalPerks.Instance._portAuthority;
				}
			}

			// Token: 0x170003F5 RID: 1013
			// (get) Token: 0x06001A0E RID: 6670 RVA: 0x000A8CEA File Offset: 0x000A6EEA
			public static PerkObject BlessingsOfTheSea
			{
				get
				{
					return NavalPerks.Instance._blessingsOfTheSea;
				}
			}

			// Token: 0x170003F6 RID: 1014
			// (get) Token: 0x06001A0F RID: 6671 RVA: 0x000A8CF6 File Offset: 0x000A6EF6
			public static PerkObject ShipwrightsHand
			{
				get
				{
					return NavalPerks.Instance._shipwrightsHand;
				}
			}

			// Token: 0x170003F7 RID: 1015
			// (get) Token: 0x06001A10 RID: 6672 RVA: 0x000A8D02 File Offset: 0x000A6F02
			public static PerkObject Salvage
			{
				get
				{
					return NavalPerks.Instance._salvage;
				}
			}

			// Token: 0x170003F8 RID: 1016
			// (get) Token: 0x06001A11 RID: 6673 RVA: 0x000A8D0E File Offset: 0x000A6F0E
			public static PerkObject MerchantFleet
			{
				get
				{
					return NavalPerks.Instance._merchantFleet;
				}
			}

			// Token: 0x170003F9 RID: 1017
			// (get) Token: 0x06001A12 RID: 6674 RVA: 0x000A8D1A File Offset: 0x000A6F1A
			public static PerkObject Resilience
			{
				get
				{
					return NavalPerks.Instance._resilience;
				}
			}

			// Token: 0x170003FA RID: 1018
			// (get) Token: 0x06001A13 RID: 6675 RVA: 0x000A8D26 File Offset: 0x000A6F26
			public static PerkObject NavalBombardment
			{
				get
				{
					return NavalPerks.Instance._navalBombardment;
				}
			}
		}

		// Token: 0x02000258 RID: 600
		public class Shipmaster
		{
			// Token: 0x170003FB RID: 1019
			// (get) Token: 0x06001A15 RID: 6677 RVA: 0x000A8D3A File Offset: 0x000A6F3A
			public static PerkObject MasterAngler
			{
				get
				{
					return NavalPerks.Instance._masterAngler;
				}
			}

			// Token: 0x170003FC RID: 1020
			// (get) Token: 0x06001A16 RID: 6678 RVA: 0x000A8D46 File Offset: 0x000A6F46
			public static PerkObject OldSaltsTouch
			{
				get
				{
					return NavalPerks.Instance._oldSaltsTouch;
				}
			}

			// Token: 0x170003FD RID: 1021
			// (get) Token: 0x06001A17 RID: 6679 RVA: 0x000A8D52 File Offset: 0x000A6F52
			public static PerkObject GhostShip
			{
				get
				{
					return NavalPerks.Instance._ghostShip;
				}
			}

			// Token: 0x170003FE RID: 1022
			// (get) Token: 0x06001A18 RID: 6680 RVA: 0x000A8D5E File Offset: 0x000A6F5E
			public static PerkObject WindRider
			{
				get
				{
					return NavalPerks.Instance._windRider;
				}
			}

			// Token: 0x170003FF RID: 1023
			// (get) Token: 0x06001A19 RID: 6681 RVA: 0x000A8D6A File Offset: 0x000A6F6A
			public static PerkObject RiverRaider
			{
				get
				{
					return NavalPerks.Instance._riverRaider;
				}
			}

			// Token: 0x17000400 RID: 1024
			// (get) Token: 0x06001A1A RID: 6682 RVA: 0x000A8D76 File Offset: 0x000A6F76
			public static PerkObject NightRaider
			{
				get
				{
					return NavalPerks.Instance._nightRaider;
				}
			}

			// Token: 0x17000401 RID: 1025
			// (get) Token: 0x06001A1B RID: 6683 RVA: 0x000A8D82 File Offset: 0x000A6F82
			public static PerkObject Windborne
			{
				get
				{
					return NavalPerks.Instance._windborne;
				}
			}

			// Token: 0x17000402 RID: 1026
			// (get) Token: 0x06001A1C RID: 6684 RVA: 0x000A8D8E File Offset: 0x000A6F8E
			public static PerkObject ShockAndAwe
			{
				get
				{
					return NavalPerks.Instance._shockAndAwe;
				}
			}

			// Token: 0x17000403 RID: 1027
			// (get) Token: 0x06001A1D RID: 6685 RVA: 0x000A8D9A File Offset: 0x000A6F9A
			public static PerkObject TheHelmsmansShield
			{
				get
				{
					return NavalPerks.Instance._theHelmsmansShield;
				}
			}

			// Token: 0x17000404 RID: 1028
			// (get) Token: 0x06001A1E RID: 6686 RVA: 0x000A8DA6 File Offset: 0x000A6FA6
			public static PerkObject RavenEye
			{
				get
				{
					return NavalPerks.Instance._ravenEye;
				}
			}

			// Token: 0x17000405 RID: 1029
			// (get) Token: 0x06001A1F RID: 6687 RVA: 0x000A8DB2 File Offset: 0x000A6FB2
			public static PerkObject CrowdOnTheSail
			{
				get
				{
					return NavalPerks.Instance._crowdOnTheSail;
				}
			}

			// Token: 0x17000406 RID: 1030
			// (get) Token: 0x06001A20 RID: 6688 RVA: 0x000A8DBE File Offset: 0x000A6FBE
			public static PerkObject NimbleSurge
			{
				get
				{
					return NavalPerks.Instance._nimbleSurge;
				}
			}

			// Token: 0x17000407 RID: 1031
			// (get) Token: 0x06001A21 RID: 6689 RVA: 0x000A8DCA File Offset: 0x000A6FCA
			public static PerkObject Unflinching
			{
				get
				{
					return NavalPerks.Instance._unflinching;
				}
			}

			// Token: 0x17000408 RID: 1032
			// (get) Token: 0x06001A22 RID: 6690 RVA: 0x000A8DD6 File Offset: 0x000A6FD6
			public static PerkObject ShoreMaster
			{
				get
				{
					return NavalPerks.Instance._shoreMaster;
				}
			}

			// Token: 0x17000409 RID: 1033
			// (get) Token: 0x06001A23 RID: 6691 RVA: 0x000A8DE2 File Offset: 0x000A6FE2
			public static PerkObject FleetCommander
			{
				get
				{
					return NavalPerks.Instance._fleetCommander;
				}
			}

			// Token: 0x1700040A RID: 1034
			// (get) Token: 0x06001A24 RID: 6692 RVA: 0x000A8DEE File Offset: 0x000A6FEE
			public static PerkObject ChainToOars
			{
				get
				{
					return NavalPerks.Instance._chainToOars;
				}
			}

			// Token: 0x1700040B RID: 1035
			// (get) Token: 0x06001A25 RID: 6693 RVA: 0x000A8DFA File Offset: 0x000A6FFA
			public static PerkObject Stormrider
			{
				get
				{
					return NavalPerks.Instance._stormrider;
				}
			}

			// Token: 0x1700040C RID: 1036
			// (get) Token: 0x06001A26 RID: 6694 RVA: 0x000A8E06 File Offset: 0x000A7006
			public static PerkObject MasterAndCommander
			{
				get
				{
					return NavalPerks.Instance._masterAndCommander;
				}
			}

			// Token: 0x1700040D RID: 1037
			// (get) Token: 0x06001A27 RID: 6695 RVA: 0x000A8E12 File Offset: 0x000A7012
			public static PerkObject TheCorsairsEdge
			{
				get
				{
					return NavalPerks.Instance._theCorsairsEdge;
				}
			}

			// Token: 0x1700040E RID: 1038
			// (get) Token: 0x06001A28 RID: 6696 RVA: 0x000A8E1E File Offset: 0x000A701E
			public static PerkObject SeaborneFortress
			{
				get
				{
					return NavalPerks.Instance._seaborneFortress;
				}
			}

			// Token: 0x1700040F RID: 1039
			// (get) Token: 0x06001A29 RID: 6697 RVA: 0x000A8E2A File Offset: 0x000A702A
			public static PerkObject Commodore
			{
				get
				{
					return NavalPerks.Instance._commodore;
				}
			}
		}
	}
}
