<a id="KaijuSolutions_Agents_Exercises_CTF"></a>

# Namespace KaijuSolutions.Agents.Exercises.CTF

An exercise featuring two teams of troopers with blasters competing in a game of capture the flag.

<a id="classes"></a>

### Classes

#### [AmmoPickup](KaijuSolutions.Agents.Exercises.CTF.AmmoPickup.md "AmmoPickup")

[Pickup](KaijuSolutions.Agents.Exercises.CTF.Pickup.md "Pickup") to restore ammo.

#### [AmmoVisionSensor](KaijuSolutions.Agents.Exercises.CTF.AmmoVisionSensor.md "AmmoVisionSensor")

Sensor for [AmmoPickup](KaijuSolutions.Agents.Exercises.CTF.AmmoPickup.md "AmmoPickup")s.

#### [BlasterActuator](KaijuSolutions.Agents.Exercises.CTF.BlasterActuator.md "BlasterActuator")

The blaster for use by [Trooper](KaijuSolutions.Agents.Exercises.CTF.Trooper.md "Trooper")s.

#### [CaptureTheFlagManager](KaijuSolutions.Agents.Exercises.CTF.CaptureTheFlagManager.md "CaptureTheFlagManager")

Manager for [Trooper](KaijuSolutions.Agents.Exercises.CTF.Trooper.md "Trooper")s to play capture the flag.

#### [Flag](KaijuSolutions.Agents.Exercises.CTF.Flag.md "Flag")

The flags themselves for [Trooper](KaijuSolutions.Agents.Exercises.CTF.Trooper.md "Trooper")s to try and capture.

#### [FlagVisionSensor](KaijuSolutions.Agents.Exercises.CTF.FlagVisionSensor.md "FlagVisionSensor")

Sensor for [Flag](KaijuSolutions.Agents.Exercises.CTF.Flag.md "Flag")s.

#### [HealthPickup](KaijuSolutions.Agents.Exercises.CTF.HealthPickup.md "HealthPickup")

[Pickup](KaijuSolutions.Agents.Exercises.CTF.Pickup.md "Pickup") to restore [Health](KaijuSolutions.Agents.Exercises.CTF.Trooper.md#KaijuSolutions_Agents_Exercises_CTF_Trooper_Health "Trooper.Health").

#### [HealthVisionSensor](KaijuSolutions.Agents.Exercises.CTF.HealthVisionSensor.md "HealthVisionSensor")

Sensor for [HealthPickup](KaijuSolutions.Agents.Exercises.CTF.HealthPickup.md "HealthPickup")s.

#### [NumberPickup](KaijuSolutions.Agents.Exercises.CTF.NumberPickup.md "NumberPickup")

[Pickup](KaijuSolutions.Agents.Exercises.CTF.Pickup.md "Pickup") class which will restore some numeric value before going on cooldown.

#### [Pickup](KaijuSolutions.Agents.Exercises.CTF.Pickup.md "Pickup")

Base pickup class for [Trooper](KaijuSolutions.Agents.Exercises.CTF.Trooper.md "Trooper")s to pickup.

#### [SpawnPoint](KaijuSolutions.Agents.Exercises.CTF.SpawnPoint.md "SpawnPoint")

Points which [Trooper](KaijuSolutions.Agents.Exercises.CTF.Trooper.md "Trooper")s can spawn at.

#### [Trooper](KaijuSolutions.Agents.Exercises.CTF.Trooper.md "Trooper")

Troopers who aim to capture the enemy flag and defend their own. They have a [Health](KaijuSolutions.Agents.Exercises.CTF.Trooper.md#KaijuSolutions_Agents_Exercises_CTF_Trooper_Health "Trooper.Health") value and have a blaster to battle the other team with. Walking into either the flag, a [HealthPickup](KaijuSolutions.Agents.Exercises.CTF.HealthPickup.md "HealthPickup") or an [AmmoPickup](KaijuSolutions.Agents.Exercises.CTF.AmmoPickup.md "AmmoPickup") will automatically interact with them.

#### [TrooperController](KaijuSolutions.Agents.Exercises.CTF.TrooperController.md "TrooperController")

Basic controller for you to get started with.

#### [TrooperEnemyVisionSensor](KaijuSolutions.Agents.Exercises.CTF.TrooperEnemyVisionSensor.md "TrooperEnemyVisionSensor")

Sensor to get all enemy [Trooper](KaijuSolutions.Agents.Exercises.CTF.Trooper.md "Trooper")s.

#### [TrooperGraphServices](KaijuSolutions.Agents.Exercises.CTF.TrooperGraphServices.md "TrooperGraphServices")

#### [TrooperTeamVisionSensor](KaijuSolutions.Agents.Exercises.CTF.TrooperTeamVisionSensor.md "TrooperTeamVisionSensor")

Sensor to get all friendly [Trooper](KaijuSolutions.Agents.Exercises.CTF.Trooper.md "Trooper")s.

#### [TrooperVisionSensor](KaijuSolutions.Agents.Exercises.CTF.TrooperVisionSensor.md "TrooperVisionSensor")

Sensor to get all [Trooper](KaijuSolutions.Agents.Exercises.CTF.Trooper.md "Trooper")s.

<a id="delegates"></a>

### Delegates

#### [AmmoAction](KaijuSolutions.Agents.Exercises.CTF.AmmoAction.md "AmmoAction")

An action for a [AmmoPickup](KaijuSolutions.Agents.Exercises.CTF.AmmoPickup.md "AmmoPickup")s.

#### [FlagAction](KaijuSolutions.Agents.Exercises.CTF.FlagAction.md "FlagAction")

An action for a [Flag](KaijuSolutions.Agents.Exercises.CTF.Flag.md "Flag")s.

#### [HealthAction](KaijuSolutions.Agents.Exercises.CTF.HealthAction.md "HealthAction")

An action for a [HealthPickup](KaijuSolutions.Agents.Exercises.CTF.HealthPickup.md "HealthPickup")s.

#### [MultiTrooperAction](KaijuSolutions.Agents.Exercises.CTF.MultiTrooperAction.md "MultiTrooperAction")

An action for two [Trooper](KaijuSolutions.Agents.Exercises.CTF.Trooper.md "Trooper")s.

#### [TrooperAction](KaijuSolutions.Agents.Exercises.CTF.TrooperAction.md "TrooperAction")

An action for a [Trooper](KaijuSolutions.Agents.Exercises.CTF.Trooper.md "Trooper").

#### [TrooperAmmoAction](KaijuSolutions.Agents.Exercises.CTF.TrooperAmmoAction.md "TrooperAmmoAction")

An action for a [Trooper](KaijuSolutions.Agents.Exercises.CTF.Trooper.md "Trooper") and a [AmmoPickup](KaijuSolutions.Agents.Exercises.CTF.AmmoPickup.md "AmmoPickup")s.

#### [TrooperFlagAction](KaijuSolutions.Agents.Exercises.CTF.TrooperFlagAction.md "TrooperFlagAction")

An action for a [Trooper](KaijuSolutions.Agents.Exercises.CTF.Trooper.md "Trooper") and a [Flag](KaijuSolutions.Agents.Exercises.CTF.Flag.md "Flag")s.

#### [TrooperHealthAction](KaijuSolutions.Agents.Exercises.CTF.TrooperHealthAction.md "TrooperHealthAction")

An action for a [Trooper](KaijuSolutions.Agents.Exercises.CTF.Trooper.md "Trooper") and a [HealthPickup](KaijuSolutions.Agents.Exercises.CTF.HealthPickup.md "HealthPickup")s.