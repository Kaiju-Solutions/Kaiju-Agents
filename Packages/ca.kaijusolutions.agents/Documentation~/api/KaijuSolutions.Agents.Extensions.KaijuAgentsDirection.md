<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDirection"></a>

# Class KaijuAgentsDirection

Extension methods to get the direction along the X and Z axes from one position to another. All three-dimensional vectors will be flattened via methods in [KaijuAgentsFlatten](KaijuSolutions.Agents.Extensions.KaijuAgentsFlatten.md "KaijuAgentsFlatten").

##### Inheritance

System.Object

KaijuAgentsDirection

###### **Namespace**: [KaijuSolutions.Agents.Extensions](KaijuSolutions.Agents.Extensions.md "KaijuSolutions.Agents.Extensions")

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDirection_syntax"></a>

##### Syntax

```csharp
public static class KaijuAgentsDirection
```

<a id="methods"></a>

### Methods

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDirection_Direction_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDirection_Direction_Component_Component_"></a>

#### Direction(Component, Component)

The direction from this position to another position.

##### Declaration

```csharp
public static Vector2 Direction(this Component self, Component other)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Component | self | This position. |
| Component | other | The other position. |

##### Returns

| Type | Description |
| --- | --- |
| Vector2 | The direction from this position to another position. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDirection_Direction_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDirection_Direction_Component_GameObject_"></a>

#### Direction(Component, GameObject)

The direction from this position to another position.

##### Declaration

```csharp
public static Vector2 Direction(this Component self, GameObject other)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Component | self | This position. |
| GameObject | other | The other position. |

##### Returns

| Type | Description |
| --- | --- |
| Vector2 | The direction from this position to another position. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDirection_Direction_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDirection_Direction_Component_Transform_"></a>

#### Direction(Component, Transform)

The direction from this position to another position.

##### Declaration

```csharp
public static Vector2 Direction(this Component self, Transform other)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Component | self | This position. |
| Transform | other | The other position. |

##### Returns

| Type | Description |
| --- | --- |
| Vector2 | The direction from this position to another position. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDirection_Direction_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDirection_Direction_Component_Vector2_"></a>

#### Direction(Component, Vector2)

The direction from this position to another position.

##### Declaration

```csharp
public static Vector2 Direction(this Component self, Vector2 other)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Component | self | This position. |
| Vector2 | other | The other position. |

##### Returns

| Type | Description |
| --- | --- |
| Vector2 | The direction from this position to another position. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDirection_Direction_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDirection_Direction_Component_Vector3_"></a>

#### Direction(Component, Vector3)

The direction from this position to another position.

##### Declaration

```csharp
public static Vector2 Direction(this Component self, Vector3 other)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Component | self | This position. |
| Vector3 | other | The other position. |

##### Returns

| Type | Description |
| --- | --- |
| Vector2 | The direction from this position to another position. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDirection_Direction_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDirection_Direction_GameObject_Component_"></a>

#### Direction(GameObject, Component)

The direction from this position to another position.

##### Declaration

```csharp
public static Vector2 Direction(this GameObject self, Component other)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| GameObject | self | This position. |
| Component | other | The other position. |

##### Returns

| Type | Description |
| --- | --- |
| Vector2 | The direction from this position to another position. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDirection_Direction_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDirection_Direction_GameObject_GameObject_"></a>

#### Direction(GameObject, GameObject)

The direction from this position to another position.

##### Declaration

```csharp
public static Vector2 Direction(this GameObject self, GameObject other)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| GameObject | self | This position. |
| GameObject | other | The other position. |

##### Returns

| Type | Description |
| --- | --- |
| Vector2 | The direction from this position to another position. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDirection_Direction_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDirection_Direction_GameObject_Transform_"></a>

#### Direction(GameObject, Transform)

The direction from this position to another position.

##### Declaration

```csharp
public static Vector2 Direction(this GameObject self, Transform other)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| GameObject | self | This position. |
| Transform | other | The other position. |

##### Returns

| Type | Description |
| --- | --- |
| Vector2 | The direction from this position to another position. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDirection_Direction_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDirection_Direction_GameObject_Vector2_"></a>

#### Direction(GameObject, Vector2)

The direction from this position to another position.

##### Declaration

```csharp
public static Vector2 Direction(this GameObject self, Vector2 other)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| GameObject | self | This position. |
| Vector2 | other | The other position. |

##### Returns

| Type | Description |
| --- | --- |
| Vector2 | The direction from this position to another position. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDirection_Direction_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDirection_Direction_GameObject_Vector3_"></a>

#### Direction(GameObject, Vector3)

The direction from this position to another position.

##### Declaration

```csharp
public static Vector2 Direction(this GameObject self, Vector3 other)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| GameObject | self | This position. |
| Vector3 | other | The other position. |

##### Returns

| Type | Description |
| --- | --- |
| Vector2 | The direction from this position to another position. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDirection_Direction_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDirection_Direction_Transform_Component_"></a>

#### Direction(Transform, Component)

The direction from this position to another position.

##### Declaration

```csharp
public static Vector2 Direction(this Transform self, Component other)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Transform | self | This position. |
| Component | other | The other position. |

##### Returns

| Type | Description |
| --- | --- |
| Vector2 | The direction from this position to another position. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDirection_Direction_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDirection_Direction_Transform_GameObject_"></a>

#### Direction(Transform, GameObject)

The direction from this position to another position.

##### Declaration

```csharp
public static Vector2 Direction(this Transform self, GameObject other)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Transform | self | This position. |
| GameObject | other | The other position. |

