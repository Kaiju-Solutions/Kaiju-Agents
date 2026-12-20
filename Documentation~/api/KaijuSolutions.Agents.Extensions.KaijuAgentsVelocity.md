<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsVelocity"></a>

# Class KaijuAgentsVelocity

Extension methods to get the velocity at which an object is travelling along the X and Z axes. Methods without a delta time value will use Time.deltaTime. All three-dimensional vectors will be flattened via methods in [KaijuAgentsFlatten](KaijuSolutions.Agents.Extensions.KaijuAgentsFlatten.md "KaijuAgentsFlatten").

##### Inheritance

System.Object

KaijuAgentsVelocity

###### **Namespace**: [KaijuSolutions.Agents.Extensions](KaijuSolutions.Agents.Extensions.md "KaijuSolutions.Agents.Extensions")

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsVelocity_syntax"></a>

##### Syntax

```csharp
public static class KaijuAgentsVelocity
```

<a id="methods"></a>

### Methods

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsVelocity_Velocity_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsVelocity_Velocity_Component_Component_"></a>

#### Velocity(Component, Component)

The current velocity based on the time it took to move from a previous position.

##### Declaration

```csharp
public static Vector2 Velocity(this Component current, Component previous)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Component | current | The current position. |
| Component | previous | The previous position. |

##### Returns

| Type | Description |
| --- | --- |
| Vector2 | The current speed based on the time it took to move from a previous position. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsVelocity_Velocity_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsVelocity_Velocity_Component_Component_System_Single_"></a>

#### Velocity(Component, Component, Single)

The current velocity based on the time it took to move from a previous position.

##### Declaration

```csharp
public static Vector2 Velocity(this Component current, Component previous, float delta)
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
| Vector2 | The current speed based on the time it took to move from a previous position. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsVelocity_Velocity_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsVelocity_Velocity_Component_GameObject_"></a>

#### Velocity(Component, GameObject)

The current velocity based on the time it took to move from a previous position.

##### Declaration

```csharp
public static Vector2 Velocity(this Component current, GameObject previous)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Component | current | The current position. |
| GameObject | previous | The previous position. |

##### Returns

| Type | Description |
| --- | --- |
| Vector2 | The current speed based on the time it took to move from a previous position. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsVelocity_Velocity_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsVelocity_Velocity_Component_GameObject_System_Single_"></a>

#### Velocity(Component, GameObject, Single)

The current velocity based on the time it took to move from a previous position.

##### Declaration

```csharp
public static Vector2 Velocity(this Component current, GameObject previous, float delta)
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
| Vector2 | The current speed based on the time it took to move from a previous position. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsVelocity_Velocity_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsVelocity_Velocity_Component_Transform_"></a>

#### Velocity(Component, Transform)

The current velocity based on the time it took to move from a previous position.

##### Declaration

```csharp
public static Vector2 Velocity(this Component current, Transform previous)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Component | current | The current position. |
| Transform | previous | The previous position. |

##### Returns

| Type | Description |
| --- | --- |
| Vector2 | The current speed based on the time it took to move from a previous position. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsVelocity_Velocity_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsVelocity_Velocity_Component_Transform_System_Single_"></a>

#### Velocity(Component, Transform, Single)

The current velocity based on the time it took to move from a previous position.

##### Declaration

```csharp
public static Vector2 Velocity(this Component current, Transform previous, float delta)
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
| Vector2 | The current speed based on the time it took to move from a previous position. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsVelocity_Velocity_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsVelocity_Velocity_Component_Vector2_"></a>

#### Velocity(Component, Vector2)

The current velocity based on the time it took to move from a previous position.

##### Declaration

```csharp
public static Vector2 Velocity(this Component current, Vector2 previous)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Component | current | The current position. |
| Vector2 | previous | The previous position. |

##### Returns

| Type | Description |
| --- | --- |
| Vector2 | The current speed based on the time it took to move from a previous position. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsVelocity_Velocity_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsVelocity_Velocity_Component_Vector2_System_Single_"></a>

#### Velocity(Component, Vector2, Single)

The current velocity based on the time it took to move from a previous position.

##### Declaration

```csharp
public static Vector2 Velocity(this Component current, Vector2 previous, float delta)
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
| Vector2 | The current speed based on the time it took to move from a previous position. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsVelocity_Velocity_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsVelocity_Velocity_Component_Vector3_"></a>

#### Velocity(Component, Vector3)

The current velocity based on the time it took to move from a previous position.

##### Declaration

