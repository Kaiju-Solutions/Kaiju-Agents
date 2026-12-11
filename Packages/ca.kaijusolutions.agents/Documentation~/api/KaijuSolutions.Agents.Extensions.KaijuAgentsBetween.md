<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsBetween"></a>

# Class KaijuAgentsBetween

Extension methods to see if points are between two given distances of each other along the X and Z axes. These methods are inclusive of the distances to check. All three-dimensional vectors will be flattened via methods in [KaijuAgentsFlatten](KaijuSolutions.Agents.Extensions.KaijuAgentsFlatten.md "KaijuAgentsFlatten").

##### Inheritance

System.Object

KaijuAgentsBetween

###### **Namespace**: [KaijuSolutions.Agents.Extensions](KaijuSolutions.Agents.Extensions.md "KaijuSolutions.Agents.Extensions")

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsBetween_syntax"></a>

##### Syntax

```csharp
public static class KaijuAgentsBetween
```

<a id="methods"></a>

### Methods

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsBetween_Between_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsBetween_Between_Component_Component_System_Single_System_Single_"></a>

#### Between(Component, Component, Single, Single)

If this is between two distances to another position.

##### Declaration

```csharp
public static bool Between(this Component self, Component other, float minimum, float maximum)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Component | self | This position. |
| Component | other | The other position. |
| System.Single | minimum | The minimum distance. |
| System.Single | maximum | The maximum distance. |

##### Returns

| Type | Description |
| --- | --- |
| System.Boolean | If this is between two distances to another position. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsBetween_Between_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsBetween_Between_Component_GameObject_System_Single_System_Single_"></a>

#### Between(Component, GameObject, Single, Single)

If this is between two distances to another position.

##### Declaration

```csharp
public static bool Between(this Component self, GameObject other, float minimum, float maximum)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Component | self | This position. |
| GameObject | other | The other position. |
| System.Single | minimum | The minimum distance. |
| System.Single | maximum | The maximum distance. |

##### Returns

| Type | Description |
| --- | --- |
| System.Boolean | If this is between two distances to another position. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsBetween_Between_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsBetween_Between_Component_Transform_System_Single_System_Single_"></a>

#### Between(Component, Transform, Single, Single)

If this is between two distances to another position.

##### Declaration

```csharp
public static bool Between(this Component self, Transform other, float minimum, float maximum)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Component | self | This position. |
| Transform | other | The other position. |
| System.Single | minimum | The minimum distance. |
| System.Single | maximum | The maximum distance. |

##### Returns

| Type | Description |
| --- | --- |
| System.Boolean | If this is between two distances to another position. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsBetween_Between_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsBetween_Between_Component_Vector2_System_Single_System_Single_"></a>

#### Between(Component, Vector2, Single, Single)

If this is between two distances to another position.

##### Declaration

```csharp
public static bool Between(this Component self, Vector2 other, float minimum, float maximum)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Component | self | This position. |
| Vector2 | other | The other position. |
| System.Single | minimum | The minimum distance. |
| System.Single | maximum | The maximum distance. |

##### Returns

| Type | Description |
| --- | --- |
| System.Boolean | If this is between two distances to another position. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsBetween_Between_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsBetween_Between_Component_Vector3_System_Single_System_Single_"></a>

#### Between(Component, Vector3, Single, Single)

If this is between two distances to another position.

##### Declaration

```csharp
public static bool Between(this Component self, Vector3 other, float minimum, float maximum)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Component | self | This position. |
| Vector3 | other | The other position. |
| System.Single | minimum | The minimum distance. |
| System.Single | maximum | The maximum distance. |

##### Returns

| Type | Description |
| --- | --- |
| System.Boolean | If this is between two distances to another position. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsBetween_Between_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsBetween_Between_GameObject_Component_System_Single_System_Single_"></a>

#### Between(GameObject, Component, Single, Single)

If this is between two distances to another position.

##### Declaration

```csharp
public static bool Between(this GameObject self, Component other, float minimum, float maximum)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| GameObject | self | This position. |
| Component | other | The other position. |
| System.Single | minimum | The minimum distance. |
| System.Single | maximum | The maximum distance. |

##### Returns

| Type | Description |
| --- | --- |
| System.Boolean | If this is between two distances to another position. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsBetween_Between_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsBetween_Between_GameObject_GameObject_System_Single_System_Single_"></a>

#### Between(GameObject, GameObject, Single, Single)

If this is between two distances to another position.

##### Declaration

```csharp
public static bool Between(this GameObject self, GameObject other, float minimum, float maximum)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| GameObject | self | This position. |
| GameObject | other | The other position. |
| System.Single | minimum | The minimum distance. |
| System.Single | maximum | The maximum distance. |

##### Returns

| Type | Description |
| --- | --- |
| System.Boolean | If this is between two distances to another position. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsBetween_Between_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsBetween_Between_GameObject_Transform_System_Single_System_Single_"></a>

#### Between(GameObject, Transform, Single, Single)

If this is between two distances to another position.

##### Declaration

```csharp
public static bool Between(this GameObject self, Transform other, float minimum, float maximum)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| GameObject | self | This position. |
| Transform | other | The other position. |
| System.Single | minimum | The minimum distance. |
| System.Single | maximum | The maximum distance. |

