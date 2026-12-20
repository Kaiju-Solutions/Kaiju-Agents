<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsExpand"></a>

# Class KaijuAgentsExpand

Extension method to expand a 2D vector across the X and Z axes to all three axes, setting the Y axis to zero.

##### Inheritance

System.Object

KaijuAgentsExpand

###### **Namespace**: [KaijuSolutions.Agents.Extensions](KaijuSolutions.Agents.Extensions.md "KaijuSolutions.Agents.Extensions")

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsExpand_syntax"></a>

##### Syntax

```csharp
public static class KaijuAgentsExpand
```

<a id="methods"></a>

### Methods

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsExpand_Expand_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsExpand_Expand_Vector2_"></a>

#### Expand(Vector2)

Expand an XZ vector to all three axes.

##### Declaration

```csharp
public static Vector3 Expand(this Vector2 vector)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector2 | vector | The vector to expand. |

##### Returns

| Type | Description |
| --- | --- |
| Vector3 | The XZ vector expanded to all three axes. |