<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsFarthest"></a>

# Class KaijuAgentsFarthest

Extension methods to get the farthest object from a given position along the X and Z axes. All three-dimensional vectors will be flattened via methods in [KaijuAgentsFlatten](KaijuSolutions.Agents.Extensions.KaijuAgentsFlatten.md "KaijuAgentsFlatten").

##### Inheritance

System.Object

KaijuAgentsFarthest

###### **Namespace**: [KaijuSolutions.Agents.Extensions](KaijuSolutions.Agents.Extensions.md "KaijuSolutions.Agents.Extensions")

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsFarthest_syntax"></a>

##### Syntax

```csharp
public static class KaijuAgentsFarthest
```

<a id="methods"></a>

### Methods

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsFarthest_Farthest_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsFarthest_Farthest_Component_System_Collections_Generic_IEnumerable_GameObject__System_Single__"></a>

#### Farthest(Component, IEnumerable&lt;GameObject&gt;, out Single)

The farthest instance from a position.

##### Declaration

```csharp
public static GameObject Farthest(this Component position, IEnumerable<GameObject> targets, out float distance)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Component | position | The position to get the farthest target instance from. |
| System.Collections.Generic.IEnumerable&lt;GameObject&gt; | targets | The targets to get the farthest from. |
| System.Single | distance | The distance to the farthest target. |

##### Returns

| Type | Description |
| --- | --- |
| GameObject | The farthest instance from the targets to the position. Will be NULL if the targets list is empty. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsFarthest_Farthest_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsFarthest_Farthest_Component_System_Collections_Generic_IEnumerable_Transform__System_Single__"></a>

#### Farthest(Component, IEnumerable&lt;Transform&gt;, out Single)

The farthest instance from a position.

##### Declaration

```csharp
public static Transform Farthest(this Component position, IEnumerable<Transform> targets, out float distance)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Component | position | The position to get the farthest target instance from. |
| System.Collections.Generic.IEnumerable&lt;Transform&gt; | targets | The targets to get the farthest from. |
| System.Single | distance | The distance to the farthest target. |

##### Returns

| Type | Description |
| --- | --- |
| Transform | The farthest instance from the targets to the position. Will be NULL if the targets list is empty. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsFarthest_Farthest_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsFarthest_Farthest_Component_System_Collections_Generic_IEnumerable_Vector2__System_Single__"></a>

#### Farthest(Component, IEnumerable&lt;Vector2&gt;, out Single)

The farthest instance from a position.

##### Declaration

```csharp
public static Vector2 Farthest(this Component position, IEnumerable<Vector2> targets, out float distance)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Component | position | The position to get the farthest target instance from. |
| System.Collections.Generic.IEnumerable&lt;Vector2&gt; | targets | The targets to get the farthest from. |
| System.Single | distance | The distance to the farthest target. |

##### Returns

| Type | Description |
| --- | --- |
| Vector2 | The farthest instance from the targets to the position. Will be the starting position if the targets list is empty. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsFarthest_Farthest_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsFarthest_Farthest_Component_System_Collections_Generic_IEnumerable_Vector3__System_Single__"></a>

#### Farthest(Component, IEnumerable&lt;Vector3&gt;, out Single)

The farthest instance from a position.

##### Declaration

```csharp
public static Vector3 Farthest(this Component position, IEnumerable<Vector3> targets, out float distance)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Component | position | The position to get the farthest target instance from. |
| System.Collections.Generic.IEnumerable&lt;Vector3&gt; | targets | The targets to get the farthest from. |
| System.Single | distance | The distance to the farthest target. |

##### Returns

| Type | Description |
| --- | --- |
| Vector3 | The farthest instance from the targets to the position. Will be the starting position if the targets list is empty. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsFarthest_Farthest_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsFarthest_Farthest_GameObject_System_Collections_Generic_IEnumerable_GameObject__System_Single__"></a>

#### Farthest(GameObject, IEnumerable&lt;GameObject&gt;, out Single)

The farthest instance from a position.

##### Declaration

