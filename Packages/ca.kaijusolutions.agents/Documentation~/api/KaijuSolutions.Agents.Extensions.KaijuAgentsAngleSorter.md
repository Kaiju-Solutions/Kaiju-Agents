<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsAngleSorter"></a>

# Class KaijuAgentsAngleSorter

Comparer class to sort by angle in degrees from a position towards a target around the global Y axis. Used in the extension methods found in [KaijuAgentsSortAngle](KaijuSolutions.Agents.Extensions.KaijuAgentsSortAngle.md "KaijuAgentsSortAngle").

##### Inheritance

System.Object

KaijuAgentsAngleSorter

##### Implements

System.Collections.Generic.IComparer

&lt;

Vector2

&gt;

System.Collections.Generic.IComparer

&lt;

Vector3

&gt;

System.Collections.Generic.IComparer

&lt;

Transform

&gt;

System.Collections.Generic.IComparer

&lt;

Component

&gt;

System.Collections.Generic.IComparer

&lt;

GameObject

&gt;

###### **Namespace**: [KaijuSolutions.Agents.Extensions](KaijuSolutions.Agents.Extensions.md "KaijuSolutions.Agents.Extensions")

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsAngleSorter_syntax"></a>

##### Syntax

```csharp
public sealed class KaijuAgentsAngleSorter : IComparer<Vector2>, IComparer<Vector3>, IComparer<Transform>, IComparer<Component>, IComparer<GameObject>
```

<a id="constructors"></a>

### Constructors

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsAngleSorter__ctor_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsAngleSorter__ctor"></a>

#### KaijuAgentsAngleSorter()

Create the sorter.

##### Declaration

```csharp
public KaijuAgentsAngleSorter()
```

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsAngleSorter__ctor_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsAngleSorter__ctor_Component_Component_KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### KaijuAgentsAngleSorter(Component, Component, KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Create the sorter.

##### Declaration

