<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsNearest"></a>

# Class KaijuAgentsNearest

Extension methods to get the nearest object to a given position along the X and Z axes. All three-dimensional vectors will be flattened via methods in [KaijuAgentsFlatten](KaijuSolutions.Agents.Extensions.KaijuAgentsFlatten.md "KaijuAgentsFlatten").

##### Inheritance

System.Object

KaijuAgentsNearest

###### **Namespace**: [KaijuSolutions.Agents.Extensions](KaijuSolutions.Agents.Extensions.md "KaijuSolutions.Agents.Extensions")

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsNearest_syntax"></a>

##### Syntax

```csharp
public static class KaijuAgentsNearest
```

<a id="methods"></a>

### Methods

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsNearest_Nearest_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsNearest_Nearest_Component_System_Collections_Generic_IEnumerable_GameObject__System_Single__"></a>

#### Nearest(Component, IEnumerable&lt;GameObject&gt;, out Single)

The nearest instance to a position.

##### Declaration

```csharp
public static GameObject Nearest(this Component position, IEnumerable<GameObject> targets, out float distance)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Component | position | The position to get the nearest target instance to. |
| System.Collections.Generic.IEnumerable&lt;GameObject&gt; | targets | The targets to get the nearest of. |
| System.Single | distance | The distance to the nearest target. |

##### Returns

| Type | Description |
| --- | --- |
| GameObject | The nearest instance from the targets to the position. Will be NULL if the targets list is empty. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsNearest_Nearest_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsNearest_Nearest_Component_System_Collections_Generic_IEnumerable_Transform__System_Single__"></a>

#### Nearest(Component, IEnumerable&lt;Transform&gt;, out Single)

The nearest instance to a position.

##### Declaration

```csharp
public static Transform Nearest(this Component position, IEnumerable<Transform> targets, out float distance)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Component | position | The position to get the nearest target instance to. |
| System.Collections.Generic.IEnumerable&lt;Transform&gt; | targets | The targets to get the nearest of. |
| System.Single | distance | The distance to the nearest target. |

##### Returns

| Type | Description |
| --- | --- |
| Transform | The nearest instance from the targets to the position. Will be NULL if the targets list is empty. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsNearest_Nearest_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsNearest_Nearest_Component_System_Collections_Generic_IEnumerable_Vector2__System_Single__"></a>

#### Nearest(Component, IEnumerable&lt;Vector2&gt;, out Single)

The nearest instance to a position.

##### Declaration

```csharp
public static Vector2 Nearest(this Component position, IEnumerable<Vector2> targets, out float distance)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Component | position | The position to get the nearest target instance to. |
| System.Collections.Generic.IEnumerable&lt;Vector2&gt; | targets | The targets to get the nearest of. |
| System.Single | distance | The distance to the nearest target. |

##### Returns

| Type | Description |
| --- | --- |
| Vector2 | The nearest instance from the targets to the position. Will be the starting position if the targets list is empty. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsNearest_Nearest_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsNearest_Nearest_Component_System_Collections_Generic_IEnumerable_Vector3__System_Single__"></a>

#### Nearest(Component, IEnumerable&lt;Vector3&gt;, out Single)

The nearest instance to a position.

##### Declaration

```csharp
public static Vector3 Nearest(this Component position, IEnumerable<Vector3> targets, out float distance)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Component | position | The position to get the nearest target instance to. |
| System.Collections.Generic.IEnumerable&lt;Vector3&gt; | targets | The targets to get the nearest of. |
| System.Single | distance | The distance to the nearest target. |

##### Returns

| Type | Description |
| --- | --- |
| Vector3 | The nearest instance from the targets to the position. Will be the starting position if the targets list is empty. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsNearest_Nearest_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsNearest_Nearest_GameObject_System_Collections_Generic_IEnumerable_GameObject__System_Single__"></a>

#### Nearest(GameObject, IEnumerable&lt;GameObject&gt;, out Single)

The nearest instance to a position.

##### Declaration

