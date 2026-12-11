<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortDistance"></a>

# Class KaijuAgentsSortDistance

Extension methods for sorting objects by their distance to a given position along the X and Z axes. All three-dimensional vectors will be flattened via methods in [KaijuAgentsFlatten](KaijuSolutions.Agents.Extensions.KaijuAgentsFlatten.md "KaijuAgentsFlatten").

##### Inheritance

System.Object

KaijuAgentsSortDistance

###### **Namespace**: [KaijuSolutions.Agents.Extensions](KaijuSolutions.Agents.Extensions.md "KaijuSolutions.Agents.Extensions")

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortDistance_syntax"></a>

##### Syntax

```csharp
public static class KaijuAgentsSortDistance
```

<a id="methods"></a>

### Methods

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortDistance_SortDistance_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortDistance_SortDistance_Component_GameObject___System_Boolean_System_Nullable_KaijuSolutions_Agents_Extensions_KaijuAngleSortMode__System_Nullable_Vector2__"></a>

#### SortDistance(Component, GameObject[], Boolean, Nullable&lt;KaijuAngleSortMode&gt;, Nullable&lt;Vector2&gt;)

Sort targets from a position.

##### Declaration

```csharp
public static void SortDistance(this Component position, GameObject[] targets, bool farthest = false, KaijuAngleSortMode? mode = null, Vector2? forward = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Component | position | The position to sort in relation to. |
| GameObject[] | targets | The targets to sort. |
| System.Boolean | farthest | If this should sort by farthest items first. |
| System.Nullable&lt;[KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode")&gt; | mode | How to break ties based on angle. |
| System.Nullable&lt;Vector2&gt; | forward | The forward direction to break ties on. If NULL, the position's forward will be used. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortDistance_SortDistance_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortDistance_SortDistance_Component_System_Collections_Generic_IEnumerable_GameObject__System_Boolean_System_Nullable_KaijuSolutions_Agents_Extensions_KaijuAngleSortMode__System_Nullable_Vector2__"></a>

#### SortDistance(Component, IEnumerable&lt;GameObject&gt;, Boolean, Nullable&lt;KaijuAngleSortMode&gt;, Nullable&lt;Vector2&gt;)

Sort targets from a position. This version will produce garbage, and it is recommended to use an inplace method instead.

##### Declaration

```csharp
public static GameObject[] SortDistance(this Component position, IEnumerable<GameObject> targets, bool farthest = false, KaijuAngleSortMode? mode = null, Vector2? forward = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Component | position | The position to sort in relation to. |
| System.Collections.Generic.IEnumerable&lt;GameObject&gt; | targets | The targets to sort. |
| System.Boolean | farthest | If this should sort by farthest items first. |
| System.Nullable&lt;[KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode")&gt; | mode | How to break ties based on angle. |
| System.Nullable&lt;Vector2&gt; | forward | The forward direction to break ties on. If NULL, the position's forward will be used. |

##### Returns

| Type | Description |
| --- | --- |
| GameObject[] | The sorted array. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortDistance_SortDistance_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortDistance_SortDistance_Component_System_Collections_Generic_IEnumerable_Transform__System_Boolean_System_Nullable_KaijuSolutions_Agents_Extensions_KaijuAngleSortMode__System_Nullable_Vector2__"></a>

#### SortDistance(Component, IEnumerable&lt;Transform&gt;, Boolean, Nullable&lt;KaijuAngleSortMode&gt;, Nullable&lt;Vector2&gt;)

Sort targets from a position. This version will produce garbage, and it is recommended to use an inplace method instead.

##### Declaration

```csharp
public static Transform[] SortDistance(this Component position, IEnumerable<Transform> targets, bool farthest = false, KaijuAngleSortMode? mode = null, Vector2? forward = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Component | position | The position to sort in relation to. |
| System.Collections.Generic.IEnumerable&lt;Transform&gt; | targets | The targets to sort. |
| System.Boolean | farthest | If this should sort by farthest items first. |
| System.Nullable&lt;[KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode")&gt; | mode | How to break ties based on angle. |
| System.Nullable&lt;Vector2&gt; | forward | The forward direction to break ties on. If NULL, the position's forward will be used. |

##### Returns

| Type | Description |
| --- | --- |
| Transform[] | The sorted array. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortDistance_SortDistance_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortDistance_SortDistance_Component_System_Collections_Generic_IEnumerable_Vector2__System_Boolean_System_Nullable_KaijuSolutions_Agents_Extensions_KaijuAngleSortMode__System_Nullable_Vector2__"></a>

#### SortDistance(Component, IEnumerable&lt;Vector2&gt;, Boolean, Nullable&lt;KaijuAngleSortMode&gt;, Nullable&lt;Vector2&gt;)

Sort targets from a position. This version will produce garbage, and it is recommended to use an inplace method instead.

##### Declaration

```csharp
public static Vector2[] SortDistance(this Component position, IEnumerable<Vector2> targets, bool farthest = false, KaijuAngleSortMode? mode = null, Vector2? forward = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Component | position | The position to sort in relation to. |
| System.Collections.Generic.IEnumerable&lt;Vector2&gt; | targets | The targets to sort. |
| System.Boolean | farthest | If this should sort by farthest items first. |
| System.Nullable&lt;[KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode")&gt; | mode | How to break ties based on angle. |
| System.Nullable&lt;Vector2&gt; | forward | The forward direction to break ties on. If NULL, the position's forward will be used. |

##### Returns

| Type | Description |
| --- | --- |
| Vector2[] | The sorted array. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortDistance_SortDistance_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortDistance_SortDistance_Component_System_Collections_Generic_IEnumerable_Vector3__System_Boolean_System_Nullable_KaijuSolutions_Agents_Extensions_KaijuAngleSortMode__System_Nullable_Vector2__"></a>

#### SortDistance(Component, IEnumerable&lt;Vector3&gt;, Boolean, Nullable&lt;KaijuAngleSortMode&gt;, Nullable&lt;Vector2&gt;)

Sort targets from a position. This version will produce garbage, and it is recommended to use an inplace method instead.

##### Declaration

```csharp
public static Vector3[] SortDistance(this Component position, IEnumerable<Vector3> targets, bool farthest = false, KaijuAngleSortMode? mode = null, Vector2? forward = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Component | position | The position to sort in relation to. |
| System.Collections.Generic.IEnumerable&lt;Vector3&gt; | targets | The targets to sort. |
| System.Boolean | farthest | If this should sort by farthest items first. |
| System.Nullable&lt;[KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode")&gt; | mode | How to break ties based on angle. |
| System.Nullable&lt;Vector2&gt; | forward | The forward direction to break ties on. If NULL, the position's forward will be used. |

##### Returns

| Type | Description |
| --- | --- |
| Vector3[] | The sorted array. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortDistance_SortDistance_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortDistance_SortDistance_Component_System_Collections_Generic_List_GameObject__System_Boolean_System_Nullable_KaijuSolutions_Agents_Extensions_KaijuAngleSortMode__System_Nullable_Vector2__"></a>

#### SortDistance(Component, List&lt;GameObject&gt;, Boolean, Nullable&lt;KaijuAngleSortMode&gt;, Nullable&lt;Vector2&gt;)

Sort targets from a position.

##### Declaration

```csharp
public static void SortDistance(this Component position, List<GameObject> targets, bool farthest = false, KaijuAngleSortMode? mode = null, Vector2? forward = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Component | position | The position to sort in relation to. |
| System.Collections.Generic.List&lt;GameObject&gt; | targets | The targets to sort. |
| System.Boolean | farthest | If this should sort by farthest items first. |
| System.Nullable&lt;[KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode")&gt; | mode | How to break ties based on angle. |
| System.Nullable&lt;Vector2&gt; | forward | The forward direction to break ties on. If NULL, the position's forward will be used. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortDistance_SortDistance_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortDistance_SortDistance_Component_System_Collections_Generic_List_Transform__System_Boolean_System_Nullable_KaijuSolutions_Agents_Extensions_KaijuAngleSortMode__System_Nullable_Vector2__"></a>

#### SortDistance(Component, List&lt;Transform&gt;, Boolean, Nullable&lt;KaijuAngleSortMode&gt;, Nullable&lt;Vector2&gt;)

Sort targets from a position.

##### Declaration

```csharp
public static void SortDistance(this Component position, List<Transform> targets, bool farthest = false, KaijuAngleSortMode? mode = null, Vector2? forward = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Component | position | The position to sort in relation to. |
| System.Collections.Generic.List&lt;Transform&gt; | targets | The targets to sort. |
| System.Boolean | farthest | If this should sort by farthest items first. |
| System.Nullable&lt;[KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode")&gt; | mode | How to break ties based on angle. |
| System.Nullable&lt;Vector2&gt; | forward | The forward direction to break ties on. If NULL, the position's forward will be used. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortDistance_SortDistance_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortDistance_SortDistance_Component_System_Collections_Generic_List_Vector2__System_Boolean_System_Nullable_KaijuSolutions_Agents_Extensions_KaijuAngleSortMode__System_Nullable_Vector2__"></a>

#### SortDistance(Component, List&lt;Vector2&gt;, Boolean, Nullable&lt;KaijuAngleSortMode&gt;, Nullable&lt;Vector2&gt;)

Sort targets from a position.

##### Declaration

```csharp
public static void SortDistance(this Component position, List<Vector2> targets, bool farthest = false, KaijuAngleSortMode? mode = null, Vector2? forward = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Component | position | The position to sort in relation to. |
| System.Collections.Generic.List&lt;Vector2&gt; | targets | The targets to sort. |
| System.Boolean | farthest | If this should sort by farthest items first. |
| System.Nullable&lt;[KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode")&gt; | mode | How to break ties based on angle. |
| System.Nullable&lt;Vector2&gt; | forward | The forward direction to break ties on. If NULL, the position's forward will be used. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortDistance_SortDistance_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortDistance_SortDistance_Component_System_Collections_Generic_List_Vector3__System_Boolean_System_Nullable_KaijuSolutions_Agents_Extensions_KaijuAngleSortMode__System_Nullable_Vector2__"></a>

#### SortDistance(Component, List&lt;Vector3&gt;, Boolean, Nullable&lt;KaijuAngleSortMode&gt;, Nullable&lt;Vector2&gt;)

Sort targets from a position.

##### Declaration

```csharp
public static void SortDistance(this Component position, List<Vector3> targets, bool farthest = false, KaijuAngleSortMode? mode = null, Vector2? forward = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Component | position | The position to sort in relation to. |
| System.Collections.Generic.List&lt;Vector3&gt; | targets | The targets to sort. |
| System.Boolean | farthest | If this should sort by farthest items first. |
| System.Nullable&lt;[KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode")&gt; | mode | How to break ties based on angle. |
| System.Nullable&lt;Vector2&gt; | forward | The forward direction to break ties on. If NULL, the position's forward will be used. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortDistance_SortDistance_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortDistance_SortDistance_Component_Transform___System_Boolean_System_Nullable_KaijuSolutions_Agents_Extensions_KaijuAngleSortMode__System_Nullable_Vector2__"></a>

#### SortDistance(Component, Transform[], Boolean, Nullable&lt;KaijuAngleSortMode&gt;, Nullable&lt;Vector2&gt;)

Sort targets from a position.

##### Declaration

```csharp
public static void SortDistance(this Component position, Transform[] targets, bool farthest = false, KaijuAngleSortMode? mode = null, Vector2? forward = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Component | position | The position to sort in relation to. |
| Transform[] | targets | The targets to sort. |
| System.Boolean | farthest | If this should sort by farthest items first. |
| System.Nullable&lt;[KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode")&gt; | mode | How to break ties based on angle. |
| System.Nullable&lt;Vector2&gt; | forward | The forward direction to break ties on. If NULL, the position's forward will be used. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortDistance_SortDistance_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortDistance_SortDistance_Component_Vector2___System_Boolean_System_Nullable_KaijuSolutions_Agents_Extensions_KaijuAngleSortMode__System_Nullable_Vector2__"></a>

#### SortDistance(Component, Vector2[], Boolean, Nullable&lt;KaijuAngleSortMode&gt;, Nullable&lt;Vector2&gt;)

Sort targets from a position.

##### Declaration

```csharp
public static void SortDistance(this Component position, Vector2[] targets, bool farthest = false, KaijuAngleSortMode? mode = null, Vector2? forward = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Component | position | The position to sort in relation to. |
| Vector2[] | targets | The targets to sort. |
| System.Boolean | farthest | If this should sort by farthest items first. |
| System.Nullable&lt;[KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode")&gt; | mode | How to break ties based on angle. |
| System.Nullable&lt;Vector2&gt; | forward | The forward direction to break ties on. If NULL, the position's forward will be used. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortDistance_SortDistance_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortDistance_SortDistance_Component_Vector3___System_Boolean_System_Nullable_KaijuSolutions_Agents_Extensions_KaijuAngleSortMode__System_Nullable_Vector2__"></a>

#### SortDistance(Component, Vector3[], Boolean, Nullable&lt;KaijuAngleSortMode&gt;, Nullable&lt;Vector2&gt;)

Sort targets from a position.

##### Declaration

```csharp
public static void SortDistance(this Component position, Vector3[] targets, bool farthest = false, KaijuAngleSortMode? mode = null, Vector2? forward = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Component | position | The position to sort in relation to. |
| Vector3[] | targets | The targets to sort. |
| System.Boolean | farthest | If this should sort by farthest items first. |
| System.Nullable&lt;[KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode")&gt; | mode | How to break ties based on angle. |
| System.Nullable&lt;Vector2&gt; | forward | The forward direction to break ties on. If NULL, the position's forward will be used. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortDistance_SortDistance_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortDistance_SortDistance_GameObject_GameObject___System_Boolean_System_Nullable_KaijuSolutions_Agents_Extensions_KaijuAngleSortMode__System_Nullable_Vector2__"></a>

#### SortDistance(GameObject, GameObject[], Boolean, Nullable&lt;KaijuAngleSortMode&gt;, Nullable&lt;Vector2&gt;)

Sort targets from a position.

##### Declaration

```csharp
public static void SortDistance(this GameObject position, GameObject[] targets, bool farthest = false, KaijuAngleSortMode? mode = null, Vector2? forward = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| GameObject | position | The position to sort in relation to. |
| GameObject[] | targets | The targets to sort. |
| System.Boolean | farthest | If this should sort by farthest items first. |
| System.Nullable&lt;[KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode")&gt; | mode | How to break ties based on angle. |
| System.Nullable&lt;Vector2&gt; | forward | The forward direction to break ties on. If NULL, the position's forward will be used. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortDistance_SortDistance_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortDistance_SortDistance_GameObject_System_Collections_Generic_IEnumerable_GameObject__System_Boolean_System_Nullable_KaijuSolutions_Agents_Extensions_KaijuAngleSortMode__System_Nullable_Vector2__"></a>

#### SortDistance(GameObject, IEnumerable&lt;GameObject&gt;, Boolean, Nullable&lt;KaijuAngleSortMode&gt;, Nullable&lt;Vector2&gt;)

Sort targets from a position. This version will produce garbage, and it is recommended to use an inplace method instead.

##### Declaration

```csharp
public static GameObject[] SortDistance(this GameObject position, IEnumerable<GameObject> targets, bool farthest = false, KaijuAngleSortMode? mode = null, Vector2? forward = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| GameObject | position | The position to sort in relation to. |
| System.Collections.Generic.IEnumerable&lt;GameObject&gt; | targets | The targets to sort. |
| System.Boolean | farthest | If this should sort by farthest items first. |
| System.Nullable&lt;[KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode")&gt; | mode | How to break ties based on angle. |
| System.Nullable&lt;Vector2&gt; | forward | The forward direction to break ties on. If NULL, the position's forward will be used. |

##### Returns

| Type | Description |
| --- | --- |
| GameObject[] | The sorted array. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortDistance_SortDistance_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortDistance_SortDistance_GameObject_System_Collections_Generic_IEnumerable_Transform__System_Boolean_System_Nullable_KaijuSolutions_Agents_Extensions_KaijuAngleSortMode__System_Nullable_Vector2__"></a>

#### SortDistance(GameObject, IEnumerable&lt;Transform&gt;, Boolean, Nullable&lt;KaijuAngleSortMode&gt;, Nullable&lt;Vector2&gt;)

Sort targets from a position. This version will produce garbage, and it is recommended to use an inplace method instead.

##### Declaration

```csharp
public static Transform[] SortDistance(this GameObject position, IEnumerable<Transform> targets, bool farthest = false, KaijuAngleSortMode? mode = null, Vector2? forward = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| GameObject | position | The position to sort in relation to. |
| System.Collections.Generic.IEnumerable&lt;Transform&gt; | targets | The targets to sort. |
| System.Boolean | farthest | If this should sort by farthest items first. |
| System.Nullable&lt;[KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode")&gt; | mode | How to break ties based on angle. |
| System.Nullable&lt;Vector2&gt; | forward | The forward direction to break ties on. If NULL, the position's forward will be used. |

##### Returns

| Type | Description |
| --- | --- |
| Transform[] | The sorted array. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortDistance_SortDistance_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortDistance_SortDistance_GameObject_System_Collections_Generic_IEnumerable_Vector2__System_Boolean_System_Nullable_KaijuSolutions_Agents_Extensions_KaijuAngleSortMode__System_Nullable_Vector2__"></a>

#### SortDistance(GameObject, IEnumerable&lt;Vector2&gt;, Boolean, Nullable&lt;KaijuAngleSortMode&gt;, Nullable&lt;Vector2&gt;)

Sort targets from a position. This version will produce garbage, and it is recommended to use an inplace method instead.

##### Declaration

```csharp
public static Vector2[] SortDistance(this GameObject position, IEnumerable<Vector2> targets, bool farthest = false, KaijuAngleSortMode? mode = null, Vector2? forward = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| GameObject | position | The position to sort in relation to. |
| System.Collections.Generic.IEnumerable&lt;Vector2&gt; | targets | The targets to sort. |
| System.Boolean | farthest | If this should sort by farthest items first. |
| System.Nullable&lt;[KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode")&gt; | mode | How to break ties based on angle. |
| System.Nullable&lt;Vector2&gt; | forward | The forward direction to break ties on. If NULL, the position's forward will be used. |

##### Returns

| Type | Description |
| --- | --- |
| Vector2[] | The sorted array. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortDistance_SortDistance_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortDistance_SortDistance_GameObject_System_Collections_Generic_IEnumerable_Vector3__System_Boolean_System_Nullable_KaijuSolutions_Agents_Extensions_KaijuAngleSortMode__System_Nullable_Vector2__"></a>

#### SortDistance(GameObject, IEnumerable&lt;Vector3&gt;, Boolean, Nullable&lt;KaijuAngleSortMode&gt;, Nullable&lt;Vector2&gt;)

Sort targets from a position. This version will produce garbage, and it is recommended to use an inplace method instead.

##### Declaration

```csharp
public static Vector3[] SortDistance(this GameObject position, IEnumerable<Vector3> targets, bool farthest = false, KaijuAngleSortMode? mode = null, Vector2? forward = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| GameObject | position | The position to sort in relation to. |
| System.Collections.Generic.IEnumerable&lt;Vector3&gt; | targets | The targets to sort. |
| System.Boolean | farthest | If this should sort by farthest items first. |
| System.Nullable&lt;[KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode")&gt; | mode | How to break ties based on angle. |
| System.Nullable&lt;Vector2&gt; | forward | The forward direction to break ties on. If NULL, the position's forward will be used. |

##### Returns

| Type | Description |
| --- | --- |
| Vector3[] | The sorted array. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortDistance_SortDistance_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortDistance_SortDistance_GameObject_System_Collections_Generic_List_GameObject__System_Boolean_System_Nullable_KaijuSolutions_Agents_Extensions_KaijuAngleSortMode__System_Nullable_Vector2__"></a>

#### SortDistance(GameObject, List&lt;GameObject&gt;, Boolean, Nullable&lt;KaijuAngleSortMode&gt;, Nullable&lt;Vector2&gt;)

Sort targets from a position.

##### Declaration

```csharp
public static void SortDistance(this GameObject position, List<GameObject> targets, bool farthest = false, KaijuAngleSortMode? mode = null, Vector2? forward = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| GameObject | position | The position to sort in relation to. |
| System.Collections.Generic.List&lt;GameObject&gt; | targets | The targets to sort. |
| System.Boolean | farthest | If this should sort by farthest items first. |
| System.Nullable&lt;[KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode")&gt; | mode | How to break ties based on angle. |
| System.Nullable&lt;Vector2&gt; | forward | The forward direction to break ties on. If NULL, the position's forward will be used. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortDistance_SortDistance_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortDistance_SortDistance_GameObject_System_Collections_Generic_List_Transform__System_Boolean_System_Nullable_KaijuSolutions_Agents_Extensions_KaijuAngleSortMode__System_Nullable_Vector2__"></a>

#### SortDistance(GameObject, List&lt;Transform&gt;, Boolean, Nullable&lt;KaijuAngleSortMode&gt;, Nullable&lt;Vector2&gt;)

Sort targets from a position.

##### Declaration

```csharp
public static void SortDistance(this GameObject position, List<Transform> targets, bool farthest = false, KaijuAngleSortMode? mode = null, Vector2? forward = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| GameObject | position | The position to sort in relation to. |
| System.Collections.Generic.List&lt;Transform&gt; | targets | The targets to sort. |
| System.Boolean | farthest | If this should sort by farthest items first. |
| System.Nullable&lt;[KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode")&gt; | mode | How to break ties based on angle. |
| System.Nullable&lt;Vector2&gt; | forward | The forward direction to break ties on. If NULL, the position's forward will be used. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortDistance_SortDistance_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortDistance_SortDistance_GameObject_System_Collections_Generic_List_Vector2__System_Boolean_System_Nullable_KaijuSolutions_Agents_Extensions_KaijuAngleSortMode__System_Nullable_Vector2__"></a>

#### SortDistance(GameObject, List&lt;Vector2&gt;, Boolean, Nullable&lt;KaijuAngleSortMode&gt;, Nullable&lt;Vector2&gt;)

Sort targets from a position.

##### Declaration

```csharp
public static void SortDistance(this GameObject position, List<Vector2> targets, bool farthest = false, KaijuAngleSortMode? mode = null, Vector2? forward = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| GameObject | position | The position to sort in relation to. |
| System.Collections.Generic.List&lt;Vector2&gt; | targets | The targets to sort. |
| System.Boolean | farthest | If this should sort by farthest items first. |
| System.Nullable&lt;[KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode")&gt; | mode | How to break ties based on angle. |
| System.Nullable&lt;Vector2&gt; | forward | The forward direction to break ties on. If NULL, the position's forward will be used. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortDistance_SortDistance_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortDistance_SortDistance_GameObject_System_Collections_Generic_List_Vector3__System_Boolean_System_Nullable_KaijuSolutions_Agents_Extensions_KaijuAngleSortMode__System_Nullable_Vector2__"></a>

#### SortDistance(GameObject, List&lt;Vector3&gt;, Boolean, Nullable&lt;KaijuAngleSortMode&gt;, Nullable&lt;Vector2&gt;)

Sort targets from a position.

##### Declaration

```csharp
public static void SortDistance(this GameObject position, List<Vector3> targets, bool farthest = false, KaijuAngleSortMode? mode = null, Vector2? forward = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| GameObject | position | The position to sort in relation to. |
| System.Collections.Generic.List&lt;Vector3&gt; | targets | The targets to sort. |
| System.Boolean | farthest | If this should sort by farthest items first. |
| System.Nullable&lt;[KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode")&gt; | mode | How to break ties based on angle. |
| System.Nullable&lt;Vector2&gt; | forward | The forward direction to break ties on. If NULL, the position's forward will be used. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortDistance_SortDistance_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortDistance_SortDistance_GameObject_Transform___System_Boolean_System_Nullable_KaijuSolutions_Agents_Extensions_KaijuAngleSortMode__System_Nullable_Vector2__"></a>

#### SortDistance(GameObject, Transform[], Boolean, Nullable&lt;KaijuAngleSortMode&gt;, Nullable&lt;Vector2&gt;)

Sort targets from a position.

##### Declaration

```csharp
public static void SortDistance(this GameObject position, Transform[] targets, bool farthest = false, KaijuAngleSortMode? mode = null, Vector2? forward = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| GameObject | position | The position to sort in relation to. |
| Transform[] | targets | The targets to sort. |
| System.Boolean | farthest | If this should sort by farthest items first. |
| System.Nullable&lt;[KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode")&gt; | mode | How to break ties based on angle. |
| System.Nullable&lt;Vector2&gt; | forward | The forward direction to break ties on. If NULL, the position's forward will be used. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortDistance_SortDistance_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortDistance_SortDistance_GameObject_Vector2___System_Boolean_System_Nullable_KaijuSolutions_Agents_Extensions_KaijuAngleSortMode__System_Nullable_Vector2__"></a>

#### SortDistance(GameObject, Vector2[], Boolean, Nullable&lt;KaijuAngleSortMode&gt;, Nullable&lt;Vector2&gt;)

Sort targets from a position.

##### Declaration

```csharp
public static void SortDistance(this GameObject position, Vector2[] targets, bool farthest = false, KaijuAngleSortMode? mode = null, Vector2? forward = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| GameObject | position | The position to sort in relation to. |
| Vector2[] | targets | The targets to sort. |
| System.Boolean | farthest | If this should sort by farthest items first. |
| System.Nullable&lt;[KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode")&gt; | mode | How to break ties based on angle. |
| System.Nullable&lt;Vector2&gt; | forward | The forward direction to break ties on. If NULL, the position's forward will be used. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortDistance_SortDistance_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortDistance_SortDistance_GameObject_Vector3___System_Boolean_System_Nullable_KaijuSolutions_Agents_Extensions_KaijuAngleSortMode__System_Nullable_Vector2__"></a>

#### SortDistance(GameObject, Vector3[], Boolean, Nullable&lt;KaijuAngleSortMode&gt;, Nullable&lt;Vector2&gt;)

Sort targets from a position.

##### Declaration

```csharp
public static void SortDistance(this GameObject position, Vector3[] targets, bool farthest = false, KaijuAngleSortMode? mode = null, Vector2? forward = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| GameObject | position | The position to sort in relation to. |
| Vector3[] | targets | The targets to sort. |
| System.Boolean | farthest | If this should sort by farthest items first. |
| System.Nullable&lt;[KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode")&gt; | mode | How to break ties based on angle. |
| System.Nullable&lt;Vector2&gt; | forward | The forward direction to break ties on. If NULL, the position's forward will be used. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortDistance_SortDistance_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortDistance_SortDistance_Transform_GameObject___System_Boolean_System_Nullable_KaijuSolutions_Agents_Extensions_KaijuAngleSortMode__System_Nullable_Vector2__"></a>

#### SortDistance(Transform, GameObject[], Boolean, Nullable&lt;KaijuAngleSortMode&gt;, Nullable&lt;Vector2&gt;)

Sort targets from a position.

##### Declaration

```csharp
public static void SortDistance(this Transform position, GameObject[] targets, bool farthest = false, KaijuAngleSortMode? mode = null, Vector2? forward = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Transform | position | The position to sort in relation to. |
| GameObject[] | targets | The targets to sort. |
| System.Boolean | farthest | If this should sort by farthest items first. |
| System.Nullable&lt;[KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode")&gt; | mode | How to break ties based on angle. |
| System.Nullable&lt;Vector2&gt; | forward | The forward direction to break ties on. If NULL, the position's forward will be used. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortDistance_SortDistance_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortDistance_SortDistance_Transform_System_Collections_Generic_IEnumerable_GameObject__System_Boolean_System_Nullable_KaijuSolutions_Agents_Extensions_KaijuAngleSortMode__System_Nullable_Vector2__"></a>

#### SortDistance(Transform, IEnumerable&lt;GameObject&gt;, Boolean, Nullable&lt;KaijuAngleSortMode&gt;, Nullable&lt;Vector2&gt;)

Sort targets from a position. This version will produce garbage, and it is recommended to use an inplace method instead.

##### Declaration

```csharp
public static GameObject[] SortDistance(this Transform position, IEnumerable<GameObject> targets, bool farthest = false, KaijuAngleSortMode? mode = null, Vector2? forward = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Transform | position | The position to sort in relation to. |
| System.Collections.Generic.IEnumerable&lt;GameObject&gt; | targets | The targets to sort. |
| System.Boolean | farthest | If this should sort by farthest items first. |
| System.Nullable&lt;[KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode")&gt; | mode | How to break ties based on angle. |
| System.Nullable&lt;Vector2&gt; | forward | The forward direction to break ties on. If NULL, the position's forward will be used. |

##### Returns

| Type | Description |
| --- | --- |
| GameObject[] | The sorted array. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortDistance_SortDistance_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortDistance_SortDistance_Transform_System_Collections_Generic_IEnumerable_Transform__System_Boolean_System_Nullable_KaijuSolutions_Agents_Extensions_KaijuAngleSortMode__System_Nullable_Vector2__"></a>

#### SortDistance(Transform, IEnumerable&lt;Transform&gt;, Boolean, Nullable&lt;KaijuAngleSortMode&gt;, Nullable&lt;Vector2&gt;)

Sort targets from a position. This version will produce garbage, and it is recommended to use an inplace method instead.

##### Declaration

```csharp
public static Transform[] SortDistance(this Transform position, IEnumerable<Transform> targets, bool farthest = false, KaijuAngleSortMode? mode = null, Vector2? forward = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Transform | position | The position to sort in relation to. |
| System.Collections.Generic.IEnumerable&lt;Transform&gt; | targets | The targets to sort. |
| System.Boolean | farthest | If this should sort by farthest items first. |
| System.Nullable&lt;[KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode")&gt; | mode | How to break ties based on angle. |
| System.Nullable&lt;Vector2&gt; | forward | The forward direction to break ties on. If NULL, the position's forward will be used. |

##### Returns

| Type | Description |
| --- | --- |
| Transform[] | The sorted array. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortDistance_SortDistance_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortDistance_SortDistance_Transform_System_Collections_Generic_IEnumerable_Vector2__System_Boolean_System_Nullable_KaijuSolutions_Agents_Extensions_KaijuAngleSortMode__System_Nullable_Vector2__"></a>

#### SortDistance(Transform, IEnumerable&lt;Vector2&gt;, Boolean, Nullable&lt;KaijuAngleSortMode&gt;, Nullable&lt;Vector2&gt;)

Sort targets from a position. This version will produce garbage, and it is recommended to use an inplace method instead.

##### Declaration

```csharp
public static Vector2[] SortDistance(this Transform position, IEnumerable<Vector2> targets, bool farthest = false, KaijuAngleSortMode? mode = null, Vector2? forward = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Transform | position | The position to sort in relation to. |
| System.Collections.Generic.IEnumerable&lt;Vector2&gt; | targets | The targets to sort. |
| System.Boolean | farthest | If this should sort by farthest items first. |
| System.Nullable&lt;[KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode")&gt; | mode | How to break ties based on angle. |
| System.Nullable&lt;Vector2&gt; | forward | The forward direction to break ties on. If NULL, the position's forward will be used. |

##### Returns

| Type | Description |
| --- | --- |
| Vector2[] | The sorted array. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortDistance_SortDistance_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortDistance_SortDistance_Transform_System_Collections_Generic_IEnumerable_Vector3__System_Boolean_System_Nullable_KaijuSolutions_Agents_Extensions_KaijuAngleSortMode__System_Nullable_Vector2__"></a>

#### SortDistance(Transform, IEnumerable&lt;Vector3&gt;, Boolean, Nullable&lt;KaijuAngleSortMode&gt;, Nullable&lt;Vector2&gt;)

Sort targets from a position. This version will produce garbage, and it is recommended to use an inplace method instead.

##### Declaration

```csharp
public static Vector3[] SortDistance(this Transform position, IEnumerable<Vector3> targets, bool farthest = false, KaijuAngleSortMode? mode = null, Vector2? forward = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Transform | position | The position to sort in relation to. |
| System.Collections.Generic.IEnumerable&lt;Vector3&gt; | targets | The targets to sort. |
| System.Boolean | farthest | If this should sort by farthest items first. |
| System.Nullable&lt;[KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode")&gt; | mode | How to break ties based on angle. |
| System.Nullable&lt;Vector2&gt; | forward | The forward direction to break ties on. If NULL, the position's forward will be used. |

##### Returns

| Type | Description |
| --- | --- |
| Vector3[] | The sorted array. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortDistance_SortDistance_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortDistance_SortDistance_Transform_System_Collections_Generic_List_GameObject__System_Boolean_System_Nullable_KaijuSolutions_Agents_Extensions_KaijuAngleSortMode__System_Nullable_Vector2__"></a>

#### SortDistance(Transform, List&lt;GameObject&gt;, Boolean, Nullable&lt;KaijuAngleSortMode&gt;, Nullable&lt;Vector2&gt;)

Sort targets from a position.

##### Declaration

```csharp
public static void SortDistance(this Transform position, List<GameObject> targets, bool farthest = false, KaijuAngleSortMode? mode = null, Vector2? forward = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Transform | position | The position to sort in relation to. |
| System.Collections.Generic.List&lt;GameObject&gt; | targets | The targets to sort. |
| System.Boolean | farthest | If this should sort by farthest items first. |
| System.Nullable&lt;[KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode")&gt; | mode | How to break ties based on angle. |
| System.Nullable&lt;Vector2&gt; | forward | The forward direction to break ties on. If NULL, the position's forward will be used. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortDistance_SortDistance_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortDistance_SortDistance_Transform_System_Collections_Generic_List_Transform__System_Boolean_System_Nullable_KaijuSolutions_Agents_Extensions_KaijuAngleSortMode__System_Nullable_Vector2__"></a>

#### SortDistance(Transform, List&lt;Transform&gt;, Boolean, Nullable&lt;KaijuAngleSortMode&gt;, Nullable&lt;Vector2&gt;)

Sort targets from a position.

##### Declaration

```csharp
public static void SortDistance(this Transform position, List<Transform> targets, bool farthest = false, KaijuAngleSortMode? mode = null, Vector2? forward = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Transform | position | The position to sort in relation to. |
| System.Collections.Generic.List&lt;Transform&gt; | targets | The targets to sort. |
| System.Boolean | farthest | If this should sort by farthest items first. |
| System.Nullable&lt;[KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode")&gt; | mode | How to break ties based on angle. |
| System.Nullable&lt;Vector2&gt; | forward | The forward direction to break ties on. If NULL, the position's forward will be used. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortDistance_SortDistance_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortDistance_SortDistance_Transform_System_Collections_Generic_List_Vector2__System_Boolean_System_Nullable_KaijuSolutions_Agents_Extensions_KaijuAngleSortMode__System_Nullable_Vector2__"></a>

#### SortDistance(Transform, List&lt;Vector2&gt;, Boolean, Nullable&lt;KaijuAngleSortMode&gt;, Nullable&lt;Vector2&gt;)

Sort targets from a position.

##### Declaration

```csharp
public static void SortDistance(this Transform position, List<Vector2> targets, bool farthest = false, KaijuAngleSortMode? mode = null, Vector2? forward = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Transform | position | The position to sort in relation to. |
| System.Collections.Generic.List&lt;Vector2&gt; | targets | The targets to sort. |
| System.Boolean | farthest | If this should sort by farthest items first. |
| System.Nullable&lt;[KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode")&gt; | mode | How to break ties based on angle. |
| System.Nullable&lt;Vector2&gt; | forward | The forward direction to break ties on. If NULL, the position's forward will be used. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortDistance_SortDistance_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortDistance_SortDistance_Transform_System_Collections_Generic_List_Vector3__System_Boolean_System_Nullable_KaijuSolutions_Agents_Extensions_KaijuAngleSortMode__System_Nullable_Vector2__"></a>

#### SortDistance(Transform, List&lt;Vector3&gt;, Boolean, Nullable&lt;KaijuAngleSortMode&gt;, Nullable&lt;Vector2&gt;)

Sort targets from a position.

##### Declaration

```csharp
public static void SortDistance(this Transform position, List<Vector3> targets, bool farthest = false, KaijuAngleSortMode? mode = null, Vector2? forward = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Transform | position | The position to sort in relation to. |
| System.Collections.Generic.List&lt;Vector3&gt; | targets | The targets to sort. |
| System.Boolean | farthest | If this should sort by farthest items first. |
| System.Nullable&lt;[KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode")&gt; | mode | How to break ties based on angle. |
| System.Nullable&lt;Vector2&gt; | forward | The forward direction to break ties on. If NULL, the position's forward will be used. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortDistance_SortDistance_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortDistance_SortDistance_Transform_Transform___System_Boolean_System_Nullable_KaijuSolutions_Agents_Extensions_KaijuAngleSortMode__System_Nullable_Vector2__"></a>

#### SortDistance(Transform, Transform[], Boolean, Nullable&lt;KaijuAngleSortMode&gt;, Nullable&lt;Vector2&gt;)

Sort targets from a position.

##### Declaration

```csharp
public static void SortDistance(this Transform position, Transform[] targets, bool farthest = false, KaijuAngleSortMode? mode = null, Vector2? forward = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Transform | position | The position to sort in relation to. |
| Transform[] | targets | The targets to sort. |
| System.Boolean | farthest | If this should sort by farthest items first. |
| System.Nullable&lt;[KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode")&gt; | mode | How to break ties based on angle. |
| System.Nullable&lt;Vector2&gt; | forward | The forward direction to break ties on. If NULL, the position's forward will be used. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortDistance_SortDistance_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortDistance_SortDistance_Transform_Vector2___System_Boolean_System_Nullable_KaijuSolutions_Agents_Extensions_KaijuAngleSortMode__System_Nullable_Vector2__"></a>

#### SortDistance(Transform, Vector2[], Boolean, Nullable&lt;KaijuAngleSortMode&gt;, Nullable&lt;Vector2&gt;)

Sort targets from a position.

##### Declaration

```csharp
public static void SortDistance(this Transform position, Vector2[] targets, bool farthest = false, KaijuAngleSortMode? mode = null, Vector2? forward = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Transform | position | The position to sort in relation to. |
| Vector2[] | targets | The targets to sort. |
| System.Boolean | farthest | If this should sort by farthest items first. |
| System.Nullable&lt;[KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode")&gt; | mode | How to break ties based on angle. |
| System.Nullable&lt;Vector2&gt; | forward | The forward direction to break ties on. If NULL, the position's forward will be used. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortDistance_SortDistance_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortDistance_SortDistance_Transform_Vector3___System_Boolean_System_Nullable_KaijuSolutions_Agents_Extensions_KaijuAngleSortMode__System_Nullable_Vector2__"></a>

#### SortDistance(Transform, Vector3[], Boolean, Nullable&lt;KaijuAngleSortMode&gt;, Nullable&lt;Vector2&gt;)

Sort targets from a position.

##### Declaration

```csharp
public static void SortDistance(this Transform position, Vector3[] targets, bool farthest = false, KaijuAngleSortMode? mode = null, Vector2? forward = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Transform | position | The position to sort in relation to. |
| Vector3[] | targets | The targets to sort. |
| System.Boolean | farthest | If this should sort by farthest items first. |
| System.Nullable&lt;[KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode")&gt; | mode | How to break ties based on angle. |
| System.Nullable&lt;Vector2&gt; | forward | The forward direction to break ties on. If NULL, the position's forward will be used. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortDistance_SortDistance_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortDistance_SortDistance_Vector2_GameObject___System_Boolean_System_Nullable_KaijuSolutions_Agents_Extensions_KaijuAngleSortMode__System_Nullable_Vector2__"></a>

#### SortDistance(Vector2, GameObject[], Boolean, Nullable&lt;KaijuAngleSortMode&gt;, Nullable&lt;Vector2&gt;)

Sort targets from a position.

##### Declaration

```csharp
public static void SortDistance(this Vector2 position, GameObject[] targets, bool farthest = false, KaijuAngleSortMode? mode = null, Vector2? forward = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector2 | position | The position to sort in relation to. |
| GameObject[] | targets | The targets to sort. |
| System.Boolean | farthest | If this should sort by farthest items first. |
| System.Nullable&lt;[KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode")&gt; | mode | How to break ties based on angle. |
| System.Nullable&lt;Vector2&gt; | forward | The forward direction to break ties on. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortDistance_SortDistance_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortDistance_SortDistance_Vector2_System_Collections_Generic_IEnumerable_GameObject__System_Boolean_System_Nullable_KaijuSolutions_Agents_Extensions_KaijuAngleSortMode__System_Nullable_Vector2__"></a>

#### SortDistance(Vector2, IEnumerable&lt;GameObject&gt;, Boolean, Nullable&lt;KaijuAngleSortMode&gt;, Nullable&lt;Vector2&gt;)

Sort targets from a position. This version will produce garbage, and it is recommended to use an inplace method instead.

##### Declaration

```csharp
public static GameObject[] SortDistance(this Vector2 position, IEnumerable<GameObject> targets, bool farthest = false, KaijuAngleSortMode? mode = null, Vector2? forward = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector2 | position | The position to sort in relation to. |
| System.Collections.Generic.IEnumerable&lt;GameObject&gt; | targets | The targets to sort. |
| System.Boolean | farthest | If this should sort by farthest items first. |
| System.Nullable&lt;[KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode")&gt; | mode | How to break ties based on angle. |
| System.Nullable&lt;Vector2&gt; | forward | The forward direction to break ties on. |

##### Returns

| Type | Description |
| --- | --- |
| GameObject[] | The sorted array. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortDistance_SortDistance_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortDistance_SortDistance_Vector2_System_Collections_Generic_IEnumerable_Transform__System_Boolean_System_Nullable_KaijuSolutions_Agents_Extensions_KaijuAngleSortMode__System_Nullable_Vector2__"></a>

#### SortDistance(Vector2, IEnumerable&lt;Transform&gt;, Boolean, Nullable&lt;KaijuAngleSortMode&gt;, Nullable&lt;Vector2&gt;)

Sort targets from a position. This version will produce garbage, and it is recommended to use an inplace method instead.

##### Declaration

```csharp
public static Transform[] SortDistance(this Vector2 position, IEnumerable<Transform> targets, bool farthest = false, KaijuAngleSortMode? mode = null, Vector2? forward = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector2 | position | The position to sort in relation to. |
| System.Collections.Generic.IEnumerable&lt;Transform&gt; | targets | The targets to sort. |
| System.Boolean | farthest | If this should sort by farthest items first. |
| System.Nullable&lt;[KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode")&gt; | mode | How to break ties based on angle. |
| System.Nullable&lt;Vector2&gt; | forward | The forward direction to break ties on. |

##### Returns

| Type | Description |
| --- | --- |
| Transform[] | The sorted array. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortDistance_SortDistance_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortDistance_SortDistance_Vector2_System_Collections_Generic_IEnumerable_Vector2__System_Boolean_System_Nullable_KaijuSolutions_Agents_Extensions_KaijuAngleSortMode__System_Nullable_Vector2__"></a>

#### SortDistance(Vector2, IEnumerable&lt;Vector2&gt;, Boolean, Nullable&lt;KaijuAngleSortMode&gt;, Nullable&lt;Vector2&gt;)

Sort targets from a position. This version will produce garbage, and it is recommended to use an inplace method instead.

##### Declaration

```csharp
public static Vector2[] SortDistance(this Vector2 position, IEnumerable<Vector2> targets, bool farthest = false, KaijuAngleSortMode? mode = null, Vector2? forward = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector2 | position | The position to sort in relation to. |
| System.Collections.Generic.IEnumerable&lt;Vector2&gt; | targets | The targets to sort. |
| System.Boolean | farthest | If this should sort by farthest items first. |
| System.Nullable&lt;[KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode")&gt; | mode | How to break ties based on angle. |
| System.Nullable&lt;Vector2&gt; | forward | The forward direction to break ties on. |

##### Returns

| Type | Description |
| --- | --- |
| Vector2[] | The sorted array. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortDistance_SortDistance_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortDistance_SortDistance_Vector2_System_Collections_Generic_IEnumerable_Vector3__System_Boolean_System_Nullable_KaijuSolutions_Agents_Extensions_KaijuAngleSortMode__System_Nullable_Vector2__"></a>

#### SortDistance(Vector2, IEnumerable&lt;Vector3&gt;, Boolean, Nullable&lt;KaijuAngleSortMode&gt;, Nullable&lt;Vector2&gt;)

Sort targets from a position. This version will produce garbage, and it is recommended to use an inplace method instead.

##### Declaration

```csharp
public static Vector3[] SortDistance(this Vector2 position, IEnumerable<Vector3> targets, bool farthest = false, KaijuAngleSortMode? mode = null, Vector2? forward = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector2 | position | The position to sort in relation to. |
| System.Collections.Generic.IEnumerable&lt;Vector3&gt; | targets | The targets to sort. |
| System.Boolean | farthest | If this should sort by farthest items first. |
| System.Nullable&lt;[KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode")&gt; | mode | How to break ties based on angle. |
| System.Nullable&lt;Vector2&gt; | forward | The forward direction to break ties on. |

##### Returns

| Type | Description |
| --- | --- |
| Vector3[] | The sorted array. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortDistance_SortDistance_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortDistance_SortDistance_Vector2_System_Collections_Generic_List_GameObject__System_Boolean_System_Nullable_KaijuSolutions_Agents_Extensions_KaijuAngleSortMode__System_Nullable_Vector2__"></a>

#### SortDistance(Vector2, List&lt;GameObject&gt;, Boolean, Nullable&lt;KaijuAngleSortMode&gt;, Nullable&lt;Vector2&gt;)

Sort targets from a position.

##### Declaration

```csharp
public static void SortDistance(this Vector2 position, List<GameObject> targets, bool farthest = false, KaijuAngleSortMode? mode = null, Vector2? forward = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector2 | position | The position to sort in relation to. |
| System.Collections.Generic.List&lt;GameObject&gt; | targets | The targets to sort. |
| System.Boolean | farthest | If this should sort by farthest items first. |
| System.Nullable&lt;[KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode")&gt; | mode | How to break ties based on angle. |
| System.Nullable&lt;Vector2&gt; | forward | The forward direction to break ties on. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortDistance_SortDistance_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortDistance_SortDistance_Vector2_System_Collections_Generic_List_Transform__System_Boolean_System_Nullable_KaijuSolutions_Agents_Extensions_KaijuAngleSortMode__System_Nullable_Vector2__"></a>

#### SortDistance(Vector2, List&lt;Transform&gt;, Boolean, Nullable&lt;KaijuAngleSortMode&gt;, Nullable&lt;Vector2&gt;)

Sort targets from a position.

##### Declaration

```csharp
public static void SortDistance(this Vector2 position, List<Transform> targets, bool farthest = false, KaijuAngleSortMode? mode = null, Vector2? forward = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector2 | position | The position to sort in relation to. |
| System.Collections.Generic.List&lt;Transform&gt; | targets | The targets to sort. |
| System.Boolean | farthest | If this should sort by farthest items first. |
| System.Nullable&lt;[KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode")&gt; | mode | How to break ties based on angle. |
| System.Nullable&lt;Vector2&gt; | forward | The forward direction to break ties on. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortDistance_SortDistance_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortDistance_SortDistance_Vector2_System_Collections_Generic_List_Vector2__System_Boolean_System_Nullable_KaijuSolutions_Agents_Extensions_KaijuAngleSortMode__System_Nullable_Vector2__"></a>

#### SortDistance(Vector2, List&lt;Vector2&gt;, Boolean, Nullable&lt;KaijuAngleSortMode&gt;, Nullable&lt;Vector2&gt;)

Sort targets from a position.

##### Declaration

```csharp
public static void SortDistance(this Vector2 position, List<Vector2> targets, bool farthest = false, KaijuAngleSortMode? mode = null, Vector2? forward = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector2 | position | The position to sort in relation to. |
| System.Collections.Generic.List&lt;Vector2&gt; | targets | The targets to sort. |
| System.Boolean | farthest | If this should sort by farthest items first. |
| System.Nullable&lt;[KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode")&gt; | mode | How to break ties based on angle. |
| System.Nullable&lt;Vector2&gt; | forward | The forward direction to break ties on. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortDistance_SortDistance_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortDistance_SortDistance_Vector2_System_Collections_Generic_List_Vector3__System_Boolean_System_Nullable_KaijuSolutions_Agents_Extensions_KaijuAngleSortMode__System_Nullable_Vector2__"></a>

#### SortDistance(Vector2, List&lt;Vector3&gt;, Boolean, Nullable&lt;KaijuAngleSortMode&gt;, Nullable&lt;Vector2&gt;)

Sort targets from a position.

##### Declaration

```csharp
public static void SortDistance(this Vector2 position, List<Vector3> targets, bool farthest = false, KaijuAngleSortMode? mode = null, Vector2? forward = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector2 | position | The position to sort in relation to. |
| System.Collections.Generic.List&lt;Vector3&gt; | targets | The targets to sort. |
| System.Boolean | farthest | If this should sort by farthest items first. |
| System.Nullable&lt;[KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode")&gt; | mode | How to break ties based on angle. |
| System.Nullable&lt;Vector2&gt; | forward | The forward direction to break ties on. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortDistance_SortDistance_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortDistance_SortDistance_Vector2_Transform___System_Boolean_System_Nullable_KaijuSolutions_Agents_Extensions_KaijuAngleSortMode__System_Nullable_Vector2__"></a>

#### SortDistance(Vector2, Transform[], Boolean, Nullable&lt;KaijuAngleSortMode&gt;, Nullable&lt;Vector2&gt;)

Sort targets from a position.

##### Declaration

```csharp
public static void SortDistance(this Vector2 position, Transform[] targets, bool farthest = false, KaijuAngleSortMode? mode = null, Vector2? forward = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector2 | position | The position to sort in relation to. |
| Transform[] | targets | The targets to sort. |
| System.Boolean | farthest | If this should sort by farthest items first. |
| System.Nullable&lt;[KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode")&gt; | mode | How to break ties based on angle. |
| System.Nullable&lt;Vector2&gt; | forward | The forward direction to break ties on. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortDistance_SortDistance_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortDistance_SortDistance_Vector2_Vector2___System_Boolean_System_Nullable_KaijuSolutions_Agents_Extensions_KaijuAngleSortMode__System_Nullable_Vector2__"></a>

#### SortDistance(Vector2, Vector2[], Boolean, Nullable&lt;KaijuAngleSortMode&gt;, Nullable&lt;Vector2&gt;)

Sort targets from a position.

##### Declaration

```csharp
public static void SortDistance(this Vector2 position, Vector2[] targets, bool farthest = false, KaijuAngleSortMode? mode = null, Vector2? forward = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector2 | position | The position to sort in relation to. |
| Vector2[] | targets | The targets to sort. |
| System.Boolean | farthest | If this should sort by farthest items first. |
| System.Nullable&lt;[KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode")&gt; | mode | How to break ties based on angle. |
| System.Nullable&lt;Vector2&gt; | forward | The forward direction to break ties on. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortDistance_SortDistance_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortDistance_SortDistance_Vector2_Vector3___System_Boolean_System_Nullable_KaijuSolutions_Agents_Extensions_KaijuAngleSortMode__System_Nullable_Vector2__"></a>

#### SortDistance(Vector2, Vector3[], Boolean, Nullable&lt;KaijuAngleSortMode&gt;, Nullable&lt;Vector2&gt;)

Sort targets from a position.

##### Declaration

```csharp
public static void SortDistance(this Vector2 position, Vector3[] targets, bool farthest = false, KaijuAngleSortMode? mode = null, Vector2? forward = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector2 | position | The position to sort in relation to. |
| Vector3[] | targets | The targets to sort. |
| System.Boolean | farthest | If this should sort by farthest items first. |
| System.Nullable&lt;[KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode")&gt; | mode | How to break ties based on angle. |
| System.Nullable&lt;Vector2&gt; | forward | The forward direction to break ties on. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortDistance_SortDistance_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortDistance_SortDistance_Vector3_GameObject___System_Boolean_System_Nullable_KaijuSolutions_Agents_Extensions_KaijuAngleSortMode__System_Nullable_Vector2__"></a>

#### SortDistance(Vector3, GameObject[], Boolean, Nullable&lt;KaijuAngleSortMode&gt;, Nullable&lt;Vector2&gt;)

Sort targets from a position.

##### Declaration

```csharp
public static void SortDistance(this Vector3 position, GameObject[] targets, bool farthest = false, KaijuAngleSortMode? mode = null, Vector2? forward = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector3 | position | The position to sort in relation to. |
| GameObject[] | targets | The targets to sort. |
| System.Boolean | farthest | If this should sort by farthest items first. |
| System.Nullable&lt;[KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode")&gt; | mode | How to break ties based on angle. |
| System.Nullable&lt;Vector2&gt; | forward | The forward direction to break ties on. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortDistance_SortDistance_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortDistance_SortDistance_Vector3_System_Collections_Generic_IEnumerable_GameObject__System_Boolean_System_Nullable_KaijuSolutions_Agents_Extensions_KaijuAngleSortMode__System_Nullable_Vector2__"></a>

#### SortDistance(Vector3, IEnumerable&lt;GameObject&gt;, Boolean, Nullable&lt;KaijuAngleSortMode&gt;, Nullable&lt;Vector2&gt;)

Sort targets from a position. This version will produce garbage, and it is recommended to use an inplace method instead.

##### Declaration

```csharp
public static GameObject[] SortDistance(this Vector3 position, IEnumerable<GameObject> targets, bool farthest = false, KaijuAngleSortMode? mode = null, Vector2? forward = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector3 | position | The position to sort in relation to. |
| System.Collections.Generic.IEnumerable&lt;GameObject&gt; | targets | The targets to sort. |
| System.Boolean | farthest | If this should sort by farthest items first. |
| System.Nullable&lt;[KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode")&gt; | mode | How to break ties based on angle. |
| System.Nullable&lt;Vector2&gt; | forward | The forward direction to break ties on. |

##### Returns

| Type | Description |
| --- | --- |
| GameObject[] | The sorted array. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortDistance_SortDistance_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortDistance_SortDistance_Vector3_System_Collections_Generic_IEnumerable_Transform__System_Boolean_System_Nullable_KaijuSolutions_Agents_Extensions_KaijuAngleSortMode__System_Nullable_Vector2__"></a>

#### SortDistance(Vector3, IEnumerable&lt;Transform&gt;, Boolean, Nullable&lt;KaijuAngleSortMode&gt;, Nullable&lt;Vector2&gt;)

Sort targets from a position. This version will produce garbage, and it is recommended to use an inplace method instead.

##### Declaration

```csharp
public static Transform[] SortDistance(this Vector3 position, IEnumerable<Transform> targets, bool farthest = false, KaijuAngleSortMode? mode = null, Vector2? forward = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector3 | position | The position to sort in relation to. |
| System.Collections.Generic.IEnumerable&lt;Transform&gt; | targets | The targets to sort. |
| System.Boolean | farthest | If this should sort by farthest items first. |
| System.Nullable&lt;[KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode")&gt; | mode | How to break ties based on angle. |
| System.Nullable&lt;Vector2&gt; | forward | The forward direction to break ties on. |

##### Returns

| Type | Description |
| --- | --- |
| Transform[] | The sorted array. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortDistance_SortDistance_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortDistance_SortDistance_Vector3_System_Collections_Generic_IEnumerable_Vector2__System_Boolean_System_Nullable_KaijuSolutions_Agents_Extensions_KaijuAngleSortMode__System_Nullable_Vector2__"></a>

#### SortDistance(Vector3, IEnumerable&lt;Vector2&gt;, Boolean, Nullable&lt;KaijuAngleSortMode&gt;, Nullable&lt;Vector2&gt;)

Sort targets from a position. This version will produce garbage, and it is recommended to use an inplace method instead.

##### Declaration

```csharp
public static Vector2[] SortDistance(this Vector3 position, IEnumerable<Vector2> targets, bool farthest = false, KaijuAngleSortMode? mode = null, Vector2? forward = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector3 | position | The position to sort in relation to. |
| System.Collections.Generic.IEnumerable&lt;Vector2&gt; | targets | The targets to sort. |
| System.Boolean | farthest | If this should sort by farthest items first. |
| System.Nullable&lt;[KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode")&gt; | mode | How to break ties based on angle. |
| System.Nullable&lt;Vector2&gt; | forward | The forward direction to break ties on. |

##### Returns

| Type | Description |
| --- | --- |
| Vector2[] | The sorted array. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortDistance_SortDistance_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortDistance_SortDistance_Vector3_System_Collections_Generic_IEnumerable_Vector3__System_Boolean_System_Nullable_KaijuSolutions_Agents_Extensions_KaijuAngleSortMode__System_Nullable_Vector2__"></a>

#### SortDistance(Vector3, IEnumerable&lt;Vector3&gt;, Boolean, Nullable&lt;KaijuAngleSortMode&gt;, Nullable&lt;Vector2&gt;)

Sort targets from a position. This version will produce garbage, and it is recommended to use an inplace method instead.

##### Declaration

```csharp
public static Vector3[] SortDistance(this Vector3 position, IEnumerable<Vector3> targets, bool farthest = false, KaijuAngleSortMode? mode = null, Vector2? forward = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector3 | position | The position to sort in relation to. |
| System.Collections.Generic.IEnumerable&lt;Vector3&gt; | targets | The targets to sort. |
| System.Boolean | farthest | If this should sort by farthest items first. |
| System.Nullable&lt;[KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode")&gt; | mode | How to break ties based on angle. |
| System.Nullable&lt;Vector2&gt; | forward | The forward direction to break ties on. |

##### Returns

| Type | Description |
| --- | --- |
| Vector3[] | The sorted array. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortDistance_SortDistance_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortDistance_SortDistance_Vector3_System_Collections_Generic_List_GameObject__System_Boolean_System_Nullable_KaijuSolutions_Agents_Extensions_KaijuAngleSortMode__System_Nullable_Vector2__"></a>

#### SortDistance(Vector3, List&lt;GameObject&gt;, Boolean, Nullable&lt;KaijuAngleSortMode&gt;, Nullable&lt;Vector2&gt;)

Sort targets from a position.

##### Declaration

```csharp
public static void SortDistance(this Vector3 position, List<GameObject> targets, bool farthest = false, KaijuAngleSortMode? mode = null, Vector2? forward = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector3 | position | The position to sort in relation to. |
| System.Collections.Generic.List&lt;GameObject&gt; | targets | The targets to sort. |
| System.Boolean | farthest | If this should sort by farthest items first. |
| System.Nullable&lt;[KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode")&gt; | mode | How to break ties based on angle. |
| System.Nullable&lt;Vector2&gt; | forward | The forward direction to break ties on. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortDistance_SortDistance_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortDistance_SortDistance_Vector3_System_Collections_Generic_List_Transform__System_Boolean_System_Nullable_KaijuSolutions_Agents_Extensions_KaijuAngleSortMode__System_Nullable_Vector2__"></a>

#### SortDistance(Vector3, List&lt;Transform&gt;, Boolean, Nullable&lt;KaijuAngleSortMode&gt;, Nullable&lt;Vector2&gt;)

Sort targets from a position.

##### Declaration

```csharp
public static void SortDistance(this Vector3 position, List<Transform> targets, bool farthest = false, KaijuAngleSortMode? mode = null, Vector2? forward = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector3 | position | The position to sort in relation to. |
| System.Collections.Generic.List&lt;Transform&gt; | targets | The targets to sort. |
| System.Boolean | farthest | If this should sort by farthest items first. |
| System.Nullable&lt;[KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode")&gt; | mode | How to break ties based on angle. |
| System.Nullable&lt;Vector2&gt; | forward | The forward direction to break ties on. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortDistance_SortDistance_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortDistance_SortDistance_Vector3_System_Collections_Generic_List_Vector2__System_Boolean_System_Nullable_KaijuSolutions_Agents_Extensions_KaijuAngleSortMode__System_Nullable_Vector2__"></a>

#### SortDistance(Vector3, List&lt;Vector2&gt;, Boolean, Nullable&lt;KaijuAngleSortMode&gt;, Nullable&lt;Vector2&gt;)

Sort targets from a position.

##### Declaration

```csharp
public static void SortDistance(this Vector3 position, List<Vector2> targets, bool farthest = false, KaijuAngleSortMode? mode = null, Vector2? forward = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector3 | position | The position to sort in relation to. |
| System.Collections.Generic.List&lt;Vector2&gt; | targets | The targets to sort. |
| System.Boolean | farthest | If this should sort by farthest items first. |
| System.Nullable&lt;[KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode")&gt; | mode | How to break ties based on angle. |
| System.Nullable&lt;Vector2&gt; | forward | The forward direction to break ties on. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortDistance_SortDistance_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortDistance_SortDistance_Vector3_System_Collections_Generic_List_Vector3__System_Boolean_System_Nullable_KaijuSolutions_Agents_Extensions_KaijuAngleSortMode__System_Nullable_Vector2__"></a>

#### SortDistance(Vector3, List&lt;Vector3&gt;, Boolean, Nullable&lt;KaijuAngleSortMode&gt;, Nullable&lt;Vector2&gt;)

Sort targets from a position.

##### Declaration

```csharp
public static void SortDistance(this Vector3 position, List<Vector3> targets, bool farthest = false, KaijuAngleSortMode? mode = null, Vector2? forward = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector3 | position | The position to sort in relation to. |
| System.Collections.Generic.List&lt;Vector3&gt; | targets | The targets to sort. |
| System.Boolean | farthest | If this should sort by farthest items first. |
| System.Nullable&lt;[KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode")&gt; | mode | How to break ties based on angle. |
| System.Nullable&lt;Vector2&gt; | forward | The forward direction to break ties on. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortDistance_SortDistance_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortDistance_SortDistance_Vector3_Transform___System_Boolean_System_Nullable_KaijuSolutions_Agents_Extensions_KaijuAngleSortMode__System_Nullable_Vector2__"></a>

#### SortDistance(Vector3, Transform[], Boolean, Nullable&lt;KaijuAngleSortMode&gt;, Nullable&lt;Vector2&gt;)

Sort targets from a position.

##### Declaration

```csharp
public static void SortDistance(this Vector3 position, Transform[] targets, bool farthest = false, KaijuAngleSortMode? mode = null, Vector2? forward = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector3 | position | The position to sort in relation to. |
| Transform[] | targets | The targets to sort. |
| System.Boolean | farthest | If this should sort by farthest items first. |
| System.Nullable&lt;[KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode")&gt; | mode | How to break ties based on angle. |
| System.Nullable&lt;Vector2&gt; | forward | The forward direction to break ties on. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortDistance_SortDistance_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortDistance_SortDistance_Vector3_Vector2___System_Boolean_System_Nullable_KaijuSolutions_Agents_Extensions_KaijuAngleSortMode__System_Nullable_Vector2__"></a>

#### SortDistance(Vector3, Vector2[], Boolean, Nullable&lt;KaijuAngleSortMode&gt;, Nullable&lt;Vector2&gt;)

Sort targets from a position.

##### Declaration

```csharp
public static void SortDistance(this Vector3 position, Vector2[] targets, bool farthest = false, KaijuAngleSortMode? mode = null, Vector2? forward = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector3 | position | The position to sort in relation to. |
| Vector2[] | targets | The targets to sort. |
| System.Boolean | farthest | If this should sort by farthest items first. |
| System.Nullable&lt;[KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode")&gt; | mode | How to break ties based on angle. |
| System.Nullable&lt;Vector2&gt; | forward | The forward direction to break ties on. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortDistance_SortDistance_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortDistance_SortDistance_Vector3_Vector3___System_Boolean_System_Nullable_KaijuSolutions_Agents_Extensions_KaijuAngleSortMode__System_Nullable_Vector2__"></a>

#### SortDistance(Vector3, Vector3[], Boolean, Nullable&lt;KaijuAngleSortMode&gt;, Nullable&lt;Vector2&gt;)

Sort targets from a position.

##### Declaration

```csharp
public static void SortDistance(this Vector3 position, Vector3[] targets, bool farthest = false, KaijuAngleSortMode? mode = null, Vector2? forward = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector3 | position | The position to sort in relation to. |
| Vector3[] | targets | The targets to sort. |
| System.Boolean | farthest | If this should sort by farthest items first. |
| System.Nullable&lt;[KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode")&gt; | mode | How to break ties based on angle. |
| System.Nullable&lt;Vector2&gt; | forward | The forward direction to break ties on. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortDistance_SortDistance_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortDistance_SortDistance__1_Component___0___System_Boolean_System_Nullable_KaijuSolutions_Agents_Extensions_KaijuAngleSortMode__System_Nullable_Vector2__"></a>

#### SortDistance&lt;T&gt;(Component, T[], Boolean, Nullable&lt;KaijuAngleSortMode&gt;, Nullable&lt;Vector2&gt;)

Sort targets from a position.

##### Declaration

```csharp
public static void SortDistance<T>(this Component position, T[] targets, bool farthest = false, KaijuAngleSortMode? mode = null, Vector2? forward = null)
    where T : Component
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Component | position | The position to sort in relation to. |
| T[] | targets | The targets to sort. |
| System.Boolean | farthest | If this should sort by farthest items first. |
| System.Nullable&lt;[KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode")&gt; | mode | How to break ties based on angle. |
| System.Nullable&lt;Vector2&gt; | forward | The forward direction to break ties on. If NULL, the position's forward will be used. |

##### Type Parameters

| Name | Description |
| --- | --- |
| T |  |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortDistance_SortDistance_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortDistance_SortDistance__1_Component_System_Collections_Generic_IEnumerable___0__System_Boolean_System_Nullable_KaijuSolutions_Agents_Extensions_KaijuAngleSortMode__System_Nullable_Vector2__"></a>

#### SortDistance&lt;T&gt;(Component, IEnumerable&lt;T&gt;, Boolean, Nullable&lt;KaijuAngleSortMode&gt;, Nullable&lt;Vector2&gt;)

Sort targets from a position. This version will produce garbage, and it is recommended to use an inplace method instead.

##### Declaration

```csharp
public static T[] SortDistance<T>(this Component position, IEnumerable<T> targets, bool farthest = false, KaijuAngleSortMode? mode = null, Vector2? forward = null)
    where T : Component
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Component | position | The position to sort in relation to. |
| System.Collections.Generic.IEnumerable&lt;T&gt; | targets | The targets to sort. |
| System.Boolean | farthest | If this should sort by farthest items first. |
| System.Nullable&lt;[KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode")&gt; | mode | How to break ties based on angle. |
| System.Nullable&lt;Vector2&gt; | forward | The forward direction to break ties on. If NULL, the position's forward will be used. |

##### Returns

| Type | Description |
| --- | --- |
| T[] | The sorted array. |

##### Type Parameters

| Name | Description |
| --- | --- |
| T |  |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortDistance_SortDistance_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortDistance_SortDistance__1_Component_System_Collections_Generic_List___0__System_Boolean_System_Nullable_KaijuSolutions_Agents_Extensions_KaijuAngleSortMode__System_Nullable_Vector2__"></a>

#### SortDistance&lt;T&gt;(Component, List&lt;T&gt;, Boolean, Nullable&lt;KaijuAngleSortMode&gt;, Nullable&lt;Vector2&gt;)

Sort targets from a position.

##### Declaration

```csharp
public static void SortDistance<T>(this Component position, List<T> targets, bool farthest = false, KaijuAngleSortMode? mode = null, Vector2? forward = null)
    where T : Component
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Component | position | The position to sort in relation to. |
| System.Collections.Generic.List&lt;T&gt; | targets | The targets to sort. |
| System.Boolean | farthest | If this should sort by farthest items first. |
| System.Nullable&lt;[KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode")&gt; | mode | How to break ties based on angle. |
| System.Nullable&lt;Vector2&gt; | forward | The forward direction to break ties on. If NULL, the position's forward will be used. |

##### Type Parameters

| Name | Description |
| --- | --- |
| T |  |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortDistance_SortDistance_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortDistance_SortDistance__1_GameObject___0___System_Boolean_System_Nullable_KaijuSolutions_Agents_Extensions_KaijuAngleSortMode__System_Nullable_Vector2__"></a>

#### SortDistance&lt;T&gt;(GameObject, T[], Boolean, Nullable&lt;KaijuAngleSortMode&gt;, Nullable&lt;Vector2&gt;)

Sort targets from a position.

##### Declaration

```csharp
public static void SortDistance<T>(this GameObject position, T[] targets, bool farthest = false, KaijuAngleSortMode? mode = null, Vector2? forward = null)
    where T : Component
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| GameObject | position | The position to sort in relation to. |
| T[] | targets | The targets to sort. |
| System.Boolean | farthest | If this should sort by farthest items first. |
| System.Nullable&lt;[KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode")&gt; | mode | How to break ties based on angle. |
| System.Nullable&lt;Vector2&gt; | forward | The forward direction to break ties on. If NULL, the position's forward will be used. |

##### Type Parameters

| Name | Description |
| --- | --- |
| T |  |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortDistance_SortDistance_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortDistance_SortDistance__1_GameObject_System_Collections_Generic_IEnumerable___0__System_Boolean_System_Nullable_KaijuSolutions_Agents_Extensions_KaijuAngleSortMode__System_Nullable_Vector2__"></a>

#### SortDistance&lt;T&gt;(GameObject, IEnumerable&lt;T&gt;, Boolean, Nullable&lt;KaijuAngleSortMode&gt;, Nullable&lt;Vector2&gt;)

Sort targets from a position. This version will produce garbage, and it is recommended to use an inplace method instead.

##### Declaration

```csharp
public static T[] SortDistance<T>(this GameObject position, IEnumerable<T> targets, bool farthest = false, KaijuAngleSortMode? mode = null, Vector2? forward = null)
    where T : Component
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| GameObject | position | The position to sort in relation to. |
| System.Collections.Generic.IEnumerable&lt;T&gt; | targets | The targets to sort. |
| System.Boolean | farthest | If this should sort by farthest items first. |
| System.Nullable&lt;[KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode")&gt; | mode | How to break ties based on angle. |
| System.Nullable&lt;Vector2&gt; | forward | The forward direction to break ties on. If NULL, the position's forward will be used. |

##### Returns

| Type | Description |
| --- | --- |
| T[] | The sorted array. |

##### Type Parameters

| Name | Description |
| --- | --- |
| T |  |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortDistance_SortDistance_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortDistance_SortDistance__1_GameObject_System_Collections_Generic_List___0__System_Boolean_System_Nullable_KaijuSolutions_Agents_Extensions_KaijuAngleSortMode__System_Nullable_Vector2__"></a>

#### SortDistance&lt;T&gt;(GameObject, List&lt;T&gt;, Boolean, Nullable&lt;KaijuAngleSortMode&gt;, Nullable&lt;Vector2&gt;)

Sort targets from a position.

##### Declaration

```csharp
public static void SortDistance<T>(this GameObject position, List<T> targets, bool farthest = false, KaijuAngleSortMode? mode = null, Vector2? forward = null)
    where T : Component
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| GameObject | position | The position to sort in relation to. |
| System.Collections.Generic.List&lt;T&gt; | targets | The targets to sort. |
| System.Boolean | farthest | If this should sort by farthest items first. |
| System.Nullable&lt;[KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode")&gt; | mode | How to break ties based on angle. |
| System.Nullable&lt;Vector2&gt; | forward | The forward direction to break ties on. If NULL, the position's forward will be used. |

##### Type Parameters

| Name | Description |
| --- | --- |
| T |  |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortDistance_SortDistance_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortDistance_SortDistance__1_Transform___0___System_Boolean_System_Nullable_KaijuSolutions_Agents_Extensions_KaijuAngleSortMode__System_Nullable_Vector2__"></a>

#### SortDistance&lt;T&gt;(Transform, T[], Boolean, Nullable&lt;KaijuAngleSortMode&gt;, Nullable&lt;Vector2&gt;)

Sort targets from a position.

##### Declaration

```csharp
public static void SortDistance<T>(this Transform position, T[] targets, bool farthest = false, KaijuAngleSortMode? mode = null, Vector2? forward = null)
    where T : Component
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Transform | position | The position to sort in relation to. |
| T[] | targets | The targets to sort. |
| System.Boolean | farthest | If this should sort by farthest items first. |
| System.Nullable&lt;[KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode")&gt; | mode | How to break ties based on angle. |
| System.Nullable&lt;Vector2&gt; | forward | The forward direction to break ties on. If NULL, the position's forward will be used. |

##### Type Parameters

| Name | Description |
| --- | --- |
| T |  |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortDistance_SortDistance_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortDistance_SortDistance__1_Transform_System_Collections_Generic_IEnumerable___0__System_Boolean_System_Nullable_KaijuSolutions_Agents_Extensions_KaijuAngleSortMode__System_Nullable_Vector2__"></a>

#### SortDistance&lt;T&gt;(Transform, IEnumerable&lt;T&gt;, Boolean, Nullable&lt;KaijuAngleSortMode&gt;, Nullable&lt;Vector2&gt;)

Sort targets from a position. This version will produce garbage, and it is recommended to use an inplace method instead.

##### Declaration

```csharp
public static T[] SortDistance<T>(this Transform position, IEnumerable<T> targets, bool farthest = false, KaijuAngleSortMode? mode = null, Vector2? forward = null)
    where T : Component
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Transform | position | The position to sort in relation to. |
| System.Collections.Generic.IEnumerable&lt;T&gt; | targets | The targets to sort. |
| System.Boolean | farthest | If this should sort by farthest items first. |
| System.Nullable&lt;[KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode")&gt; | mode | How to break ties based on angle. |
| System.Nullable&lt;Vector2&gt; | forward | The forward direction to break ties on. If NULL, the position's forward will be used. |

##### Returns

| Type | Description |
| --- | --- |
| T[] | The sorted array. |

##### Type Parameters

| Name | Description |
| --- | --- |
| T |  |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortDistance_SortDistance_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortDistance_SortDistance__1_Transform_System_Collections_Generic_List___0__System_Boolean_System_Nullable_KaijuSolutions_Agents_Extensions_KaijuAngleSortMode__System_Nullable_Vector2__"></a>

#### SortDistance&lt;T&gt;(Transform, List&lt;T&gt;, Boolean, Nullable&lt;KaijuAngleSortMode&gt;, Nullable&lt;Vector2&gt;)

Sort targets from a position.

##### Declaration

```csharp
public static void SortDistance<T>(this Transform position, List<T> targets, bool farthest = false, KaijuAngleSortMode? mode = null, Vector2? forward = null)
    where T : Component
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Transform | position | The position to sort in relation to. |
| System.Collections.Generic.List&lt;T&gt; | targets | The targets to sort. |
| System.Boolean | farthest | If this should sort by farthest items first. |
| System.Nullable&lt;[KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode")&gt; | mode | How to break ties based on angle. |
| System.Nullable&lt;Vector2&gt; | forward | The forward direction to break ties on. If NULL, the position's forward will be used. |

##### Type Parameters

| Name | Description |
| --- | --- |
| T |  |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortDistance_SortDistance_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortDistance_SortDistance__1_Vector2___0___System_Boolean_System_Nullable_KaijuSolutions_Agents_Extensions_KaijuAngleSortMode__System_Nullable_Vector2__"></a>

#### SortDistance&lt;T&gt;(Vector2, T[], Boolean, Nullable&lt;KaijuAngleSortMode&gt;, Nullable&lt;Vector2&gt;)

Sort targets from a position.

##### Declaration

```csharp
public static void SortDistance<T>(this Vector2 position, T[] targets, bool farthest = false, KaijuAngleSortMode? mode = null, Vector2? forward = null)
    where T : Component
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector2 | position | The position to sort in relation to. |
| T[] | targets | The targets to sort. |
| System.Boolean | farthest | If this should sort by farthest items first. |
| System.Nullable&lt;[KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode")&gt; | mode | How to break ties based on angle. |
| System.Nullable&lt;Vector2&gt; | forward | The forward direction to break ties on. |

##### Type Parameters

| Name | Description |
| --- | --- |
| T |  |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortDistance_SortDistance_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortDistance_SortDistance__1_Vector2_System_Collections_Generic_IEnumerable___0__System_Boolean_System_Nullable_KaijuSolutions_Agents_Extensions_KaijuAngleSortMode__System_Nullable_Vector2__"></a>

#### SortDistance&lt;T&gt;(Vector2, IEnumerable&lt;T&gt;, Boolean, Nullable&lt;KaijuAngleSortMode&gt;, Nullable&lt;Vector2&gt;)

Sort targets from a position. This version will produce garbage, and it is recommended to use an inplace method instead.

##### Declaration

```csharp
public static T[] SortDistance<T>(this Vector2 position, IEnumerable<T> targets, bool farthest = false, KaijuAngleSortMode? mode = null, Vector2? forward = null)
    where T : Component
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector2 | position | The position to sort in relation to. |
| System.Collections.Generic.IEnumerable&lt;T&gt; | targets | The targets to sort. |
| System.Boolean | farthest | If this should sort by farthest items first. |
| System.Nullable&lt;[KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode")&gt; | mode | How to break ties based on angle. |
| System.Nullable&lt;Vector2&gt; | forward | The forward direction to break ties on. |

##### Returns

| Type | Description |
| --- | --- |
| T[] | The sorted array. |

##### Type Parameters

| Name | Description |
| --- | --- |
| T |  |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortDistance_SortDistance_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortDistance_SortDistance__1_Vector2_System_Collections_Generic_List___0__System_Boolean_System_Nullable_KaijuSolutions_Agents_Extensions_KaijuAngleSortMode__System_Nullable_Vector2__"></a>

#### SortDistance&lt;T&gt;(Vector2, List&lt;T&gt;, Boolean, Nullable&lt;KaijuAngleSortMode&gt;, Nullable&lt;Vector2&gt;)

Sort targets from a position.

##### Declaration

```csharp
public static void SortDistance<T>(this Vector2 position, List<T> targets, bool farthest = false, KaijuAngleSortMode? mode = null, Vector2? forward = null)
    where T : Component
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector2 | position | The position to sort in relation to. |
| System.Collections.Generic.List&lt;T&gt; | targets | The targets to sort. |
| System.Boolean | farthest | If this should sort by farthest items first. |
| System.Nullable&lt;[KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode")&gt; | mode | How to break ties based on angle. |
| System.Nullable&lt;Vector2&gt; | forward | The forward direction to break ties on. |

##### Type Parameters

| Name | Description |
| --- | --- |
| T |  |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortDistance_SortDistance_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortDistance_SortDistance__1_Vector3___0___System_Boolean_System_Nullable_KaijuSolutions_Agents_Extensions_KaijuAngleSortMode__System_Nullable_Vector2__"></a>

#### SortDistance&lt;T&gt;(Vector3, T[], Boolean, Nullable&lt;KaijuAngleSortMode&gt;, Nullable&lt;Vector2&gt;)

Sort targets from a position.

##### Declaration

```csharp
public static void SortDistance<T>(this Vector3 position, T[] targets, bool farthest = false, KaijuAngleSortMode? mode = null, Vector2? forward = null)
    where T : Component
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector3 | position | The position to sort in relation to. |
| T[] | targets | The targets to sort. |
| System.Boolean | farthest | If this should sort by farthest items first. |
| System.Nullable&lt;[KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode")&gt; | mode | How to break ties based on angle. |
| System.Nullable&lt;Vector2&gt; | forward | The forward direction to break ties on. |

##### Type Parameters

| Name | Description |
| --- | --- |
| T |  |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortDistance_SortDistance_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortDistance_SortDistance__1_Vector3_System_Collections_Generic_IEnumerable___0__System_Boolean_System_Nullable_KaijuSolutions_Agents_Extensions_KaijuAngleSortMode__System_Nullable_Vector2__"></a>

#### SortDistance&lt;T&gt;(Vector3, IEnumerable&lt;T&gt;, Boolean, Nullable&lt;KaijuAngleSortMode&gt;, Nullable&lt;Vector2&gt;)

Sort targets from a position. This version will produce garbage, and it is recommended to use an inplace method instead.

##### Declaration

```csharp
public static T[] SortDistance<T>(this Vector3 position, IEnumerable<T> targets, bool farthest = false, KaijuAngleSortMode? mode = null, Vector2? forward = null)
    where T : Component
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector3 | position | The position to sort in relation to. |
| System.Collections.Generic.IEnumerable&lt;T&gt; | targets | The targets to sort. |
| System.Boolean | farthest | If this should sort by farthest items first. |
| System.Nullable&lt;[KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode")&gt; | mode | How to break ties based on angle. |
| System.Nullable&lt;Vector2&gt; | forward | The forward direction to break ties on. |

##### Returns

| Type | Description |
| --- | --- |
| T[] | The sorted array. |

##### Type Parameters

| Name | Description |
| --- | --- |
| T |  |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortDistance_SortDistance_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortDistance_SortDistance__1_Vector3_System_Collections_Generic_List___0__System_Boolean_System_Nullable_KaijuSolutions_Agents_Extensions_KaijuAngleSortMode__System_Nullable_Vector2__"></a>

#### SortDistance&lt;T&gt;(Vector3, List&lt;T&gt;, Boolean, Nullable&lt;KaijuAngleSortMode&gt;, Nullable&lt;Vector2&gt;)

Sort targets from a position.

##### Declaration

```csharp
public static void SortDistance<T>(this Vector3 position, List<T> targets, bool farthest = false, KaijuAngleSortMode? mode = null, Vector2? forward = null)
    where T : Component
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector3 | position | The position to sort in relation to. |
| System.Collections.Generic.List&lt;T&gt; | targets | The targets to sort. |
| System.Boolean | farthest | If this should sort by farthest items first. |
| System.Nullable&lt;[KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode")&gt; | mode | How to break ties based on angle. |
| System.Nullable&lt;Vector2&gt; | forward | The forward direction to break ties on. |

##### Type Parameters

| Name | Description |
| --- | --- |
| T |  |