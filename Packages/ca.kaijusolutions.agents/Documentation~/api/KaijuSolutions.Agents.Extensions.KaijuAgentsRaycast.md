<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsRaycast"></a>

# Class KaijuAgentsRaycast

Extension methods to perform ray casting. Any [Vector2](https://docs.unity.com/en-us/engine/latest/script-reference/unityengine/vector2 "Vector2") values will be expanded via the [Expand(Vector2)](KaijuSolutions.Agents.Extensions.KaijuAgentsExpand.md#KaijuSolutions_Agents_Extensions_KaijuAgentsExpand_Expand_Vector2_ "KaijuAgentsExpand.Expand(Vector2);") method.

##### Inheritance

System.Object

KaijuAgentsRaycast

###### **Namespace**: [KaijuSolutions.Agents.Extensions](KaijuSolutions.Agents.Extensions.md "KaijuSolutions.Agents.Extensions")

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsRaycast_syntax"></a>

##### Syntax

```csharp
public static class KaijuAgentsRaycast
```

<a id="methods"></a>

### Methods

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsRaycast_Raycast_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsRaycast_Raycast_Component_Component_RaycastHit__System_Single_System_Int32_QueryTriggerInteraction_"></a>

#### Raycast(Component, Component, out RaycastHit, Single, Int32, QueryTriggerInteraction)

Perform a raycast.

##### Declaration

```csharp
public static bool Raycast(this Component position, Component direction, out RaycastHit hit, float distance = 3.40282347E+38F, int mask = -5, QueryTriggerInteraction triggers = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Component | position | The starting position of the cast. |
| Component | direction | The ending position of the cast. |
| RaycastHit | hit | The hit information from the cast. |
| System.Single | distance | The distance for the cast. |
| System.Int32 | mask | The optional layer mask. |
| QueryTriggerInteraction | triggers | How the cast should handle hitting triggers. |

##### Returns

| Type | Description |
| --- | --- |
| System.Boolean | If the cast hit a collider or not. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsRaycast_Raycast_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsRaycast_Raycast_Component_GameObject_RaycastHit__System_Single_System_Int32_QueryTriggerInteraction_"></a>

#### Raycast(Component, GameObject, out RaycastHit, Single, Int32, QueryTriggerInteraction)

Perform a raycast.

##### Declaration

```csharp
public static bool Raycast(this Component position, GameObject direction, out RaycastHit hit, float distance = 3.40282347E+38F, int mask = -5, QueryTriggerInteraction triggers = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Component | position | The starting position of the cast. |
| GameObject | direction | The ending position of the cast. |
| RaycastHit | hit | The hit information from the cast. |
| System.Single | distance | The distance for the cast. |
| System.Int32 | mask | The optional layer mask. |
| QueryTriggerInteraction | triggers | How the cast should handle hitting triggers. |

##### Returns

| Type | Description |
| --- | --- |
| System.Boolean | If the cast hit a collider or not. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsRaycast_Raycast_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsRaycast_Raycast_Component_RaycastHit__System_Single_System_Int32_QueryTriggerInteraction_"></a>

#### Raycast(Component, out RaycastHit, Single, Int32, QueryTriggerInteraction)

Perform a raycast in the forward direction.

##### Declaration

```csharp
public static bool Raycast(this Component position, out RaycastHit hit, float distance = 3.40282347E+38F, int mask = -5, QueryTriggerInteraction triggers = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Component | position | The starting position of the cast which will be cast in its forward direction. |
| RaycastHit | hit | The hit information from the cast. |
| System.Single | distance | The distance for the cast. |
| System.Int32 | mask | The optional layer mask. |
| QueryTriggerInteraction | triggers | How the cast should handle hitting triggers. |

##### Returns

| Type | Description |
| --- | --- |
| System.Boolean | If the cast hit a collider or not. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsRaycast_Raycast_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsRaycast_Raycast_Component_Transform_RaycastHit__System_Single_System_Int32_QueryTriggerInteraction_"></a>

#### Raycast(Component, Transform, out RaycastHit, Single, Int32, QueryTriggerInteraction)

Perform a raycast.

##### Declaration

```csharp
public static bool Raycast(this Component position, Transform direction, out RaycastHit hit, float distance = 3.40282347E+38F, int mask = -5, QueryTriggerInteraction triggers = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Component | position | The starting position of the cast. |
| Transform | direction | The ending position of the cast. |
| RaycastHit | hit | The hit information from the cast. |
| System.Single | distance | The distance for the cast. |
| System.Int32 | mask | The optional layer mask. |
| QueryTriggerInteraction | triggers | How the cast should handle hitting triggers. |

##### Returns

| Type | Description |
| --- | --- |
| System.Boolean | If the cast hit a collider or not. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsRaycast_Raycast_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsRaycast_Raycast_Component_Vector2_RaycastHit__System_Single_System_Int32_QueryTriggerInteraction_"></a>

#### Raycast(Component, Vector2, out RaycastHit, Single, Int32, QueryTriggerInteraction)

Perform a raycast.

##### Declaration

```csharp
public static bool Raycast(this Component position, Vector2 direction, out RaycastHit hit, float distance = 3.40282347E+38F, int mask = -5, QueryTriggerInteraction triggers = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Component | position | The starting position of the cast. |
| Vector2 | direction | The ending position of the cast. |
| RaycastHit | hit | The hit information from the cast. |
| System.Single | distance | The distance for the cast. |
| System.Int32 | mask | The optional layer mask. |
| QueryTriggerInteraction | triggers | How the cast should handle hitting triggers. |

##### Returns

| Type | Description |
| --- | --- |
| System.Boolean | If the cast hit a collider or not. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsRaycast_Raycast_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsRaycast_Raycast_Component_Vector3_RaycastHit__System_Single_System_Int32_QueryTriggerInteraction_"></a>

#### Raycast(Component, Vector3, out RaycastHit, Single, Int32, QueryTriggerInteraction)

Perform a raycast.

##### Declaration

```csharp
public static bool Raycast(this Component position, Vector3 direction, out RaycastHit hit, float distance = 3.40282347E+38F, int mask = -5, QueryTriggerInteraction triggers = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Component | position | The starting position of the cast. |
| Vector3 | direction | The ending position of the cast. |
| RaycastHit | hit | The hit information from the cast. |
| System.Single | distance | The distance for the cast. |
| System.Int32 | mask | The optional layer mask. |
| QueryTriggerInteraction | triggers | How the cast should handle hitting triggers. |

##### Returns

| Type | Description |
| --- | --- |
| System.Boolean | If the cast hit a collider or not. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsRaycast_Raycast_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsRaycast_Raycast_GameObject_Component_RaycastHit__System_Single_System_Int32_QueryTriggerInteraction_"></a>

#### Raycast(GameObject, Component, out RaycastHit, Single, Int32, QueryTriggerInteraction)

Perform a raycast.

##### Declaration

```csharp
public static bool Raycast(this GameObject position, Component direction, out RaycastHit hit, float distance = 3.40282347E+38F, int mask = -5, QueryTriggerInteraction triggers = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| GameObject | position | The starting position of the cast. |
| Component | direction | The ending position of the cast. |
| RaycastHit | hit | The hit information from the cast. |
| System.Single | distance | The distance for the cast. |
| System.Int32 | mask | The optional layer mask. |
| QueryTriggerInteraction | triggers | How the cast should handle hitting triggers. |

##### Returns

| Type | Description |
| --- | --- |
| System.Boolean | If the cast hit a collider or not. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsRaycast_Raycast_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsRaycast_Raycast_GameObject_GameObject_RaycastHit__System_Single_System_Int32_QueryTriggerInteraction_"></a>

#### Raycast(GameObject, GameObject, out RaycastHit, Single, Int32, QueryTriggerInteraction)

Perform a raycast.

##### Declaration

```csharp
public static bool Raycast(this GameObject position, GameObject direction, out RaycastHit hit, float distance = 3.40282347E+38F, int mask = -5, QueryTriggerInteraction triggers = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| GameObject | position | The starting position of the cast. |
| GameObject | direction | The ending position of the cast. |
| RaycastHit | hit | The hit information from the cast. |
| System.Single | distance | The distance for the cast. |
| System.Int32 | mask | The optional layer mask. |
| QueryTriggerInteraction | triggers | How the cast should handle hitting triggers. |

##### Returns

| Type | Description |
| --- | --- |
| System.Boolean | If the cast hit a collider or not. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsRaycast_Raycast_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsRaycast_Raycast_GameObject_RaycastHit__System_Single_System_Int32_QueryTriggerInteraction_"></a>

#### Raycast(GameObject, out RaycastHit, Single, Int32, QueryTriggerInteraction)

Perform a raycast in the forward direction.

##### Declaration

```csharp
public static bool Raycast(this GameObject position, out RaycastHit hit, float distance = 3.40282347E+38F, int mask = -5, QueryTriggerInteraction triggers = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| GameObject | position | The starting position of the cast which will be cast in its forward direction. |
| RaycastHit | hit | The hit information from the cast. |
| System.Single | distance | The distance for the cast. |
| System.Int32 | mask | The optional layer mask. |
| QueryTriggerInteraction | triggers | How the cast should handle hitting triggers. |

##### Returns

| Type | Description |
| --- | --- |
| System.Boolean | If the cast hit a collider or not. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsRaycast_Raycast_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsRaycast_Raycast_GameObject_Transform_RaycastHit__System_Single_System_Int32_QueryTriggerInteraction_"></a>

#### Raycast(GameObject, Transform, out RaycastHit, Single, Int32, QueryTriggerInteraction)

Perform a raycast.

##### Declaration

```csharp
public static bool Raycast(this GameObject position, Transform direction, out RaycastHit hit, float distance = 3.40282347E+38F, int mask = -5, QueryTriggerInteraction triggers = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| GameObject | position | The starting position of the cast. |
| Transform | direction | The ending position of the cast. |
| RaycastHit | hit | The hit information from the cast. |
| System.Single | distance | The distance for the cast. |
| System.Int32 | mask | The optional layer mask. |
| QueryTriggerInteraction | triggers | How the cast should handle hitting triggers. |

##### Returns

| Type | Description |
| --- | --- |
| System.Boolean | If the cast hit a collider or not. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsRaycast_Raycast_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsRaycast_Raycast_GameObject_Vector2_RaycastHit__System_Single_System_Int32_QueryTriggerInteraction_"></a>

#### Raycast(GameObject, Vector2, out RaycastHit, Single, Int32, QueryTriggerInteraction)

Perform a raycast.

##### Declaration

```csharp
public static bool Raycast(this GameObject position, Vector2 direction, out RaycastHit hit, float distance = 3.40282347E+38F, int mask = -5, QueryTriggerInteraction triggers = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| GameObject | position | The starting position of the cast. |
| Vector2 | direction | The ending position of the cast. |
| RaycastHit | hit | The hit information from the cast. |
| System.Single | distance | The distance for the cast. |
| System.Int32 | mask | The optional layer mask. |
| QueryTriggerInteraction | triggers | How the cast should handle hitting triggers. |

##### Returns

| Type | Description |
| --- | --- |
| System.Boolean | If the cast hit a collider or not. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsRaycast_Raycast_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsRaycast_Raycast_GameObject_Vector3_RaycastHit__System_Single_System_Int32_QueryTriggerInteraction_"></a>

#### Raycast(GameObject, Vector3, out RaycastHit, Single, Int32, QueryTriggerInteraction)

Perform a raycast.

##### Declaration

```csharp
public static bool Raycast(this GameObject position, Vector3 direction, out RaycastHit hit, float distance = 3.40282347E+38F, int mask = -5, QueryTriggerInteraction triggers = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| GameObject | position | The starting position of the cast. |
| Vector3 | direction | The ending position of the cast. |
| RaycastHit | hit | The hit information from the cast. |
| System.Single | distance | The distance for the cast. |
| System.Int32 | mask | The optional layer mask. |
| QueryTriggerInteraction | triggers | How the cast should handle hitting triggers. |

##### Returns

| Type | Description |
| --- | --- |
| System.Boolean | If the cast hit a collider or not. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsRaycast_Raycast_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsRaycast_Raycast_Transform_Component_RaycastHit__System_Single_System_Int32_QueryTriggerInteraction_"></a>

#### Raycast(Transform, Component, out RaycastHit, Single, Int32, QueryTriggerInteraction)

Perform a raycast.

##### Declaration

```csharp
public static bool Raycast(this Transform position, Component direction, out RaycastHit hit, float distance = 3.40282347E+38F, int mask = -5, QueryTriggerInteraction triggers = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Transform | position | The starting position of the cast. |
| Component | direction | The ending position of the cast. |
| RaycastHit | hit | The hit information from the cast. |
| System.Single | distance | The distance for the cast. |
| System.Int32 | mask | The optional layer mask. |
| QueryTriggerInteraction | triggers | How the cast should handle hitting triggers. |

##### Returns

| Type | Description |
| --- | --- |
| System.Boolean | If the cast hit a collider or not. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsRaycast_Raycast_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsRaycast_Raycast_Transform_GameObject_RaycastHit__System_Single_System_Int32_QueryTriggerInteraction_"></a>

#### Raycast(Transform, GameObject, out RaycastHit, Single, Int32, QueryTriggerInteraction)

Perform a raycast.

##### Declaration

```csharp
public static bool Raycast(this Transform position, GameObject direction, out RaycastHit hit, float distance = 3.40282347E+38F, int mask = -5, QueryTriggerInteraction triggers = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Transform | position | The starting position of the cast. |
| GameObject | direction | The ending position of the cast. |
| RaycastHit | hit | The hit information from the cast. |
| System.Single | distance | The distance for the cast. |
| System.Int32 | mask | The optional layer mask. |
| QueryTriggerInteraction | triggers | How the cast should handle hitting triggers. |

##### Returns

| Type | Description |
| --- | --- |
| System.Boolean | If the cast hit a collider or not. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsRaycast_Raycast_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsRaycast_Raycast_Transform_RaycastHit__System_Single_System_Int32_QueryTriggerInteraction_"></a>

#### Raycast(Transform, out RaycastHit, Single, Int32, QueryTriggerInteraction)

Perform a raycast in the forward direction.

##### Declaration

```csharp
public static bool Raycast(this Transform position, out RaycastHit hit, float distance = 3.40282347E+38F, int mask = -5, QueryTriggerInteraction triggers = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Transform | position | The starting position of the cast which will be cast in its forward direction. |
| RaycastHit | hit | The hit information from the cast. |
| System.Single | distance | The distance for the cast. |
| System.Int32 | mask | The optional layer mask. |
| QueryTriggerInteraction | triggers | How the cast should handle hitting triggers. |

##### Returns

| Type | Description |
| --- | --- |
| System.Boolean | If the cast hit a collider or not. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsRaycast_Raycast_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsRaycast_Raycast_Transform_Transform_RaycastHit__System_Single_System_Int32_QueryTriggerInteraction_"></a>

#### Raycast(Transform, Transform, out RaycastHit, Single, Int32, QueryTriggerInteraction)

Perform a raycast.

##### Declaration

```csharp
public static bool Raycast(this Transform position, Transform direction, out RaycastHit hit, float distance = 3.40282347E+38F, int mask = -5, QueryTriggerInteraction triggers = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Transform | position | The starting position of the cast. |
| Transform | direction | The ending position of the cast. |
| RaycastHit | hit | The hit information from the cast. |
| System.Single | distance | The distance for the cast. |
| System.Int32 | mask | The optional layer mask. |
| QueryTriggerInteraction | triggers | How the cast should handle hitting triggers. |

##### Returns

| Type | Description |
| --- | --- |
| System.Boolean | If the cast hit a collider or not. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsRaycast_Raycast_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsRaycast_Raycast_Transform_Vector2_RaycastHit__System_Single_System_Int32_QueryTriggerInteraction_"></a>

#### Raycast(Transform, Vector2, out RaycastHit, Single, Int32, QueryTriggerInteraction)

Perform a raycast.

##### Declaration

```csharp
public static bool Raycast(this Transform position, Vector2 direction, out RaycastHit hit, float distance = 3.40282347E+38F, int mask = -5, QueryTriggerInteraction triggers = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Transform | position | The starting position of the cast. |
| Vector2 | direction | The ending position of the cast. |
| RaycastHit | hit | The hit information from the cast. |
| System.Single | distance | The distance for the cast. |
| System.Int32 | mask | The optional layer mask. |
| QueryTriggerInteraction | triggers | How the cast should handle hitting triggers. |

##### Returns

| Type | Description |
| --- | --- |
| System.Boolean | If the cast hit a collider or not. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsRaycast_Raycast_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsRaycast_Raycast_Transform_Vector3_RaycastHit__System_Single_System_Int32_QueryTriggerInteraction_"></a>

#### Raycast(Transform, Vector3, out RaycastHit, Single, Int32, QueryTriggerInteraction)

Perform a raycast.

##### Declaration

```csharp
public static bool Raycast(this Transform position, Vector3 direction, out RaycastHit hit, float distance = 3.40282347E+38F, int mask = -5, QueryTriggerInteraction triggers = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Transform | position | The starting position of the cast. |
| Vector3 | direction | The ending position of the cast. |
| RaycastHit | hit | The hit information from the cast. |
| System.Single | distance | The distance for the cast. |
| System.Int32 | mask | The optional layer mask. |
| QueryTriggerInteraction | triggers | How the cast should handle hitting triggers. |

##### Returns

| Type | Description |
| --- | --- |
| System.Boolean | If the cast hit a collider or not. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsRaycast_Raycast_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsRaycast_Raycast_Vector2_Component_RaycastHit__System_Single_System_Int32_QueryTriggerInteraction_"></a>

#### Raycast(Vector2, Component, out RaycastHit, Single, Int32, QueryTriggerInteraction)

Perform a raycast.

##### Declaration

```csharp
public static bool Raycast(this Vector2 position, Component direction, out RaycastHit hit, float distance = 3.40282347E+38F, int mask = -5, QueryTriggerInteraction triggers = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector2 | position | The starting position of the cast. |
| Component | direction | The ending position of the cast. |
| RaycastHit | hit | The hit information from the cast. |
| System.Single | distance | The distance for the cast. |
| System.Int32 | mask | The optional layer mask. |
| QueryTriggerInteraction | triggers | How the cast should handle hitting triggers. |

##### Returns

| Type | Description |
| --- | --- |
| System.Boolean | If the cast hit a collider or not. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsRaycast_Raycast_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsRaycast_Raycast_Vector2_GameObject_RaycastHit__System_Single_System_Int32_QueryTriggerInteraction_"></a>

#### Raycast(Vector2, GameObject, out RaycastHit, Single, Int32, QueryTriggerInteraction)

Perform a raycast.

##### Declaration

```csharp
public static bool Raycast(this Vector2 position, GameObject direction, out RaycastHit hit, float distance = 3.40282347E+38F, int mask = -5, QueryTriggerInteraction triggers = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector2 | position | The starting position of the cast. |
| GameObject | direction | The ending position of the cast. |
| RaycastHit | hit | The hit information from the cast. |
| System.Single | distance | The distance for the cast. |
| System.Int32 | mask | The optional layer mask. |
| QueryTriggerInteraction | triggers | How the cast should handle hitting triggers. |

##### Returns

| Type | Description |
| --- | --- |
| System.Boolean | If the cast hit a collider or not. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsRaycast_Raycast_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsRaycast_Raycast_Vector2_Transform_RaycastHit__System_Single_System_Int32_QueryTriggerInteraction_"></a>

#### Raycast(Vector2, Transform, out RaycastHit, Single, Int32, QueryTriggerInteraction)

Perform a raycast.

##### Declaration

```csharp
public static bool Raycast(this Vector2 position, Transform direction, out RaycastHit hit, float distance = 3.40282347E+38F, int mask = -5, QueryTriggerInteraction triggers = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector2 | position | The starting position of the cast. |
| Transform | direction | The ending position of the cast. |
| RaycastHit | hit | The hit information from the cast. |
| System.Single | distance | The distance for the cast. |
| System.Int32 | mask | The optional layer mask. |
| QueryTriggerInteraction | triggers | How the cast should handle hitting triggers. |

##### Returns

| Type | Description |
| --- | --- |
| System.Boolean | If the cast hit a collider or not. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsRaycast_Raycast_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsRaycast_Raycast_Vector2_Vector2_RaycastHit__System_Single_System_Int32_QueryTriggerInteraction_"></a>

#### Raycast(Vector2, Vector2, out RaycastHit, Single, Int32, QueryTriggerInteraction)

Perform a raycast.

##### Declaration

```csharp
public static bool Raycast(this Vector2 position, Vector2 direction, out RaycastHit hit, float distance = 3.40282347E+38F, int mask = -5, QueryTriggerInteraction triggers = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector2 | position | The starting position of the cast. |
| Vector2 | direction | The ending position of the cast. |
| RaycastHit | hit | The hit information from the cast. |
| System.Single | distance | The distance for the cast. |
| System.Int32 | mask | The optional layer mask. |
| QueryTriggerInteraction | triggers | How the cast should handle hitting triggers. |

##### Returns

| Type | Description |
| --- | --- |
| System.Boolean | If the cast hit a collider or not. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsRaycast_Raycast_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsRaycast_Raycast_Vector2_Vector3_RaycastHit__System_Single_System_Int32_QueryTriggerInteraction_"></a>

#### Raycast(Vector2, Vector3, out RaycastHit, Single, Int32, QueryTriggerInteraction)

Perform a raycast.

##### Declaration

```csharp
public static bool Raycast(this Vector2 position, Vector3 direction, out RaycastHit hit, float distance = 3.40282347E+38F, int mask = -5, QueryTriggerInteraction triggers = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector2 | position | The starting position of the cast. |
| Vector3 | direction | The ending position of the cast. |
| RaycastHit | hit | The hit information from the cast. |
| System.Single | distance | The distance for the cast. |
| System.Int32 | mask | The optional layer mask. |
| QueryTriggerInteraction | triggers | How the cast should handle hitting triggers. |

##### Returns

| Type | Description |
| --- | --- |
| System.Boolean | If the cast hit a collider or not. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsRaycast_Raycast_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsRaycast_Raycast_Vector3_Component_RaycastHit__System_Single_System_Int32_QueryTriggerInteraction_"></a>

#### Raycast(Vector3, Component, out RaycastHit, Single, Int32, QueryTriggerInteraction)

Perform a raycast.

##### Declaration

```csharp
public static bool Raycast(this Vector3 position, Component direction, out RaycastHit hit, float distance = 3.40282347E+38F, int mask = -5, QueryTriggerInteraction triggers = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector3 | position | The starting position of the cast. |
| Component | direction | The ending position of the cast. |
| RaycastHit | hit | The hit information from the cast. |
| System.Single | distance | The distance for the cast. |
| System.Int32 | mask | The optional layer mask. |
| QueryTriggerInteraction | triggers | How the cast should handle hitting triggers. |

##### Returns

| Type | Description |
| --- | --- |
| System.Boolean | If the cast hit a collider or not. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsRaycast_Raycast_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsRaycast_Raycast_Vector3_GameObject_RaycastHit__System_Single_System_Int32_QueryTriggerInteraction_"></a>

#### Raycast(Vector3, GameObject, out RaycastHit, Single, Int32, QueryTriggerInteraction)

Perform a raycast.

##### Declaration

```csharp
public static bool Raycast(this Vector3 position, GameObject direction, out RaycastHit hit, float distance = 3.40282347E+38F, int mask = -5, QueryTriggerInteraction triggers = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector3 | position | The starting position of the cast. |
| GameObject | direction | The ending position of the cast. |
| RaycastHit | hit | The hit information from the cast. |
| System.Single | distance | The distance for the cast. |
| System.Int32 | mask | The optional layer mask. |
| QueryTriggerInteraction | triggers | How the cast should handle hitting triggers. |

##### Returns

| Type | Description |
| --- | --- |
| System.Boolean | If the cast hit a collider or not. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsRaycast_Raycast_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsRaycast_Raycast_Vector3_Transform_RaycastHit__System_Single_System_Int32_QueryTriggerInteraction_"></a>

#### Raycast(Vector3, Transform, out RaycastHit, Single, Int32, QueryTriggerInteraction)

Perform a raycast.

##### Declaration

```csharp
public static bool Raycast(this Vector3 position, Transform direction, out RaycastHit hit, float distance = 3.40282347E+38F, int mask = -5, QueryTriggerInteraction triggers = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector3 | position | The starting position of the cast. |
| Transform | direction | The ending position of the cast. |
| RaycastHit | hit | The hit information from the cast. |
| System.Single | distance | The distance for the cast. |
| System.Int32 | mask | The optional layer mask. |
| QueryTriggerInteraction | triggers | How the cast should handle hitting triggers. |

##### Returns

| Type | Description |
| --- | --- |
| System.Boolean | If the cast hit a collider or not. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsRaycast_Raycast_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsRaycast_Raycast_Vector3_Vector2_RaycastHit__System_Single_System_Int32_QueryTriggerInteraction_"></a>

#### Raycast(Vector3, Vector2, out RaycastHit, Single, Int32, QueryTriggerInteraction)

Perform a raycast.

##### Declaration

```csharp
public static bool Raycast(this Vector3 position, Vector2 direction, out RaycastHit hit, float distance = 3.40282347E+38F, int mask = -5, QueryTriggerInteraction triggers = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector3 | position | The starting position of the cast. |
| Vector2 | direction | The ending position of the cast. |
| RaycastHit | hit | The hit information from the cast. |
| System.Single | distance | The distance for the cast. |
| System.Int32 | mask | The optional layer mask. |
| QueryTriggerInteraction | triggers | How the cast should handle hitting triggers. |

##### Returns

| Type | Description |
| --- | --- |
| System.Boolean | If the cast hit a collider or not. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsRaycast_Raycast_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsRaycast_Raycast_Vector3_Vector3_RaycastHit__System_Single_System_Int32_QueryTriggerInteraction_"></a>

#### Raycast(Vector3, Vector3, out RaycastHit, Single, Int32, QueryTriggerInteraction)

Perform a raycast.

##### Declaration

```csharp
public static bool Raycast(this Vector3 position, Vector3 direction, out RaycastHit hit, float distance = 3.40282347E+38F, int mask = -5, QueryTriggerInteraction triggers = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector3 | position | The starting position of the cast. |
| Vector3 | direction | The ending position of the cast. |
| RaycastHit | hit | The hit information from the cast. |
| System.Single | distance | The distance for the cast. |
| System.Int32 | mask | The optional layer mask. |
| QueryTriggerInteraction | triggers | How the cast should handle hitting triggers. |

##### Returns

| Type | Description |
| --- | --- |
| System.Boolean | If the cast hit a collider or not. |