<a id="KaijuSolutions_Agents_Movement_KaijuMovementManager"></a>

# Class KaijuMovementManager

Cache [KaijuMovement](KaijuSolutions.Agents.Movement.KaijuMovement.md "KaijuMovement") objects for reuse.

##### Inheritance

System.Object

KaijuMovementManager

###### **Namespace**: [KaijuSolutions.Agents.Movement](KaijuSolutions.Agents.Movement.md "KaijuSolutions.Agents.Movement")

<a id="KaijuSolutions_Agents_Movement_KaijuMovementManager_syntax"></a>

##### Syntax

```csharp
public static class KaijuMovementManager
```

<a id="properties"></a>

### Properties

<a id="KaijuSolutions_Agents_Movement_KaijuMovementManager_EditorEvadeColor_"></a>

<a id="KaijuSolutions_Agents_Movement_KaijuMovementManager_EditorEvadeColor"></a>

#### EditorEvadeColor

Color for evade visuals in the editor.

##### Declaration

```csharp
public static Color EditorEvadeColor { get; set; }
```

##### Property Value

| Type | Description |
| --- | --- |
| Color |  |

<a id="KaijuSolutions_Agents_Movement_KaijuMovementManager_EditorFleeColor_"></a>

<a id="KaijuSolutions_Agents_Movement_KaijuMovementManager_EditorFleeColor"></a>

#### EditorFleeColor

Color for flee visuals in the editor.

##### Declaration

```csharp
public static Color EditorFleeColor { get; set; }
```

##### Property Value

| Type | Description |
| --- | --- |
| Color |  |

<a id="KaijuSolutions_Agents_Movement_KaijuMovementManager_EditorObstacleAvoidanceColor_"></a>

<a id="KaijuSolutions_Agents_Movement_KaijuMovementManager_EditorObstacleAvoidanceColor"></a>

#### EditorObstacleAvoidanceColor

Color for obstacle avoidance visuals in the editor.

##### Declaration

```csharp
public static Color EditorObstacleAvoidanceColor { get; set; }
```

##### Property Value

| Type | Description |
| --- | --- |
| Color |  |

<a id="KaijuSolutions_Agents_Movement_KaijuMovementManager_EditorPathFollowColor_"></a>

<a id="KaijuSolutions_Agents_Movement_KaijuMovementManager_EditorPathFollowColor"></a>

#### EditorPathFollowColor

Color for path following visuals in the editor.

##### Declaration

```csharp
public static Color EditorPathFollowColor { get; set; }
```

##### Property Value

| Type | Description |
| --- | --- |
| Color |  |

<a id="KaijuSolutions_Agents_Movement_KaijuMovementManager_EditorPursueColor_"></a>

<a id="KaijuSolutions_Agents_Movement_KaijuMovementManager_EditorPursueColor"></a>

#### EditorPursueColor

Color for pursue visuals in the editor.

##### Declaration

```csharp
public static Color EditorPursueColor { get; set; }
```

##### Property Value

| Type | Description |
| --- | --- |
| Color |  |

<a id="KaijuSolutions_Agents_Movement_KaijuMovementManager_EditorSeekColor_"></a>

<a id="KaijuSolutions_Agents_Movement_KaijuMovementManager_EditorSeekColor"></a>

#### EditorSeekColor

Color for seek visuals in the editor.

##### Declaration

```csharp
public static Color EditorSeekColor { get; set; }
```

##### Property Value

| Type | Description |
| --- | --- |
| Color |  |

<a id="KaijuSolutions_Agents_Movement_KaijuMovementManager_EditorSeparationColor_"></a>

<a id="KaijuSolutions_Agents_Movement_KaijuMovementManager_EditorSeparationColor"></a>

#### EditorSeparationColor

Color for separation visuals in the editor.

##### Declaration

```csharp
public static Color EditorSeparationColor { get; set; }
```

##### Property Value

| Type | Description |
| --- | --- |
| Color |  |

<a id="KaijuSolutions_Agents_Movement_KaijuMovementManager_EditorVisualizationsAll_"></a>

