<a id="KaijuSolutions_Agents_Samples_VisualDecisions_RescueInferenceAgent"></a>

# Class RescueInferenceAgent

Steers the rescue drone using the bundled identity policy.

##### Inheritance

System.Object

RescueInferenceAgent

###### **Namespace**: [KaijuSolutions.Agents.Samples.VisualDecisions](KaijuSolutions.Agents.Samples.VisualDecisions.md "KaijuSolutions.Agents.Samples.VisualDecisions")

<a id="KaijuSolutions_Agents_Samples_VisualDecisions_RescueInferenceAgent_syntax"></a>

##### Syntax

```csharp
public sealed class RescueInferenceAgent : Agent
```

<a id="methods"></a>

### Methods

<a id="KaijuSolutions_Agents_Samples_VisualDecisions_RescueInferenceAgent_CollectObservations_"></a>

<a id="KaijuSolutions_Agents_Samples_VisualDecisions_RescueInferenceAgent_CollectObservations_VectorSensor_"></a>

#### CollectObservations(VectorSensor)

Report the remaining horizontal distance to the survivor, clamped to the unit interval.

##### Declaration

```csharp
public override void CollectObservations(VectorSensor sensor)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| VectorSensor | sensor |  |

<a id="KaijuSolutions_Agents_Samples_VisualDecisions_RescueInferenceAgent_OnActionReceived_"></a>

<a id="KaijuSolutions_Agents_Samples_VisualDecisions_RescueInferenceAgent_OnActionReceived_ActionBuffers_"></a>

#### OnActionReceived(ActionBuffers)

Advance the drone while the graph owns the policy.

##### Declaration

```csharp
public override void OnActionReceived(ActionBuffers actions)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| ActionBuffers | actions |  |