```csharp
public static Vector2 Velocity(this Component current, Vector3 previous)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Component | current | The current position. |
| Vector3 | previous | The previous position. |

##### Returns

| Type | Description |
| --- | --- |
| Vector2 | The current speed based on the time it took to move from a previous position. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsVelocity_Velocity_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsVelocity_Velocity_Component_Vector3_System_Single_"></a>

#### Velocity(Component, Vector3, Single)

The current velocity based on the time it took to move from a previous position.

##### Declaration

```csharp
public static Vector2 Velocity(this Component current, Vector3 previous, float delta)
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
| Vector2 | The current speed based on the time it took to move from a previous position. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsVelocity_Velocity_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsVelocity_Velocity_GameObject_Component_"></a>

#### Velocity(GameObject, Component)

The current velocity based on the time it took to move from a previous position.

##### Declaration

```csharp
public static Vector2 Velocity(this GameObject current, Component previous)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| GameObject | current | The current position. |
| Component | previous | The previous position. |

##### Returns

| Type | Description |
| --- | --- |
| Vector2 | The current speed based on the time it took to move from a previous position. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsVelocity_Velocity_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsVelocity_Velocity_GameObject_Component_System_Single_"></a>

#### Velocity(GameObject, Component, Single)

The current velocity based on the time it took to move from a previous position.

##### Declaration

```csharp
public static Vector2 Velocity(this GameObject current, Component previous, float delta)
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
| Vector2 | The current speed based on the time it took to move from a previous position. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsVelocity_Velocity_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsVelocity_Velocity_GameObject_GameObject_"></a>

#### Velocity(GameObject, GameObject)

The current velocity based on the time it took to move from a previous position.

##### Declaration

```csharp
public static Vector2 Velocity(this GameObject current, GameObject previous)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| GameObject | current | The current position. |
| GameObject | previous | The previous position. |

##### Returns

| Type | Description |
| --- | --- |
| Vector2 | The current speed based on the time it took to move from a previous position. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsVelocity_Velocity_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsVelocity_Velocity_GameObject_GameObject_System_Single_"></a>

#### Velocity(GameObject, GameObject, Single)

The current velocity based on the time it took to move from a previous position.

##### Declaration

```csharp
public static Vector2 Velocity(this GameObject current, GameObject previous, float delta)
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
| Vector2 | The current speed based on the time it took to move from a previous position. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsVelocity_Velocity_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsVelocity_Velocity_GameObject_Transform_"></a>

#### Velocity(GameObject, Transform)

The current velocity based on the time it took to move from a previous position.

##### Declaration

```csharp
public static Vector2 Velocity(this GameObject current, Transform previous)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| GameObject | current | The current position. |
| Transform | previous | The previous position. |

##### Returns

| Type | Description |
| --- | --- |
| Vector2 | The current speed based on the time it took to move from a previous position. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsVelocity_Velocity_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsVelocity_Velocity_GameObject_Transform_System_Single_"></a>

#### Velocity(GameObject, Transform, Single)

The current velocity based on the time it took to move from a previous position.

##### Declaration

```csharp
public static Vector2 Velocity(this GameObject current, Transform previous, float delta)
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
| Vector2 | The current speed based on the time it took to move from a previous position. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsVelocity_Velocity_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsVelocity_Velocity_GameObject_Vector2_"></a>

#### Velocity(GameObject, Vector2)

The current velocity based on the time it took to move from a previous position.

##### Declaration

```csharp
public static Vector2 Velocity(this GameObject current, Vector2 previous)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| GameObject | current | The current position. |
| Vector2 | previous | The previous position. |

##### Returns

| Type | Description |
| --- | --- |
| Vector2 | The current speed based on the time it took to move from a previous position. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsVelocity_Velocity_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsVelocity_Velocity_GameObject_Vector2_System_Single_"></a>

#### Velocity(GameObject, Vector2, Single)

The current velocity based on the time it took to move from a previous position.

##### Declaration

```csharp
public static Vector2 Velocity(this GameObject current, Vector2 previous, float delta)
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
| Vector2 | The current speed based on the time it took to move from a previous position. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsVelocity_Velocity_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsVelocity_Velocity_GameObject_Vector3_"></a>

#### Velocity(GameObject, Vector3)

The current velocity based on the time it took to move from a previous position.

##### Declaration

