<a id="KaijuSolutions_Agents_Actuators_KaijuEverythingAttackActuator"></a>

# Class KaijuEverythingAttackActuator

[KaijuAttackActuator](KaijuSolutions.Agents.Actuators.KaijuAttackActuator.md "KaijuAttackActuator") based on [transforms](https://docs.unity.com/en-us/engine/latest/manual/working-with-gameobjects/transforms/class-transform "transforms"), allowing it to attack anything. You can optionally filter objects by name to limit what is returned. As [transforms](https://docs.unity.com/en-us/engine/latest/manual/working-with-gameobjects/transforms/class-transform "transforms") are directly returned by hits in the underlying class, this is actually quite efficient than compared to making a custom version to get a specific component type.

##### Inheritance

System.Object

[KaijuBehaviour](KaijuSolutions.Agents.KaijuBehaviour.md "KaijuBehaviour")

[KaijuActuator](KaijuSolutions.Agents.Actuators.KaijuActuator.md "KaijuActuator")

[KaijuAttackActuator](KaijuSolutions.Agents.Actuators.KaijuAttackActuator.md "KaijuAttackActuator")

KaijuEverythingAttackActuator

##### Inherited Members

[KaijuAttackActuator.Charge](KaijuSolutions.Agents.Actuators.KaijuAttackActuator.md#KaijuSolutions_Agents_Actuators_KaijuAttackActuator_Charge "KaijuAttackActuator.Charge")

[KaijuAttackActuator.OnCooldown](KaijuSolutions.Agents.Actuators.KaijuAttackActuator.md#KaijuSolutions_Agents_Actuators_KaijuAttackActuator_OnCooldown "KaijuAttackActuator.OnCooldown")

[KaijuAttackActuator.Cooldown](KaijuSolutions.Agents.Actuators.KaijuAttackActuator.md#KaijuSolutions_Agents_Actuators_KaijuAttackActuator_Cooldown "KaijuAttackActuator.Cooldown")

[KaijuAttackActuator.Range](KaijuSolutions.Agents.Actuators.KaijuAttackActuator.md#KaijuSolutions_Agents_Actuators_KaijuAttackActuator_Range "KaijuAttackActuator.Range")

[KaijuAttackActuator.mask](KaijuSolutions.Agents.Actuators.KaijuAttackActuator.md#KaijuSolutions_Agents_Actuators_KaijuAttackActuator_mask "KaijuAttackActuator.mask")

[KaijuAttackActuator.triggers](KaijuSolutions.Agents.Actuators.KaijuAttackActuator.md#KaijuSolutions_Agents_Actuators_KaijuAttackActuator_triggers "KaijuAttackActuator.triggers")

[KaijuAttackActuator.checkParents](KaijuSolutions.Agents.Actuators.KaijuAttackActuator.md#KaijuSolutions_Agents_Actuators_KaijuAttackActuator_checkParents "KaijuAttackActuator.checkParents")

[KaijuAttackActuator.lineRenderer](KaijuSolutions.Agents.Actuators.KaijuAttackActuator.md#KaijuSolutions_Agents_Actuators_KaijuAttackActuator_lineRenderer "KaijuAttackActuator.lineRenderer")

[KaijuAttackActuator.Visible](KaijuSolutions.Agents.Actuators.KaijuAttackActuator.md#KaijuSolutions_Agents_Actuators_KaijuAttackActuator_Visible "KaijuAttackActuator.Visible")

[KaijuAttackActuator.LastTarget](KaijuSolutions.Agents.Actuators.KaijuAttackActuator.md#KaijuSolutions_Agents_Actuators_KaijuAttackActuator_LastTarget "KaijuAttackActuator.LastTarget")

[KaijuAttackActuator.LastPoint](KaijuSolutions.Agents.Actuators.KaijuAttackActuator.md#KaijuSolutions_Agents_Actuators_KaijuAttackActuator_LastPoint "KaijuAttackActuator.LastPoint")

[KaijuAttackActuator.Run()](KaijuSolutions.Agents.Actuators.KaijuAttackActuator.md#KaijuSolutions_Agents_Actuators_KaijuAttackActuator_Run "KaijuAttackActuator.Run();")

[KaijuAttackActuator.Tick(Single)](KaijuSolutions.Agents.Actuators.KaijuAttackActuator.md#KaijuSolutions_Agents_Actuators_KaijuAttackActuator_Tick_System_Single_ "KaijuAttackActuator.Tick(float);")

[KaijuAttackActuator.PreConditions()](KaijuSolutions.Agents.Actuators.KaijuAttackActuator.md#KaijuSolutions_Agents_Actuators_KaijuAttackActuator_PreConditions "KaijuAttackActuator.PreConditions();")

[KaijuAttackActuator.PostActions(Boolean)](KaijuSolutions.Agents.Actuators.KaijuAttackActuator.md#KaijuSolutions_Agents_Actuators_KaijuAttackActuator_PostActions_System_Boolean_ "KaijuAttackActuator.PostActions(bool);")

[KaijuAttackActuator.Cleanup()](KaijuSolutions.Agents.Actuators.KaijuAttackActuator.md#KaijuSolutions_Agents_Actuators_KaijuAttackActuator_Cleanup "KaijuAttackActuator.Cleanup();")

[KaijuActuator.OnStarted](KaijuSolutions.Agents.Actuators.KaijuActuator.md#KaijuSolutions_Agents_Actuators_KaijuActuator_OnStarted "KaijuActuator.OnStarted")

[KaijuActuator.OnStartedGlobal](KaijuSolutions.Agents.Actuators.KaijuActuator.md#KaijuSolutions_Agents_Actuators_KaijuActuator_OnStartedGlobal "KaijuActuator.OnStartedGlobal")

[KaijuActuator.OnExecuting](KaijuSolutions.Agents.Actuators.KaijuActuator.md#KaijuSolutions_Agents_Actuators_KaijuActuator_OnExecuting "KaijuActuator.OnExecuting")

[KaijuActuator.OnExecutingGlobal](KaijuSolutions.Agents.Actuators.KaijuActuator.md#KaijuSolutions_Agents_Actuators_KaijuActuator_OnExecutingGlobal "KaijuActuator.OnExecutingGlobal")

[KaijuActuator.OnDone](KaijuSolutions.Agents.Actuators.KaijuActuator.md#KaijuSolutions_Agents_Actuators_KaijuActuator_OnDone "KaijuActuator.OnDone")

[KaijuActuator.OnDoneGlobal](KaijuSolutions.Agents.Actuators.KaijuActuator.md#KaijuSolutions_Agents_Actuators_KaijuActuator_OnDoneGlobal "KaijuActuator.OnDoneGlobal")

[KaijuActuator.OnInterrupted](KaijuSolutions.Agents.Actuators.KaijuActuator.md#KaijuSolutions_Agents_Actuators_KaijuActuator_OnInterrupted "KaijuActuator.OnInterrupted")

[KaijuActuator.OnInterruptedGlobal](KaijuSolutions.Agents.Actuators.KaijuActuator.md#KaijuSolutions_Agents_Actuators_KaijuActuator_OnInterruptedGlobal "KaijuActuator.OnInterruptedGlobal")

[KaijuActuator.OnFailed](KaijuSolutions.Agents.Actuators.KaijuActuator.md#KaijuSolutions_Agents_Actuators_KaijuActuator_OnFailed "KaijuActuator.OnFailed")

[KaijuActuator.OnFailedGlobal](KaijuSolutions.Agents.Actuators.KaijuActuator.md#KaijuSolutions_Agents_Actuators_KaijuActuator_OnFailedGlobal "KaijuActuator.OnFailedGlobal")

[KaijuActuator.OnEnabled](KaijuSolutions.Agents.Actuators.KaijuActuator.md#KaijuSolutions_Agents_Actuators_KaijuActuator_OnEnabled "KaijuActuator.OnEnabled")

[KaijuActuator.OnEnabledGlobal](KaijuSolutions.Agents.Actuators.KaijuActuator.md#KaijuSolutions_Agents_Actuators_KaijuActuator_OnEnabledGlobal "KaijuActuator.OnEnabledGlobal")

[KaijuActuator.OnDisabled](KaijuSolutions.Agents.Actuators.KaijuActuator.md#KaijuSolutions_Agents_Actuators_KaijuActuator_OnDisabled "KaijuActuator.OnDisabled")

[KaijuActuator.OnDisabledGlobal](KaijuSolutions.Agents.Actuators.KaijuActuator.md#KaijuSolutions_Agents_Actuators_KaijuActuator_OnDisabledGlobal "KaijuActuator.OnDisabledGlobal")

[KaijuActuator.Agent](KaijuSolutions.Agents.Actuators.KaijuActuator.md#KaijuSolutions_Agents_Actuators_KaijuActuator_Agent "KaijuActuator.Agent")

[KaijuActuator.SimulationEntity](KaijuSolutions.Agents.Actuators.KaijuActuator.md#KaijuSolutions_Agents_Actuators_KaijuActuator_SimulationEntity "KaijuActuator.SimulationEntity")

[KaijuActuator.IsRunning](KaijuSolutions.Agents.Actuators.KaijuActuator.md#KaijuSolutions_Agents_Actuators_KaijuActuator_IsRunning "KaijuActuator.IsRunning")

[KaijuActuator.State](KaijuSolutions.Agents.Actuators.KaijuActuator.md#KaijuSolutions_Agents_Actuators_KaijuActuator_State "KaijuActuator.State")

[KaijuActuator.Begin()](KaijuSolutions.Agents.Actuators.KaijuActuator.md#KaijuSolutions_Agents_Actuators_KaijuActuator_Begin "KaijuActuator.Begin();")

[KaijuActuator.End()](KaijuSolutions.Agents.Actuators.KaijuActuator.md#KaijuSolutions_Agents_Actuators_KaijuActuator_End "KaijuActuator.End();")

[KaijuActuator.Handle()](KaijuSolutions.Agents.Actuators.KaijuActuator.md#KaijuSolutions_Agents_Actuators_KaijuActuator_Handle "KaijuActuator.Handle();")

[KaijuActuator.StepDeltaTime](KaijuSolutions.Agents.Actuators.KaijuActuator.md#KaijuSolutions_Agents_Actuators_KaijuActuator_StepDeltaTime "KaijuActuator.StepDeltaTime")

[KaijuBehaviour.OnPreSetPosition](KaijuSolutions.Agents.KaijuBehaviour.md#KaijuSolutions_Agents_KaijuBehaviour_OnPreSetPosition "KaijuBehaviour.OnPreSetPosition")

[KaijuBehaviour.OnPreSetPositionGlobal](KaijuSolutions.Agents.KaijuBehaviour.md#KaijuSolutions_Agents_KaijuBehaviour_OnPreSetPositionGlobal "KaijuBehaviour.OnPreSetPositionGlobal")

[KaijuBehaviour.OnSetPosition](KaijuSolutions.Agents.KaijuBehaviour.md#KaijuSolutions_Agents_KaijuBehaviour_OnSetPosition "KaijuBehaviour.OnSetPosition")

[KaijuBehaviour.OnSetPositionGlobal](KaijuSolutions.Agents.KaijuBehaviour.md#KaijuSolutions_Agents_KaijuBehaviour_OnSetPositionGlobal "KaijuBehaviour.OnSetPositionGlobal")

[KaijuBehaviour.OnPreSetOrientation](KaijuSolutions.Agents.KaijuBehaviour.md#KaijuSolutions_Agents_KaijuBehaviour_OnPreSetOrientation "KaijuBehaviour.OnPreSetOrientation")

[KaijuBehaviour.OnPreSetOrientationGlobal](KaijuSolutions.Agents.KaijuBehaviour.md#KaijuSolutions_Agents_KaijuBehaviour_OnPreSetOrientationGlobal "KaijuBehaviour.OnPreSetOrientationGlobal")

[KaijuBehaviour.OnSetOrientation](KaijuSolutions.Agents.KaijuBehaviour.md#KaijuSolutions_Agents_KaijuBehaviour_OnSetOrientation "KaijuBehaviour.OnSetOrientation")

[KaijuBehaviour.OnSetOrientationGlobal](KaijuSolutions.Agents.KaijuBehaviour.md#KaijuSolutions_Agents_KaijuBehaviour_OnSetOrientationGlobal "KaijuBehaviour.OnSetOrientationGlobal")

[KaijuBehaviour.OnPreSetScale](KaijuSolutions.Agents.KaijuBehaviour.md#KaijuSolutions_Agents_KaijuBehaviour_OnPreSetScale "KaijuBehaviour.OnPreSetScale")

[KaijuBehaviour.OnPreSetScaleGlobal](KaijuSolutions.Agents.KaijuBehaviour.md#KaijuSolutions_Agents_KaijuBehaviour_OnPreSetScaleGlobal "KaijuBehaviour.OnPreSetScaleGlobal")

[KaijuBehaviour.OnSetScale](KaijuSolutions.Agents.KaijuBehaviour.md#KaijuSolutions_Agents_KaijuBehaviour_OnSetScale "KaijuBehaviour.OnSetScale")

[KaijuBehaviour.OnSetScaleGlobal](KaijuSolutions.Agents.KaijuBehaviour.md#KaijuSolutions_Agents_KaijuBehaviour_OnSetScaleGlobal "KaijuBehaviour.OnSetScaleGlobal")

[KaijuBehaviour.Position](KaijuSolutions.Agents.KaijuBehaviour.md#KaijuSolutions_Agents_KaijuBehaviour_Position "KaijuBehaviour.Position")

[KaijuBehaviour.Position3](KaijuSolutions.Agents.KaijuBehaviour.md#KaijuSolutions_Agents_KaijuBehaviour_Position3 "KaijuBehaviour.Position3")

[KaijuBehaviour.LocalPosition](KaijuSolutions.Agents.KaijuBehaviour.md#KaijuSolutions_Agents_KaijuBehaviour_LocalPosition "KaijuBehaviour.LocalPosition")

[KaijuBehaviour.LocalPosition3](KaijuSolutions.Agents.KaijuBehaviour.md#KaijuSolutions_Agents_KaijuBehaviour_LocalPosition3 "KaijuBehaviour.LocalPosition3")

[KaijuBehaviour.X](KaijuSolutions.Agents.KaijuBehaviour.md#KaijuSolutions_Agents_KaijuBehaviour_X "KaijuBehaviour.X")

[KaijuBehaviour.LocalX](KaijuSolutions.Agents.KaijuBehaviour.md#KaijuSolutions_Agents_KaijuBehaviour_LocalX "KaijuBehaviour.LocalX")

[KaijuBehaviour.Y](KaijuSolutions.Agents.KaijuBehaviour.md#KaijuSolutions_Agents_KaijuBehaviour_Y "KaijuBehaviour.Y")

[KaijuBehaviour.LocalY](KaijuSolutions.Agents.KaijuBehaviour.md#KaijuSolutions_Agents_KaijuBehaviour_LocalY "KaijuBehaviour.LocalY")

[KaijuBehaviour.Z](KaijuSolutions.Agents.KaijuBehaviour.md#KaijuSolutions_Agents_KaijuBehaviour_Z "KaijuBehaviour.Z")

[KaijuBehaviour.LocalZ](KaijuSolutions.Agents.KaijuBehaviour.md#KaijuSolutions_Agents_KaijuBehaviour_LocalZ "KaijuBehaviour.LocalZ")

[KaijuBehaviour.Orientation](KaijuSolutions.Agents.KaijuBehaviour.md#KaijuSolutions_Agents_KaijuBehaviour_Orientation "KaijuBehaviour.Orientation")

[KaijuBehaviour.LocalOrientation](KaijuSolutions.Agents.KaijuBehaviour.md#KaijuSolutions_Agents_KaijuBehaviour_LocalOrientation "KaijuBehaviour.LocalOrientation")

[KaijuBehaviour.OrientationAngles](KaijuSolutions.Agents.KaijuBehaviour.md#KaijuSolutions_Agents_KaijuBehaviour_OrientationAngles "KaijuBehaviour.OrientationAngles")

[KaijuBehaviour.LocalOrientationAngles](KaijuSolutions.Agents.KaijuBehaviour.md#KaijuSolutions_Agents_KaijuBehaviour_LocalOrientationAngles "KaijuBehaviour.LocalOrientationAngles")

[KaijuBehaviour.OrientationQuaternion](KaijuSolutions.Agents.KaijuBehaviour.md#KaijuSolutions_Agents_KaijuBehaviour_OrientationQuaternion "KaijuBehaviour.OrientationQuaternion")

[KaijuBehaviour.LocalOrientationQuaternion](KaijuSolutions.Agents.KaijuBehaviour.md#KaijuSolutions_Agents_KaijuBehaviour_LocalOrientationQuaternion "KaijuBehaviour.LocalOrientationQuaternion")

[KaijuBehaviour.OrientationX](KaijuSolutions.Agents.KaijuBehaviour.md#KaijuSolutions_Agents_KaijuBehaviour_OrientationX "KaijuBehaviour.OrientationX")

[KaijuBehaviour.LocalOrientationX](KaijuSolutions.Agents.KaijuBehaviour.md#KaijuSolutions_Agents_KaijuBehaviour_LocalOrientationX "KaijuBehaviour.LocalOrientationX")

[KaijuBehaviour.OrientationY](KaijuSolutions.Agents.KaijuBehaviour.md#KaijuSolutions_Agents_KaijuBehaviour_OrientationY "KaijuBehaviour.OrientationY")

[KaijuBehaviour.LocalOrientationY](KaijuSolutions.Agents.KaijuBehaviour.md#KaijuSolutions_Agents_KaijuBehaviour_LocalOrientationY "KaijuBehaviour.LocalOrientationY")

[KaijuBehaviour.OrientationZ](KaijuSolutions.Agents.KaijuBehaviour.md#KaijuSolutions_Agents_KaijuBehaviour_OrientationZ "KaijuBehaviour.OrientationZ")

[KaijuBehaviour.LocalOrientationZ](KaijuSolutions.Agents.KaijuBehaviour.md#KaijuSolutions_Agents_KaijuBehaviour_LocalOrientationZ "KaijuBehaviour.LocalOrientationZ")

[KaijuBehaviour.OrientationQuaternionX](KaijuSolutions.Agents.KaijuBehaviour.md#KaijuSolutions_Agents_KaijuBehaviour_OrientationQuaternionX "KaijuBehaviour.OrientationQuaternionX")

[KaijuBehaviour.LocalOrientationQuaternionX](KaijuSolutions.Agents.KaijuBehaviour.md#KaijuSolutions_Agents_KaijuBehaviour_LocalOrientationQuaternionX "KaijuBehaviour.LocalOrientationQuaternionX")

[KaijuBehaviour.OrientationQuaternionY](KaijuSolutions.Agents.KaijuBehaviour.md#KaijuSolutions_Agents_KaijuBehaviour_OrientationQuaternionY "KaijuBehaviour.OrientationQuaternionY")

[KaijuBehaviour.LocalOrientationQuaternionY](KaijuSolutions.Agents.KaijuBehaviour.md#KaijuSolutions_Agents_KaijuBehaviour_LocalOrientationQuaternionY "KaijuBehaviour.LocalOrientationQuaternionY")

[KaijuBehaviour.OrientationQuaternionZ](KaijuSolutions.Agents.KaijuBehaviour.md#KaijuSolutions_Agents_KaijuBehaviour_OrientationQuaternionZ "KaijuBehaviour.OrientationQuaternionZ")

[KaijuBehaviour.LocalOrientationQuaternionZ](KaijuSolutions.Agents.KaijuBehaviour.md#KaijuSolutions_Agents_KaijuBehaviour_LocalOrientationQuaternionZ "KaijuBehaviour.LocalOrientationQuaternionZ")

[KaijuBehaviour.OrientationQuaternionW](KaijuSolutions.Agents.KaijuBehaviour.md#KaijuSolutions_Agents_KaijuBehaviour_OrientationQuaternionW "KaijuBehaviour.OrientationQuaternionW")

[KaijuBehaviour.LocalOrientationQuaternionW](KaijuSolutions.Agents.KaijuBehaviour.md#KaijuSolutions_Agents_KaijuBehaviour_LocalOrientationQuaternionW "KaijuBehaviour.LocalOrientationQuaternionW")

[KaijuBehaviour.LocalScale](KaijuSolutions.Agents.KaijuBehaviour.md#KaijuSolutions_Agents_KaijuBehaviour_LocalScale "KaijuBehaviour.LocalScale")

[KaijuBehaviour.LocalScaleX](KaijuSolutions.Agents.KaijuBehaviour.md#KaijuSolutions_Agents_KaijuBehaviour_LocalScaleX "KaijuBehaviour.LocalScaleX")

[KaijuBehaviour.LocalScaleY](KaijuSolutions.Agents.KaijuBehaviour.md#KaijuSolutions_Agents_KaijuBehaviour_LocalScaleY "KaijuBehaviour.LocalScaleY")

[KaijuBehaviour.LocalScaleZ](KaijuSolutions.Agents.KaijuBehaviour.md#KaijuSolutions_Agents_KaijuBehaviour_LocalScaleZ "KaijuBehaviour.LocalScaleZ")

[KaijuBehaviour.GlobalScale](KaijuSolutions.Agents.KaijuBehaviour.md#KaijuSolutions_Agents_KaijuBehaviour_GlobalScale "KaijuBehaviour.GlobalScale")

[KaijuBehaviour.GlobalScaleX](KaijuSolutions.Agents.KaijuBehaviour.md#KaijuSolutions_Agents_KaijuBehaviour_GlobalScaleX "KaijuBehaviour.GlobalScaleX")

[KaijuBehaviour.GlobalScaleY](KaijuSolutions.Agents.KaijuBehaviour.md#KaijuSolutions_Agents_KaijuBehaviour_GlobalScaleY "KaijuBehaviour.GlobalScaleY")

[KaijuBehaviour.GlobalScaleZ](KaijuSolutions.Agents.KaijuBehaviour.md#KaijuSolutions_Agents_KaijuBehaviour_GlobalScaleZ "KaijuBehaviour.GlobalScaleZ")

[KaijuBehaviour.LocalToWorld](KaijuSolutions.Agents.KaijuBehaviour.md#KaijuSolutions_Agents_KaijuBehaviour_LocalToWorld "KaijuBehaviour.LocalToWorld")

[KaijuBehaviour.WorldToLocal](KaijuSolutions.Agents.KaijuBehaviour.md#KaijuSolutions_Agents_KaijuBehaviour_WorldToLocal "KaijuBehaviour.WorldToLocal")

[KaijuBehaviour.Forward](KaijuSolutions.Agents.KaijuBehaviour.md#KaijuSolutions_Agents_KaijuBehaviour_Forward "KaijuBehaviour.Forward")

[KaijuBehaviour.Forward3](KaijuSolutions.Agents.KaijuBehaviour.md#KaijuSolutions_Agents_KaijuBehaviour_Forward3 "KaijuBehaviour.Forward3")

[KaijuBehaviour.Backwards](KaijuSolutions.Agents.KaijuBehaviour.md#KaijuSolutions_Agents_KaijuBehaviour_Backwards "KaijuBehaviour.Backwards")

[KaijuBehaviour.Up](KaijuSolutions.Agents.KaijuBehaviour.md#KaijuSolutions_Agents_KaijuBehaviour_Up "KaijuBehaviour.Up")

[KaijuBehaviour.Down](KaijuSolutions.Agents.KaijuBehaviour.md#KaijuSolutions_Agents_KaijuBehaviour_Down "KaijuBehaviour.Down")

[KaijuBehaviour.Right](KaijuSolutions.Agents.KaijuBehaviour.md#KaijuSolutions_Agents_KaijuBehaviour_Right "KaijuBehaviour.Right")

[KaijuBehaviour.Left](KaijuSolutions.Agents.KaijuBehaviour.md#KaijuSolutions_Agents_KaijuBehaviour_Left "KaijuBehaviour.Left")

[KaijuBehaviour.Parent](KaijuSolutions.Agents.KaijuBehaviour.md#KaijuSolutions_Agents_KaijuBehaviour_Parent "KaijuBehaviour.Parent")

[KaijuBehaviour.Root](KaijuSolutions.Agents.KaijuBehaviour.md#KaijuSolutions_Agents_KaijuBehaviour_Root "KaijuBehaviour.Root")

[KaijuBehaviour.ChildCount](KaijuSolutions.Agents.KaijuBehaviour.md#KaijuSolutions_Agents_KaijuBehaviour_ChildCount "KaijuBehaviour.ChildCount")

[KaijuBehaviour.HasChanged](KaijuSolutions.Agents.KaijuBehaviour.md#KaijuSolutions_Agents_KaijuBehaviour_HasChanged "KaijuBehaviour.HasChanged")

[KaijuBehaviour.HierarchyCount](KaijuSolutions.Agents.KaijuBehaviour.md#KaijuSolutions_Agents_KaijuBehaviour_HierarchyCount "KaijuBehaviour.HierarchyCount")

[KaijuBehaviour.HierarchyCapacity](KaijuSolutions.Agents.KaijuBehaviour.md#KaijuSolutions_Agents_KaijuBehaviour_HierarchyCapacity "KaijuBehaviour.HierarchyCapacity")

[KaijuBehaviour.Layer](KaijuSolutions.Agents.KaijuBehaviour.md#KaijuSolutions_Agents_KaijuBehaviour_Layer "KaijuBehaviour.Layer")

[KaijuBehaviour.ComponentCount](KaijuSolutions.Agents.KaijuBehaviour.md#KaijuSolutions_Agents_KaijuBehaviour_ComponentCount "KaijuBehaviour.ComponentCount")

[KaijuBehaviour.ActiveInHierarchy](KaijuSolutions.Agents.KaijuBehaviour.md#KaijuSolutions_Agents_KaijuBehaviour_ActiveInHierarchy "KaijuBehaviour.ActiveInHierarchy")

[KaijuBehaviour.ActiveSelf](KaijuSolutions.Agents.KaijuBehaviour.md#KaijuSolutions_Agents_KaijuBehaviour_ActiveSelf "KaijuBehaviour.ActiveSelf")

[KaijuBehaviour.IsStatic](KaijuSolutions.Agents.KaijuBehaviour.md#KaijuSolutions_Agents_KaijuBehaviour_IsStatic "KaijuBehaviour.IsStatic")

[KaijuBehaviour.Scene](KaijuSolutions.Agents.KaijuBehaviour.md#KaijuSolutions_Agents_KaijuBehaviour_Scene "KaijuBehaviour.Scene")

###### **Namespace**: [KaijuSolutions.Agents.Actuators](KaijuSolutions.Agents.Actuators.md "KaijuSolutions.Agents.Actuators")

<a id="KaijuSolutions_Agents_Actuators_KaijuEverythingAttackActuator_syntax"></a>

##### Syntax

```csharp
public class KaijuEverythingAttackActuator : KaijuAttackActuator
```

<a id="properties"></a>

### Properties

<a id="KaijuSolutions_Agents_Actuators_KaijuEverythingAttackActuator_Matcher_"></a>

<a id="KaijuSolutions_Agents_Actuators_KaijuEverythingAttackActuator_Matcher"></a>

#### Matcher

What to match names of the objects to provide extra filtering.

##### Declaration

```csharp
public List<KaijuAgentsMultiMatcher> Matcher { get; set; }
```

##### Property Value

| Type | Description |
| --- | --- |
| System.Collections.Generic.List&lt;[KaijuAgentsMultiMatcher](KaijuSolutions.Agents.KaijuAgentsMultiMatcher.md "KaijuAgentsMultiMatcher")&gt; |  |

<a id="methods"></a>

### Methods

<a id="KaijuSolutions_Agents_Actuators_KaijuEverythingAttackActuator_HandleHit_"></a>

<a id="KaijuSolutions_Agents_Actuators_KaijuEverythingAttackActuator_HandleHit_RaycastHit_Transform_"></a>

#### HandleHit(RaycastHit, Transform)

Handle the hit logic.

##### Declaration

```csharp
protected override bool HandleHit(RaycastHit hit, Transform t)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| RaycastHit | hit | The hit details. |
| Transform | t | The transform currently being checked. This may not be the same as the one in the hit parameter in the case of checking parents. |

##### Returns

| Type | Description |
| --- | --- |
| System.Boolean | If the attack was a success or not. |

##### Overrides

[KaijuAttackActuator.HandleHit(RaycastHit, Transform)](KaijuSolutions.Agents.Actuators.KaijuAttackActuator.md#KaijuSolutions_Agents_Actuators_KaijuAttackActuator_HandleHit_RaycastHit_Transform_ "KaijuAttackActuator.HandleHit(RaycastHit, Transform);")

<a id="operators"></a>

### Operators

<a id="KaijuSolutions_Agents_Actuators_KaijuEverythingAttackActuator_op_Implicit_"></a>

<a id="KaijuSolutions_Agents_Actuators_KaijuEverythingAttackActuator_op_Implicit_GameObject__KaijuSolutions_Agents_Actuators_KaijuEverythingAttackActuator"></a>

#### Implicit(GameObject to KaijuEverythingAttackActuator)

Implicit conversion from a [GameObject](https://docs.unity.com/en-us/engine/latest/manual/working-with-gameobjects/gameobject-fundamentals/class-game-object "GameObject").

##### Declaration

```csharp
public static implicit operator KaijuEverythingAttackActuator(GameObject o)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| GameObject | o | The [GameObject](https://docs.unity.com/en-us/engine/latest/manual/working-with-gameobjects/gameobject-fundamentals/class-game-object "GameObject"). |

##### Returns

| Type | Description |
| --- | --- |
| [KaijuEverythingAttackActuator](KaijuSolutions.Agents.Actuators.KaijuEverythingAttackActuator.md "KaijuEverythingAttackActuator") | The everything attack actuator attached to the [GameObject](https://docs.unity.com/en-us/engine/latest/manual/working-with-gameobjects/gameobject-fundamentals/class-game-object "GameObject") if there was one. |

<a id="KaijuSolutions_Agents_Actuators_KaijuEverythingAttackActuator_op_Implicit_"></a>

<a id="KaijuSolutions_Agents_Actuators_KaijuEverythingAttackActuator_op_Implicit_KaijuSolutions_Agents_Actuators_KaijuEverythingAttackActuator__KaijuSolutions_Agents_KaijuAgent"></a>

#### Implicit(KaijuEverythingAttackActuator to KaijuAgent)

Implicit conversion to a [KaijuAgent](KaijuSolutions.Agents.KaijuAgent.md "KaijuAgent").

##### Declaration

```csharp
public static implicit operator KaijuAgent(KaijuEverythingAttackActuator s)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| [KaijuEverythingAttackActuator](KaijuSolutions.Agents.Actuators.KaijuEverythingAttackActuator.md "KaijuEverythingAttackActuator") | s | The everything attack actuator. |

##### Returns

| Type | Description |
| --- | --- |
| [KaijuAgent](KaijuSolutions.Agents.KaijuAgent.md "KaijuAgent") | The [KaijuAgent](KaijuSolutions.Agents.KaijuAgent.md "KaijuAgent") attached to the everything attack actuator if there was one. |

<a id="KaijuSolutions_Agents_Actuators_KaijuEverythingAttackActuator_op_Implicit_"></a>

<a id="KaijuSolutions_Agents_Actuators_KaijuEverythingAttackActuator_op_Implicit_Transform__KaijuSolutions_Agents_Actuators_KaijuEverythingAttackActuator"></a>

#### Implicit(Transform to KaijuEverythingAttackActuator)

Implicit conversion from a [transform](https://docs.unity.com/en-us/engine/latest/manual/working-with-gameobjects/transforms/class-transform "transform").

##### Declaration

```csharp
public static implicit operator KaijuEverythingAttackActuator(Transform t)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Transform | t | The [transform](https://docs.unity.com/en-us/engine/latest/manual/working-with-gameobjects/transforms/class-transform "transform"). |

##### Returns

| Type | Description |
| --- | --- |
| [KaijuEverythingAttackActuator](KaijuSolutions.Agents.Actuators.KaijuEverythingAttackActuator.md "KaijuEverythingAttackActuator") | The everything attack actuator attached to the [transform](https://docs.unity.com/en-us/engine/latest/manual/working-with-gameobjects/transforms/class-transform "transform") if there was one. |