<a id="KaijuSolutions_Agents_Exercises_CTF_AmmoVisionSensor"></a>

# Class AmmoVisionSensor

Sensor for [AmmoPickup](KaijuSolutions.Agents.Exercises.CTF.AmmoPickup.md "AmmoPickup")s.

##### Inheritance

System.Object

AmmoVisionSensor

###### **Namespace**: [KaijuSolutions.Agents.Exercises.CTF](KaijuSolutions.Agents.Exercises.CTF.md "KaijuSolutions.Agents.Exercises.CTF")

<a id="KaijuSolutions_Agents_Exercises_CTF_AmmoVisionSensor_syntax"></a>

##### Syntax

```csharp
public class AmmoVisionSensor : KaijuVisionSensor<AmmoPickup>
```

<a id="methods"></a>

### Methods

<a id="KaijuSolutions_Agents_Exercises_CTF_AmmoVisionSensor_DefaultObservables_"></a>

<a id="KaijuSolutions_Agents_Exercises_CTF_AmmoVisionSensor_DefaultObservables"></a>

#### DefaultObservables()

If there are no explicitly defined observable objects, define how to query for default observables.

##### Declaration

```csharp
protected override IEnumerable<AmmoPickup> DefaultObservables()
```

##### Returns

| Type | Description |
| --- | --- |
| System.Collections.Generic.IEnumerable&lt;[AmmoPickup](KaijuSolutions.Agents.Exercises.CTF.AmmoPickup.md "AmmoPickup")&gt; | All active [AmmoPickup](KaijuSolutions.Agents.Exercises.CTF.AmmoPickup.md "AmmoPickup")s. |