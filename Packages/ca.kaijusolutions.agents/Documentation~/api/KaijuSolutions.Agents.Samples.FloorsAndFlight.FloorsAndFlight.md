<a id="KaijuSolutions_Agents_Samples_FloorsAndFlight_FloorsAndFlight"></a>

# Class FloorsAndFlight

Builds a linked two-floor patrol or a flying drone patrol from the scene settings.

##### Inheritance

System.Object

FloorsAndFlight

###### **Namespace**: [KaijuSolutions.Agents.Samples.FloorsAndFlight](KaijuSolutions.Agents.Samples.FloorsAndFlight.md "KaijuSolutions.Agents.Samples.FloorsAndFlight")

<a id="KaijuSolutions_Agents_Samples_FloorsAndFlight_FloorsAndFlight_syntax"></a>

##### Syntax

```csharp
public sealed class FloorsAndFlight : MonoBehaviour
```

<a id="fields"></a>

### Fields

<a id="KaijuSolutions_Agents_Samples_FloorsAndFlight_FloorsAndFlight_drone"></a>

#### drone

Use free flight when enabled and linked floor navigation otherwise.

##### Declaration

```csharp
public bool drone
```

##### Field Value

| Type | Description |
| --- | --- |
| System.Boolean |  |

<a id="KaijuSolutions_Agents_Samples_FloorsAndFlight_FloorsAndFlight_waypoints"></a>

#### waypoints

World-space destinations visited in order, repeating after the last point.

##### Declaration

```csharp
public Vector3[] waypoints
```

##### Field Value

| Type | Description |
| --- | --- |
| Vector3[] |  |