```csharp
public static GameObject Farthest(this GameObject position, IEnumerable<GameObject> targets, out float distance)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| GameObject | position | The position to get the farthest target instance from. |
| System.Collections.Generic.IEnumerable&lt;GameObject&gt; | targets | The targets to get the farthest from. |
| System.Single | distance | The distance to the farthest target. |

##### Returns

| Type | Description |
| --- | --- |
| GameObject | The farthest instance from the targets to the position. Will be NULL if the targets list is empty. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsFarthest_Farthest_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsFarthest_Farthest_GameObject_System_Collections_Generic_IEnumerable_Transform__System_Single__"></a>

#### Farthest(GameObject, IEnumerable&lt;Transform&gt;, out Single)

The farthest instance from a position.

##### Declaration

```csharp
public static Transform Farthest(this GameObject position, IEnumerable<Transform> targets, out float distance)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| GameObject | position | The position to get the farthest target instance from. |
| System.Collections.Generic.IEnumerable&lt;Transform&gt; | targets | The targets to get the farthest from. |
| System.Single | distance | The distance to the farthest target. |

##### Returns

| Type | Description |
| --- | --- |
| Transform | The farthest instance from the targets to the position. Will be NULL if the targets list is empty. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsFarthest_Farthest_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsFarthest_Farthest_GameObject_System_Collections_Generic_IEnumerable_Vector2__System_Single__"></a>

#### Farthest(GameObject, IEnumerable&lt;Vector2&gt;, out Single)

The farthest instance from a position.

##### Declaration

```csharp
public static Vector2 Farthest(this GameObject position, IEnumerable<Vector2> targets, out float distance)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| GameObject | position | The position to get the farthest target instance from. |
| System.Collections.Generic.IEnumerable&lt;Vector2&gt; | targets | The targets to get the farthest from. |
| System.Single | distance | The distance to the farthest target. |

##### Returns

| Type | Description |
| --- | --- |
| Vector2 | The farthest instance from the targets to the position. Will be the starting position if the targets list is empty. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsFarthest_Farthest_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsFarthest_Farthest_GameObject_System_Collections_Generic_IEnumerable_Vector3__System_Single__"></a>

#### Farthest(GameObject, IEnumerable&lt;Vector3&gt;, out Single)

The farthest instance from a position.

##### Declaration

```csharp
public static Vector3 Farthest(this GameObject position, IEnumerable<Vector3> targets, out float distance)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| GameObject | position | The position to get the farthest target instance from. |
| System.Collections.Generic.IEnumerable&lt;Vector3&gt; | targets | The targets to get the farthest from. |
| System.Single | distance | The distance to the farthest target. |

##### Returns

| Type | Description |
| --- | --- |
| Vector3 | The farthest instance from the targets to the position. Will be the starting position if the targets list is empty. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsFarthest_Farthest_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsFarthest_Farthest_Transform_System_Collections_Generic_IEnumerable_GameObject__System_Single__"></a>

#### Farthest(Transform, IEnumerable&lt;GameObject&gt;, out Single)

The farthest instance from a position.

##### Declaration

```csharp
public static GameObject Farthest(this Transform position, IEnumerable<GameObject> targets, out float distance)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Transform | position | The position to get the farthest target instance from. |
| System.Collections.Generic.IEnumerable&lt;GameObject&gt; | targets | The targets to get the farthest from. |
| System.Single | distance | The distance to the farthest target. |

##### Returns

| Type | Description |
| --- | --- |
| GameObject | The farthest instance from the targets to the position. Will be NULL if the targets list is empty. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsFarthest_Farthest_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsFarthest_Farthest_Transform_System_Collections_Generic_IEnumerable_Transform__System_Single__"></a>

#### Farthest(Transform, IEnumerable&lt;Transform&gt;, out Single)

The farthest instance from a position.

##### Declaration

```csharp
public static Transform Farthest(this Transform position, IEnumerable<Transform> targets, out float distance)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Transform | position | The position to get the farthest target instance from. |
| System.Collections.Generic.IEnumerable&lt;Transform&gt; | targets | The targets to get the farthest from. |
| System.Single | distance | The distance to the farthest target. |

