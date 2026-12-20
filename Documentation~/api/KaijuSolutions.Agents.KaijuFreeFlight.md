<a id="KaijuSolutions_Agents_KaijuFreeFlight"></a>

# Class KaijuFreeFlight

Enables XYZ steering on a Transform or Rigidbody agent.

##### Inheritance

System.Object

KaijuFreeFlight

###### **Namespace**: [KaijuSolutions.Agents](KaijuSolutions.Agents.md "KaijuSolutions.Agents")

<a id="KaijuSolutions_Agents_KaijuFreeFlight_syntax"></a>

##### Syntax

```csharp
public sealed class KaijuFreeFlight : MonoBehaviour
```

<a id="fields"></a>

### Fields

<a id="KaijuSolutions_Agents_KaijuFreeFlight_pitchToVelocity"></a>

#### pitchToVelocity

##### Declaration

```csharp
public bool pitchToVelocity
```

##### Field Value

| Type | Description |
| --- | --- |
| System.Boolean |  |

<a id="methods"></a>

### Methods

<a id="KaijuSolutions_Agents_KaijuFreeFlight_HasClearance_"></a>

<a id="KaijuSolutions_Agents_KaijuFreeFlight_HasClearance_Vector3_System_Single_LayerMask_"></a>

#### HasClearance(Vector3, Single, LayerMask)

Check a straight flight segment for solid colliders in the supplied obstacle layers.

##### Declaration

```csharp
public bool HasClearance(Vector3 destination, float radius, LayerMask obstacles)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector3 | destination |  |
| System.Single | radius |  |
| LayerMask | obstacles |  |

##### Returns

| Type | Description |
| --- | --- |
| System.Boolean |  |