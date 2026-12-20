<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsHasSight"></a>

# Class KaijuAgentsHasSight

Extension methods to see if there is a direct line of sight between two positions across all axes. Any [Vector2](https://docs.unity.com/en-us/engine/latest/script-reference/unityengine/vector2 "Vector2") values will be expanded via the [Expand(Vector2)](KaijuSolutions.Agents.Extensions.KaijuAgentsExpand.md#KaijuSolutions_Agents_Extensions_KaijuAgentsExpand_Expand_Vector2_ "KaijuAgentsExpand.Expand(Vector2);") method.

##### Inheritance

System.Object

KaijuAgentsHasSight

###### **Namespace**: [KaijuSolutions.Agents.Extensions](KaijuSolutions.Agents.Extensions.md "KaijuSolutions.Agents.Extensions")

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsHasSight_syntax"></a>

##### Syntax

```csharp
public static class KaijuAgentsHasSight
```

<a id="methods"></a>

### Methods

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsHasSight_HasSight_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsHasSight_HasSight_Component_Component_RaycastHit__System_Int32_QueryTriggerInteraction_"></a>

#### HasSight(Component, Component, out RaycastHit, Int32, QueryTriggerInteraction)

If there is a direct line of sight from a starting position to an end position, or the hit during the line of sight check was the target.

##### Declaration

```csharp
public static bool HasSight(this Component position, Component target, out RaycastHit hit, int mask = -5, QueryTriggerInteraction triggers = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Component | position | The starting position of the line of sight. |
| Component | target | The ending position of the line of sight. |
| RaycastHit | hit | The hit information from the line of sight check. |
| System.Int32 | mask | The optional layer mask. |
| QueryTriggerInteraction | triggers | How the check should handle hitting triggers. |

##### Returns

| Type | Description |
| --- | --- |
| System.Boolean | If there is a direct line of sight from a starting position to an end position, or the hit during the line of sight check was the target. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsHasSight_HasSight_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsHasSight_HasSight_Component_Component_RaycastHit__System_Single_System_Int32_QueryTriggerInteraction_"></a>

#### HasSight(Component, Component, out RaycastHit, Single, Int32, QueryTriggerInteraction)

If there is a direct line of sight with a given radius from a starting position to an end position, or the hit during the line of sight check was the target.

##### Declaration

```csharp
public static bool HasSight(this Component position, Component target, out RaycastHit hit, float radius, int mask = -5, QueryTriggerInteraction triggers = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Component | position | The starting position of the line of sight. |
| Component | target | The ending position of the line of sight. |
| RaycastHit | hit | The hit information from the line of sight check. |
| System.Single | radius | How wide of a sphere to cast. |
| System.Int32 | mask | The optional layer mask. |
| QueryTriggerInteraction | triggers | How the check should handle hitting triggers. |

##### Returns

| Type | Description |
| --- | --- |
| System.Boolean | If there is a direct line of sight with a given radius from a starting position to an end position, or the hit during the line of sight check was the target. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsHasSight_HasSight_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsHasSight_HasSight_Component_GameObject_RaycastHit__System_Int32_QueryTriggerInteraction_"></a>

#### HasSight(Component, GameObject, out RaycastHit, Int32, QueryTriggerInteraction)

If there is a direct line of sight from a starting position to an end position, or the hit during the line of sight check was the target.

##### Declaration

```csharp
public static bool HasSight(this Component position, GameObject target, out RaycastHit hit, int mask = -5, QueryTriggerInteraction triggers = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Component | position | The starting position of the line of sight. |
| GameObject | target | The ending position of the line of sight. |
| RaycastHit | hit | The hit information from the line of sight check. |
| System.Int32 | mask | The optional layer mask. |
| QueryTriggerInteraction | triggers | How the check should handle hitting triggers. |

##### Returns

| Type | Description |
| --- | --- |
| System.Boolean | If there is a direct line of sight from a starting position to an end position, or the hit during the line of sight check was the target. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsHasSight_HasSight_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsHasSight_HasSight_Component_GameObject_RaycastHit__System_Single_System_Int32_QueryTriggerInteraction_"></a>

#### HasSight(Component, GameObject, out RaycastHit, Single, Int32, QueryTriggerInteraction)

If there is a direct line of sight with a given radius from a starting position to an end position, or the hit during the line of sight check was the target.

##### Declaration

```csharp
public static bool HasSight(this Component position, GameObject target, out RaycastHit hit, float radius, int mask = -5, QueryTriggerInteraction triggers = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Component | position | The starting position of the line of sight. |
| GameObject | target | The ending position of the line of sight. |
| RaycastHit | hit | The hit information from the line of sight check. |
| System.Single | radius | How wide of a sphere to cast. |
| System.Int32 | mask | The optional layer mask. |
| QueryTriggerInteraction | triggers | How the check should handle hitting triggers. |

##### Returns

| Type | Description |
| --- | --- |
| System.Boolean | If there is a direct line of sight with a given radius from a starting position to an end position, or the hit during the line of sight check was the target. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsHasSight_HasSight_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsHasSight_HasSight_Component_Transform_RaycastHit__System_Int32_QueryTriggerInteraction_"></a>

#### HasSight(Component, Transform, out RaycastHit, Int32, QueryTriggerInteraction)

If there is a direct line of sight from a starting position to an end position, or the hit during the line of sight check was the target.

##### Declaration

```csharp
public static bool HasSight(this Component position, Transform target, out RaycastHit hit, int mask = -5, QueryTriggerInteraction triggers = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Component | position | The starting position of the line of sight. |
| Transform | target | The ending position of the line of sight. |
| RaycastHit | hit | The hit information from the line of sight check. |
| System.Int32 | mask | The optional layer mask. |
| QueryTriggerInteraction | triggers | How the check should handle hitting triggers. |

##### Returns

| Type | Description |
| --- | --- |
| System.Boolean | If there is a direct line of sight from a starting position to an end position, or the hit during the line of sight check was the target. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsHasSight_HasSight_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsHasSight_HasSight_Component_Transform_RaycastHit__System_Single_System_Int32_QueryTriggerInteraction_"></a>

#### HasSight(Component, Transform, out RaycastHit, Single, Int32, QueryTriggerInteraction)

If there is a direct line of sight with a given radius from a starting position to an end position, or the hit during the line of sight check was the target.

##### Declaration

```csharp
public static bool HasSight(this Component position, Transform target, out RaycastHit hit, float radius, int mask = -5, QueryTriggerInteraction triggers = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Component | position | The starting position of the line of sight. |
| Transform | target | The ending position of the line of sight. |
| RaycastHit | hit | The hit information from the line of sight check. |
| System.Single | radius | How wide of a sphere to cast. |
| System.Int32 | mask | The optional layer mask. |
| QueryTriggerInteraction | triggers | How the check should handle hitting triggers. |

##### Returns

| Type | Description |
| --- | --- |
| System.Boolean | If there is a direct line of sight with a given radius from a starting position to an end position, or the hit during the line of sight check was the target. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsHasSight_HasSight_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsHasSight_HasSight_Component_Vector2_RaycastHit__System_Int32_QueryTriggerInteraction_"></a>

#### HasSight(Component, Vector2, out RaycastHit, Int32, QueryTriggerInteraction)

If there is a direct line of sight from a starting position to an end position.

##### Declaration

```csharp
public static bool HasSight(this Component position, Vector2 target, out RaycastHit hit, int mask = -5, QueryTriggerInteraction triggers = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Component | position | The starting position of the line of sight. |
| Vector2 | target | The ending position of the line of sight. |
| RaycastHit | hit | The hit information from the line of sight check. |
| System.Int32 | mask | The optional layer mask. |
| QueryTriggerInteraction | triggers | How the check should handle hitting triggers. |

##### Returns

| Type | Description |
| --- | --- |
| System.Boolean | If there is a direct line of sight from a starting position to an end position. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsHasSight_HasSight_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsHasSight_HasSight_Component_Vector2_RaycastHit__System_Single_System_Int32_QueryTriggerInteraction_"></a>

#### HasSight(Component, Vector2, out RaycastHit, Single, Int32, QueryTriggerInteraction)

If there is a direct line of sight with a given radius from a starting position to an end position.

##### Declaration

```csharp
public static bool HasSight(this Component position, Vector2 target, out RaycastHit hit, float radius, int mask = -5, QueryTriggerInteraction triggers = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Component | position | The starting position of the line of sight. |
| Vector2 | target | The ending position of the line of sight. |
| RaycastHit | hit | The hit information from the line of sight check. |
| System.Single | radius | How wide of a sphere to cast. |
| System.Int32 | mask | The optional layer mask. |
| QueryTriggerInteraction | triggers | How the check should handle hitting triggers. |

##### Returns

| Type | Description |
| --- | --- |
| System.Boolean | If there is a direct line of sight with a given radius from a starting position to an end position. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsHasSight_HasSight_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsHasSight_HasSight_Component_Vector3_RaycastHit__System_Int32_QueryTriggerInteraction_"></a>

#### HasSight(Component, Vector3, out RaycastHit, Int32, QueryTriggerInteraction)

If there is a direct line of sight from a starting position to an end position.

##### Declaration

```csharp
public static bool HasSight(this Component position, Vector3 target, out RaycastHit hit, int mask = -5, QueryTriggerInteraction triggers = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Component | position | The starting position of the line of sight. |
| Vector3 | target | The ending position of the line of sight. |
| RaycastHit | hit | The hit information from the line of sight check. |
| System.Int32 | mask | The optional layer mask. |
| QueryTriggerInteraction | triggers | How the check should handle hitting triggers. |

##### Returns

| Type | Description |
| --- | --- |
| System.Boolean | If there is a direct line of sight from a starting position to an end position. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsHasSight_HasSight_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsHasSight_HasSight_Component_Vector3_RaycastHit__System_Single_System_Int32_QueryTriggerInteraction_"></a>

#### HasSight(Component, Vector3, out RaycastHit, Single, Int32, QueryTriggerInteraction)

If there is a direct line of sight with a given radius from a starting position to an end position.

##### Declaration

```csharp
public static bool HasSight(this Component position, Vector3 target, out RaycastHit hit, float radius, int mask = -5, QueryTriggerInteraction triggers = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Component | position | The starting position of the line of sight. |
| Vector3 | target | The ending position of the line of sight. |
| RaycastHit | hit | The hit information from the line of sight check. |
| System.Single | radius | How wide of a sphere to cast. |
| System.Int32 | mask | The optional layer mask. |
| QueryTriggerInteraction | triggers | How the check should handle hitting triggers. |

##### Returns

| Type | Description |
| --- | --- |
| System.Boolean | If there is a direct line of sight with a given radius from a starting position to an end position. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsHasSight_HasSight_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsHasSight_HasSight_GameObject_Component_RaycastHit__System_Int32_QueryTriggerInteraction_"></a>

#### HasSight(GameObject, Component, out RaycastHit, Int32, QueryTriggerInteraction)

If there is a direct line of sight from a starting position to an end position, or the hit during the line of sight check was the target.

##### Declaration

```csharp
public static bool HasSight(this GameObject position, Component target, out RaycastHit hit, int mask = -5, QueryTriggerInteraction triggers = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| GameObject | position | The starting position of the line of sight. |
| Component | target | The ending position of the line of sight. |
| RaycastHit | hit | The hit information from the line of sight check. |
| System.Int32 | mask | The optional layer mask. |
| QueryTriggerInteraction | triggers | How the check should handle hitting triggers. |

##### Returns

| Type | Description |
| --- | --- |
| System.Boolean | If there is a direct line of sight from a starting position to an end position, or the hit during the line of sight check was the target. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsHasSight_HasSight_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsHasSight_HasSight_GameObject_Component_RaycastHit__System_Single_System_Int32_QueryTriggerInteraction_"></a>

#### HasSight(GameObject, Component, out RaycastHit, Single, Int32, QueryTriggerInteraction)

If there is a direct line of sight with a given radius from a starting position to an end position, or the hit during the line of sight check was the target.

##### Declaration

```csharp
public static bool HasSight(this GameObject position, Component target, out RaycastHit hit, float radius, int mask = -5, QueryTriggerInteraction triggers = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| GameObject | position | The starting position of the line of sight. |
| Component | target | The ending position of the line of sight. |
| RaycastHit | hit | The hit information from the line of sight check. |
| System.Single | radius | How wide of a sphere to cast. |
| System.Int32 | mask | The optional layer mask. |
| QueryTriggerInteraction | triggers | How the check should handle hitting triggers. |

##### Returns

| Type | Description |
| --- | --- |
| System.Boolean | If there is a direct line of sight with a given radius from a starting position to an end position, or the hit during the line of sight check was the target. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsHasSight_HasSight_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsHasSight_HasSight_GameObject_GameObject_RaycastHit__System_Int32_QueryTriggerInteraction_"></a>

#### HasSight(GameObject, GameObject, out RaycastHit, Int32, QueryTriggerInteraction)

If there is a direct line of sight from a starting position to an end position, or the hit during the line of sight check was the target.

##### Declaration

```csharp
public static bool HasSight(this GameObject position, GameObject target, out RaycastHit hit, int mask = -5, QueryTriggerInteraction triggers = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| GameObject | position | The starting position of the line of sight. |
| GameObject | target | The ending position of the line of sight. |
| RaycastHit | hit | The hit information from the line of sight check. |
| System.Int32 | mask | The optional layer mask. |
| QueryTriggerInteraction | triggers | How the check should handle hitting triggers. |

##### Returns

| Type | Description |
| --- | --- |
| System.Boolean | If there is a direct line of sight from a starting position to an end position, or the hit during the line of sight check was the target. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsHasSight_HasSight_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsHasSight_HasSight_GameObject_GameObject_RaycastHit__System_Single_System_Int32_QueryTriggerInteraction_"></a>

#### HasSight(GameObject, GameObject, out RaycastHit, Single, Int32, QueryTriggerInteraction)

If there is a direct line of sight with a given radius from a starting position to an end position, or the hit during the line of sight check was the target.

##### Declaration

```csharp
public static bool HasSight(this GameObject position, GameObject target, out RaycastHit hit, float radius, int mask = -5, QueryTriggerInteraction triggers = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| GameObject | position | The starting position of the line of sight. |
| GameObject | target | The ending position of the line of sight. |
| RaycastHit | hit | The hit information from the line of sight check. |
| System.Single | radius | How wide of a sphere to cast. |
| System.Int32 | mask | The optional layer mask. |
| QueryTriggerInteraction | triggers | How the check should handle hitting triggers. |

##### Returns

| Type | Description |
| --- | --- |
| System.Boolean | If there is a direct line of sight with a given radius from a starting position to an end position, or the hit during the line of sight check was the target. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsHasSight_HasSight_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsHasSight_HasSight_GameObject_Transform_RaycastHit__System_Int32_QueryTriggerInteraction_"></a>

#### HasSight(GameObject, Transform, out RaycastHit, Int32, QueryTriggerInteraction)

If there is a direct line of sight from a starting position to an end position, or the hit during the line of sight check was the target.

##### Declaration

```csharp
public static bool HasSight(this GameObject position, Transform target, out RaycastHit hit, int mask = -5, QueryTriggerInteraction triggers = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| GameObject | position | The starting position of the line of sight. |
| Transform | target | The ending position of the line of sight. |
| RaycastHit | hit | The hit information from the line of sight check. |
| System.Int32 | mask | The optional layer mask. |
| QueryTriggerInteraction | triggers | How the check should handle hitting triggers. |

##### Returns

| Type | Description |
| --- | --- |
| System.Boolean | If there is a direct line of sight from a starting position to an end position, or the hit during the line of sight check was the target. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsHasSight_HasSight_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsHasSight_HasSight_GameObject_Transform_RaycastHit__System_Single_System_Int32_QueryTriggerInteraction_"></a>

#### HasSight(GameObject, Transform, out RaycastHit, Single, Int32, QueryTriggerInteraction)

If there is a direct line of sight with a given radius from a starting position to an end position, or the hit during the line of sight check was the target.

##### Declaration

```csharp
public static bool HasSight(this GameObject position, Transform target, out RaycastHit hit, float radius, int mask = -5, QueryTriggerInteraction triggers = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| GameObject | position | The starting position of the line of sight. |
| Transform | target | The ending position of the line of sight. |
| RaycastHit | hit | The hit information from the line of sight check. |
| System.Single | radius | How wide of a sphere to cast. |
| System.Int32 | mask | The optional layer mask. |
| QueryTriggerInteraction | triggers | How the check should handle hitting triggers. |

##### Returns

| Type | Description |
| --- | --- |
| System.Boolean | If there is a direct line of sight with a given radius from a starting position to an end position, or the hit during the line of sight check was the target. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsHasSight_HasSight_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsHasSight_HasSight_GameObject_Vector2_RaycastHit__System_Int32_QueryTriggerInteraction_"></a>

#### HasSight(GameObject, Vector2, out RaycastHit, Int32, QueryTriggerInteraction)

If there is a direct line of sight from a starting position to an end position.

##### Declaration

```csharp
public static bool HasSight(this GameObject position, Vector2 target, out RaycastHit hit, int mask = -5, QueryTriggerInteraction triggers = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| GameObject | position | The starting position of the line of sight. |
| Vector2 | target | The ending position of the line of sight. |
| RaycastHit | hit | The hit information from the line of sight check. |
| System.Int32 | mask | The optional layer mask. |
| QueryTriggerInteraction | triggers | How the check should handle hitting triggers. |

##### Returns

| Type | Description |
| --- | --- |
| System.Boolean | If there is a direct line of sight from a starting position to an end position. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsHasSight_HasSight_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsHasSight_HasSight_GameObject_Vector2_RaycastHit__System_Single_System_Int32_QueryTriggerInteraction_"></a>

#### HasSight(GameObject, Vector2, out RaycastHit, Single, Int32, QueryTriggerInteraction)

If there is a direct line of sight with a given radius from a starting position to an end position.

##### Declaration

```csharp
public static bool HasSight(this GameObject position, Vector2 target, out RaycastHit hit, float radius, int mask = -5, QueryTriggerInteraction triggers = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| GameObject | position | The starting position of the line of sight. |
| Vector2 | target | The ending position of the line of sight. |
| RaycastHit | hit | The hit information from the line of sight check. |
| System.Single | radius | How wide of a sphere to cast. |
| System.Int32 | mask | The optional layer mask. |
| QueryTriggerInteraction | triggers | How the check should handle hitting triggers. |

##### Returns

| Type | Description |
| --- | --- |
| System.Boolean | If there is a direct line of sight with a given radius from a starting position to an end position. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsHasSight_HasSight_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsHasSight_HasSight_GameObject_Vector3_RaycastHit__System_Int32_QueryTriggerInteraction_"></a>

#### HasSight(GameObject, Vector3, out RaycastHit, Int32, QueryTriggerInteraction)

If there is a direct line of sight from a starting position to an end position.

##### Declaration

```csharp
public static bool HasSight(this GameObject position, Vector3 target, out RaycastHit hit, int mask = -5, QueryTriggerInteraction triggers = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| GameObject | position | The starting position of the line of sight. |
| Vector3 | target | The ending position of the line of sight. |
| RaycastHit | hit | The hit information from the line of sight check. |
| System.Int32 | mask | The optional layer mask. |
| QueryTriggerInteraction | triggers | How the check should handle hitting triggers. |

##### Returns

| Type | Description |
| --- | --- |
| System.Boolean | If there is a direct line of sight from a starting position to an end position. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsHasSight_HasSight_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsHasSight_HasSight_GameObject_Vector3_RaycastHit__System_Single_System_Int32_QueryTriggerInteraction_"></a>

#### HasSight(GameObject, Vector3, out RaycastHit, Single, Int32, QueryTriggerInteraction)

If there is a direct line of sight with a given radius from a starting position to an end position.

##### Declaration

```csharp
public static bool HasSight(this GameObject position, Vector3 target, out RaycastHit hit, float radius, int mask = -5, QueryTriggerInteraction triggers = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| GameObject | position | The starting position of the line of sight. |
| Vector3 | target | The ending position of the line of sight. |
| RaycastHit | hit | The hit information from the line of sight check. |
| System.Single | radius | How wide of a sphere to cast. |
| System.Int32 | mask | The optional layer mask. |
| QueryTriggerInteraction | triggers | How the check should handle hitting triggers. |

##### Returns

| Type | Description |
| --- | --- |
| System.Boolean | If there is a direct line of sight with a given radius from a starting position to an end position. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsHasSight_HasSight_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsHasSight_HasSight_Transform_Component_RaycastHit__System_Int32_QueryTriggerInteraction_"></a>

#### HasSight(Transform, Component, out RaycastHit, Int32, QueryTriggerInteraction)

If there is a direct line of sight from a starting position to an end position, or the hit during the line of sight check was the target.

##### Declaration

```csharp
public static bool HasSight(this Transform position, Component target, out RaycastHit hit, int mask = -5, QueryTriggerInteraction triggers = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Transform | position | The starting position of the line of sight. |
| Component | target | The ending position of the line of sight. |
| RaycastHit | hit | The hit information from the line of sight check. |
| System.Int32 | mask | The optional layer mask. |
| QueryTriggerInteraction | triggers | How the check should handle hitting triggers. |

##### Returns

| Type | Description |
| --- | --- |
| System.Boolean | If there is a direct line of sight from a starting position to an end position, or the hit during the line of sight check was the target. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsHasSight_HasSight_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsHasSight_HasSight_Transform_Component_RaycastHit__System_Single_System_Int32_QueryTriggerInteraction_"></a>

#### HasSight(Transform, Component, out RaycastHit, Single, Int32, QueryTriggerInteraction)

If there is a direct line of sight with a given radius from a starting position to an end position, or the hit during the line of sight check was the target.

##### Declaration

```csharp
public static bool HasSight(this Transform position, Component target, out RaycastHit hit, float radius, int mask = -5, QueryTriggerInteraction triggers = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Transform | position | The starting position of the line of sight. |
| Component | target | The ending position of the line of sight. |
| RaycastHit | hit | The hit information from the line of sight check. |
| System.Single | radius | How wide of a sphere to cast. |
| System.Int32 | mask | The optional layer mask. |
| QueryTriggerInteraction | triggers | How the check should handle hitting triggers. |

##### Returns

| Type | Description |
| --- | --- |
| System.Boolean | If there is a direct line of sight with a given radius from a starting position to an end position, or the hit during the line of sight check was the target. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsHasSight_HasSight_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsHasSight_HasSight_Transform_GameObject_RaycastHit__System_Int32_QueryTriggerInteraction_"></a>

#### HasSight(Transform, GameObject, out RaycastHit, Int32, QueryTriggerInteraction)

If there is a direct line of sight from a starting position to an end position, or the hit during the line of sight check was the target.

##### Declaration

```csharp
public static bool HasSight(this Transform position, GameObject target, out RaycastHit hit, int mask = -5, QueryTriggerInteraction triggers = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Transform | position | The starting position of the line of sight. |
| GameObject | target | The ending position of the line of sight. |
| RaycastHit | hit | The hit information from the line of sight check. |
| System.Int32 | mask | The optional layer mask. |
| QueryTriggerInteraction | triggers | How the check should handle hitting triggers. |

##### Returns

| Type | Description |
| --- | --- |
| System.Boolean | If there is a direct line of sight from a starting position to an end position, or the hit during the line of sight check was the target. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsHasSight_HasSight_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsHasSight_HasSight_Transform_GameObject_RaycastHit__System_Single_System_Int32_QueryTriggerInteraction_"></a>

#### HasSight(Transform, GameObject, out RaycastHit, Single, Int32, QueryTriggerInteraction)

If there is a direct line of sight with a given radius from a starting position to an end position, or the hit during the line of sight check was the target.

##### Declaration

```csharp
public static bool HasSight(this Transform position, GameObject target, out RaycastHit hit, float radius, int mask = -5, QueryTriggerInteraction triggers = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Transform | position | The starting position of the line of sight. |
| GameObject | target | The ending position of the line of sight. |
| RaycastHit | hit | The hit information from the line of sight check. |
| System.Single | radius | How wide of a sphere to cast. |
| System.Int32 | mask | The optional layer mask. |
| QueryTriggerInteraction | triggers | How the check should handle hitting triggers. |

##### Returns

| Type | Description |
| --- | --- |
| System.Boolean | If there is a direct line of sight with a given radius from a starting position to an end position, or the hit during the line of sight check was the target. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsHasSight_HasSight_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsHasSight_HasSight_Transform_Transform_RaycastHit__System_Int32_QueryTriggerInteraction_"></a>

#### HasSight(Transform, Transform, out RaycastHit, Int32, QueryTriggerInteraction)

If there is a direct line of sight from a starting position to an end position, or the hit during the line of sight check was the target.

##### Declaration

```csharp
public static bool HasSight(this Transform position, Transform target, out RaycastHit hit, int mask = -5, QueryTriggerInteraction triggers = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Transform | position | The starting position of the line of sight. |
| Transform | target | The ending position of the line of sight. |
| RaycastHit | hit | The hit information from the line of sight check. |
| System.Int32 | mask | The optional layer mask. |
| QueryTriggerInteraction | triggers | How the check should handle hitting triggers. |

##### Returns

| Type | Description |
| --- | --- |
| System.Boolean | If there is a direct line of sight from a starting position to an end position, or the hit during the line of sight check was the target. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsHasSight_HasSight_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsHasSight_HasSight_Transform_Transform_RaycastHit__System_Single_System_Int32_QueryTriggerInteraction_"></a>

#### HasSight(Transform, Transform, out RaycastHit, Single, Int32, QueryTriggerInteraction)

If there is a direct line of sight with a given radius from a starting position to an end position, or the hit during the line of sight check was the target.

##### Declaration

```csharp
public static bool HasSight(this Transform position, Transform target, out RaycastHit hit, float radius, int mask = -5, QueryTriggerInteraction triggers = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Transform | position | The starting position of the line of sight. |
| Transform | target | The ending position of the line of sight. |
| RaycastHit | hit | The hit information from the line of sight check. |
| System.Single | radius | How wide of a sphere to cast. |
| System.Int32 | mask | The optional layer mask. |
| QueryTriggerInteraction | triggers | How the check should handle hitting triggers. |

##### Returns

| Type | Description |
| --- | --- |
| System.Boolean | If there is a direct line of sight with a given radius from a starting position to an end position, or the hit during the line of sight check was the target. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsHasSight_HasSight_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsHasSight_HasSight_Transform_Vector2_RaycastHit__System_Int32_QueryTriggerInteraction_"></a>

#### HasSight(Transform, Vector2, out RaycastHit, Int32, QueryTriggerInteraction)

If there is a direct line of sight from a starting position to an end position.

##### Declaration

```csharp
public static bool HasSight(this Transform position, Vector2 target, out RaycastHit hit, int mask = -5, QueryTriggerInteraction triggers = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Transform | position | The starting position of the line of sight. |
| Vector2 | target | The ending position of the line of sight. |
| RaycastHit | hit | The hit information from the line of sight check. |
| System.Int32 | mask | The optional layer mask. |
| QueryTriggerInteraction | triggers | How the check should handle hitting triggers. |

##### Returns

| Type | Description |
| --- | --- |
| System.Boolean | If there is a direct line of sight from a starting position to an end position. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsHasSight_HasSight_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsHasSight_HasSight_Transform_Vector2_RaycastHit__System_Single_System_Int32_QueryTriggerInteraction_"></a>

#### HasSight(Transform, Vector2, out RaycastHit, Single, Int32, QueryTriggerInteraction)

If there is a direct line of sight with a given radius from a starting position to an end position.

##### Declaration

```csharp
public static bool HasSight(this Transform position, Vector2 target, out RaycastHit hit, float radius, int mask = -5, QueryTriggerInteraction triggers = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Transform | position | The starting position of the line of sight. |
| Vector2 | target | The ending position of the line of sight. |
| RaycastHit | hit | The hit information from the line of sight check. |
| System.Single | radius | How wide of a sphere to cast. |
| System.Int32 | mask | The optional layer mask. |
| QueryTriggerInteraction | triggers | How the check should handle hitting triggers. |

##### Returns

| Type | Description |
| --- | --- |
| System.Boolean | If there is a direct line of sight with a given radius from a starting position to an end position. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsHasSight_HasSight_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsHasSight_HasSight_Transform_Vector3_RaycastHit__System_Int32_QueryTriggerInteraction_"></a>

#### HasSight(Transform, Vector3, out RaycastHit, Int32, QueryTriggerInteraction)

If there is a direct line of sight from a starting position to an end position.

##### Declaration

```csharp
public static bool HasSight(this Transform position, Vector3 target, out RaycastHit hit, int mask = -5, QueryTriggerInteraction triggers = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Transform | position | The starting position of the line of sight. |
| Vector3 | target | The ending position of the line of sight. |
| RaycastHit | hit | The hit information from the line of sight check. |
| System.Int32 | mask | The optional layer mask. |
| QueryTriggerInteraction | triggers | How the check should handle hitting triggers. |

##### Returns

| Type | Description |
| --- | --- |
| System.Boolean | If there is a direct line of sight from a starting position to an end position. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsHasSight_HasSight_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsHasSight_HasSight_Transform_Vector3_RaycastHit__System_Single_System_Int32_QueryTriggerInteraction_"></a>

#### HasSight(Transform, Vector3, out RaycastHit, Single, Int32, QueryTriggerInteraction)

If there is a direct line of sight with a given radius from a starting position to an end position.

##### Declaration

```csharp
public static bool HasSight(this Transform position, Vector3 target, out RaycastHit hit, float radius, int mask = -5, QueryTriggerInteraction triggers = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Transform | position | The starting position of the line of sight. |
| Vector3 | target | The ending position of the line of sight. |
| RaycastHit | hit | The hit information from the line of sight check. |
| System.Single | radius | How wide of a sphere to cast. |
| System.Int32 | mask | The optional layer mask. |
| QueryTriggerInteraction | triggers | How the check should handle hitting triggers. |

##### Returns

| Type | Description |
| --- | --- |
| System.Boolean | If there is a direct line of sight with a given radius from a starting position to an end position. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsHasSight_HasSight_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsHasSight_HasSight_Vector2_Component_RaycastHit__System_Int32_QueryTriggerInteraction_"></a>

#### HasSight(Vector2, Component, out RaycastHit, Int32, QueryTriggerInteraction)

If there is a direct line of sight from a starting position to an end position, or the hit during the line of sight check was the target.

##### Declaration

```csharp
public static bool HasSight(this Vector2 position, Component target, out RaycastHit hit, int mask = -5, QueryTriggerInteraction triggers = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector2 | position | The starting position of the line of sight. |
| Component | target | The ending position of the line of sight. |
| RaycastHit | hit | The hit information from the line of sight check. |
| System.Int32 | mask | The optional layer mask. |
| QueryTriggerInteraction | triggers | How the check should handle hitting triggers. |

##### Returns

| Type | Description |
| --- | --- |
| System.Boolean | If there is a direct line of sight from a starting position to an end position, or the hit during the line of sight check was the target. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsHasSight_HasSight_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsHasSight_HasSight_Vector2_Component_RaycastHit__System_Single_System_Int32_QueryTriggerInteraction_"></a>

#### HasSight(Vector2, Component, out RaycastHit, Single, Int32, QueryTriggerInteraction)

If there is a direct line of sight with a given radius from a starting position to an end position, or the hit during the line of sight check was the target.

##### Declaration

```csharp
public static bool HasSight(this Vector2 position, Component target, out RaycastHit hit, float radius, int mask = -5, QueryTriggerInteraction triggers = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector2 | position | The starting position of the line of sight. |
| Component | target | The ending position of the line of sight. |
| RaycastHit | hit | The hit information from the line of sight check. |
| System.Single | radius | How wide of a sphere to cast. |
| System.Int32 | mask | The optional layer mask. |
| QueryTriggerInteraction | triggers | How the check should handle hitting triggers. |

##### Returns

| Type | Description |
| --- | --- |
| System.Boolean | If there is a direct line of sight with a given radius from a starting position to an end position, or the hit during the line of sight check was the target. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsHasSight_HasSight_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsHasSight_HasSight_Vector2_GameObject_RaycastHit__System_Int32_QueryTriggerInteraction_"></a>

#### HasSight(Vector2, GameObject, out RaycastHit, Int32, QueryTriggerInteraction)

If there is a direct line of sight from a starting position to an end position, or the hit during the line of sight check was the target.

##### Declaration

```csharp
public static bool HasSight(this Vector2 position, GameObject target, out RaycastHit hit, int mask = -5, QueryTriggerInteraction triggers = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector2 | position | The starting position of the line of sight. |
| GameObject | target | The ending position of the line of sight. |
| RaycastHit | hit | The hit information from the line of sight check. |
| System.Int32 | mask | The optional layer mask. |
| QueryTriggerInteraction | triggers | How the check should handle hitting triggers. |

##### Returns

| Type | Description |
| --- | --- |
| System.Boolean | If there is a direct line of sight from a starting position to an end position, or the hit during the line of sight check was the target. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsHasSight_HasSight_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsHasSight_HasSight_Vector2_GameObject_RaycastHit__System_Single_System_Int32_QueryTriggerInteraction_"></a>

#### HasSight(Vector2, GameObject, out RaycastHit, Single, Int32, QueryTriggerInteraction)

If there is a direct line of sight with a given radius from a starting position to an end position, or the hit during the line of sight check was the target.

##### Declaration

```csharp
public static bool HasSight(this Vector2 position, GameObject target, out RaycastHit hit, float radius, int mask = -5, QueryTriggerInteraction triggers = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector2 | position | The starting position of the line of sight. |
| GameObject | target | The ending position of the line of sight. |
| RaycastHit | hit | The hit information from the line of sight check. |
| System.Single | radius | How wide of a sphere to cast. |
| System.Int32 | mask | The optional layer mask. |
| QueryTriggerInteraction | triggers | How the check should handle hitting triggers. |

##### Returns

| Type | Description |
| --- | --- |
| System.Boolean | If there is a direct line of sight with a given radius from a starting position to an end position, or the hit during the line of sight check was the target. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsHasSight_HasSight_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsHasSight_HasSight_Vector2_Transform_RaycastHit__System_Int32_QueryTriggerInteraction_"></a>

#### HasSight(Vector2, Transform, out RaycastHit, Int32, QueryTriggerInteraction)

If there is a direct line of sight from a starting position to an end position, or the hit during the line of sight check was the target.

##### Declaration

```csharp
public static bool HasSight(this Vector2 position, Transform target, out RaycastHit hit, int mask = -5, QueryTriggerInteraction triggers = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector2 | position | The starting position of the line of sight. |
| Transform | target | The ending position of the line of sight. |
| RaycastHit | hit | The hit information from the line of sight check. |
| System.Int32 | mask | The optional layer mask. |
| QueryTriggerInteraction | triggers | How the check should handle hitting triggers. |

##### Returns

| Type | Description |
| --- | --- |
| System.Boolean | If there is a direct line of sight from a starting position to an end position, or the hit during the line of sight check was the target. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsHasSight_HasSight_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsHasSight_HasSight_Vector2_Transform_RaycastHit__System_Single_System_Int32_QueryTriggerInteraction_"></a>

#### HasSight(Vector2, Transform, out RaycastHit, Single, Int32, QueryTriggerInteraction)

If there is a direct line of sight with a given radius from a starting position to an end position, or the hit during the line of sight check was the target.

##### Declaration

```csharp
public static bool HasSight(this Vector2 position, Transform target, out RaycastHit hit, float radius, int mask = -5, QueryTriggerInteraction triggers = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector2 | position | The starting position of the line of sight. |
| Transform | target | The ending position of the line of sight. |
| RaycastHit | hit | The hit information from the line of sight check. |
| System.Single | radius | How wide of a sphere to cast. |
| System.Int32 | mask | The optional layer mask. |
| QueryTriggerInteraction | triggers | How the check should handle hitting triggers. |

##### Returns

| Type | Description |
| --- | --- |
| System.Boolean | If there is a direct line of sight with a given radius from a starting position to an end position, or the hit during the line of sight check was the target. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsHasSight_HasSight_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsHasSight_HasSight_Vector2_Vector2_RaycastHit__System_Int32_QueryTriggerInteraction_"></a>

#### HasSight(Vector2, Vector2, out RaycastHit, Int32, QueryTriggerInteraction)

If there is a direct line of sight from a starting position to an end position.

##### Declaration

```csharp
public static bool HasSight(this Vector2 position, Vector2 target, out RaycastHit hit, int mask = -5, QueryTriggerInteraction triggers = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector2 | position | The starting position of the line of sight. |
| Vector2 | target | The ending position of the line of sight. |
| RaycastHit | hit | The hit information from the line of sight check. |
| System.Int32 | mask | The optional layer mask. |
| QueryTriggerInteraction | triggers | How the check should handle hitting triggers. |

##### Returns

| Type | Description |
| --- | --- |
| System.Boolean | If there is a direct line of sight from a starting position to an end position. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsHasSight_HasSight_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsHasSight_HasSight_Vector2_Vector2_RaycastHit__System_Single_System_Int32_QueryTriggerInteraction_"></a>

#### HasSight(Vector2, Vector2, out RaycastHit, Single, Int32, QueryTriggerInteraction)

If there is a direct line of sight with a given radius from a starting position to an end position.

##### Declaration

```csharp
public static bool HasSight(this Vector2 position, Vector2 target, out RaycastHit hit, float radius, int mask = -5, QueryTriggerInteraction triggers = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector2 | position | The starting position of the line of sight. |
| Vector2 | target | The ending position of the line of sight. |
| RaycastHit | hit | The hit information from the line of sight check. |
| System.Single | radius | How wide of a sphere to cast. |
| System.Int32 | mask | The optional layer mask. |
| QueryTriggerInteraction | triggers | How the check should handle hitting triggers. |

##### Returns

| Type | Description |
| --- | --- |
| System.Boolean | If there is a direct line of sight with a given radius from a starting position to an end position. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsHasSight_HasSight_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsHasSight_HasSight_Vector2_Vector3_RaycastHit__System_Int32_QueryTriggerInteraction_"></a>

#### HasSight(Vector2, Vector3, out RaycastHit, Int32, QueryTriggerInteraction)

If there is a direct line of sight from a starting position to an end position.

##### Declaration

```csharp
public static bool HasSight(this Vector2 position, Vector3 target, out RaycastHit hit, int mask = -5, QueryTriggerInteraction triggers = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector2 | position | The starting position of the line of sight. |
| Vector3 | target | The ending position of the line of sight. |
| RaycastHit | hit | The hit information from the line of sight check. |
| System.Int32 | mask | The optional layer mask. |
| QueryTriggerInteraction | triggers | How the check should handle hitting triggers. |

##### Returns

| Type | Description |
| --- | --- |
| System.Boolean | If there is a direct line of sight from a starting position to an end position. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsHasSight_HasSight_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsHasSight_HasSight_Vector2_Vector3_RaycastHit__System_Single_System_Int32_QueryTriggerInteraction_"></a>

#### HasSight(Vector2, Vector3, out RaycastHit, Single, Int32, QueryTriggerInteraction)

If there is a direct line of sight with a given radius from a starting position to an end position.

##### Declaration

```csharp
public static bool HasSight(this Vector2 position, Vector3 target, out RaycastHit hit, float radius, int mask = -5, QueryTriggerInteraction triggers = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector2 | position | The starting position of the line of sight. |
| Vector3 | target | The ending position of the line of sight. |
| RaycastHit | hit | The hit information from the line of sight check. |
| System.Single | radius | How wide of a sphere to cast. |
| System.Int32 | mask | The optional layer mask. |
| QueryTriggerInteraction | triggers | How the check should handle hitting triggers. |

##### Returns

| Type | Description |
| --- | --- |
| System.Boolean | If there is a direct line of sight with a given radius from a starting position to an end position. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsHasSight_HasSight_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsHasSight_HasSight_Vector3_Component_RaycastHit__System_Int32_QueryTriggerInteraction_"></a>

#### HasSight(Vector3, Component, out RaycastHit, Int32, QueryTriggerInteraction)

If there is a direct line of sight from a starting position to an end position, or the hit during the line of sight check was the target.

##### Declaration

```csharp
public static bool HasSight(this Vector3 position, Component target, out RaycastHit hit, int mask = -5, QueryTriggerInteraction triggers = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector3 | position | The starting position of the line of sight. |
| Component | target | The ending position of the line of sight. |
| RaycastHit | hit | The hit information from the line of sight check. |
| System.Int32 | mask | The optional layer mask. |
| QueryTriggerInteraction | triggers | How the check should handle hitting triggers. |

##### Returns

| Type | Description |
| --- | --- |
| System.Boolean | If there is a direct line of sight from a starting position to an end position, or the hit during the line of sight check was the target. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsHasSight_HasSight_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsHasSight_HasSight_Vector3_Component_RaycastHit__System_Single_System_Int32_QueryTriggerInteraction_"></a>

#### HasSight(Vector3, Component, out RaycastHit, Single, Int32, QueryTriggerInteraction)

If there is a direct line of sight with a given radius from a starting position to an end position, or the hit during the line of sight check was the target.

##### Declaration

```csharp
public static bool HasSight(this Vector3 position, Component target, out RaycastHit hit, float radius, int mask = -5, QueryTriggerInteraction triggers = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector3 | position | The starting position of the line of sight. |
| Component | target | The ending position of the line of sight. |
| RaycastHit | hit | The hit information from the line of sight check. |
| System.Single | radius | How wide of a sphere to cast. |
| System.Int32 | mask | The optional layer mask. |
| QueryTriggerInteraction | triggers | How the check should handle hitting triggers. |

##### Returns

| Type | Description |
| --- | --- |
| System.Boolean | If there is a direct line of sight with a given radius from a starting position to an end position, or the hit during the line of sight check was the target. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsHasSight_HasSight_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsHasSight_HasSight_Vector3_GameObject_RaycastHit__System_Int32_QueryTriggerInteraction_"></a>

#### HasSight(Vector3, GameObject, out RaycastHit, Int32, QueryTriggerInteraction)

If there is a direct line of sight from a starting position to an end position, or the hit during the line of sight check was the target.

##### Declaration

```csharp
public static bool HasSight(this Vector3 position, GameObject target, out RaycastHit hit, int mask = -5, QueryTriggerInteraction triggers = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector3 | position | The starting position of the line of sight. |
| GameObject | target | The ending position of the line of sight. |
| RaycastHit | hit | The hit information from the line of sight check. |
| System.Int32 | mask | The optional layer mask. |
| QueryTriggerInteraction | triggers | How the check should handle hitting triggers. |

##### Returns

| Type | Description |
| --- | --- |
| System.Boolean | If there is a direct line of sight from a starting position to an end position, or the hit during the line of sight check was the target. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsHasSight_HasSight_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsHasSight_HasSight_Vector3_GameObject_RaycastHit__System_Single_System_Int32_QueryTriggerInteraction_"></a>

#### HasSight(Vector3, GameObject, out RaycastHit, Single, Int32, QueryTriggerInteraction)

If there is a direct line of sight with a given radius from a starting position to an end position, or the hit during the line of sight check was the target.

##### Declaration

```csharp
public static bool HasSight(this Vector3 position, GameObject target, out RaycastHit hit, float radius, int mask = -5, QueryTriggerInteraction triggers = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector3 | position | The starting position of the line of sight. |
| GameObject | target | The ending position of the line of sight. |
| RaycastHit | hit | The hit information from the line of sight check. |
| System.Single | radius | How wide of a sphere to cast. |
| System.Int32 | mask | The optional layer mask. |
| QueryTriggerInteraction | triggers | How the check should handle hitting triggers. |

##### Returns

| Type | Description |
| --- | --- |
| System.Boolean | If there is a direct line of sight with a given radius from a starting position to an end position, or the hit during the line of sight check was the target. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsHasSight_HasSight_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsHasSight_HasSight_Vector3_Transform_RaycastHit__System_Int32_QueryTriggerInteraction_"></a>

#### HasSight(Vector3, Transform, out RaycastHit, Int32, QueryTriggerInteraction)

If there is a direct line of sight from a starting position to an end position, or the hit during the line of sight check was the target.

##### Declaration

```csharp
public static bool HasSight(this Vector3 position, Transform target, out RaycastHit hit, int mask = -5, QueryTriggerInteraction triggers = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector3 | position | The starting position of the line of sight. |
| Transform | target | The ending position of the line of sight. |
| RaycastHit | hit | The hit information from the line of sight check. |
| System.Int32 | mask | The optional layer mask. |
| QueryTriggerInteraction | triggers | How the check should handle hitting triggers. |

##### Returns

| Type | Description |
| --- | --- |
| System.Boolean | If there is a direct line of sight from a starting position to an end position, or the hit during the line of sight check was the target. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsHasSight_HasSight_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsHasSight_HasSight_Vector3_Transform_RaycastHit__System_Single_System_Int32_QueryTriggerInteraction_"></a>

#### HasSight(Vector3, Transform, out RaycastHit, Single, Int32, QueryTriggerInteraction)

If there is a direct line of sight with a given radius from a starting position to an end position, or the hit during the line of sight check was the target.

##### Declaration

```csharp
public static bool HasSight(this Vector3 position, Transform target, out RaycastHit hit, float radius, int mask = -5, QueryTriggerInteraction triggers = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector3 | position | The starting position of the line of sight. |
| Transform | target | The ending position of the line of sight. |
| RaycastHit | hit | The hit information from the line of sight check. |
| System.Single | radius | How wide of a sphere to cast. |
| System.Int32 | mask | The optional layer mask. |
| QueryTriggerInteraction | triggers | How the check should handle hitting triggers. |

##### Returns

| Type | Description |
| --- | --- |
| System.Boolean | If there is a direct line of sight with a given radius from a starting position to an end position, or the hit during the line of sight check was the target. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsHasSight_HasSight_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsHasSight_HasSight_Vector3_Vector2_RaycastHit__System_Int32_QueryTriggerInteraction_"></a>

#### HasSight(Vector3, Vector2, out RaycastHit, Int32, QueryTriggerInteraction)

If there is a direct line of sight from a starting position to an end position.

##### Declaration

```csharp
public static bool HasSight(this Vector3 position, Vector2 target, out RaycastHit hit, int mask = -5, QueryTriggerInteraction triggers = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector3 | position | The starting position of the line of sight. |
| Vector2 | target | The ending position of the line of sight. |
| RaycastHit | hit | The hit information from the line of sight check. |
| System.Int32 | mask | The optional layer mask. |
| QueryTriggerInteraction | triggers | How the check should handle hitting triggers. |

##### Returns

| Type | Description |
| --- | --- |
| System.Boolean | If there is a direct line of sight from a starting position to an end position. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsHasSight_HasSight_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsHasSight_HasSight_Vector3_Vector2_RaycastHit__System_Single_System_Int32_QueryTriggerInteraction_"></a>

#### HasSight(Vector3, Vector2, out RaycastHit, Single, Int32, QueryTriggerInteraction)

If there is a direct line of sight with a given radius from a starting position to an end position.

##### Declaration

```csharp
public static bool HasSight(this Vector3 position, Vector2 target, out RaycastHit hit, float radius, int mask = -5, QueryTriggerInteraction triggers = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector3 | position | The starting position of the line of sight. |
| Vector2 | target | The ending position of the line of sight. |
| RaycastHit | hit | The hit information from the line of sight check. |
| System.Single | radius | How wide of a sphere to cast. |
| System.Int32 | mask | The optional layer mask. |
| QueryTriggerInteraction | triggers | How the check should handle hitting triggers. |

##### Returns

| Type | Description |
| --- | --- |
| System.Boolean | If there is a direct line of sight with a given radius from a starting position to an end position. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsHasSight_HasSight_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsHasSight_HasSight_Vector3_Vector3_RaycastHit__System_Int32_QueryTriggerInteraction_"></a>

#### HasSight(Vector3, Vector3, out RaycastHit, Int32, QueryTriggerInteraction)

If there is a direct line of sight from a starting position to an end position.

##### Declaration

```csharp
public static bool HasSight(this Vector3 position, Vector3 target, out RaycastHit hit, int mask = -5, QueryTriggerInteraction triggers = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector3 | position | The starting position of the line of sight. |
| Vector3 | target | The ending position of the line of sight. |
| RaycastHit | hit | The hit information from the line of sight check. |
| System.Int32 | mask | The optional layer mask. |
| QueryTriggerInteraction | triggers | How the check should handle hitting triggers. |

##### Returns

| Type | Description |
| --- | --- |
| System.Boolean | If there is a direct line of sight from a starting position to an end position. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsHasSight_HasSight_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsHasSight_HasSight_Vector3_Vector3_RaycastHit__System_Single_System_Int32_QueryTriggerInteraction_"></a>

#### HasSight(Vector3, Vector3, out RaycastHit, Single, Int32, QueryTriggerInteraction)

If there is a direct line of sight with a given radius from a starting position to an end position.

##### Declaration

```csharp
public static bool HasSight(this Vector3 position, Vector3 target, out RaycastHit hit, float radius, int mask = -5, QueryTriggerInteraction triggers = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector3 | position | The starting position of the line of sight. |
| Vector3 | target | The ending position of the line of sight. |
| RaycastHit | hit | The hit information from the line of sight check. |
| System.Single | radius | How wide of a sphere to cast. |
| System.Int32 | mask | The optional layer mask. |
| QueryTriggerInteraction | triggers | How the check should handle hitting triggers. |

##### Returns

| Type | Description |
| --- | --- |
| System.Boolean | If there is a direct line of sight with a given radius from a starting position to an end position. |