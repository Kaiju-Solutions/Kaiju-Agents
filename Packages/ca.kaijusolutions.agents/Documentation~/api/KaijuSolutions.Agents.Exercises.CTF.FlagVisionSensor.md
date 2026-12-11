<a id="KaijuSolutions_Agents_Exercises_CTF_FlagVisionSensor"></a>

# Class FlagVisionSensor

Sensor for [Flag](KaijuSolutions.Agents.Exercises.CTF.Flag.md "Flag")s.

##### Inheritance

System.Object

FlagVisionSensor

###### **Namespace**: [KaijuSolutions.Agents.Exercises.CTF](KaijuSolutions.Agents.Exercises.CTF.md "KaijuSolutions.Agents.Exercises.CTF")

<a id="KaijuSolutions_Agents_Exercises_CTF_FlagVisionSensor_syntax"></a>

##### Syntax

```csharp
public class FlagVisionSensor : KaijuVisionSensor<Flag>
```

<a id="methods"></a>

### Methods

<a id="KaijuSolutions_Agents_Exercises_CTF_FlagVisionSensor_DefaultObservables_"></a>

<a id="KaijuSolutions_Agents_Exercises_CTF_FlagVisionSensor_DefaultObservables"></a>

#### DefaultObservables()

If there are no explicitly defined observable objects, define how to query for default observables.

##### Declaration

```csharp
protected override IEnumerable<Flag> DefaultObservables()
```

##### Returns

| Type | Description |
| --- | --- |
| System.Collections.Generic.IEnumerable&lt;[Flag](KaijuSolutions.Agents.Exercises.CTF.Flag.md "Flag")&gt; | Both [Flag](KaijuSolutions.Agents.Exercises.CTF.Flag.md "Flag")s. |