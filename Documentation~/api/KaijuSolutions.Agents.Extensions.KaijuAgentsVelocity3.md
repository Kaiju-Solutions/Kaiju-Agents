<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsVelocity3"></a>

# Class KaijuAgentsVelocity3

Extension methods to get the velocity at which an object is travelling along all three axes. Methods without a delta time value will use Time.deltaTime. Any [Vector2](https://docs.unity.com/en-us/engine/latest/script-reference/unityengine/vector2 "Vector2") values will be expanded via the [Expand(Vector2)](KaijuSolutions.Agents.Extensions.KaijuAgentsExpand.md#KaijuSolutions_Agents_Extensions_KaijuAgentsExpand_Expand_Vector2_ "KaijuAgentsExpand.Expand(Vector2);") method.

##### Inheritance

System.Object

KaijuAgentsVelocity3

###### **Namespace**: [KaijuSolutions.Agents.Extensions](KaijuSolutions.Agents.Extensions.md "KaijuSolutions.Agents.Extensions")

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsVelocity3_syntax"></a>

##### Syntax

```csharp
public static class KaijuAgentsVelocity3
```

<a id="methods"></a>

### Methods

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsVelocity3_Velocity3_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsVelocity3_Velocity3_Component_Component_"></a>

#### Velocity3(Component, Component)

The current velocity based on the time it took to move from a previous position.

##### Declaration

```csharp
public static Vector3 Velocity3(this Component current, Component previous)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Component | current | The current position. |
| Component | previous | The previous position. |

##### Returns

| Type | Description |
| --- | --- |
| Vector3 | The current speed based on the time it took to move from a previous position. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsVelocity3_Velocity3_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsVelocity3_Velocity3_Component_Component_System_Single_"></a>

#### Velocity3(Component, Component, Single)

The current velocity based on the time it took to move from a previous position.

##### Declaration

```csharp
public static Vector3 Velocity3(this Component current, Component previous, float delta)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Component | current | The current position. |
| Component | previous | The previous position. |
| System.Single | delta | The time since the last position. |

##### Returns

| Type | Description |
| --- | --- |
| Vector3 | The current speed based on the time it took to move from a previous position. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsVelocity3_Velocity3_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsVelocity3_Velocity3_Component_GameObject_"></a>

#### Velocity3(Component, GameObject)

The current velocity based on the time it took to move from a previous position.

##### Declaration

```csharp
public static Vector3 Velocity3(this Component current, GameObject previous)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Component | current | The current position. |
| GameObject | previous | The previous position. |

##### Returns

| Type | Description |
| --- | --- |
| Vector3 | The current speed based on the time it took to move from a previous position. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsVelocity3_Velocity3_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsVelocity3_Velocity3_Component_GameObject_System_Single_"></a>

#### Velocity3(Component, GameObject, Single)

The current velocity based on the time it took to move from a previous position.

##### Declaration

```csharp
public static Vector3 Velocity3(this Component current, GameObject previous, float delta)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Component | current | The current position. |
| GameObject | previous | The previous position. |
| System.Single | delta | The time since the last position. |

##### Returns

| Type | Description |
| --- | --- |
| Vector3 | The current speed based on the time it took to move from a previous position. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsVelocity3_Velocity3_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsVelocity3_Velocity3_Component_Transform_"></a>

#### Velocity3(Component, Transform)

The current velocity based on the time it took to move from a previous position.

##### Declaration

```csharp
public static Vector3 Velocity3(this Component current, Transform previous)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Component | current | The current position. |
| Transform | previous | The previous position. |

##### Returns

| Type | Description |
| --- | --- |
| Vector3 | The current speed based on the time it took to move from a previous position. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsVelocity3_Velocity3_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsVelocity3_Velocity3_Component_Transform_System_Single_"></a>

#### Velocity3(Component, Transform, Single)

The current velocity based on the time it took to move from a previous position.

##### Declaration

```csharp
public static Vector3 Velocity3(this Component current, Transform previous, float delta)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Component | current | The current position. |
| Transform | previous | The previous position. |
| System.Single | delta | The time since the last position. |

##### Returns

| Type | Description |
| --- | --- |
| Vector3 | The current speed based on the time it took to move from a previous position. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsVelocity3_Velocity3_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsVelocity3_Velocity3_Component_Vector2_"></a>

#### Velocity3(Component, Vector2)

The current velocity based on the time it took to move from a previous position.

##### Declaration

```csharp
public static Vector3 Velocity3(this Component current, Vector2 previous)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Component | current | The current position. |
| Vector2 | previous | The previous position. |

##### Returns

| Type | Description |
| --- | --- |
| Vector3 | The current speed based on the time it took to move from a previous position. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsVelocity3_Velocity3_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsVelocity3_Velocity3_Component_Vector2_System_Single_"></a>

#### Velocity3(Component, Vector2, Single)

The current velocity based on the time it took to move from a previous position.

##### Declaration

```csharp
public static Vector3 Velocity3(this Component current, Vector2 previous, float delta)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Component | current | The current position. |
| Vector2 | previous | The previous position. |
| System.Single | delta | The time since the last position. |

##### Returns

| Type | Description |
| --- | --- |
| Vector3 | The current speed based on the time it took to move from a previous position. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsVelocity3_Velocity3_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsVelocity3_Velocity3_Component_Vector3_"></a>

#### Velocity3(Component, Vector3)

The current velocity based on the time it took to move from a previous position.

##### Declaration

```csharp
public static Vector3 Velocity3(this Component current, Vector3 previous)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Component | current | The current position. |
| Vector3 | previous | The previous position. |

##### Returns

| Type | Description |
| --- | --- |
| Vector3 | The current speed based on the time it took to move from a previous position. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsVelocity3_Velocity3_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsVelocity3_Velocity3_Component_Vector3_System_Single_"></a>

#### Velocity3(Component, Vector3, Single)

The current velocity based on the time it took to move from a previous position.

##### Declaration

```csharp
public static Vector3 Velocity3(this Component current, Vector3 previous, float delta)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Component | current | The current position. |
| Vector3 | previous | The previous position. |
| System.Single | delta | The time since the last position. |

##### Returns

| Type | Description |
| --- | --- |
| Vector3 | The current speed based on the time it took to move from a previous position. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsVelocity3_Velocity3_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsVelocity3_Velocity3_GameObject_Component_"></a>

#### Velocity3(GameObject, Component)

The current velocity based on the time it took to move from a previous position.

##### Declaration

```csharp
public static Vector3 Velocity3(this GameObject current, Component previous)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| GameObject | current | The current position. |
| Component | previous | The previous position. |

##### Returns

| Type | Description |
| --- | --- |
| Vector3 | The current speed based on the time it took to move from a previous position. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsVelocity3_Velocity3_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsVelocity3_Velocity3_GameObject_Component_System_Single_"></a>

#### Velocity3(GameObject, Component, Single)

The current velocity based on the time it took to move from a previous position.

##### Declaration

```csharp
public static Vector3 Velocity3(this GameObject current, Component previous, float delta)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| GameObject | current | The current position. |
| Component | previous | The previous position. |
| System.Single | delta | The time since the last position. |

##### Returns

| Type | Description |
| --- | --- |
| Vector3 | The current speed based on the time it took to move from a previous position. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsVelocity3_Velocity3_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsVelocity3_Velocity3_GameObject_GameObject_"></a>

#### Velocity3(GameObject, GameObject)

The current velocity based on the time it took to move from a previous position.

##### Declaration

```csharp
public static Vector3 Velocity3(this GameObject current, GameObject previous)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| GameObject | current | The current position. |
| GameObject | previous | The previous position. |

##### Returns

| Type | Description |
| --- | --- |
| Vector3 | The current speed based on the time it took to move from a previous position. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsVelocity3_Velocity3_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsVelocity3_Velocity3_GameObject_GameObject_System_Single_"></a>

#### Velocity3(GameObject, GameObject, Single)

The current velocity based on the time it took to move from a previous position.

##### Declaration

```csharp
public static Vector3 Velocity3(this GameObject current, GameObject previous, float delta)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| GameObject | current | The current position. |
| GameObject | previous | The previous position. |
| System.Single | delta | The time since the last position. |

##### Returns

| Type | Description |
| --- | --- |
| Vector3 | The current speed based on the time it took to move from a previous position. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsVelocity3_Velocity3_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsVelocity3_Velocity3_GameObject_Transform_"></a>

#### Velocity3(GameObject, Transform)

The current velocity based on the time it took to move from a previous position.

##### Declaration

```csharp
public static Vector3 Velocity3(this GameObject current, Transform previous)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| GameObject | current | The current position. |
| Transform | previous | The previous position. |

##### Returns

| Type | Description |
| --- | --- |
| Vector3 | The current speed based on the time it took to move from a previous position. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsVelocity3_Velocity3_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsVelocity3_Velocity3_GameObject_Transform_System_Single_"></a>

#### Velocity3(GameObject, Transform, Single)

The current velocity based on the time it took to move from a previous position.

##### Declaration

```csharp
public static Vector3 Velocity3(this GameObject current, Transform previous, float delta)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| GameObject | current | The current position. |
| Transform | previous | The previous position. |
| System.Single | delta | The time since the last position. |

##### Returns

| Type | Description |
| --- | --- |
| Vector3 | The current speed based on the time it took to move from a previous position. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsVelocity3_Velocity3_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsVelocity3_Velocity3_GameObject_Vector2_"></a>

#### Velocity3(GameObject, Vector2)

The current velocity based on the time it took to move from a previous position.

##### Declaration

```csharp
public static Vector3 Velocity3(this GameObject current, Vector2 previous)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| GameObject | current | The current position. |
| Vector2 | previous | The previous position. |

##### Returns

| Type | Description |
| --- | --- |
| Vector3 | The current speed based on the time it took to move from a previous position. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsVelocity3_Velocity3_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsVelocity3_Velocity3_GameObject_Vector2_System_Single_"></a>

#### Velocity3(GameObject, Vector2, Single)

The current velocity based on the time it took to move from a previous position.

##### Declaration

```csharp
public static Vector3 Velocity3(this GameObject current, Vector2 previous, float delta)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| GameObject | current | The current position. |
| Vector2 | previous | The previous position. |
| System.Single | delta | The time since the last position. |

##### Returns

| Type | Description |
| --- | --- |
| Vector3 | The current speed based on the time it took to move from a previous position. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsVelocity3_Velocity3_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsVelocity3_Velocity3_GameObject_Vector3_"></a>

#### Velocity3(GameObject, Vector3)

The current velocity based on the time it took to move from a previous position.

##### Declaration

```csharp
public static Vector3 Velocity3(this GameObject current, Vector3 previous)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| GameObject | current | The current position. |
| Vector3 | previous | The previous position. |

##### Returns

| Type | Description |
| --- | --- |
| Vector3 | The current speed based on the time it took to move from a previous position. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsVelocity3_Velocity3_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsVelocity3_Velocity3_GameObject_Vector3_System_Single_"></a>

#### Velocity3(GameObject, Vector3, Single)

The current velocity based on the time it took to move from a previous position.

##### Declaration

```csharp
public static Vector3 Velocity3(this GameObject current, Vector3 previous, float delta)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| GameObject | current | The current position. |
| Vector3 | previous | The previous position. |
| System.Single | delta | The time since the last position. |

##### Returns

| Type | Description |
| --- | --- |
| Vector3 | The current speed based on the time it took to move from a previous position. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsVelocity3_Velocity3_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsVelocity3_Velocity3_Transform_Component_"></a>

#### Velocity3(Transform, Component)

The current velocity based on the time it took to move from a previous position.

##### Declaration

```csharp
public static Vector3 Velocity3(this Transform current, Component previous)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Transform | current | The current position. |
| Component | previous | The previous position. |

##### Returns

| Type | Description |
| --- | --- |
| Vector3 | The current speed based on the time it took to move from a previous position. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsVelocity3_Velocity3_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsVelocity3_Velocity3_Transform_Component_System_Single_"></a>

#### Velocity3(Transform, Component, Single)

The current velocity based on the time it took to move from a previous position.

##### Declaration

```csharp
public static Vector3 Velocity3(this Transform current, Component previous, float delta)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Transform | current | The current position. |
| Component | previous | The previous position. |
| System.Single | delta | The time since the last position. |

##### Returns

| Type | Description |
| --- | --- |
| Vector3 | The current speed based on the time it took to move from a previous position. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsVelocity3_Velocity3_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsVelocity3_Velocity3_Transform_GameObject_"></a>

#### Velocity3(Transform, GameObject)

The current velocity based on the time it took to move from a previous position.

##### Declaration

```csharp
public static Vector3 Velocity3(this Transform current, GameObject previous)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Transform | current | The current position. |
| GameObject | previous | The previous position. |

##### Returns

| Type | Description |
| --- | --- |
| Vector3 | The current speed based on the time it took to move from a previous position. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsVelocity3_Velocity3_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsVelocity3_Velocity3_Transform_GameObject_System_Single_"></a>

#### Velocity3(Transform, GameObject, Single)

The current velocity based on the time it took to move from a previous position.

##### Declaration

```csharp
public static Vector3 Velocity3(this Transform current, GameObject previous, float delta)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Transform | current | The current position. |
| GameObject | previous | The previous position. |
| System.Single | delta | The time since the last position. |

##### Returns

| Type | Description |
| --- | --- |
| Vector3 | The current speed based on the time it took to move from a previous position. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsVelocity3_Velocity3_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsVelocity3_Velocity3_Transform_Transform_"></a>

#### Velocity3(Transform, Transform)

The current velocity based on the time it took to move from a previous position.

##### Declaration

```csharp
public static Vector3 Velocity3(this Transform current, Transform previous)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Transform | current | The current position. |
| Transform | previous | The previous position. |

##### Returns

| Type | Description |
| --- | --- |
| Vector3 | The current speed based on the time it took to move from a previous position. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsVelocity3_Velocity3_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsVelocity3_Velocity3_Transform_Transform_System_Single_"></a>

#### Velocity3(Transform, Transform, Single)

The current velocity based on the time it took to move from a previous position.

##### Declaration

```csharp
public static Vector3 Velocity3(this Transform current, Transform previous, float delta)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Transform | current | The current position. |
| Transform | previous | The previous position. |
| System.Single | delta | The time since the last position. |

##### Returns

| Type | Description |
| --- | --- |
| Vector3 | The current speed based on the time it took to move from a previous position. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsVelocity3_Velocity3_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsVelocity3_Velocity3_Transform_Vector2_"></a>

#### Velocity3(Transform, Vector2)

The current velocity based on the time it took to move from a previous position.

##### Declaration

```csharp
public static Vector3 Velocity3(this Transform current, Vector2 previous)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Transform | current | The current position. |
| Vector2 | previous | The previous position. |

##### Returns

| Type | Description |
| --- | --- |
| Vector3 | The current speed based on the time it took to move from a previous position. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsVelocity3_Velocity3_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsVelocity3_Velocity3_Transform_Vector2_System_Single_"></a>

#### Velocity3(Transform, Vector2, Single)

The current velocity based on the time it took to move from a previous position.

##### Declaration

```csharp
public static Vector3 Velocity3(this Transform current, Vector2 previous, float delta)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Transform | current | The current position. |
| Vector2 | previous | The previous position. |
| System.Single | delta | The time since the last position. |

##### Returns

| Type | Description |
| --- | --- |
| Vector3 | The current speed based on the time it took to move from a previous position. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsVelocity3_Velocity3_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsVelocity3_Velocity3_Transform_Vector3_"></a>

#### Velocity3(Transform, Vector3)

The current velocity based on the time it took to move from a previous position.

##### Declaration

```csharp
public static Vector3 Velocity3(this Transform current, Vector3 previous)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Transform | current | The current position. |
| Vector3 | previous | The previous position. |

##### Returns

| Type | Description |
| --- | --- |
| Vector3 | The current speed based on the time it took to move from a previous position. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsVelocity3_Velocity3_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsVelocity3_Velocity3_Transform_Vector3_System_Single_"></a>

#### Velocity3(Transform, Vector3, Single)

The current velocity based on the time it took to move from a previous position.

##### Declaration

```csharp
public static Vector3 Velocity3(this Transform current, Vector3 previous, float delta)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Transform | current | The current position. |
| Vector3 | previous | The previous position. |
| System.Single | delta | The time since the last position. |

##### Returns

| Type | Description |
| --- | --- |
| Vector3 | The current speed based on the time it took to move from a previous position. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsVelocity3_Velocity3_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsVelocity3_Velocity3_Vector2_Component_"></a>

#### Velocity3(Vector2, Component)

The current velocity based on the time it took to move from a previous position.

##### Declaration

```csharp
public static Vector3 Velocity3(this Vector2 current, Component previous)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector2 | current | The current position. |
| Component | previous | The previous position. |

##### Returns

| Type | Description |
| --- | --- |
| Vector3 | The current speed based on the time it took to move from a previous position. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsVelocity3_Velocity3_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsVelocity3_Velocity3_Vector2_Component_System_Single_"></a>

#### Velocity3(Vector2, Component, Single)

The current velocity based on the time it took to move from a previous position.

##### Declaration

```csharp
public static Vector3 Velocity3(this Vector2 current, Component previous, float delta)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector2 | current | The current position. |
| Component | previous | The previous position. |
| System.Single | delta | The time since the last position. |

##### Returns

| Type | Description |
| --- | --- |
| Vector3 | The current speed based on the time it took to move from a previous position. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsVelocity3_Velocity3_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsVelocity3_Velocity3_Vector2_GameObject_"></a>

#### Velocity3(Vector2, GameObject)

The current velocity based on the time it took to move from a previous position.

##### Declaration

```csharp
public static Vector3 Velocity3(this Vector2 current, GameObject previous)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector2 | current | The current position. |
| GameObject | previous | The previous position. |

##### Returns

| Type | Description |
| --- | --- |
| Vector3 | The current speed based on the time it took to move from a previous position. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsVelocity3_Velocity3_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsVelocity3_Velocity3_Vector2_GameObject_System_Single_"></a>

#### Velocity3(Vector2, GameObject, Single)

The current velocity based on the time it took to move from a previous position.

##### Declaration

```csharp
public static Vector3 Velocity3(this Vector2 current, GameObject previous, float delta)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector2 | current | The current position. |
| GameObject | previous | The previous position. |
| System.Single | delta | The time since the last position. |

##### Returns

| Type | Description |
| --- | --- |
| Vector3 | The current speed based on the time it took to move from a previous position. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsVelocity3_Velocity3_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsVelocity3_Velocity3_Vector2_Transform_"></a>

#### Velocity3(Vector2, Transform)

The current velocity based on the time it took to move from a previous position.

##### Declaration

```csharp
public static Vector3 Velocity3(this Vector2 current, Transform previous)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector2 | current | The current position. |
| Transform | previous | The previous position. |

##### Returns

| Type | Description |
| --- | --- |
| Vector3 | The current speed based on the time it took to move from a previous position. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsVelocity3_Velocity3_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsVelocity3_Velocity3_Vector2_Transform_System_Single_"></a>

#### Velocity3(Vector2, Transform, Single)

The current velocity based on the time it took to move from a previous position.

##### Declaration

```csharp
public static Vector3 Velocity3(this Vector2 current, Transform previous, float delta)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector2 | current | The current position. |
| Transform | previous | The previous position. |
| System.Single | delta | The time since the last position. |

##### Returns

| Type | Description |
| --- | --- |
| Vector3 | The current speed based on the time it took to move from a previous position. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsVelocity3_Velocity3_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsVelocity3_Velocity3_Vector2_Vector2_"></a>

#### Velocity3(Vector2, Vector2)

The current velocity based on the time it took to move from a previous position.

##### Declaration

```csharp
public static Vector3 Velocity3(this Vector2 current, Vector2 previous)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector2 | current | The current position. |
| Vector2 | previous | The previous position. |

##### Returns

| Type | Description |
| --- | --- |
| Vector3 | The current speed based on the time it took to move from a previous position. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsVelocity3_Velocity3_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsVelocity3_Velocity3_Vector2_Vector2_System_Single_"></a>

#### Velocity3(Vector2, Vector2, Single)

The current velocity based on the time it took to move from a previous position.

##### Declaration

```csharp
public static Vector3 Velocity3(this Vector2 current, Vector2 previous, float delta)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector2 | current | The current position. |
| Vector2 | previous | The previous position. |
| System.Single | delta | The time since the last position. |

##### Returns

| Type | Description |
| --- | --- |
| Vector3 | The current speed based on the time it took to move from a previous position. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsVelocity3_Velocity3_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsVelocity3_Velocity3_Vector2_Vector3_"></a>

#### Velocity3(Vector2, Vector3)

The current velocity based on the time it took to move from a previous position.

##### Declaration

```csharp
public static Vector3 Velocity3(this Vector2 current, Vector3 previous)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector2 | current | The current position. |
| Vector3 | previous | The previous position. |

##### Returns

| Type | Description |
| --- | --- |
| Vector3 | The current speed based on the time it took to move from a previous position. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsVelocity3_Velocity3_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsVelocity3_Velocity3_Vector2_Vector3_System_Single_"></a>

#### Velocity3(Vector2, Vector3, Single)

The current velocity based on the time it took to move from a previous position.

##### Declaration

```csharp
public static Vector3 Velocity3(this Vector2 current, Vector3 previous, float delta)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector2 | current | The current position. |
| Vector3 | previous | The previous position. |
| System.Single | delta | The time since the last position. |

##### Returns

| Type | Description |
| --- | --- |
| Vector3 | The current speed based on the time it took to move from a previous position. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsVelocity3_Velocity3_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsVelocity3_Velocity3_Vector3_Component_"></a>

#### Velocity3(Vector3, Component)

The current velocity based on the time it took to move from a previous position.

##### Declaration

```csharp
public static Vector3 Velocity3(this Vector3 current, Component previous)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector3 | current | The current position. |
| Component | previous | The previous position. |

##### Returns

| Type | Description |
| --- | --- |
| Vector3 | The current speed based on the time it took to move from a previous position. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsVelocity3_Velocity3_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsVelocity3_Velocity3_Vector3_Component_System_Single_"></a>

#### Velocity3(Vector3, Component, Single)

The current velocity based on the time it took to move from a previous position.

##### Declaration

```csharp
public static Vector3 Velocity3(this Vector3 current, Component previous, float delta)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector3 | current | The current position. |
| Component | previous | The previous position. |
| System.Single | delta | The time since the last position. |

##### Returns

| Type | Description |
| --- | --- |
| Vector3 | The current speed based on the time it took to move from a previous position. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsVelocity3_Velocity3_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsVelocity3_Velocity3_Vector3_GameObject_"></a>

#### Velocity3(Vector3, GameObject)

The current velocity based on the time it took to move from a previous position.

##### Declaration

```csharp
public static Vector3 Velocity3(this Vector3 current, GameObject previous)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector3 | current | The current position. |
| GameObject | previous | The previous position. |

##### Returns

| Type | Description |
| --- | --- |
| Vector3 | The current speed based on the time it took to move from a previous position. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsVelocity3_Velocity3_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsVelocity3_Velocity3_Vector3_GameObject_System_Single_"></a>

#### Velocity3(Vector3, GameObject, Single)

The current velocity based on the time it took to move from a previous position.

##### Declaration

```csharp
public static Vector3 Velocity3(this Vector3 current, GameObject previous, float delta)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector3 | current | The current position. |
| GameObject | previous | The previous position. |
| System.Single | delta | The time since the last position. |

##### Returns

| Type | Description |
| --- | --- |
| Vector3 | The current speed based on the time it took to move from a previous position. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsVelocity3_Velocity3_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsVelocity3_Velocity3_Vector3_Transform_"></a>

#### Velocity3(Vector3, Transform)

The current velocity based on the time it took to move from a previous position.

##### Declaration

```csharp
public static Vector3 Velocity3(this Vector3 current, Transform previous)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector3 | current | The current position. |
| Transform | previous | The previous position. |

##### Returns

| Type | Description |
| --- | --- |
| Vector3 | The current speed based on the time it took to move from a previous position. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsVelocity3_Velocity3_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsVelocity3_Velocity3_Vector3_Transform_System_Single_"></a>

#### Velocity3(Vector3, Transform, Single)

The current velocity based on the time it took to move from a previous position.

##### Declaration

```csharp
public static Vector3 Velocity3(this Vector3 current, Transform previous, float delta)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector3 | current | The current position. |
| Transform | previous | The previous position. |
| System.Single | delta | The time since the last position. |

##### Returns

| Type | Description |
| --- | --- |
| Vector3 | The current speed based on the time it took to move from a previous position. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsVelocity3_Velocity3_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsVelocity3_Velocity3_Vector3_Vector2_"></a>

#### Velocity3(Vector3, Vector2)

The current velocity based on the time it took to move from a previous position.

##### Declaration

```csharp
public static Vector3 Velocity3(this Vector3 current, Vector2 previous)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector3 | current | The current position. |
| Vector2 | previous | The previous position. |

##### Returns

| Type | Description |
| --- | --- |
| Vector3 | The current speed based on the time it took to move from a previous position. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsVelocity3_Velocity3_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsVelocity3_Velocity3_Vector3_Vector2_System_Single_"></a>

#### Velocity3(Vector3, Vector2, Single)

The current velocity based on the time it took to move from a previous position.

##### Declaration

```csharp
public static Vector3 Velocity3(this Vector3 current, Vector2 previous, float delta)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector3 | current | The current position. |
| Vector2 | previous | The previous position. |
| System.Single | delta | The time since the last position. |

##### Returns

| Type | Description |
| --- | --- |
| Vector3 | The current speed based on the time it took to move from a previous position. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsVelocity3_Velocity3_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsVelocity3_Velocity3_Vector3_Vector3_"></a>

#### Velocity3(Vector3, Vector3)

The current velocity based on the time it took to move from a previous position.

##### Declaration

```csharp
public static Vector3 Velocity3(this Vector3 current, Vector3 previous)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector3 | current | The current position. |
| Vector3 | previous | The previous position. |

##### Returns

| Type | Description |
| --- | --- |
| Vector3 | The current speed based on the time it took to move from a previous position. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsVelocity3_Velocity3_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsVelocity3_Velocity3_Vector3_Vector3_System_Single_"></a>

#### Velocity3(Vector3, Vector3, Single)

The current velocity based on the time it took to move from a previous position.

##### Declaration

```csharp
public static Vector3 Velocity3(this Vector3 current, Vector3 previous, float delta)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector3 | current | The current position. |
| Vector3 | previous | The previous position. |
| System.Single | delta | The time since the last position. |

##### Returns

| Type | Description |
| --- | --- |
| Vector3 | The current speed based on the time it took to move from a previous position. |