##### Returns

| Type | Description |
| --- | --- |
| System.Boolean | If this is between two distances to another position. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsBetween_Between_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsBetween_Between_GameObject_Vector2_System_Single_System_Single_"></a>

#### Between(GameObject, Vector2, Single, Single)

If this is between two distances to another position.

##### Declaration

```csharp
public static bool Between(this GameObject self, Vector2 other, float minimum, float maximum)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| GameObject | self | This position. |
| Vector2 | other | The other position. |
| System.Single | minimum | The minimum distance. |
| System.Single | maximum | The maximum distance. |

##### Returns

| Type | Description |
| --- | --- |
| System.Boolean | If this is between two distances to another position. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsBetween_Between_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsBetween_Between_GameObject_Vector3_System_Single_System_Single_"></a>

#### Between(GameObject, Vector3, Single, Single)

If this is between two distances to another position.

##### Declaration

```csharp
public static bool Between(this GameObject self, Vector3 other, float minimum, float maximum)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| GameObject | self | This position. |
| Vector3 | other | The other position. |
| System.Single | minimum | The minimum distance. |
| System.Single | maximum | The maximum distance. |

##### Returns

| Type | Description |
| --- | --- |
| System.Boolean | If this is between two distances to another position. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsBetween_Between_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsBetween_Between_Transform_Component_System_Single_System_Single_"></a>

#### Between(Transform, Component, Single, Single)

If this is between two distances to another position.

##### Declaration

```csharp
public static bool Between(this Transform self, Component other, float minimum, float maximum)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Transform | self | This position. |
| Component | other | The other position. |
| System.Single | minimum | The minimum distance. |
| System.Single | maximum | The maximum distance. |

##### Returns

| Type | Description |
| --- | --- |
| System.Boolean | If this is between two distances to another position. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsBetween_Between_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsBetween_Between_Transform_GameObject_System_Single_System_Single_"></a>

#### Between(Transform, GameObject, Single, Single)

If this is between two distances to another position.

##### Declaration

```csharp
public static bool Between(this Transform self, GameObject other, float minimum, float maximum)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Transform | self | This position. |
| GameObject | other | The other position. |
| System.Single | minimum | The minimum distance. |
| System.Single | maximum | The maximum distance. |

##### Returns

| Type | Description |
| --- | --- |
| System.Boolean | If this is between two distances to another position. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsBetween_Between_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsBetween_Between_Transform_Transform_System_Single_System_Single_"></a>

#### Between(Transform, Transform, Single, Single)

If this is between two distances to another position.

##### Declaration

```csharp
public static bool Between(this Transform self, Transform other, float minimum, float maximum)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Transform | self | This position. |
| Transform | other | The other position. |
| System.Single | minimum | The minimum distance. |
| System.Single | maximum | The maximum distance. |

##### Returns

| Type | Description |
| --- | --- |
| System.Boolean | If this is between two distances to another position. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsBetween_Between_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsBetween_Between_Transform_Vector2_System_Single_System_Single_"></a>

#### Between(Transform, Vector2, Single, Single)

If this is between two distances to another position.

##### Declaration

```csharp
public static bool Between(this Transform self, Vector2 other, float minimum, float maximum)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Transform | self | This position. |
| Vector2 | other | The other position. |
| System.Single | minimum | The minimum distance. |
| System.Single | maximum | The maximum distance. |

##### Returns

| Type | Description |
| --- | --- |
| System.Boolean | If this is between two distances to another position. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsBetween_Between_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsBetween_Between_Transform_Vector3_System_Single_System_Single_"></a>

#### Between(Transform, Vector3, Single, Single)

If this is between two distances to another position.

##### Declaration

```csharp
public static bool Between(this Transform self, Vector3 other, float minimum, float maximum)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Transform | self | This position. |
| Vector3 | other | The other position. |
| System.Single | minimum | The minimum distance. |
| System.Single | maximum | The maximum distance. |

##### Returns

| Type | Description |
| --- | --- |
| System.Boolean | If this is between two distances to another position. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsBetween_Between_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsBetween_Between_Vector2_Component_System_Single_System_Single_"></a>

#### Between(Vector2, Component, Single, Single)

If this is between two distances to another position.

##### Declaration

```csharp
public static bool Between(this Vector2 self, Component other, float minimum, float maximum)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector2 | self | This position. |
| Component | other | The other position. |
| System.Single | minimum | The minimum distance. |
| System.Single | maximum | The maximum distance. |

##### Returns

| Type | Description |
| --- | --- |
| System.Boolean | If this is between two distances to another position. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsBetween_Between_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsBetween_Between_Vector2_GameObject_System_Single_System_Single_"></a>

