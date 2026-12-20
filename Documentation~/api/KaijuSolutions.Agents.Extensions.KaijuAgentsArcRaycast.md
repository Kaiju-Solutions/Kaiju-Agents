<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsArcRaycast"></a>

# Class KaijuAgentsArcRaycast

Extension methods to perform ray casting along an arc. Any [Vector2](https://docs.unity.com/en-us/engine/latest/script-reference/unityengine/vector2 "Vector2") values will be expanded via the [Expand(Vector2)](KaijuSolutions.Agents.Extensions.KaijuAgentsExpand.md#KaijuSolutions_Agents_Extensions_KaijuAgentsExpand_Expand_Vector2_ "KaijuAgentsExpand.Expand(Vector2);") method.

##### Inheritance

System.Object

KaijuAgentsArcRaycast

###### **Namespace**: [KaijuSolutions.Agents.Extensions](KaijuSolutions.Agents.Extensions.md "KaijuSolutions.Agents.Extensions")

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsArcRaycast_syntax"></a>

##### Syntax

```csharp
public static class KaijuAgentsArcRaycast
```

<a id="methods"></a>

### Methods

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsArcRaycast_ArcRaycast_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsArcRaycast_ArcRaycast_Component_Component_System_Nullable_RaycastHit____System_Single_System_Single_System_Int32_QueryTriggerInteraction_"></a>

#### ArcRaycast(Component, Component, Nullable&lt;RaycastHit&gt;[], Single, Single, Int32, QueryTriggerInteraction)

Perform multiple raycasts given by the length of the hits array evenly spread across the angle given.

##### Declaration

```csharp
public static int ArcRaycast(this Component position, Component direction, RaycastHit? [] hits, float angle = 360F, float distance = 3.40282347E+38F, int mask = -5, QueryTriggerInteraction triggers = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Component | position | The starting position of the cast. |
| Component | direction | The direction denoting the center of the arc of casts. |
| System.Nullable&lt;RaycastHit&gt;[] | hits | The hits detected from the arc, stored from left to right. |
| System.Single | angle | The angle of the arc in degrees. |
| System.Single | distance | The distance for the casts. |
| System.Int32 | mask | The optional layer mask. |
| QueryTriggerInteraction | triggers | How the casts should handle hitting triggers. |

##### Returns

| Type | Description |
| --- | --- |
| System.Int32 | The number of rays which reported a hit, which will match the number of non-null entries in the hit array. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsArcRaycast_ArcRaycast_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsArcRaycast_ArcRaycast_Component_GameObject_System_Nullable_RaycastHit____System_Single_System_Single_System_Int32_QueryTriggerInteraction_"></a>

#### ArcRaycast(Component, GameObject, Nullable&lt;RaycastHit&gt;[], Single, Single, Int32, QueryTriggerInteraction)

Perform multiple raycasts given by the length of the hits array evenly spread across the angle given.

##### Declaration

```csharp
public static int ArcRaycast(this Component position, GameObject direction, RaycastHit? [] hits, float angle = 360F, float distance = 3.40282347E+38F, int mask = -5, QueryTriggerInteraction triggers = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Component | position | The starting position of the cast. |
| GameObject | direction | The direction denoting the center of the arc of casts. |
| System.Nullable&lt;RaycastHit&gt;[] | hits | The hits detected from the arc, stored from left to right. |
| System.Single | angle | The angle of the arc in degrees. |
| System.Single | distance | The distance for the casts. |
| System.Int32 | mask | The optional layer mask. |
| QueryTriggerInteraction | triggers | How the casts should handle hitting triggers. |

##### Returns

| Type | Description |
| --- | --- |
| System.Int32 | The number of rays which reported a hit, which will match the number of non-null entries in the hit array. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsArcRaycast_ArcRaycast_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsArcRaycast_ArcRaycast_Component_System_Nullable_RaycastHit____System_Single_System_Single_System_Int32_QueryTriggerInteraction_"></a>

#### ArcRaycast(Component, Nullable&lt;RaycastHit&gt;[], Single, Single, Int32, QueryTriggerInteraction)

Perform multiple raycasts given by the length of the hits array evenly spread across the angle given.

##### Declaration

```csharp
public static int ArcRaycast(this Component position, RaycastHit? [] hits, float angle = 360F, float distance = 3.40282347E+38F, int mask = -5, QueryTriggerInteraction triggers = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Component | position | The starting position of the cast which will be cast in its forward direction. |
| System.Nullable&lt;RaycastHit&gt;[] | hits | The hits detected from the arc, stored from left to right. |
| System.Single | angle | The angle of the arc in degrees. |
| System.Single | distance | The distance for the casts. |
| System.Int32 | mask | The optional layer mask. |
| QueryTriggerInteraction | triggers | How the casts should handle hitting triggers. |

##### Returns

| Type | Description |
| --- | --- |
| System.Int32 | The number of rays which reported a hit, which will match the number of non-null entries in the hit array. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsArcRaycast_ArcRaycast_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsArcRaycast_ArcRaycast_Component_Transform_System_Nullable_RaycastHit____System_Single_System_Single_System_Int32_QueryTriggerInteraction_"></a>

#### ArcRaycast(Component, Transform, Nullable&lt;RaycastHit&gt;[], Single, Single, Int32, QueryTriggerInteraction)

Perform multiple raycasts given by the length of the hits array evenly spread across the angle given.

##### Declaration

```csharp
public static int ArcRaycast(this Component position, Transform direction, RaycastHit? [] hits, float angle = 360F, float distance = 3.40282347E+38F, int mask = -5, QueryTriggerInteraction triggers = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Component | position | The starting position of the cast. |
| Transform | direction | The direction denoting the center of the arc of casts. |
| System.Nullable&lt;RaycastHit&gt;[] | hits | The hits detected from the arc, stored from left to right. |
| System.Single | angle | The angle of the arc in degrees. |
| System.Single | distance | The distance for the casts. |
| System.Int32 | mask | The optional layer mask. |
| QueryTriggerInteraction | triggers | How the casts should handle hitting triggers. |

##### Returns

| Type | Description |
| --- | --- |
| System.Int32 | The number of rays which reported a hit, which will match the number of non-null entries in the hit array. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsArcRaycast_ArcRaycast_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsArcRaycast_ArcRaycast_Component_Vector2_System_Nullable_RaycastHit____System_Single_System_Single_System_Int32_QueryTriggerInteraction_"></a>

#### ArcRaycast(Component, Vector2, Nullable&lt;RaycastHit&gt;[], Single, Single, Int32, QueryTriggerInteraction)

Perform multiple raycasts given by the length of the hits array evenly spread across the angle given.

##### Declaration

```csharp
public static int ArcRaycast(this Component position, Vector2 direction, RaycastHit? [] hits, float angle = 360F, float distance = 3.40282347E+38F, int mask = -5, QueryTriggerInteraction triggers = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Component | position | The starting position of the cast. |
| Vector2 | direction | The direction denoting the center of the arc of casts. |
| System.Nullable&lt;RaycastHit&gt;[] | hits | The hits detected from the arc, stored from left to right. |
| System.Single | angle | The angle of the arc in degrees. |
| System.Single | distance | The distance for the casts. |
| System.Int32 | mask | The optional layer mask. |
| QueryTriggerInteraction | triggers | How the casts should handle hitting triggers. |

##### Returns

| Type | Description |
| --- | --- |
| System.Int32 | The number of rays which reported a hit, which will match the number of non-null entries in the hit array. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsArcRaycast_ArcRaycast_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsArcRaycast_ArcRaycast_Component_Vector3_System_Nullable_RaycastHit____System_Single_System_Single_System_Int32_QueryTriggerInteraction_"></a>

#### ArcRaycast(Component, Vector3, Nullable&lt;RaycastHit&gt;[], Single, Single, Int32, QueryTriggerInteraction)

Perform multiple raycasts given by the length of the hits array evenly spread across the angle given.

##### Declaration

```csharp
public static int ArcRaycast(this Component position, Vector3 direction, RaycastHit? [] hits, float angle = 360F, float distance = 3.40282347E+38F, int mask = -5, QueryTriggerInteraction triggers = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Component | position | The starting position of the cast. |
| Vector3 | direction | The direction denoting the center of the arc of casts. |
| System.Nullable&lt;RaycastHit&gt;[] | hits | The hits detected from the arc, stored from left to right. |
| System.Single | angle | The angle of the arc in degrees. |
| System.Single | distance | The distance for the casts. |
| System.Int32 | mask | The optional layer mask. |
| QueryTriggerInteraction | triggers | How the casts should handle hitting triggers. |

##### Returns

| Type | Description |
| --- | --- |
| System.Int32 | The number of rays which reported a hit, which will match the number of non-null entries in the hit array. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsArcRaycast_ArcRaycast_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsArcRaycast_ArcRaycast_GameObject_Component_System_Nullable_RaycastHit____System_Single_System_Single_System_Int32_QueryTriggerInteraction_"></a>

#### ArcRaycast(GameObject, Component, Nullable&lt;RaycastHit&gt;[], Single, Single, Int32, QueryTriggerInteraction)

Perform multiple raycasts given by the length of the hits array evenly spread across the angle given.

##### Declaration

```csharp
public static int ArcRaycast(this GameObject position, Component direction, RaycastHit? [] hits, float angle = 360F, float distance = 3.40282347E+38F, int mask = -5, QueryTriggerInteraction triggers = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| GameObject | position | The starting position of the cast. |
| Component | direction | The direction denoting the center of the arc of casts. |
| System.Nullable&lt;RaycastHit&gt;[] | hits | The hits detected from the arc, stored from left to right. |
| System.Single | angle | The angle of the arc in degrees. |
| System.Single | distance | The distance for the casts. |
| System.Int32 | mask | The optional layer mask. |
| QueryTriggerInteraction | triggers | How the casts should handle hitting triggers. |

##### Returns

| Type | Description |
| --- | --- |
| System.Int32 | The number of rays which reported a hit, which will match the number of non-null entries in the hit array. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsArcRaycast_ArcRaycast_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsArcRaycast_ArcRaycast_GameObject_GameObject_System_Nullable_RaycastHit____System_Single_System_Single_System_Int32_QueryTriggerInteraction_"></a>

#### ArcRaycast(GameObject, GameObject, Nullable&lt;RaycastHit&gt;[], Single, Single, Int32, QueryTriggerInteraction)

Perform multiple raycasts given by the length of the hits array evenly spread across the angle given.

##### Declaration

```csharp
public static int ArcRaycast(this GameObject position, GameObject direction, RaycastHit? [] hits, float angle = 360F, float distance = 3.40282347E+38F, int mask = -5, QueryTriggerInteraction triggers = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| GameObject | position | The starting position of the cast. |
| GameObject | direction | The direction denoting the center of the arc of casts. |
| System.Nullable&lt;RaycastHit&gt;[] | hits | The hits detected from the arc, stored from left to right. |
| System.Single | angle | The angle of the arc in degrees. |
| System.Single | distance | The distance for the casts. |
| System.Int32 | mask | The optional layer mask. |
| QueryTriggerInteraction | triggers | How the casts should handle hitting triggers. |

##### Returns

| Type | Description |
| --- | --- |
| System.Int32 | The number of rays which reported a hit, which will match the number of non-null entries in the hit array. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsArcRaycast_ArcRaycast_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsArcRaycast_ArcRaycast_GameObject_System_Nullable_RaycastHit____System_Single_System_Single_System_Int32_QueryTriggerInteraction_"></a>

#### ArcRaycast(GameObject, Nullable&lt;RaycastHit&gt;[], Single, Single, Int32, QueryTriggerInteraction)

Perform multiple raycasts given by the length of the hits array evenly spread across the angle given.

##### Declaration

```csharp
public static int ArcRaycast(this GameObject position, RaycastHit? [] hits, float angle = 360F, float distance = 3.40282347E+38F, int mask = -5, QueryTriggerInteraction triggers = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| GameObject | position | The starting position of the cast which will be cast in its forward direction. |
| System.Nullable&lt;RaycastHit&gt;[] | hits | The hits detected from the arc, stored from left to right. |
| System.Single | angle | The angle of the arc in degrees. |
| System.Single | distance | The distance for the casts. |
| System.Int32 | mask | The optional layer mask. |
| QueryTriggerInteraction | triggers | How the casts should handle hitting triggers. |

##### Returns

| Type | Description |
| --- | --- |
| System.Int32 | The number of rays which reported a hit, which will match the number of non-null entries in the hit array. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsArcRaycast_ArcRaycast_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsArcRaycast_ArcRaycast_GameObject_Transform_System_Nullable_RaycastHit____System_Single_System_Single_System_Int32_QueryTriggerInteraction_"></a>

#### ArcRaycast(GameObject, Transform, Nullable&lt;RaycastHit&gt;[], Single, Single, Int32, QueryTriggerInteraction)

Perform multiple raycasts given by the length of the hits array evenly spread across the angle given.

##### Declaration

```csharp
public static int ArcRaycast(this GameObject position, Transform direction, RaycastHit? [] hits, float angle = 360F, float distance = 3.40282347E+38F, int mask = -5, QueryTriggerInteraction triggers = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| GameObject | position | The starting position of the cast. |
| Transform | direction | The direction denoting the center of the arc of casts. |
| System.Nullable&lt;RaycastHit&gt;[] | hits | The hits detected from the arc, stored from left to right. |
| System.Single | angle | The angle of the arc in degrees. |
| System.Single | distance | The distance for the casts. |
| System.Int32 | mask | The optional layer mask. |
| QueryTriggerInteraction | triggers | How the casts should handle hitting triggers. |

##### Returns

| Type | Description |
| --- | --- |
| System.Int32 | The number of rays which reported a hit, which will match the number of non-null entries in the hit array. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsArcRaycast_ArcRaycast_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsArcRaycast_ArcRaycast_GameObject_Vector2_System_Nullable_RaycastHit____System_Single_System_Single_System_Int32_QueryTriggerInteraction_"></a>

#### ArcRaycast(GameObject, Vector2, Nullable&lt;RaycastHit&gt;[], Single, Single, Int32, QueryTriggerInteraction)

Perform multiple raycasts given by the length of the hits array evenly spread across the angle given.

##### Declaration

```csharp
public static int ArcRaycast(this GameObject position, Vector2 direction, RaycastHit? [] hits, float angle = 360F, float distance = 3.40282347E+38F, int mask = -5, QueryTriggerInteraction triggers = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| GameObject | position | The starting position of the cast. |
| Vector2 | direction | The direction denoting the center of the arc of casts. |
| System.Nullable&lt;RaycastHit&gt;[] | hits | The hits detected from the arc, stored from left to right. |
| System.Single | angle | The angle of the arc in degrees. |
| System.Single | distance | The distance for the casts. |
| System.Int32 | mask | The optional layer mask. |
| QueryTriggerInteraction | triggers | How the casts should handle hitting triggers. |

##### Returns

| Type | Description |
| --- | --- |
| System.Int32 | The number of rays which reported a hit, which will match the number of non-null entries in the hit array. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsArcRaycast_ArcRaycast_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsArcRaycast_ArcRaycast_GameObject_Vector3_System_Nullable_RaycastHit____System_Single_System_Single_System_Int32_QueryTriggerInteraction_"></a>

#### ArcRaycast(GameObject, Vector3, Nullable&lt;RaycastHit&gt;[], Single, Single, Int32, QueryTriggerInteraction)

Perform multiple raycasts given by the length of the hits array evenly spread across the angle given.

##### Declaration

```csharp
public static int ArcRaycast(this GameObject position, Vector3 direction, RaycastHit? [] hits, float angle = 360F, float distance = 3.40282347E+38F, int mask = -5, QueryTriggerInteraction triggers = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| GameObject | position | The starting position of the cast. |
| Vector3 | direction | The direction denoting the center of the arc of casts. |
| System.Nullable&lt;RaycastHit&gt;[] | hits | The hits detected from the arc, stored from left to right. |
| System.Single | angle | The angle of the arc in degrees. |
| System.Single | distance | The distance for the casts. |
| System.Int32 | mask | The optional layer mask. |
| QueryTriggerInteraction | triggers | How the casts should handle hitting triggers. |

##### Returns

| Type | Description |
| --- | --- |
| System.Int32 | The number of rays which reported a hit, which will match the number of non-null entries in the hit array. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsArcRaycast_ArcRaycast_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsArcRaycast_ArcRaycast_Transform_Component_System_Nullable_RaycastHit____System_Single_System_Single_System_Int32_QueryTriggerInteraction_"></a>

#### ArcRaycast(Transform, Component, Nullable&lt;RaycastHit&gt;[], Single, Single, Int32, QueryTriggerInteraction)

Perform multiple raycasts given by the length of the hits array evenly spread across the angle given.

##### Declaration

```csharp
public static int ArcRaycast(this Transform position, Component direction, RaycastHit? [] hits, float angle = 360F, float distance = 3.40282347E+38F, int mask = -5, QueryTriggerInteraction triggers = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Transform | position | The starting position of the cast. |
| Component | direction | The direction denoting the center of the arc of casts. |
| System.Nullable&lt;RaycastHit&gt;[] | hits | The hits detected from the arc, stored from left to right. |
| System.Single | angle | The angle of the arc in degrees. |
| System.Single | distance | The distance for the casts. |
| System.Int32 | mask | The optional layer mask. |
| QueryTriggerInteraction | triggers | How the casts should handle hitting triggers. |

##### Returns

| Type | Description |
| --- | --- |
| System.Int32 | The number of rays which reported a hit, which will match the number of non-null entries in the hit array. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsArcRaycast_ArcRaycast_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsArcRaycast_ArcRaycast_Transform_GameObject_System_Nullable_RaycastHit____System_Single_System_Single_System_Int32_QueryTriggerInteraction_"></a>

#### ArcRaycast(Transform, GameObject, Nullable&lt;RaycastHit&gt;[], Single, Single, Int32, QueryTriggerInteraction)

Perform multiple raycasts given by the length of the hits array evenly spread across the angle given.

##### Declaration

```csharp
public static int ArcRaycast(this Transform position, GameObject direction, RaycastHit? [] hits, float angle = 360F, float distance = 3.40282347E+38F, int mask = -5, QueryTriggerInteraction triggers = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Transform | position | The starting position of the cast. |
| GameObject | direction | The direction denoting the center of the arc of casts. |
| System.Nullable&lt;RaycastHit&gt;[] | hits | The hits detected from the arc, stored from left to right. |
| System.Single | angle | The angle of the arc in degrees. |
| System.Single | distance | The distance for the casts. |
| System.Int32 | mask | The optional layer mask. |
| QueryTriggerInteraction | triggers | How the casts should handle hitting triggers. |

##### Returns

| Type | Description |
| --- | --- |
| System.Int32 | The number of rays which reported a hit, which will match the number of non-null entries in the hit array. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsArcRaycast_ArcRaycast_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsArcRaycast_ArcRaycast_Transform_System_Nullable_RaycastHit____System_Single_System_Single_System_Int32_QueryTriggerInteraction_"></a>

#### ArcRaycast(Transform, Nullable&lt;RaycastHit&gt;[], Single, Single, Int32, QueryTriggerInteraction)

Perform multiple raycasts given by the length of the hits array evenly spread across the angle given.

##### Declaration

```csharp
public static int ArcRaycast(this Transform position, RaycastHit? [] hits, float angle = 360F, float distance = 3.40282347E+38F, int mask = -5, QueryTriggerInteraction triggers = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Transform | position | The starting position of the cast which will be cast in its forward direction. |
| System.Nullable&lt;RaycastHit&gt;[] | hits | The hits detected from the arc, stored from left to right. |
| System.Single | angle | The angle of the arc in degrees. |
| System.Single | distance | The distance for the casts. |
| System.Int32 | mask | The optional layer mask. |
| QueryTriggerInteraction | triggers | How the casts should handle hitting triggers. |

##### Returns

| Type | Description |
| --- | --- |
| System.Int32 | The number of rays which reported a hit, which will match the number of non-null entries in the hit array. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsArcRaycast_ArcRaycast_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsArcRaycast_ArcRaycast_Transform_Transform_System_Nullable_RaycastHit____System_Single_System_Single_System_Int32_QueryTriggerInteraction_"></a>

#### ArcRaycast(Transform, Transform, Nullable&lt;RaycastHit&gt;[], Single, Single, Int32, QueryTriggerInteraction)

Perform multiple raycasts given by the length of the hits array evenly spread across the angle given.

##### Declaration

```csharp
public static int ArcRaycast(this Transform position, Transform direction, RaycastHit? [] hits, float angle = 360F, float distance = 3.40282347E+38F, int mask = -5, QueryTriggerInteraction triggers = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Transform | position | The starting position of the cast. |
| Transform | direction | The direction denoting the center of the arc of casts. |
| System.Nullable&lt;RaycastHit&gt;[] | hits | The hits detected from the arc, stored from left to right. |
| System.Single | angle | The angle of the arc in degrees. |
| System.Single | distance | The distance for the casts. |
| System.Int32 | mask | The optional layer mask. |
| QueryTriggerInteraction | triggers | How the casts should handle hitting triggers. |

##### Returns

| Type | Description |
| --- | --- |
| System.Int32 | The number of rays which reported a hit, which will match the number of non-null entries in the hit array. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsArcRaycast_ArcRaycast_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsArcRaycast_ArcRaycast_Transform_Vector2_System_Nullable_RaycastHit____System_Single_System_Single_System_Int32_QueryTriggerInteraction_"></a>

#### ArcRaycast(Transform, Vector2, Nullable&lt;RaycastHit&gt;[], Single, Single, Int32, QueryTriggerInteraction)

Perform multiple raycasts given by the length of the hits array evenly spread across the angle given.

##### Declaration

```csharp
public static int ArcRaycast(this Transform position, Vector2 direction, RaycastHit? [] hits, float angle = 360F, float distance = 3.40282347E+38F, int mask = -5, QueryTriggerInteraction triggers = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Transform | position | The starting position of the cast. |
| Vector2 | direction | The direction denoting the center of the arc of casts. |
| System.Nullable&lt;RaycastHit&gt;[] | hits | The hits detected from the arc, stored from left to right. |
| System.Single | angle | The angle of the arc in degrees. |
| System.Single | distance | The distance for the casts. |
| System.Int32 | mask | The optional layer mask. |
| QueryTriggerInteraction | triggers | How the casts should handle hitting triggers. |

##### Returns

| Type | Description |
| --- | --- |
| System.Int32 | The number of rays which reported a hit, which will match the number of non-null entries in the hit array. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsArcRaycast_ArcRaycast_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsArcRaycast_ArcRaycast_Transform_Vector3_System_Nullable_RaycastHit____System_Single_System_Single_System_Int32_QueryTriggerInteraction_"></a>

#### ArcRaycast(Transform, Vector3, Nullable&lt;RaycastHit&gt;[], Single, Single, Int32, QueryTriggerInteraction)

Perform multiple raycasts given by the length of the hits array evenly spread across the angle given.

##### Declaration

```csharp
public static int ArcRaycast(this Transform position, Vector3 direction, RaycastHit? [] hits, float angle = 360F, float distance = 3.40282347E+38F, int mask = -5, QueryTriggerInteraction triggers = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Transform | position | The starting position of the cast. |
| Vector3 | direction | The direction denoting the center of the arc of casts. |
| System.Nullable&lt;RaycastHit&gt;[] | hits | The hits detected from the arc, stored from left to right. |
| System.Single | angle | The angle of the arc in degrees. |
| System.Single | distance | The distance for the casts. |
| System.Int32 | mask | The optional layer mask. |
| QueryTriggerInteraction | triggers | How the casts should handle hitting triggers. |

##### Returns

| Type | Description |
| --- | --- |
| System.Int32 | The number of rays which reported a hit, which will match the number of non-null entries in the hit array. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsArcRaycast_ArcRaycast_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsArcRaycast_ArcRaycast_Vector2_Component_System_Nullable_RaycastHit____System_Single_System_Single_System_Int32_QueryTriggerInteraction_"></a>

#### ArcRaycast(Vector2, Component, Nullable&lt;RaycastHit&gt;[], Single, Single, Int32, QueryTriggerInteraction)

Perform multiple raycasts given by the length of the hits array evenly spread across the angle given.

##### Declaration

```csharp
public static int ArcRaycast(this Vector2 position, Component direction, RaycastHit? [] hits, float angle = 360F, float distance = 3.40282347E+38F, int mask = -5, QueryTriggerInteraction triggers = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector2 | position | The starting position of the cast. |
| Component | direction | The direction denoting the center of the arc of casts. |
| System.Nullable&lt;RaycastHit&gt;[] | hits | The hits detected from the arc, stored from left to right. |
| System.Single | angle | The angle of the arc in degrees. |
| System.Single | distance | The distance for the casts. |
| System.Int32 | mask | The optional layer mask. |
| QueryTriggerInteraction | triggers | How the casts should handle hitting triggers. |

##### Returns

| Type | Description |
| --- | --- |
| System.Int32 | The number of rays which reported a hit, which will match the number of non-null entries in the hit array. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsArcRaycast_ArcRaycast_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsArcRaycast_ArcRaycast_Vector2_GameObject_System_Nullable_RaycastHit____System_Single_System_Single_System_Int32_QueryTriggerInteraction_"></a>

#### ArcRaycast(Vector2, GameObject, Nullable&lt;RaycastHit&gt;[], Single, Single, Int32, QueryTriggerInteraction)

Perform multiple raycasts given by the length of the hits array evenly spread across the angle given.

##### Declaration

```csharp
public static int ArcRaycast(this Vector2 position, GameObject direction, RaycastHit? [] hits, float angle = 360F, float distance = 3.40282347E+38F, int mask = -5, QueryTriggerInteraction triggers = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector2 | position | The starting position of the cast. |
| GameObject | direction | The direction denoting the center of the arc of casts. |
| System.Nullable&lt;RaycastHit&gt;[] | hits | The hits detected from the arc, stored from left to right. |
| System.Single | angle | The angle of the arc in degrees. |
| System.Single | distance | The distance for the casts. |
| System.Int32 | mask | The optional layer mask. |
| QueryTriggerInteraction | triggers | How the casts should handle hitting triggers. |

##### Returns

| Type | Description |
| --- | --- |
| System.Int32 | The number of rays which reported a hit, which will match the number of non-null entries in the hit array. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsArcRaycast_ArcRaycast_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsArcRaycast_ArcRaycast_Vector2_Transform_System_Nullable_RaycastHit____System_Single_System_Single_System_Int32_QueryTriggerInteraction_"></a>

#### ArcRaycast(Vector2, Transform, Nullable&lt;RaycastHit&gt;[], Single, Single, Int32, QueryTriggerInteraction)

Perform multiple raycasts given by the length of the hits array evenly spread across the angle given.

##### Declaration

```csharp
public static int ArcRaycast(this Vector2 position, Transform direction, RaycastHit? [] hits, float angle = 360F, float distance = 3.40282347E+38F, int mask = -5, QueryTriggerInteraction triggers = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector2 | position | The starting position of the cast. |
| Transform | direction | The direction denoting the center of the arc of casts. |
| System.Nullable&lt;RaycastHit&gt;[] | hits | The hits detected from the arc, stored from left to right. |
| System.Single | angle | The angle of the arc in degrees. |
| System.Single | distance | The distance for the casts. |
| System.Int32 | mask | The optional layer mask. |
| QueryTriggerInteraction | triggers | How the casts should handle hitting triggers. |

##### Returns

| Type | Description |
| --- | --- |
| System.Int32 | The number of rays which reported a hit, which will match the number of non-null entries in the hit array. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsArcRaycast_ArcRaycast_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsArcRaycast_ArcRaycast_Vector2_Vector2_System_Nullable_RaycastHit____System_Single_System_Single_System_Int32_QueryTriggerInteraction_"></a>

#### ArcRaycast(Vector2, Vector2, Nullable&lt;RaycastHit&gt;[], Single, Single, Int32, QueryTriggerInteraction)

Perform multiple raycasts given by the length of the hits array evenly spread across the angle given.

##### Declaration

```csharp
public static int ArcRaycast(this Vector2 position, Vector2 direction, RaycastHit? [] hits, float angle = 360F, float distance = 3.40282347E+38F, int mask = -5, QueryTriggerInteraction triggers = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector2 | position | The starting position of the cast. |
| Vector2 | direction | The direction denoting the center of the arc of casts. |
| System.Nullable&lt;RaycastHit&gt;[] | hits | The hits detected from the arc, stored from left to right. |
| System.Single | angle | The angle of the arc in degrees. |
| System.Single | distance | The distance for the casts. |
| System.Int32 | mask | The optional layer mask. |
| QueryTriggerInteraction | triggers | How the casts should handle hitting triggers. |

##### Returns

| Type | Description |
| --- | --- |
| System.Int32 | The number of rays which reported a hit, which will match the number of non-null entries in the hit array. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsArcRaycast_ArcRaycast_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsArcRaycast_ArcRaycast_Vector2_Vector3_System_Nullable_RaycastHit____System_Single_System_Single_System_Int32_QueryTriggerInteraction_"></a>

#### ArcRaycast(Vector2, Vector3, Nullable&lt;RaycastHit&gt;[], Single, Single, Int32, QueryTriggerInteraction)

Perform multiple raycasts given by the length of the hits array evenly spread across the angle given.

##### Declaration

```csharp
public static int ArcRaycast(this Vector2 position, Vector3 direction, RaycastHit? [] hits, float angle = 360F, float distance = 3.40282347E+38F, int mask = -5, QueryTriggerInteraction triggers = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector2 | position | The starting position of the cast. |
| Vector3 | direction | The direction denoting the center of the arc of casts. |
| System.Nullable&lt;RaycastHit&gt;[] | hits | The hits detected from the arc, stored from left to right. |
| System.Single | angle | The angle of the arc in degrees. |
| System.Single | distance | The distance for the casts. |
| System.Int32 | mask | The optional layer mask. |
| QueryTriggerInteraction | triggers | How the casts should handle hitting triggers. |

##### Returns

| Type | Description |
| --- | --- |
| System.Int32 | The number of rays which reported a hit, which will match the number of non-null entries in the hit array. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsArcRaycast_ArcRaycast_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsArcRaycast_ArcRaycast_Vector3_Component_System_Nullable_RaycastHit____System_Single_System_Single_System_Int32_QueryTriggerInteraction_"></a>

#### ArcRaycast(Vector3, Component, Nullable&lt;RaycastHit&gt;[], Single, Single, Int32, QueryTriggerInteraction)

Perform multiple raycasts given by the length of the hits array evenly spread across the angle given.

##### Declaration

```csharp
public static int ArcRaycast(this Vector3 position, Component direction, RaycastHit? [] hits, float angle = 360F, float distance = 3.40282347E+38F, int mask = -5, QueryTriggerInteraction triggers = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector3 | position | The starting position of the cast. |
| Component | direction | The direction denoting the center of the arc of casts. |
| System.Nullable&lt;RaycastHit&gt;[] | hits | The hits detected from the arc, stored from left to right. |
| System.Single | angle | The angle of the arc in degrees. |
| System.Single | distance | The distance for the casts. |
| System.Int32 | mask | The optional layer mask. |
| QueryTriggerInteraction | triggers | How the casts should handle hitting triggers. |

##### Returns

| Type | Description |
| --- | --- |
| System.Int32 | The number of rays which reported a hit, which will match the number of non-null entries in the hit array. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsArcRaycast_ArcRaycast_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsArcRaycast_ArcRaycast_Vector3_GameObject_System_Nullable_RaycastHit____System_Single_System_Single_System_Int32_QueryTriggerInteraction_"></a>

#### ArcRaycast(Vector3, GameObject, Nullable&lt;RaycastHit&gt;[], Single, Single, Int32, QueryTriggerInteraction)

Perform multiple raycasts given by the length of the hits array evenly spread across the angle given.

##### Declaration

```csharp
public static int ArcRaycast(this Vector3 position, GameObject direction, RaycastHit? [] hits, float angle = 360F, float distance = 3.40282347E+38F, int mask = -5, QueryTriggerInteraction triggers = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector3 | position | The starting position of the cast. |
| GameObject | direction | The direction denoting the center of the arc of casts. |
| System.Nullable&lt;RaycastHit&gt;[] | hits | The hits detected from the arc, stored from left to right. |
| System.Single | angle | The angle of the arc in degrees. |
| System.Single | distance | The distance for the casts. |
| System.Int32 | mask | The optional layer mask. |
| QueryTriggerInteraction | triggers | How the casts should handle hitting triggers. |

##### Returns

| Type | Description |
| --- | --- |
| System.Int32 | The number of rays which reported a hit, which will match the number of non-null entries in the hit array. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsArcRaycast_ArcRaycast_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsArcRaycast_ArcRaycast_Vector3_Transform_System_Nullable_RaycastHit____System_Single_System_Single_System_Int32_QueryTriggerInteraction_"></a>

#### ArcRaycast(Vector3, Transform, Nullable&lt;RaycastHit&gt;[], Single, Single, Int32, QueryTriggerInteraction)

Perform multiple raycasts given by the length of the hits array evenly spread across the angle given.

##### Declaration

```csharp
public static int ArcRaycast(this Vector3 position, Transform direction, RaycastHit? [] hits, float angle = 360F, float distance = 3.40282347E+38F, int mask = -5, QueryTriggerInteraction triggers = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector3 | position | The starting position of the cast. |
| Transform | direction | The direction denoting the center of the arc of casts. |
| System.Nullable&lt;RaycastHit&gt;[] | hits | The hits detected from the arc, stored from left to right. |
| System.Single | angle | The angle of the arc in degrees. |
| System.Single | distance | The distance for the casts. |
| System.Int32 | mask | The optional layer mask. |
| QueryTriggerInteraction | triggers | How the casts should handle hitting triggers. |

##### Returns

| Type | Description |
| --- | --- |
| System.Int32 | The number of rays which reported a hit, which will match the number of non-null entries in the hit array. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsArcRaycast_ArcRaycast_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsArcRaycast_ArcRaycast_Vector3_Vector2_System_Nullable_RaycastHit____System_Single_System_Single_System_Int32_QueryTriggerInteraction_"></a>

#### ArcRaycast(Vector3, Vector2, Nullable&lt;RaycastHit&gt;[], Single, Single, Int32, QueryTriggerInteraction)

Perform multiple raycasts given by the length of the hits array evenly spread across the angle given.

##### Declaration

```csharp
public static int ArcRaycast(this Vector3 position, Vector2 direction, RaycastHit? [] hits, float angle = 360F, float distance = 3.40282347E+38F, int mask = -5, QueryTriggerInteraction triggers = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector3 | position | The starting position of the cast. |
| Vector2 | direction | The direction denoting the center of the arc of casts. |
| System.Nullable&lt;RaycastHit&gt;[] | hits | The hits detected from the arc, stored from left to right. |
| System.Single | angle | The angle of the arc in degrees. |
| System.Single | distance | The distance for the casts. |
| System.Int32 | mask | The optional layer mask. |
| QueryTriggerInteraction | triggers | How the casts should handle hitting triggers. |

##### Returns

| Type | Description |
| --- | --- |
| System.Int32 | The number of rays which reported a hit, which will match the number of non-null entries in the hit array. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsArcRaycast_ArcRaycast_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsArcRaycast_ArcRaycast_Vector3_Vector3_System_Nullable_RaycastHit____System_Single_System_Single_System_Int32_QueryTriggerInteraction_"></a>

#### ArcRaycast(Vector3, Vector3, Nullable&lt;RaycastHit&gt;[], Single, Single, Int32, QueryTriggerInteraction)

Perform multiple raycasts given by the length of the hits array evenly spread across the angle given.

##### Declaration

```csharp
public static int ArcRaycast(this Vector3 position, Vector3 direction, RaycastHit? [] hits, float angle = 360F, float distance = 3.40282347E+38F, int mask = -5, QueryTriggerInteraction triggers = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector3 | position | The starting position of the cast. |
| Vector3 | direction | The direction denoting the center of the arc of casts. |
| System.Nullable&lt;RaycastHit&gt;[] | hits | The hits detected from the arc, stored from left to right. |
| System.Single | angle | The angle of the arc in degrees. |
| System.Single | distance | The distance for the casts. |
| System.Int32 | mask | The optional layer mask. |
| QueryTriggerInteraction | triggers | How the casts should handle hitting triggers. |

##### Returns

| Type | Description |
| --- | --- |
| System.Int32 | The number of rays which reported a hit, which will match the number of non-null entries in the hit array. |