<a id="KaijuSolutions_Agents_Movement_KaijuMovementManager_EditorVisualizationsAll"></a>

#### EditorVisualizationsAll

Handle if all editor visualizations should be rendered or only the selected [KaijuAgent](KaijuSolutions.Agents.KaijuAgent.md "KaijuAgent").

##### Declaration

```csharp
public static bool EditorVisualizationsAll { get; set; }
```

##### Property Value

| Type | Description |
| --- | --- |
| System.Boolean |  |

<a id="KaijuSolutions_Agents_Movement_KaijuMovementManager_EditorVisualizationsLabels_"></a>

<a id="KaijuSolutions_Agents_Movement_KaijuMovementManager_EditorVisualizationsLabels"></a>

#### EditorVisualizationsLabels

If labels should be displayed with editor visualizations.

##### Declaration

```csharp
public static bool EditorVisualizationsLabels { get; set; }
```

##### Property Value

| Type | Description |
| --- | --- |
| System.Boolean |  |

<a id="KaijuSolutions_Agents_Movement_KaijuMovementManager_EditorWanderColor_"></a>

<a id="KaijuSolutions_Agents_Movement_KaijuMovementManager_EditorWanderColor"></a>

#### EditorWanderColor

Color for wander visuals in the editor.

##### Declaration

```csharp
public static Color EditorWanderColor { get; set; }
```

##### Property Value

| Type | Description |
| --- | --- |
| Color |  |

<a id="methods"></a>

### Methods

<a id="KaijuSolutions_Agents_Movement_KaijuMovementManager_EditorResetColors_"></a>

<a id="KaijuSolutions_Agents_Movement_KaijuMovementManager_EditorResetColors"></a>

#### EditorResetColors()

Reset all colors in the editor.

##### Declaration

```csharp
public static void EditorResetColors()
```

<a id="KaijuSolutions_Agents_Movement_KaijuMovementManager_EditorResetEvadeColor_"></a>

<a id="KaijuSolutions_Agents_Movement_KaijuMovementManager_EditorResetEvadeColor"></a>

#### EditorResetEvadeColor()

Reset the evade color in the editor.

##### Declaration

```csharp
public static void EditorResetEvadeColor()
```

<a id="KaijuSolutions_Agents_Movement_KaijuMovementManager_EditorResetFleeColor_"></a>

<a id="KaijuSolutions_Agents_Movement_KaijuMovementManager_EditorResetFleeColor"></a>

#### EditorResetFleeColor()

Reset the seek color in the editor.

##### Declaration

```csharp
public static void EditorResetFleeColor()
```

<a id="KaijuSolutions_Agents_Movement_KaijuMovementManager_EditorResetObstacleAvoidanceColor_"></a>

<a id="KaijuSolutions_Agents_Movement_KaijuMovementManager_EditorResetObstacleAvoidanceColor"></a>

#### EditorResetObstacleAvoidanceColor()

Reset the obstacle avoidance color in the editor.

##### Declaration

```csharp
public static void EditorResetObstacleAvoidanceColor()
```

<a id="KaijuSolutions_Agents_Movement_KaijuMovementManager_EditorResetPathFollowColor_"></a>

<a id="KaijuSolutions_Agents_Movement_KaijuMovementManager_EditorResetPathFollowColor"></a>

#### EditorResetPathFollowColor()

Reset the obstacle avoidance color in the editor.

##### Declaration

```csharp
public static void EditorResetPathFollowColor()
```

<a id="KaijuSolutions_Agents_Movement_KaijuMovementManager_EditorResetPursueColor_"></a>

<a id="KaijuSolutions_Agents_Movement_KaijuMovementManager_EditorResetPursueColor"></a>

#### EditorResetPursueColor()

Reset the pursue color in the editor.

##### Declaration

```csharp
public static void EditorResetPursueColor()
```

<a id="KaijuSolutions_Agents_Movement_KaijuMovementManager_EditorResetSeekColor_"></a>