```csharp
public static Vector2 Velocity(this GameObject current, Vector3 previous)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| GameObject | current | The current position. |
| Vector3 | previous | The previous position. |

##### Returns

| Type | Description |
| --- | --- |
| Vector2 | The current speed based on the time it took to move from a previous position. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsVelocity_Velocity_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsVelocity_Velocity_GameObject_Vector3_System_Single_"></a>

#### Velocity(GameObject, Vector3, Single)

The current velocity based on the time it took to move from a previous position.

##### Declaration

```csharp
public static Vector2 Velocity(this GameObject current, Vector3 previous, float delta)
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
| Vector2 | The current speed based on the time it took to move from a previous position. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsVelocity_Velocity_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsVelocity_Velocity_Transform_Component_"></a>

#### Velocity(Transform, Component)

The current velocity based on the time it took to move from a previous position.

##### Declaration

```csharp
public static Vector2 Velocity(this Transform current, Component previous)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Transform | current | The current position. |
| Component | previous | The previous position. |

##### Returns

| Type | Description |
| --- | --- |
| Vector2 | The current speed based on the time it took to move from a previous position. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsVelocity_Velocity_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsVelocity_Velocity_Transform_Component_System_Single_"></a>

#### Velocity(Transform, Component, Single)

The current velocity based on the time it took to move from a previous position.

##### Declaration

```csharp
public static Vector2 Velocity(this Transform current, Component previous, float delta)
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
| Vector2 | The current speed based on the time it took to move from a previous position. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsVelocity_Velocity_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsVelocity_Velocity_Transform_GameObject_"></a>

#### Velocity(Transform, GameObject)

The current velocity based on the time it took to move from a previous position.

##### Declaration

```csharp
public static Vector2 Velocity(this Transform current, GameObject previous)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Transform | current | The current position. |
| GameObject | previous | The previous position. |

##### Returns

| Type | Description |
| --- | --- |
| Vector2 | The current speed based on the time it took to move from a previous position. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsVelocity_Velocity_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsVelocity_Velocity_Transform_GameObject_System_Single_"></a>

#### Velocity(Transform, GameObject, Single)

The current velocity based on the time it took to move from a previous position.

##### Declaration

```csharp
public static Vector2 Velocity(this Transform current, GameObject previous, float delta)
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
| Vector2 | The current speed based on the time it took to move from a previous position. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsVelocity_Velocity_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsVelocity_Velocity_Transform_Transform_"></a>

#### Velocity(Transform, Transform)

The current velocity based on the time it took to move from a previous position.

##### Declaration

```csharp
public static Vector2 Velocity(this Transform current, Transform previous)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Transform | current | The current position. |
| Transform | previous | The previous position. |

##### Returns

| Type | Description |
| --- | --- |
| Vector2 | The current speed based on the time it took to move from a previous position. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsVelocity_Velocity_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsVelocity_Velocity_Transform_Transform_System_Single_"></a>

#### Velocity(Transform, Transform, Single)

The current velocity based on the time it took to move from a previous position.

##### Declaration

```csharp
public static Vector2 Velocity(this Transform current, Transform previous, float delta)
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
| Vector2 | The current speed based on the time it took to move from a previous position. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsVelocity_Velocity_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsVelocity_Velocity_Transform_Vector2_"></a>

#### Velocity(Transform, Vector2)

The current velocity based on the time it took to move from a previous position.

##### Declaration

```csharp
public static Vector2 Velocity(this Transform current, Vector2 previous)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Transform | current | The current position. |
| Vector2 | previous | The previous position. |

##### Returns

| Type | Description |
| --- | --- |
| Vector2 | The current speed based on the time it took to move from a previous position. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsVelocity_Velocity_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsVelocity_Velocity_Transform_Vector2_System_Single_"></a>

#### Velocity(Transform, Vector2, Single)

The current velocity based on the time it took to move from a previous position.

##### Declaration

```csharp
public static Vector2 Velocity(this Transform current, Vector2 previous, float delta)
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
| Vector2 | The current speed based on the time it took to move from a previous position. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsVelocity_Velocity_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsVelocity_Velocity_Transform_Vector3_"></a>

#### Velocity(Transform, Vector3)

The current velocity based on the time it took to move from a previous position.

##### Declaration

```csharp
public static Vector2 Velocity(this Transform current, Vector3 previous)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Transform | current | The current position. |
| Vector3 | previous | The previous position. |

##### Returns

| Type | Description |
| --- | --- |
| Vector2 | The current speed based on the time it took to move from a previous position. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsVelocity_Velocity_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsVelocity_Velocity_Transform_Vector3_System_Single_"></a>

#### Velocity(Transform, Vector3, Single)

The current velocity based on the time it took to move from a previous position.

##### Declaration

```csharp
public static Vector2 Velocity(this Transform current, Vector3 previous, float delta)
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
| Vector2 | The current speed based on the time it took to move from a previous position. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsVelocity_Velocity_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsVelocity_Velocity_Vector2_Component_"></a>

