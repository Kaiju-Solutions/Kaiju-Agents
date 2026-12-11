<a id="KaijuSolutions_Agents_Exercises_CTF_BlasterActuator"></a>

# Class BlasterActuator

The blaster for use by [Trooper](KaijuSolutions.Agents.Exercises.CTF.Trooper.md "Trooper")s.

##### Inheritance

System.Object

BlasterActuator

###### **Namespace**: [KaijuSolutions.Agents.Exercises.CTF](KaijuSolutions.Agents.Exercises.CTF.md "KaijuSolutions.Agents.Exercises.CTF")

<a id="KaijuSolutions_Agents_Exercises_CTF_BlasterActuator_syntax"></a>

##### Syntax

```csharp
public class BlasterActuator : KaijuAttackActuator
```

<a id="properties"></a>

### Properties

<a id="KaijuSolutions_Agents_Exercises_CTF_BlasterActuator_Ammo_"></a>

<a id="KaijuSolutions_Agents_Exercises_CTF_BlasterActuator_Ammo"></a>

#### Ammo

The ammo for this blaster.

##### Declaration

```csharp
public int Ammo { get; set; }
```

##### Property Value

| Type | Description |
| --- | --- |
| System.Int32 |  |

<a id="methods"></a>

### Methods

<a id="KaijuSolutions_Agents_Exercises_CTF_BlasterActuator_HandleHit_"></a>

<a id="KaijuSolutions_Agents_Exercises_CTF_BlasterActuator_HandleHit_RaycastHit_Transform_"></a>

#### HandleHit(RaycastHit, Transform)

Handle the hit logic.

##### Declaration

```csharp
protected override bool HandleHit(RaycastHit hit, Transform t)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| RaycastHit | hit | The hit details. |
| Transform | t | The transform currently being checked. This may not be the same as the one in the hit parameter in the case of checking parents. |

##### Returns

| Type | Description |
| --- | --- |
| System.Boolean | If the attack was a success or not. |

<a id="KaijuSolutions_Agents_Exercises_CTF_BlasterActuator_PostActions_"></a>

<a id="KaijuSolutions_Agents_Exercises_CTF_BlasterActuator_PostActions_System_Boolean_"></a>

#### PostActions(Boolean)

Any final actions to perform after the actuator has performed.

##### Declaration

```csharp
protected override void PostActions(bool success)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| System.Boolean | success | If it succeeded or not. |

<a id="KaijuSolutions_Agents_Exercises_CTF_BlasterActuator_PreConditions_"></a>

<a id="KaijuSolutions_Agents_Exercises_CTF_BlasterActuator_PreConditions"></a>

#### PreConditions()

Any conditions which must be passed to begin running the actuator. This does not need to account for the [Charge](KaijuSolutions.Agents.Actuators.KaijuAttackActuator.md#KaijuSolutions_Agents_Actuators_KaijuAttackActuator_Charge "KaijuAttackActuator.Charge") or [Cooldown](KaijuSolutions.Agents.Actuators.KaijuAttackActuator.md#KaijuSolutions_Agents_Actuators_KaijuAttackActuator_Cooldown "KaijuAttackActuator.Cooldown").

##### Declaration

```csharp
protected override bool PreConditions()
```

##### Returns

| Type | Description |
| --- | --- |
| System.Boolean | If the conditions to run this were passed. |