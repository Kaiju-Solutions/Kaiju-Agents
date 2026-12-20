<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsBetween3"></a>

# Class KaijuAgentsBetween3

Extension methods to see if points are between two given distances of each other along all three axes. These methods are inclusive of the distances to check. Any [Vector2](https://docs.unity.com/en-us/engine/latest/script-reference/unityengine/vector2 "Vector2") values will be expanded via the [Expand(Vector2)](KaijuSolutions.Agents.Extensions.KaijuAgentsExpand.md#KaijuSolutions_Agents_Extensions_KaijuAgentsExpand_Expand_Vector2_ "KaijuAgentsExpand.Expand(Vector2);") method.

##### Inheritance

System.Object

KaijuAgentsBetween3

###### **Namespace**: [KaijuSolutions.Agents.Extensions](KaijuSolutions.Agents.Extensions.md "KaijuSolutions.Agents.Extensions")

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsBetween3_syntax"></a>

##### Syntax

```csharp
public static class KaijuAgentsBetween3
```

<a id="methods"></a>

### Methods

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsBetween3_Between3_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsBetween3_Between3_Component_Component_System_Single_System_Single_"></a>

#### Between3(Component, Component, Single, Single)

If this is between two distances to another position.

##### Declaration

```csharp
public static bool Between3(this Component self, Component other, float minimum, float maximum)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Component | self | This position. |
| Component | other | The other position. |
| System.Single | minimum | The minimum distance. |
| System.Single | maximum | The maximum distance. |

##### Returns

| Type | Description |
| --- | --- |
| System.Boolean | If this is between two distances to another position. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsBetween3_Between3_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsBetween3_Between3_Component_GameObject_System_Single_System_Single_"></a>

#### Between3(Component, GameObject, Single, Single)

If this is between two distances to another position.

##### Declaration

```csharp
public static bool Between3(this Component self, GameObject other, float minimum, float maximum)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Component | self | This position. |
| GameObject | other | The other position. |
| System.Single | minimum | The minimum distance. |
| System.Single | maximum | The maximum distance. |

##### Returns

| Type | Description |
| --- | --- |
| System.Boolean | If this is between two distances to another position. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsBetween3_Between3_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsBetween3_Between3_Component_Transform_System_Single_System_Single_"></a>

#### Between3(Component, Transform, Single, Single)

If this is between two distances to another position.

##### Declaration

```csharp
public static bool Between3(this Component self, Transform other, float minimum, float maximum)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Component | self | This position. |
| Transform | other | The other position. |
| System.Single | minimum | The minimum distance. |
| System.Single | maximum | The maximum distance. |

##### Returns

| Type | Description |
| --- | --- |
| System.Boolean | If this is between two distances to another position. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsBetween3_Between3_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsBetween3_Between3_Component_Vector2_System_Single_System_Single_"></a>

#### Between3(Component, Vector2, Single, Single)

If this is between two distances to another position.

##### Declaration

```csharp
public static bool Between3(this Component self, Vector2 other, float minimum, float maximum)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Component | self | This position. |
| Vector2 | other | The other position. |
| System.Single | minimum | The minimum distance. |
| System.Single | maximum | The maximum distance. |

##### Returns

| Type | Description |
| --- | --- |
| System.Boolean | If this is between two distances to another position. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsBetween3_Between3_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsBetween3_Between3_Component_Vector3_System_Single_System_Single_"></a>

#### Between3(Component, Vector3, Single, Single)

If this is between two distances to another position.

##### Declaration

```csharp
public static bool Between3(this Component self, Vector3 other, float minimum, float maximum)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Component | self | This position. |
| Vector3 | other | The other position. |
| System.Single | minimum | The minimum distance. |
| System.Single | maximum | The maximum distance. |

##### Returns

| Type | Description |
| --- | --- |
| System.Boolean | If this is between two distances to another position. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsBetween3_Between3_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsBetween3_Between3_GameObject_Component_System_Single_System_Single_"></a>

#### Between3(GameObject, Component, Single, Single)

If this is between two distances to another position.

##### Declaration

```csharp
public static bool Between3(this GameObject self, Component other, float minimum, float maximum)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| GameObject | self | This position. |
| Component | other | The other position. |
| System.Single | minimum | The minimum distance. |
| System.Single | maximum | The maximum distance. |

##### Returns

| Type | Description |
| --- | --- |
| System.Boolean | If this is between two distances to another position. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsBetween3_Between3_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsBetween3_Between3_GameObject_GameObject_System_Single_System_Single_"></a>

#### Between3(GameObject, GameObject, Single, Single)

If this is between two distances to another position.

##### Declaration

```csharp
public static bool Between3(this GameObject self, GameObject other, float minimum, float maximum)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| GameObject | self | This position. |
| GameObject | other | The other position. |
| System.Single | minimum | The minimum distance. |
| System.Single | maximum | The maximum distance. |

##### Returns

| Type | Description |
| --- | --- |
| System.Boolean | If this is between two distances to another position. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsBetween3_Between3_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsBetween3_Between3_GameObject_Transform_System_Single_System_Single_"></a>

#### Between3(GameObject, Transform, Single, Single)

If this is between two distances to another position.

##### Declaration

```csharp
public static bool Between3(this GameObject self, Transform other, float minimum, float maximum)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| GameObject | self | This position. |
| Transform | other | The other position. |
| System.Single | minimum | The minimum distance. |
| System.Single | maximum | The maximum distance. |

##### Returns

| Type | Description |
| --- | --- |
| System.Boolean | If this is between two distances to another position. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsBetween3_Between3_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsBetween3_Between3_GameObject_Vector2_System_Single_System_Single_"></a>

#### Between3(GameObject, Vector2, Single, Single)

If this is between two distances to another position.

##### Declaration

```csharp
public static bool Between3(this GameObject self, Vector2 other, float minimum, float maximum)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| GameObject | self | This position. |
| Vector2 | other | The other position. |
| System.Single | minimum | The minimum distance. |
| System.Single | maximum | The maximum distance. |

##### Returns

| Type | Description |
| --- | --- |
| System.Boolean | If this is between two distances to another position. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsBetween3_Between3_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsBetween3_Between3_GameObject_Vector3_System_Single_System_Single_"></a>

#### Between3(GameObject, Vector3, Single, Single)

If this is between two distances to another position.

##### Declaration

```csharp
public static bool Between3(this GameObject self, Vector3 other, float minimum, float maximum)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| GameObject | self | This position. |
| Vector3 | other | The other position. |
| System.Single | minimum | The minimum distance. |
| System.Single | maximum | The maximum distance. |

##### Returns

| Type | Description |
| --- | --- |
| System.Boolean | If this is between two distances to another position. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsBetween3_Between3_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsBetween3_Between3_Transform_Component_System_Single_System_Single_"></a>

#### Between3(Transform, Component, Single, Single)

If this is between two distances to another position.

##### Declaration

```csharp
public static bool Between3(this Transform self, Component other, float minimum, float maximum)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Transform | self | This position. |
| Component | other | The other position. |
| System.Single | minimum | The minimum distance. |
| System.Single | maximum | The maximum distance. |

##### Returns

| Type | Description |
| --- | --- |
| System.Boolean | If this is between two distances to another position. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsBetween3_Between3_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsBetween3_Between3_Transform_GameObject_System_Single_System_Single_"></a>

#### Between3(Transform, GameObject, Single, Single)

If this is between two distances to another position.

##### Declaration

```csharp
public static bool Between3(this Transform self, GameObject other, float minimum, float maximum)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Transform | self | This position. |
| GameObject | other | The other position. |
| System.Single | minimum | The minimum distance. |
| System.Single | maximum | The maximum distance. |

##### Returns

| Type | Description |
| --- | --- |
| System.Boolean | If this is between two distances to another position. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsBetween3_Between3_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsBetween3_Between3_Transform_Transform_System_Single_System_Single_"></a>

#### Between3(Transform, Transform, Single, Single)

If this is between two distances to another position.

##### Declaration

```csharp
public static bool Between3(this Transform self, Transform other, float minimum, float maximum)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Transform | self | This position. |
| Transform | other | The other position. |
| System.Single | minimum | The minimum distance. |
| System.Single | maximum | The maximum distance. |

##### Returns

| Type | Description |
| --- | --- |
| System.Boolean | If this is between two distances to another position. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsBetween3_Between3_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsBetween3_Between3_Transform_Vector2_System_Single_System_Single_"></a>

#### Between3(Transform, Vector2, Single, Single)

If this is between two distances to another position.

##### Declaration

```csharp
public static bool Between3(this Transform self, Vector2 other, float minimum, float maximum)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Transform | self | This position. |
| Vector2 | other | The other position. |
| System.Single | minimum | The minimum distance. |
| System.Single | maximum | The maximum distance. |

##### Returns

| Type | Description |
| --- | --- |
| System.Boolean | If this is between two distances to another position. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsBetween3_Between3_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsBetween3_Between3_Transform_Vector3_System_Single_System_Single_"></a>

#### Between3(Transform, Vector3, Single, Single)

If this is between two distances to another position.

##### Declaration

```csharp
public static bool Between3(this Transform self, Vector3 other, float minimum, float maximum)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Transform | self | This position. |
| Vector3 | other | The other position. |
| System.Single | minimum | The minimum distance. |
| System.Single | maximum | The maximum distance. |

##### Returns

| Type | Description |
| --- | --- |
| System.Boolean | If this is between two distances to another position. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsBetween3_Between3_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsBetween3_Between3_Vector2_Component_System_Single_System_Single_"></a>

#### Between3(Vector2, Component, Single, Single)

If this is between two distances to another position.

##### Declaration

```csharp
public static bool Between3(this Vector2 self, Component other, float minimum, float maximum)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector2 | self | This position. |
| Component | other | The other position. |
| System.Single | minimum | The minimum distance. |
| System.Single | maximum | The maximum distance. |

##### Returns

| Type | Description |
| --- | --- |
| System.Boolean | If this is between two distances to another position. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsBetween3_Between3_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsBetween3_Between3_Vector2_GameObject_System_Single_System_Single_"></a>

#### Between3(Vector2, GameObject, Single, Single)

If this is between two distances to another position.

##### Declaration

```csharp
public static bool Between3(this Vector2 self, GameObject other, float minimum, float maximum)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector2 | self | This position. |
| GameObject | other | The other position. |
| System.Single | minimum | The minimum distance. |
| System.Single | maximum | The maximum distance. |

##### Returns

| Type | Description |
| --- | --- |
| System.Boolean | If this is between two distances to another position. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsBetween3_Between3_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsBetween3_Between3_Vector2_Transform_System_Single_System_Single_"></a>

#### Between3(Vector2, Transform, Single, Single)

If this is between two distances to another position.

##### Declaration

```csharp
public static bool Between3(this Vector2 self, Transform other, float minimum, float maximum)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector2 | self | This position. |
| Transform | other | The other position. |
| System.Single | minimum | The minimum distance. |
| System.Single | maximum | The maximum distance. |

##### Returns

| Type | Description |
| --- | --- |
| System.Boolean | If this is between two distances to another position. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsBetween3_Between3_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsBetween3_Between3_Vector2_Vector3_System_Single_System_Single_"></a>

#### Between3(Vector2, Vector3, Single, Single)

If this is between two distances to another position.

##### Declaration

```csharp
public static bool Between3(this Vector2 self, Vector3 other, float minimum, float maximum)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector2 | self | This position. |
| Vector3 | other | The other position. |
| System.Single | minimum | The minimum distance. |
| System.Single | maximum | The maximum distance. |

##### Returns

| Type | Description |
| --- | --- |
| System.Boolean | If this is between two distances to another position. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsBetween3_Between3_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsBetween3_Between3_Vector3_Component_System_Single_System_Single_"></a>

#### Between3(Vector3, Component, Single, Single)

If this is between two distances to another position.

##### Declaration

```csharp
public static bool Between3(this Vector3 self, Component other, float minimum, float maximum)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector3 | self | This position. |
| Component | other | The other position. |
| System.Single | minimum | The minimum distance. |
| System.Single | maximum | The maximum distance. |

##### Returns

| Type | Description |
| --- | --- |
| System.Boolean | If this is between two distances to another position. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsBetween3_Between3_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsBetween3_Between3_Vector3_GameObject_System_Single_System_Single_"></a>

#### Between3(Vector3, GameObject, Single, Single)

If this is between two distances to another position.

##### Declaration

```csharp
public static bool Between3(this Vector3 self, GameObject other, float minimum, float maximum)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector3 | self | This position. |
| GameObject | other | The other position. |
| System.Single | minimum | The minimum distance. |
| System.Single | maximum | The maximum distance. |

##### Returns

| Type | Description |
| --- | --- |
| System.Boolean | If this is between two distances to another position. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsBetween3_Between3_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsBetween3_Between3_Vector3_Transform_System_Single_System_Single_"></a>

#### Between3(Vector3, Transform, Single, Single)

If this is between two distances to another position.

##### Declaration

```csharp
public static bool Between3(this Vector3 self, Transform other, float minimum, float maximum)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector3 | self | This position. |
| Transform | other | The other position. |
| System.Single | minimum | The minimum distance. |
| System.Single | maximum | The maximum distance. |

##### Returns

| Type | Description |
| --- | --- |
| System.Boolean | If this is between two distances to another position. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsBetween3_Between3_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsBetween3_Between3_Vector3_Vector2_System_Single_System_Single_"></a>

#### Between3(Vector3, Vector2, Single, Single)

If this is between two distances to another position.

##### Declaration

```csharp
public static bool Between3(this Vector3 self, Vector2 other, float minimum, float maximum)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector3 | self | This position. |
| Vector2 | other | The other position. |
| System.Single | minimum | The minimum distance. |
| System.Single | maximum | The maximum distance. |

##### Returns

| Type | Description |
| --- | --- |
| System.Boolean | If this is between two distances to another position. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsBetween3_Between3_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsBetween3_Between3_Vector3_Vector3_System_Single_System_Single_"></a>

#### Between3(Vector3, Vector3, Single, Single)

If this is between two distances to another position.

##### Declaration

```csharp
public static bool Between3(this Vector3 self, Vector3 other, float minimum, float maximum)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector3 | self | This position. |
| Vector3 | other | The other position. |
| System.Single | minimum | The minimum distance. |
| System.Single | maximum | The maximum distance. |

##### Returns

| Type | Description |
| --- | --- |
| System.Boolean | If this is between two distances to another position. |