#### Between(Vector2, GameObject, Single, Single)

If this is between two distances to another position.

##### Declaration

```csharp
public static bool Between(this Vector2 self, GameObject other, float minimum, float maximum)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector2 | self | This position. |
| GameObject | other | The other position. |
| System.Single | minimum | The minimum distance. |
| System.Single | maximum | The maximum distance. |

##### Returns

| Type | Description |
| --- | --- |
| System.Boolean | If this is between two distances to another position. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsBetween_Between_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsBetween_Between_Vector2_Transform_System_Single_System_Single_"></a>

#### Between(Vector2, Transform, Single, Single)

If this is between two distances to another position.

##### Declaration

```csharp
public static bool Between(this Vector2 self, Transform other, float minimum, float maximum)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector2 | self | This position. |
| Transform | other | The other position. |
| System.Single | minimum | The minimum distance. |
| System.Single | maximum | The maximum distance. |

##### Returns

| Type | Description |
| --- | --- |
| System.Boolean | If this is between two distances to another position. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsBetween_Between_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsBetween_Between_Vector2_Vector2_System_Single_System_Single_"></a>

#### Between(Vector2, Vector2, Single, Single)

If this is between two distances to another position.

##### Declaration

```csharp
public static bool Between(this Vector2 self, Vector2 other, float minimum, float maximum)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector2 | self | This position. |
| Vector2 | other | The other position. |
| System.Single | minimum | The minimum distance. |
| System.Single | maximum | The maximum distance. |

##### Returns

| Type | Description |
| --- | --- |
| System.Boolean | If this is between two distances to another position. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsBetween_Between_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsBetween_Between_Vector2_Vector3_System_Single_System_Single_"></a>

#### Between(Vector2, Vector3, Single, Single)

If this is between two distances to another position.

##### Declaration

```csharp
public static bool Between(this Vector2 self, Vector3 other, float minimum, float maximum)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector2 | self | This position. |
| Vector3 | other | The other position. |
| System.Single | minimum | The minimum distance. |
| System.Single | maximum | The maximum distance. |

##### Returns

| Type | Description |
| --- | --- |
| System.Boolean | If this is between two distances to another position. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsBetween_Between_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsBetween_Between_Vector3_Component_System_Single_System_Single_"></a>

#### Between(Vector3, Component, Single, Single)

If this is between two distances to another position.

##### Declaration

```csharp
public static bool Between(this Vector3 self, Component other, float minimum, float maximum)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector3 | self | This position. |
| Component | other | The other position. |
| System.Single | minimum | The minimum distance. |
| System.Single | maximum | The maximum distance. |

##### Returns

| Type | Description |
| --- | --- |
| System.Boolean | If this is between two distances to another position. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsBetween_Between_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsBetween_Between_Vector3_GameObject_System_Single_System_Single_"></a>

#### Between(Vector3, GameObject, Single, Single)

If this is between two distances to another position.

##### Declaration

```csharp
public static bool Between(this Vector3 self, GameObject other, float minimum, float maximum)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector3 | self | This position. |
| GameObject | other | The other position. |
| System.Single | minimum | The minimum distance. |
| System.Single | maximum | The maximum distance. |

##### Returns

| Type | Description |
| --- | --- |
| System.Boolean | If this is between two distances to another position. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsBetween_Between_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsBetween_Between_Vector3_Transform_System_Single_System_Single_"></a>

#### Between(Vector3, Transform, Single, Single)

If this is between two distances to another position.

##### Declaration

```csharp
public static bool Between(this Vector3 self, Transform other, float minimum, float maximum)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector3 | self | This position. |
| Transform | other | The other position. |
| System.Single | minimum | The minimum distance. |
| System.Single | maximum | The maximum distance. |

##### Returns

| Type | Description |
| --- | --- |
| System.Boolean | If this is between two distances to another position. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsBetween_Between_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsBetween_Between_Vector3_Vector2_System_Single_System_Single_"></a>

#### Between(Vector3, Vector2, Single, Single)

If this is between two distances to another position.

##### Declaration

```csharp
public static bool Between(this Vector3 self, Vector2 other, float minimum, float maximum)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector3 | self | This position. |
| Vector2 | other | The other position. |
| System.Single | minimum | The minimum distance. |
| System.Single | maximum | The maximum distance. |

##### Returns

| Type | Description |
| --- | --- |
| System.Boolean | If this is between two distances to another position. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsBetween_Between_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsBetween_Between_Vector3_Vector3_System_Single_System_Single_"></a>

#### Between(Vector3, Vector3, Single, Single)

If this is between two distances to another position.

##### Declaration

```csharp
public static bool Between(this Vector3 self, Vector3 other, float minimum, float maximum)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector3 | self | This position. |
| Vector3 | other | The other position. |
| System.Single | minimum | The minimum distance. |
| System.Single | maximum | The maximum distance. |

##### Returns

| Type | Description |
| --- | --- |
| System.Boolean | If this is between two distances to another position. |