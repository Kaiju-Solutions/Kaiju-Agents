<a id="KaijuSolutions_Agents_Learning_KaijuLearningAgentSensor"></a>

# Class KaijuLearningAgentSensor

Sensor for getting information from an [KaijuAgent](KaijuSolutions.Agents.KaijuAgent.md "KaijuAgent") for [ML-Agents](https://docs.unity3d.com/Packages/com.unity.ml-agents@latest "ML-Agents").

##### Inheritance

System.Object

[KaijuLearningSensor](KaijuSolutions.Agents.Learning.KaijuLearningSensor.md "KaijuLearningSensor")

KaijuLearningAgentSensor

[KaijuLearningRotationSensor](KaijuSolutions.Agents.Learning.KaijuLearningRotationSensor.md "KaijuLearningRotationSensor")

[KaijuLearningVelocitySensor](KaijuSolutions.Agents.Learning.KaijuLearningVelocitySensor.md "KaijuLearningVelocitySensor")

##### Inherited Members

[KaijuLearningSensor.CreateSensors()](KaijuSolutions.Agents.Learning.KaijuLearningSensor.md#KaijuSolutions_Agents_Learning_KaijuLearningSensor_CreateSensors "KaijuLearningSensor.CreateSensors();")

[KaijuLearningSensor.GetObservationSpec()](KaijuSolutions.Agents.Learning.KaijuLearningSensor.md#KaijuSolutions_Agents_Learning_KaijuLearningSensor_GetObservationSpec "KaijuLearningSensor.GetObservationSpec();")

[KaijuLearningSensor.Write(ObservationWriter)](KaijuSolutions.Agents.Learning.KaijuLearningSensor.md#KaijuSolutions_Agents_Learning_KaijuLearningSensor_Write_ObservationWriter_ "KaijuLearningSensor.Write(ObservationWriter);")

[KaijuLearningSensor.GetCompressedObservation()](KaijuSolutions.Agents.Learning.KaijuLearningSensor.md#KaijuSolutions_Agents_Learning_KaijuLearningSensor_GetCompressedObservation "KaijuLearningSensor.GetCompressedObservation();")

[KaijuLearningSensor.GetCompressionSpec()](KaijuSolutions.Agents.Learning.KaijuLearningSensor.md#KaijuSolutions_Agents_Learning_KaijuLearningSensor_GetCompressionSpec "KaijuLearningSensor.GetCompressionSpec();")

[KaijuLearningSensor.GetName()](KaijuSolutions.Agents.Learning.KaijuLearningSensor.md#KaijuSolutions_Agents_Learning_KaijuLearningSensor_GetName "KaijuLearningSensor.GetName();")

[KaijuLearningSensor.Reset()](KaijuSolutions.Agents.Learning.KaijuLearningSensor.md#KaijuSolutions_Agents_Learning_KaijuLearningSensor_Reset "KaijuLearningSensor.Reset();")

###### **Namespace**: [KaijuSolutions.Agents.Learning](KaijuSolutions.Agents.Learning.md "KaijuSolutions.Agents.Learning")

<a id="KaijuSolutions_Agents_Learning_KaijuLearningAgentSensor_syntax"></a>

##### Syntax

```csharp
public abstract class KaijuLearningAgentSensor : KaijuLearningSensor
```

<a id="properties"></a>

### Properties

<a id="KaijuSolutions_Agents_Learning_KaijuLearningAgentSensor_Agent_"></a>

<a id="KaijuSolutions_Agents_Learning_KaijuLearningAgentSensor_Agent"></a>

#### Agent

The [KaijuAgent](KaijuSolutions.Agents.KaijuAgent.md "KaijuAgent").

##### Declaration

```csharp
protected KaijuAgent Agent { get; }
```

##### Property Value

| Type | Description |
| --- | --- |
| [KaijuAgent](KaijuSolutions.Agents.KaijuAgent.md "KaijuAgent") |  |