#### Velocity(Vector2, Component)

The current velocity based on the time it took to move from a previous position.

##### Declaration

```csharp
public static Vector2 Velocity(this Vector2 current, Component previous)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector2 | current | The current position. |
| Component | previous | The previous position. |

##### Returns

| Type | Description |
| --- | --- |
| Vector2 | The current speed based on the time it took to move from a previous position. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsVelocity_Velocity_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsVelocity_Velocity_Vector2_Component_System_Single_"></a>

#### Velocity(Vector2, Component, Single)

The current velocity based on the time it took to move from a previous position.

##### Declaration

```csharp
public static Vector2 Velocity(this Vector2 current, Component previous, float delta)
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
| Vector2 | The current speed based on the time it took to move from a previous position. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsVelocity_Velocity_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsVelocity_Velocity_Vector2_GameObject_"></a>

#### Velocity(Vector2, GameObject)

The current velocity based on the time it took to move from a previous position.

##### Declaration

```csharp
public static Vector2 Velocity(this Vector2 current, GameObject previous)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector2 | current | The current position. |
| GameObject | previous | The previous position. |

##### Returns

| Type | Description |
| --- | --- |
| Vector2 | The current speed based on the time it took to move from a previous position. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsVelocity_Velocity_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsVelocity_Velocity_Vector2_GameObject_System_Single_"></a>

#### Velocity(Vector2, GameObject, Single)

The current velocity based on the time it took to move from a previous position.

##### Declaration

```csharp
public static Vector2 Velocity(this Vector2 current, GameObject previous, float delta)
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
| Vector2 | The current speed based on the time it took to move from a previous position. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsVelocity_Velocity_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsVelocity_Velocity_Vector2_Transform_"></a>

#### Velocity(Vector2, Transform)

The current velocity based on the time it took to move from a previous position.

##### Declaration

```csharp
public static Vector2 Velocity(this Vector2 current, Transform previous)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector2 | current | The current position. |
| Transform | previous | The previous position. |

##### Returns

| Type | Description |
| --- | --- |
| Vector2 | The current speed based on the time it took to move from a previous position. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsVelocity_Velocity_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsVelocity_Velocity_Vector2_Transform_System_Single_"></a>

#### Velocity(Vector2, Transform, Single)

The current velocity based on the time it took to move from a previous position.

##### Declaration

```csharp
public static Vector2 Velocity(this Vector2 current, Transform previous, float delta)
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
| Vector2 | The current speed based on the time it took to move from a previous position. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsVelocity_Velocity_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsVelocity_Velocity_Vector2_Vector2_"></a>

#### Velocity(Vector2, Vector2)

The current velocity based on the time it took to move from a previous position.

##### Declaration

```csharp
public static Vector2 Velocity(this Vector2 current, Vector2 previous)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector2 | current | The current position. |
| Vector2 | previous | The previous position. |

##### Returns

| Type | Description |
| --- | --- |
| Vector2 | The current speed based on the time it took to move from a previous position. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsVelocity_Velocity_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsVelocity_Velocity_Vector2_Vector2_System_Single_"></a>

#### Velocity(Vector2, Vector2, Single)

The current velocity based on the time it took to move from a previous position.

##### Declaration

```csharp
public static Vector2 Velocity(this Vector2 current, Vector2 previous, float delta)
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
| Vector2 | The current speed based on the time it took to move from a previous position. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsVelocity_Velocity_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsVelocity_Velocity_Vector2_Vector3_"></a>

#### Velocity(Vector2, Vector3)

The current velocity based on the time it took to move from a previous position.

##### Declaration

```csharp
public static Vector2 Velocity(this Vector2 current, Vector3 previous)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector2 | current | The current position. |
| Vector3 | previous | The previous position. |

##### Returns

| Type | Description |
| --- | --- |
| Vector2 | The current speed based on the time it took to move from a previous position. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsVelocity_Velocity_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsVelocity_Velocity_Vector2_Vector3_System_Single_"></a>

#### Velocity(Vector2, Vector3, Single)

The current velocity based on the time it took to move from a previous position.

##### Declaration

```csharp
public static Vector2 Velocity(this Vector2 current, Vector3 previous, float delta)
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
| Vector2 | The current speed based on the time it took to move from a previous position. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsVelocity_Velocity_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsVelocity_Velocity_Vector3_Component_"></a>