##### Returns

| Type | Description |
| --- | --- |
| Transform | The farthest instance from the targets to the position. Will be NULL if the targets list is empty. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsFarthest_Farthest_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsFarthest_Farthest_Transform_System_Collections_Generic_IEnumerable_Vector2__System_Single__"></a>

#### Farthest(Transform, IEnumerable&lt;Vector2&gt;, out Single)

The farthest instance from a position.

##### Declaration

```csharp
public static Vector2 Farthest(this Transform position, IEnumerable<Vector2> targets, out float distance)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Transform | position | The position to get the farthest target instance from. |
| System.Collections.Generic.IEnumerable&lt;Vector2&gt; | targets | The targets to get the farthest from. |
| System.Single | distance | The distance to the farthest target. |

##### Returns

| Type | Description |
| --- | --- |
| Vector2 | The farthest instance from the targets to the position. Will be the starting position if the targets list is empty. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsFarthest_Farthest_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsFarthest_Farthest_Transform_System_Collections_Generic_IEnumerable_Vector3__System_Single__"></a>

#### Farthest(Transform, IEnumerable&lt;Vector3&gt;, out Single)

The farthest instance from a position.

##### Declaration

```csharp
public static Vector3 Farthest(this Transform position, IEnumerable<Vector3> targets, out float distance)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Transform | position | The position to get the farthest target instance from. |
| System.Collections.Generic.IEnumerable&lt;Vector3&gt; | targets | The targets to get the farthest from. |
| System.Single | distance | The distance to the farthest target. |

##### Returns

| Type | Description |
| --- | --- |
| Vector3 | The farthest instance from the targets to the position. Will be the starting position if the targets list is empty. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsFarthest_Farthest_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsFarthest_Farthest_Vector2_System_Collections_Generic_IEnumerable_GameObject__System_Single__"></a>

#### Farthest(Vector2, IEnumerable&lt;GameObject&gt;, out Single)

The farthest instance from a position.

##### Declaration

```csharp
public static GameObject Farthest(this Vector2 position, IEnumerable<GameObject> targets, out float distance)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector2 | position | The position to get the farthest target instance from. |
| System.Collections.Generic.IEnumerable&lt;GameObject&gt; | targets | The targets to get the farthest from. |
| System.Single | distance | The distance to the farthest target. |

##### Returns

| Type | Description |
| --- | --- |
| GameObject | The farthest instance from the targets to the position. Will be NULL if the targets list is empty. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsFarthest_Farthest_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsFarthest_Farthest_Vector2_System_Collections_Generic_IEnumerable_Transform__System_Single__"></a>

#### Farthest(Vector2, IEnumerable&lt;Transform&gt;, out Single)

The farthest instance from a position.

##### Declaration

```csharp
public static Transform Farthest(this Vector2 position, IEnumerable<Transform> targets, out float distance)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector2 | position | The position to get the farthest target instance from. |
| System.Collections.Generic.IEnumerable&lt;Transform&gt; | targets | The targets to get the farthest from. |
| System.Single | distance | The distance to the farthest target. |

##### Returns

| Type | Description |
| --- | --- |
| Transform | The farthest instance from the targets to the position. Will be NULL if the targets list is empty. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsFarthest_Farthest_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsFarthest_Farthest_Vector2_System_Collections_Generic_IEnumerable_Vector2__System_Single__"></a>

#### Farthest(Vector2, IEnumerable&lt;Vector2&gt;, out Single)

The farthest instance from a position.

##### Declaration