```csharp
public static GameObject Nearest(this GameObject position, IEnumerable<GameObject> targets, out float distance)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| GameObject | position | The position to get the nearest target instance to. |
| System.Collections.Generic.IEnumerable&lt;GameObject&gt; | targets | The targets to get the nearest of. |
| System.Single | distance | The distance to the nearest target. |

##### Returns

| Type | Description |
| --- | --- |
| GameObject | The nearest instance from the targets to the position. Will be NULL if the targets list is empty. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsNearest_Nearest_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsNearest_Nearest_GameObject_System_Collections_Generic_IEnumerable_Transform__System_Single__"></a>

#### Nearest(GameObject, IEnumerable&lt;Transform&gt;, out Single)

The nearest instance to a position.

##### Declaration

```csharp
public static Transform Nearest(this GameObject position, IEnumerable<Transform> targets, out float distance)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| GameObject | position | The position to get the nearest target instance to. |
| System.Collections.Generic.IEnumerable&lt;Transform&gt; | targets | The targets to get the nearest of. |
| System.Single | distance | The distance to the nearest target. |

##### Returns

| Type | Description |
| --- | --- |
| Transform | The nearest instance from the targets to the position. Will be NULL if the targets list is empty. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsNearest_Nearest_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsNearest_Nearest_GameObject_System_Collections_Generic_IEnumerable_Vector2__System_Single__"></a>

#### Nearest(GameObject, IEnumerable&lt;Vector2&gt;, out Single)

The nearest instance to a position.

##### Declaration

```csharp
public static Vector2 Nearest(this GameObject position, IEnumerable<Vector2> targets, out float distance)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| GameObject | position | The position to get the nearest target instance to. |
| System.Collections.Generic.IEnumerable&lt;Vector2&gt; | targets | The targets to get the nearest of. |
| System.Single | distance | The distance to the nearest target. |

##### Returns

| Type | Description |
| --- | --- |
| Vector2 | The nearest instance from the targets to the position. Will be the starting position if the targets list is empty. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsNearest_Nearest_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsNearest_Nearest_GameObject_System_Collections_Generic_IEnumerable_Vector3__System_Single__"></a>

#### Nearest(GameObject, IEnumerable&lt;Vector3&gt;, out Single)

The nearest instance to a position.

##### Declaration

```csharp
public static Vector3 Nearest(this GameObject position, IEnumerable<Vector3> targets, out float distance)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| GameObject | position | The position to get the nearest target instance to. |
| System.Collections.Generic.IEnumerable&lt;Vector3&gt; | targets | The targets to get the nearest of. |
| System.Single | distance | The distance to the nearest target. |

##### Returns

| Type | Description |
| --- | --- |
| Vector3 | The nearest instance from the targets to the position. Will be the starting position if the targets list is empty. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsNearest_Nearest_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsNearest_Nearest_Transform_System_Collections_Generic_IEnumerable_GameObject__System_Single__"></a>

#### Nearest(Transform, IEnumerable&lt;GameObject&gt;, out Single)

The nearest instance to a position.

##### Declaration

```csharp
public static GameObject Nearest(this Transform position, IEnumerable<GameObject> targets, out float distance)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Transform | position | The position to get the nearest target instance to. |
| System.Collections.Generic.IEnumerable&lt;GameObject&gt; | targets | The targets to get the nearest of. |
| System.Single | distance | The distance to the nearest target. |

##### Returns

| Type | Description |
| --- | --- |
| GameObject | The nearest instance from the targets to the position. Will be NULL if the targets list is empty. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsNearest_Nearest_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsNearest_Nearest_Transform_System_Collections_Generic_IEnumerable_Transform__System_Single__"></a>

#### Nearest(Transform, IEnumerable&lt;Transform&gt;, out Single)

The nearest instance to a position.

##### Declaration

```csharp
public static Transform Nearest(this Transform position, IEnumerable<Transform> targets, out float distance)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Transform | position | The position to get the nearest target instance to. |
| System.Collections.Generic.IEnumerable&lt;Transform&gt; | targets | The targets to get the nearest of. |
| System.Single | distance | The distance to the nearest target. |

