<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsArcSphereCast"></a>

# Class KaijuAgentsArcSphereCast

Extension methods to perform sphere casting along an arc. Any [Vector2](https://docs.unity.com/en-us/engine/latest/script-reference/unityengine/vector2 "Vector2") values will be expanded via the [Expand(Vector2)](KaijuSolutions.Agents.Extensions.KaijuAgentsExpand.md#KaijuSolutions_Agents_Extensions_KaijuAgentsExpand_Expand_Vector2_ "KaijuAgentsExpand.Expand(Vector2);") method.

##### Inheritance

System.Object

KaijuAgentsArcSphereCast

###### **Namespace**: [KaijuSolutions.Agents.Extensions](KaijuSolutions.Agents.Extensions.md "KaijuSolutions.Agents.Extensions")

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsArcSphereCast_syntax"></a>

##### Syntax

```csharp
public static class KaijuAgentsArcSphereCast
```

<a id="methods"></a>

### Methods

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsArcSphereCast_ArcSphereCast_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsArcSphereCast_ArcSphereCast_Component_Component_System_Single_System_Nullable_RaycastHit____System_Single_System_Single_System_Int32_QueryTriggerInteraction_"></a>

#### ArcSphereCast(Component, Component, Single, Nullable&lt;RaycastHit&gt;[], Single, Single, Int32, QueryTriggerInteraction)

Perform multiple sphere casts given by the length of the hits array evenly spread across the angle given.

##### Declaration

```csharp
public static int ArcSphereCast(this Component position, Component direction, float radius, RaycastHit? [] hits, float angle = 360F, float distance = 3.40282347E+38F, int mask = -5, QueryTriggerInteraction triggers = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Component | position | The starting position of the cast. |
| Component | direction | The direction denoting the center of the arc of casts. |
| System.Single | radius | The radius of the cast. |
| System.Nullable&lt;RaycastHit&gt;[] | hits | The hits detected from the arc, stored from left to right. |
| System.Single | angle | The angle of the arc in degrees. |
| System.Single | distance | The distance for the casts. |
| System.Int32 | mask | The optional layer mask. |
| QueryTriggerInteraction | triggers | How the casts should handle hitting triggers. |

##### Returns

| Type | Description |
| --- | --- |
| System.Int32 | The number of rays which reported a hit, which will match the number of non-null entries in the hit array. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsArcSphereCast_ArcSphereCast_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsArcSphereCast_ArcSphereCast_Component_GameObject_System_Single_System_Nullable_RaycastHit____System_Single_System_Single_System_Int32_QueryTriggerInteraction_"></a>

#### ArcSphereCast(Component, GameObject, Single, Nullable&lt;RaycastHit&gt;[], Single, Single, Int32, QueryTriggerInteraction)

Perform multiple sphere casts given by the length of the hits array evenly spread across the angle given.

##### Declaration

```csharp
public static int ArcSphereCast(this Component position, GameObject direction, float radius, RaycastHit? [] hits, float angle = 360F, float distance = 3.40282347E+38F, int mask = -5, QueryTriggerInteraction triggers = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Component | position | The starting position of the cast. |
| GameObject | direction | The direction denoting the center of the arc of casts. |
| System.Single | radius | The radius of the cast. |
| System.Nullable&lt;RaycastHit&gt;[] | hits | The hits detected from the arc, stored from left to right. |
| System.Single | angle | The angle of the arc in degrees. |
| System.Single | distance | The distance for the casts. |
| System.Int32 | mask | The optional layer mask. |
| QueryTriggerInteraction | triggers | How the casts should handle hitting triggers. |

##### Returns

| Type | Description |
| --- | --- |
| System.Int32 | The number of rays which reported a hit, which will match the number of non-null entries in the hit array. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsArcSphereCast_ArcSphereCast_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsArcSphereCast_ArcSphereCast_Component_System_Single_System_Nullable_RaycastHit____System_Single_System_Single_System_Int32_QueryTriggerInteraction_"></a>

#### ArcSphereCast(Component, Single, Nullable&lt;RaycastHit&gt;[], Single, Single, Int32, QueryTriggerInteraction)

Perform multiple sphere casts given by the length of the hits array evenly spread across the angle given.

##### Declaration

```csharp
public static int ArcSphereCast(this Component position, float radius, RaycastHit? [] hits, float angle = 360F, float distance = 3.40282347E+38F, int mask = -5, QueryTriggerInteraction triggers = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Component | position | The starting position of the cast which will be cast in its forward direction. |
| System.Single | radius | The radius of the cast. |
| System.Nullable&lt;RaycastHit&gt;[] | hits | The hits detected from the arc, stored from left to right. |
| System.Single | angle | The angle of the arc in degrees. |
| System.Single | distance | The distance for the casts. |
| System.Int32 | mask | The optional layer mask. |
| QueryTriggerInteraction | triggers | How the casts should handle hitting triggers. |

##### Returns

| Type | Description |
| --- | --- |
| System.Int32 | The number of rays which reported a hit, which will match the number of non-null entries in the hit array. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsArcSphereCast_ArcSphereCast_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsArcSphereCast_ArcSphereCast_Component_Transform_System_Single_System_Nullable_RaycastHit____System_Single_System_Single_System_Int32_QueryTriggerInteraction_"></a>

#### ArcSphereCast(Component, Transform, Single, Nullable&lt;RaycastHit&gt;[], Single, Single, Int32, QueryTriggerInteraction)

Perform multiple sphere casts given by the length of the hits array evenly spread across the angle given.

##### Declaration

```csharp
public static int ArcSphereCast(this Component position, Transform direction, float radius, RaycastHit? [] hits, float angle = 360F, float distance = 3.40282347E+38F, int mask = -5, QueryTriggerInteraction triggers = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Component | position | The starting position of the cast. |
| Transform | direction | The direction denoting the center of the arc of casts. |
| System.Single | radius | The radius of the cast. |
| System.Nullable&lt;RaycastHit&gt;[] | hits | The hits detected from the arc, stored from left to right. |
| System.Single | angle | The angle of the arc in degrees. |
| System.Single | distance | The distance for the casts. |
| System.Int32 | mask | The optional layer mask. |
| QueryTriggerInteraction | triggers | How the casts should handle hitting triggers. |

##### Returns

| Type | Description |
| --- | --- |
| System.Int32 | The number of rays which reported a hit, which will match the number of non-null entries in the hit array. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsArcSphereCast_ArcSphereCast_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsArcSphereCast_ArcSphereCast_Component_Vector2_System_Single_System_Nullable_RaycastHit____System_Single_System_Single_System_Int32_QueryTriggerInteraction_"></a>

#### ArcSphereCast(Component, Vector2, Single, Nullable&lt;RaycastHit&gt;[], Single, Single, Int32, QueryTriggerInteraction)

Perform multiple sphere casts given by the length of the hits array evenly spread across the angle given.

##### Declaration

```csharp
public static int ArcSphereCast(this Component position, Vector2 direction, float radius, RaycastHit? [] hits, float angle = 360F, float distance = 3.40282347E+38F, int mask = -5, QueryTriggerInteraction triggers = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Component | position | The starting position of the cast. |
| Vector2 | direction | The direction denoting the center of the arc of casts. |
| System.Single | radius | The radius of the cast. |
| System.Nullable&lt;RaycastHit&gt;[] | hits | The hits detected from the arc, stored from left to right. |
| System.Single | angle | The angle of the arc in degrees. |
| System.Single | distance | The distance for the casts. |
| System.Int32 | mask | The optional layer mask. |
| QueryTriggerInteraction | triggers | How the casts should handle hitting triggers. |

##### Returns

| Type | Description |
| --- | --- |
| System.Int32 | The number of rays which reported a hit, which will match the number of non-null entries in the hit array. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsArcSphereCast_ArcSphereCast_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsArcSphereCast_ArcSphereCast_Component_Vector3_System_Single_System_Nullable_RaycastHit____System_Single_System_Single_System_Int32_QueryTriggerInteraction_"></a>

#### ArcSphereCast(Component, Vector3, Single, Nullable&lt;RaycastHit&gt;[], Single, Single, Int32, QueryTriggerInteraction)

Perform multiple sphere casts given by the length of the hits array evenly spread across the angle given.

##### Declaration

```csharp
public static int ArcSphereCast(this Component position, Vector3 direction, float radius, RaycastHit? [] hits, float angle = 360F, float distance = 3.40282347E+38F, int mask = -5, QueryTriggerInteraction triggers = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Component | position | The starting position of the cast. |
| Vector3 | direction | The direction denoting the center of the arc of casts. |
| System.Single | radius | The radius of the cast. |
| System.Nullable&lt;RaycastHit&gt;[] | hits | The hits detected from the arc, stored from left to right. |
| System.Single | angle | The angle of the arc in degrees. |
| System.Single | distance | The distance for the casts. |
| System.Int32 | mask | The optional layer mask. |
| QueryTriggerInteraction | triggers | How the casts should handle hitting triggers. |

##### Returns

| Type | Description |
| --- | --- |
| System.Int32 | The number of rays which reported a hit, which will match the number of non-null entries in the hit array. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsArcSphereCast_ArcSphereCast_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsArcSphereCast_ArcSphereCast_GameObject_Component_System_Single_System_Nullable_RaycastHit____System_Single_System_Single_System_Int32_QueryTriggerInteraction_"></a>

#### ArcSphereCast(GameObject, Component, Single, Nullable&lt;RaycastHit&gt;[], Single, Single, Int32, QueryTriggerInteraction)

Perform multiple sphere casts given by the length of the hits array evenly spread across the angle given.

##### Declaration

```csharp
public static int ArcSphereCast(this GameObject position, Component direction, float radius, RaycastHit? [] hits, float angle = 360F, float distance = 3.40282347E+38F, int mask = -5, QueryTriggerInteraction triggers = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| GameObject | position | The starting position of the cast. |
| Component | direction | The direction denoting the center of the arc of casts. |
| System.Single | radius | The radius of the cast. |
| System.Nullable&lt;RaycastHit&gt;[] | hits | The hits detected from the arc, stored from left to right. |
| System.Single | angle | The angle of the arc in degrees. |
| System.Single | distance | The distance for the casts. |
| System.Int32 | mask | The optional layer mask. |
| QueryTriggerInteraction | triggers | How the casts should handle hitting triggers. |

##### Returns

| Type | Description |
| --- | --- |
| System.Int32 | The number of rays which reported a hit, which will match the number of non-null entries in the hit array. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsArcSphereCast_ArcSphereCast_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsArcSphereCast_ArcSphereCast_GameObject_GameObject_System_Single_System_Nullable_RaycastHit____System_Single_System_Single_System_Int32_QueryTriggerInteraction_"></a>

#### ArcSphereCast(GameObject, GameObject, Single, Nullable&lt;RaycastHit&gt;[], Single, Single, Int32, QueryTriggerInteraction)

Perform multiple sphere casts given by the length of the hits array evenly spread across the angle given.

##### Declaration

```csharp
public static int ArcSphereCast(this GameObject position, GameObject direction, float radius, RaycastHit? [] hits, float angle = 360F, float distance = 3.40282347E+38F, int mask = -5, QueryTriggerInteraction triggers = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| GameObject | position | The starting position of the cast. |
| GameObject | direction | The direction denoting the center of the arc of casts. |
| System.Single | radius | The radius of the cast. |
| System.Nullable&lt;RaycastHit&gt;[] | hits | The hits detected from the arc, stored from left to right. |
| System.Single | angle | The angle of the arc in degrees. |
| System.Single | distance | The distance for the casts. |
| System.Int32 | mask | The optional layer mask. |
| QueryTriggerInteraction | triggers | How the casts should handle hitting triggers. |

##### Returns

| Type | Description |
| --- | --- |
| System.Int32 | The number of rays which reported a hit, which will match the number of non-null entries in the hit array. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsArcSphereCast_ArcSphereCast_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsArcSphereCast_ArcSphereCast_GameObject_System_Single_System_Nullable_RaycastHit____System_Single_System_Single_System_Int32_QueryTriggerInteraction_"></a>

#### ArcSphereCast(GameObject, Single, Nullable&lt;RaycastHit&gt;[], Single, Single, Int32, QueryTriggerInteraction)

Perform multiple sphere casts given by the length of the hits array evenly spread across the angle given.

##### Declaration

```csharp
public static int ArcSphereCast(this GameObject position, float radius, RaycastHit? [] hits, float angle = 360F, float distance = 3.40282347E+38F, int mask = -5, QueryTriggerInteraction triggers = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| GameObject | position | The starting position of the cast which will be cast in its forward direction. |
| System.Single | radius | The radius of the cast. |
| System.Nullable&lt;RaycastHit&gt;[] | hits | The hits detected from the arc, stored from left to right. |
| System.Single | angle | The angle of the arc in degrees. |
| System.Single | distance | The distance for the casts. |
| System.Int32 | mask | The optional layer mask. |
| QueryTriggerInteraction | triggers | How the casts should handle hitting triggers. |

##### Returns

| Type | Description |
| --- | --- |
| System.Int32 | The number of rays which reported a hit, which will match the number of non-null entries in the hit array. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsArcSphereCast_ArcSphereCast_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsArcSphereCast_ArcSphereCast_GameObject_Transform_System_Single_System_Nullable_RaycastHit____System_Single_System_Single_System_Int32_QueryTriggerInteraction_"></a>

#### ArcSphereCast(GameObject, Transform, Single, Nullable&lt;RaycastHit&gt;[], Single, Single, Int32, QueryTriggerInteraction)

Perform multiple sphere casts given by the length of the hits array evenly spread across the angle given.

##### Declaration

```csharp
public static int ArcSphereCast(this GameObject position, Transform direction, float radius, RaycastHit? [] hits, float angle = 360F, float distance = 3.40282347E+38F, int mask = -5, QueryTriggerInteraction triggers = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| GameObject | position | The starting position of the cast. |
| Transform | direction | The direction denoting the center of the arc of casts. |
| System.Single | radius | The radius of the cast. |
| System.Nullable&lt;RaycastHit&gt;[] | hits | The hits detected from the arc, stored from left to right. |
| System.Single | angle | The angle of the arc in degrees. |
| System.Single | distance | The distance for the casts. |
| System.Int32 | mask | The optional layer mask. |
| QueryTriggerInteraction | triggers | How the casts should handle hitting triggers. |

##### Returns

| Type | Description |
| --- | --- |
| System.Int32 | The number of rays which reported a hit, which will match the number of non-null entries in the hit array. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsArcSphereCast_ArcSphereCast_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsArcSphereCast_ArcSphereCast_GameObject_Vector2_System_Single_System_Nullable_RaycastHit____System_Single_System_Single_System_Int32_QueryTriggerInteraction_"></a>

#### ArcSphereCast(GameObject, Vector2, Single, Nullable&lt;RaycastHit&gt;[], Single, Single, Int32, QueryTriggerInteraction)

Perform multiple sphere casts given by the length of the hits array evenly spread across the angle given.

##### Declaration

```csharp
public static int ArcSphereCast(this GameObject position, Vector2 direction, float radius, RaycastHit? [] hits, float angle = 360F, float distance = 3.40282347E+38F, int mask = -5, QueryTriggerInteraction triggers = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| GameObject | position | The starting position of the cast. |
| Vector2 | direction | The direction denoting the center of the arc of casts. |
| System.Single | radius | The radius of the cast. |
| System.Nullable&lt;RaycastHit&gt;[] | hits | The hits detected from the arc, stored from left to right. |
| System.Single | angle | The angle of the arc in degrees. |
| System.Single | distance | The distance for the casts. |
| System.Int32 | mask | The optional layer mask. |
| QueryTriggerInteraction | triggers | How the casts should handle hitting triggers. |

##### Returns

| Type | Description |
| --- | --- |
| System.Int32 | The number of rays which reported a hit, which will match the number of non-null entries in the hit array. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsArcSphereCast_ArcSphereCast_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsArcSphereCast_ArcSphereCast_GameObject_Vector3_System_Single_System_Nullable_RaycastHit____System_Single_System_Single_System_Int32_QueryTriggerInteraction_"></a>

#### ArcSphereCast(GameObject, Vector3, Single, Nullable&lt;RaycastHit&gt;[], Single, Single, Int32, QueryTriggerInteraction)

Perform multiple sphere casts given by the length of the hits array evenly spread across the angle given.

##### Declaration

```csharp
public static int ArcSphereCast(this GameObject position, Vector3 direction, float radius, RaycastHit? [] hits, float angle = 360F, float distance = 3.40282347E+38F, int mask = -5, QueryTriggerInteraction triggers = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| GameObject | position | The starting position of the cast. |
| Vector3 | direction | The direction denoting the center of the arc of casts. |
| System.Single | radius | The radius of the cast. |
| System.Nullable&lt;RaycastHit&gt;[] | hits | The hits detected from the arc, stored from left to right. |
| System.Single | angle | The angle of the arc in degrees. |
| System.Single | distance | The distance for the casts. |
| System.Int32 | mask | The optional layer mask. |
| QueryTriggerInteraction | triggers | How the casts should handle hitting triggers. |

##### Returns

| Type | Description |
| --- | --- |
| System.Int32 | The number of rays which reported a hit, which will match the number of non-null entries in the hit array. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsArcSphereCast_ArcSphereCast_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsArcSphereCast_ArcSphereCast_Transform_Component_System_Single_System_Nullable_RaycastHit____System_Single_System_Single_System_Int32_QueryTriggerInteraction_"></a>

#### ArcSphereCast(Transform, Component, Single, Nullable&lt;RaycastHit&gt;[], Single, Single, Int32, QueryTriggerInteraction)

Perform multiple sphere casts given by the length of the hits array evenly spread across the angle given.

##### Declaration

```csharp
public static int ArcSphereCast(this Transform position, Component direction, float radius, RaycastHit? [] hits, float angle = 360F, float distance = 3.40282347E+38F, int mask = -5, QueryTriggerInteraction triggers = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Transform | position | The starting position of the cast. |
| Component | direction | The direction denoting the center of the arc of casts. |
| System.Single | radius | The radius of the cast. |
| System.Nullable&lt;RaycastHit&gt;[] | hits | The hits detected from the arc, stored from left to right. |
| System.Single | angle | The angle of the arc in degrees. |
| System.Single | distance | The distance for the casts. |
| System.Int32 | mask | The optional layer mask. |
| QueryTriggerInteraction | triggers | How the casts should handle hitting triggers. |

##### Returns

| Type | Description |
| --- | --- |
| System.Int32 | The number of rays which reported a hit, which will match the number of non-null entries in the hit array. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsArcSphereCast_ArcSphereCast_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsArcSphereCast_ArcSphereCast_Transform_GameObject_System_Single_System_Nullable_RaycastHit____System_Single_System_Single_System_Int32_QueryTriggerInteraction_"></a>

#### ArcSphereCast(Transform, GameObject, Single, Nullable&lt;RaycastHit&gt;[], Single, Single, Int32, QueryTriggerInteraction)

Perform multiple sphere casts given by the length of the hits array evenly spread across the angle given.

##### Declaration

```csharp
public static int ArcSphereCast(this Transform position, GameObject direction, float radius, RaycastHit? [] hits, float angle = 360F, float distance = 3.40282347E+38F, int mask = -5, QueryTriggerInteraction triggers = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Transform | position | The starting position of the cast. |
| GameObject | direction | The direction denoting the center of the arc of casts. |
| System.Single | radius | The radius of the cast. |
| System.Nullable&lt;RaycastHit&gt;[] | hits | The hits detected from the arc, stored from left to right. |
| System.Single | angle | The angle of the arc in degrees. |
| System.Single | distance | The distance for the casts. |
| System.Int32 | mask | The optional layer mask. |
| QueryTriggerInteraction | triggers | How the casts should handle hitting triggers. |

##### Returns

| Type | Description |
| --- | --- |
| System.Int32 | The number of rays which reported a hit, which will match the number of non-null entries in the hit array. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsArcSphereCast_ArcSphereCast_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsArcSphereCast_ArcSphereCast_Transform_System_Single_System_Nullable_RaycastHit____System_Single_System_Single_System_Int32_QueryTriggerInteraction_"></a>

#### ArcSphereCast(Transform, Single, Nullable&lt;RaycastHit&gt;[], Single, Single, Int32, QueryTriggerInteraction)

Perform multiple sphere casts given by the length of the hits array evenly spread across the angle given.

##### Declaration

```csharp
public static int ArcSphereCast(this Transform position, float radius, RaycastHit? [] hits, float angle = 360F, float distance = 3.40282347E+38F, int mask = -5, QueryTriggerInteraction triggers = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Transform | position | The starting position of the cast which will be cast in its forward direction. |
| System.Single | radius | The radius of the cast. |
| System.Nullable&lt;RaycastHit&gt;[] | hits | The hits detected from the arc, stored from left to right. |
| System.Single | angle | The angle of the arc in degrees. |
| System.Single | distance | The distance for the casts. |
| System.Int32 | mask | The optional layer mask. |
| QueryTriggerInteraction | triggers | How the casts should handle hitting triggers. |

##### Returns

| Type | Description |
| --- | --- |
| System.Int32 | The number of rays which reported a hit, which will match the number of non-null entries in the hit array. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsArcSphereCast_ArcSphereCast_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsArcSphereCast_ArcSphereCast_Transform_Transform_System_Single_System_Nullable_RaycastHit____System_Single_System_Single_System_Int32_QueryTriggerInteraction_"></a>

#### ArcSphereCast(Transform, Transform, Single, Nullable&lt;RaycastHit&gt;[], Single, Single, Int32, QueryTriggerInteraction)

Perform multiple sphere casts given by the length of the hits array evenly spread across the angle given.

##### Declaration

```csharp
public static int ArcSphereCast(this Transform position, Transform direction, float radius, RaycastHit? [] hits, float angle = 360F, float distance = 3.40282347E+38F, int mask = -5, QueryTriggerInteraction triggers = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Transform | position | The starting position of the cast. |
| Transform | direction | The direction denoting the center of the arc of casts. |
| System.Single | radius | The radius of the cast. |
| System.Nullable&lt;RaycastHit&gt;[] | hits | The hits detected from the arc, stored from left to right. |
| System.Single | angle | The angle of the arc in degrees. |
| System.Single | distance | The distance for the casts. |
| System.Int32 | mask | The optional layer mask. |
| QueryTriggerInteraction | triggers | How the casts should handle hitting triggers. |

##### Returns

| Type | Description |
| --- | --- |
| System.Int32 | The number of rays which reported a hit, which will match the number of non-null entries in the hit array. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsArcSphereCast_ArcSphereCast_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsArcSphereCast_ArcSphereCast_Transform_Vector2_System_Single_System_Nullable_RaycastHit____System_Single_System_Single_System_Int32_QueryTriggerInteraction_"></a>

#### ArcSphereCast(Transform, Vector2, Single, Nullable&lt;RaycastHit&gt;[], Single, Single, Int32, QueryTriggerInteraction)

Perform multiple sphere casts given by the length of the hits array evenly spread across the angle given.

##### Declaration

```csharp
public static int ArcSphereCast(this Transform position, Vector2 direction, float radius, RaycastHit? [] hits, float angle = 360F, float distance = 3.40282347E+38F, int mask = -5, QueryTriggerInteraction triggers = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Transform | position | The starting position of the cast. |
| Vector2 | direction | The direction denoting the center of the arc of casts. |
| System.Single | radius | The radius of the cast. |
| System.Nullable&lt;RaycastHit&gt;[] | hits | The hits detected from the arc, stored from left to right. |
| System.Single | angle | The angle of the arc in degrees. |
| System.Single | distance | The distance for the casts. |
| System.Int32 | mask | The optional layer mask. |
| QueryTriggerInteraction | triggers | How the casts should handle hitting triggers. |

##### Returns

| Type | Description |
| --- | --- |
| System.Int32 | The number of rays which reported a hit, which will match the number of non-null entries in the hit array. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsArcSphereCast_ArcSphereCast_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsArcSphereCast_ArcSphereCast_Transform_Vector3_System_Single_System_Nullable_RaycastHit____System_Single_System_Single_System_Int32_QueryTriggerInteraction_"></a>

#### ArcSphereCast(Transform, Vector3, Single, Nullable&lt;RaycastHit&gt;[], Single, Single, Int32, QueryTriggerInteraction)

Perform multiple sphere casts given by the length of the hits array evenly spread across the angle given.

##### Declaration

```csharp
public static int ArcSphereCast(this Transform position, Vector3 direction, float radius, RaycastHit? [] hits, float angle = 360F, float distance = 3.40282347E+38F, int mask = -5, QueryTriggerInteraction triggers = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Transform | position | The starting position of the cast. |
| Vector3 | direction | The direction denoting the center of the arc of casts. |
| System.Single | radius | The radius of the cast. |
| System.Nullable&lt;RaycastHit&gt;[] | hits | The hits detected from the arc, stored from left to right. |
| System.Single | angle | The angle of the arc in degrees. |
| System.Single | distance | The distance for the casts. |
| System.Int32 | mask | The optional layer mask. |
| QueryTriggerInteraction | triggers | How the casts should handle hitting triggers. |

##### Returns

| Type | Description |
| --- | --- |
| System.Int32 | The number of rays which reported a hit, which will match the number of non-null entries in the hit array. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsArcSphereCast_ArcSphereCast_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsArcSphereCast_ArcSphereCast_Vector2_Component_System_Single_System_Nullable_RaycastHit____System_Single_System_Single_System_Int32_QueryTriggerInteraction_"></a>

#### ArcSphereCast(Vector2, Component, Single, Nullable&lt;RaycastHit&gt;[], Single, Single, Int32, QueryTriggerInteraction)

Perform multiple sphere casts given by the length of the hits array evenly spread across the angle given.

##### Declaration

```csharp
public static int ArcSphereCast(this Vector2 position, Component direction, float radius, RaycastHit? [] hits, float angle = 360F, float distance = 3.40282347E+38F, int mask = -5, QueryTriggerInteraction triggers = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector2 | position | The starting position of the cast. |
| Component | direction | The direction denoting the center of the arc of casts. |
| System.Single | radius | The radius of the cast. |
| System.Nullable&lt;RaycastHit&gt;[] | hits | The hits detected from the arc, stored from left to right. |
| System.Single | angle | The angle of the arc in degrees. |
| System.Single | distance | The distance for the casts. |
| System.Int32 | mask | The optional layer mask. |
| QueryTriggerInteraction | triggers | How the casts should handle hitting triggers. |

##### Returns

| Type | Description |
| --- | --- |
| System.Int32 | The number of rays which reported a hit, which will match the number of non-null entries in the hit array. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsArcSphereCast_ArcSphereCast_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsArcSphereCast_ArcSphereCast_Vector2_GameObject_System_Single_System_Nullable_RaycastHit____System_Single_System_Single_System_Int32_QueryTriggerInteraction_"></a>

#### ArcSphereCast(Vector2, GameObject, Single, Nullable&lt;RaycastHit&gt;[], Single, Single, Int32, QueryTriggerInteraction)

Perform multiple sphere casts given by the length of the hits array evenly spread across the angle given.

##### Declaration

```csharp
public static int ArcSphereCast(this Vector2 position, GameObject direction, float radius, RaycastHit? [] hits, float angle = 360F, float distance = 3.40282347E+38F, int mask = -5, QueryTriggerInteraction triggers = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector2 | position | The starting position of the cast. |
| GameObject | direction | The direction denoting the center of the arc of casts. |
| System.Single | radius | The radius of the cast. |
| System.Nullable&lt;RaycastHit&gt;[] | hits | The hits detected from the arc, stored from left to right. |
| System.Single | angle | The angle of the arc in degrees. |
| System.Single | distance | The distance for the casts. |
| System.Int32 | mask | The optional layer mask. |
| QueryTriggerInteraction | triggers | How the casts should handle hitting triggers. |

##### Returns

| Type | Description |
| --- | --- |
| System.Int32 | The number of rays which reported a hit, which will match the number of non-null entries in the hit array. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsArcSphereCast_ArcSphereCast_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsArcSphereCast_ArcSphereCast_Vector2_Transform_System_Single_System_Nullable_RaycastHit____System_Single_System_Single_System_Int32_QueryTriggerInteraction_"></a>

#### ArcSphereCast(Vector2, Transform, Single, Nullable&lt;RaycastHit&gt;[], Single, Single, Int32, QueryTriggerInteraction)

Perform multiple sphere casts given by the length of the hits array evenly spread across the angle given.

##### Declaration

```csharp
public static int ArcSphereCast(this Vector2 position, Transform direction, float radius, RaycastHit? [] hits, float angle = 360F, float distance = 3.40282347E+38F, int mask = -5, QueryTriggerInteraction triggers = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector2 | position | The starting position of the cast. |
| Transform | direction | The direction denoting the center of the arc of casts. |
| System.Single | radius | The radius of the cast. |
| System.Nullable&lt;RaycastHit&gt;[] | hits | The hits detected from the arc, stored from left to right. |
| System.Single | angle | The angle of the arc in degrees. |
| System.Single | distance | The distance for the casts. |
| System.Int32 | mask | The optional layer mask. |
| QueryTriggerInteraction | triggers | How the casts should handle hitting triggers. |

##### Returns

| Type | Description |
| --- | --- |
| System.Int32 | The number of rays which reported a hit, which will match the number of non-null entries in the hit array. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsArcSphereCast_ArcSphereCast_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsArcSphereCast_ArcSphereCast_Vector2_Vector2_System_Single_System_Nullable_RaycastHit____System_Single_System_Single_System_Int32_QueryTriggerInteraction_"></a>

#### ArcSphereCast(Vector2, Vector2, Single, Nullable&lt;RaycastHit&gt;[], Single, Single, Int32, QueryTriggerInteraction)

Perform multiple sphere casts given by the length of the hits array evenly spread across the angle given.

##### Declaration

```csharp
public static int ArcSphereCast(this Vector2 position, Vector2 direction, float radius, RaycastHit? [] hits, float angle = 360F, float distance = 3.40282347E+38F, int mask = -5, QueryTriggerInteraction triggers = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector2 | position | The starting position of the cast. |
| Vector2 | direction | The direction denoting the center of the arc of casts. |
| System.Single | radius | The radius of the cast. |
| System.Nullable&lt;RaycastHit&gt;[] | hits | The hits detected from the arc, stored from left to right. |
| System.Single | angle | The angle of the arc in degrees. |
| System.Single | distance | The distance for the casts. |
| System.Int32 | mask | The optional layer mask. |
| QueryTriggerInteraction | triggers | How the casts should handle hitting triggers. |

##### Returns

| Type | Description |
| --- | --- |
| System.Int32 | The number of rays which reported a hit, which will match the number of non-null entries in the hit array. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsArcSphereCast_ArcSphereCast_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsArcSphereCast_ArcSphereCast_Vector2_Vector3_System_Single_System_Nullable_RaycastHit____System_Single_System_Single_System_Int32_QueryTriggerInteraction_"></a>

#### ArcSphereCast(Vector2, Vector3, Single, Nullable&lt;RaycastHit&gt;[], Single, Single, Int32, QueryTriggerInteraction)

Perform multiple sphere casts given by the length of the hits array evenly spread across the angle given.

##### Declaration

```csharp
public static int ArcSphereCast(this Vector2 position, Vector3 direction, float radius, RaycastHit? [] hits, float angle = 360F, float distance = 3.40282347E+38F, int mask = -5, QueryTriggerInteraction triggers = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector2 | position | The starting position of the cast. |
| Vector3 | direction | The direction denoting the center of the arc of casts. |
| System.Single | radius | The radius of the cast. |
| System.Nullable&lt;RaycastHit&gt;[] | hits | The hits detected from the arc, stored from left to right. |
| System.Single | angle | The angle of the arc in degrees. |
| System.Single | distance | The distance for the casts. |
| System.Int32 | mask | The optional layer mask. |
| QueryTriggerInteraction | triggers | How the casts should handle hitting triggers. |

##### Returns

| Type | Description |
| --- | --- |
| System.Int32 | The number of rays which reported a hit, which will match the number of non-null entries in the hit array. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsArcSphereCast_ArcSphereCast_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsArcSphereCast_ArcSphereCast_Vector3_Component_System_Single_System_Nullable_RaycastHit____System_Single_System_Single_System_Int32_QueryTriggerInteraction_"></a>

#### ArcSphereCast(Vector3, Component, Single, Nullable&lt;RaycastHit&gt;[], Single, Single, Int32, QueryTriggerInteraction)

Perform multiple sphere casts given by the length of the hits array evenly spread across the angle given.

##### Declaration

```csharp
public static int ArcSphereCast(this Vector3 position, Component direction, float radius, RaycastHit? [] hits, float angle = 360F, float distance = 3.40282347E+38F, int mask = -5, QueryTriggerInteraction triggers = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector3 | position | The starting position of the cast. |
| Component | direction | The direction denoting the center of the arc of casts. |
| System.Single | radius | The radius of the cast. |
| System.Nullable&lt;RaycastHit&gt;[] | hits | The hits detected from the arc, stored from left to right. |
| System.Single | angle | The angle of the arc in degrees. |
| System.Single | distance | The distance for the casts. |
| System.Int32 | mask | The optional layer mask. |
| QueryTriggerInteraction | triggers | How the casts should handle hitting triggers. |

##### Returns

| Type | Description |
| --- | --- |
| System.Int32 | The number of rays which reported a hit, which will match the number of non-null entries in the hit array. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsArcSphereCast_ArcSphereCast_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsArcSphereCast_ArcSphereCast_Vector3_GameObject_System_Single_System_Nullable_RaycastHit____System_Single_System_Single_System_Int32_QueryTriggerInteraction_"></a>

#### ArcSphereCast(Vector3, GameObject, Single, Nullable&lt;RaycastHit&gt;[], Single, Single, Int32, QueryTriggerInteraction)

Perform multiple sphere casts given by the length of the hits array evenly spread across the angle given.

##### Declaration

```csharp
public static int ArcSphereCast(this Vector3 position, GameObject direction, float radius, RaycastHit? [] hits, float angle = 360F, float distance = 3.40282347E+38F, int mask = -5, QueryTriggerInteraction triggers = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector3 | position | The starting position of the cast. |
| GameObject | direction | The direction denoting the center of the arc of casts. |
| System.Single | radius | The radius of the cast. |
| System.Nullable&lt;RaycastHit&gt;[] | hits | The hits detected from the arc, stored from left to right. |
| System.Single | angle | The angle of the arc in degrees. |
| System.Single | distance | The distance for the casts. |
| System.Int32 | mask | The optional layer mask. |
| QueryTriggerInteraction | triggers | How the casts should handle hitting triggers. |

##### Returns

| Type | Description |
| --- | --- |
| System.Int32 | The number of rays which reported a hit, which will match the number of non-null entries in the hit array. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsArcSphereCast_ArcSphereCast_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsArcSphereCast_ArcSphereCast_Vector3_Transform_System_Single_System_Nullable_RaycastHit____System_Single_System_Single_System_Int32_QueryTriggerInteraction_"></a>

#### ArcSphereCast(Vector3, Transform, Single, Nullable&lt;RaycastHit&gt;[], Single, Single, Int32, QueryTriggerInteraction)

Perform multiple sphere casts given by the length of the hits array evenly spread across the angle given.

##### Declaration

```csharp
public static int ArcSphereCast(this Vector3 position, Transform direction, float radius, RaycastHit? [] hits, float angle = 360F, float distance = 3.40282347E+38F, int mask = -5, QueryTriggerInteraction triggers = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector3 | position | The starting position of the cast. |
| Transform | direction | The direction denoting the center of the arc of casts. |
| System.Single | radius | The radius of the cast. |
| System.Nullable&lt;RaycastHit&gt;[] | hits | The hits detected from the arc, stored from left to right. |
| System.Single | angle | The angle of the arc in degrees. |
| System.Single | distance | The distance for the casts. |
| System.Int32 | mask | The optional layer mask. |
| QueryTriggerInteraction | triggers | How the casts should handle hitting triggers. |

##### Returns

| Type | Description |
| --- | --- |
| System.Int32 | The number of rays which reported a hit, which will match the number of non-null entries in the hit array. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsArcSphereCast_ArcSphereCast_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsArcSphereCast_ArcSphereCast_Vector3_Vector2_System_Single_System_Nullable_RaycastHit____System_Single_System_Single_System_Int32_QueryTriggerInteraction_"></a>

#### ArcSphereCast(Vector3, Vector2, Single, Nullable&lt;RaycastHit&gt;[], Single, Single, Int32, QueryTriggerInteraction)

Perform multiple sphere casts given by the length of the hits array evenly spread across the angle given.

##### Declaration

```csharp
public static int ArcSphereCast(this Vector3 position, Vector2 direction, float radius, RaycastHit? [] hits, float angle = 360F, float distance = 3.40282347E+38F, int mask = -5, QueryTriggerInteraction triggers = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector3 | position | The starting position of the cast. |
| Vector2 | direction | The direction denoting the center of the arc of casts. |
| System.Single | radius | The radius of the cast. |
| System.Nullable&lt;RaycastHit&gt;[] | hits | The hits detected from the arc, stored from left to right. |
| System.Single | angle | The angle of the arc in degrees. |
| System.Single | distance | The distance for the casts. |
| System.Int32 | mask | The optional layer mask. |
| QueryTriggerInteraction | triggers | How the casts should handle hitting triggers. |

##### Returns

| Type | Description |
| --- | --- |
| System.Int32 | The number of rays which reported a hit, which will match the number of non-null entries in the hit array. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsArcSphereCast_ArcSphereCast_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsArcSphereCast_ArcSphereCast_Vector3_Vector3_System_Single_System_Nullable_RaycastHit____System_Single_System_Single_System_Int32_QueryTriggerInteraction_"></a>

#### ArcSphereCast(Vector3, Vector3, Single, Nullable&lt;RaycastHit&gt;[], Single, Single, Int32, QueryTriggerInteraction)

Perform multiple sphere casts given by the length of the hits array evenly spread across the angle given.

##### Declaration

```csharp
public static int ArcSphereCast(this Vector3 position, Vector3 direction, float radius, RaycastHit? [] hits, float angle = 360F, float distance = 3.40282347E+38F, int mask = -5, QueryTriggerInteraction triggers = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector3 | position | The starting position of the cast. |
| Vector3 | direction | The direction denoting the center of the arc of casts. |
| System.Single | radius | The radius of the cast. |
| System.Nullable&lt;RaycastHit&gt;[] | hits | The hits detected from the arc, stored from left to right. |
| System.Single | angle | The angle of the arc in degrees. |
| System.Single | distance | The distance for the casts. |
| System.Int32 | mask | The optional layer mask. |
| QueryTriggerInteraction | triggers | How the casts should handle hitting triggers. |

##### Returns

| Type | Description |
| --- | --- |
| System.Int32 | The number of rays which reported a hit, which will match the number of non-null entries in the hit array. |