##### Returns

| Type | Description |
| --- | --- |
| Vector2 | The direction from this position to another position. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDirection_Direction_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDirection_Direction_Transform_Transform_"></a>

#### Direction(Transform, Transform)

The direction from this position to another position.

##### Declaration

```csharp
public static Vector2 Direction(this Transform self, Transform other)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Transform | self | This position. |
| Transform | other | The other position. |

##### Returns

| Type | Description |
| --- | --- |
| Vector2 | The direction from this position to another position. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDirection_Direction_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDirection_Direction_Transform_Vector2_"></a>

#### Direction(Transform, Vector2)

The direction from this position to another position.

##### Declaration

```csharp
public static Vector2 Direction(this Transform self, Vector2 other)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Transform | self | This position. |
| Vector2 | other | The other position. |

##### Returns

| Type | Description |
| --- | --- |
| Vector2 | The direction from this position to another position. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDirection_Direction_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDirection_Direction_Transform_Vector3_"></a>

#### Direction(Transform, Vector3)

The direction from this position to another position.

##### Declaration

```csharp
public static Vector2 Direction(this Transform self, Vector3 other)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Transform | self | This position. |
| Vector3 | other | The other position. |

##### Returns

| Type | Description |
| --- | --- |
| Vector2 | The direction from this position to another position. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDirection_Direction_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDirection_Direction_Vector2_Component_"></a>

#### Direction(Vector2, Component)

The direction from this position to another position.

##### Declaration

```csharp
public static Vector2 Direction(this Vector2 self, Component other)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector2 | self | This position. |
| Component | other | The other position. |

##### Returns

| Type | Description |
| --- | --- |
| Vector2 | The direction from this position to another position. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDirection_Direction_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDirection_Direction_Vector2_GameObject_"></a>

#### Direction(Vector2, GameObject)

The direction from this position to another position.

##### Declaration

```csharp
public static Vector2 Direction(this Vector2 self, GameObject other)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector2 | self | This position. |
| GameObject | other | The other position. |

##### Returns

| Type | Description |
| --- | --- |
| Vector2 | The direction from this position to another position. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDirection_Direction_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDirection_Direction_Vector2_Transform_"></a>

#### Direction(Vector2, Transform)

The direction from this position to another position.

##### Declaration

```csharp
public static Vector2 Direction(this Vector2 self, Transform other)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector2 | self | This position. |
| Transform | other | The other position. |

##### Returns

| Type | Description |
| --- | --- |
| Vector2 | The direction from this position to another position. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDirection_Direction_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDirection_Direction_Vector2_Vector2_"></a>

#### Direction(Vector2, Vector2)

The direction from this position to another position.

##### Declaration

```csharp
public static Vector2 Direction(this Vector2 self, Vector2 other)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector2 | self | This position. |
| Vector2 | other | The other position. |

##### Returns

| Type | Description |
| --- | --- |
| Vector2 | The direction from this position to another position. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDirection_Direction_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDirection_Direction_Vector2_Vector3_"></a>

#### Direction(Vector2, Vector3)

The direction from this position to another position.

##### Declaration

```csharp
public static Vector2 Direction(this Vector2 self, Vector3 other)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector2 | self | This position. |
| Vector3 | other | The other position. |

##### Returns

| Type | Description |
| --- | --- |
| Vector2 | The direction from this position to another position. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDirection_Direction_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDirection_Direction_Vector3_Component_"></a>

#### Direction(Vector3, Component)

The direction from this position to another position.

##### Declaration

```csharp
public static Vector2 Direction(this Vector3 self, Component other)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector3 | self | This position. |
| Component | other | The other position. |

##### Returns

| Type | Description |
| --- | --- |
| Vector2 | The direction from this position to another position. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDirection_Direction_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDirection_Direction_Vector3_GameObject_"></a>

#### Direction(Vector3, GameObject)

The direction from this position to another position.

##### Declaration

```csharp
public static Vector2 Direction(this Vector3 self, GameObject other)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector3 | self | This position. |
| GameObject | other | The other position. |

##### Returns

| Type | Description |
| --- | --- |
| Vector2 | The direction from this position to another position. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDirection_Direction_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDirection_Direction_Vector3_Transform_"></a>

#### Direction(Vector3, Transform)

The direction from this position to another position.

##### Declaration

```csharp
public static Vector2 Direction(this Vector3 self, Transform other)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector3 | self | This position. |
| Transform | other | The other position. |

##### Returns

| Type | Description |
| --- | --- |
| Vector2 | The direction from this position to another position. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDirection_Direction_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDirection_Direction_Vector3_Vector2_"></a>

#### Direction(Vector3, Vector2)

The direction from this position to another position.

##### Declaration

```csharp
public static Vector2 Direction(this Vector3 self, Vector2 other)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector3 | self | This position. |
| Vector2 | other | The other position. |

##### Returns

| Type | Description |
| --- | --- |
| Vector2 | The direction from this position to another position. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDirection_Direction_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsDirection_Direction_Vector3_Vector3_"></a>

#### Direction(Vector3, Vector3)

The direction from this position to another position.

##### Declaration

```csharp
public static Vector2 Direction(this Vector3 self, Vector3 other)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector3 | self | This position. |
| Vector3 | other | The other position. |

##### Returns

| Type | Description |
| --- | --- |
| Vector2 | The direction from this position to another position. |