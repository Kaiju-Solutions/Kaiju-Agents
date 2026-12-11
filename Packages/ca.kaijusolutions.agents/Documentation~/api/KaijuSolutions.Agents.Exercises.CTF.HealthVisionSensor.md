<a id="KaijuSolutions_Agents_Exercises_CTF_HealthVisionSensor"></a>

# Class HealthVisionSensor

Sensor for [HealthPickup](KaijuSolutions.Agents.Exercises.CTF.HealthPickup.md "HealthPickup")s.

##### Inheritance

System.Object

HealthVisionSensor

###### **Namespace**: [KaijuSolutions.Agents.Exercises.CTF](KaijuSolutions.Agents.Exercises.CTF.md "KaijuSolutions.Agents.Exercises.CTF")

<a id="KaijuSolutions_Agents_Exercises_CTF_HealthVisionSensor_syntax"></a>

##### Syntax

```csharp
public class HealthVisionSensor : KaijuVisionSensor<HealthPickup>
```

<a id="methods"></a>

### Methods

<a id="KaijuSolutions_Agents_Exercises_CTF_HealthVisionSensor_DefaultObservables_"></a>

<a id="KaijuSolutions_Agents_Exercises_CTF_HealthVisionSensor_DefaultObservables"></a>

#### DefaultObservables()

If there are no explicitly defined observable objects, define how to query for default observables.

##### Declaration

```csharp
protected override IEnumerable<HealthPickup> DefaultObservables()
```

##### Returns

| Type | Description |
| --- | --- |
| System.Collections.Generic.IEnumerable&lt;[HealthPickup](KaijuSolutions.Agents.Exercises.CTF.HealthPickup.md "HealthPickup")&gt; | All active [HealthPickup](KaijuSolutions.Agents.Exercises.CTF.HealthPickup.md "HealthPickup")s. |