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

<a id="methods"></a>

### Methods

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