```csharp
public static Vector2 Farthest(this Vector2 position, IEnumerable<Vector2> targets, out float distance)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector2 | position | The position to get the farthest target instance from. |
| System.Collections.Generic.IEnumerable&lt;Vector2&gt; | targets | The targets to get the farthest from. |
| System.Single | distance | The distance to the farthest target. |

##### Returns

| Type | Description |
| --- | --- |
| Vector2 | The farthest instance from the targets to the position. Will be the starting position if the targets list is empty. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsFarthest_Farthest_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsFarthest_Farthest_Vector2_System_Collections_Generic_IEnumerable_Vector3__System_Single__"></a>

#### Farthest(Vector2, IEnumerable&lt;Vector3&gt;, out Single)

The farthest instance from a position.

##### Declaration

```csharp
public static Vector3 Farthest(this Vector2 position, IEnumerable<Vector3> targets, out float distance)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector2 | position | The position to get the farthest target instance from. |
| System.Collections.Generic.IEnumerable&lt;Vector3&gt; | targets | The targets to get the farthest from. |
| System.Single | distance | The distance to the farthest target. |

##### Returns

| Type | Description |
| --- | --- |
| Vector3 | The farthest instance from the targets to the position. Will be the starting position if the targets list is empty. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsFarthest_Farthest_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsFarthest_Farthest_Vector3_System_Collections_Generic_IEnumerable_GameObject__System_Single__"></a>

#### Farthest(Vector3, IEnumerable&lt;GameObject&gt;, out Single)

The farthest instance from a position.

##### Declaration

```csharp
public static GameObject Farthest(this Vector3 position, IEnumerable<GameObject> targets, out float distance)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector3 | position | The position to get the farthest target instance from. |
| System.Collections.Generic.IEnumerable&lt;GameObject&gt; | targets | The targets to get the farthest from. |
| System.Single | distance | The distance to the farthest target. |

##### Returns

| Type | Description |
| --- | --- |
| GameObject | The farthest instance from the targets to the position. Will be NULL if the targets list is empty. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsFarthest_Farthest_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsFarthest_Farthest_Vector3_System_Collections_Generic_IEnumerable_Transform__System_Single__"></a>

#### Farthest(Vector3, IEnumerable&lt;Transform&gt;, out Single)

The farthest instance from a position.

##### Declaration

```csharp
public static Transform Farthest(this Vector3 position, IEnumerable<Transform> targets, out float distance)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector3 | position | The position to get the farthest target instance from. |
| System.Collections.Generic.IEnumerable&lt;Transform&gt; | targets | The targets to get the farthest from. |
| System.Single | distance | The distance to the farthest target. |

##### Returns

| Type | Description |
| --- | --- |
| Transform | The farthest instance from the targets to the position. Will be NULL if the targets list is empty. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsFarthest_Farthest_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsFarthest_Farthest_Vector3_System_Collections_Generic_IEnumerable_Vector2__System_Single__"></a>

#### Farthest(Vector3, IEnumerable&lt;Vector2&gt;, out Single)

The farthest instance from a position.

##### Declaration

```csharp
public static Vector2 Farthest(this Vector3 position, IEnumerable<Vector2> targets, out float distance)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector3 | position | The position to get the farthest target instance from. |
| System.Collections.Generic.IEnumerable&lt;Vector2&gt; | targets | The targets to get the farthest from. |
| System.Single | distance | The distance to the farthest target. |

##### Returns

| Type | Description |
| --- | --- |
| Vector2 | The farthest instance from the targets to the position. Will be the starting position if the targets list is empty. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsFarthest_Farthest_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsFarthest_Farthest_Vector3_System_Collections_Generic_IEnumerable_Vector3__System_Single__"></a>

#### Farthest(Vector3, IEnumerable&lt;Vector3&gt;, out Single)

The farthest instance from a position.

##### Declaration

```csharp
public static Vector3 Farthest(this Vector3 position, IEnumerable<Vector3> targets, out float distance)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector3 | position | The position to get the farthest target instance from. |
| System.Collections.Generic.IEnumerable&lt;Vector3&gt; | targets | The targets to get the farthest from. |
| System.Single | distance | The distance to the farthest target. |

##### Returns

| Type | Description |
| --- | --- |
| Vector3 | The farthest instance from the targets to the position. Will be the starting position if the targets list is empty. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsFarthest_Farthest_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsFarthest_Farthest__1_Component_System_Collections_Generic_IEnumerable___0__System_Single__"></a>

#### Farthest&lt;T&gt;(Component, IEnumerable&lt;T&gt;, out Single)

