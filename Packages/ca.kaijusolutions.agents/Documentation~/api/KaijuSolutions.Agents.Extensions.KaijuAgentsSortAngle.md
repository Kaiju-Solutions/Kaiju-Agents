<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle"></a>

# Class KaijuAgentsSortAngle

Extension methods for sorting objects by their angle in degrees from a position towards a target around the global Y axis.

##### Inheritance

System.Object

KaijuAgentsSortAngle

###### **Namespace**: [KaijuSolutions.Agents.Extensions](KaijuSolutions.Agents.Extensions.md "KaijuSolutions.Agents.Extensions")

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_syntax"></a>

##### Syntax

```csharp
public static class KaijuAgentsSortAngle
```

<a id="methods"></a>

### Methods

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_Component_Component_GameObject___KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle(Component, Component, GameObject[], KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static void SortAngle(this Component position, Component forward, GameObject[] targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Component | position | The position to compare against. |
| Component | forward | The forward direction to compare with. |
| GameObject[] | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_Component_Component_System_Collections_Generic_IEnumerable_GameObject__KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle(Component, Component, IEnumerable&lt;GameObject&gt;, KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static GameObject[] SortAngle(this Component position, Component forward, IEnumerable<GameObject> targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Component | position | The position to compare against. |
| Component | forward | The forward direction to compare with. |
| System.Collections.Generic.IEnumerable&lt;GameObject&gt; | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

##### Returns

| Type | Description |
| --- | --- |
| GameObject[] |  |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_Component_Component_System_Collections_Generic_IEnumerable_Transform__KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle(Component, Component, IEnumerable&lt;Transform&gt;, KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static Transform[] SortAngle(this Component position, Component forward, IEnumerable<Transform> targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Component | position | The position to compare against. |
| Component | forward | The forward direction to compare with. |
| System.Collections.Generic.IEnumerable&lt;Transform&gt; | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

##### Returns

| Type | Description |
| --- | --- |
| Transform[] |  |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_Component_Component_System_Collections_Generic_IEnumerable_Vector2__KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle(Component, Component, IEnumerable&lt;Vector2&gt;, KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static Vector2[] SortAngle(this Component position, Component forward, IEnumerable<Vector2> targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Component | position | The position to compare against. |
| Component | forward | The forward direction to compare with. |
| System.Collections.Generic.IEnumerable&lt;Vector2&gt; | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

##### Returns

| Type | Description |
| --- | --- |
| Vector2[] |  |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_Component_Component_System_Collections_Generic_IEnumerable_Vector3__KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle(Component, Component, IEnumerable&lt;Vector3&gt;, KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static Vector3[] SortAngle(this Component position, Component forward, IEnumerable<Vector3> targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Component | position | The position to compare against. |
| Component | forward | The forward direction to compare with. |
| System.Collections.Generic.IEnumerable&lt;Vector3&gt; | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

##### Returns

| Type | Description |
| --- | --- |
| Vector3[] |  |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_Component_Component_System_Collections_Generic_List_GameObject__KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle(Component, Component, List&lt;GameObject&gt;, KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static void SortAngle(this Component position, Component forward, List<GameObject> targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Component | position | The position to compare against. |
| Component | forward | The forward direction to compare with. |
| System.Collections.Generic.List&lt;GameObject&gt; | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_Component_Component_System_Collections_Generic_List_Transform__KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle(Component, Component, List&lt;Transform&gt;, KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static void SortAngle(this Component position, Component forward, List<Transform> targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Component | position | The position to compare against. |
| Component | forward | The forward direction to compare with. |
| System.Collections.Generic.List&lt;Transform&gt; | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_Component_Component_System_Collections_Generic_List_Vector2__KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle(Component, Component, List&lt;Vector2&gt;, KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static void SortAngle(this Component position, Component forward, List<Vector2> targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Component | position | The position to compare against. |
| Component | forward | The forward direction to compare with. |
| System.Collections.Generic.List&lt;Vector2&gt; | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_Component_Component_System_Collections_Generic_List_Vector3__KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle(Component, Component, List&lt;Vector3&gt;, KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static void SortAngle(this Component position, Component forward, List<Vector3> targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Component | position | The position to compare against. |
| Component | forward | The forward direction to compare with. |
| System.Collections.Generic.List&lt;Vector3&gt; | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_Component_Component_Transform___KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle(Component, Component, Transform[], KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static void SortAngle(this Component position, Component forward, Transform[] targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Component | position | The position to compare against. |
| Component | forward | The forward direction to compare with. |
| Transform[] | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_Component_Component_Vector2___KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle(Component, Component, Vector2[], KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static void SortAngle(this Component position, Component forward, Vector2[] targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Component | position | The position to compare against. |
| Component | forward | The forward direction to compare with. |
| Vector2[] | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_Component_Component_Vector3___KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle(Component, Component, Vector3[], KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static void SortAngle(this Component position, Component forward, Vector3[] targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Component | position | The position to compare against. |
| Component | forward | The forward direction to compare with. |
| Vector3[] | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_Component_GameObject_GameObject___KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle(Component, GameObject, GameObject[], KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static void SortAngle(this Component position, GameObject forward, GameObject[] targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Component | position | The position to compare against. |
| GameObject | forward | The forward direction to compare with. |
| GameObject[] | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_Component_GameObject_System_Collections_Generic_IEnumerable_GameObject__KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle(Component, GameObject, IEnumerable&lt;GameObject&gt;, KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static GameObject[] SortAngle(this Component position, GameObject forward, IEnumerable<GameObject> targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Component | position | The position to compare against. |
| GameObject | forward | The forward direction to compare with. |
| System.Collections.Generic.IEnumerable&lt;GameObject&gt; | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

##### Returns

| Type | Description |
| --- | --- |
| GameObject[] |  |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_Component_GameObject_System_Collections_Generic_IEnumerable_Transform__KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle(Component, GameObject, IEnumerable&lt;Transform&gt;, KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static Transform[] SortAngle(this Component position, GameObject forward, IEnumerable<Transform> targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Component | position | The position to compare against. |
| GameObject | forward | The forward direction to compare with. |
| System.Collections.Generic.IEnumerable&lt;Transform&gt; | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

##### Returns

| Type | Description |
| --- | --- |
| Transform[] |  |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_Component_GameObject_System_Collections_Generic_IEnumerable_Vector2__KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle(Component, GameObject, IEnumerable&lt;Vector2&gt;, KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static Vector2[] SortAngle(this Component position, GameObject forward, IEnumerable<Vector2> targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Component | position | The position to compare against. |
| GameObject | forward | The forward direction to compare with. |
| System.Collections.Generic.IEnumerable&lt;Vector2&gt; | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

##### Returns

| Type | Description |
| --- | --- |
| Vector2[] |  |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_Component_GameObject_System_Collections_Generic_IEnumerable_Vector3__KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle(Component, GameObject, IEnumerable&lt;Vector3&gt;, KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static Vector3[] SortAngle(this Component position, GameObject forward, IEnumerable<Vector3> targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Component | position | The position to compare against. |
| GameObject | forward | The forward direction to compare with. |
| System.Collections.Generic.IEnumerable&lt;Vector3&gt; | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

##### Returns

| Type | Description |
| --- | --- |
| Vector3[] |  |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_Component_GameObject_System_Collections_Generic_List_GameObject__KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle(Component, GameObject, List&lt;GameObject&gt;, KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static void SortAngle(this Component position, GameObject forward, List<GameObject> targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Component | position | The position to compare against. |
| GameObject | forward | The forward direction to compare with. |
| System.Collections.Generic.List&lt;GameObject&gt; | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_Component_GameObject_System_Collections_Generic_List_Transform__KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle(Component, GameObject, List&lt;Transform&gt;, KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static void SortAngle(this Component position, GameObject forward, List<Transform> targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Component | position | The position to compare against. |
| GameObject | forward | The forward direction to compare with. |
| System.Collections.Generic.List&lt;Transform&gt; | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_Component_GameObject_System_Collections_Generic_List_Vector2__KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle(Component, GameObject, List&lt;Vector2&gt;, KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static void SortAngle(this Component position, GameObject forward, List<Vector2> targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Component | position | The position to compare against. |
| GameObject | forward | The forward direction to compare with. |
| System.Collections.Generic.List&lt;Vector2&gt; | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_Component_GameObject_System_Collections_Generic_List_Vector3__KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle(Component, GameObject, List&lt;Vector3&gt;, KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static void SortAngle(this Component position, GameObject forward, List<Vector3> targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Component | position | The position to compare against. |
| GameObject | forward | The forward direction to compare with. |
| System.Collections.Generic.List&lt;Vector3&gt; | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_Component_GameObject_Transform___KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle(Component, GameObject, Transform[], KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static void SortAngle(this Component position, GameObject forward, Transform[] targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Component | position | The position to compare against. |
| GameObject | forward | The forward direction to compare with. |
| Transform[] | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_Component_GameObject_Vector2___KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle(Component, GameObject, Vector2[], KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static void SortAngle(this Component position, GameObject forward, Vector2[] targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Component | position | The position to compare against. |
| GameObject | forward | The forward direction to compare with. |
| Vector2[] | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_Component_GameObject_Vector3___KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle(Component, GameObject, Vector3[], KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static void SortAngle(this Component position, GameObject forward, Vector3[] targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Component | position | The position to compare against. |
| GameObject | forward | The forward direction to compare with. |
| Vector3[] | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_Component_GameObject___KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle(Component, GameObject[], KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static void SortAngle(this Component position, GameObject[] targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Component | position | The position to compare against in the direction of this forward vector. |
| GameObject[] | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_Component_System_Collections_Generic_IEnumerable_GameObject__KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle(Component, IEnumerable&lt;GameObject&gt;, KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static GameObject[] SortAngle(this Component position, IEnumerable<GameObject> targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Component | position | The position to compare against in the direction of this forward vector. |
| System.Collections.Generic.IEnumerable&lt;GameObject&gt; | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

##### Returns

| Type | Description |
| --- | --- |
| GameObject[] |  |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_Component_System_Collections_Generic_IEnumerable_Transform__KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle(Component, IEnumerable&lt;Transform&gt;, KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static Transform[] SortAngle(this Component position, IEnumerable<Transform> targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Component | position | The position to compare against in the direction of this forward vector. |
| System.Collections.Generic.IEnumerable&lt;Transform&gt; | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

##### Returns

| Type | Description |
| --- | --- |
| Transform[] |  |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_Component_System_Collections_Generic_IEnumerable_Vector2__KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle(Component, IEnumerable&lt;Vector2&gt;, KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static Vector2[] SortAngle(this Component position, IEnumerable<Vector2> targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Component | position | The position to compare against in the direction of this forward vector. |
| System.Collections.Generic.IEnumerable&lt;Vector2&gt; | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

##### Returns

| Type | Description |
| --- | --- |
| Vector2[] |  |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_Component_System_Collections_Generic_IEnumerable_Vector3__KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle(Component, IEnumerable&lt;Vector3&gt;, KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static Vector3[] SortAngle(this Component position, IEnumerable<Vector3> targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Component | position | The position to compare against in the direction of this forward vector. |
| System.Collections.Generic.IEnumerable&lt;Vector3&gt; | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

##### Returns

| Type | Description |
| --- | --- |
| Vector3[] |  |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_Component_System_Collections_Generic_List_GameObject__KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle(Component, List&lt;GameObject&gt;, KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static void SortAngle(this Component position, List<GameObject> targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Component | position | The position to compare against in the direction of this forward vector. |
| System.Collections.Generic.List&lt;GameObject&gt; | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_Component_System_Collections_Generic_List_Transform__KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle(Component, List&lt;Transform&gt;, KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static void SortAngle(this Component position, List<Transform> targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Component | position | The position to compare against in the direction of this forward vector. |
| System.Collections.Generic.List&lt;Transform&gt; | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_Component_System_Collections_Generic_List_Vector2__KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle(Component, List&lt;Vector2&gt;, KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static void SortAngle(this Component position, List<Vector2> targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Component | position | The position to compare against in the direction of this forward vector. |
| System.Collections.Generic.List&lt;Vector2&gt; | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_Component_System_Collections_Generic_List_Vector3__KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle(Component, List&lt;Vector3&gt;, KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static void SortAngle(this Component position, List<Vector3> targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Component | position | The position to compare against in the direction of this forward vector. |
| System.Collections.Generic.List&lt;Vector3&gt; | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_Component_Transform_GameObject___KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle(Component, Transform, GameObject[], KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static void SortAngle(this Component position, Transform forward, GameObject[] targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Component | position | The position to compare against. |
| Transform | forward | The forward direction to compare with. |
| GameObject[] | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_Component_Transform_System_Collections_Generic_IEnumerable_GameObject__KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle(Component, Transform, IEnumerable&lt;GameObject&gt;, KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static GameObject[] SortAngle(this Component position, Transform forward, IEnumerable<GameObject> targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Component | position | The position to compare against. |
| Transform | forward | The forward direction to compare with. |
| System.Collections.Generic.IEnumerable&lt;GameObject&gt; | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

##### Returns

| Type | Description |
| --- | --- |
| GameObject[] |  |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_Component_Transform_System_Collections_Generic_IEnumerable_Transform__KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle(Component, Transform, IEnumerable&lt;Transform&gt;, KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static Transform[] SortAngle(this Component position, Transform forward, IEnumerable<Transform> targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Component | position | The position to compare against. |
| Transform | forward | The forward direction to compare with. |
| System.Collections.Generic.IEnumerable&lt;Transform&gt; | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

##### Returns

| Type | Description |
| --- | --- |
| Transform[] |  |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_Component_Transform_System_Collections_Generic_IEnumerable_Vector2__KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle(Component, Transform, IEnumerable&lt;Vector2&gt;, KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static Vector2[] SortAngle(this Component position, Transform forward, IEnumerable<Vector2> targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Component | position | The position to compare against. |
| Transform | forward | The forward direction to compare with. |
| System.Collections.Generic.IEnumerable&lt;Vector2&gt; | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

##### Returns

| Type | Description |
| --- | --- |
| Vector2[] |  |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_Component_Transform_System_Collections_Generic_IEnumerable_Vector3__KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle(Component, Transform, IEnumerable&lt;Vector3&gt;, KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static Vector3[] SortAngle(this Component position, Transform forward, IEnumerable<Vector3> targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Component | position | The position to compare against. |
| Transform | forward | The forward direction to compare with. |
| System.Collections.Generic.IEnumerable&lt;Vector3&gt; | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

##### Returns

| Type | Description |
| --- | --- |
| Vector3[] |  |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_Component_Transform_System_Collections_Generic_List_GameObject__KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle(Component, Transform, List&lt;GameObject&gt;, KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static void SortAngle(this Component position, Transform forward, List<GameObject> targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Component | position | The position to compare against. |
| Transform | forward | The forward direction to compare with. |
| System.Collections.Generic.List&lt;GameObject&gt; | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_Component_Transform_System_Collections_Generic_List_Transform__KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle(Component, Transform, List&lt;Transform&gt;, KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static void SortAngle(this Component position, Transform forward, List<Transform> targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Component | position | The position to compare against. |
| Transform | forward | The forward direction to compare with. |
| System.Collections.Generic.List&lt;Transform&gt; | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_Component_Transform_System_Collections_Generic_List_Vector2__KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle(Component, Transform, List&lt;Vector2&gt;, KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static void SortAngle(this Component position, Transform forward, List<Vector2> targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Component | position | The position to compare against. |
| Transform | forward | The forward direction to compare with. |
| System.Collections.Generic.List&lt;Vector2&gt; | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_Component_Transform_System_Collections_Generic_List_Vector3__KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle(Component, Transform, List&lt;Vector3&gt;, KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static void SortAngle(this Component position, Transform forward, List<Vector3> targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Component | position | The position to compare against. |
| Transform | forward | The forward direction to compare with. |
| System.Collections.Generic.List&lt;Vector3&gt; | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_Component_Transform_Transform___KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle(Component, Transform, Transform[], KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static void SortAngle(this Component position, Transform forward, Transform[] targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Component | position | The position to compare against. |
| Transform | forward | The forward direction to compare with. |
| Transform[] | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_Component_Transform_Vector2___KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle(Component, Transform, Vector2[], KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static void SortAngle(this Component position, Transform forward, Vector2[] targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Component | position | The position to compare against. |
| Transform | forward | The forward direction to compare with. |
| Vector2[] | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_Component_Transform_Vector3___KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle(Component, Transform, Vector3[], KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static void SortAngle(this Component position, Transform forward, Vector3[] targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Component | position | The position to compare against. |
| Transform | forward | The forward direction to compare with. |
| Vector3[] | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_Component_Transform___KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle(Component, Transform[], KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static void SortAngle(this Component position, Transform[] targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Component | position | The position to compare against in the direction of this forward vector. |
| Transform[] | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_Component_Vector2_GameObject___KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle(Component, Vector2, GameObject[], KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static void SortAngle(this Component position, Vector2 forward, GameObject[] targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Component | position | The position to compare against. |
| Vector2 | forward | The forward direction to compare with. |
| GameObject[] | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_Component_Vector2_System_Collections_Generic_IEnumerable_GameObject__KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle(Component, Vector2, IEnumerable&lt;GameObject&gt;, KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static GameObject[] SortAngle(this Component position, Vector2 forward, IEnumerable<GameObject> targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Component | position | The position to compare against. |
| Vector2 | forward | The forward direction to compare with. |
| System.Collections.Generic.IEnumerable&lt;GameObject&gt; | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

##### Returns

| Type | Description |
| --- | --- |
| GameObject[] |  |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_Component_Vector2_System_Collections_Generic_IEnumerable_Transform__KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle(Component, Vector2, IEnumerable&lt;Transform&gt;, KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static Transform[] SortAngle(this Component position, Vector2 forward, IEnumerable<Transform> targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Component | position | The position to compare against. |
| Vector2 | forward | The forward direction to compare with. |
| System.Collections.Generic.IEnumerable&lt;Transform&gt; | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

##### Returns

| Type | Description |
| --- | --- |
| Transform[] |  |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_Component_Vector2_System_Collections_Generic_IEnumerable_Vector2__KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle(Component, Vector2, IEnumerable&lt;Vector2&gt;, KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static Vector2[] SortAngle(this Component position, Vector2 forward, IEnumerable<Vector2> targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Component | position | The position to compare against. |
| Vector2 | forward | The forward direction to compare with. |
| System.Collections.Generic.IEnumerable&lt;Vector2&gt; | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

##### Returns

| Type | Description |
| --- | --- |
| Vector2[] |  |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_Component_Vector2_System_Collections_Generic_IEnumerable_Vector3__KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle(Component, Vector2, IEnumerable&lt;Vector3&gt;, KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static Vector3[] SortAngle(this Component position, Vector2 forward, IEnumerable<Vector3> targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Component | position | The position to compare against. |
| Vector2 | forward | The forward direction to compare with. |
| System.Collections.Generic.IEnumerable&lt;Vector3&gt; | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

##### Returns

| Type | Description |
| --- | --- |
| Vector3[] |  |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_Component_Vector2_System_Collections_Generic_List_GameObject__KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle(Component, Vector2, List&lt;GameObject&gt;, KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static void SortAngle(this Component position, Vector2 forward, List<GameObject> targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Component | position | The position to compare against. |
| Vector2 | forward | The forward direction to compare with. |
| System.Collections.Generic.List&lt;GameObject&gt; | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_Component_Vector2_System_Collections_Generic_List_Transform__KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle(Component, Vector2, List&lt;Transform&gt;, KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static void SortAngle(this Component position, Vector2 forward, List<Transform> targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Component | position | The position to compare against. |
| Vector2 | forward | The forward direction to compare with. |
| System.Collections.Generic.List&lt;Transform&gt; | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_Component_Vector2_System_Collections_Generic_List_Vector2__KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle(Component, Vector2, List&lt;Vector2&gt;, KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static void SortAngle(this Component position, Vector2 forward, List<Vector2> targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Component | position | The position to compare against. |
| Vector2 | forward | The forward direction to compare with. |
| System.Collections.Generic.List&lt;Vector2&gt; | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_Component_Vector2_System_Collections_Generic_List_Vector3__KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle(Component, Vector2, List&lt;Vector3&gt;, KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static void SortAngle(this Component position, Vector2 forward, List<Vector3> targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Component | position | The position to compare against. |
| Vector2 | forward | The forward direction to compare with. |
| System.Collections.Generic.List&lt;Vector3&gt; | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_Component_Vector2_Transform___KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle(Component, Vector2, Transform[], KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static void SortAngle(this Component position, Vector2 forward, Transform[] targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Component | position | The position to compare against. |
| Vector2 | forward | The forward direction to compare with. |
| Transform[] | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_Component_Vector2_Vector2___KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle(Component, Vector2, Vector2[], KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static void SortAngle(this Component position, Vector2 forward, Vector2[] targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Component | position | The position to compare against. |
| Vector2 | forward | The forward direction to compare with. |
| Vector2[] | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_Component_Vector2_Vector3___KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle(Component, Vector2, Vector3[], KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static void SortAngle(this Component position, Vector2 forward, Vector3[] targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Component | position | The position to compare against. |
| Vector2 | forward | The forward direction to compare with. |
| Vector3[] | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_Component_Vector2___KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle(Component, Vector2[], KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static void SortAngle(this Component position, Vector2[] targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Component | position | The position to compare against in the direction of this forward vector. |
| Vector2[] | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_Component_Vector3_GameObject___KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle(Component, Vector3, GameObject[], KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static void SortAngle(this Component position, Vector3 forward, GameObject[] targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Component | position | The position to compare against. |
| Vector3 | forward | The forward direction to compare with. |
| GameObject[] | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_Component_Vector3_System_Collections_Generic_IEnumerable_GameObject__KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle(Component, Vector3, IEnumerable&lt;GameObject&gt;, KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static GameObject[] SortAngle(this Component position, Vector3 forward, IEnumerable<GameObject> targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Component | position | The position to compare against. |
| Vector3 | forward | The forward direction to compare with. |
| System.Collections.Generic.IEnumerable&lt;GameObject&gt; | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

##### Returns

| Type | Description |
| --- | --- |
| GameObject[] |  |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_Component_Vector3_System_Collections_Generic_IEnumerable_Transform__KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle(Component, Vector3, IEnumerable&lt;Transform&gt;, KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static Transform[] SortAngle(this Component position, Vector3 forward, IEnumerable<Transform> targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Component | position | The position to compare against. |
| Vector3 | forward | The forward direction to compare with. |
| System.Collections.Generic.IEnumerable&lt;Transform&gt; | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

##### Returns

| Type | Description |
| --- | --- |
| Transform[] |  |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_Component_Vector3_System_Collections_Generic_IEnumerable_Vector2__KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle(Component, Vector3, IEnumerable&lt;Vector2&gt;, KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static Vector2[] SortAngle(this Component position, Vector3 forward, IEnumerable<Vector2> targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Component | position | The position to compare against. |
| Vector3 | forward | The forward direction to compare with. |
| System.Collections.Generic.IEnumerable&lt;Vector2&gt; | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

##### Returns

| Type | Description |
| --- | --- |
| Vector2[] |  |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_Component_Vector3_System_Collections_Generic_IEnumerable_Vector3__KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle(Component, Vector3, IEnumerable&lt;Vector3&gt;, KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static Vector3[] SortAngle(this Component position, Vector3 forward, IEnumerable<Vector3> targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Component | position | The position to compare against. |
| Vector3 | forward | The forward direction to compare with. |
| System.Collections.Generic.IEnumerable&lt;Vector3&gt; | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

##### Returns

| Type | Description |
| --- | --- |
| Vector3[] |  |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_Component_Vector3_System_Collections_Generic_List_GameObject__KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle(Component, Vector3, List&lt;GameObject&gt;, KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static void SortAngle(this Component position, Vector3 forward, List<GameObject> targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Component | position | The position to compare against. |
| Vector3 | forward | The forward direction to compare with. |
| System.Collections.Generic.List&lt;GameObject&gt; | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_Component_Vector3_System_Collections_Generic_List_Transform__KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle(Component, Vector3, List&lt;Transform&gt;, KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static void SortAngle(this Component position, Vector3 forward, List<Transform> targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Component | position | The position to compare against. |
| Vector3 | forward | The forward direction to compare with. |
| System.Collections.Generic.List&lt;Transform&gt; | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_Component_Vector3_System_Collections_Generic_List_Vector2__KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle(Component, Vector3, List&lt;Vector2&gt;, KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static void SortAngle(this Component position, Vector3 forward, List<Vector2> targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Component | position | The position to compare against. |
| Vector3 | forward | The forward direction to compare with. |
| System.Collections.Generic.List&lt;Vector2&gt; | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_Component_Vector3_System_Collections_Generic_List_Vector3__KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle(Component, Vector3, List&lt;Vector3&gt;, KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static void SortAngle(this Component position, Vector3 forward, List<Vector3> targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Component | position | The position to compare against. |
| Vector3 | forward | The forward direction to compare with. |
| System.Collections.Generic.List&lt;Vector3&gt; | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_Component_Vector3_Transform___KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle(Component, Vector3, Transform[], KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static void SortAngle(this Component position, Vector3 forward, Transform[] targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Component | position | The position to compare against. |
| Vector3 | forward | The forward direction to compare with. |
| Transform[] | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_Component_Vector3_Vector2___KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle(Component, Vector3, Vector2[], KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static void SortAngle(this Component position, Vector3 forward, Vector2[] targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Component | position | The position to compare against. |
| Vector3 | forward | The forward direction to compare with. |
| Vector2[] | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_Component_Vector3_Vector3___KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle(Component, Vector3, Vector3[], KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static void SortAngle(this Component position, Vector3 forward, Vector3[] targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Component | position | The position to compare against. |
| Vector3 | forward | The forward direction to compare with. |
| Vector3[] | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_Component_Vector3___KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle(Component, Vector3[], KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static void SortAngle(this Component position, Vector3[] targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Component | position | The position to compare against in the direction of this forward vector. |
| Vector3[] | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_GameObject_Component_GameObject___KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle(GameObject, Component, GameObject[], KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static void SortAngle(this GameObject position, Component forward, GameObject[] targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| GameObject | position | The position to compare against. |
| Component | forward | The forward direction to compare with. |
| GameObject[] | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_GameObject_Component_System_Collections_Generic_IEnumerable_GameObject__KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle(GameObject, Component, IEnumerable&lt;GameObject&gt;, KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static GameObject[] SortAngle(this GameObject position, Component forward, IEnumerable<GameObject> targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| GameObject | position | The position to compare against. |
| Component | forward | The forward direction to compare with. |
| System.Collections.Generic.IEnumerable&lt;GameObject&gt; | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

##### Returns

| Type | Description |
| --- | --- |
| GameObject[] |  |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_GameObject_Component_System_Collections_Generic_IEnumerable_Transform__KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle(GameObject, Component, IEnumerable&lt;Transform&gt;, KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static Transform[] SortAngle(this GameObject position, Component forward, IEnumerable<Transform> targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| GameObject | position | The position to compare against. |
| Component | forward | The forward direction to compare with. |
| System.Collections.Generic.IEnumerable&lt;Transform&gt; | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

##### Returns

| Type | Description |
| --- | --- |
| Transform[] |  |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_GameObject_Component_System_Collections_Generic_IEnumerable_Vector2__KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle(GameObject, Component, IEnumerable&lt;Vector2&gt;, KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static Vector2[] SortAngle(this GameObject position, Component forward, IEnumerable<Vector2> targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| GameObject | position | The position to compare against. |
| Component | forward | The forward direction to compare with. |
| System.Collections.Generic.IEnumerable&lt;Vector2&gt; | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

##### Returns

| Type | Description |
| --- | --- |
| Vector2[] |  |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_GameObject_Component_System_Collections_Generic_IEnumerable_Vector3__KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle(GameObject, Component, IEnumerable&lt;Vector3&gt;, KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static Vector3[] SortAngle(this GameObject position, Component forward, IEnumerable<Vector3> targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| GameObject | position | The position to compare against. |
| Component | forward | The forward direction to compare with. |
| System.Collections.Generic.IEnumerable&lt;Vector3&gt; | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

##### Returns

| Type | Description |
| --- | --- |
| Vector3[] |  |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_GameObject_Component_System_Collections_Generic_List_GameObject__KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle(GameObject, Component, List&lt;GameObject&gt;, KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static void SortAngle(this GameObject position, Component forward, List<GameObject> targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| GameObject | position | The position to compare against. |
| Component | forward | The forward direction to compare with. |
| System.Collections.Generic.List&lt;GameObject&gt; | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_GameObject_Component_System_Collections_Generic_List_Transform__KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle(GameObject, Component, List&lt;Transform&gt;, KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static void SortAngle(this GameObject position, Component forward, List<Transform> targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| GameObject | position | The position to compare against. |
| Component | forward | The forward direction to compare with. |
| System.Collections.Generic.List&lt;Transform&gt; | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_GameObject_Component_System_Collections_Generic_List_Vector2__KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle(GameObject, Component, List&lt;Vector2&gt;, KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static void SortAngle(this GameObject position, Component forward, List<Vector2> targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| GameObject | position | The position to compare against. |
| Component | forward | The forward direction to compare with. |
| System.Collections.Generic.List&lt;Vector2&gt; | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_GameObject_Component_System_Collections_Generic_List_Vector3__KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle(GameObject, Component, List&lt;Vector3&gt;, KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static void SortAngle(this GameObject position, Component forward, List<Vector3> targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| GameObject | position | The position to compare against. |
| Component | forward | The forward direction to compare with. |
| System.Collections.Generic.List&lt;Vector3&gt; | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_GameObject_Component_Transform___KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle(GameObject, Component, Transform[], KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static void SortAngle(this GameObject position, Component forward, Transform[] targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| GameObject | position | The position to compare against. |
| Component | forward | The forward direction to compare with. |
| Transform[] | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_GameObject_Component_Vector2___KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle(GameObject, Component, Vector2[], KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static void SortAngle(this GameObject position, Component forward, Vector2[] targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| GameObject | position | The position to compare against. |
| Component | forward | The forward direction to compare with. |
| Vector2[] | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_GameObject_Component_Vector3___KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle(GameObject, Component, Vector3[], KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static void SortAngle(this GameObject position, Component forward, Vector3[] targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| GameObject | position | The position to compare against. |
| Component | forward | The forward direction to compare with. |
| Vector3[] | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_GameObject_GameObject_GameObject___KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle(GameObject, GameObject, GameObject[], KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static void SortAngle(this GameObject position, GameObject forward, GameObject[] targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| GameObject | position | The position to compare against. |
| GameObject | forward | The forward direction to compare with. |
| GameObject[] | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_GameObject_GameObject_System_Collections_Generic_IEnumerable_GameObject__KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle(GameObject, GameObject, IEnumerable&lt;GameObject&gt;, KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static GameObject[] SortAngle(this GameObject position, GameObject forward, IEnumerable<GameObject> targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| GameObject | position | The position to compare against. |
| GameObject | forward | The forward direction to compare with. |
| System.Collections.Generic.IEnumerable&lt;GameObject&gt; | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

##### Returns

| Type | Description |
| --- | --- |
| GameObject[] |  |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_GameObject_GameObject_System_Collections_Generic_IEnumerable_Transform__KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle(GameObject, GameObject, IEnumerable&lt;Transform&gt;, KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static Transform[] SortAngle(this GameObject position, GameObject forward, IEnumerable<Transform> targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| GameObject | position | The position to compare against. |
| GameObject | forward | The forward direction to compare with. |
| System.Collections.Generic.IEnumerable&lt;Transform&gt; | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

##### Returns

| Type | Description |
| --- | --- |
| Transform[] |  |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_GameObject_GameObject_System_Collections_Generic_IEnumerable_Vector2__KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle(GameObject, GameObject, IEnumerable&lt;Vector2&gt;, KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static Vector2[] SortAngle(this GameObject position, GameObject forward, IEnumerable<Vector2> targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| GameObject | position | The position to compare against. |
| GameObject | forward | The forward direction to compare with. |
| System.Collections.Generic.IEnumerable&lt;Vector2&gt; | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

##### Returns

| Type | Description |
| --- | --- |
| Vector2[] |  |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_GameObject_GameObject_System_Collections_Generic_IEnumerable_Vector3__KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle(GameObject, GameObject, IEnumerable&lt;Vector3&gt;, KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static Vector3[] SortAngle(this GameObject position, GameObject forward, IEnumerable<Vector3> targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| GameObject | position | The position to compare against. |
| GameObject | forward | The forward direction to compare with. |
| System.Collections.Generic.IEnumerable&lt;Vector3&gt; | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

##### Returns

| Type | Description |
| --- | --- |
| Vector3[] |  |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_GameObject_GameObject_System_Collections_Generic_List_GameObject__KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle(GameObject, GameObject, List&lt;GameObject&gt;, KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static void SortAngle(this GameObject position, GameObject forward, List<GameObject> targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| GameObject | position | The position to compare against. |
| GameObject | forward | The forward direction to compare with. |
| System.Collections.Generic.List&lt;GameObject&gt; | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_GameObject_GameObject_System_Collections_Generic_List_Transform__KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle(GameObject, GameObject, List&lt;Transform&gt;, KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static void SortAngle(this GameObject position, GameObject forward, List<Transform> targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| GameObject | position | The position to compare against. |
| GameObject | forward | The forward direction to compare with. |
| System.Collections.Generic.List&lt;Transform&gt; | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_GameObject_GameObject_System_Collections_Generic_List_Vector2__KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle(GameObject, GameObject, List&lt;Vector2&gt;, KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static void SortAngle(this GameObject position, GameObject forward, List<Vector2> targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| GameObject | position | The position to compare against. |
| GameObject | forward | The forward direction to compare with. |
| System.Collections.Generic.List&lt;Vector2&gt; | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_GameObject_GameObject_System_Collections_Generic_List_Vector3__KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle(GameObject, GameObject, List&lt;Vector3&gt;, KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static void SortAngle(this GameObject position, GameObject forward, List<Vector3> targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| GameObject | position | The position to compare against. |
| GameObject | forward | The forward direction to compare with. |
| System.Collections.Generic.List&lt;Vector3&gt; | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_GameObject_GameObject_Transform___KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle(GameObject, GameObject, Transform[], KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static void SortAngle(this GameObject position, GameObject forward, Transform[] targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| GameObject | position | The position to compare against. |
| GameObject | forward | The forward direction to compare with. |
| Transform[] | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_GameObject_GameObject_Vector2___KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle(GameObject, GameObject, Vector2[], KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static void SortAngle(this GameObject position, GameObject forward, Vector2[] targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| GameObject | position | The position to compare against. |
| GameObject | forward | The forward direction to compare with. |
| Vector2[] | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_GameObject_GameObject_Vector3___KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle(GameObject, GameObject, Vector3[], KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static void SortAngle(this GameObject position, GameObject forward, Vector3[] targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| GameObject | position | The position to compare against. |
| GameObject | forward | The forward direction to compare with. |
| Vector3[] | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_GameObject_GameObject___KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle(GameObject, GameObject[], KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static void SortAngle(this GameObject position, GameObject[] targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| GameObject | position | The position to compare against in the direction of this forward vector. |
| GameObject[] | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_GameObject_System_Collections_Generic_IEnumerable_GameObject__KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle(GameObject, IEnumerable&lt;GameObject&gt;, KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static GameObject[] SortAngle(this GameObject position, IEnumerable<GameObject> targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| GameObject | position | The position to compare against in the direction of this forward vector. |
| System.Collections.Generic.IEnumerable&lt;GameObject&gt; | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

##### Returns

| Type | Description |
| --- | --- |
| GameObject[] |  |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_GameObject_System_Collections_Generic_IEnumerable_Transform__KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle(GameObject, IEnumerable&lt;Transform&gt;, KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static Transform[] SortAngle(this GameObject position, IEnumerable<Transform> targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| GameObject | position | The position to compare against in the direction of this forward vector. |
| System.Collections.Generic.IEnumerable&lt;Transform&gt; | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

##### Returns

| Type | Description |
| --- | --- |
| Transform[] |  |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_GameObject_System_Collections_Generic_IEnumerable_Vector2__KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle(GameObject, IEnumerable&lt;Vector2&gt;, KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static Vector2[] SortAngle(this GameObject position, IEnumerable<Vector2> targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| GameObject | position | The position to compare against in the direction of this forward vector. |
| System.Collections.Generic.IEnumerable&lt;Vector2&gt; | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

##### Returns

| Type | Description |
| --- | --- |
| Vector2[] |  |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_GameObject_System_Collections_Generic_IEnumerable_Vector3__KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle(GameObject, IEnumerable&lt;Vector3&gt;, KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static Vector3[] SortAngle(this GameObject position, IEnumerable<Vector3> targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| GameObject | position | The position to compare against in the direction of this forward vector. |
| System.Collections.Generic.IEnumerable&lt;Vector3&gt; | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

##### Returns

| Type | Description |
| --- | --- |
| Vector3[] |  |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_GameObject_System_Collections_Generic_List_GameObject__KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle(GameObject, List&lt;GameObject&gt;, KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static void SortAngle(this GameObject position, List<GameObject> targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| GameObject | position | The position to compare against in the direction of this forward vector. |
| System.Collections.Generic.List&lt;GameObject&gt; | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_GameObject_System_Collections_Generic_List_Transform__KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle(GameObject, List&lt;Transform&gt;, KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static void SortAngle(this GameObject position, List<Transform> targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| GameObject | position | The position to compare against in the direction of this forward vector. |
| System.Collections.Generic.List&lt;Transform&gt; | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_GameObject_System_Collections_Generic_List_Vector2__KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle(GameObject, List&lt;Vector2&gt;, KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static void SortAngle(this GameObject position, List<Vector2> targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| GameObject | position | The position to compare against in the direction of this forward vector. |
| System.Collections.Generic.List&lt;Vector2&gt; | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_GameObject_System_Collections_Generic_List_Vector3__KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle(GameObject, List&lt;Vector3&gt;, KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static void SortAngle(this GameObject position, List<Vector3> targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| GameObject | position | The position to compare against in the direction of this forward vector. |
| System.Collections.Generic.List&lt;Vector3&gt; | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_GameObject_Transform_GameObject___KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle(GameObject, Transform, GameObject[], KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static void SortAngle(this GameObject position, Transform forward, GameObject[] targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| GameObject | position | The position to compare against. |
| Transform | forward | The forward direction to compare with. |
| GameObject[] | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_GameObject_Transform_System_Collections_Generic_IEnumerable_GameObject__KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle(GameObject, Transform, IEnumerable&lt;GameObject&gt;, KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static GameObject[] SortAngle(this GameObject position, Transform forward, IEnumerable<GameObject> targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| GameObject | position | The position to compare against. |
| Transform | forward | The forward direction to compare with. |
| System.Collections.Generic.IEnumerable&lt;GameObject&gt; | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

##### Returns

| Type | Description |
| --- | --- |
| GameObject[] |  |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_GameObject_Transform_System_Collections_Generic_IEnumerable_Transform__KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle(GameObject, Transform, IEnumerable&lt;Transform&gt;, KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static Transform[] SortAngle(this GameObject position, Transform forward, IEnumerable<Transform> targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| GameObject | position | The position to compare against. |
| Transform | forward | The forward direction to compare with. |
| System.Collections.Generic.IEnumerable&lt;Transform&gt; | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

##### Returns

| Type | Description |
| --- | --- |
| Transform[] |  |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_GameObject_Transform_System_Collections_Generic_IEnumerable_Vector2__KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle(GameObject, Transform, IEnumerable&lt;Vector2&gt;, KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static Vector2[] SortAngle(this GameObject position, Transform forward, IEnumerable<Vector2> targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| GameObject | position | The position to compare against. |
| Transform | forward | The forward direction to compare with. |
| System.Collections.Generic.IEnumerable&lt;Vector2&gt; | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

##### Returns

| Type | Description |
| --- | --- |
| Vector2[] |  |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_GameObject_Transform_System_Collections_Generic_IEnumerable_Vector3__KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle(GameObject, Transform, IEnumerable&lt;Vector3&gt;, KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static Vector3[] SortAngle(this GameObject position, Transform forward, IEnumerable<Vector3> targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| GameObject | position | The position to compare against. |
| Transform | forward | The forward direction to compare with. |
| System.Collections.Generic.IEnumerable&lt;Vector3&gt; | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

##### Returns

| Type | Description |
| --- | --- |
| Vector3[] |  |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_GameObject_Transform_System_Collections_Generic_List_GameObject__KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle(GameObject, Transform, List&lt;GameObject&gt;, KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static void SortAngle(this GameObject position, Transform forward, List<GameObject> targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| GameObject | position | The position to compare against. |
| Transform | forward | The forward direction to compare with. |
| System.Collections.Generic.List&lt;GameObject&gt; | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_GameObject_Transform_System_Collections_Generic_List_Transform__KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle(GameObject, Transform, List&lt;Transform&gt;, KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static void SortAngle(this GameObject position, Transform forward, List<Transform> targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| GameObject | position | The position to compare against. |
| Transform | forward | The forward direction to compare with. |
| System.Collections.Generic.List&lt;Transform&gt; | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_GameObject_Transform_System_Collections_Generic_List_Vector2__KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle(GameObject, Transform, List&lt;Vector2&gt;, KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static void SortAngle(this GameObject position, Transform forward, List<Vector2> targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| GameObject | position | The position to compare against. |
| Transform | forward | The forward direction to compare with. |
| System.Collections.Generic.List&lt;Vector2&gt; | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_GameObject_Transform_System_Collections_Generic_List_Vector3__KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle(GameObject, Transform, List&lt;Vector3&gt;, KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static void SortAngle(this GameObject position, Transform forward, List<Vector3> targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| GameObject | position | The position to compare against. |
| Transform | forward | The forward direction to compare with. |
| System.Collections.Generic.List&lt;Vector3&gt; | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_GameObject_Transform_Transform___KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle(GameObject, Transform, Transform[], KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static void SortAngle(this GameObject position, Transform forward, Transform[] targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| GameObject | position | The position to compare against. |
| Transform | forward | The forward direction to compare with. |
| Transform[] | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_GameObject_Transform_Vector2___KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle(GameObject, Transform, Vector2[], KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static void SortAngle(this GameObject position, Transform forward, Vector2[] targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| GameObject | position | The position to compare against. |
| Transform | forward | The forward direction to compare with. |
| Vector2[] | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_GameObject_Transform_Vector3___KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle(GameObject, Transform, Vector3[], KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static void SortAngle(this GameObject position, Transform forward, Vector3[] targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| GameObject | position | The position to compare against. |
| Transform | forward | The forward direction to compare with. |
| Vector3[] | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_GameObject_Transform___KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle(GameObject, Transform[], KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static void SortAngle(this GameObject position, Transform[] targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| GameObject | position | The position to compare against in the direction of this forward vector. |
| Transform[] | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_GameObject_Vector2_GameObject___KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle(GameObject, Vector2, GameObject[], KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static void SortAngle(this GameObject position, Vector2 forward, GameObject[] targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| GameObject | position | The position to compare against. |
| Vector2 | forward | The forward direction to compare with. |
| GameObject[] | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_GameObject_Vector2_System_Collections_Generic_IEnumerable_GameObject__KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle(GameObject, Vector2, IEnumerable&lt;GameObject&gt;, KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static GameObject[] SortAngle(this GameObject position, Vector2 forward, IEnumerable<GameObject> targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| GameObject | position | The position to compare against. |
| Vector2 | forward | The forward direction to compare with. |
| System.Collections.Generic.IEnumerable&lt;GameObject&gt; | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

##### Returns

| Type | Description |
| --- | --- |
| GameObject[] |  |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_GameObject_Vector2_System_Collections_Generic_IEnumerable_Transform__KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle(GameObject, Vector2, IEnumerable&lt;Transform&gt;, KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static Transform[] SortAngle(this GameObject position, Vector2 forward, IEnumerable<Transform> targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| GameObject | position | The position to compare against. |
| Vector2 | forward | The forward direction to compare with. |
| System.Collections.Generic.IEnumerable&lt;Transform&gt; | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

##### Returns

| Type | Description |
| --- | --- |
| Transform[] |  |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_GameObject_Vector2_System_Collections_Generic_IEnumerable_Vector2__KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle(GameObject, Vector2, IEnumerable&lt;Vector2&gt;, KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static Vector2[] SortAngle(this GameObject position, Vector2 forward, IEnumerable<Vector2> targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| GameObject | position | The position to compare against. |
| Vector2 | forward | The forward direction to compare with. |
| System.Collections.Generic.IEnumerable&lt;Vector2&gt; | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

##### Returns

| Type | Description |
| --- | --- |
| Vector2[] |  |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_GameObject_Vector2_System_Collections_Generic_IEnumerable_Vector3__KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle(GameObject, Vector2, IEnumerable&lt;Vector3&gt;, KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static Vector3[] SortAngle(this GameObject position, Vector2 forward, IEnumerable<Vector3> targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| GameObject | position | The position to compare against. |
| Vector2 | forward | The forward direction to compare with. |
| System.Collections.Generic.IEnumerable&lt;Vector3&gt; | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

##### Returns

| Type | Description |
| --- | --- |
| Vector3[] |  |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_GameObject_Vector2_System_Collections_Generic_List_GameObject__KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle(GameObject, Vector2, List&lt;GameObject&gt;, KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static void SortAngle(this GameObject position, Vector2 forward, List<GameObject> targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| GameObject | position | The position to compare against. |
| Vector2 | forward | The forward direction to compare with. |
| System.Collections.Generic.List&lt;GameObject&gt; | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_GameObject_Vector2_System_Collections_Generic_List_Transform__KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle(GameObject, Vector2, List&lt;Transform&gt;, KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static void SortAngle(this GameObject position, Vector2 forward, List<Transform> targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| GameObject | position | The position to compare against. |
| Vector2 | forward | The forward direction to compare with. |
| System.Collections.Generic.List&lt;Transform&gt; | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_GameObject_Vector2_System_Collections_Generic_List_Vector2__KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle(GameObject, Vector2, List&lt;Vector2&gt;, KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static void SortAngle(this GameObject position, Vector2 forward, List<Vector2> targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| GameObject | position | The position to compare against. |
| Vector2 | forward | The forward direction to compare with. |
| System.Collections.Generic.List&lt;Vector2&gt; | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_GameObject_Vector2_System_Collections_Generic_List_Vector3__KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle(GameObject, Vector2, List&lt;Vector3&gt;, KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static void SortAngle(this GameObject position, Vector2 forward, List<Vector3> targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| GameObject | position | The position to compare against. |
| Vector2 | forward | The forward direction to compare with. |
| System.Collections.Generic.List&lt;Vector3&gt; | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_GameObject_Vector2_Transform___KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle(GameObject, Vector2, Transform[], KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static void SortAngle(this GameObject position, Vector2 forward, Transform[] targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| GameObject | position | The position to compare against. |
| Vector2 | forward | The forward direction to compare with. |
| Transform[] | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_GameObject_Vector2_Vector2___KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle(GameObject, Vector2, Vector2[], KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static void SortAngle(this GameObject position, Vector2 forward, Vector2[] targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| GameObject | position | The position to compare against. |
| Vector2 | forward | The forward direction to compare with. |
| Vector2[] | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_GameObject_Vector2_Vector3___KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle(GameObject, Vector2, Vector3[], KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static void SortAngle(this GameObject position, Vector2 forward, Vector3[] targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| GameObject | position | The position to compare against. |
| Vector2 | forward | The forward direction to compare with. |
| Vector3[] | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_GameObject_Vector2___KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle(GameObject, Vector2[], KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static void SortAngle(this GameObject position, Vector2[] targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| GameObject | position | The position to compare against in the direction of this forward vector. |
| Vector2[] | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_GameObject_Vector3_GameObject___KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle(GameObject, Vector3, GameObject[], KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static void SortAngle(this GameObject position, Vector3 forward, GameObject[] targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| GameObject | position | The position to compare against. |
| Vector3 | forward | The forward direction to compare with. |
| GameObject[] | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_GameObject_Vector3_System_Collections_Generic_IEnumerable_GameObject__KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle(GameObject, Vector3, IEnumerable&lt;GameObject&gt;, KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static GameObject[] SortAngle(this GameObject position, Vector3 forward, IEnumerable<GameObject> targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| GameObject | position | The position to compare against. |
| Vector3 | forward | The forward direction to compare with. |
| System.Collections.Generic.IEnumerable&lt;GameObject&gt; | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

##### Returns

| Type | Description |
| --- | --- |
| GameObject[] |  |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_GameObject_Vector3_System_Collections_Generic_IEnumerable_Transform__KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle(GameObject, Vector3, IEnumerable&lt;Transform&gt;, KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static Transform[] SortAngle(this GameObject position, Vector3 forward, IEnumerable<Transform> targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| GameObject | position | The position to compare against. |
| Vector3 | forward | The forward direction to compare with. |
| System.Collections.Generic.IEnumerable&lt;Transform&gt; | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

##### Returns

| Type | Description |
| --- | --- |
| Transform[] |  |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_GameObject_Vector3_System_Collections_Generic_IEnumerable_Vector2__KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle(GameObject, Vector3, IEnumerable&lt;Vector2&gt;, KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static Vector2[] SortAngle(this GameObject position, Vector3 forward, IEnumerable<Vector2> targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| GameObject | position | The position to compare against. |
| Vector3 | forward | The forward direction to compare with. |
| System.Collections.Generic.IEnumerable&lt;Vector2&gt; | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

##### Returns

| Type | Description |
| --- | --- |
| Vector2[] |  |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_GameObject_Vector3_System_Collections_Generic_IEnumerable_Vector3__KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle(GameObject, Vector3, IEnumerable&lt;Vector3&gt;, KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static Vector3[] SortAngle(this GameObject position, Vector3 forward, IEnumerable<Vector3> targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| GameObject | position | The position to compare against. |
| Vector3 | forward | The forward direction to compare with. |
| System.Collections.Generic.IEnumerable&lt;Vector3&gt; | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

##### Returns

| Type | Description |
| --- | --- |
| Vector3[] |  |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_GameObject_Vector3_System_Collections_Generic_List_GameObject__KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle(GameObject, Vector3, List&lt;GameObject&gt;, KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static void SortAngle(this GameObject position, Vector3 forward, List<GameObject> targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| GameObject | position | The position to compare against. |
| Vector3 | forward | The forward direction to compare with. |
| System.Collections.Generic.List&lt;GameObject&gt; | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_GameObject_Vector3_System_Collections_Generic_List_Transform__KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle(GameObject, Vector3, List&lt;Transform&gt;, KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static void SortAngle(this GameObject position, Vector3 forward, List<Transform> targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| GameObject | position | The position to compare against. |
| Vector3 | forward | The forward direction to compare with. |
| System.Collections.Generic.List&lt;Transform&gt; | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_GameObject_Vector3_System_Collections_Generic_List_Vector2__KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle(GameObject, Vector3, List&lt;Vector2&gt;, KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static void SortAngle(this GameObject position, Vector3 forward, List<Vector2> targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| GameObject | position | The position to compare against. |
| Vector3 | forward | The forward direction to compare with. |
| System.Collections.Generic.List&lt;Vector2&gt; | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_GameObject_Vector3_System_Collections_Generic_List_Vector3__KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle(GameObject, Vector3, List&lt;Vector3&gt;, KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static void SortAngle(this GameObject position, Vector3 forward, List<Vector3> targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| GameObject | position | The position to compare against. |
| Vector3 | forward | The forward direction to compare with. |
| System.Collections.Generic.List&lt;Vector3&gt; | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_GameObject_Vector3_Transform___KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle(GameObject, Vector3, Transform[], KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static void SortAngle(this GameObject position, Vector3 forward, Transform[] targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| GameObject | position | The position to compare against. |
| Vector3 | forward | The forward direction to compare with. |
| Transform[] | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_GameObject_Vector3_Vector2___KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle(GameObject, Vector3, Vector2[], KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static void SortAngle(this GameObject position, Vector3 forward, Vector2[] targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| GameObject | position | The position to compare against. |
| Vector3 | forward | The forward direction to compare with. |
| Vector2[] | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_GameObject_Vector3_Vector3___KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle(GameObject, Vector3, Vector3[], KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static void SortAngle(this GameObject position, Vector3 forward, Vector3[] targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| GameObject | position | The position to compare against. |
| Vector3 | forward | The forward direction to compare with. |
| Vector3[] | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_GameObject_Vector3___KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle(GameObject, Vector3[], KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static void SortAngle(this GameObject position, Vector3[] targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| GameObject | position | The position to compare against in the direction of this forward vector. |
| Vector3[] | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_Transform_Component_GameObject___KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle(Transform, Component, GameObject[], KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static void SortAngle(this Transform position, Component forward, GameObject[] targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Transform | position | The position to compare against. |
| Component | forward | The forward direction to compare with. |
| GameObject[] | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_Transform_Component_System_Collections_Generic_IEnumerable_GameObject__KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle(Transform, Component, IEnumerable&lt;GameObject&gt;, KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static GameObject[] SortAngle(this Transform position, Component forward, IEnumerable<GameObject> targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Transform | position | The position to compare against. |
| Component | forward | The forward direction to compare with. |
| System.Collections.Generic.IEnumerable&lt;GameObject&gt; | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

##### Returns

| Type | Description |
| --- | --- |
| GameObject[] |  |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_Transform_Component_System_Collections_Generic_IEnumerable_Transform__KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle(Transform, Component, IEnumerable&lt;Transform&gt;, KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static Transform[] SortAngle(this Transform position, Component forward, IEnumerable<Transform> targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Transform | position | The position to compare against. |
| Component | forward | The forward direction to compare with. |
| System.Collections.Generic.IEnumerable&lt;Transform&gt; | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

##### Returns

| Type | Description |
| --- | --- |
| Transform[] |  |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_Transform_Component_System_Collections_Generic_IEnumerable_Vector2__KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle(Transform, Component, IEnumerable&lt;Vector2&gt;, KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static Vector2[] SortAngle(this Transform position, Component forward, IEnumerable<Vector2> targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Transform | position | The position to compare against. |
| Component | forward | The forward direction to compare with. |
| System.Collections.Generic.IEnumerable&lt;Vector2&gt; | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

##### Returns

| Type | Description |
| --- | --- |
| Vector2[] |  |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_Transform_Component_System_Collections_Generic_IEnumerable_Vector3__KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle(Transform, Component, IEnumerable&lt;Vector3&gt;, KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static Vector3[] SortAngle(this Transform position, Component forward, IEnumerable<Vector3> targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Transform | position | The position to compare against. |
| Component | forward | The forward direction to compare with. |
| System.Collections.Generic.IEnumerable&lt;Vector3&gt; | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

##### Returns

| Type | Description |
| --- | --- |
| Vector3[] |  |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_Transform_Component_System_Collections_Generic_List_GameObject__KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle(Transform, Component, List&lt;GameObject&gt;, KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static void SortAngle(this Transform position, Component forward, List<GameObject> targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Transform | position | The position to compare against. |
| Component | forward | The forward direction to compare with. |
| System.Collections.Generic.List&lt;GameObject&gt; | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_Transform_Component_System_Collections_Generic_List_Transform__KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle(Transform, Component, List&lt;Transform&gt;, KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static void SortAngle(this Transform position, Component forward, List<Transform> targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Transform | position | The position to compare against. |
| Component | forward | The forward direction to compare with. |
| System.Collections.Generic.List&lt;Transform&gt; | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_Transform_Component_System_Collections_Generic_List_Vector2__KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle(Transform, Component, List&lt;Vector2&gt;, KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static void SortAngle(this Transform position, Component forward, List<Vector2> targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Transform | position | The position to compare against. |
| Component | forward | The forward direction to compare with. |
| System.Collections.Generic.List&lt;Vector2&gt; | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_Transform_Component_System_Collections_Generic_List_Vector3__KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle(Transform, Component, List&lt;Vector3&gt;, KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static void SortAngle(this Transform position, Component forward, List<Vector3> targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Transform | position | The position to compare against. |
| Component | forward | The forward direction to compare with. |
| System.Collections.Generic.List&lt;Vector3&gt; | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_Transform_Component_Transform___KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle(Transform, Component, Transform[], KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static void SortAngle(this Transform position, Component forward, Transform[] targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Transform | position | The position to compare against. |
| Component | forward | The forward direction to compare with. |
| Transform[] | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_Transform_Component_Vector2___KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle(Transform, Component, Vector2[], KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static void SortAngle(this Transform position, Component forward, Vector2[] targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Transform | position | The position to compare against. |
| Component | forward | The forward direction to compare with. |
| Vector2[] | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_Transform_Component_Vector3___KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle(Transform, Component, Vector3[], KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static void SortAngle(this Transform position, Component forward, Vector3[] targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Transform | position | The position to compare against. |
| Component | forward | The forward direction to compare with. |
| Vector3[] | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_Transform_GameObject_GameObject___KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle(Transform, GameObject, GameObject[], KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static void SortAngle(this Transform position, GameObject forward, GameObject[] targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Transform | position | The position to compare against. |
| GameObject | forward | The forward direction to compare with. |
| GameObject[] | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_Transform_GameObject_System_Collections_Generic_IEnumerable_GameObject__KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle(Transform, GameObject, IEnumerable&lt;GameObject&gt;, KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static GameObject[] SortAngle(this Transform position, GameObject forward, IEnumerable<GameObject> targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Transform | position | The position to compare against. |
| GameObject | forward | The forward direction to compare with. |
| System.Collections.Generic.IEnumerable&lt;GameObject&gt; | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

##### Returns

| Type | Description |
| --- | --- |
| GameObject[] |  |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_Transform_GameObject_System_Collections_Generic_IEnumerable_Transform__KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle(Transform, GameObject, IEnumerable&lt;Transform&gt;, KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static Transform[] SortAngle(this Transform position, GameObject forward, IEnumerable<Transform> targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Transform | position | The position to compare against. |
| GameObject | forward | The forward direction to compare with. |
| System.Collections.Generic.IEnumerable&lt;Transform&gt; | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

##### Returns

| Type | Description |
| --- | --- |
| Transform[] |  |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_Transform_GameObject_System_Collections_Generic_IEnumerable_Vector2__KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle(Transform, GameObject, IEnumerable&lt;Vector2&gt;, KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static Vector2[] SortAngle(this Transform position, GameObject forward, IEnumerable<Vector2> targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Transform | position | The position to compare against. |
| GameObject | forward | The forward direction to compare with. |
| System.Collections.Generic.IEnumerable&lt;Vector2&gt; | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

##### Returns

| Type | Description |
| --- | --- |
| Vector2[] |  |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_Transform_GameObject_System_Collections_Generic_IEnumerable_Vector3__KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle(Transform, GameObject, IEnumerable&lt;Vector3&gt;, KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static Vector3[] SortAngle(this Transform position, GameObject forward, IEnumerable<Vector3> targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Transform | position | The position to compare against. |
| GameObject | forward | The forward direction to compare with. |
| System.Collections.Generic.IEnumerable&lt;Vector3&gt; | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

##### Returns

| Type | Description |
| --- | --- |
| Vector3[] |  |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_Transform_GameObject_System_Collections_Generic_List_GameObject__KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle(Transform, GameObject, List&lt;GameObject&gt;, KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static void SortAngle(this Transform position, GameObject forward, List<GameObject> targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Transform | position | The position to compare against. |
| GameObject | forward | The forward direction to compare with. |
| System.Collections.Generic.List&lt;GameObject&gt; | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_Transform_GameObject_System_Collections_Generic_List_Transform__KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle(Transform, GameObject, List&lt;Transform&gt;, KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static void SortAngle(this Transform position, GameObject forward, List<Transform> targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Transform | position | The position to compare against. |
| GameObject | forward | The forward direction to compare with. |
| System.Collections.Generic.List&lt;Transform&gt; | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_Transform_GameObject_System_Collections_Generic_List_Vector2__KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle(Transform, GameObject, List&lt;Vector2&gt;, KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static void SortAngle(this Transform position, GameObject forward, List<Vector2> targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Transform | position | The position to compare against. |
| GameObject | forward | The forward direction to compare with. |
| System.Collections.Generic.List&lt;Vector2&gt; | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_Transform_GameObject_System_Collections_Generic_List_Vector3__KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle(Transform, GameObject, List&lt;Vector3&gt;, KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static void SortAngle(this Transform position, GameObject forward, List<Vector3> targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Transform | position | The position to compare against. |
| GameObject | forward | The forward direction to compare with. |
| System.Collections.Generic.List&lt;Vector3&gt; | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_Transform_GameObject_Transform___KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle(Transform, GameObject, Transform[], KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static void SortAngle(this Transform position, GameObject forward, Transform[] targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Transform | position | The position to compare against. |
| GameObject | forward | The forward direction to compare with. |
| Transform[] | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_Transform_GameObject_Vector2___KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle(Transform, GameObject, Vector2[], KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static void SortAngle(this Transform position, GameObject forward, Vector2[] targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Transform | position | The position to compare against. |
| GameObject | forward | The forward direction to compare with. |
| Vector2[] | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_Transform_GameObject_Vector3___KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle(Transform, GameObject, Vector3[], KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static void SortAngle(this Transform position, GameObject forward, Vector3[] targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Transform | position | The position to compare against. |
| GameObject | forward | The forward direction to compare with. |
| Vector3[] | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_Transform_GameObject___KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle(Transform, GameObject[], KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static void SortAngle(this Transform position, GameObject[] targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Transform | position | The position to compare against in the direction of this forward vector. |
| GameObject[] | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_Transform_System_Collections_Generic_IEnumerable_GameObject__KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle(Transform, IEnumerable&lt;GameObject&gt;, KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static GameObject[] SortAngle(this Transform position, IEnumerable<GameObject> targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Transform | position | The position to compare against in the direction of this forward vector. |
| System.Collections.Generic.IEnumerable&lt;GameObject&gt; | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

##### Returns

| Type | Description |
| --- | --- |
| GameObject[] |  |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_Transform_System_Collections_Generic_IEnumerable_Transform__KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle(Transform, IEnumerable&lt;Transform&gt;, KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static Transform[] SortAngle(this Transform position, IEnumerable<Transform> targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Transform | position | The position to compare against in the direction of this forward vector. |
| System.Collections.Generic.IEnumerable&lt;Transform&gt; | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

##### Returns

| Type | Description |
| --- | --- |
| Transform[] |  |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_Transform_System_Collections_Generic_IEnumerable_Vector2__KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle(Transform, IEnumerable&lt;Vector2&gt;, KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static Vector2[] SortAngle(this Transform position, IEnumerable<Vector2> targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Transform | position | The position to compare against in the direction of this forward vector. |
| System.Collections.Generic.IEnumerable&lt;Vector2&gt; | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

##### Returns

| Type | Description |
| --- | --- |
| Vector2[] |  |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_Transform_System_Collections_Generic_IEnumerable_Vector3__KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle(Transform, IEnumerable&lt;Vector3&gt;, KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static Vector3[] SortAngle(this Transform position, IEnumerable<Vector3> targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Transform | position | The position to compare against in the direction of this forward vector. |
| System.Collections.Generic.IEnumerable&lt;Vector3&gt; | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

##### Returns

| Type | Description |
| --- | --- |
| Vector3[] |  |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_Transform_System_Collections_Generic_List_GameObject__KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle(Transform, List&lt;GameObject&gt;, KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static void SortAngle(this Transform position, List<GameObject> targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Transform | position | The position to compare against in the direction of this forward vector. |
| System.Collections.Generic.List&lt;GameObject&gt; | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_Transform_System_Collections_Generic_List_Transform__KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle(Transform, List&lt;Transform&gt;, KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static void SortAngle(this Transform position, List<Transform> targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Transform | position | The position to compare against in the direction of this forward vector. |
| System.Collections.Generic.List&lt;Transform&gt; | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_Transform_System_Collections_Generic_List_Vector2__KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle(Transform, List&lt;Vector2&gt;, KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static void SortAngle(this Transform position, List<Vector2> targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Transform | position | The position to compare against in the direction of this forward vector. |
| System.Collections.Generic.List&lt;Vector2&gt; | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_Transform_System_Collections_Generic_List_Vector3__KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle(Transform, List&lt;Vector3&gt;, KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static void SortAngle(this Transform position, List<Vector3> targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Transform | position | The position to compare against in the direction of this forward vector. |
| System.Collections.Generic.List&lt;Vector3&gt; | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_Transform_Transform_GameObject___KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle(Transform, Transform, GameObject[], KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static void SortAngle(this Transform position, Transform forward, GameObject[] targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Transform | position | The position to compare against. |
| Transform | forward | The forward direction to compare with. |
| GameObject[] | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_Transform_Transform_System_Collections_Generic_IEnumerable_GameObject__KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle(Transform, Transform, IEnumerable&lt;GameObject&gt;, KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static GameObject[] SortAngle(this Transform position, Transform forward, IEnumerable<GameObject> targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Transform | position | The position to compare against. |
| Transform | forward | The forward direction to compare with. |
| System.Collections.Generic.IEnumerable&lt;GameObject&gt; | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

##### Returns

| Type | Description |
| --- | --- |
| GameObject[] |  |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_Transform_Transform_System_Collections_Generic_IEnumerable_Transform__KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle(Transform, Transform, IEnumerable&lt;Transform&gt;, KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static Transform[] SortAngle(this Transform position, Transform forward, IEnumerable<Transform> targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Transform | position | The position to compare against. |
| Transform | forward | The forward direction to compare with. |
| System.Collections.Generic.IEnumerable&lt;Transform&gt; | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

##### Returns

| Type | Description |
| --- | --- |
| Transform[] |  |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_Transform_Transform_System_Collections_Generic_IEnumerable_Vector2__KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle(Transform, Transform, IEnumerable&lt;Vector2&gt;, KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static Vector2[] SortAngle(this Transform position, Transform forward, IEnumerable<Vector2> targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Transform | position | The position to compare against. |
| Transform | forward | The forward direction to compare with. |
| System.Collections.Generic.IEnumerable&lt;Vector2&gt; | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

##### Returns

| Type | Description |
| --- | --- |
| Vector2[] |  |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_Transform_Transform_System_Collections_Generic_IEnumerable_Vector3__KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle(Transform, Transform, IEnumerable&lt;Vector3&gt;, KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static Vector3[] SortAngle(this Transform position, Transform forward, IEnumerable<Vector3> targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Transform | position | The position to compare against. |
| Transform | forward | The forward direction to compare with. |
| System.Collections.Generic.IEnumerable&lt;Vector3&gt; | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

##### Returns

| Type | Description |
| --- | --- |
| Vector3[] |  |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_Transform_Transform_System_Collections_Generic_List_GameObject__KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle(Transform, Transform, List&lt;GameObject&gt;, KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static void SortAngle(this Transform position, Transform forward, List<GameObject> targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Transform | position | The position to compare against. |
| Transform | forward | The forward direction to compare with. |
| System.Collections.Generic.List&lt;GameObject&gt; | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_Transform_Transform_System_Collections_Generic_List_Transform__KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle(Transform, Transform, List&lt;Transform&gt;, KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static void SortAngle(this Transform position, Transform forward, List<Transform> targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Transform | position | The position to compare against. |
| Transform | forward | The forward direction to compare with. |
| System.Collections.Generic.List&lt;Transform&gt; | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_Transform_Transform_System_Collections_Generic_List_Vector2__KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle(Transform, Transform, List&lt;Vector2&gt;, KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static void SortAngle(this Transform position, Transform forward, List<Vector2> targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Transform | position | The position to compare against. |
| Transform | forward | The forward direction to compare with. |
| System.Collections.Generic.List&lt;Vector2&gt; | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_Transform_Transform_System_Collections_Generic_List_Vector3__KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle(Transform, Transform, List&lt;Vector3&gt;, KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static void SortAngle(this Transform position, Transform forward, List<Vector3> targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Transform | position | The position to compare against. |
| Transform | forward | The forward direction to compare with. |
| System.Collections.Generic.List&lt;Vector3&gt; | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_Transform_Transform_Transform___KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle(Transform, Transform, Transform[], KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static void SortAngle(this Transform position, Transform forward, Transform[] targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Transform | position | The position to compare against. |
| Transform | forward | The forward direction to compare with. |
| Transform[] | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_Transform_Transform_Vector2___KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle(Transform, Transform, Vector2[], KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static void SortAngle(this Transform position, Transform forward, Vector2[] targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Transform | position | The position to compare against. |
| Transform | forward | The forward direction to compare with. |
| Vector2[] | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_Transform_Transform_Vector3___KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle(Transform, Transform, Vector3[], KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static void SortAngle(this Transform position, Transform forward, Vector3[] targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Transform | position | The position to compare against. |
| Transform | forward | The forward direction to compare with. |
| Vector3[] | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_Transform_Transform___KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle(Transform, Transform[], KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static void SortAngle(this Transform position, Transform[] targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Transform | position | The position to compare against in the direction of this forward vector. |
| Transform[] | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_Transform_Vector2_GameObject___KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle(Transform, Vector2, GameObject[], KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static void SortAngle(this Transform position, Vector2 forward, GameObject[] targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Transform | position | The position to compare against. |
| Vector2 | forward | The forward direction to compare with. |
| GameObject[] | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_Transform_Vector2_System_Collections_Generic_IEnumerable_GameObject__KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle(Transform, Vector2, IEnumerable&lt;GameObject&gt;, KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static GameObject[] SortAngle(this Transform position, Vector2 forward, IEnumerable<GameObject> targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Transform | position | The position to compare against. |
| Vector2 | forward | The forward direction to compare with. |
| System.Collections.Generic.IEnumerable&lt;GameObject&gt; | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

##### Returns

| Type | Description |
| --- | --- |
| GameObject[] |  |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_Transform_Vector2_System_Collections_Generic_IEnumerable_Transform__KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle(Transform, Vector2, IEnumerable&lt;Transform&gt;, KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static Transform[] SortAngle(this Transform position, Vector2 forward, IEnumerable<Transform> targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Transform | position | The position to compare against. |
| Vector2 | forward | The forward direction to compare with. |
| System.Collections.Generic.IEnumerable&lt;Transform&gt; | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

##### Returns

| Type | Description |
| --- | --- |
| Transform[] |  |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_Transform_Vector2_System_Collections_Generic_IEnumerable_Vector2__KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle(Transform, Vector2, IEnumerable&lt;Vector2&gt;, KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static Vector2[] SortAngle(this Transform position, Vector2 forward, IEnumerable<Vector2> targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Transform | position | The position to compare against. |
| Vector2 | forward | The forward direction to compare with. |
| System.Collections.Generic.IEnumerable&lt;Vector2&gt; | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

##### Returns

| Type | Description |
| --- | --- |
| Vector2[] |  |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_Transform_Vector2_System_Collections_Generic_IEnumerable_Vector3__KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle(Transform, Vector2, IEnumerable&lt;Vector3&gt;, KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static Vector3[] SortAngle(this Transform position, Vector2 forward, IEnumerable<Vector3> targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Transform | position | The position to compare against. |
| Vector2 | forward | The forward direction to compare with. |
| System.Collections.Generic.IEnumerable&lt;Vector3&gt; | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

##### Returns

| Type | Description |
| --- | --- |
| Vector3[] |  |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_Transform_Vector2_System_Collections_Generic_List_GameObject__KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle(Transform, Vector2, List&lt;GameObject&gt;, KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static void SortAngle(this Transform position, Vector2 forward, List<GameObject> targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Transform | position | The position to compare against. |
| Vector2 | forward | The forward direction to compare with. |
| System.Collections.Generic.List&lt;GameObject&gt; | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_Transform_Vector2_System_Collections_Generic_List_Transform__KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle(Transform, Vector2, List&lt;Transform&gt;, KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static void SortAngle(this Transform position, Vector2 forward, List<Transform> targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Transform | position | The position to compare against. |
| Vector2 | forward | The forward direction to compare with. |
| System.Collections.Generic.List&lt;Transform&gt; | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_Transform_Vector2_System_Collections_Generic_List_Vector2__KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle(Transform, Vector2, List&lt;Vector2&gt;, KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static void SortAngle(this Transform position, Vector2 forward, List<Vector2> targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Transform | position | The position to compare against. |
| Vector2 | forward | The forward direction to compare with. |
| System.Collections.Generic.List&lt;Vector2&gt; | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_Transform_Vector2_System_Collections_Generic_List_Vector3__KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle(Transform, Vector2, List&lt;Vector3&gt;, KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static void SortAngle(this Transform position, Vector2 forward, List<Vector3> targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Transform | position | The position to compare against. |
| Vector2 | forward | The forward direction to compare with. |
| System.Collections.Generic.List&lt;Vector3&gt; | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_Transform_Vector2_Transform___KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle(Transform, Vector2, Transform[], KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static void SortAngle(this Transform position, Vector2 forward, Transform[] targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Transform | position | The position to compare against. |
| Vector2 | forward | The forward direction to compare with. |
| Transform[] | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_Transform_Vector2_Vector2___KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle(Transform, Vector2, Vector2[], KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static void SortAngle(this Transform position, Vector2 forward, Vector2[] targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Transform | position | The position to compare against. |
| Vector2 | forward | The forward direction to compare with. |
| Vector2[] | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_Transform_Vector2_Vector3___KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle(Transform, Vector2, Vector3[], KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static void SortAngle(this Transform position, Vector2 forward, Vector3[] targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Transform | position | The position to compare against. |
| Vector2 | forward | The forward direction to compare with. |
| Vector3[] | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_Transform_Vector2___KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle(Transform, Vector2[], KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static void SortAngle(this Transform position, Vector2[] targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Transform | position | The position to compare against in the direction of this forward vector. |
| Vector2[] | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_Transform_Vector3_GameObject___KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle(Transform, Vector3, GameObject[], KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static void SortAngle(this Transform position, Vector3 forward, GameObject[] targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Transform | position | The position to compare against. |
| Vector3 | forward | The forward direction to compare with. |
| GameObject[] | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_Transform_Vector3_System_Collections_Generic_IEnumerable_GameObject__KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle(Transform, Vector3, IEnumerable&lt;GameObject&gt;, KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static GameObject[] SortAngle(this Transform position, Vector3 forward, IEnumerable<GameObject> targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Transform | position | The position to compare against. |
| Vector3 | forward | The forward direction to compare with. |
| System.Collections.Generic.IEnumerable&lt;GameObject&gt; | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

##### Returns

| Type | Description |
| --- | --- |
| GameObject[] |  |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_Transform_Vector3_System_Collections_Generic_IEnumerable_Transform__KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle(Transform, Vector3, IEnumerable&lt;Transform&gt;, KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static Transform[] SortAngle(this Transform position, Vector3 forward, IEnumerable<Transform> targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Transform | position | The position to compare against. |
| Vector3 | forward | The forward direction to compare with. |
| System.Collections.Generic.IEnumerable&lt;Transform&gt; | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

##### Returns

| Type | Description |
| --- | --- |
| Transform[] |  |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_Transform_Vector3_System_Collections_Generic_IEnumerable_Vector2__KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle(Transform, Vector3, IEnumerable&lt;Vector2&gt;, KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static Vector2[] SortAngle(this Transform position, Vector3 forward, IEnumerable<Vector2> targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Transform | position | The position to compare against. |
| Vector3 | forward | The forward direction to compare with. |
| System.Collections.Generic.IEnumerable&lt;Vector2&gt; | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

##### Returns

| Type | Description |
| --- | --- |
| Vector2[] |  |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_Transform_Vector3_System_Collections_Generic_IEnumerable_Vector3__KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle(Transform, Vector3, IEnumerable&lt;Vector3&gt;, KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static Vector3[] SortAngle(this Transform position, Vector3 forward, IEnumerable<Vector3> targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Transform | position | The position to compare against. |
| Vector3 | forward | The forward direction to compare with. |
| System.Collections.Generic.IEnumerable&lt;Vector3&gt; | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

##### Returns

| Type | Description |
| --- | --- |
| Vector3[] |  |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_Transform_Vector3_System_Collections_Generic_List_GameObject__KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle(Transform, Vector3, List&lt;GameObject&gt;, KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static void SortAngle(this Transform position, Vector3 forward, List<GameObject> targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Transform | position | The position to compare against. |
| Vector3 | forward | The forward direction to compare with. |
| System.Collections.Generic.List&lt;GameObject&gt; | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_Transform_Vector3_System_Collections_Generic_List_Transform__KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle(Transform, Vector3, List&lt;Transform&gt;, KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static void SortAngle(this Transform position, Vector3 forward, List<Transform> targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Transform | position | The position to compare against. |
| Vector3 | forward | The forward direction to compare with. |
| System.Collections.Generic.List&lt;Transform&gt; | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_Transform_Vector3_System_Collections_Generic_List_Vector2__KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle(Transform, Vector3, List&lt;Vector2&gt;, KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static void SortAngle(this Transform position, Vector3 forward, List<Vector2> targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Transform | position | The position to compare against. |
| Vector3 | forward | The forward direction to compare with. |
| System.Collections.Generic.List&lt;Vector2&gt; | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_Transform_Vector3_System_Collections_Generic_List_Vector3__KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle(Transform, Vector3, List&lt;Vector3&gt;, KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static void SortAngle(this Transform position, Vector3 forward, List<Vector3> targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Transform | position | The position to compare against. |
| Vector3 | forward | The forward direction to compare with. |
| System.Collections.Generic.List&lt;Vector3&gt; | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_Transform_Vector3_Transform___KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle(Transform, Vector3, Transform[], KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static void SortAngle(this Transform position, Vector3 forward, Transform[] targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Transform | position | The position to compare against. |
| Vector3 | forward | The forward direction to compare with. |
| Transform[] | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_Transform_Vector3_Vector2___KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle(Transform, Vector3, Vector2[], KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static void SortAngle(this Transform position, Vector3 forward, Vector2[] targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Transform | position | The position to compare against. |
| Vector3 | forward | The forward direction to compare with. |
| Vector2[] | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_Transform_Vector3_Vector3___KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle(Transform, Vector3, Vector3[], KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static void SortAngle(this Transform position, Vector3 forward, Vector3[] targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Transform | position | The position to compare against. |
| Vector3 | forward | The forward direction to compare with. |
| Vector3[] | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_Transform_Vector3___KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle(Transform, Vector3[], KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static void SortAngle(this Transform position, Vector3[] targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Transform | position | The position to compare against in the direction of this forward vector. |
| Vector3[] | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_Vector2_Component_GameObject___KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle(Vector2, Component, GameObject[], KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static void SortAngle(this Vector2 position, Component forward, GameObject[] targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector2 | position | The position to compare against. |
| Component | forward | The forward direction to compare with. |
| GameObject[] | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_Vector2_Component_System_Collections_Generic_IEnumerable_GameObject__KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle(Vector2, Component, IEnumerable&lt;GameObject&gt;, KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static GameObject[] SortAngle(this Vector2 position, Component forward, IEnumerable<GameObject> targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector2 | position | The position to compare against. |
| Component | forward | The forward direction to compare with. |
| System.Collections.Generic.IEnumerable&lt;GameObject&gt; | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

##### Returns

| Type | Description |
| --- | --- |
| GameObject[] |  |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_Vector2_Component_System_Collections_Generic_IEnumerable_Transform__KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle(Vector2, Component, IEnumerable&lt;Transform&gt;, KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static Transform[] SortAngle(this Vector2 position, Component forward, IEnumerable<Transform> targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector2 | position | The position to compare against. |
| Component | forward | The forward direction to compare with. |
| System.Collections.Generic.IEnumerable&lt;Transform&gt; | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

##### Returns

| Type | Description |
| --- | --- |
| Transform[] |  |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_Vector2_Component_System_Collections_Generic_IEnumerable_Vector2__KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle(Vector2, Component, IEnumerable&lt;Vector2&gt;, KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static Vector2[] SortAngle(this Vector2 position, Component forward, IEnumerable<Vector2> targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector2 | position | The position to compare against. |
| Component | forward | The forward direction to compare with. |
| System.Collections.Generic.IEnumerable&lt;Vector2&gt; | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

##### Returns

| Type | Description |
| --- | --- |
| Vector2[] |  |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_Vector2_Component_System_Collections_Generic_IEnumerable_Vector3__KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle(Vector2, Component, IEnumerable&lt;Vector3&gt;, KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static Vector3[] SortAngle(this Vector2 position, Component forward, IEnumerable<Vector3> targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector2 | position | The position to compare against. |
| Component | forward | The forward direction to compare with. |
| System.Collections.Generic.IEnumerable&lt;Vector3&gt; | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

##### Returns

| Type | Description |
| --- | --- |
| Vector3[] |  |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_Vector2_Component_System_Collections_Generic_List_GameObject__KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle(Vector2, Component, List&lt;GameObject&gt;, KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static void SortAngle(this Vector2 position, Component forward, List<GameObject> targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector2 | position | The position to compare against. |
| Component | forward | The forward direction to compare with. |
| System.Collections.Generic.List&lt;GameObject&gt; | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_Vector2_Component_System_Collections_Generic_List_Transform__KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle(Vector2, Component, List&lt;Transform&gt;, KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static void SortAngle(this Vector2 position, Component forward, List<Transform> targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector2 | position | The position to compare against. |
| Component | forward | The forward direction to compare with. |
| System.Collections.Generic.List&lt;Transform&gt; | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_Vector2_Component_System_Collections_Generic_List_Vector2__KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle(Vector2, Component, List&lt;Vector2&gt;, KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static void SortAngle(this Vector2 position, Component forward, List<Vector2> targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector2 | position | The position to compare against. |
| Component | forward | The forward direction to compare with. |
| System.Collections.Generic.List&lt;Vector2&gt; | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_Vector2_Component_System_Collections_Generic_List_Vector3__KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle(Vector2, Component, List&lt;Vector3&gt;, KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static void SortAngle(this Vector2 position, Component forward, List<Vector3> targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector2 | position | The position to compare against. |
| Component | forward | The forward direction to compare with. |
| System.Collections.Generic.List&lt;Vector3&gt; | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_Vector2_Component_Transform___KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle(Vector2, Component, Transform[], KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static void SortAngle(this Vector2 position, Component forward, Transform[] targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector2 | position | The position to compare against. |
| Component | forward | The forward direction to compare with. |
| Transform[] | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_Vector2_Component_Vector2___KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle(Vector2, Component, Vector2[], KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static void SortAngle(this Vector2 position, Component forward, Vector2[] targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector2 | position | The position to compare against. |
| Component | forward | The forward direction to compare with. |
| Vector2[] | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_Vector2_Component_Vector3___KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle(Vector2, Component, Vector3[], KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static void SortAngle(this Vector2 position, Component forward, Vector3[] targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector2 | position | The position to compare against. |
| Component | forward | The forward direction to compare with. |
| Vector3[] | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_Vector2_GameObject_GameObject___KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle(Vector2, GameObject, GameObject[], KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static void SortAngle(this Vector2 position, GameObject forward, GameObject[] targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector2 | position | The position to compare against. |
| GameObject | forward | The forward direction to compare with. |
| GameObject[] | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_Vector2_GameObject_System_Collections_Generic_IEnumerable_GameObject__KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle(Vector2, GameObject, IEnumerable&lt;GameObject&gt;, KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static GameObject[] SortAngle(this Vector2 position, GameObject forward, IEnumerable<GameObject> targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector2 | position | The position to compare against. |
| GameObject | forward | The forward direction to compare with. |
| System.Collections.Generic.IEnumerable&lt;GameObject&gt; | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

##### Returns

| Type | Description |
| --- | --- |
| GameObject[] |  |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_Vector2_GameObject_System_Collections_Generic_IEnumerable_Transform__KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle(Vector2, GameObject, IEnumerable&lt;Transform&gt;, KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static Transform[] SortAngle(this Vector2 position, GameObject forward, IEnumerable<Transform> targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector2 | position | The position to compare against. |
| GameObject | forward | The forward direction to compare with. |
| System.Collections.Generic.IEnumerable&lt;Transform&gt; | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

##### Returns

| Type | Description |
| --- | --- |
| Transform[] |  |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_Vector2_GameObject_System_Collections_Generic_IEnumerable_Vector2__KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle(Vector2, GameObject, IEnumerable&lt;Vector2&gt;, KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static Vector2[] SortAngle(this Vector2 position, GameObject forward, IEnumerable<Vector2> targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector2 | position | The position to compare against. |
| GameObject | forward | The forward direction to compare with. |
| System.Collections.Generic.IEnumerable&lt;Vector2&gt; | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

##### Returns

| Type | Description |
| --- | --- |
| Vector2[] |  |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_Vector2_GameObject_System_Collections_Generic_IEnumerable_Vector3__KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle(Vector2, GameObject, IEnumerable&lt;Vector3&gt;, KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static Vector3[] SortAngle(this Vector2 position, GameObject forward, IEnumerable<Vector3> targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector2 | position | The position to compare against. |
| GameObject | forward | The forward direction to compare with. |
| System.Collections.Generic.IEnumerable&lt;Vector3&gt; | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

##### Returns

| Type | Description |
| --- | --- |
| Vector3[] |  |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_Vector2_GameObject_System_Collections_Generic_List_GameObject__KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle(Vector2, GameObject, List&lt;GameObject&gt;, KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static void SortAngle(this Vector2 position, GameObject forward, List<GameObject> targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector2 | position | The position to compare against. |
| GameObject | forward | The forward direction to compare with. |
| System.Collections.Generic.List&lt;GameObject&gt; | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_Vector2_GameObject_System_Collections_Generic_List_Transform__KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle(Vector2, GameObject, List&lt;Transform&gt;, KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static void SortAngle(this Vector2 position, GameObject forward, List<Transform> targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector2 | position | The position to compare against. |
| GameObject | forward | The forward direction to compare with. |
| System.Collections.Generic.List&lt;Transform&gt; | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_Vector2_GameObject_System_Collections_Generic_List_Vector2__KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle(Vector2, GameObject, List&lt;Vector2&gt;, KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static void SortAngle(this Vector2 position, GameObject forward, List<Vector2> targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector2 | position | The position to compare against. |
| GameObject | forward | The forward direction to compare with. |
| System.Collections.Generic.List&lt;Vector2&gt; | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_Vector2_GameObject_System_Collections_Generic_List_Vector3__KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle(Vector2, GameObject, List&lt;Vector3&gt;, KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static void SortAngle(this Vector2 position, GameObject forward, List<Vector3> targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector2 | position | The position to compare against. |
| GameObject | forward | The forward direction to compare with. |
| System.Collections.Generic.List&lt;Vector3&gt; | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_Vector2_GameObject_Transform___KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle(Vector2, GameObject, Transform[], KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static void SortAngle(this Vector2 position, GameObject forward, Transform[] targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector2 | position | The position to compare against. |
| GameObject | forward | The forward direction to compare with. |
| Transform[] | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_Vector2_GameObject_Vector2___KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle(Vector2, GameObject, Vector2[], KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static void SortAngle(this Vector2 position, GameObject forward, Vector2[] targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector2 | position | The position to compare against. |
| GameObject | forward | The forward direction to compare with. |
| Vector2[] | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_Vector2_GameObject_Vector3___KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle(Vector2, GameObject, Vector3[], KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static void SortAngle(this Vector2 position, GameObject forward, Vector3[] targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector2 | position | The position to compare against. |
| GameObject | forward | The forward direction to compare with. |
| Vector3[] | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_Vector2_Transform_GameObject___KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle(Vector2, Transform, GameObject[], KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static void SortAngle(this Vector2 position, Transform forward, GameObject[] targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector2 | position | The position to compare against. |
| Transform | forward | The forward direction to compare with. |
| GameObject[] | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_Vector2_Transform_System_Collections_Generic_IEnumerable_GameObject__KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle(Vector2, Transform, IEnumerable&lt;GameObject&gt;, KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static GameObject[] SortAngle(this Vector2 position, Transform forward, IEnumerable<GameObject> targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector2 | position | The position to compare against. |
| Transform | forward | The forward direction to compare with. |
| System.Collections.Generic.IEnumerable&lt;GameObject&gt; | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

##### Returns

| Type | Description |
| --- | --- |
| GameObject[] |  |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_Vector2_Transform_System_Collections_Generic_IEnumerable_Transform__KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle(Vector2, Transform, IEnumerable&lt;Transform&gt;, KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static Transform[] SortAngle(this Vector2 position, Transform forward, IEnumerable<Transform> targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector2 | position | The position to compare against. |
| Transform | forward | The forward direction to compare with. |
| System.Collections.Generic.IEnumerable&lt;Transform&gt; | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

##### Returns

| Type | Description |
| --- | --- |
| Transform[] |  |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_Vector2_Transform_System_Collections_Generic_IEnumerable_Vector2__KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle(Vector2, Transform, IEnumerable&lt;Vector2&gt;, KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static Vector2[] SortAngle(this Vector2 position, Transform forward, IEnumerable<Vector2> targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector2 | position | The position to compare against. |
| Transform | forward | The forward direction to compare with. |
| System.Collections.Generic.IEnumerable&lt;Vector2&gt; | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

##### Returns

| Type | Description |
| --- | --- |
| Vector2[] |  |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_Vector2_Transform_System_Collections_Generic_IEnumerable_Vector3__KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle(Vector2, Transform, IEnumerable&lt;Vector3&gt;, KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static Vector3[] SortAngle(this Vector2 position, Transform forward, IEnumerable<Vector3> targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector2 | position | The position to compare against. |
| Transform | forward | The forward direction to compare with. |
| System.Collections.Generic.IEnumerable&lt;Vector3&gt; | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

##### Returns

| Type | Description |
| --- | --- |
| Vector3[] |  |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_Vector2_Transform_System_Collections_Generic_List_GameObject__KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle(Vector2, Transform, List&lt;GameObject&gt;, KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static void SortAngle(this Vector2 position, Transform forward, List<GameObject> targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector2 | position | The position to compare against. |
| Transform | forward | The forward direction to compare with. |
| System.Collections.Generic.List&lt;GameObject&gt; | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_Vector2_Transform_System_Collections_Generic_List_Transform__KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle(Vector2, Transform, List&lt;Transform&gt;, KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static void SortAngle(this Vector2 position, Transform forward, List<Transform> targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector2 | position | The position to compare against. |
| Transform | forward | The forward direction to compare with. |
| System.Collections.Generic.List&lt;Transform&gt; | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_Vector2_Transform_System_Collections_Generic_List_Vector2__KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle(Vector2, Transform, List&lt;Vector2&gt;, KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static void SortAngle(this Vector2 position, Transform forward, List<Vector2> targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector2 | position | The position to compare against. |
| Transform | forward | The forward direction to compare with. |
| System.Collections.Generic.List&lt;Vector2&gt; | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_Vector2_Transform_System_Collections_Generic_List_Vector3__KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle(Vector2, Transform, List&lt;Vector3&gt;, KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static void SortAngle(this Vector2 position, Transform forward, List<Vector3> targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector2 | position | The position to compare against. |
| Transform | forward | The forward direction to compare with. |
| System.Collections.Generic.List&lt;Vector3&gt; | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_Vector2_Transform_Transform___KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle(Vector2, Transform, Transform[], KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static void SortAngle(this Vector2 position, Transform forward, Transform[] targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector2 | position | The position to compare against. |
| Transform | forward | The forward direction to compare with. |
| Transform[] | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_Vector2_Transform_Vector2___KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle(Vector2, Transform, Vector2[], KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static void SortAngle(this Vector2 position, Transform forward, Vector2[] targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector2 | position | The position to compare against. |
| Transform | forward | The forward direction to compare with. |
| Vector2[] | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_Vector2_Transform_Vector3___KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle(Vector2, Transform, Vector3[], KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static void SortAngle(this Vector2 position, Transform forward, Vector3[] targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector2 | position | The position to compare against. |
| Transform | forward | The forward direction to compare with. |
| Vector3[] | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_Vector2_Vector2_GameObject___KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle(Vector2, Vector2, GameObject[], KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static void SortAngle(this Vector2 position, Vector2 forward, GameObject[] targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector2 | position | The position to compare against. |
| Vector2 | forward | The forward direction to compare with. |
| GameObject[] | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_Vector2_Vector2_System_Collections_Generic_IEnumerable_GameObject__KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle(Vector2, Vector2, IEnumerable&lt;GameObject&gt;, KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static GameObject[] SortAngle(this Vector2 position, Vector2 forward, IEnumerable<GameObject> targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector2 | position | The position to compare against. |
| Vector2 | forward | The forward direction to compare with. |
| System.Collections.Generic.IEnumerable&lt;GameObject&gt; | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

##### Returns

| Type | Description |
| --- | --- |
| GameObject[] |  |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_Vector2_Vector2_System_Collections_Generic_IEnumerable_Transform__KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle(Vector2, Vector2, IEnumerable&lt;Transform&gt;, KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static Transform[] SortAngle(this Vector2 position, Vector2 forward, IEnumerable<Transform> targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector2 | position | The position to compare against. |
| Vector2 | forward | The forward direction to compare with. |
| System.Collections.Generic.IEnumerable&lt;Transform&gt; | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

##### Returns

| Type | Description |
| --- | --- |
| Transform[] |  |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_Vector2_Vector2_System_Collections_Generic_IEnumerable_Vector2__KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle(Vector2, Vector2, IEnumerable&lt;Vector2&gt;, KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static Vector2[] SortAngle(this Vector2 position, Vector2 forward, IEnumerable<Vector2> targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector2 | position | The position to compare against. |
| Vector2 | forward | The forward direction to compare with. |
| System.Collections.Generic.IEnumerable&lt;Vector2&gt; | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

##### Returns

| Type | Description |
| --- | --- |
| Vector2[] |  |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_Vector2_Vector2_System_Collections_Generic_IEnumerable_Vector3__KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle(Vector2, Vector2, IEnumerable&lt;Vector3&gt;, KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static Vector3[] SortAngle(this Vector2 position, Vector2 forward, IEnumerable<Vector3> targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector2 | position | The position to compare against. |
| Vector2 | forward | The forward direction to compare with. |
| System.Collections.Generic.IEnumerable&lt;Vector3&gt; | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

##### Returns

| Type | Description |
| --- | --- |
| Vector3[] |  |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_Vector2_Vector2_System_Collections_Generic_List_GameObject__KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle(Vector2, Vector2, List&lt;GameObject&gt;, KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static void SortAngle(this Vector2 position, Vector2 forward, List<GameObject> targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector2 | position | The position to compare against. |
| Vector2 | forward | The forward direction to compare with. |
| System.Collections.Generic.List&lt;GameObject&gt; | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_Vector2_Vector2_System_Collections_Generic_List_Transform__KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle(Vector2, Vector2, List&lt;Transform&gt;, KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static void SortAngle(this Vector2 position, Vector2 forward, List<Transform> targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector2 | position | The position to compare against. |
| Vector2 | forward | The forward direction to compare with. |
| System.Collections.Generic.List&lt;Transform&gt; | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_Vector2_Vector2_System_Collections_Generic_List_Vector2__KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle(Vector2, Vector2, List&lt;Vector2&gt;, KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static void SortAngle(this Vector2 position, Vector2 forward, List<Vector2> targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector2 | position | The position to compare against. |
| Vector2 | forward | The forward direction to compare with. |
| System.Collections.Generic.List&lt;Vector2&gt; | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_Vector2_Vector2_System_Collections_Generic_List_Vector3__KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle(Vector2, Vector2, List&lt;Vector3&gt;, KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static void SortAngle(this Vector2 position, Vector2 forward, List<Vector3> targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector2 | position | The position to compare against. |
| Vector2 | forward | The forward direction to compare with. |
| System.Collections.Generic.List&lt;Vector3&gt; | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_Vector2_Vector2_Transform___KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle(Vector2, Vector2, Transform[], KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static void SortAngle(this Vector2 position, Vector2 forward, Transform[] targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector2 | position | The position to compare against. |
| Vector2 | forward | The forward direction to compare with. |
| Transform[] | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_Vector2_Vector2_Vector2___KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle(Vector2, Vector2, Vector2[], KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static void SortAngle(this Vector2 position, Vector2 forward, Vector2[] targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector2 | position | The position to compare against. |
| Vector2 | forward | The forward direction to compare with. |
| Vector2[] | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_Vector2_Vector2_Vector3___KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle(Vector2, Vector2, Vector3[], KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static void SortAngle(this Vector2 position, Vector2 forward, Vector3[] targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector2 | position | The position to compare against. |
| Vector2 | forward | The forward direction to compare with. |
| Vector3[] | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_Vector2_Vector3_GameObject___KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle(Vector2, Vector3, GameObject[], KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static void SortAngle(this Vector2 position, Vector3 forward, GameObject[] targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector2 | position | The position to compare against. |
| Vector3 | forward | The forward direction to compare with. |
| GameObject[] | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_Vector2_Vector3_System_Collections_Generic_IEnumerable_GameObject__KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle(Vector2, Vector3, IEnumerable&lt;GameObject&gt;, KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static GameObject[] SortAngle(this Vector2 position, Vector3 forward, IEnumerable<GameObject> targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector2 | position | The position to compare against. |
| Vector3 | forward | The forward direction to compare with. |
| System.Collections.Generic.IEnumerable&lt;GameObject&gt; | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

##### Returns

| Type | Description |
| --- | --- |
| GameObject[] |  |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_Vector2_Vector3_System_Collections_Generic_IEnumerable_Transform__KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle(Vector2, Vector3, IEnumerable&lt;Transform&gt;, KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static Transform[] SortAngle(this Vector2 position, Vector3 forward, IEnumerable<Transform> targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector2 | position | The position to compare against. |
| Vector3 | forward | The forward direction to compare with. |
| System.Collections.Generic.IEnumerable&lt;Transform&gt; | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

##### Returns

| Type | Description |
| --- | --- |
| Transform[] |  |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_Vector2_Vector3_System_Collections_Generic_IEnumerable_Vector2__KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle(Vector2, Vector3, IEnumerable&lt;Vector2&gt;, KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static Vector2[] SortAngle(this Vector2 position, Vector3 forward, IEnumerable<Vector2> targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector2 | position | The position to compare against. |
| Vector3 | forward | The forward direction to compare with. |
| System.Collections.Generic.IEnumerable&lt;Vector2&gt; | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

##### Returns

| Type | Description |
| --- | --- |
| Vector2[] |  |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_Vector2_Vector3_System_Collections_Generic_IEnumerable_Vector3__KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle(Vector2, Vector3, IEnumerable&lt;Vector3&gt;, KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static Vector3[] SortAngle(this Vector2 position, Vector3 forward, IEnumerable<Vector3> targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector2 | position | The position to compare against. |
| Vector3 | forward | The forward direction to compare with. |
| System.Collections.Generic.IEnumerable&lt;Vector3&gt; | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

##### Returns

| Type | Description |
| --- | --- |
| Vector3[] |  |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_Vector2_Vector3_System_Collections_Generic_List_GameObject__KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle(Vector2, Vector3, List&lt;GameObject&gt;, KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static void SortAngle(this Vector2 position, Vector3 forward, List<GameObject> targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector2 | position | The position to compare against. |
| Vector3 | forward | The forward direction to compare with. |
| System.Collections.Generic.List&lt;GameObject&gt; | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_Vector2_Vector3_System_Collections_Generic_List_Transform__KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle(Vector2, Vector3, List&lt;Transform&gt;, KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static void SortAngle(this Vector2 position, Vector3 forward, List<Transform> targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector2 | position | The position to compare against. |
| Vector3 | forward | The forward direction to compare with. |
| System.Collections.Generic.List&lt;Transform&gt; | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_Vector2_Vector3_System_Collections_Generic_List_Vector2__KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle(Vector2, Vector3, List&lt;Vector2&gt;, KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static void SortAngle(this Vector2 position, Vector3 forward, List<Vector2> targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector2 | position | The position to compare against. |
| Vector3 | forward | The forward direction to compare with. |
| System.Collections.Generic.List&lt;Vector2&gt; | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_Vector2_Vector3_System_Collections_Generic_List_Vector3__KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle(Vector2, Vector3, List&lt;Vector3&gt;, KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static void SortAngle(this Vector2 position, Vector3 forward, List<Vector3> targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector2 | position | The position to compare against. |
| Vector3 | forward | The forward direction to compare with. |
| System.Collections.Generic.List&lt;Vector3&gt; | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_Vector2_Vector3_Transform___KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle(Vector2, Vector3, Transform[], KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static void SortAngle(this Vector2 position, Vector3 forward, Transform[] targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector2 | position | The position to compare against. |
| Vector3 | forward | The forward direction to compare with. |
| Transform[] | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_Vector2_Vector3_Vector2___KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle(Vector2, Vector3, Vector2[], KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static void SortAngle(this Vector2 position, Vector3 forward, Vector2[] targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector2 | position | The position to compare against. |
| Vector3 | forward | The forward direction to compare with. |
| Vector2[] | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_Vector2_Vector3_Vector3___KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle(Vector2, Vector3, Vector3[], KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static void SortAngle(this Vector2 position, Vector3 forward, Vector3[] targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector2 | position | The position to compare against. |
| Vector3 | forward | The forward direction to compare with. |
| Vector3[] | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_Vector3_Component_GameObject___KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle(Vector3, Component, GameObject[], KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static void SortAngle(this Vector3 position, Component forward, GameObject[] targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector3 | position | The position to compare against. |
| Component | forward | The forward direction to compare with. |
| GameObject[] | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_Vector3_Component_System_Collections_Generic_IEnumerable_GameObject__KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle(Vector3, Component, IEnumerable&lt;GameObject&gt;, KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static GameObject[] SortAngle(this Vector3 position, Component forward, IEnumerable<GameObject> targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector3 | position | The position to compare against. |
| Component | forward | The forward direction to compare with. |
| System.Collections.Generic.IEnumerable&lt;GameObject&gt; | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

##### Returns

| Type | Description |
| --- | --- |
| GameObject[] |  |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_Vector3_Component_System_Collections_Generic_IEnumerable_Transform__KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle(Vector3, Component, IEnumerable&lt;Transform&gt;, KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static Transform[] SortAngle(this Vector3 position, Component forward, IEnumerable<Transform> targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector3 | position | The position to compare against. |
| Component | forward | The forward direction to compare with. |
| System.Collections.Generic.IEnumerable&lt;Transform&gt; | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

##### Returns

| Type | Description |
| --- | --- |
| Transform[] |  |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_Vector3_Component_System_Collections_Generic_IEnumerable_Vector2__KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle(Vector3, Component, IEnumerable&lt;Vector2&gt;, KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static Vector2[] SortAngle(this Vector3 position, Component forward, IEnumerable<Vector2> targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector3 | position | The position to compare against. |
| Component | forward | The forward direction to compare with. |
| System.Collections.Generic.IEnumerable&lt;Vector2&gt; | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

##### Returns

| Type | Description |
| --- | --- |
| Vector2[] |  |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_Vector3_Component_System_Collections_Generic_IEnumerable_Vector3__KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle(Vector3, Component, IEnumerable&lt;Vector3&gt;, KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static Vector3[] SortAngle(this Vector3 position, Component forward, IEnumerable<Vector3> targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector3 | position | The position to compare against. |
| Component | forward | The forward direction to compare with. |
| System.Collections.Generic.IEnumerable&lt;Vector3&gt; | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

##### Returns

| Type | Description |
| --- | --- |
| Vector3[] |  |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_Vector3_Component_System_Collections_Generic_List_GameObject__KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle(Vector3, Component, List&lt;GameObject&gt;, KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static void SortAngle(this Vector3 position, Component forward, List<GameObject> targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector3 | position | The position to compare against. |
| Component | forward | The forward direction to compare with. |
| System.Collections.Generic.List&lt;GameObject&gt; | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_Vector3_Component_System_Collections_Generic_List_Transform__KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle(Vector3, Component, List&lt;Transform&gt;, KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static void SortAngle(this Vector3 position, Component forward, List<Transform> targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector3 | position | The position to compare against. |
| Component | forward | The forward direction to compare with. |
| System.Collections.Generic.List&lt;Transform&gt; | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_Vector3_Component_System_Collections_Generic_List_Vector2__KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle(Vector3, Component, List&lt;Vector2&gt;, KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static void SortAngle(this Vector3 position, Component forward, List<Vector2> targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector3 | position | The position to compare against. |
| Component | forward | The forward direction to compare with. |
| System.Collections.Generic.List&lt;Vector2&gt; | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_Vector3_Component_System_Collections_Generic_List_Vector3__KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle(Vector3, Component, List&lt;Vector3&gt;, KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static void SortAngle(this Vector3 position, Component forward, List<Vector3> targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector3 | position | The position to compare against. |
| Component | forward | The forward direction to compare with. |
| System.Collections.Generic.List&lt;Vector3&gt; | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_Vector3_Component_Transform___KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle(Vector3, Component, Transform[], KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static void SortAngle(this Vector3 position, Component forward, Transform[] targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector3 | position | The position to compare against. |
| Component | forward | The forward direction to compare with. |
| Transform[] | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_Vector3_Component_Vector2___KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle(Vector3, Component, Vector2[], KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static void SortAngle(this Vector3 position, Component forward, Vector2[] targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector3 | position | The position to compare against. |
| Component | forward | The forward direction to compare with. |
| Vector2[] | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_Vector3_Component_Vector3___KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle(Vector3, Component, Vector3[], KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static void SortAngle(this Vector3 position, Component forward, Vector3[] targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector3 | position | The position to compare against. |
| Component | forward | The forward direction to compare with. |
| Vector3[] | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_Vector3_GameObject_GameObject___KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle(Vector3, GameObject, GameObject[], KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static void SortAngle(this Vector3 position, GameObject forward, GameObject[] targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector3 | position | The position to compare against. |
| GameObject | forward | The forward direction to compare with. |
| GameObject[] | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_Vector3_GameObject_System_Collections_Generic_IEnumerable_GameObject__KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle(Vector3, GameObject, IEnumerable&lt;GameObject&gt;, KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static GameObject[] SortAngle(this Vector3 position, GameObject forward, IEnumerable<GameObject> targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector3 | position | The position to compare against. |
| GameObject | forward | The forward direction to compare with. |
| System.Collections.Generic.IEnumerable&lt;GameObject&gt; | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

##### Returns

| Type | Description |
| --- | --- |
| GameObject[] |  |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_Vector3_GameObject_System_Collections_Generic_IEnumerable_Transform__KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle(Vector3, GameObject, IEnumerable&lt;Transform&gt;, KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static Transform[] SortAngle(this Vector3 position, GameObject forward, IEnumerable<Transform> targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector3 | position | The position to compare against. |
| GameObject | forward | The forward direction to compare with. |
| System.Collections.Generic.IEnumerable&lt;Transform&gt; | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

##### Returns

| Type | Description |
| --- | --- |
| Transform[] |  |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_Vector3_GameObject_System_Collections_Generic_IEnumerable_Vector2__KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle(Vector3, GameObject, IEnumerable&lt;Vector2&gt;, KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static Vector2[] SortAngle(this Vector3 position, GameObject forward, IEnumerable<Vector2> targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector3 | position | The position to compare against. |
| GameObject | forward | The forward direction to compare with. |
| System.Collections.Generic.IEnumerable&lt;Vector2&gt; | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

##### Returns

| Type | Description |
| --- | --- |
| Vector2[] |  |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_Vector3_GameObject_System_Collections_Generic_IEnumerable_Vector3__KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle(Vector3, GameObject, IEnumerable&lt;Vector3&gt;, KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static Vector3[] SortAngle(this Vector3 position, GameObject forward, IEnumerable<Vector3> targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector3 | position | The position to compare against. |
| GameObject | forward | The forward direction to compare with. |
| System.Collections.Generic.IEnumerable&lt;Vector3&gt; | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

##### Returns

| Type | Description |
| --- | --- |
| Vector3[] |  |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_Vector3_GameObject_System_Collections_Generic_List_GameObject__KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle(Vector3, GameObject, List&lt;GameObject&gt;, KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static void SortAngle(this Vector3 position, GameObject forward, List<GameObject> targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector3 | position | The position to compare against. |
| GameObject | forward | The forward direction to compare with. |
| System.Collections.Generic.List&lt;GameObject&gt; | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_Vector3_GameObject_System_Collections_Generic_List_Transform__KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle(Vector3, GameObject, List&lt;Transform&gt;, KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static void SortAngle(this Vector3 position, GameObject forward, List<Transform> targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector3 | position | The position to compare against. |
| GameObject | forward | The forward direction to compare with. |
| System.Collections.Generic.List&lt;Transform&gt; | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_Vector3_GameObject_System_Collections_Generic_List_Vector2__KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle(Vector3, GameObject, List&lt;Vector2&gt;, KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static void SortAngle(this Vector3 position, GameObject forward, List<Vector2> targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector3 | position | The position to compare against. |
| GameObject | forward | The forward direction to compare with. |
| System.Collections.Generic.List&lt;Vector2&gt; | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_Vector3_GameObject_System_Collections_Generic_List_Vector3__KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle(Vector3, GameObject, List&lt;Vector3&gt;, KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static void SortAngle(this Vector3 position, GameObject forward, List<Vector3> targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector3 | position | The position to compare against. |
| GameObject | forward | The forward direction to compare with. |
| System.Collections.Generic.List&lt;Vector3&gt; | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_Vector3_GameObject_Transform___KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle(Vector3, GameObject, Transform[], KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static void SortAngle(this Vector3 position, GameObject forward, Transform[] targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector3 | position | The position to compare against. |
| GameObject | forward | The forward direction to compare with. |
| Transform[] | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_Vector3_GameObject_Vector2___KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle(Vector3, GameObject, Vector2[], KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static void SortAngle(this Vector3 position, GameObject forward, Vector2[] targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector3 | position | The position to compare against. |
| GameObject | forward | The forward direction to compare with. |
| Vector2[] | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_Vector3_GameObject_Vector3___KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle(Vector3, GameObject, Vector3[], KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static void SortAngle(this Vector3 position, GameObject forward, Vector3[] targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector3 | position | The position to compare against. |
| GameObject | forward | The forward direction to compare with. |
| Vector3[] | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_Vector3_Transform_GameObject___KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle(Vector3, Transform, GameObject[], KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static void SortAngle(this Vector3 position, Transform forward, GameObject[] targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector3 | position | The position to compare against. |
| Transform | forward | The forward direction to compare with. |
| GameObject[] | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_Vector3_Transform_System_Collections_Generic_IEnumerable_GameObject__KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle(Vector3, Transform, IEnumerable&lt;GameObject&gt;, KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static GameObject[] SortAngle(this Vector3 position, Transform forward, IEnumerable<GameObject> targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector3 | position | The position to compare against. |
| Transform | forward | The forward direction to compare with. |
| System.Collections.Generic.IEnumerable&lt;GameObject&gt; | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

##### Returns

| Type | Description |
| --- | --- |
| GameObject[] |  |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_Vector3_Transform_System_Collections_Generic_IEnumerable_Transform__KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle(Vector3, Transform, IEnumerable&lt;Transform&gt;, KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static Transform[] SortAngle(this Vector3 position, Transform forward, IEnumerable<Transform> targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector3 | position | The position to compare against. |
| Transform | forward | The forward direction to compare with. |
| System.Collections.Generic.IEnumerable&lt;Transform&gt; | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

##### Returns

| Type | Description |
| --- | --- |
| Transform[] |  |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_Vector3_Transform_System_Collections_Generic_IEnumerable_Vector2__KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle(Vector3, Transform, IEnumerable&lt;Vector2&gt;, KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static Vector2[] SortAngle(this Vector3 position, Transform forward, IEnumerable<Vector2> targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector3 | position | The position to compare against. |
| Transform | forward | The forward direction to compare with. |
| System.Collections.Generic.IEnumerable&lt;Vector2&gt; | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

##### Returns

| Type | Description |
| --- | --- |
| Vector2[] |  |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_Vector3_Transform_System_Collections_Generic_IEnumerable_Vector3__KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle(Vector3, Transform, IEnumerable&lt;Vector3&gt;, KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static Vector3[] SortAngle(this Vector3 position, Transform forward, IEnumerable<Vector3> targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector3 | position | The position to compare against. |
| Transform | forward | The forward direction to compare with. |
| System.Collections.Generic.IEnumerable&lt;Vector3&gt; | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

##### Returns

| Type | Description |
| --- | --- |
| Vector3[] |  |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_Vector3_Transform_System_Collections_Generic_List_GameObject__KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle(Vector3, Transform, List&lt;GameObject&gt;, KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static void SortAngle(this Vector3 position, Transform forward, List<GameObject> targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector3 | position | The position to compare against. |
| Transform | forward | The forward direction to compare with. |
| System.Collections.Generic.List&lt;GameObject&gt; | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_Vector3_Transform_System_Collections_Generic_List_Transform__KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle(Vector3, Transform, List&lt;Transform&gt;, KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static void SortAngle(this Vector3 position, Transform forward, List<Transform> targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector3 | position | The position to compare against. |
| Transform | forward | The forward direction to compare with. |
| System.Collections.Generic.List&lt;Transform&gt; | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_Vector3_Transform_System_Collections_Generic_List_Vector2__KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle(Vector3, Transform, List&lt;Vector2&gt;, KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static void SortAngle(this Vector3 position, Transform forward, List<Vector2> targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector3 | position | The position to compare against. |
| Transform | forward | The forward direction to compare with. |
| System.Collections.Generic.List&lt;Vector2&gt; | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_Vector3_Transform_System_Collections_Generic_List_Vector3__KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle(Vector3, Transform, List&lt;Vector3&gt;, KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static void SortAngle(this Vector3 position, Transform forward, List<Vector3> targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector3 | position | The position to compare against. |
| Transform | forward | The forward direction to compare with. |
| System.Collections.Generic.List&lt;Vector3&gt; | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_Vector3_Transform_Transform___KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle(Vector3, Transform, Transform[], KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static void SortAngle(this Vector3 position, Transform forward, Transform[] targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector3 | position | The position to compare against. |
| Transform | forward | The forward direction to compare with. |
| Transform[] | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_Vector3_Transform_Vector2___KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle(Vector3, Transform, Vector2[], KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static void SortAngle(this Vector3 position, Transform forward, Vector2[] targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector3 | position | The position to compare against. |
| Transform | forward | The forward direction to compare with. |
| Vector2[] | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_Vector3_Transform_Vector3___KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle(Vector3, Transform, Vector3[], KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static void SortAngle(this Vector3 position, Transform forward, Vector3[] targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector3 | position | The position to compare against. |
| Transform | forward | The forward direction to compare with. |
| Vector3[] | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_Vector3_Vector2_GameObject___KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle(Vector3, Vector2, GameObject[], KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static void SortAngle(this Vector3 position, Vector2 forward, GameObject[] targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector3 | position | The position to compare against. |
| Vector2 | forward | The forward direction to compare with. |
| GameObject[] | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_Vector3_Vector2_System_Collections_Generic_IEnumerable_GameObject__KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle(Vector3, Vector2, IEnumerable&lt;GameObject&gt;, KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static GameObject[] SortAngle(this Vector3 position, Vector2 forward, IEnumerable<GameObject> targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector3 | position | The position to compare against. |
| Vector2 | forward | The forward direction to compare with. |
| System.Collections.Generic.IEnumerable&lt;GameObject&gt; | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

##### Returns

| Type | Description |
| --- | --- |
| GameObject[] |  |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_Vector3_Vector2_System_Collections_Generic_IEnumerable_Transform__KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle(Vector3, Vector2, IEnumerable&lt;Transform&gt;, KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static Transform[] SortAngle(this Vector3 position, Vector2 forward, IEnumerable<Transform> targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector3 | position | The position to compare against. |
| Vector2 | forward | The forward direction to compare with. |
| System.Collections.Generic.IEnumerable&lt;Transform&gt; | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

##### Returns

| Type | Description |
| --- | --- |
| Transform[] |  |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_Vector3_Vector2_System_Collections_Generic_IEnumerable_Vector2__KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle(Vector3, Vector2, IEnumerable&lt;Vector2&gt;, KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static Vector2[] SortAngle(this Vector3 position, Vector2 forward, IEnumerable<Vector2> targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector3 | position | The position to compare against. |
| Vector2 | forward | The forward direction to compare with. |
| System.Collections.Generic.IEnumerable&lt;Vector2&gt; | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

##### Returns

| Type | Description |
| --- | --- |
| Vector2[] |  |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_Vector3_Vector2_System_Collections_Generic_IEnumerable_Vector3__KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle(Vector3, Vector2, IEnumerable&lt;Vector3&gt;, KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static Vector3[] SortAngle(this Vector3 position, Vector2 forward, IEnumerable<Vector3> targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector3 | position | The position to compare against. |
| Vector2 | forward | The forward direction to compare with. |
| System.Collections.Generic.IEnumerable&lt;Vector3&gt; | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

##### Returns

| Type | Description |
| --- | --- |
| Vector3[] |  |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_Vector3_Vector2_System_Collections_Generic_List_GameObject__KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle(Vector3, Vector2, List&lt;GameObject&gt;, KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static void SortAngle(this Vector3 position, Vector2 forward, List<GameObject> targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector3 | position | The position to compare against. |
| Vector2 | forward | The forward direction to compare with. |
| System.Collections.Generic.List&lt;GameObject&gt; | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_Vector3_Vector2_System_Collections_Generic_List_Transform__KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle(Vector3, Vector2, List&lt;Transform&gt;, KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static void SortAngle(this Vector3 position, Vector2 forward, List<Transform> targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector3 | position | The position to compare against. |
| Vector2 | forward | The forward direction to compare with. |
| System.Collections.Generic.List&lt;Transform&gt; | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_Vector3_Vector2_System_Collections_Generic_List_Vector2__KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle(Vector3, Vector2, List&lt;Vector2&gt;, KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static void SortAngle(this Vector3 position, Vector2 forward, List<Vector2> targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector3 | position | The position to compare against. |
| Vector2 | forward | The forward direction to compare with. |
| System.Collections.Generic.List&lt;Vector2&gt; | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_Vector3_Vector2_System_Collections_Generic_List_Vector3__KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle(Vector3, Vector2, List&lt;Vector3&gt;, KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static void SortAngle(this Vector3 position, Vector2 forward, List<Vector3> targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector3 | position | The position to compare against. |
| Vector2 | forward | The forward direction to compare with. |
| System.Collections.Generic.List&lt;Vector3&gt; | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_Vector3_Vector2_Transform___KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle(Vector3, Vector2, Transform[], KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static void SortAngle(this Vector3 position, Vector2 forward, Transform[] targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector3 | position | The position to compare against. |
| Vector2 | forward | The forward direction to compare with. |
| Transform[] | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_Vector3_Vector2_Vector2___KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle(Vector3, Vector2, Vector2[], KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static void SortAngle(this Vector3 position, Vector2 forward, Vector2[] targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector3 | position | The position to compare against. |
| Vector2 | forward | The forward direction to compare with. |
| Vector2[] | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_Vector3_Vector2_Vector3___KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle(Vector3, Vector2, Vector3[], KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static void SortAngle(this Vector3 position, Vector2 forward, Vector3[] targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector3 | position | The position to compare against. |
| Vector2 | forward | The forward direction to compare with. |
| Vector3[] | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_Vector3_Vector3_GameObject___KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle(Vector3, Vector3, GameObject[], KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static void SortAngle(this Vector3 position, Vector3 forward, GameObject[] targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector3 | position | The position to compare against. |
| Vector3 | forward | The forward direction to compare with. |
| GameObject[] | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_Vector3_Vector3_System_Collections_Generic_IEnumerable_GameObject__KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle(Vector3, Vector3, IEnumerable&lt;GameObject&gt;, KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static GameObject[] SortAngle(this Vector3 position, Vector3 forward, IEnumerable<GameObject> targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector3 | position | The position to compare against. |
| Vector3 | forward | The forward direction to compare with. |
| System.Collections.Generic.IEnumerable&lt;GameObject&gt; | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

##### Returns

| Type | Description |
| --- | --- |
| GameObject[] |  |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_Vector3_Vector3_System_Collections_Generic_IEnumerable_Transform__KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle(Vector3, Vector3, IEnumerable&lt;Transform&gt;, KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static Transform[] SortAngle(this Vector3 position, Vector3 forward, IEnumerable<Transform> targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector3 | position | The position to compare against. |
| Vector3 | forward | The forward direction to compare with. |
| System.Collections.Generic.IEnumerable&lt;Transform&gt; | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

##### Returns

| Type | Description |
| --- | --- |
| Transform[] |  |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_Vector3_Vector3_System_Collections_Generic_IEnumerable_Vector2__KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle(Vector3, Vector3, IEnumerable&lt;Vector2&gt;, KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static Vector2[] SortAngle(this Vector3 position, Vector3 forward, IEnumerable<Vector2> targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector3 | position | The position to compare against. |
| Vector3 | forward | The forward direction to compare with. |
| System.Collections.Generic.IEnumerable&lt;Vector2&gt; | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

##### Returns

| Type | Description |
| --- | --- |
| Vector2[] |  |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_Vector3_Vector3_System_Collections_Generic_IEnumerable_Vector3__KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle(Vector3, Vector3, IEnumerable&lt;Vector3&gt;, KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static Vector3[] SortAngle(this Vector3 position, Vector3 forward, IEnumerable<Vector3> targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector3 | position | The position to compare against. |
| Vector3 | forward | The forward direction to compare with. |
| System.Collections.Generic.IEnumerable&lt;Vector3&gt; | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

##### Returns

| Type | Description |
| --- | --- |
| Vector3[] |  |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_Vector3_Vector3_System_Collections_Generic_List_GameObject__KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle(Vector3, Vector3, List&lt;GameObject&gt;, KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static void SortAngle(this Vector3 position, Vector3 forward, List<GameObject> targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector3 | position | The position to compare against. |
| Vector3 | forward | The forward direction to compare with. |
| System.Collections.Generic.List&lt;GameObject&gt; | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_Vector3_Vector3_System_Collections_Generic_List_Transform__KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle(Vector3, Vector3, List&lt;Transform&gt;, KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static void SortAngle(this Vector3 position, Vector3 forward, List<Transform> targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector3 | position | The position to compare against. |
| Vector3 | forward | The forward direction to compare with. |
| System.Collections.Generic.List&lt;Transform&gt; | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_Vector3_Vector3_System_Collections_Generic_List_Vector2__KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle(Vector3, Vector3, List&lt;Vector2&gt;, KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static void SortAngle(this Vector3 position, Vector3 forward, List<Vector2> targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector3 | position | The position to compare against. |
| Vector3 | forward | The forward direction to compare with. |
| System.Collections.Generic.List&lt;Vector2&gt; | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_Vector3_Vector3_System_Collections_Generic_List_Vector3__KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle(Vector3, Vector3, List&lt;Vector3&gt;, KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static void SortAngle(this Vector3 position, Vector3 forward, List<Vector3> targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector3 | position | The position to compare against. |
| Vector3 | forward | The forward direction to compare with. |
| System.Collections.Generic.List&lt;Vector3&gt; | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_Vector3_Vector3_Transform___KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle(Vector3, Vector3, Transform[], KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static void SortAngle(this Vector3 position, Vector3 forward, Transform[] targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector3 | position | The position to compare against. |
| Vector3 | forward | The forward direction to compare with. |
| Transform[] | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_Vector3_Vector3_Vector2___KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle(Vector3, Vector3, Vector2[], KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static void SortAngle(this Vector3 position, Vector3 forward, Vector2[] targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector3 | position | The position to compare against. |
| Vector3 | forward | The forward direction to compare with. |
| Vector2[] | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_Vector3_Vector3_Vector3___KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle(Vector3, Vector3, Vector3[], KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static void SortAngle(this Vector3 position, Vector3 forward, Vector3[] targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector3 | position | The position to compare against. |
| Vector3 | forward | The forward direction to compare with. |
| Vector3[] | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle__1_Component___0___KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle&lt;T&gt;(Component, T[], KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static void SortAngle<T>(this Component position, T[] targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
    where T : Component
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Component | position | The position to compare against in the direction of this forward vector. |
| T[] | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

##### Type Parameters

| Name | Description |
| --- | --- |
| T |  |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle__1_Component_Component___0___KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle&lt;T&gt;(Component, Component, T[], KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static void SortAngle<T>(this Component position, Component forward, T[] targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
    where T : Component
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Component | position | The position to compare against. |
| Component | forward | The forward direction to compare with. |
| T[] | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

##### Type Parameters

| Name | Description |
| --- | --- |
| T |  |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle__1_Component_Component_System_Collections_Generic_IEnumerable___0__KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle&lt;T&gt;(Component, Component, IEnumerable&lt;T&gt;, KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static T[] SortAngle<T>(this Component position, Component forward, IEnumerable<T> targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
    where T : Component
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Component | position | The position to compare against. |
| Component | forward | The forward direction to compare with. |
| System.Collections.Generic.IEnumerable&lt;T&gt; | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

##### Returns

| Type | Description |
| --- | --- |
| T[] |  |

##### Type Parameters

| Name | Description |
| --- | --- |
| T |  |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle__1_Component_Component_System_Collections_Generic_List___0__KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle&lt;T&gt;(Component, Component, List&lt;T&gt;, KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static void SortAngle<T>(this Component position, Component forward, List<T> targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
    where T : Component
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Component | position | The position to compare against. |
| Component | forward | The forward direction to compare with. |
| System.Collections.Generic.List&lt;T&gt; | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

##### Type Parameters

| Name | Description |
| --- | --- |
| T |  |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle__1_Component_GameObject___0___KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle&lt;T&gt;(Component, GameObject, T[], KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static void SortAngle<T>(this Component position, GameObject forward, T[] targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
    where T : Component
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Component | position | The position to compare against. |
| GameObject | forward | The forward direction to compare with. |
| T[] | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

##### Type Parameters

| Name | Description |
| --- | --- |
| T |  |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle__1_Component_GameObject_System_Collections_Generic_IEnumerable___0__KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle&lt;T&gt;(Component, GameObject, IEnumerable&lt;T&gt;, KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static T[] SortAngle<T>(this Component position, GameObject forward, IEnumerable<T> targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
    where T : Component
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Component | position | The position to compare against. |
| GameObject | forward | The forward direction to compare with. |
| System.Collections.Generic.IEnumerable&lt;T&gt; | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

##### Returns

| Type | Description |
| --- | --- |
| T[] |  |

##### Type Parameters

| Name | Description |
| --- | --- |
| T |  |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle__1_Component_GameObject_System_Collections_Generic_List___0__KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle&lt;T&gt;(Component, GameObject, List&lt;T&gt;, KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static void SortAngle<T>(this Component position, GameObject forward, List<T> targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
    where T : Component
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Component | position | The position to compare against. |
| GameObject | forward | The forward direction to compare with. |
| System.Collections.Generic.List&lt;T&gt; | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

##### Type Parameters

| Name | Description |
| --- | --- |
| T |  |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle__1_Component_System_Collections_Generic_IEnumerable___0__KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle&lt;T&gt;(Component, IEnumerable&lt;T&gt;, KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static T[] SortAngle<T>(this Component position, IEnumerable<T> targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
    where T : Component
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Component | position | The position to compare against in the direction of this forward vector. |
| System.Collections.Generic.IEnumerable&lt;T&gt; | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

##### Returns

| Type | Description |
| --- | --- |
| T[] |  |

##### Type Parameters

| Name | Description |
| --- | --- |
| T |  |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle__1_Component_System_Collections_Generic_List___0__KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle&lt;T&gt;(Component, List&lt;T&gt;, KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static void SortAngle<T>(this Component position, List<T> targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
    where T : Component
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Component | position | The position to compare against in the direction of this forward vector. |
| System.Collections.Generic.List&lt;T&gt; | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

##### Type Parameters

| Name | Description |
| --- | --- |
| T |  |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle__1_Component_Transform___0___KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle&lt;T&gt;(Component, Transform, T[], KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static void SortAngle<T>(this Component position, Transform forward, T[] targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
    where T : Component
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Component | position | The position to compare against. |
| Transform | forward | The forward direction to compare with. |
| T[] | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

##### Type Parameters

| Name | Description |
| --- | --- |
| T |  |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle__1_Component_Transform_System_Collections_Generic_IEnumerable___0__KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle&lt;T&gt;(Component, Transform, IEnumerable&lt;T&gt;, KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static T[] SortAngle<T>(this Component position, Transform forward, IEnumerable<T> targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
    where T : Component
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Component | position | The position to compare against. |
| Transform | forward | The forward direction to compare with. |
| System.Collections.Generic.IEnumerable&lt;T&gt; | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

##### Returns

| Type | Description |
| --- | --- |
| T[] |  |

##### Type Parameters

| Name | Description |
| --- | --- |
| T |  |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle__1_Component_Transform_System_Collections_Generic_List___0__KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle&lt;T&gt;(Component, Transform, List&lt;T&gt;, KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static void SortAngle<T>(this Component position, Transform forward, List<T> targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
    where T : Component
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Component | position | The position to compare against. |
| Transform | forward | The forward direction to compare with. |
| System.Collections.Generic.List&lt;T&gt; | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

##### Type Parameters

| Name | Description |
| --- | --- |
| T |  |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle__1_Component_Vector2___0___KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle&lt;T&gt;(Component, Vector2, T[], KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static void SortAngle<T>(this Component position, Vector2 forward, T[] targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
    where T : Component
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Component | position | The position to compare against. |
| Vector2 | forward | The forward direction to compare with. |
| T[] | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

##### Type Parameters

| Name | Description |
| --- | --- |
| T |  |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle__1_Component_Vector2_System_Collections_Generic_IEnumerable___0__KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle&lt;T&gt;(Component, Vector2, IEnumerable&lt;T&gt;, KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static T[] SortAngle<T>(this Component position, Vector2 forward, IEnumerable<T> targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
    where T : Component
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Component | position | The position to compare against. |
| Vector2 | forward | The forward direction to compare with. |
| System.Collections.Generic.IEnumerable&lt;T&gt; | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

##### Returns

| Type | Description |
| --- | --- |
| T[] |  |

##### Type Parameters

| Name | Description |
| --- | --- |
| T |  |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle__1_Component_Vector2_System_Collections_Generic_List___0__KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle&lt;T&gt;(Component, Vector2, List&lt;T&gt;, KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static void SortAngle<T>(this Component position, Vector2 forward, List<T> targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
    where T : Component
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Component | position | The position to compare against. |
| Vector2 | forward | The forward direction to compare with. |
| System.Collections.Generic.List&lt;T&gt; | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

##### Type Parameters

| Name | Description |
| --- | --- |
| T |  |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle__1_Component_Vector3___0___KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle&lt;T&gt;(Component, Vector3, T[], KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static void SortAngle<T>(this Component position, Vector3 forward, T[] targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
    where T : Component
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Component | position | The position to compare against. |
| Vector3 | forward | The forward direction to compare with. |
| T[] | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

##### Type Parameters

| Name | Description |
| --- | --- |
| T |  |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle__1_Component_Vector3_System_Collections_Generic_IEnumerable___0__KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle&lt;T&gt;(Component, Vector3, IEnumerable&lt;T&gt;, KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static T[] SortAngle<T>(this Component position, Vector3 forward, IEnumerable<T> targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
    where T : Component
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Component | position | The position to compare against. |
| Vector3 | forward | The forward direction to compare with. |
| System.Collections.Generic.IEnumerable&lt;T&gt; | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

##### Returns

| Type | Description |
| --- | --- |
| T[] |  |

##### Type Parameters

| Name | Description |
| --- | --- |
| T |  |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle__1_Component_Vector3_System_Collections_Generic_List___0__KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle&lt;T&gt;(Component, Vector3, List&lt;T&gt;, KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static void SortAngle<T>(this Component position, Vector3 forward, List<T> targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
    where T : Component
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Component | position | The position to compare against. |
| Vector3 | forward | The forward direction to compare with. |
| System.Collections.Generic.List&lt;T&gt; | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

##### Type Parameters

| Name | Description |
| --- | --- |
| T |  |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle__1_GameObject___0___KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle&lt;T&gt;(GameObject, T[], KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static void SortAngle<T>(this GameObject position, T[] targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
    where T : Component
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| GameObject | position | The position to compare against in the direction of this forward vector. |
| T[] | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

##### Type Parameters

| Name | Description |
| --- | --- |
| T |  |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle__1_GameObject_Component___0___KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle&lt;T&gt;(GameObject, Component, T[], KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static void SortAngle<T>(this GameObject position, Component forward, T[] targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
    where T : Component
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| GameObject | position | The position to compare against. |
| Component | forward | The forward direction to compare with. |
| T[] | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

##### Type Parameters

| Name | Description |
| --- | --- |
| T |  |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle__1_GameObject_Component_System_Collections_Generic_IEnumerable___0__KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle&lt;T&gt;(GameObject, Component, IEnumerable&lt;T&gt;, KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static T[] SortAngle<T>(this GameObject position, Component forward, IEnumerable<T> targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
    where T : Component
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| GameObject | position | The position to compare against. |
| Component | forward | The forward direction to compare with. |
| System.Collections.Generic.IEnumerable&lt;T&gt; | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

##### Returns

| Type | Description |
| --- | --- |
| T[] |  |

##### Type Parameters

| Name | Description |
| --- | --- |
| T |  |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle__1_GameObject_Component_System_Collections_Generic_List___0__KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle&lt;T&gt;(GameObject, Component, List&lt;T&gt;, KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static void SortAngle<T>(this GameObject position, Component forward, List<T> targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
    where T : Component
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| GameObject | position | The position to compare against. |
| Component | forward | The forward direction to compare with. |
| System.Collections.Generic.List&lt;T&gt; | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

##### Type Parameters

| Name | Description |
| --- | --- |
| T |  |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle__1_GameObject_GameObject___0___KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle&lt;T&gt;(GameObject, GameObject, T[], KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static void SortAngle<T>(this GameObject position, GameObject forward, T[] targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
    where T : Component
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| GameObject | position | The position to compare against. |
| GameObject | forward | The forward direction to compare with. |
| T[] | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

##### Type Parameters

| Name | Description |
| --- | --- |
| T |  |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle__1_GameObject_GameObject_System_Collections_Generic_IEnumerable___0__KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle&lt;T&gt;(GameObject, GameObject, IEnumerable&lt;T&gt;, KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static T[] SortAngle<T>(this GameObject position, GameObject forward, IEnumerable<T> targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
    where T : Component
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| GameObject | position | The position to compare against. |
| GameObject | forward | The forward direction to compare with. |
| System.Collections.Generic.IEnumerable&lt;T&gt; | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

##### Returns

| Type | Description |
| --- | --- |
| T[] |  |

##### Type Parameters

| Name | Description |
| --- | --- |
| T |  |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle__1_GameObject_GameObject_System_Collections_Generic_List___0__KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle&lt;T&gt;(GameObject, GameObject, List&lt;T&gt;, KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static void SortAngle<T>(this GameObject position, GameObject forward, List<T> targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
    where T : Component
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| GameObject | position | The position to compare against. |
| GameObject | forward | The forward direction to compare with. |
| System.Collections.Generic.List&lt;T&gt; | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

##### Type Parameters

| Name | Description |
| --- | --- |
| T |  |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle__1_GameObject_System_Collections_Generic_IEnumerable___0__KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle&lt;T&gt;(GameObject, IEnumerable&lt;T&gt;, KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static T[] SortAngle<T>(this GameObject position, IEnumerable<T> targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
    where T : Component
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| GameObject | position | The position to compare against in the direction of this forward vector. |
| System.Collections.Generic.IEnumerable&lt;T&gt; | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

##### Returns

| Type | Description |
| --- | --- |
| T[] |  |

##### Type Parameters

| Name | Description |
| --- | --- |
| T |  |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle__1_GameObject_System_Collections_Generic_List___0__KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle&lt;T&gt;(GameObject, List&lt;T&gt;, KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static void SortAngle<T>(this GameObject position, List<T> targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
    where T : Component
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| GameObject | position | The position to compare against in the direction of this forward vector. |
| System.Collections.Generic.List&lt;T&gt; | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

##### Type Parameters

| Name | Description |
| --- | --- |
| T |  |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle__1_GameObject_Transform___0___KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle&lt;T&gt;(GameObject, Transform, T[], KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static void SortAngle<T>(this GameObject position, Transform forward, T[] targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
    where T : Component
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| GameObject | position | The position to compare against. |
| Transform | forward | The forward direction to compare with. |
| T[] | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

##### Type Parameters

| Name | Description |
| --- | --- |
| T |  |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle__1_GameObject_Transform_System_Collections_Generic_IEnumerable___0__KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle&lt;T&gt;(GameObject, Transform, IEnumerable&lt;T&gt;, KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static T[] SortAngle<T>(this GameObject position, Transform forward, IEnumerable<T> targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
    where T : Component
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| GameObject | position | The position to compare against. |
| Transform | forward | The forward direction to compare with. |
| System.Collections.Generic.IEnumerable&lt;T&gt; | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

##### Returns

| Type | Description |
| --- | --- |
| T[] |  |

##### Type Parameters

| Name | Description |
| --- | --- |
| T |  |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle__1_GameObject_Transform_System_Collections_Generic_List___0__KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle&lt;T&gt;(GameObject, Transform, List&lt;T&gt;, KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static void SortAngle<T>(this GameObject position, Transform forward, List<T> targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
    where T : Component
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| GameObject | position | The position to compare against. |
| Transform | forward | The forward direction to compare with. |
| System.Collections.Generic.List&lt;T&gt; | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

##### Type Parameters

| Name | Description |
| --- | --- |
| T |  |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle__1_GameObject_Vector2___0___KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle&lt;T&gt;(GameObject, Vector2, T[], KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static void SortAngle<T>(this GameObject position, Vector2 forward, T[] targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
    where T : Component
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| GameObject | position | The position to compare against. |
| Vector2 | forward | The forward direction to compare with. |
| T[] | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

##### Type Parameters

| Name | Description |
| --- | --- |
| T |  |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle__1_GameObject_Vector2_System_Collections_Generic_IEnumerable___0__KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle&lt;T&gt;(GameObject, Vector2, IEnumerable&lt;T&gt;, KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static T[] SortAngle<T>(this GameObject position, Vector2 forward, IEnumerable<T> targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
    where T : Component
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| GameObject | position | The position to compare against. |
| Vector2 | forward | The forward direction to compare with. |
| System.Collections.Generic.IEnumerable&lt;T&gt; | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

##### Returns

| Type | Description |
| --- | --- |
| T[] |  |

##### Type Parameters

| Name | Description |
| --- | --- |
| T |  |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle__1_GameObject_Vector2_System_Collections_Generic_List___0__KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle&lt;T&gt;(GameObject, Vector2, List&lt;T&gt;, KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static void SortAngle<T>(this GameObject position, Vector2 forward, List<T> targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
    where T : Component
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| GameObject | position | The position to compare against. |
| Vector2 | forward | The forward direction to compare with. |
| System.Collections.Generic.List&lt;T&gt; | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

##### Type Parameters

| Name | Description |
| --- | --- |
| T |  |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle__1_GameObject_Vector3___0___KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle&lt;T&gt;(GameObject, Vector3, T[], KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static void SortAngle<T>(this GameObject position, Vector3 forward, T[] targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
    where T : Component
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| GameObject | position | The position to compare against. |
| Vector3 | forward | The forward direction to compare with. |
| T[] | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

##### Type Parameters

| Name | Description |
| --- | --- |
| T |  |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle__1_GameObject_Vector3_System_Collections_Generic_IEnumerable___0__KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle&lt;T&gt;(GameObject, Vector3, IEnumerable&lt;T&gt;, KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static T[] SortAngle<T>(this GameObject position, Vector3 forward, IEnumerable<T> targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
    where T : Component
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| GameObject | position | The position to compare against. |
| Vector3 | forward | The forward direction to compare with. |
| System.Collections.Generic.IEnumerable&lt;T&gt; | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

##### Returns

| Type | Description |
| --- | --- |
| T[] |  |

##### Type Parameters

| Name | Description |
| --- | --- |
| T |  |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle__1_GameObject_Vector3_System_Collections_Generic_List___0__KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle&lt;T&gt;(GameObject, Vector3, List&lt;T&gt;, KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static void SortAngle<T>(this GameObject position, Vector3 forward, List<T> targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
    where T : Component
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| GameObject | position | The position to compare against. |
| Vector3 | forward | The forward direction to compare with. |
| System.Collections.Generic.List&lt;T&gt; | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

##### Type Parameters

| Name | Description |
| --- | --- |
| T |  |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle__1_Transform___0___KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle&lt;T&gt;(Transform, T[], KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static void SortAngle<T>(this Transform position, T[] targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
    where T : Component
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Transform | position | The position to compare against in the direction of this forward vector. |
| T[] | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

##### Type Parameters

| Name | Description |
| --- | --- |
| T |  |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle__1_Transform_Component___0___KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle&lt;T&gt;(Transform, Component, T[], KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static void SortAngle<T>(this Transform position, Component forward, T[] targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
    where T : Component
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Transform | position | The position to compare against. |
| Component | forward | The forward direction to compare with. |
| T[] | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

##### Type Parameters

| Name | Description |
| --- | --- |
| T |  |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle__1_Transform_Component_System_Collections_Generic_IEnumerable___0__KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle&lt;T&gt;(Transform, Component, IEnumerable&lt;T&gt;, KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static T[] SortAngle<T>(this Transform position, Component forward, IEnumerable<T> targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
    where T : Component
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Transform | position | The position to compare against. |
| Component | forward | The forward direction to compare with. |
| System.Collections.Generic.IEnumerable&lt;T&gt; | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

##### Returns

| Type | Description |
| --- | --- |
| T[] |  |

##### Type Parameters

| Name | Description |
| --- | --- |
| T |  |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle__1_Transform_Component_System_Collections_Generic_List___0__KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle&lt;T&gt;(Transform, Component, List&lt;T&gt;, KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static void SortAngle<T>(this Transform position, Component forward, List<T> targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
    where T : Component
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Transform | position | The position to compare against. |
| Component | forward | The forward direction to compare with. |
| System.Collections.Generic.List&lt;T&gt; | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

##### Type Parameters

| Name | Description |
| --- | --- |
| T |  |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle__1_Transform_GameObject___0___KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle&lt;T&gt;(Transform, GameObject, T[], KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static void SortAngle<T>(this Transform position, GameObject forward, T[] targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
    where T : Component
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Transform | position | The position to compare against. |
| GameObject | forward | The forward direction to compare with. |
| T[] | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

##### Type Parameters

| Name | Description |
| --- | --- |
| T |  |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle__1_Transform_GameObject_System_Collections_Generic_IEnumerable___0__KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle&lt;T&gt;(Transform, GameObject, IEnumerable&lt;T&gt;, KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static T[] SortAngle<T>(this Transform position, GameObject forward, IEnumerable<T> targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
    where T : Component
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Transform | position | The position to compare against. |
| GameObject | forward | The forward direction to compare with. |
| System.Collections.Generic.IEnumerable&lt;T&gt; | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

##### Returns

| Type | Description |
| --- | --- |
| T[] |  |

##### Type Parameters

| Name | Description |
| --- | --- |
| T |  |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle__1_Transform_GameObject_System_Collections_Generic_List___0__KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle&lt;T&gt;(Transform, GameObject, List&lt;T&gt;, KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static void SortAngle<T>(this Transform position, GameObject forward, List<T> targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
    where T : Component
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Transform | position | The position to compare against. |
| GameObject | forward | The forward direction to compare with. |
| System.Collections.Generic.List&lt;T&gt; | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

##### Type Parameters

| Name | Description |
| --- | --- |
| T |  |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle__1_Transform_System_Collections_Generic_IEnumerable___0__KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle&lt;T&gt;(Transform, IEnumerable&lt;T&gt;, KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static T[] SortAngle<T>(this Transform position, IEnumerable<T> targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
    where T : Component
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Transform | position | The position to compare against in the direction of this forward vector. |
| System.Collections.Generic.IEnumerable&lt;T&gt; | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

##### Returns

| Type | Description |
| --- | --- |
| T[] |  |

##### Type Parameters

| Name | Description |
| --- | --- |
| T |  |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle__1_Transform_System_Collections_Generic_List___0__KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle&lt;T&gt;(Transform, List&lt;T&gt;, KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static void SortAngle<T>(this Transform position, List<T> targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
    where T : Component
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Transform | position | The position to compare against in the direction of this forward vector. |
| System.Collections.Generic.List&lt;T&gt; | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

##### Type Parameters

| Name | Description |
| --- | --- |
| T |  |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle__1_Transform_Transform___0___KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle&lt;T&gt;(Transform, Transform, T[], KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static void SortAngle<T>(this Transform position, Transform forward, T[] targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
    where T : Component
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Transform | position | The position to compare against. |
| Transform | forward | The forward direction to compare with. |
| T[] | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

##### Type Parameters

| Name | Description |
| --- | --- |
| T |  |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle__1_Transform_Transform_System_Collections_Generic_IEnumerable___0__KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle&lt;T&gt;(Transform, Transform, IEnumerable&lt;T&gt;, KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static T[] SortAngle<T>(this Transform position, Transform forward, IEnumerable<T> targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
    where T : Component
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Transform | position | The position to compare against. |
| Transform | forward | The forward direction to compare with. |
| System.Collections.Generic.IEnumerable&lt;T&gt; | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

##### Returns

| Type | Description |
| --- | --- |
| T[] |  |

##### Type Parameters

| Name | Description |
| --- | --- |
| T |  |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle__1_Transform_Transform_System_Collections_Generic_List___0__KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle&lt;T&gt;(Transform, Transform, List&lt;T&gt;, KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static void SortAngle<T>(this Transform position, Transform forward, List<T> targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
    where T : Component
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Transform | position | The position to compare against. |
| Transform | forward | The forward direction to compare with. |
| System.Collections.Generic.List&lt;T&gt; | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

##### Type Parameters

| Name | Description |
| --- | --- |
| T |  |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle__1_Transform_Vector2___0___KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle&lt;T&gt;(Transform, Vector2, T[], KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static void SortAngle<T>(this Transform position, Vector2 forward, T[] targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
    where T : Component
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Transform | position | The position to compare against. |
| Vector2 | forward | The forward direction to compare with. |
| T[] | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

##### Type Parameters

| Name | Description |
| --- | --- |
| T |  |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle__1_Transform_Vector2_System_Collections_Generic_IEnumerable___0__KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle&lt;T&gt;(Transform, Vector2, IEnumerable&lt;T&gt;, KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static T[] SortAngle<T>(this Transform position, Vector2 forward, IEnumerable<T> targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
    where T : Component
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Transform | position | The position to compare against. |
| Vector2 | forward | The forward direction to compare with. |
| System.Collections.Generic.IEnumerable&lt;T&gt; | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

##### Returns

| Type | Description |
| --- | --- |
| T[] |  |

##### Type Parameters

| Name | Description |
| --- | --- |
| T |  |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle__1_Transform_Vector2_System_Collections_Generic_List___0__KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle&lt;T&gt;(Transform, Vector2, List&lt;T&gt;, KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static void SortAngle<T>(this Transform position, Vector2 forward, List<T> targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
    where T : Component
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Transform | position | The position to compare against. |
| Vector2 | forward | The forward direction to compare with. |
| System.Collections.Generic.List&lt;T&gt; | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

##### Type Parameters

| Name | Description |
| --- | --- |
| T |  |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle__1_Transform_Vector3___0___KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle&lt;T&gt;(Transform, Vector3, T[], KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static void SortAngle<T>(this Transform position, Vector3 forward, T[] targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
    where T : Component
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Transform | position | The position to compare against. |
| Vector3 | forward | The forward direction to compare with. |
| T[] | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

##### Type Parameters

| Name | Description |
| --- | --- |
| T |  |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle__1_Transform_Vector3_System_Collections_Generic_IEnumerable___0__KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle&lt;T&gt;(Transform, Vector3, IEnumerable&lt;T&gt;, KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static T[] SortAngle<T>(this Transform position, Vector3 forward, IEnumerable<T> targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
    where T : Component
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Transform | position | The position to compare against. |
| Vector3 | forward | The forward direction to compare with. |
| System.Collections.Generic.IEnumerable&lt;T&gt; | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

##### Returns

| Type | Description |
| --- | --- |
| T[] |  |

##### Type Parameters

| Name | Description |
| --- | --- |
| T |  |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle__1_Transform_Vector3_System_Collections_Generic_List___0__KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle&lt;T&gt;(Transform, Vector3, List&lt;T&gt;, KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static void SortAngle<T>(this Transform position, Vector3 forward, List<T> targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
    where T : Component
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Transform | position | The position to compare against. |
| Vector3 | forward | The forward direction to compare with. |
| System.Collections.Generic.List&lt;T&gt; | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

##### Type Parameters

| Name | Description |
| --- | --- |
| T |  |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle__1_Vector2_Component___0___KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle&lt;T&gt;(Vector2, Component, T[], KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static void SortAngle<T>(this Vector2 position, Component forward, T[] targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
    where T : Component
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector2 | position | The position to compare against. |
| Component | forward | The forward direction to compare with. |
| T[] | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

##### Type Parameters

| Name | Description |
| --- | --- |
| T |  |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle__1_Vector2_Component_System_Collections_Generic_IEnumerable___0__KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle&lt;T&gt;(Vector2, Component, IEnumerable&lt;T&gt;, KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static T[] SortAngle<T>(this Vector2 position, Component forward, IEnumerable<T> targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
    where T : Component
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector2 | position | The position to compare against. |
| Component | forward | The forward direction to compare with. |
| System.Collections.Generic.IEnumerable&lt;T&gt; | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

##### Returns

| Type | Description |
| --- | --- |
| T[] |  |

##### Type Parameters

| Name | Description |
| --- | --- |
| T |  |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle__1_Vector2_Component_System_Collections_Generic_List___0__KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle&lt;T&gt;(Vector2, Component, List&lt;T&gt;, KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static void SortAngle<T>(this Vector2 position, Component forward, List<T> targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
    where T : Component
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector2 | position | The position to compare against. |
| Component | forward | The forward direction to compare with. |
| System.Collections.Generic.List&lt;T&gt; | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

##### Type Parameters

| Name | Description |
| --- | --- |
| T |  |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle__1_Vector2_GameObject___0___KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle&lt;T&gt;(Vector2, GameObject, T[], KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static void SortAngle<T>(this Vector2 position, GameObject forward, T[] targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
    where T : Component
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector2 | position | The position to compare against. |
| GameObject | forward | The forward direction to compare with. |
| T[] | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

##### Type Parameters

| Name | Description |
| --- | --- |
| T |  |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle__1_Vector2_GameObject_System_Collections_Generic_IEnumerable___0__KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle&lt;T&gt;(Vector2, GameObject, IEnumerable&lt;T&gt;, KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static T[] SortAngle<T>(this Vector2 position, GameObject forward, IEnumerable<T> targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
    where T : Component
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector2 | position | The position to compare against. |
| GameObject | forward | The forward direction to compare with. |
| System.Collections.Generic.IEnumerable&lt;T&gt; | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

##### Returns

| Type | Description |
| --- | --- |
| T[] |  |

##### Type Parameters

| Name | Description |
| --- | --- |
| T |  |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle__1_Vector2_GameObject_System_Collections_Generic_List___0__KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle&lt;T&gt;(Vector2, GameObject, List&lt;T&gt;, KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static void SortAngle<T>(this Vector2 position, GameObject forward, List<T> targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
    where T : Component
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector2 | position | The position to compare against. |
| GameObject | forward | The forward direction to compare with. |
| System.Collections.Generic.List&lt;T&gt; | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

##### Type Parameters

| Name | Description |
| --- | --- |
| T |  |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle__1_Vector2_Transform___0___KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle&lt;T&gt;(Vector2, Transform, T[], KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static void SortAngle<T>(this Vector2 position, Transform forward, T[] targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
    where T : Component
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector2 | position | The position to compare against. |
| Transform | forward | The forward direction to compare with. |
| T[] | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

##### Type Parameters

| Name | Description |
| --- | --- |
| T |  |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle__1_Vector2_Transform_System_Collections_Generic_IEnumerable___0__KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle&lt;T&gt;(Vector2, Transform, IEnumerable&lt;T&gt;, KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static T[] SortAngle<T>(this Vector2 position, Transform forward, IEnumerable<T> targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
    where T : Component
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector2 | position | The position to compare against. |
| Transform | forward | The forward direction to compare with. |
| System.Collections.Generic.IEnumerable&lt;T&gt; | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

##### Returns

| Type | Description |
| --- | --- |
| T[] |  |

##### Type Parameters

| Name | Description |
| --- | --- |
| T |  |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle__1_Vector2_Transform_System_Collections_Generic_List___0__KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle&lt;T&gt;(Vector2, Transform, List&lt;T&gt;, KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static void SortAngle<T>(this Vector2 position, Transform forward, List<T> targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
    where T : Component
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector2 | position | The position to compare against. |
| Transform | forward | The forward direction to compare with. |
| System.Collections.Generic.List&lt;T&gt; | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

##### Type Parameters

| Name | Description |
| --- | --- |
| T |  |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle__1_Vector2_Vector2___0___KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle&lt;T&gt;(Vector2, Vector2, T[], KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static void SortAngle<T>(this Vector2 position, Vector2 forward, T[] targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
    where T : Component
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector2 | position | The position to compare against. |
| Vector2 | forward | The forward direction to compare with. |
| T[] | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

##### Type Parameters

| Name | Description |
| --- | --- |
| T |  |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle__1_Vector2_Vector2_System_Collections_Generic_IEnumerable___0__KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle&lt;T&gt;(Vector2, Vector2, IEnumerable&lt;T&gt;, KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static T[] SortAngle<T>(this Vector2 position, Vector2 forward, IEnumerable<T> targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
    where T : Component
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector2 | position | The position to compare against. |
| Vector2 | forward | The forward direction to compare with. |
| System.Collections.Generic.IEnumerable&lt;T&gt; | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

##### Returns

| Type | Description |
| --- | --- |
| T[] |  |

##### Type Parameters

| Name | Description |
| --- | --- |
| T |  |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle__1_Vector2_Vector2_System_Collections_Generic_List___0__KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle&lt;T&gt;(Vector2, Vector2, List&lt;T&gt;, KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static void SortAngle<T>(this Vector2 position, Vector2 forward, List<T> targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
    where T : Component
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector2 | position | The position to compare against. |
| Vector2 | forward | The forward direction to compare with. |
| System.Collections.Generic.List&lt;T&gt; | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

##### Type Parameters

| Name | Description |
| --- | --- |
| T |  |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle__1_Vector2_Vector3___0___KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle&lt;T&gt;(Vector2, Vector3, T[], KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static void SortAngle<T>(this Vector2 position, Vector3 forward, T[] targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
    where T : Component
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector2 | position | The position to compare against. |
| Vector3 | forward | The forward direction to compare with. |
| T[] | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

##### Type Parameters

| Name | Description |
| --- | --- |
| T |  |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle__1_Vector2_Vector3_System_Collections_Generic_IEnumerable___0__KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle&lt;T&gt;(Vector2, Vector3, IEnumerable&lt;T&gt;, KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static T[] SortAngle<T>(this Vector2 position, Vector3 forward, IEnumerable<T> targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
    where T : Component
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector2 | position | The position to compare against. |
| Vector3 | forward | The forward direction to compare with. |
| System.Collections.Generic.IEnumerable&lt;T&gt; | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

##### Returns

| Type | Description |
| --- | --- |
| T[] |  |

##### Type Parameters

| Name | Description |
| --- | --- |
| T |  |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle__1_Vector2_Vector3_System_Collections_Generic_List___0__KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle&lt;T&gt;(Vector2, Vector3, List&lt;T&gt;, KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static void SortAngle<T>(this Vector2 position, Vector3 forward, List<T> targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
    where T : Component
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector2 | position | The position to compare against. |
| Vector3 | forward | The forward direction to compare with. |
| System.Collections.Generic.List&lt;T&gt; | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

##### Type Parameters

| Name | Description |
| --- | --- |
| T |  |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle__1_Vector3_Component___0___KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle&lt;T&gt;(Vector3, Component, T[], KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static void SortAngle<T>(this Vector3 position, Component forward, T[] targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
    where T : Component
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector3 | position | The position to compare against. |
| Component | forward | The forward direction to compare with. |
| T[] | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

##### Type Parameters

| Name | Description |
| --- | --- |
| T |  |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle__1_Vector3_Component_System_Collections_Generic_IEnumerable___0__KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle&lt;T&gt;(Vector3, Component, IEnumerable&lt;T&gt;, KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static T[] SortAngle<T>(this Vector3 position, Component forward, IEnumerable<T> targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
    where T : Component
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector3 | position | The position to compare against. |
| Component | forward | The forward direction to compare with. |
| System.Collections.Generic.IEnumerable&lt;T&gt; | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

##### Returns

| Type | Description |
| --- | --- |
| T[] |  |

##### Type Parameters

| Name | Description |
| --- | --- |
| T |  |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle__1_Vector3_Component_System_Collections_Generic_List___0__KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle&lt;T&gt;(Vector3, Component, List&lt;T&gt;, KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static void SortAngle<T>(this Vector3 position, Component forward, List<T> targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
    where T : Component
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector3 | position | The position to compare against. |
| Component | forward | The forward direction to compare with. |
| System.Collections.Generic.List&lt;T&gt; | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

##### Type Parameters

| Name | Description |
| --- | --- |
| T |  |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle__1_Vector3_GameObject___0___KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle&lt;T&gt;(Vector3, GameObject, T[], KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static void SortAngle<T>(this Vector3 position, GameObject forward, T[] targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
    where T : Component
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector3 | position | The position to compare against. |
| GameObject | forward | The forward direction to compare with. |
| T[] | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

##### Type Parameters

| Name | Description |
| --- | --- |
| T |  |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle__1_Vector3_GameObject_System_Collections_Generic_IEnumerable___0__KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle&lt;T&gt;(Vector3, GameObject, IEnumerable&lt;T&gt;, KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static T[] SortAngle<T>(this Vector3 position, GameObject forward, IEnumerable<T> targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
    where T : Component
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector3 | position | The position to compare against. |
| GameObject | forward | The forward direction to compare with. |
| System.Collections.Generic.IEnumerable&lt;T&gt; | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

##### Returns

| Type | Description |
| --- | --- |
| T[] |  |

##### Type Parameters

| Name | Description |
| --- | --- |
| T |  |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle__1_Vector3_GameObject_System_Collections_Generic_List___0__KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle&lt;T&gt;(Vector3, GameObject, List&lt;T&gt;, KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static void SortAngle<T>(this Vector3 position, GameObject forward, List<T> targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
    where T : Component
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector3 | position | The position to compare against. |
| GameObject | forward | The forward direction to compare with. |
| System.Collections.Generic.List&lt;T&gt; | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

##### Type Parameters

| Name | Description |
| --- | --- |
| T |  |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle__1_Vector3_Transform___0___KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle&lt;T&gt;(Vector3, Transform, T[], KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static void SortAngle<T>(this Vector3 position, Transform forward, T[] targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
    where T : Component
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector3 | position | The position to compare against. |
| Transform | forward | The forward direction to compare with. |
| T[] | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

##### Type Parameters

| Name | Description |
| --- | --- |
| T |  |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle__1_Vector3_Transform_System_Collections_Generic_IEnumerable___0__KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle&lt;T&gt;(Vector3, Transform, IEnumerable&lt;T&gt;, KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static T[] SortAngle<T>(this Vector3 position, Transform forward, IEnumerable<T> targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
    where T : Component
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector3 | position | The position to compare against. |
| Transform | forward | The forward direction to compare with. |
| System.Collections.Generic.IEnumerable&lt;T&gt; | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

##### Returns

| Type | Description |
| --- | --- |
| T[] |  |

##### Type Parameters

| Name | Description |
| --- | --- |
| T |  |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle__1_Vector3_Transform_System_Collections_Generic_List___0__KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle&lt;T&gt;(Vector3, Transform, List&lt;T&gt;, KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static void SortAngle<T>(this Vector3 position, Transform forward, List<T> targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
    where T : Component
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector3 | position | The position to compare against. |
| Transform | forward | The forward direction to compare with. |
| System.Collections.Generic.List&lt;T&gt; | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

##### Type Parameters

| Name | Description |
| --- | --- |
| T |  |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle__1_Vector3_Vector2___0___KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle&lt;T&gt;(Vector3, Vector2, T[], KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static void SortAngle<T>(this Vector3 position, Vector2 forward, T[] targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
    where T : Component
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector3 | position | The position to compare against. |
| Vector2 | forward | The forward direction to compare with. |
| T[] | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

##### Type Parameters

| Name | Description |
| --- | --- |
| T |  |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle__1_Vector3_Vector2_System_Collections_Generic_IEnumerable___0__KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle&lt;T&gt;(Vector3, Vector2, IEnumerable&lt;T&gt;, KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static T[] SortAngle<T>(this Vector3 position, Vector2 forward, IEnumerable<T> targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
    where T : Component
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector3 | position | The position to compare against. |
| Vector2 | forward | The forward direction to compare with. |
| System.Collections.Generic.IEnumerable&lt;T&gt; | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

##### Returns

| Type | Description |
| --- | --- |
| T[] |  |

##### Type Parameters

| Name | Description |
| --- | --- |
| T |  |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle__1_Vector3_Vector2_System_Collections_Generic_List___0__KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle&lt;T&gt;(Vector3, Vector2, List&lt;T&gt;, KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static void SortAngle<T>(this Vector3 position, Vector2 forward, List<T> targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
    where T : Component
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector3 | position | The position to compare against. |
| Vector2 | forward | The forward direction to compare with. |
| System.Collections.Generic.List&lt;T&gt; | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

##### Type Parameters

| Name | Description |
| --- | --- |
| T |  |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle__1_Vector3_Vector3___0___KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle&lt;T&gt;(Vector3, Vector3, T[], KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static void SortAngle<T>(this Vector3 position, Vector3 forward, T[] targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
    where T : Component
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector3 | position | The position to compare against. |
| Vector3 | forward | The forward direction to compare with. |
| T[] | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

##### Type Parameters

| Name | Description |
| --- | --- |
| T |  |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle__1_Vector3_Vector3_System_Collections_Generic_IEnumerable___0__KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle&lt;T&gt;(Vector3, Vector3, IEnumerable&lt;T&gt;, KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static T[] SortAngle<T>(this Vector3 position, Vector3 forward, IEnumerable<T> targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
    where T : Component
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector3 | position | The position to compare against. |
| Vector3 | forward | The forward direction to compare with. |
| System.Collections.Generic.IEnumerable&lt;T&gt; | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

##### Returns

| Type | Description |
| --- | --- |
| T[] |  |

##### Type Parameters

| Name | Description |
| --- | --- |
| T |  |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsSortAngle_SortAngle__1_Vector3_Vector3_System_Collections_Generic_List___0__KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### SortAngle&lt;T&gt;(Vector3, Vector3, List&lt;T&gt;, KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Sort from the position.

##### Declaration

```csharp
public static void SortAngle<T>(this Vector3 position, Vector3 forward, List<T> targets, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
    where T : Component
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector3 | position | The position to compare against. |
| Vector3 | forward | The forward direction to compare with. |
| System.Collections.Generic.List&lt;T&gt; | targets | The targets to sort. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

##### Type Parameters

| Name | Description |
| --- | --- |
| T |  |