#### Velocity(Vector3, Component)

The current velocity based on the time it took to move from a previous position.

##### Declaration

```csharp
public static Vector2 Velocity(this Vector3 current, Component previous)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector3 | current | The current position. |
| Component | previous | The previous position. |

##### Returns

| Type | Description |
| --- | --- |
| Vector2 | The current speed based on the time it took to move from a previous position. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsVelocity_Velocity_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsVelocity_Velocity_Vector3_Component_System_Single_"></a>

#### Velocity(Vector3, Component, Single)

The current velocity based on the time it took to move from a previous position.

##### Declaration

```csharp
public static Vector2 Velocity(this Vector3 current, Component previous, float delta)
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
| Vector2 | The current speed based on the time it took to move from a previous position. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsVelocity_Velocity_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsVelocity_Velocity_Vector3_GameObject_"></a>

#### Velocity(Vector3, GameObject)

The current velocity based on the time it took to move from a previous position.

##### Declaration

```csharp
public static Vector2 Velocity(this Vector3 current, GameObject previous)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector3 | current | The current position. |
| GameObject | previous | The previous position. |

##### Returns

| Type | Description |
| --- | --- |
| Vector2 | The current speed based on the time it took to move from a previous position. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsVelocity_Velocity_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsVelocity_Velocity_Vector3_GameObject_System_Single_"></a>

#### Velocity(Vector3, GameObject, Single)

The current velocity based on the time it took to move from a previous position.

##### Declaration

```csharp
public static Vector2 Velocity(this Vector3 current, GameObject previous, float delta)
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
| Vector2 | The current speed based on the time it took to move from a previous position. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsVelocity_Velocity_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsVelocity_Velocity_Vector3_Transform_"></a>

#### Velocity(Vector3, Transform)

The current velocity based on the time it took to move from a previous position.

##### Declaration

```csharp
public static Vector2 Velocity(this Vector3 current, Transform previous)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector3 | current | The current position. |
| Transform | previous | The previous position. |

##### Returns

| Type | Description |
| --- | --- |
| Vector2 | The current speed based on the time it took to move from a previous position. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsVelocity_Velocity_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsVelocity_Velocity_Vector3_Transform_System_Single_"></a>

#### Velocity(Vector3, Transform, Single)

The current velocity based on the time it took to move from a previous position.

##### Declaration

```csharp
public static Vector2 Velocity(this Vector3 current, Transform previous, float delta)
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
| Vector2 | The current speed based on the time it took to move from a previous position. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsVelocity_Velocity_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsVelocity_Velocity_Vector3_Vector2_"></a>

#### Velocity(Vector3, Vector2)

The current velocity based on the time it took to move from a previous position.

##### Declaration

```csharp
public static Vector2 Velocity(this Vector3 current, Vector2 previous)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector3 | current | The current position. |
| Vector2 | previous | The previous position. |

##### Returns

| Type | Description |
| --- | --- |
| Vector2 | The current speed based on the time it took to move from a previous position. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsVelocity_Velocity_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsVelocity_Velocity_Vector3_Vector2_System_Single_"></a>

#### Velocity(Vector3, Vector2, Single)

The current velocity based on the time it took to move from a previous position.

##### Declaration

```csharp
public static Vector2 Velocity(this Vector3 current, Vector2 previous, float delta)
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
| Vector2 | The current speed based on the time it took to move from a previous position. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsVelocity_Velocity_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsVelocity_Velocity_Vector3_Vector3_"></a>

#### Velocity(Vector3, Vector3)

The current velocity based on the time it took to move from a previous position.

##### Declaration

```csharp
public static Vector2 Velocity(this Vector3 current, Vector3 previous)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Vector3 | current | The current position. |
| Vector3 | previous | The previous position. |

##### Returns

| Type | Description |
| --- | --- |
| Vector2 | The current speed based on the time it took to move from a previous position. |

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsVelocity_Velocity_"></a>

<a id="KaijuSolutions_Agents_Extensions_KaijuAgentsVelocity_Velocity_Vector3_Vector3_System_Single_"></a>

#### Velocity(Vector3, Vector3, Single)

The current velocity based on the time it took to move from a previous position.

##### Declaration

```csharp
public static Vector2 Velocity(this Vector3 current, Vector3 previous, float delta)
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
| Vector2 | The current speed based on the time it took to move from a previous position. |