The farthest instance from a position.

##### Declaration

```csharp
public static T Farthest<T>(this Component position, IEnumerable<T> targets, out float distance)
    where T : Component
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Component | position | The position to get the farthest target instance from. |
| System.Collections.Generic.IEnumerable&lt;T&gt; | targets | The targets to get the farthest from. |
| System.Single | distance | The distance to the farthest target. |

##### Returns

| Type | Description |
| --- | --- |
| T | The farthest instance from the targets to the position. Will be NULL if the targets list is empty. |

##### Type Parameters

| Name | Description |
| --- | --- |
| T |  |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsFarthest_Farthest_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsFarthest_Farthest__1_GameObject_System_Collections_Generic_IEnumerable___0__System_Single__"></a>

#### Farthest&lt;T&gt;(GameObject, IEnumerable&lt;T&gt;, out Single)

The farthest instance from a position.

##### Declaration

```csharp
public static T Farthest<T>(this GameObject position, IEnumerable<T> targets, out float distance)
    where T : Component
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| GameObject | position | The position to get the farthest target instance from. |
| System.Collections.Generic.IEnumerable&lt;T&gt; | targets | The targets to get the farthest from. |
| System.Single | distance | The distance to the farthest target. |

##### Returns

| Type | Description |
| --- | --- |
| T | The farthest instance from the targets to the position. Will be NULL if the targets list is empty. |

##### Type Parameters

| Name | Description |
| --- | --- |
| T |  |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsFarthest_Farthest_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsFarthest_Farthest__1_Transform_System_Collections_Generic_IEnumerable___0__System_Single__"></a>

#### Farthest&lt;T&gt;(Transform, IEnumerable&lt;T&gt;, out Single)

The farthest instance from a position.

##### Declaration

```csharp
public static T Farthest<T>(this Transform position, IEnumerable<T> targets, out float distance)
    where T : Component
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Transform | position | The position to get the farthest target instance from. |
| System.Collections.Generic.IEnumerable&lt;T&gt; | targets | The targets to get the farthest from. |
| System.Single | distance | The distance to the farthest target. |

##### Returns

| Type | Description |
| --- | --- |
| T | The farthest instance from the targets to the position. Will be NULL if the targets list is empty. |

##### Type Parameters

| Name | Description |
| --- | --- |
| T |  |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsFarthest_Farthest_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsFarthest_Farthest__1_Vector2_System_Collections_Generic_IEnumerable___0__System_Single__"></a>

#### Farthest&lt;T&gt;(Vector2, IEnumerable&lt;T&gt;, out Single)

The farthest instance from a position.

##### Declaration

```csharp
public static T Farthest<T>(this Vector2 position, IEnumerable<T> targets, out float distance)
    where T : Component
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector2 | position | The position to get the farthest target instance from. |
| System.Collections.Generic.IEnumerable&lt;T&gt; | targets | The targets to get the farthest from. |
| System.Single | distance | The distance to the farthest target. |

##### Returns

| Type | Description |
| --- | --- |
| T | The farthest instance from the targets to the position. Will be NULL if the targets list is empty. |

##### Type Parameters

| Name | Description |
| --- | --- |
| T |  |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsFarthest_Farthest_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsFarthest_Farthest__1_Vector3_System_Collections_Generic_IEnumerable___0__System_Single__"></a>

#### Farthest&lt;T&gt;(Vector3, IEnumerable&lt;T&gt;, out Single)

The farthest instance from a position.

##### Declaration

```csharp
public static T Farthest<T>(this Vector3 position, IEnumerable<T> targets, out float distance)
    where T : Component
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector3 | position | The position to get the farthest target instance from. |
| System.Collections.Generic.IEnumerable&lt;T&gt; | targets | The targets to get the farthest from. |
| System.Single | distance | The distance to the farthest target. |

##### Returns

| Type | Description |
| --- | --- |
| T | The farthest instance from the targets to the position. Will be NULL if the targets list is empty. |

##### Type Parameters

| Name | Description |
| --- | --- |
| T |  |