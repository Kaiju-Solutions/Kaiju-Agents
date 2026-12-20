<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSphereCast"></a>

# Class KaijuAgentsSphereCast

Extension methods to perform sphere casting. Any [Vector2](https://docs.unity.com/en-us/engine/latest/script-reference/unityengine/vector2 "Vector2") values will be expanded via the [Expand(Vector2)](KaijuSolutions.Agents.Extensions.KaijuAgentsExpand.md#KaijuSolutions_Agents_Extensions_KaijuAgentsExpand_Expand_Vector2_ "KaijuAgentsExpand.Expand(Vector2);") method.

##### Inheritance

System.Object

KaijuAgentsSphereCast

###### **Namespace**: [KaijuSolutions.Agents.Extensions](KaijuSolutions.Agents.Extensions.md "KaijuSolutions.Agents.Extensions")

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSphereCast_syntax"></a>

##### Syntax

```csharp
public static class KaijuAgentsSphereCast
```

<a id="methods"></a>

### Methods

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSphereCast_SphereCast_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSphereCast_SphereCast_Component_Component_System_Single_RaycastHit__System_Single_System_Int32_QueryTriggerInteraction_"></a>

#### SphereCast(Component, Component, Single, out RaycastHit, Single, Int32, QueryTriggerInteraction)

Perform a sphere cast.

##### Declaration

```csharp
public static bool SphereCast(this Component position, Component direction, float radius, out RaycastHit hit, float distance = 3.40282347E+38F, int mask = -5, QueryTriggerInteraction triggers = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Component | position | The starting position of the cast. |
| Component | direction | The ending position of the cast. |
| System.Single | radius | The radius of the cast. |
| RaycastHit | hit | The hit information from the cast. |
| System.Single | distance | The distance for the cast. |
| System.Int32 | mask | The optional layer mask. |
| QueryTriggerInteraction | triggers | How the cast should handle hitting triggers. |

##### Returns

| Type | Description |
| --- | --- |
| System.Boolean | If the cast hit a collider or not. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSphereCast_SphereCast_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSphereCast_SphereCast_Component_GameObject_System_Single_RaycastHit__System_Single_System_Int32_QueryTriggerInteraction_"></a>

#### SphereCast(Component, GameObject, Single, out RaycastHit, Single, Int32, QueryTriggerInteraction)

Perform a sphere cast.

##### Declaration

```csharp
public static bool SphereCast(this Component position, GameObject direction, float radius, out RaycastHit hit, float distance = 3.40282347E+38F, int mask = -5, QueryTriggerInteraction triggers = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Component | position | The starting position of the cast. |
| GameObject | direction | The ending position of the cast. |
| System.Single | radius | The radius of the cast. |
| RaycastHit | hit | The hit information from the cast. |
| System.Single | distance | The distance for the cast. |
| System.Int32 | mask | The optional layer mask. |
| QueryTriggerInteraction | triggers | How the cast should handle hitting triggers. |

##### Returns

| Type | Description |
| --- | --- |
| System.Boolean | If the cast hit a collider or not. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSphereCast_SphereCast_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSphereCast_SphereCast_Component_System_Single_RaycastHit__System_Single_System_Int32_QueryTriggerInteraction_"></a>

#### SphereCast(Component, Single, out RaycastHit, Single, Int32, QueryTriggerInteraction)

Perform a SphereCast in the forward direction.

##### Declaration

```csharp
public static bool SphereCast(this Component position, float radius, out RaycastHit hit, float distance = 3.40282347E+38F, int mask = -5, QueryTriggerInteraction triggers = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Component | position | The starting position of the cast which will be cast in its forward direction. |
| System.Single | radius | The radius of the cast. |
| RaycastHit | hit | The hit information from the cast. |
| System.Single | distance | The distance for the cast. |
| System.Int32 | mask | The optional layer mask. |
| QueryTriggerInteraction | triggers | How the cast should handle hitting triggers. |

##### Returns

| Type | Description |
| --- | --- |
| System.Boolean | If the cast hit a collider or not. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSphereCast_SphereCast_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSphereCast_SphereCast_Component_Transform_System_Single_RaycastHit__System_Single_System_Int32_QueryTriggerInteraction_"></a>

#### SphereCast(Component, Transform, Single, out RaycastHit, Single, Int32, QueryTriggerInteraction)

Perform a sphere cast.

##### Declaration

```csharp
public static bool SphereCast(this Component position, Transform direction, float radius, out RaycastHit hit, float distance = 3.40282347E+38F, int mask = -5, QueryTriggerInteraction triggers = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Component | position | The starting position of the cast. |
| Transform | direction | The ending position of the cast. |
| System.Single | radius | The radius of the cast. |
| RaycastHit | hit | The hit information from the cast. |
| System.Single | distance | The distance for the cast. |
| System.Int32 | mask | The optional layer mask. |
| QueryTriggerInteraction | triggers | How the cast should handle hitting triggers. |

##### Returns

| Type | Description |
| --- | --- |
| System.Boolean | If the cast hit a collider or not. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSphereCast_SphereCast_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSphereCast_SphereCast_Component_Vector2_System_Single_RaycastHit__System_Single_System_Int32_QueryTriggerInteraction_"></a>

#### SphereCast(Component, Vector2, Single, out RaycastHit, Single, Int32, QueryTriggerInteraction)

Perform a sphere cast.

##### Declaration

```csharp
public static bool SphereCast(this Component position, Vector2 direction, float radius, out RaycastHit hit, float distance = 3.40282347E+38F, int mask = -5, QueryTriggerInteraction triggers = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Component | position | The starting position of the cast. |
| Vector2 | direction | The ending position of the cast. |
| System.Single | radius | The radius of the cast. |
| RaycastHit | hit | The hit information from the cast. |
| System.Single | distance | The distance for the cast. |
| System.Int32 | mask | The optional layer mask. |
| QueryTriggerInteraction | triggers | How the cast should handle hitting triggers. |

##### Returns

| Type | Description |
| --- | --- |
| System.Boolean | If the cast hit a collider or not. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSphereCast_SphereCast_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSphereCast_SphereCast_Component_Vector3_System_Single_RaycastHit__System_Single_System_Int32_QueryTriggerInteraction_"></a>

#### SphereCast(Component, Vector3, Single, out RaycastHit, Single, Int32, QueryTriggerInteraction)

Perform a sphere cast.

##### Declaration

```csharp
public static bool SphereCast(this Component position, Vector3 direction, float radius, out RaycastHit hit, float distance = 3.40282347E+38F, int mask = -5, QueryTriggerInteraction triggers = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Component | position | The starting position of the cast. |
| Vector3 | direction | The ending position of the cast. |
| System.Single | radius | The radius of the cast. |
| RaycastHit | hit | The hit information from the cast. |
| System.Single | distance | The distance for the cast. |
| System.Int32 | mask | The optional layer mask. |
| QueryTriggerInteraction | triggers | How the cast should handle hitting triggers. |

##### Returns

| Type | Description |
| --- | --- |
| System.Boolean | If the cast hit a collider or not. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSphereCast_SphereCast_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSphereCast_SphereCast_GameObject_Component_System_Single_RaycastHit__System_Single_System_Int32_QueryTriggerInteraction_"></a>

#### SphereCast(GameObject, Component, Single, out RaycastHit, Single, Int32, QueryTriggerInteraction)

Perform a sphere cast.

##### Declaration

```csharp
public static bool SphereCast(this GameObject position, Component direction, float radius, out RaycastHit hit, float distance = 3.40282347E+38F, int mask = -5, QueryTriggerInteraction triggers = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| GameObject | position | The starting position of the cast. |
| Component | direction | The ending position of the cast. |
| System.Single | radius | The radius of the cast. |
| RaycastHit | hit | The hit information from the cast. |
| System.Single | distance | The distance for the cast. |
| System.Int32 | mask | The optional layer mask. |
| QueryTriggerInteraction | triggers | How the cast should handle hitting triggers. |

##### Returns

| Type | Description |
| --- | --- |
| System.Boolean | If the cast hit a collider or not. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSphereCast_SphereCast_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSphereCast_SphereCast_GameObject_GameObject_System_Single_RaycastHit__System_Single_System_Int32_QueryTriggerInteraction_"></a>

#### SphereCast(GameObject, GameObject, Single, out RaycastHit, Single, Int32, QueryTriggerInteraction)

Perform a sphere cast.

##### Declaration

```csharp
public static bool SphereCast(this GameObject position, GameObject direction, float radius, out RaycastHit hit, float distance = 3.40282347E+38F, int mask = -5, QueryTriggerInteraction triggers = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| GameObject | position | The starting position of the cast. |
| GameObject | direction | The ending position of the cast. |
| System.Single | radius | The radius of the cast. |
| RaycastHit | hit | The hit information from the cast. |
| System.Single | distance | The distance for the cast. |
| System.Int32 | mask | The optional layer mask. |
| QueryTriggerInteraction | triggers | How the cast should handle hitting triggers. |

##### Returns

| Type | Description |
| --- | --- |
| System.Boolean | If the cast hit a collider or not. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSphereCast_SphereCast_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSphereCast_SphereCast_GameObject_System_Single_RaycastHit__System_Single_System_Int32_QueryTriggerInteraction_"></a>

#### SphereCast(GameObject, Single, out RaycastHit, Single, Int32, QueryTriggerInteraction)

Perform a SphereCast in the forward direction.

##### Declaration

```csharp
public static bool SphereCast(this GameObject position, float radius, out RaycastHit hit, float distance = 3.40282347E+38F, int mask = -5, QueryTriggerInteraction triggers = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| GameObject | position | The starting position of the cast which will be cast in its forward direction. |
| System.Single | radius | The radius of the cast. |
| RaycastHit | hit | The hit information from the cast. |
| System.Single | distance | The distance for the cast. |
| System.Int32 | mask | The optional layer mask. |
| QueryTriggerInteraction | triggers | How the cast should handle hitting triggers. |

##### Returns

| Type | Description |
| --- | --- |
| System.Boolean | If the cast hit a collider or not. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSphereCast_SphereCast_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSphereCast_SphereCast_GameObject_Transform_System_Single_RaycastHit__System_Single_System_Int32_QueryTriggerInteraction_"></a>

#### SphereCast(GameObject, Transform, Single, out RaycastHit, Single, Int32, QueryTriggerInteraction)

Perform a sphere cast.

##### Declaration

```csharp
public static bool SphereCast(this GameObject position, Transform direction, float radius, out RaycastHit hit, float distance = 3.40282347E+38F, int mask = -5, QueryTriggerInteraction triggers = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| GameObject | position | The starting position of the cast. |
| Transform | direction | The ending position of the cast. |
| System.Single | radius | The radius of the cast. |
| RaycastHit | hit | The hit information from the cast. |
| System.Single | distance | The distance for the cast. |
| System.Int32 | mask | The optional layer mask. |
| QueryTriggerInteraction | triggers | How the cast should handle hitting triggers. |

##### Returns

| Type | Description |
| --- | --- |
| System.Boolean | If the cast hit a collider or not. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSphereCast_SphereCast_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSphereCast_SphereCast_GameObject_Vector2_System_Single_RaycastHit__System_Single_System_Int32_QueryTriggerInteraction_"></a>

#### SphereCast(GameObject, Vector2, Single, out RaycastHit, Single, Int32, QueryTriggerInteraction)

Perform a sphere cast.

##### Declaration

```csharp
public static bool SphereCast(this GameObject position, Vector2 direction, float radius, out RaycastHit hit, float distance = 3.40282347E+38F, int mask = -5, QueryTriggerInteraction triggers = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| GameObject | position | The starting position of the cast. |
| Vector2 | direction | The ending position of the cast. |
| System.Single | radius | The radius of the cast. |
| RaycastHit | hit | The hit information from the cast. |
| System.Single | distance | The distance for the cast. |
| System.Int32 | mask | The optional layer mask. |
| QueryTriggerInteraction | triggers | How the cast should handle hitting triggers. |

##### Returns

| Type | Description |
| --- | --- |
| System.Boolean | If the cast hit a collider or not. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSphereCast_SphereCast_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSphereCast_SphereCast_GameObject_Vector3_System_Single_RaycastHit__System_Single_System_Int32_QueryTriggerInteraction_"></a>

#### SphereCast(GameObject, Vector3, Single, out RaycastHit, Single, Int32, QueryTriggerInteraction)

Perform a sphere cast.

##### Declaration

```csharp
public static bool SphereCast(this GameObject position, Vector3 direction, float radius, out RaycastHit hit, float distance = 3.40282347E+38F, int mask = -5, QueryTriggerInteraction triggers = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| GameObject | position | The starting position of the cast. |
| Vector3 | direction | The ending position of the cast. |
| System.Single | radius | The radius of the cast. |
| RaycastHit | hit | The hit information from the cast. |
| System.Single | distance | The distance for the cast. |
| System.Int32 | mask | The optional layer mask. |
| QueryTriggerInteraction | triggers | How the cast should handle hitting triggers. |

##### Returns

| Type | Description |
| --- | --- |
| System.Boolean | If the cast hit a collider or not. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSphereCast_SphereCast_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSphereCast_SphereCast_Transform_Component_System_Single_RaycastHit__System_Single_System_Int32_QueryTriggerInteraction_"></a>

#### SphereCast(Transform, Component, Single, out RaycastHit, Single, Int32, QueryTriggerInteraction)

Perform a sphere cast.

##### Declaration

```csharp
public static bool SphereCast(this Transform position, Component direction, float radius, out RaycastHit hit, float distance = 3.40282347E+38F, int mask = -5, QueryTriggerInteraction triggers = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Transform | position | The starting position of the cast. |
| Component | direction | The ending position of the cast. |
| System.Single | radius | The radius of the cast. |
| RaycastHit | hit | The hit information from the cast. |
| System.Single | distance | The distance for the cast. |
| System.Int32 | mask | The optional layer mask. |
| QueryTriggerInteraction | triggers | How the cast should handle hitting triggers. |

##### Returns

| Type | Description |
| --- | --- |
| System.Boolean | If the cast hit a collider or not. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSphereCast_SphereCast_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSphereCast_SphereCast_Transform_GameObject_System_Single_RaycastHit__System_Single_System_Int32_QueryTriggerInteraction_"></a>

#### SphereCast(Transform, GameObject, Single, out RaycastHit, Single, Int32, QueryTriggerInteraction)

Perform a sphere cast.

##### Declaration

```csharp
public static bool SphereCast(this Transform position, GameObject direction, float radius, out RaycastHit hit, float distance = 3.40282347E+38F, int mask = -5, QueryTriggerInteraction triggers = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Transform | position | The starting position of the cast. |
| GameObject | direction | The ending position of the cast. |
| System.Single | radius | The radius of the cast. |
| RaycastHit | hit | The hit information from the cast. |
| System.Single | distance | The distance for the cast. |
| System.Int32 | mask | The optional layer mask. |
| QueryTriggerInteraction | triggers | How the cast should handle hitting triggers. |

##### Returns

| Type | Description |
| --- | --- |
| System.Boolean | If the cast hit a collider or not. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSphereCast_SphereCast_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSphereCast_SphereCast_Transform_System_Single_RaycastHit__System_Single_System_Int32_QueryTriggerInteraction_"></a>

#### SphereCast(Transform, Single, out RaycastHit, Single, Int32, QueryTriggerInteraction)

Perform a SphereCast in the forward direction.

##### Declaration

```csharp
public static bool SphereCast(this Transform position, float radius, out RaycastHit hit, float distance = 3.40282347E+38F, int mask = -5, QueryTriggerInteraction triggers = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Transform | position | The starting position of the cast which will be cast in its forward direction. |
| System.Single | radius | The radius of the cast. |
| RaycastHit | hit | The hit information from the cast. |
| System.Single | distance | The distance for the cast. |
| System.Int32 | mask | The optional layer mask. |
| QueryTriggerInteraction | triggers | How the cast should handle hitting triggers. |

##### Returns

| Type | Description |
| --- | --- |
| System.Boolean | If the cast hit a collider or not. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSphereCast_SphereCast_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSphereCast_SphereCast_Transform_Transform_System_Single_RaycastHit__System_Single_System_Int32_QueryTriggerInteraction_"></a>

#### SphereCast(Transform, Transform, Single, out RaycastHit, Single, Int32, QueryTriggerInteraction)

Perform a sphere cast.

##### Declaration

```csharp
public static bool SphereCast(this Transform position, Transform direction, float radius, out RaycastHit hit, float distance = 3.40282347E+38F, int mask = -5, QueryTriggerInteraction triggers = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Transform | position | The starting position of the cast. |
| Transform | direction | The ending position of the cast. |
| System.Single | radius | The radius of the cast. |
| RaycastHit | hit | The hit information from the cast. |
| System.Single | distance | The distance for the cast. |
| System.Int32 | mask | The optional layer mask. |
| QueryTriggerInteraction | triggers | How the cast should handle hitting triggers. |

##### Returns

| Type | Description |
| --- | --- |
| System.Boolean | If the cast hit a collider or not. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSphereCast_SphereCast_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSphereCast_SphereCast_Transform_Vector2_System_Single_RaycastHit__System_Single_System_Int32_QueryTriggerInteraction_"></a>

#### SphereCast(Transform, Vector2, Single, out RaycastHit, Single, Int32, QueryTriggerInteraction)

Perform a sphere cast.

##### Declaration

```csharp
public static bool SphereCast(this Transform position, Vector2 direction, float radius, out RaycastHit hit, float distance = 3.40282347E+38F, int mask = -5, QueryTriggerInteraction triggers = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Transform | position | The starting position of the cast. |
| Vector2 | direction | The ending position of the cast. |
| System.Single | radius | The radius of the cast. |
| RaycastHit | hit | The hit information from the cast. |
| System.Single | distance | The distance for the cast. |
| System.Int32 | mask | The optional layer mask. |
| QueryTriggerInteraction | triggers | How the cast should handle hitting triggers. |

##### Returns

| Type | Description |
| --- | --- |
| System.Boolean | If the cast hit a collider or not. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSphereCast_SphereCast_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSphereCast_SphereCast_Transform_Vector3_System_Single_RaycastHit__System_Single_System_Int32_QueryTriggerInteraction_"></a>

#### SphereCast(Transform, Vector3, Single, out RaycastHit, Single, Int32, QueryTriggerInteraction)

Perform a sphere cast.

##### Declaration

```csharp
public static bool SphereCast(this Transform position, Vector3 direction, float radius, out RaycastHit hit, float distance = 3.40282347E+38F, int mask = -5, QueryTriggerInteraction triggers = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Transform | position | The starting position of the cast. |
| Vector3 | direction | The ending position of the cast. |
| System.Single | radius | The radius of the cast. |
| RaycastHit | hit | The hit information from the cast. |
| System.Single | distance | The distance for the cast. |
| System.Int32 | mask | The optional layer mask. |
| QueryTriggerInteraction | triggers | How the cast should handle hitting triggers. |

##### Returns

| Type | Description |
| --- | --- |
| System.Boolean | If the cast hit a collider or not. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSphereCast_SphereCast_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSphereCast_SphereCast_Vector2_Component_System_Single_RaycastHit__System_Single_System_Int32_QueryTriggerInteraction_"></a>

#### SphereCast(Vector2, Component, Single, out RaycastHit, Single, Int32, QueryTriggerInteraction)

Perform a sphere cast.

##### Declaration

```csharp
public static bool SphereCast(this Vector2 position, Component direction, float radius, out RaycastHit hit, float distance = 3.40282347E+38F, int mask = -5, QueryTriggerInteraction triggers = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector2 | position | The starting position of the cast. |
| Component | direction | The ending position of the cast. |
| System.Single | radius | The radius of the cast. |
| RaycastHit | hit | The hit information from the cast. |
| System.Single | distance | The distance for the cast. |
| System.Int32 | mask | The optional layer mask. |
| QueryTriggerInteraction | triggers | How the cast should handle hitting triggers. |

##### Returns

| Type | Description |
| --- | --- |
| System.Boolean | If the cast hit a collider or not. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSphereCast_SphereCast_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSphereCast_SphereCast_Vector2_GameObject_System_Single_RaycastHit__System_Single_System_Int32_QueryTriggerInteraction_"></a>

#### SphereCast(Vector2, GameObject, Single, out RaycastHit, Single, Int32, QueryTriggerInteraction)

Perform a sphere cast.

##### Declaration

```csharp
public static bool SphereCast(this Vector2 position, GameObject direction, float radius, out RaycastHit hit, float distance = 3.40282347E+38F, int mask = -5, QueryTriggerInteraction triggers = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector2 | position | The starting position of the cast. |
| GameObject | direction | The ending position of the cast. |
| System.Single | radius | The radius of the cast. |
| RaycastHit | hit | The hit information from the cast. |
| System.Single | distance | The distance for the cast. |
| System.Int32 | mask | The optional layer mask. |
| QueryTriggerInteraction | triggers | How the cast should handle hitting triggers. |

##### Returns

| Type | Description |
| --- | --- |
| System.Boolean | If the cast hit a collider or not. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSphereCast_SphereCast_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSphereCast_SphereCast_Vector2_Transform_System_Single_RaycastHit__System_Single_System_Int32_QueryTriggerInteraction_"></a>

#### SphereCast(Vector2, Transform, Single, out RaycastHit, Single, Int32, QueryTriggerInteraction)

Perform a sphere cast.

##### Declaration

```csharp
public static bool SphereCast(this Vector2 position, Transform direction, float radius, out RaycastHit hit, float distance = 3.40282347E+38F, int mask = -5, QueryTriggerInteraction triggers = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector2 | position | The starting position of the cast. |
| Transform | direction | The ending position of the cast. |
| System.Single | radius | The radius of the cast. |
| RaycastHit | hit | The hit information from the cast. |
| System.Single | distance | The distance for the cast. |
| System.Int32 | mask | The optional layer mask. |
| QueryTriggerInteraction | triggers | How the cast should handle hitting triggers. |

##### Returns

| Type | Description |
| --- | --- |
| System.Boolean | If the cast hit a collider or not. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSphereCast_SphereCast_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSphereCast_SphereCast_Vector2_Vector2_System_Single_RaycastHit__System_Single_System_Int32_QueryTriggerInteraction_"></a>

#### SphereCast(Vector2, Vector2, Single, out RaycastHit, Single, Int32, QueryTriggerInteraction)

Perform a sphere cast.

##### Declaration

```csharp
public static bool SphereCast(this Vector2 position, Vector2 direction, float radius, out RaycastHit hit, float distance = 3.40282347E+38F, int mask = -5, QueryTriggerInteraction triggers = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector2 | position | The starting position of the cast. |
| Vector2 | direction | The ending position of the cast. |
| System.Single | radius | The radius of the cast. |
| RaycastHit | hit | The hit information from the cast. |
| System.Single | distance | The distance for the cast. |
| System.Int32 | mask | The optional layer mask. |
| QueryTriggerInteraction | triggers | How the cast should handle hitting triggers. |

##### Returns

| Type | Description |
| --- | --- |
| System.Boolean | If the cast hit a collider or not. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSphereCast_SphereCast_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSphereCast_SphereCast_Vector2_Vector3_System_Single_RaycastHit__System_Single_System_Int32_QueryTriggerInteraction_"></a>

#### SphereCast(Vector2, Vector3, Single, out RaycastHit, Single, Int32, QueryTriggerInteraction)

Perform a sphere cast.

##### Declaration

```csharp
public static bool SphereCast(this Vector2 position, Vector3 direction, float radius, out RaycastHit hit, float distance = 3.40282347E+38F, int mask = -5, QueryTriggerInteraction triggers = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector2 | position | The starting position of the cast. |
| Vector3 | direction | The ending position of the cast. |
| System.Single | radius | The radius of the cast. |
| RaycastHit | hit | The hit information from the cast. |
| System.Single | distance | The distance for the cast. |
| System.Int32 | mask | The optional layer mask. |
| QueryTriggerInteraction | triggers | How the cast should handle hitting triggers. |

##### Returns

| Type | Description |
| --- | --- |
| System.Boolean | If the cast hit a collider or not. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSphereCast_SphereCast_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSphereCast_SphereCast_Vector3_Component_System_Single_RaycastHit__System_Single_System_Int32_QueryTriggerInteraction_"></a>

#### SphereCast(Vector3, Component, Single, out RaycastHit, Single, Int32, QueryTriggerInteraction)

Perform a sphere cast.

##### Declaration

```csharp
public static bool SphereCast(this Vector3 position, Component direction, float radius, out RaycastHit hit, float distance = 3.40282347E+38F, int mask = -5, QueryTriggerInteraction triggers = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector3 | position | The starting position of the cast. |
| Component | direction | The ending position of the cast. |
| System.Single | radius | The radius of the cast. |
| RaycastHit | hit | The hit information from the cast. |
| System.Single | distance | The distance for the cast. |
| System.Int32 | mask | The optional layer mask. |
| QueryTriggerInteraction | triggers | How the cast should handle hitting triggers. |

##### Returns

| Type | Description |
| --- | --- |
| System.Boolean | If the cast hit a collider or not. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSphereCast_SphereCast_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSphereCast_SphereCast_Vector3_GameObject_System_Single_RaycastHit__System_Single_System_Int32_QueryTriggerInteraction_"></a>

#### SphereCast(Vector3, GameObject, Single, out RaycastHit, Single, Int32, QueryTriggerInteraction)

Perform a sphere cast.

##### Declaration

```csharp
public static bool SphereCast(this Vector3 position, GameObject direction, float radius, out RaycastHit hit, float distance = 3.40282347E+38F, int mask = -5, QueryTriggerInteraction triggers = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector3 | position | The starting position of the cast. |
| GameObject | direction | The ending position of the cast. |
| System.Single | radius | The radius of the cast. |
| RaycastHit | hit | The hit information from the cast. |
| System.Single | distance | The distance for the cast. |
| System.Int32 | mask | The optional layer mask. |
| QueryTriggerInteraction | triggers | How the cast should handle hitting triggers. |

##### Returns

| Type | Description |
| --- | --- |
| System.Boolean | If the cast hit a collider or not. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSphereCast_SphereCast_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSphereCast_SphereCast_Vector3_Transform_System_Single_RaycastHit__System_Single_System_Int32_QueryTriggerInteraction_"></a>

#### SphereCast(Vector3, Transform, Single, out RaycastHit, Single, Int32, QueryTriggerInteraction)

Perform a sphere cast.

##### Declaration

```csharp
public static bool SphereCast(this Vector3 position, Transform direction, float radius, out RaycastHit hit, float distance = 3.40282347E+38F, int mask = -5, QueryTriggerInteraction triggers = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector3 | position | The starting position of the cast. |
| Transform | direction | The ending position of the cast. |
| System.Single | radius | The radius of the cast. |
| RaycastHit | hit | The hit information from the cast. |
| System.Single | distance | The distance for the cast. |
| System.Int32 | mask | The optional layer mask. |
| QueryTriggerInteraction | triggers | How the cast should handle hitting triggers. |

##### Returns

| Type | Description |
| --- | --- |
| System.Boolean | If the cast hit a collider or not. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSphereCast_SphereCast_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSphereCast_SphereCast_Vector3_Vector2_System_Single_RaycastHit__System_Single_System_Int32_QueryTriggerInteraction_"></a>

#### SphereCast(Vector3, Vector2, Single, out RaycastHit, Single, Int32, QueryTriggerInteraction)

Perform a sphere cast.

##### Declaration

```csharp
public static bool SphereCast(this Vector3 position, Vector2 direction, float radius, out RaycastHit hit, float distance = 3.40282347E+38F, int mask = -5, QueryTriggerInteraction triggers = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector3 | position | The starting position of the cast. |
| Vector2 | direction | The ending position of the cast. |
| System.Single | radius | The radius of the cast. |
| RaycastHit | hit | The hit information from the cast. |
| System.Single | distance | The distance for the cast. |
| System.Int32 | mask | The optional layer mask. |
| QueryTriggerInteraction | triggers | How the cast should handle hitting triggers. |

##### Returns

| Type | Description |
| --- | --- |
| System.Boolean | If the cast hit a collider or not. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSphereCast_SphereCast_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSphereCast_SphereCast_Vector3_Vector3_System_Single_RaycastHit__System_Single_System_Int32_QueryTriggerInteraction_"></a>

#### SphereCast(Vector3, Vector3, Single, out RaycastHit, Single, Int32, QueryTriggerInteraction)

Perform a sphere cast.

##### Declaration

```csharp
public static bool SphereCast(this Vector3 position, Vector3 direction, float radius, out RaycastHit hit, float distance = 3.40282347E+38F, int mask = -5, QueryTriggerInteraction triggers = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector3 | position | The starting position of the cast. |
| Vector3 | direction | The ending position of the cast. |
| System.Single | radius | The radius of the cast. |
| RaycastHit | hit | The hit information from the cast. |
| System.Single | distance | The distance for the cast. |
| System.Int32 | mask | The optional layer mask. |
| QueryTriggerInteraction | triggers | How the cast should handle hitting triggers. |

##### Returns

| Type | Description |
| --- | --- |
| System.Boolean | If the cast hit a collider or not. |