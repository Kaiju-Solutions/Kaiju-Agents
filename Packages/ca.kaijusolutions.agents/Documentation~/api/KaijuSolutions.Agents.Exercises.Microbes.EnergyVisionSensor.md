<a id="KaijuSolutions_Agents_Exercises_Microbes_EnergyVisionSensor"></a>

# Class EnergyVisionSensor

Sensor to detect [EnergyPickup](KaijuSolutions.Agents.Exercises.Microbes.EnergyPickup.md "EnergyPickup")s

##### Inheritance

System.Object

EnergyVisionSensor

###### **Namespace**: [KaijuSolutions.Agents.Exercises.Microbes](KaijuSolutions.Agents.Exercises.Microbes.md "KaijuSolutions.Agents.Exercises.Microbes")

<a id="KaijuSolutions_Agents_Exercises_Microbes_EnergyVisionSensor_syntax"></a>

##### Syntax

```csharp
public class EnergyVisionSensor : KaijuVisionSensor<EnergyPickup>
```

<a id="methods"></a>

### Methods

<a id="KaijuSolutions_Agents_Exercises_Microbes_EnergyVisionSensor_DefaultObservables_"></a>

<a id="KaijuSolutions_Agents_Exercises_Microbes_EnergyVisionSensor_DefaultObservables"></a>

#### DefaultObservables()

If there are no explicitly defined observable objects, define how to query for default observables.

##### Declaration

```csharp
protected override IEnumerable<EnergyPickup> DefaultObservables()
```

##### Returns

| Type | Description |
| --- | --- |
| System.Collections.Generic.IEnumerable&lt;[EnergyPickup](KaijuSolutions.Agents.Exercises.Microbes.EnergyPickup.md "EnergyPickup")&gt; | All active [EnergyPickup](KaijuSolutions.Agents.Exercises.Microbes.EnergyPickup.md "EnergyPickup")s from [All](KaijuSolutions.Agents.Exercises.Microbes.EnergyPickup.md#KaijuSolutions_Agents_Exercises_Microbes_EnergyPickup_All "EnergyPickup.All"). |