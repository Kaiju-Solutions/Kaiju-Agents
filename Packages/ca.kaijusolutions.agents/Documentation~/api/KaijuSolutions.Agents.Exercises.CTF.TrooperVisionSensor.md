<a id="KaijuSolutions_Agents_Exercises_CTF_TrooperVisionSensor"></a>

# Class TrooperVisionSensor

Sensor to get all [Trooper](KaijuSolutions.Agents.Exercises.CTF.Trooper.md "Trooper")s.

##### Inheritance

System.Object

TrooperVisionSensor

[TrooperEnemyVisionSensor](KaijuSolutions.Agents.Exercises.CTF.TrooperEnemyVisionSensor.md "TrooperEnemyVisionSensor")

[TrooperTeamVisionSensor](KaijuSolutions.Agents.Exercises.CTF.TrooperTeamVisionSensor.md "TrooperTeamVisionSensor")

###### **Namespace**: [KaijuSolutions.Agents.Exercises.CTF](KaijuSolutions.Agents.Exercises.CTF.md "KaijuSolutions.Agents.Exercises.CTF")

<a id="KaijuSolutions_Agents_Exercises_CTF_TrooperVisionSensor_syntax"></a>

##### Syntax

```csharp
public class TrooperVisionSensor : KaijuVisionSensor<Trooper>
```

<a id="fields"></a>

### Fields

<a id="KaijuSolutions_Agents_Exercises_CTF_TrooperVisionSensor_Attached"></a>

#### Attached

The [Trooper](KaijuSolutions.Agents.Exercises.CTF.Trooper.md "Trooper") this is attached to.

##### Declaration

```csharp
protected Trooper Attached
```

##### Field Value

| Type | Description |
| --- | --- |
| [Trooper](KaijuSolutions.Agents.Exercises.CTF.Trooper.md "Trooper") |  |

<a id="methods"></a>

### Methods

<a id="KaijuSolutions_Agents_Exercises_CTF_TrooperVisionSensor_DefaultObservables_"></a>

<a id="KaijuSolutions_Agents_Exercises_CTF_TrooperVisionSensor_DefaultObservables"></a>

#### DefaultObservables()

If there are no explicitly defined observable objects, define how to query for default observables.

##### Declaration

```csharp
protected override IEnumerable<Trooper> DefaultObservables()
```

##### Returns

| Type | Description |
| --- | --- |
| System.Collections.Generic.IEnumerable&lt;[Trooper](KaijuSolutions.Agents.Exercises.CTF.Trooper.md "Trooper")&gt; | All active [Trooper](KaijuSolutions.Agents.Exercises.CTF.Trooper.md "Trooper")s. |