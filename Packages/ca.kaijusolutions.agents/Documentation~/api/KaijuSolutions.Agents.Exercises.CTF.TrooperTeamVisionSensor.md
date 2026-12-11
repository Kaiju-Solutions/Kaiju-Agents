<a id="KaijuSolutions_Agents_Exercises_CTF_TrooperTeamVisionSensor"></a>

# Class TrooperTeamVisionSensor

Sensor to get all friendly [Trooper](KaijuSolutions.Agents.Exercises.CTF.Trooper.md "Trooper")s.

##### Inheritance

System.Object

[TrooperVisionSensor](KaijuSolutions.Agents.Exercises.CTF.TrooperVisionSensor.md "TrooperVisionSensor")

TrooperTeamVisionSensor

##### Inherited Members

[TrooperVisionSensor.Attached](KaijuSolutions.Agents.Exercises.CTF.TrooperVisionSensor.md#KaijuSolutions_Agents_Exercises_CTF_TrooperVisionSensor_Attached "TrooperVisionSensor.Attached")

###### **Namespace**: [KaijuSolutions.Agents.Exercises.CTF](KaijuSolutions.Agents.Exercises.CTF.md "KaijuSolutions.Agents.Exercises.CTF")

<a id="KaijuSolutions_Agents_Exercises_CTF_TrooperTeamVisionSensor_syntax"></a>

##### Syntax

```csharp
public class TrooperTeamVisionSensor : TrooperVisionSensor
```

<a id="methods"></a>

### Methods

<a id="KaijuSolutions_Agents_Exercises_CTF_TrooperTeamVisionSensor_DefaultObservables_"></a>

<a id="KaijuSolutions_Agents_Exercises_CTF_TrooperTeamVisionSensor_DefaultObservables"></a>

#### DefaultObservables()

If there are no explicitly defined observable objects, define how to query for default observables.

##### Declaration

```csharp
protected override IEnumerable<Trooper> DefaultObservables()
```

##### Returns

| Type | Description |
| --- | --- |
| System.Collections.Generic.IEnumerable&lt;[Trooper](KaijuSolutions.Agents.Exercises.CTF.Trooper.md "Trooper")&gt; | All active [Trooper](KaijuSolutions.Agents.Exercises.CTF.Trooper.md "Trooper")s on the same team. |

##### Overrides

[TrooperVisionSensor.DefaultObservables()](KaijuSolutions.Agents.Exercises.CTF.TrooperVisionSensor.md#KaijuSolutions_Agents_Exercises_CTF_TrooperVisionSensor_DefaultObservables "TrooperVisionSensor.DefaultObservables();")