##### Returns

| Type | Description |
| --- | --- |
| Transform | The nearest instance from the targets to the position. Will be NULL if the targets list is empty. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsNearest_Nearest_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsNearest_Nearest_Transform_System_Collections_Generic_IEnumerable_Vector2__System_Single__"></a>

#### Nearest(Transform, IEnumerable&lt;Vector2&gt;, out Single)

The nearest instance to a position.

##### Declaration

```csharp
public static Vector2 Nearest(this Transform position, IEnumerable<Vector2> targets, out float distance)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Transform | position | The position to get the nearest target instance to. |
| System.Collections.Generic.IEnumerable&lt;Vector2&gt; | targets | The targets to get the nearest of. |
| System.Single | distance | The distance to the nearest target. |

##### Returns

| Type | Description |
| --- | --- |
| Vector2 | The nearest instance from the targets to the position. Will be the starting position if the targets list is empty. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsNearest_Nearest_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsNearest_Nearest_Transform_System_Collections_Generic_IEnumerable_Vector3__System_Single__"></a>

#### Nearest(Transform, IEnumerable&lt;Vector3&gt;, out Single)

The nearest instance to a position.

##### Declaration

```csharp
public static Vector3 Nearest(this Transform position, IEnumerable<Vector3> targets, out float distance)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Transform | position | The position to get the nearest target instance to. |
| System.Collections.Generic.IEnumerable&lt;Vector3&gt; | targets | The targets to get the nearest of. |
| System.Single | distance | The distance to the nearest target. |

##### Returns

| Type | Description |
| --- | --- |
| Vector3 | The nearest instance from the targets to the position. Will be the starting position if the targets list is empty. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsNearest_Nearest_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsNearest_Nearest_Vector2_System_Collections_Generic_IEnumerable_GameObject__System_Single__"></a>

#### Nearest(Vector2, IEnumerable&lt;GameObject&gt;, out Single)

The nearest instance to a position.

##### Declaration

```csharp
public static GameObject Nearest(this Vector2 position, IEnumerable<GameObject> targets, out float distance)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector2 | position | The position to get the nearest target instance to. |
| System.Collections.Generic.IEnumerable&lt;GameObject&gt; | targets | The targets to get the nearest of. |
| System.Single | distance | The distance to the nearest target. |

##### Returns

| Type | Description |
| --- | --- |
| GameObject | The nearest instance from the targets to the position. Will be NULL if the targets list is empty. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsNearest_Nearest_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsNearest_Nearest_Vector2_System_Collections_Generic_IEnumerable_Transform__System_Single__"></a>

#### Nearest(Vector2, IEnumerable&lt;Transform&gt;, out Single)

The nearest instance to a position.

##### Declaration

```csharp
public static Transform Nearest(this Vector2 position, IEnumerable<Transform> targets, out float distance)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector2 | position | The position to get the nearest target instance to. |
| System.Collections.Generic.IEnumerable&lt;Transform&gt; | targets | The targets to get the nearest of. |
| System.Single | distance | The distance to the nearest target. |

##### Returns

| Type | Description |
| --- | --- |
| Transform | The nearest instance from the targets to the position. Will be NULL if the targets list is empty. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsNearest_Nearest_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsNearest_Nearest_Vector2_System_Collections_Generic_IEnumerable_Vector2__System_Single__"></a>

#### Nearest(Vector2, IEnumerable&lt;Vector2&gt;, out Single)

The nearest instance to a position.

##### Declaration

