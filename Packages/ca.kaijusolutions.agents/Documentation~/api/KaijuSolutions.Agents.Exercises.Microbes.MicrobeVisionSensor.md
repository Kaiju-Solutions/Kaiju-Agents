<a id="KaijuSolutions_Agents_Exercises_Microbes_MicrobeVisionSensor"></a>

# Class MicrobeVisionSensor

Sensor to detect [Microbe](KaijuSolutions.Agents.Exercises.Microbes.Microbe.md "Microbe")s

##### Inheritance

System.Object

MicrobeVisionSensor

###### **Namespace**: [KaijuSolutions.Agents.Exercises.Microbes](KaijuSolutions.Agents.Exercises.Microbes.md "KaijuSolutions.Agents.Exercises.Microbes")

<a id="KaijuSolutions_Agents_Exercises_Microbes_MicrobeVisionSensor_syntax"></a>

##### Syntax

```csharp
public class MicrobeVisionSensor : KaijuVisionSensor<Microbe>
```

<a id="methods"></a>

### Methods

<a id="KaijuSolutions_Agents_Exercises_Microbes_MicrobeVisionSensor_DefaultObservables_"></a>

<a id="KaijuSolutions_Agents_Exercises_Microbes_MicrobeVisionSensor_DefaultObservables"></a>

#### DefaultObservables()

If there are no explicitly defined observable objects, define how to query for default observables.

##### Declaration

```csharp
protected override IEnumerable<Microbe> DefaultObservables()
```

##### Returns

| Type | Description |
| --- | --- |
| System.Collections.Generic.IEnumerable&lt;[Microbe](KaijuSolutions.Agents.Exercises.Microbes.Microbe.md "Microbe")&gt; | All active [Microbe](KaijuSolutions.Agents.Exercises.Microbes.Microbe.md "Microbe")s from [All](KaijuSolutions.Agents.Exercises.Microbes.Microbe.md#KaijuSolutions_Agents_Exercises_Microbes_Microbe_All "Microbe.All"). |