<a id="KaijuSolutions_Agents_Movement_KaijuMovementManager_EditorResetSeekColor"></a>

#### EditorResetSeekColor()

Reset the seek color in the editor.

##### Declaration

```csharp
public static void EditorResetSeekColor()
```

<a id="KaijuSolutions_Agents_Movement_KaijuMovementManager_EditorResetSeparationColor_"></a>

<a id="KaijuSolutions_Agents_Movement_KaijuMovementManager_EditorResetSeparationColor"></a>

#### EditorResetSeparationColor()

Reset the separation color in the editor.

##### Declaration

```csharp
public static void EditorResetSeparationColor()
```

<a id="KaijuSolutions_Agents_Movement_KaijuMovementManager_EditorResetVisualizationsAll_"></a>

<a id="KaijuSolutions_Agents_Movement_KaijuMovementManager_EditorResetVisualizationsAll"></a>

#### EditorResetVisualizationsAll()

Reset if all editor visualizations should be rendered or only the selected [KaijuAgent](KaijuSolutions.Agents.KaijuAgent.md "KaijuAgent").

##### Declaration

```csharp
public static void EditorResetVisualizationsAll()
```

<a id="KaijuSolutions_Agents_Movement_KaijuMovementManager_EditorResetVisualizationsLabels_"></a>

<a id="KaijuSolutions_Agents_Movement_KaijuMovementManager_EditorResetVisualizationsLabels"></a>

#### EditorResetVisualizationsLabels()

Reset if labels should be displayed with editor visualizations.

##### Declaration

```csharp
public static void EditorResetVisualizationsLabels()
```

<a id="KaijuSolutions_Agents_Movement_KaijuMovementManager_EditorResetWanderColor_"></a>

<a id="KaijuSolutions_Agents_Movement_KaijuMovementManager_EditorResetWanderColor"></a>

#### EditorResetWanderColor()

Reset the wander color in the editor.

##### Declaration

```csharp
public static void EditorResetWanderColor()
```

<a id="KaijuSolutions_Agents_Movement_KaijuMovementManager_EditorSyncColors_"></a>

<a id="KaijuSolutions_Agents_Movement_KaijuMovementManager_EditorSyncColors"></a>

#### EditorSyncColors()

Sync all colors in the editor.

##### Declaration

```csharp
public static void EditorSyncColors()
```

<a id="KaijuSolutions_Agents_Movement_KaijuMovementManager_Get_"></a>

<a id="KaijuSolutions_Agents_Movement_KaijuMovementManager_Get__1"></a>

#### Get&lt;T&gt;()

Get a [KaijuMovement](KaijuSolutions.Agents.Movement.KaijuMovement.md "KaijuMovement") instance.

##### Declaration

```csharp
public static T Get<T>()
    where T : KaijuMovement
```

##### Returns

| Type | Description |
| --- | --- |
| T | An instance of the [KaijuMovement](KaijuSolutions.Agents.Movement.KaijuMovement.md "KaijuMovement"). |

##### Type Parameters

| Name | Description |
| --- | --- |
| T | The type of [KaijuMovement](KaijuSolutions.Agents.Movement.KaijuMovement.md "KaijuMovement"). |

<a id="KaijuSolutions_Agents_Movement_KaijuMovementManager_Return_"></a>

<a id="KaijuSolutions_Agents_Movement_KaijuMovementManager_Return__1___0_"></a>

#### Return&lt;T&gt;(T)

Return a [KaijuMovement](KaijuSolutions.Agents.Movement.KaijuMovement.md "KaijuMovement") to the cache.

##### Declaration

```csharp
public static void Return<T>(T movement)
    where T : KaijuMovement
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| T | movement | The [KaijuMovement](KaijuSolutions.Agents.Movement.KaijuMovement.md "KaijuMovement") being returned. |

##### Type Parameters

| Name | Description |
| --- | --- |
| T | The type of [KaijuMovement](KaijuSolutions.Agents.Movement.KaijuMovement.md "KaijuMovement"). |