```csharp
public static Vector2 Nearest(this Vector2 position, IEnumerable<Vector2> targets, out float distance)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector2 | position | The position to get the nearest target instance to. |
| System.Collections.Generic.IEnumerable&lt;Vector2&gt; | targets | The targets to get the nearest of. |
| System.Single | distance | The distance to the nearest target. |

##### Returns

| Type | Description |
| --- | --- |
| Vector2 | The nearest instance from the targets to the position. Will be the starting position if the targets list is empty. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsNearest_Nearest_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsNearest_Nearest_Vector2_System_Collections_Generic_IEnumerable_Vector3__System_Single__"></a>

#### Nearest(Vector2, IEnumerable&lt;Vector3&gt;, out Single)

The nearest instance to a position.

##### Declaration

```csharp
public static Vector3 Nearest(this Vector2 position, IEnumerable<Vector3> targets, out float distance)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector2 | position | The position to get the nearest target instance to. |
| System.Collections.Generic.IEnumerable&lt;Vector3&gt; | targets | The targets to get the nearest of. |
| System.Single | distance | The distance to the nearest target. |

##### Returns

| Type | Description |
| --- | --- |
| Vector3 | The nearest instance from the targets to the position. Will be the starting position if the targets list is empty. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsNearest_Nearest_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsNearest_Nearest_Vector3_System_Collections_Generic_IEnumerable_GameObject__System_Single__"></a>

#### Nearest(Vector3, IEnumerable&lt;GameObject&gt;, out Single)

The nearest instance to a position.

##### Declaration

```csharp
public static GameObject Nearest(this Vector3 position, IEnumerable<GameObject> targets, out float distance)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector3 | position | The position to get the nearest target instance to. |
| System.Collections.Generic.IEnumerable&lt;GameObject&gt; | targets | The targets to get the nearest of. |
| System.Single | distance | The distance to the nearest target. |

##### Returns

| Type | Description |
| --- | --- |
| GameObject | The nearest instance from the targets to the position. Will be NULL if the targets list is empty. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsNearest_Nearest_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsNearest_Nearest_Vector3_System_Collections_Generic_IEnumerable_Transform__System_Single__"></a>

#### Nearest(Vector3, IEnumerable&lt;Transform&gt;, out Single)

The nearest instance to a position.

##### Declaration

```csharp
public static Transform Nearest(this Vector3 position, IEnumerable<Transform> targets, out float distance)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector3 | position | The position to get the nearest target instance to. |
| System.Collections.Generic.IEnumerable&lt;Transform&gt; | targets | The targets to get the nearest of. |
| System.Single | distance | The distance to the nearest target. |

##### Returns

| Type | Description |
| --- | --- |
| Transform | The nearest instance from the targets to the position. Will be NULL if the targets list is empty. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsNearest_Nearest_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsNearest_Nearest_Vector3_System_Collections_Generic_IEnumerable_Vector2__System_Single__"></a>

#### Nearest(Vector3, IEnumerable&lt;Vector2&gt;, out Single)

The nearest instance to a position.

##### Declaration

```csharp
public static Vector2 Nearest(this Vector3 position, IEnumerable<Vector2> targets, out float distance)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector3 | position | The position to get the nearest target instance to. |
| System.Collections.Generic.IEnumerable&lt;Vector2&gt; | targets | The targets to get the nearest of. |
| System.Single | distance | The distance to the nearest target. |

##### Returns

| Type | Description |
| --- | --- |
| Vector2 | The nearest instance from the targets to the position. Will be the starting position if the targets list is empty. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsNearest_Nearest_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsNearest_Nearest_Vector3_System_Collections_Generic_IEnumerable_Vector3__System_Single__"></a>

#### Nearest(Vector3, IEnumerable&lt;Vector3&gt;, out Single)

The nearest instance to a position.

##### Declaration

```csharp
public static Vector3 Nearest(this Vector3 position, IEnumerable<Vector3> targets, out float distance)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector3 | position | The position to get the nearest target instance to. |
| System.Collections.Generic.IEnumerable&lt;Vector3&gt; | targets | The targets to get the nearest of. |
| System.Single | distance | The distance to the nearest target. |

##### Returns

| Type | Description |
| --- | --- |
| Vector3 | The nearest instance from the targets to the position. Will be the starting position if the targets list is empty. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsNearest_Nearest_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsNearest_Nearest__1_Component_System_Collections_Generic_IEnumerable___0__System_Single__"></a>

#### Nearest&lt;T&gt;(Component, IEnumerable&lt;T&gt;, out Single)