```csharp
public KaijuAgentsAngleSorter(Component position, Component forward, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Component | position | The position to compare against. |
| Component | forward | The forward direction to compare with. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsAngleSorter__ctor_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsAngleSorter__ctor_Component_GameObject_KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### KaijuAgentsAngleSorter(Component, GameObject, KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Create the sorter.

##### Declaration

```csharp
public KaijuAgentsAngleSorter(Component position, GameObject forward, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Component | position | The position to compare against. |
| GameObject | forward | The forward direction to compare with. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsAngleSorter__ctor_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsAngleSorter__ctor_Component_KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### KaijuAgentsAngleSorter(Component, KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Create the sorter.

##### Declaration

```csharp
public KaijuAgentsAngleSorter(Component position, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Component | position | The position to compare against with its forward being used for the direction. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsAngleSorter__ctor_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsAngleSorter__ctor_Component_Transform_KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### KaijuAgentsAngleSorter(Component, Transform, KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Create the sorter.

##### Declaration

```csharp
public KaijuAgentsAngleSorter(Component position, Transform forward, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Component | position | The position to compare against. |
| Transform | forward | The forward direction to compare with. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsAngleSorter__ctor_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsAngleSorter__ctor_Component_Vector2_KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### KaijuAgentsAngleSorter(Component, Vector2, KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Create the sorter.

##### Declaration

```csharp
public KaijuAgentsAngleSorter(Component position, Vector2 forward, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Component | position | The position to compare against. |
| Vector2 | forward | The forward direction to compare with. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsAngleSorter__ctor_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsAngleSorter__ctor_Component_Vector3_KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### KaijuAgentsAngleSorter(Component, Vector3, KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Create the sorter.

##### Declaration

```csharp
public KaijuAgentsAngleSorter(Component position, Vector3 forward, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Component | position | The position to compare against. |
| Vector3 | forward | The forward direction to compare with. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsAngleSorter__ctor_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsAngleSorter__ctor_GameObject_Component_KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### KaijuAgentsAngleSorter(GameObject, Component, KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Create the sorter.

##### Declaration

```csharp
public KaijuAgentsAngleSorter(GameObject position, Component forward, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| GameObject | position | The position to compare against. |
| Component | forward | The forward direction to compare with. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsAngleSorter__ctor_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsAngleSorter__ctor_GameObject_GameObject_KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### KaijuAgentsAngleSorter(GameObject, GameObject, KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Create the sorter.

##### Declaration

```csharp
public KaijuAgentsAngleSorter(GameObject position, GameObject forward, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| GameObject | position | The position to compare against. |
| GameObject | forward | The forward direction to compare with. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsAngleSorter__ctor_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsAngleSorter__ctor_GameObject_KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### KaijuAgentsAngleSorter(GameObject, KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Create the sorter.

##### Declaration

```csharp
public KaijuAgentsAngleSorter(GameObject position, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| GameObject | position | The position to compare against with its forward being used for the direction. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsAngleSorter__ctor_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsAngleSorter__ctor_GameObject_Transform_KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### KaijuAgentsAngleSorter(GameObject, Transform, KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Create the sorter.

##### Declaration

```csharp
public KaijuAgentsAngleSorter(GameObject position, Transform forward, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| GameObject | position | The position to compare against. |
| Transform | forward | The forward direction to compare with. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsAngleSorter__ctor_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsAngleSorter__ctor_GameObject_Vector2_KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### KaijuAgentsAngleSorter(GameObject, Vector2, KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Create the sorter.

##### Declaration

```csharp
public KaijuAgentsAngleSorter(GameObject position, Vector2 forward, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| GameObject | position | The position to compare against. |
| Vector2 | forward | The forward direction to compare with. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsAngleSorter__ctor_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsAngleSorter__ctor_GameObject_Vector3_KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### KaijuAgentsAngleSorter(GameObject, Vector3, KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Create the sorter.

##### Declaration

```csharp
public KaijuAgentsAngleSorter(GameObject position, Vector3 forward, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| GameObject | position | The position to compare against. |
| Vector3 | forward | The forward direction to compare with. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsAngleSorter__ctor_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsAngleSorter__ctor_Transform_Component_KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### KaijuAgentsAngleSorter(Transform, Component, KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Create the sorter.

##### Declaration

```csharp
public KaijuAgentsAngleSorter(Transform position, Component forward, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Transform | position | The position to compare against. |
| Component | forward | The forward direction to compare with. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsAngleSorter__ctor_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsAngleSorter__ctor_Transform_GameObject_KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### KaijuAgentsAngleSorter(Transform, GameObject, KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Create the sorter.

##### Declaration

```csharp
public KaijuAgentsAngleSorter(Transform position, GameObject forward, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Transform | position | The position to compare against. |
| GameObject | forward | The forward direction to compare with. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsAngleSorter__ctor_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsAngleSorter__ctor_Transform_KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### KaijuAgentsAngleSorter(Transform, KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Create the sorter.

##### Declaration

```csharp
public KaijuAgentsAngleSorter(Transform position, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Transform | position | The position to compare against with its forward being used for the direction. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsAngleSorter__ctor_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsAngleSorter__ctor_Transform_Transform_KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### KaijuAgentsAngleSorter(Transform, Transform, KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Create the sorter.

##### Declaration

```csharp
public KaijuAgentsAngleSorter(Transform position, Transform forward, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Transform | position | The position to compare against. |
| Transform | forward | The forward direction to compare with. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsAngleSorter__ctor_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsAngleSorter__ctor_Transform_Vector2_KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### KaijuAgentsAngleSorter(Transform, Vector2, KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Create the sorter.

##### Declaration

```csharp
public KaijuAgentsAngleSorter(Transform position, Vector2 forward, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Transform | position | The position to compare against. |
| Vector2 | forward | The forward direction to compare with. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsAngleSorter__ctor_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsAngleSorter__ctor_Transform_Vector3_KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### KaijuAgentsAngleSorter(Transform, Vector3, KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Create the sorter.

##### Declaration

```csharp
public KaijuAgentsAngleSorter(Transform position, Vector3 forward, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Transform | position | The position to compare against. |
| Vector3 | forward | The forward direction to compare with. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsAngleSorter__ctor_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsAngleSorter__ctor_Vector2_Component_KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### KaijuAgentsAngleSorter(Vector2, Component, KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Create the sorter.

##### Declaration

```csharp
public KaijuAgentsAngleSorter(Vector2 position, Component forward, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector2 | position | The position to compare against. |
| Component | forward | The forward direction to compare with. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsAngleSorter__ctor_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsAngleSorter__ctor_Vector2_GameObject_KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### KaijuAgentsAngleSorter(Vector2, GameObject, KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Create the sorter.

##### Declaration

```csharp
public KaijuAgentsAngleSorter(Vector2 position, GameObject forward, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector2 | position | The position to compare against. |
| GameObject | forward | The forward direction to compare with. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsAngleSorter__ctor_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsAngleSorter__ctor_Vector2_Transform_KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### KaijuAgentsAngleSorter(Vector2, Transform, KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Create the sorter.

##### Declaration

```csharp
public KaijuAgentsAngleSorter(Vector2 position, Transform forward, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector2 | position | The position to compare against. |
| Transform | forward | The forward direction to compare with. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsAngleSorter__ctor_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsAngleSorter__ctor_Vector2_Vector2_KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### KaijuAgentsAngleSorter(Vector2, Vector2, KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Create the sorter.

##### Declaration

```csharp
public KaijuAgentsAngleSorter(Vector2 position, Vector2 forward, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector2 | position | The position to compare against. |
| Vector2 | forward | The forward direction to compare with. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsAngleSorter__ctor_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsAngleSorter__ctor_Vector2_Vector3_KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### KaijuAgentsAngleSorter(Vector2, Vector3, KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Create the sorter.

##### Declaration

```csharp
public KaijuAgentsAngleSorter(Vector2 position, Vector3 forward, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector2 | position | The position to compare against. |
| Vector3 | forward | The forward direction to compare with. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsAngleSorter__ctor_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsAngleSorter__ctor_Vector3_Component_KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### KaijuAgentsAngleSorter(Vector3, Component, KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Create the sorter.

##### Declaration

```csharp
public KaijuAgentsAngleSorter(Vector3 position, Component forward, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector3 | position | The position to compare against. |
| Component | forward | The forward direction to compare with. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsAngleSorter__ctor_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsAngleSorter__ctor_Vector3_GameObject_KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### KaijuAgentsAngleSorter(Vector3, GameObject, KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Create the sorter.

##### Declaration

```csharp
public KaijuAgentsAngleSorter(Vector3 position, GameObject forward, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector3 | position | The position to compare against. |
| GameObject | forward | The forward direction to compare with. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsAngleSorter__ctor_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsAngleSorter__ctor_Vector3_Transform_KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### KaijuAgentsAngleSorter(Vector3, Transform, KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Create the sorter.

##### Declaration

```csharp
public KaijuAgentsAngleSorter(Vector3 position, Transform forward, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector3 | position | The position to compare against. |
| Transform | forward | The forward direction to compare with. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsAngleSorter__ctor_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsAngleSorter__ctor_Vector3_Vector2_KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### KaijuAgentsAngleSorter(Vector3, Vector2, KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Create the sorter.

##### Declaration

```csharp
public KaijuAgentsAngleSorter(Vector3 position, Vector2 forward, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector3 | position | The position to compare against. |
| Vector2 | forward | The forward direction to compare with. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsAngleSorter__ctor_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsAngleSorter__ctor_Vector3_Vector3_KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### KaijuAgentsAngleSorter(Vector3, Vector3, KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Create the sorter.

##### Declaration

```csharp
public KaijuAgentsAngleSorter(Vector3 position, Vector3 forward, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector3 | position | The position to compare against. |
| Vector3 | forward | The forward direction to compare with. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

<a id="fields"></a>

### Fields

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsAngleSorter_Farthest"></a>

#### Farthest

How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance.

##### Declaration

```csharp
public bool? Farthest
```

##### Field Value

| Type | Description |
| --- | --- |
| System.Nullable&lt;System.Boolean&gt; |  |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsAngleSorter_Forward"></a>

#### Forward

The forward direction to compare with.

##### Declaration

```csharp
public Vector2 Forward
```

##### Field Value

| Type | Description |
| --- | --- |
| Vector2 |  |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsAngleSorter_Mode"></a>

#### Mode

How to handle sorting.

##### Declaration

```csharp
public KaijuAngleSortMode Mode
```

##### Field Value

| Type | Description |
| --- | --- |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") |  |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsAngleSorter_Position"></a>

#### Position

The position to compare against.

##### Declaration

```csharp
public Vector2 Position
```

##### Field Value

| Type | Description |
| --- | --- |
| Vector2 |  |

<a id="properties"></a>

### Properties

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsAngleSorter_Position3_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsAngleSorter_Position3"></a>

#### Position3

The position to compare against.

##### Declaration

```csharp
public Vector3 Position3 { get; set; }
```

##### Property Value

| Type | Description |
| --- | --- |
| Vector3 |  |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsAngleSorter_PositionComponent_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsAngleSorter_PositionComponent"></a>

#### PositionComponent

The position to compare against. The forward direction will be taken from this as well.

##### Declaration

```csharp
public Component PositionComponent { set; }
```

##### Property Value

| Type | Description |
| --- | --- |
| Component |  |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsAngleSorter_PositionGameObject_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsAngleSorter_PositionGameObject"></a>

#### PositionGameObject

The position to compare against. The forward direction will be taken from this as well.

##### Declaration

```csharp
public GameObject PositionGameObject { set; }
```

##### Property Value

| Type | Description |
| --- | --- |
| GameObject |  |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsAngleSorter_PositionTransform_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsAngleSorter_PositionTransform"></a>

#### PositionTransform

The position to compare against. The forward direction will be taken from this as well.

##### Declaration

```csharp
public Transform PositionTransform { set; }
```

##### Property Value

| Type | Description |
| --- | --- |
| Transform |  |

<a id="methods"></a>

### Methods

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsAngleSorter_Compare_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsAngleSorter_Compare_Component_Component_"></a>

#### Compare(Component, Component)

Compare the two instances.

##### Declaration

```csharp
public int Compare(Component x, Component y)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Component | x | The first instance. |
| Component | y | The second instance. |

##### Returns

| Type | Description |
| --- | --- |
| System.Int32 | Less than zero if the first instance comes first, zero if they are equal, or greater than zero if the second comes first. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsAngleSorter_Compare_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsAngleSorter_Compare_GameObject_GameObject_"></a>

#### Compare(GameObject, GameObject)

Compare the two instances.

##### Declaration

```csharp
public int Compare(GameObject x, GameObject y)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| GameObject | x | The first instance. |
| GameObject | y | The second instance. |

##### Returns

| Type | Description |
| --- | --- |
| System.Int32 | Less than zero if the first instance comes first, zero if they are equal, or greater than zero if the second comes first. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsAngleSorter_Compare_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsAngleSorter_Compare_Transform_Transform_"></a>

#### Compare(Transform, Transform)

Compare the two instances.

##### Declaration

```csharp
public int Compare(Transform x, Transform y)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Transform | x | The first instance. |
| Transform | y | The second instance. |

##### Returns

| Type | Description |
| --- | --- |
| System.Int32 | Less than zero if the first instance comes first, zero if they are equal, or greater than zero if the second comes first. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsAngleSorter_Compare_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsAngleSorter_Compare_Vector2_Vector2_"></a>

#### Compare(Vector2, Vector2)

Compare the two instances.

##### Declaration

```csharp
public int Compare(Vector2 x, Vector2 y)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector2 | x | The first instance. |
| Vector2 | y | The second instance. |

##### Returns

| Type | Description |
| --- | --- |
| System.Int32 | Less than zero if the first instance comes first, zero if they are equal, or greater than zero if the second comes first. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsAngleSorter_Compare_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsAngleSorter_Compare_Vector3_Vector3_"></a>

#### Compare(Vector3, Vector3)

Compare the two instances.

##### Declaration

```csharp
public int Compare(Vector3 x, Vector3 y)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector3 | x | The first instance. |
| Vector3 | y | The second instance. |

##### Returns

| Type | Description |
| --- | --- |
| System.Int32 | Less than zero if the first instance comes first, zero if they are equal, or greater than zero if the second comes first. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsAngleSorter_CompareAngle_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsAngleSorter_CompareAngle_Vector2_Vector2_Vector2_Vector2_KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_"></a>

#### CompareAngle(Vector2, Vector2, Vector2, Vector2, KaijuAngleSortMode)

Compare the two instances.

##### Declaration

```csharp
public static int CompareAngle(Vector2 position, Vector2 forward, Vector2 x, Vector2 y, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector2 | position | The position to compare against. |
| Vector2 | forward | The forward direction to compare with. |
| Vector2 | x | The first instance. |
| Vector2 | y | The second instance. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |

##### Returns

| Type | Description |
| --- | --- |
| System.Int32 | Less than zero if the first instance comes first, zero if they are equal, or greater than zero if the second comes first. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsAngleSorter_Set_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsAngleSorter_Set_Component_Component_KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### Set(Component, Component, KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Set values for the sorter.

##### Declaration

```csharp
public void Set(Component position, Component forward, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Component | position | The position to compare against. |
| Component | forward | The forward direction to compare with. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsAngleSorter_Set_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsAngleSorter_Set_Component_GameObject_KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### Set(Component, GameObject, KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Set values for the sorter.

##### Declaration

```csharp
public void Set(Component position, GameObject forward, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Component | position | The position to compare against. |
| GameObject | forward | The forward direction to compare with. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsAngleSorter_Set_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsAngleSorter_Set_Component_KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### Set(Component, KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Set values for the sorter.

##### Declaration

```csharp
public void Set(Component position, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Component | position | The position to compare against with its forward being used for the direction. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsAngleSorter_Set_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsAngleSorter_Set_Component_Transform_KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### Set(Component, Transform, KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Set values for the sorter.

##### Declaration

```csharp
public void Set(Component position, Transform forward, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Component | position | The position to compare against. |
| Transform | forward | The forward direction to compare with. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsAngleSorter_Set_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsAngleSorter_Set_Component_Vector2_KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### Set(Component, Vector2, KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Set values for the sorter.

##### Declaration

```csharp
public void Set(Component position, Vector2 forward, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Component | position | The position to compare against. |
| Vector2 | forward | The forward direction to compare with. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsAngleSorter_Set_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsAngleSorter_Set_Component_Vector3_KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### Set(Component, Vector3, KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Set values for the sorter.

##### Declaration

```csharp
public void Set(Component position, Vector3 forward, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Component | position | The position to compare against. |
| Vector3 | forward | The forward direction to compare with. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsAngleSorter_Set_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsAngleSorter_Set_GameObject_Component_KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### Set(GameObject, Component, KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Set values for the sorter.

##### Declaration

```csharp
public void Set(GameObject position, Component forward, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| GameObject | position | The position to compare against. |
| Component | forward | The forward direction to compare with. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsAngleSorter_Set_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsAngleSorter_Set_GameObject_GameObject_KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### Set(GameObject, GameObject, KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Set values for the sorter.

##### Declaration

```csharp
public void Set(GameObject position, GameObject forward, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| GameObject | position | The position to compare against. |
| GameObject | forward | The forward direction to compare with. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsAngleSorter_Set_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsAngleSorter_Set_GameObject_KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### Set(GameObject, KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Set values for the sorter.

##### Declaration

```csharp
public void Set(GameObject position, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| GameObject | position | The position to compare against with its forward being used for the direction. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsAngleSorter_Set_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsAngleSorter_Set_GameObject_Transform_KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### Set(GameObject, Transform, KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Set values for the sorter.

##### Declaration

```csharp
public void Set(GameObject position, Transform forward, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| GameObject | position | The position to compare against. |
| Transform | forward | The forward direction to compare with. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsAngleSorter_Set_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsAngleSorter_Set_GameObject_Vector2_KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### Set(GameObject, Vector2, KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Set values for the sorter.

##### Declaration

```csharp
public void Set(GameObject position, Vector2 forward, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| GameObject | position | The position to compare against. |
| Vector2 | forward | The forward direction to compare with. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsAngleSorter_Set_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsAngleSorter_Set_GameObject_Vector3_KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### Set(GameObject, Vector3, KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Set values for the sorter.

##### Declaration

```csharp
public void Set(GameObject position, Vector3 forward, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| GameObject | position | The position to compare against. |
| Vector3 | forward | The forward direction to compare with. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsAngleSorter_Set_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsAngleSorter_Set_Transform_Component_KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### Set(Transform, Component, KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Set values for the sorter.

##### Declaration

```csharp
public void Set(Transform position, Component forward, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Transform | position | The position to compare against. |
| Component | forward | The forward direction to compare with. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsAngleSorter_Set_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsAngleSorter_Set_Transform_GameObject_KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### Set(Transform, GameObject, KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Set values for the sorter.

##### Declaration

```csharp
public void Set(Transform position, GameObject forward, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Transform | position | The position to compare against. |
| GameObject | forward | The forward direction to compare with. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsAngleSorter_Set_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsAngleSorter_Set_Transform_KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### Set(Transform, KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Set values for the sorter.

##### Declaration

```csharp
public void Set(Transform position, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Transform | position | The position to compare against with its forward being used for the direction. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsAngleSorter_Set_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsAngleSorter_Set_Transform_Transform_KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### Set(Transform, Transform, KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Set values for the sorter.

##### Declaration

```csharp
public void Set(Transform position, Transform forward, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Transform | position | The position to compare against. |
| Transform | forward | The forward direction to compare with. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsAngleSorter_Set_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsAngleSorter_Set_Transform_Vector2_KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### Set(Transform, Vector2, KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Set values for the sorter.

##### Declaration

```csharp
public void Set(Transform position, Vector2 forward, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Transform | position | The position to compare against. |
| Vector2 | forward | The forward direction to compare with. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsAngleSorter_Set_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsAngleSorter_Set_Transform_Vector3_KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### Set(Transform, Vector3, KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Set values for the sorter.

##### Declaration

```csharp
public void Set(Transform position, Vector3 forward, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Transform | position | The position to compare against. |
| Vector3 | forward | The forward direction to compare with. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsAngleSorter_Set_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsAngleSorter_Set_Vector2_Component_KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### Set(Vector2, Component, KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Set values for the sorter.

##### Declaration

```csharp
public void Set(Vector2 position, Component forward, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector2 | position | The position to compare against. |
| Component | forward | The forward direction to compare with. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsAngleSorter_Set_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsAngleSorter_Set_Vector2_GameObject_KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### Set(Vector2, GameObject, KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Set values for the sorter.

##### Declaration

```csharp
public void Set(Vector2 position, GameObject forward, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector2 | position | The position to compare against. |
| GameObject | forward | The forward direction to compare with. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsAngleSorter_Set_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsAngleSorter_Set_Vector2_Transform_KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### Set(Vector2, Transform, KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Set values for the sorter.

##### Declaration

```csharp
public void Set(Vector2 position, Transform forward, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector2 | position | The position to compare against. |
| Transform | forward | The forward direction to compare with. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsAngleSorter_Set_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsAngleSorter_Set_Vector2_Vector2_KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### Set(Vector2, Vector2, KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Set values for the sorter.

##### Declaration

```csharp
public void Set(Vector2 position, Vector2 forward, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector2 | position | The position to compare against. |
| Vector2 | forward | The forward direction to compare with. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsAngleSorter_Set_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsAngleSorter_Set_Vector2_Vector3_KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### Set(Vector2, Vector3, KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Set values for the sorter.

##### Declaration

```csharp
public void Set(Vector2 position, Vector3 forward, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector2 | position | The position to compare against. |
| Vector3 | forward | The forward direction to compare with. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsAngleSorter_Set_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsAngleSorter_Set_Vector3_Component_KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### Set(Vector3, Component, KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Set values for the sorter.

##### Declaration

```csharp
public void Set(Vector3 position, Component forward, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector3 | position | The position to compare against. |
| Component | forward | The forward direction to compare with. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsAngleSorter_Set_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsAngleSorter_Set_Vector3_GameObject_KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### Set(Vector3, GameObject, KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Set values for the sorter.

##### Declaration

```csharp
public void Set(Vector3 position, GameObject forward, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector3 | position | The position to compare against. |
| GameObject | forward | The forward direction to compare with. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsAngleSorter_Set_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsAngleSorter_Set_Vector3_Transform_KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### Set(Vector3, Transform, KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Set values for the sorter.

##### Declaration

```csharp
public void Set(Vector3 position, Transform forward, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector3 | position | The position to compare against. |
| Transform | forward | The forward direction to compare with. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsAngleSorter_Set_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsAngleSorter_Set_Vector3_Vector2_KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### Set(Vector3, Vector2, KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Set values for the sorter.

##### Declaration

```csharp
public void Set(Vector3 position, Vector2 forward, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector3 | position | The position to compare against. |
| Vector2 | forward | The forward direction to compare with. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsAngleSorter_Set_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsAngleSorter_Set_Vector3_Vector3_KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__"></a>

#### Set(Vector3, Vector3, KaijuAngleSortMode, Nullable&lt;Boolean&gt;)

Set values for the sorter.

##### Declaration

```csharp
public void Set(Vector3 position, Vector3 forward, KaijuAngleSortMode mode = KaijuAngleSortMode.Magnitude, bool? farthest = null)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector3 | position | The position to compare against. |
| Vector3 | forward | The forward direction to compare with. |
| [KaijuAngleSortMode](KaijuSolutions.Agents.Extensions.KaijuAngleSortMode.md "KaijuAngleSortMode") | mode | How to handle sorting. |
| System.Nullable&lt;System.Boolean&gt; | farthest | How to handle breaking ties by distance. NULL means no tie breaking, false for nearest distance, and true for farthest distance. |

<a id="operators"></a>

### Operators

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsAngleSorter_op_Implicit_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsAngleSorter_op_Implicit_KaijuSolutions_Agents_Extensions_KaijuAgentsAngleSorter__System_Nullable_Vector2_"></a>

#### Implicit(KaijuAgentsAngleSorter to Nullable&lt;Vector2&gt;)

Implicit conversion to a nullable [Vector2](https://docs.unity.com/en-us/engine/latest/script-reference/unityengine/vector2 "Vector2") from the position.

##### Declaration

```csharp
public static implicit operator Vector2? (KaijuAgentsAngleSorter s)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| [KaijuAgentsAngleSorter](KaijuSolutions.Agents.Extensions.KaijuAgentsAngleSorter.md "KaijuAgentsAngleSorter") | s | The sorter. |

##### Returns

| Type | Description |
| --- | --- |
| System.Nullable&lt;Vector2&gt; | The string from the KaijuSolutions.Agents.Extensions.KaijuAgentsAngleSorter.ToString method. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsAngleSorter_op_Implicit_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsAngleSorter_op_Implicit_KaijuSolutions_Agents_Extensions_KaijuAgentsAngleSorter__System_Nullable_Vector3_"></a>

#### Implicit(KaijuAgentsAngleSorter to Nullable&lt;Vector3&gt;)

Implicit conversion to a nullable [Vector3](https://docs.unity.com/en-us/engine/latest/script-reference/unityengine/vector3 "Vector3") from the position.

##### Declaration

```csharp
public static implicit operator Vector3? (KaijuAgentsAngleSorter s)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| [KaijuAgentsAngleSorter](KaijuSolutions.Agents.Extensions.KaijuAgentsAngleSorter.md "KaijuAgentsAngleSorter") | s | The sorter. |

##### Returns

| Type | Description |
| --- | --- |
| System.Nullable&lt;Vector3&gt; | The string from the KaijuSolutions.Agents.Extensions.KaijuAgentsAngleSorter.ToString method. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsAngleSorter_op_Implicit_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsAngleSorter_op_Implicit_KaijuSolutions_Agents_Extensions_KaijuAgentsAngleSorter__System_String"></a>

#### Implicit(KaijuAgentsAngleSorter to String)

Implicit conversion to a string.

##### Declaration

```csharp
public static implicit operator string (KaijuAgentsAngleSorter s)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| [KaijuAgentsAngleSorter](KaijuSolutions.Agents.Extensions.KaijuAgentsAngleSorter.md "KaijuAgentsAngleSorter") | s | The sorter. |

##### Returns

| Type | Description |
| --- | --- |
| System.String | The string from the KaijuSolutions.Agents.Extensions.KaijuAgentsAngleSorter.ToString method. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsAngleSorter_op_Implicit_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsAngleSorter_op_Implicit_KaijuSolutions_Agents_Extensions_KaijuAgentsAngleSorter__Vector2"></a>

#### Implicit(KaijuAgentsAngleSorter to Vector2)

Implicit conversion to a [Vector2](https://docs.unity.com/en-us/engine/latest/script-reference/unityengine/vector2 "Vector2") from the position.

##### Declaration

```csharp
public static implicit operator Vector2(KaijuAgentsAngleSorter s)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| [KaijuAgentsAngleSorter](KaijuSolutions.Agents.Extensions.KaijuAgentsAngleSorter.md "KaijuAgentsAngleSorter") | s | The sorter. |

##### Returns

| Type | Description |
| --- | --- |
| Vector2 | The string from the KaijuSolutions.Agents.Extensions.KaijuAgentsAngleSorter.ToString method. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsAngleSorter_op_Implicit_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsAngleSorter_op_Implicit_KaijuSolutions_Agents_Extensions_KaijuAgentsAngleSorter__Vector3"></a>

#### Implicit(KaijuAgentsAngleSorter to Vector3)

Implicit conversion to a [Vector3](https://docs.unity.com/en-us/engine/latest/script-reference/unityengine/vector3 "Vector3") from the position.

##### Declaration

```csharp
public static implicit operator Vector3(KaijuAgentsAngleSorter s)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| [KaijuAgentsAngleSorter](KaijuSolutions.Agents.Extensions.KaijuAgentsAngleSorter.md "KaijuAgentsAngleSorter") | s | The sorter. |

##### Returns

| Type | Description |
| --- | --- |
| Vector3 | The string from the KaijuSolutions.Agents.Extensions.KaijuAgentsAngleSorter.ToString method. |

<a id="implements"></a>

### Implements

System.Collections.Generic.IComparer&lt;T&gt;

System.Collections.Generic.IComparer&lt;T&gt;

System.Collections.Generic.IComparer&lt;T&gt;

System.Collections.Generic.IComparer&lt;T&gt;

System.Collections.Generic.IComparer&lt;T&gt;