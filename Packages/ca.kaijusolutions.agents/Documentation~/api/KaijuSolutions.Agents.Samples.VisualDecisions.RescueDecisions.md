<a id="KaijuSolutions_Agents_Samples_VisualDecisions_RescueDecisions"></a>

# Class RescueDecisions

Creates the rescue scene and supplies the graph with its pickup action and fallback policy.

##### Inheritance

System.Object

RescueDecisions

###### **Namespace**: [KaijuSolutions.Agents.Samples.VisualDecisions](KaijuSolutions.Agents.Samples.VisualDecisions.md "KaijuSolutions.Agents.Samples.VisualDecisions")

<a id="KaijuSolutions_Agents_Samples_VisualDecisions_RescueDecisions_syntax"></a>

##### Syntax

```csharp
public sealed class RescueDecisions : MonoBehaviour
```

<a id="methods"></a>

### Methods

<a id="KaijuSolutions_Agents_Samples_VisualDecisions_RescueDecisions_Register_"></a>

<a id="KaijuSolutions_Agents_Samples_VisualDecisions_RescueDecisions_Register_GraphServices_"></a>

#### Register(GraphServices)

Register the pickup action and, when ML-Agents is absent, a scripted approach.

##### Declaration

```csharp
public void Register(GraphServices services)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| GraphServices | services |  |