The nearest instance to a position.

##### Declaration

```csharp
public static T Nearest<T>(this Component position, IEnumerable<T> targets, out float distance)
    where T : Component
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Component | position | The position to get the nearest target instance to. |
| System.Collections.Generic.IEnumerable&lt;T&gt; | targets | The targets to get the nearest of. |
| System.Single | distance | The distance to the nearest target. |

##### Returns

| Type | Description |
| --- | --- |
| T | The nearest instance from the targets to the position. Will be NULL if the targets list is empty. |

##### Type Parameters

| Name | Description |
| --- | --- |
| T |  |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsNearest_Nearest_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsNearest_Nearest__1_GameObject_System_Collections_Generic_IEnumerable___0__System_Single__"></a>

#### Nearest&lt;T&gt;(GameObject, IEnumerable&lt;T&gt;, out Single)

The nearest instance to a position.

##### Declaration

```csharp
public static T Nearest<T>(this GameObject position, IEnumerable<T> targets, out float distance)
    where T : Component
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| GameObject | position | The position to get the nearest target instance to. |
| System.Collections.Generic.IEnumerable&lt;T&gt; | targets | The targets to get the nearest of. |
| System.Single | distance | The distance to the nearest target. |

##### Returns

| Type | Description |
| --- | --- |
| T | The nearest instance from the targets to the position. Will be NULL if the targets list is empty. |

##### Type Parameters

| Name | Description |
| --- | --- |
| T |  |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsNearest_Nearest_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsNearest_Nearest__1_Transform_System_Collections_Generic_IEnumerable___0__System_Single__"></a>

#### Nearest&lt;T&gt;(Transform, IEnumerable&lt;T&gt;, out Single)

The nearest instance to a position.

##### Declaration

```csharp
public static T Nearest<T>(this Transform position, IEnumerable<T> targets, out float distance)
    where T : Component
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Transform | position | The position to get the nearest target instance to. |
| System.Collections.Generic.IEnumerable&lt;T&gt; | targets | The targets to get the nearest of. |
| System.Single | distance | The distance to the nearest target. |

##### Returns

| Type | Description |
| --- | --- |
| T | The nearest instance from the targets to the position. Will be NULL if the targets list is empty. |

##### Type Parameters

| Name | Description |
| --- | --- |
| T |  |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsNearest_Nearest_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsNearest_Nearest__1_Vector2_System_Collections_Generic_IEnumerable___0__System_Single__"></a>

#### Nearest&lt;T&gt;(Vector2, IEnumerable&lt;T&gt;, out Single)

The nearest instance to a position.

##### Declaration

```csharp
public static T Nearest<T>(this Vector2 position, IEnumerable<T> targets, out float distance)
    where T : Component
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector2 | position | The position to get the nearest target instance to. |
| System.Collections.Generic.IEnumerable&lt;T&gt; | targets | The targets to get the nearest of. |
| System.Single | distance | The distance to the nearest target. |

##### Returns

| Type | Description |
| --- | --- |
| T | The nearest instance from the targets to the position. Will be NULL if the targets list is empty. |

##### Type Parameters

| Name | Description |
| --- | --- |
| T |  |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsNearest_Nearest_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsNearest_Nearest__1_Vector3_System_Collections_Generic_IEnumerable___0__System_Single__"></a>

#### Nearest&lt;T&gt;(Vector3, IEnumerable&lt;T&gt;, out Single)

The nearest instance to a position.

##### Declaration

```csharp
public static T Nearest<T>(this Vector3 position, IEnumerable<T> targets, out float distance)
    where T : Component
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector3 | position | The position to get the nearest target instance to. |
| System.Collections.Generic.IEnumerable&lt;T&gt; | targets | The targets to get the nearest of. |
| System.Single | distance | The distance to the nearest target. |

##### Returns

| Type | Description |
| --- | --- |
| T | The nearest instance from the targets to the position. Will be NULL if the targets list is empty. |

##### Type Parameters

| Name | Description |
| --- | --- |
| T |  |