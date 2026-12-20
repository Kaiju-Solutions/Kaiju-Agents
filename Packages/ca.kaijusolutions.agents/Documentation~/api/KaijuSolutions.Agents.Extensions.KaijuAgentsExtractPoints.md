<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsExtractPoints"></a>

# Class KaijuAgentsExtractPoints

Extension methods to extract the point vectors from hits. These do not perform any actual casting. For casting, see [KaijuAgentsArcRaycast](KaijuSolutions.Agents.Extensions.KaijuAgentsArcRaycast.md "KaijuAgentsArcRaycast") and [KaijuAgentsArcSphereCast](KaijuSolutions.Agents.Extensions.KaijuAgentsArcSphereCast.md "KaijuAgentsArcSphereCast"). Any [Vector2](https://docs.unity.com/en-us/engine/latest/script-reference/unityengine/vector2 "Vector2") values will be expanded via the [Expand(Vector2)](KaijuSolutions.Agents.Extensions.KaijuAgentsExpand.md#KaijuSolutions_Agents_Extensions_KaijuAgentsExpand_Expand_Vector2_ "KaijuAgentsExpand.Expand(Vector2);") method.

##### Inheritance

System.Object

KaijuAgentsExtractPoints

###### **Namespace**: [KaijuSolutions.Agents.Extensions](KaijuSolutions.Agents.Extensions.md "KaijuSolutions.Agents.Extensions")

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsExtractPoints_syntax"></a>

##### Syntax

```csharp
public static class KaijuAgentsExtractPoints
```

<a id="methods"></a>

### Methods

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsExtractPoints_ExtractPoints_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsExtractPoints_ExtractPoints_Component_Component_System_Nullable_RaycastHit____Vector3___System_Single_System_Single_"></a>

#### ExtractPoints(Component, Component, Nullable&lt;RaycastHit&gt;[], Vector3[], Single, Single)

Extract the point vectors from hits. This does not perform any actual casting. For casting, see [KaijuAgentsArcRaycast](KaijuSolutions.Agents.Extensions.KaijuAgentsArcRaycast.md "KaijuAgentsArcRaycast") and [KaijuAgentsArcSphereCast](KaijuSolutions.Agents.Extensions.KaijuAgentsArcSphereCast.md "KaijuAgentsArcSphereCast"). This can be useful if your [KaijuAgent](KaijuSolutions.Agents.KaijuAgent.md "KaijuAgent") only needs position vectors or to help perform debugging.

##### Declaration

```csharp
public static void ExtractPoints(this Component position, Component direction, RaycastHit? [] hits, Vector3[] positions, float angle = 360F, float distance = 3.40282347E+38F)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Component | position | The starting position where the casting were performed. |
| Component | direction | The central direction of the casting. |
| System.Nullable&lt;RaycastHit&gt;[] | hits | The hits from casting. |
| Vector3[] | positions | Will be updated to store the positions from the hits or otherwise the maximum extents for misses. |
| System.Single | angle | The angle of the arc in degrees which was used for casting. |
| System.Single | distance | The distance of the casts which were run. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsExtractPoints_ExtractPoints_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsExtractPoints_ExtractPoints_Component_GameObject_System_Nullable_RaycastHit____Vector3___System_Single_System_Single_"></a>

#### ExtractPoints(Component, GameObject, Nullable&lt;RaycastHit&gt;[], Vector3[], Single, Single)

Extract the point vectors from hits. This does not perform any actual casting. For casting, see [KaijuAgentsArcRaycast](KaijuSolutions.Agents.Extensions.KaijuAgentsArcRaycast.md "KaijuAgentsArcRaycast") and [KaijuAgentsArcSphereCast](KaijuSolutions.Agents.Extensions.KaijuAgentsArcSphereCast.md "KaijuAgentsArcSphereCast"). This can be useful if your [KaijuAgent](KaijuSolutions.Agents.KaijuAgent.md "KaijuAgent") only needs position vectors or to help perform debugging.

##### Declaration

```csharp
public static void ExtractPoints(this Component position, GameObject direction, RaycastHit? [] hits, Vector3[] positions, float angle = 360F, float distance = 3.40282347E+38F)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Component | position | The starting position where the casting were performed. |
| GameObject | direction | The central direction of the casting. |
| System.Nullable&lt;RaycastHit&gt;[] | hits | The hits from casting. |
| Vector3[] | positions | Will be updated to store the positions from the hits or otherwise the maximum extents for misses. |
| System.Single | angle | The angle of the arc in degrees which was used for casting. |
| System.Single | distance | The distance of the casts which were run. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsExtractPoints_ExtractPoints_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsExtractPoints_ExtractPoints_Component_System_Nullable_RaycastHit____Vector3___System_Single_System_Single_"></a>

#### ExtractPoints(Component, Nullable&lt;RaycastHit&gt;[], Vector3[], Single, Single)

Extract the point vectors from hits. This does not perform any actual casting. For casting, see [KaijuAgentsArcRaycast](KaijuSolutions.Agents.Extensions.KaijuAgentsArcRaycast.md "KaijuAgentsArcRaycast") and [KaijuAgentsArcSphereCast](KaijuSolutions.Agents.Extensions.KaijuAgentsArcSphereCast.md "KaijuAgentsArcSphereCast"). This can be useful if your [KaijuAgent](KaijuSolutions.Agents.KaijuAgent.md "KaijuAgent") only needs position vectors or to help perform debugging.

##### Declaration

```csharp
public static void ExtractPoints(this Component position, RaycastHit? [] hits, Vector3[] positions, float angle = 360F, float distance = 3.40282347E+38F)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Component | position | The starting position where the casting were performed in its forward direction. |
| System.Nullable&lt;RaycastHit&gt;[] | hits | The hits from casting. |
| Vector3[] | positions | Will be updated to store the positions from the hits or otherwise the maximum extents for misses. |
| System.Single | angle | The angle of the arc in degrees which was used for casting. |
| System.Single | distance | The distance of the casts which were run. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsExtractPoints_ExtractPoints_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsExtractPoints_ExtractPoints_Component_Transform_System_Nullable_RaycastHit____Vector3___System_Single_System_Single_"></a>

#### ExtractPoints(Component, Transform, Nullable&lt;RaycastHit&gt;[], Vector3[], Single, Single)

Extract the point vectors from hits. This does not perform any actual casting. For casting, see [KaijuAgentsArcRaycast](KaijuSolutions.Agents.Extensions.KaijuAgentsArcRaycast.md "KaijuAgentsArcRaycast") and [KaijuAgentsArcSphereCast](KaijuSolutions.Agents.Extensions.KaijuAgentsArcSphereCast.md "KaijuAgentsArcSphereCast"). This can be useful if your [KaijuAgent](KaijuSolutions.Agents.KaijuAgent.md "KaijuAgent") only needs position vectors or to help perform debugging.

##### Declaration

```csharp
public static void ExtractPoints(this Component position, Transform direction, RaycastHit? [] hits, Vector3[] positions, float angle = 360F, float distance = 3.40282347E+38F)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Component | position | The starting position where the casting were performed. |
| Transform | direction | The central direction of the casting. |
| System.Nullable&lt;RaycastHit&gt;[] | hits | The hits from casting. |
| Vector3[] | positions | Will be updated to store the positions from the hits or otherwise the maximum extents for misses. |
| System.Single | angle | The angle of the arc in degrees which was used for casting. |
| System.Single | distance | The distance of the casts which were run. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsExtractPoints_ExtractPoints_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsExtractPoints_ExtractPoints_Component_Vector2_System_Nullable_RaycastHit____Vector3___System_Single_System_Single_"></a>

#### ExtractPoints(Component, Vector2, Nullable&lt;RaycastHit&gt;[], Vector3[], Single, Single)

Extract the point vectors from hits. This does not perform any actual casting. For casting, see [KaijuAgentsArcRaycast](KaijuSolutions.Agents.Extensions.KaijuAgentsArcRaycast.md "KaijuAgentsArcRaycast") and [KaijuAgentsArcSphereCast](KaijuSolutions.Agents.Extensions.KaijuAgentsArcSphereCast.md "KaijuAgentsArcSphereCast"). This can be useful if your [KaijuAgent](KaijuSolutions.Agents.KaijuAgent.md "KaijuAgent") only needs position vectors or to help perform debugging.

##### Declaration

```csharp
public static void ExtractPoints(this Component position, Vector2 direction, RaycastHit? [] hits, Vector3[] positions, float angle = 360F, float distance = 3.40282347E+38F)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Component | position | The starting position where the casting were performed. |
| Vector2 | direction | The central direction of the casting. |
| System.Nullable&lt;RaycastHit&gt;[] | hits | The hits from casting. |
| Vector3[] | positions | Will be updated to store the positions from the hits or otherwise the maximum extents for misses. |
| System.Single | angle | The angle of the arc in degrees which was used for casting. |
| System.Single | distance | The distance of the casts which were run. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsExtractPoints_ExtractPoints_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsExtractPoints_ExtractPoints_Component_Vector3_System_Nullable_RaycastHit____Vector3___System_Single_System_Single_"></a>

#### ExtractPoints(Component, Vector3, Nullable&lt;RaycastHit&gt;[], Vector3[], Single, Single)

Extract the point vectors from hits. This does not perform any actual casting. For casting, see [KaijuAgentsArcRaycast](KaijuSolutions.Agents.Extensions.KaijuAgentsArcRaycast.md "KaijuAgentsArcRaycast") and [KaijuAgentsArcSphereCast](KaijuSolutions.Agents.Extensions.KaijuAgentsArcSphereCast.md "KaijuAgentsArcSphereCast"). This can be useful if your [KaijuAgent](KaijuSolutions.Agents.KaijuAgent.md "KaijuAgent") only needs position vectors or to help perform debugging.

##### Declaration

```csharp
public static void ExtractPoints(this Component position, Vector3 direction, RaycastHit? [] hits, Vector3[] positions, float angle = 360F, float distance = 3.40282347E+38F)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Component | position | The starting position where the casting were performed. |
| Vector3 | direction | The central direction of the casting. |
| System.Nullable&lt;RaycastHit&gt;[] | hits | The hits from casting. |
| Vector3[] | positions | Will be updated to store the positions from the hits or otherwise the maximum extents for misses. |
| System.Single | angle | The angle of the arc in degrees which was used for casting. |
| System.Single | distance | The distance of the casts which were run. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsExtractPoints_ExtractPoints_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsExtractPoints_ExtractPoints_GameObject_Component_System_Nullable_RaycastHit____Vector3___System_Single_System_Single_"></a>

#### ExtractPoints(GameObject, Component, Nullable&lt;RaycastHit&gt;[], Vector3[], Single, Single)

Extract the point vectors from hits. This does not perform any actual casting. For casting, see [KaijuAgentsArcRaycast](KaijuSolutions.Agents.Extensions.KaijuAgentsArcRaycast.md "KaijuAgentsArcRaycast") and [KaijuAgentsArcSphereCast](KaijuSolutions.Agents.Extensions.KaijuAgentsArcSphereCast.md "KaijuAgentsArcSphereCast"). This can be useful if your [KaijuAgent](KaijuSolutions.Agents.KaijuAgent.md "KaijuAgent") only needs position vectors or to help perform debugging.

##### Declaration

```csharp
public static void ExtractPoints(this GameObject position, Component direction, RaycastHit? [] hits, Vector3[] positions, float angle = 360F, float distance = 3.40282347E+38F)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| GameObject | position | The starting position where the casting were performed. |
| Component | direction | The central direction of the casting. |
| System.Nullable&lt;RaycastHit&gt;[] | hits | The hits from casting. |
| Vector3[] | positions | Will be updated to store the positions from the hits or otherwise the maximum extents for misses. |
| System.Single | angle | The angle of the arc in degrees which was used for casting. |
| System.Single | distance | The distance of the casts which were run. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsExtractPoints_ExtractPoints_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsExtractPoints_ExtractPoints_GameObject_GameObject_System_Nullable_RaycastHit____Vector3___System_Single_System_Single_"></a>

#### ExtractPoints(GameObject, GameObject, Nullable&lt;RaycastHit&gt;[], Vector3[], Single, Single)

Extract the point vectors from hits. This does not perform any actual casting. For casting, see [KaijuAgentsArcRaycast](KaijuSolutions.Agents.Extensions.KaijuAgentsArcRaycast.md "KaijuAgentsArcRaycast") and [KaijuAgentsArcSphereCast](KaijuSolutions.Agents.Extensions.KaijuAgentsArcSphereCast.md "KaijuAgentsArcSphereCast"). This can be useful if your [KaijuAgent](KaijuSolutions.Agents.KaijuAgent.md "KaijuAgent") only needs position vectors or to help perform debugging.

##### Declaration

```csharp
public static void ExtractPoints(this GameObject position, GameObject direction, RaycastHit? [] hits, Vector3[] positions, float angle = 360F, float distance = 3.40282347E+38F)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| GameObject | position | The starting position where the casting were performed. |
| GameObject | direction | The central direction of the casting. |
| System.Nullable&lt;RaycastHit&gt;[] | hits | The hits from casting. |
| Vector3[] | positions | Will be updated to store the positions from the hits or otherwise the maximum extents for misses. |
| System.Single | angle | The angle of the arc in degrees which was used for casting. |
| System.Single | distance | The distance of the casts which were run. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsExtractPoints_ExtractPoints_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsExtractPoints_ExtractPoints_GameObject_System_Nullable_RaycastHit____Vector3___System_Single_System_Single_"></a>

#### ExtractPoints(GameObject, Nullable&lt;RaycastHit&gt;[], Vector3[], Single, Single)

Extract the point vectors from hits. This does not perform any actual casting. For casting, see [KaijuAgentsArcRaycast](KaijuSolutions.Agents.Extensions.KaijuAgentsArcRaycast.md "KaijuAgentsArcRaycast") and [KaijuAgentsArcSphereCast](KaijuSolutions.Agents.Extensions.KaijuAgentsArcSphereCast.md "KaijuAgentsArcSphereCast"). This can be useful if your [KaijuAgent](KaijuSolutions.Agents.KaijuAgent.md "KaijuAgent") only needs position vectors or to help perform debugging.

##### Declaration

```csharp
public static void ExtractPoints(this GameObject position, RaycastHit? [] hits, Vector3[] positions, float angle = 360F, float distance = 3.40282347E+38F)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| GameObject | position | The starting position where the casting were performed in its forward direction. |
| System.Nullable&lt;RaycastHit&gt;[] | hits | The hits from casting. |
| Vector3[] | positions | Will be updated to store the positions from the hits or otherwise the maximum extents for misses. |
| System.Single | angle | The angle of the arc in degrees which was used for casting. |
| System.Single | distance | The distance of the casts which were run. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsExtractPoints_ExtractPoints_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsExtractPoints_ExtractPoints_GameObject_Transform_System_Nullable_RaycastHit____Vector3___System_Single_System_Single_"></a>

#### ExtractPoints(GameObject, Transform, Nullable&lt;RaycastHit&gt;[], Vector3[], Single, Single)

Extract the point vectors from hits. This does not perform any actual casting. For casting, see [KaijuAgentsArcRaycast](KaijuSolutions.Agents.Extensions.KaijuAgentsArcRaycast.md "KaijuAgentsArcRaycast") and [KaijuAgentsArcSphereCast](KaijuSolutions.Agents.Extensions.KaijuAgentsArcSphereCast.md "KaijuAgentsArcSphereCast"). This can be useful if your [KaijuAgent](KaijuSolutions.Agents.KaijuAgent.md "KaijuAgent") only needs position vectors or to help perform debugging.

##### Declaration

```csharp
public static void ExtractPoints(this GameObject position, Transform direction, RaycastHit? [] hits, Vector3[] positions, float angle = 360F, float distance = 3.40282347E+38F)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| GameObject | position | The starting position where the casting were performed. |
| Transform | direction | The central direction of the casting. |
| System.Nullable&lt;RaycastHit&gt;[] | hits | The hits from casting. |
| Vector3[] | positions | Will be updated to store the positions from the hits or otherwise the maximum extents for misses. |
| System.Single | angle | The angle of the arc in degrees which was used for casting. |
| System.Single | distance | The distance of the casts which were run. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsExtractPoints_ExtractPoints_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsExtractPoints_ExtractPoints_GameObject_Vector2_System_Nullable_RaycastHit____Vector3___System_Single_System_Single_"></a>

#### ExtractPoints(GameObject, Vector2, Nullable&lt;RaycastHit&gt;[], Vector3[], Single, Single)

Extract the point vectors from hits. This does not perform any actual casting. For casting, see [KaijuAgentsArcRaycast](KaijuSolutions.Agents.Extensions.KaijuAgentsArcRaycast.md "KaijuAgentsArcRaycast") and [KaijuAgentsArcSphereCast](KaijuSolutions.Agents.Extensions.KaijuAgentsArcSphereCast.md "KaijuAgentsArcSphereCast"). This can be useful if your [KaijuAgent](KaijuSolutions.Agents.KaijuAgent.md "KaijuAgent") only needs position vectors or to help perform debugging.

##### Declaration

```csharp
public static void ExtractPoints(this GameObject position, Vector2 direction, RaycastHit? [] hits, Vector3[] positions, float angle = 360F, float distance = 3.40282347E+38F)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| GameObject | position | The starting position where the casting were performed. |
| Vector2 | direction | The central direction of the casting. |
| System.Nullable&lt;RaycastHit&gt;[] | hits | The hits from casting. |
| Vector3[] | positions | Will be updated to store the positions from the hits or otherwise the maximum extents for misses. |
| System.Single | angle | The angle of the arc in degrees which was used for casting. |
| System.Single | distance | The distance of the casts which were run. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsExtractPoints_ExtractPoints_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsExtractPoints_ExtractPoints_GameObject_Vector3_System_Nullable_RaycastHit____Vector3___System_Single_System_Single_"></a>

#### ExtractPoints(GameObject, Vector3, Nullable&lt;RaycastHit&gt;[], Vector3[], Single, Single)

Extract the point vectors from hits. This does not perform any actual casting. For casting, see [KaijuAgentsArcRaycast](KaijuSolutions.Agents.Extensions.KaijuAgentsArcRaycast.md "KaijuAgentsArcRaycast") and [KaijuAgentsArcSphereCast](KaijuSolutions.Agents.Extensions.KaijuAgentsArcSphereCast.md "KaijuAgentsArcSphereCast"). This can be useful if your [KaijuAgent](KaijuSolutions.Agents.KaijuAgent.md "KaijuAgent") only needs position vectors or to help perform debugging.

##### Declaration

```csharp
public static void ExtractPoints(this GameObject position, Vector3 direction, RaycastHit? [] hits, Vector3[] positions, float angle = 360F, float distance = 3.40282347E+38F)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| GameObject | position | The starting position where the casting were performed. |
| Vector3 | direction | The central direction of the casting. |
| System.Nullable&lt;RaycastHit&gt;[] | hits | The hits from casting. |
| Vector3[] | positions | Will be updated to store the positions from the hits or otherwise the maximum extents for misses. |
| System.Single | angle | The angle of the arc in degrees which was used for casting. |
| System.Single | distance | The distance of the casts which were run. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsExtractPoints_ExtractPoints_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsExtractPoints_ExtractPoints_Transform_Component_System_Nullable_RaycastHit____Vector3___System_Single_System_Single_"></a>

#### ExtractPoints(Transform, Component, Nullable&lt;RaycastHit&gt;[], Vector3[], Single, Single)

Extract the point vectors from hits. This does not perform any actual casting. For casting, see [KaijuAgentsArcRaycast](KaijuSolutions.Agents.Extensions.KaijuAgentsArcRaycast.md "KaijuAgentsArcRaycast") and [KaijuAgentsArcSphereCast](KaijuSolutions.Agents.Extensions.KaijuAgentsArcSphereCast.md "KaijuAgentsArcSphereCast"). This can be useful if your [KaijuAgent](KaijuSolutions.Agents.KaijuAgent.md "KaijuAgent") only needs position vectors or to help perform debugging.

##### Declaration

```csharp
public static void ExtractPoints(this Transform position, Component direction, RaycastHit? [] hits, Vector3[] positions, float angle = 360F, float distance = 3.40282347E+38F)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Transform | position | The starting position where the casting were performed. |
| Component | direction | The central direction of the casting. |
| System.Nullable&lt;RaycastHit&gt;[] | hits | The hits from casting. |
| Vector3[] | positions | Will be updated to store the positions from the hits or otherwise the maximum extents for misses. |
| System.Single | angle | The angle of the arc in degrees which was used for casting. |
| System.Single | distance | The distance of the casts which were run. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsExtractPoints_ExtractPoints_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsExtractPoints_ExtractPoints_Transform_GameObject_System_Nullable_RaycastHit____Vector3___System_Single_System_Single_"></a>

#### ExtractPoints(Transform, GameObject, Nullable&lt;RaycastHit&gt;[], Vector3[], Single, Single)

Extract the point vectors from hits. This does not perform any actual casting. For casting, see [KaijuAgentsArcRaycast](KaijuSolutions.Agents.Extensions.KaijuAgentsArcRaycast.md "KaijuAgentsArcRaycast") and [KaijuAgentsArcSphereCast](KaijuSolutions.Agents.Extensions.KaijuAgentsArcSphereCast.md "KaijuAgentsArcSphereCast"). This can be useful if your [KaijuAgent](KaijuSolutions.Agents.KaijuAgent.md "KaijuAgent") only needs position vectors or to help perform debugging.

##### Declaration

```csharp
public static void ExtractPoints(this Transform position, GameObject direction, RaycastHit? [] hits, Vector3[] positions, float angle = 360F, float distance = 3.40282347E+38F)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Transform | position | The starting position where the casting were performed. |
| GameObject | direction | The central direction of the casting. |
| System.Nullable&lt;RaycastHit&gt;[] | hits | The hits from casting. |
| Vector3[] | positions | Will be updated to store the positions from the hits or otherwise the maximum extents for misses. |
| System.Single | angle | The angle of the arc in degrees which was used for casting. |
| System.Single | distance | The distance of the casts which were run. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsExtractPoints_ExtractPoints_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsExtractPoints_ExtractPoints_Transform_System_Nullable_RaycastHit____Vector3___System_Single_System_Single_"></a>

#### ExtractPoints(Transform, Nullable&lt;RaycastHit&gt;[], Vector3[], Single, Single)

Extract the point vectors from hits. This does not perform any actual casting. For casting, see [KaijuAgentsArcRaycast](KaijuSolutions.Agents.Extensions.KaijuAgentsArcRaycast.md "KaijuAgentsArcRaycast") and [KaijuAgentsArcSphereCast](KaijuSolutions.Agents.Extensions.KaijuAgentsArcSphereCast.md "KaijuAgentsArcSphereCast"). This can be useful if your [KaijuAgent](KaijuSolutions.Agents.KaijuAgent.md "KaijuAgent") only needs position vectors or to help perform debugging.

##### Declaration

```csharp
public static void ExtractPoints(this Transform position, RaycastHit? [] hits, Vector3[] positions, float angle = 360F, float distance = 3.40282347E+38F)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Transform | position | The starting position where the casting were performed in its forward direction. |
| System.Nullable&lt;RaycastHit&gt;[] | hits | The hits from casting. |
| Vector3[] | positions | Will be updated to store the positions from the hits or otherwise the maximum extents for misses. |
| System.Single | angle | The angle of the arc in degrees which was used for casting. |
| System.Single | distance | The distance of the casts which were run. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsExtractPoints_ExtractPoints_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsExtractPoints_ExtractPoints_Transform_Transform_System_Nullable_RaycastHit____Vector3___System_Single_System_Single_"></a>

#### ExtractPoints(Transform, Transform, Nullable&lt;RaycastHit&gt;[], Vector3[], Single, Single)

Extract the point vectors from hits. This does not perform any actual casting. For casting, see [KaijuAgentsArcRaycast](KaijuSolutions.Agents.Extensions.KaijuAgentsArcRaycast.md "KaijuAgentsArcRaycast") and [KaijuAgentsArcSphereCast](KaijuSolutions.Agents.Extensions.KaijuAgentsArcSphereCast.md "KaijuAgentsArcSphereCast"). This can be useful if your [KaijuAgent](KaijuSolutions.Agents.KaijuAgent.md "KaijuAgent") only needs position vectors or to help perform debugging.

##### Declaration

```csharp
public static void ExtractPoints(this Transform position, Transform direction, RaycastHit? [] hits, Vector3[] positions, float angle = 360F, float distance = 3.40282347E+38F)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Transform | position | The starting position where the casting were performed. |
| Transform | direction | The central direction of the casting. |
| System.Nullable&lt;RaycastHit&gt;[] | hits | The hits from casting. |
| Vector3[] | positions | Will be updated to store the positions from the hits or otherwise the maximum extents for misses. |
| System.Single | angle | The angle of the arc in degrees which was used for casting. |
| System.Single | distance | The distance of the casts which were run. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsExtractPoints_ExtractPoints_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsExtractPoints_ExtractPoints_Transform_Vector2_System_Nullable_RaycastHit____Vector3___System_Single_System_Single_"></a>

#### ExtractPoints(Transform, Vector2, Nullable&lt;RaycastHit&gt;[], Vector3[], Single, Single)

Extract the point vectors from hits. This does not perform any actual casting. For casting, see [KaijuAgentsArcRaycast](KaijuSolutions.Agents.Extensions.KaijuAgentsArcRaycast.md "KaijuAgentsArcRaycast") and [KaijuAgentsArcSphereCast](KaijuSolutions.Agents.Extensions.KaijuAgentsArcSphereCast.md "KaijuAgentsArcSphereCast"). This can be useful if your [KaijuAgent](KaijuSolutions.Agents.KaijuAgent.md "KaijuAgent") only needs position vectors or to help perform debugging.

##### Declaration

```csharp
public static void ExtractPoints(this Transform position, Vector2 direction, RaycastHit? [] hits, Vector3[] positions, float angle = 360F, float distance = 3.40282347E+38F)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Transform | position | The starting position where the casting were performed. |
| Vector2 | direction | The central direction of the casting. |
| System.Nullable&lt;RaycastHit&gt;[] | hits | The hits from casting. |
| Vector3[] | positions | Will be updated to store the positions from the hits or otherwise the maximum extents for misses. |
| System.Single | angle | The angle of the arc in degrees which was used for casting. |
| System.Single | distance | The distance of the casts which were run. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsExtractPoints_ExtractPoints_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsExtractPoints_ExtractPoints_Transform_Vector3_System_Nullable_RaycastHit____Vector3___System_Single_System_Single_"></a>

#### ExtractPoints(Transform, Vector3, Nullable&lt;RaycastHit&gt;[], Vector3[], Single, Single)

Extract the point vectors from hits. This does not perform any actual casting. For casting, see [KaijuAgentsArcRaycast](KaijuSolutions.Agents.Extensions.KaijuAgentsArcRaycast.md "KaijuAgentsArcRaycast") and [KaijuAgentsArcSphereCast](KaijuSolutions.Agents.Extensions.KaijuAgentsArcSphereCast.md "KaijuAgentsArcSphereCast"). This can be useful if your [KaijuAgent](KaijuSolutions.Agents.KaijuAgent.md "KaijuAgent") only needs position vectors or to help perform debugging.

##### Declaration

```csharp
public static void ExtractPoints(this Transform position, Vector3 direction, RaycastHit? [] hits, Vector3[] positions, float angle = 360F, float distance = 3.40282347E+38F)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Transform | position | The starting position where the casting were performed. |
| Vector3 | direction | The central direction of the casting. |
| System.Nullable&lt;RaycastHit&gt;[] | hits | The hits from casting. |
| Vector3[] | positions | Will be updated to store the positions from the hits or otherwise the maximum extents for misses. |
| System.Single | angle | The angle of the arc in degrees which was used for casting. |
| System.Single | distance | The distance of the casts which were run. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsExtractPoints_ExtractPoints_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsExtractPoints_ExtractPoints_Vector2_Component_System_Nullable_RaycastHit____Vector3___System_Single_System_Single_"></a>

#### ExtractPoints(Vector2, Component, Nullable&lt;RaycastHit&gt;[], Vector3[], Single, Single)

Extract the point vectors from hits. This does not perform any actual casting. For casting, see [KaijuAgentsArcRaycast](KaijuSolutions.Agents.Extensions.KaijuAgentsArcRaycast.md "KaijuAgentsArcRaycast") and [KaijuAgentsArcSphereCast](KaijuSolutions.Agents.Extensions.KaijuAgentsArcSphereCast.md "KaijuAgentsArcSphereCast"). This can be useful if your [KaijuAgent](KaijuSolutions.Agents.KaijuAgent.md "KaijuAgent") only needs position vectors or to help perform debugging.

##### Declaration

```csharp
public static void ExtractPoints(this Vector2 position, Component direction, RaycastHit? [] hits, Vector3[] positions, float angle = 360F, float distance = 3.40282347E+38F)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector2 | position | The starting position where the casting were performed. |
| Component | direction | The central direction of the casting. |
| System.Nullable&lt;RaycastHit&gt;[] | hits | The hits from casting. |
| Vector3[] | positions | Will be updated to store the positions from the hits or otherwise the maximum extents for misses. |
| System.Single | angle | The angle of the arc in degrees which was used for casting. |
| System.Single | distance | The distance of the casts which were run. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsExtractPoints_ExtractPoints_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsExtractPoints_ExtractPoints_Vector2_GameObject_System_Nullable_RaycastHit____Vector3___System_Single_System_Single_"></a>

#### ExtractPoints(Vector2, GameObject, Nullable&lt;RaycastHit&gt;[], Vector3[], Single, Single)

Extract the point vectors from hits. This does not perform any actual casting. For casting, see [KaijuAgentsArcRaycast](KaijuSolutions.Agents.Extensions.KaijuAgentsArcRaycast.md "KaijuAgentsArcRaycast") and [KaijuAgentsArcSphereCast](KaijuSolutions.Agents.Extensions.KaijuAgentsArcSphereCast.md "KaijuAgentsArcSphereCast"). This can be useful if your [KaijuAgent](KaijuSolutions.Agents.KaijuAgent.md "KaijuAgent") only needs position vectors or to help perform debugging.

##### Declaration

```csharp
public static void ExtractPoints(this Vector2 position, GameObject direction, RaycastHit? [] hits, Vector3[] positions, float angle = 360F, float distance = 3.40282347E+38F)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector2 | position | The starting position where the casting were performed. |
| GameObject | direction | The central direction of the casting. |
| System.Nullable&lt;RaycastHit&gt;[] | hits | The hits from casting. |
| Vector3[] | positions | Will be updated to store the positions from the hits or otherwise the maximum extents for misses. |
| System.Single | angle | The angle of the arc in degrees which was used for casting. |
| System.Single | distance | The distance of the casts which were run. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsExtractPoints_ExtractPoints_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsExtractPoints_ExtractPoints_Vector2_Transform_System_Nullable_RaycastHit____Vector3___System_Single_System_Single_"></a>

#### ExtractPoints(Vector2, Transform, Nullable&lt;RaycastHit&gt;[], Vector3[], Single, Single)

Extract the point vectors from hits. This does not perform any actual casting. For casting, see [KaijuAgentsArcRaycast](KaijuSolutions.Agents.Extensions.KaijuAgentsArcRaycast.md "KaijuAgentsArcRaycast") and [KaijuAgentsArcSphereCast](KaijuSolutions.Agents.Extensions.KaijuAgentsArcSphereCast.md "KaijuAgentsArcSphereCast"). This can be useful if your [KaijuAgent](KaijuSolutions.Agents.KaijuAgent.md "KaijuAgent") only needs position vectors or to help perform debugging.

##### Declaration

```csharp
public static void ExtractPoints(this Vector2 position, Transform direction, RaycastHit? [] hits, Vector3[] positions, float angle = 360F, float distance = 3.40282347E+38F)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector2 | position | The starting position where the casting were performed. |
| Transform | direction | The central direction of the casting. |
| System.Nullable&lt;RaycastHit&gt;[] | hits | The hits from casting. |
| Vector3[] | positions | Will be updated to store the positions from the hits or otherwise the maximum extents for misses. |
| System.Single | angle | The angle of the arc in degrees which was used for casting. |
| System.Single | distance | The distance of the casts which were run. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsExtractPoints_ExtractPoints_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsExtractPoints_ExtractPoints_Vector2_Vector2_System_Nullable_RaycastHit____Vector3___System_Single_System_Single_"></a>

#### ExtractPoints(Vector2, Vector2, Nullable&lt;RaycastHit&gt;[], Vector3[], Single, Single)

Extract the point vectors from hits. This does not perform any actual casting. For casting, see [KaijuAgentsArcRaycast](KaijuSolutions.Agents.Extensions.KaijuAgentsArcRaycast.md "KaijuAgentsArcRaycast") and [KaijuAgentsArcSphereCast](KaijuSolutions.Agents.Extensions.KaijuAgentsArcSphereCast.md "KaijuAgentsArcSphereCast"). This can be useful if your [KaijuAgent](KaijuSolutions.Agents.KaijuAgent.md "KaijuAgent") only needs position vectors or to help perform debugging.

##### Declaration

```csharp
public static void ExtractPoints(this Vector2 position, Vector2 direction, RaycastHit? [] hits, Vector3[] positions, float angle = 360F, float distance = 3.40282347E+38F)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector2 | position | The starting position where the casting were performed. |
| Vector2 | direction | The central direction of the casting. |
| System.Nullable&lt;RaycastHit&gt;[] | hits | The hits from casting. |
| Vector3[] | positions | Will be updated to store the positions from the hits or otherwise the maximum extents for misses. |
| System.Single | angle | The angle of the arc in degrees which was used for casting. |
| System.Single | distance | The distance of the casts which were run. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsExtractPoints_ExtractPoints_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsExtractPoints_ExtractPoints_Vector2_Vector3_System_Nullable_RaycastHit____Vector3___System_Single_System_Single_"></a>

#### ExtractPoints(Vector2, Vector3, Nullable&lt;RaycastHit&gt;[], Vector3[], Single, Single)

Extract the point vectors from hits. This does not perform any actual casting. For casting, see [KaijuAgentsArcRaycast](KaijuSolutions.Agents.Extensions.KaijuAgentsArcRaycast.md "KaijuAgentsArcRaycast") and [KaijuAgentsArcSphereCast](KaijuSolutions.Agents.Extensions.KaijuAgentsArcSphereCast.md "KaijuAgentsArcSphereCast"). This can be useful if your [KaijuAgent](KaijuSolutions.Agents.KaijuAgent.md "KaijuAgent") only needs position vectors or to help perform debugging.

##### Declaration

```csharp
public static void ExtractPoints(this Vector2 position, Vector3 direction, RaycastHit? [] hits, Vector3[] positions, float angle = 360F, float distance = 3.40282347E+38F)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector2 | position | The starting position where the casting were performed. |
| Vector3 | direction | The central direction of the casting. |
| System.Nullable&lt;RaycastHit&gt;[] | hits | The hits from casting. |
| Vector3[] | positions | Will be updated to store the positions from the hits or otherwise the maximum extents for misses. |
| System.Single | angle | The angle of the arc in degrees which was used for casting. |
| System.Single | distance | The distance of the casts which were run. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsExtractPoints_ExtractPoints_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsExtractPoints_ExtractPoints_Vector3_Component_System_Nullable_RaycastHit____Vector3___System_Single_System_Single_"></a>

#### ExtractPoints(Vector3, Component, Nullable&lt;RaycastHit&gt;[], Vector3[], Single, Single)

Extract the point vectors from hits. This does not perform any actual casting. For casting, see [KaijuAgentsArcRaycast](KaijuSolutions.Agents.Extensions.KaijuAgentsArcRaycast.md "KaijuAgentsArcRaycast") and [KaijuAgentsArcSphereCast](KaijuSolutions.Agents.Extensions.KaijuAgentsArcSphereCast.md "KaijuAgentsArcSphereCast"). This can be useful if your [KaijuAgent](KaijuSolutions.Agents.KaijuAgent.md "KaijuAgent") only needs position vectors or to help perform debugging.

##### Declaration

```csharp
public static void ExtractPoints(this Vector3 position, Component direction, RaycastHit? [] hits, Vector3[] positions, float angle = 360F, float distance = 3.40282347E+38F)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector3 | position | The starting position where the casting were performed. |
| Component | direction | The central direction of the casting. |
| System.Nullable&lt;RaycastHit&gt;[] | hits | The hits from casting. |
| Vector3[] | positions | Will be updated to store the positions from the hits or otherwise the maximum extents for misses. |
| System.Single | angle | The angle of the arc in degrees which was used for casting. |
| System.Single | distance | The distance of the casts which were run. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsExtractPoints_ExtractPoints_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsExtractPoints_ExtractPoints_Vector3_GameObject_System_Nullable_RaycastHit____Vector3___System_Single_System_Single_"></a>

#### ExtractPoints(Vector3, GameObject, Nullable&lt;RaycastHit&gt;[], Vector3[], Single, Single)

Extract the point vectors from hits. This does not perform any actual casting. For casting, see [KaijuAgentsArcRaycast](KaijuSolutions.Agents.Extensions.KaijuAgentsArcRaycast.md "KaijuAgentsArcRaycast") and [KaijuAgentsArcSphereCast](KaijuSolutions.Agents.Extensions.KaijuAgentsArcSphereCast.md "KaijuAgentsArcSphereCast"). This can be useful if your [KaijuAgent](KaijuSolutions.Agents.KaijuAgent.md "KaijuAgent") only needs position vectors or to help perform debugging.

##### Declaration

```csharp
public static void ExtractPoints(this Vector3 position, GameObject direction, RaycastHit? [] hits, Vector3[] positions, float angle = 360F, float distance = 3.40282347E+38F)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector3 | position | The starting position where the casting were performed. |
| GameObject | direction | The central direction of the casting. |
| System.Nullable&lt;RaycastHit&gt;[] | hits | The hits from casting. |
| Vector3[] | positions | Will be updated to store the positions from the hits or otherwise the maximum extents for misses. |
| System.Single | angle | The angle of the arc in degrees which was used for casting. |
| System.Single | distance | The distance of the casts which were run. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsExtractPoints_ExtractPoints_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsExtractPoints_ExtractPoints_Vector3_Transform_System_Nullable_RaycastHit____Vector3___System_Single_System_Single_"></a>

#### ExtractPoints(Vector3, Transform, Nullable&lt;RaycastHit&gt;[], Vector3[], Single, Single)

Extract the point vectors from hits. This does not perform any actual casting. For casting, see [KaijuAgentsArcRaycast](KaijuSolutions.Agents.Extensions.KaijuAgentsArcRaycast.md "KaijuAgentsArcRaycast") and [KaijuAgentsArcSphereCast](KaijuSolutions.Agents.Extensions.KaijuAgentsArcSphereCast.md "KaijuAgentsArcSphereCast"). This can be useful if your [KaijuAgent](KaijuSolutions.Agents.KaijuAgent.md "KaijuAgent") only needs position vectors or to help perform debugging.

##### Declaration

```csharp
public static void ExtractPoints(this Vector3 position, Transform direction, RaycastHit? [] hits, Vector3[] positions, float angle = 360F, float distance = 3.40282347E+38F)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector3 | position | The starting position where the casting were performed. |
| Transform | direction | The central direction of the casting. |
| System.Nullable&lt;RaycastHit&gt;[] | hits | The hits from casting. |
| Vector3[] | positions | Will be updated to store the positions from the hits or otherwise the maximum extents for misses. |
| System.Single | angle | The angle of the arc in degrees which was used for casting. |
| System.Single | distance | The distance of the casts which were run. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsExtractPoints_ExtractPoints_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsExtractPoints_ExtractPoints_Vector3_Vector2_System_Nullable_RaycastHit____Vector3___System_Single_System_Single_"></a>

#### ExtractPoints(Vector3, Vector2, Nullable&lt;RaycastHit&gt;[], Vector3[], Single, Single)

Extract the point vectors from hits. This does not perform any actual casting. For casting, see [KaijuAgentsArcRaycast](KaijuSolutions.Agents.Extensions.KaijuAgentsArcRaycast.md "KaijuAgentsArcRaycast") and [KaijuAgentsArcSphereCast](KaijuSolutions.Agents.Extensions.KaijuAgentsArcSphereCast.md "KaijuAgentsArcSphereCast"). This can be useful if your [KaijuAgent](KaijuSolutions.Agents.KaijuAgent.md "KaijuAgent") only needs position vectors or to help perform debugging.

##### Declaration

```csharp
public static void ExtractPoints(this Vector3 position, Vector2 direction, RaycastHit? [] hits, Vector3[] positions, float angle = 360F, float distance = 3.40282347E+38F)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector3 | position | The starting position where the casting were performed. |
| Vector2 | direction | The central direction of the casting. |
| System.Nullable&lt;RaycastHit&gt;[] | hits | The hits from casting. |
| Vector3[] | positions | Will be updated to store the positions from the hits or otherwise the maximum extents for misses. |
| System.Single | angle | The angle of the arc in degrees which was used for casting. |
| System.Single | distance | The distance of the casts which were run. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsExtractPoints_ExtractPoints_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsExtractPoints_ExtractPoints_Vector3_Vector3_System_Nullable_RaycastHit____Vector3___System_Single_System_Single_"></a>

#### ExtractPoints(Vector3, Vector3, Nullable&lt;RaycastHit&gt;[], Vector3[], Single, Single)

Extract the point vectors from hits. This does not perform any actual casting. For casting, see [KaijuAgentsArcRaycast](KaijuSolutions.Agents.Extensions.KaijuAgentsArcRaycast.md "KaijuAgentsArcRaycast") and [KaijuAgentsArcSphereCast](KaijuSolutions.Agents.Extensions.KaijuAgentsArcSphereCast.md "KaijuAgentsArcSphereCast"). This can be useful if your [KaijuAgent](KaijuSolutions.Agents.KaijuAgent.md "KaijuAgent") only needs position vectors or to help perform debugging.

##### Declaration

```csharp
public static void ExtractPoints(this Vector3 position, Vector3 direction, RaycastHit? [] hits, Vector3[] positions, float angle = 360F, float distance = 3.40282347E+38F)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector3 | position | The starting position where the casting were performed. |
| Vector3 | direction | The central direction of the casting. |
| System.Nullable&lt;RaycastHit&gt;[] | hits | The hits from casting. |
| Vector3[] | positions | Will be updated to store the positions from the hits or otherwise the maximum extents for misses. |
| System.Single | angle | The angle of the arc in degrees which was used for casting. |
| System.Single | distance | The distance of the casts which were run. |