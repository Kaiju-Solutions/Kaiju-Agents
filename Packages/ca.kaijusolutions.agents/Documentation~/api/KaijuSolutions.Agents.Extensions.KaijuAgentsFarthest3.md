<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsFarthest3"></a>

# Class KaijuAgentsFarthest3

Extension methods to get the farthest object from a given position along all three axes. Any [Vector2](https://docs.unity.com/en-us/engine/latest/script-reference/unityengine/vector2 "Vector2") values will be expanded via the [Expand(Vector2)](KaijuSolutions.Agents.Extensions.KaijuAgentsExpand.md#KaijuSolutions_Agents_Extensions_KaijuAgentsExpand_Expand_Vector2_ "KaijuAgentsExpand.Expand(Vector2);") method.

##### Inheritance

System.Object

KaijuAgentsFarthest3

###### **Namespace**: [KaijuSolutions.Agents.Extensions](KaijuSolutions.Agents.Extensions.md "KaijuSolutions.Agents.Extensions")

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsFarthest3_syntax"></a>

##### Syntax

```csharp
public static class KaijuAgentsFarthest3
```

<a id="methods"></a>

### Methods

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsFarthest3_Farthest3_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsFarthest3_Farthest3_Component_System_Collections_Generic_IEnumerable_GameObject__System_Single__"></a>

#### Farthest3(Component, IEnumerable&lt;GameObject&gt;, out Single)

The farthest instance across all three axes to a position.

##### Declaration

```csharp
public static GameObject Farthest3(this Component position, IEnumerable<GameObject> targets, out float distance)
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

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsFarthest3_Farthest3_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsFarthest3_Farthest3_Component_System_Collections_Generic_IEnumerable_Transform__System_Single__"></a>

#### Farthest3(Component, IEnumerable&lt;Transform&gt;, out Single)

The farthest instance across all three axes to a position.

##### Declaration

```csharp
public static Transform Farthest3(this Component position, IEnumerable<Transform> targets, out float distance)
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

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsFarthest3_Farthest3_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsFarthest3_Farthest3_Component_System_Collections_Generic_IEnumerable_Vector3__System_Single__"></a>

#### Farthest3(Component, IEnumerable&lt;Vector3&gt;, out Single)

The farthest instance across all three axes to a position.

##### Declaration

```csharp
public static Vector3 Farthest3(this Component position, IEnumerable<Vector3> targets, out float distance)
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

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsFarthest3_Farthest3_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsFarthest3_Farthest3_GameObject_System_Collections_Generic_IEnumerable_GameObject__System_Single__"></a>

#### Farthest3(GameObject, IEnumerable&lt;GameObject&gt;, out Single)

The farthest instance across all three axes to a position.

##### Declaration

```csharp
public static GameObject Farthest3(this GameObject position, IEnumerable<GameObject> targets, out float distance)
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

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsFarthest3_Farthest3_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsFarthest3_Farthest3_GameObject_System_Collections_Generic_IEnumerable_Transform__System_Single__"></a>

#### Farthest3(GameObject, IEnumerable&lt;Transform&gt;, out Single)

The farthest instance across all three axes to a position.

##### Declaration

```csharp
public static Transform Farthest3(this GameObject position, IEnumerable<Transform> targets, out float distance)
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

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsFarthest3_Farthest3_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsFarthest3_Farthest3_GameObject_System_Collections_Generic_IEnumerable_Vector3__System_Single__"></a>

#### Farthest3(GameObject, IEnumerable&lt;Vector3&gt;, out Single)

The farthest instance across all three axes to a position.

##### Declaration

```csharp
public static Vector3 Farthest3(this GameObject position, IEnumerable<Vector3> targets, out float distance)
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

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsFarthest3_Farthest3_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsFarthest3_Farthest3_Transform_System_Collections_Generic_IEnumerable_GameObject__System_Single__"></a>

#### Farthest3(Transform, IEnumerable&lt;GameObject&gt;, out Single)

The farthest instance across all three axes to a position.

##### Declaration

```csharp
public static GameObject Farthest3(this Transform position, IEnumerable<GameObject> targets, out float distance)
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

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsFarthest3_Farthest3_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsFarthest3_Farthest3_Transform_System_Collections_Generic_IEnumerable_Transform__System_Single__"></a>

#### Farthest3(Transform, IEnumerable&lt;Transform&gt;, out Single)

The farthest instance across all three axes to a position.

##### Declaration

```csharp
public static Transform Farthest3(this Transform position, IEnumerable<Transform> targets, out float distance)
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

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsFarthest3_Farthest3_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsFarthest3_Farthest3_Transform_System_Collections_Generic_IEnumerable_Vector3__System_Single__"></a>

#### Farthest3(Transform, IEnumerable&lt;Vector3&gt;, out Single)

The farthest instance across all three axes to a position.

##### Declaration

```csharp
public static Vector3 Farthest3(this Transform position, IEnumerable<Vector3> targets, out float distance)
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

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsFarthest3_Farthest3_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsFarthest3_Farthest3_Vector2_System_Collections_Generic_IEnumerable_GameObject__System_Single__"></a>

#### Farthest3(Vector2, IEnumerable&lt;GameObject&gt;, out Single)

The farthest instance across all three axes to a position.

##### Declaration

```csharp
public static GameObject Farthest3(this Vector2 position, IEnumerable<GameObject> targets, out float distance)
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

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsFarthest3_Farthest3_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsFarthest3_Farthest3_Vector2_System_Collections_Generic_IEnumerable_Transform__System_Single__"></a>

#### Farthest3(Vector2, IEnumerable&lt;Transform&gt;, out Single)

The farthest instance across all three axes to a position.

##### Declaration

```csharp
public static Transform Farthest3(this Vector2 position, IEnumerable<Transform> targets, out float distance)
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

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsFarthest3_Farthest3_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsFarthest3_Farthest3_Vector2_System_Collections_Generic_IEnumerable_Vector3__System_Single__"></a>

#### Farthest3(Vector2, IEnumerable&lt;Vector3&gt;, out Single)

The farthest instance across all three axes to a position.

##### Declaration

```csharp
public static Vector3 Farthest3(this Vector2 position, IEnumerable<Vector3> targets, out float distance)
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

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsFarthest3_Farthest3_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsFarthest3_Farthest3_Vector3_System_Collections_Generic_IEnumerable_GameObject__System_Single__"></a>

#### Farthest3(Vector3, IEnumerable&lt;GameObject&gt;, out Single)

The farthest instance across all three axes to a position.

##### Declaration

```csharp
public static GameObject Farthest3(this Vector3 position, IEnumerable<GameObject> targets, out float distance)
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

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsFarthest3_Farthest3_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsFarthest3_Farthest3_Vector3_System_Collections_Generic_IEnumerable_Transform__System_Single__"></a>

#### Farthest3(Vector3, IEnumerable&lt;Transform&gt;, out Single)

The farthest instance across all three axes to a position.

##### Declaration

```csharp
public static Transform Farthest3(this Vector3 position, IEnumerable<Transform> targets, out float distance)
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

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsFarthest3_Farthest3_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsFarthest3_Farthest3_Vector3_System_Collections_Generic_IEnumerable_Vector3__System_Single__"></a>

#### Farthest3(Vector3, IEnumerable&lt;Vector3&gt;, out Single)

The farthest instance across all three axes to a position.

##### Declaration

```csharp
public static Vector3 Farthest3(this Vector3 position, IEnumerable<Vector3> targets, out float distance)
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

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsFarthest3_Farthest3_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsFarthest3_Farthest3__1_Component_System_Collections_Generic_IEnumerable___0__System_Single__"></a>

#### Farthest3&lt;T&gt;(Component, IEnumerable&lt;T&gt;, out Single)

The farthest instance across all three axes to a position.

##### Declaration

```csharp
public static T Farthest3<T>(this Component position, IEnumerable<T> targets, out float distance)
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

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsFarthest3_Farthest3_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsFarthest3_Farthest3__1_GameObject_System_Collections_Generic_IEnumerable___0__System_Single__"></a>

#### Farthest3&lt;T&gt;(GameObject, IEnumerable&lt;T&gt;, out Single)

The farthest instance across all three axes to a position.

##### Declaration

```csharp
public static T Farthest3<T>(this GameObject position, IEnumerable<T> targets, out float distance)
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

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsFarthest3_Farthest3_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsFarthest3_Farthest3__1_Transform_System_Collections_Generic_IEnumerable___0__System_Single__"></a>

#### Farthest3&lt;T&gt;(Transform, IEnumerable&lt;T&gt;, out Single)

The farthest instance across all three axes to a position.

##### Declaration

```csharp
public static T Farthest3<T>(this Transform position, IEnumerable<T> targets, out float distance)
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

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsFarthest3_Farthest3_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsFarthest3_Farthest3__1_Vector2_System_Collections_Generic_IEnumerable___0__System_Single__"></a>

#### Farthest3&lt;T&gt;(Vector2, IEnumerable&lt;T&gt;, out Single)

The farthest instance across all three axes to a position.

##### Declaration

```csharp
public static T Farthest3<T>(this Vector2 position, IEnumerable<T> targets, out float distance)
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

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsFarthest3_Farthest3_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsFarthest3_Farthest3__1_Vector3_System_Collections_Generic_IEnumerable___0__System_Single__"></a>

#### Farthest3&lt;T&gt;(Vector3, IEnumerable&lt;T&gt;, out Single)

The farthest instance across all three axes to a position.

##### Declaration

```csharp
public static T Farthest3<T>(this Vector3 position, IEnumerable<T> targets, out float distance)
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