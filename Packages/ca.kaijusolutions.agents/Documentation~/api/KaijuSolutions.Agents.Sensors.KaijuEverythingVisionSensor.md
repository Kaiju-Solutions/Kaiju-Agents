<a id="KaijuSolutions_Agents_Sensors_KaijuEverythingVisionSensor"></a>

# Class KaijuEverythingVisionSensor

[KaijuVisionSensor&lt;T&gt;](KaijuSolutions.Agents.Sensors.KaijuVisionSensor-1.md "KaijuVisionSensor<T>") based on [transforms](https://docs.unity.com/en-us/engine/latest/manual/working-with-gameobjects/transforms/class-transform "transforms"), allowing it to see anything. You can optionally filter objects by name to limit what is returned. While this [KaijuSensor](KaijuSolutions.Agents.Sensors.KaijuSensor.md "KaijuSensor") can be highly versatile, if performance is a concern, it is recommended to extend [KaijuVisionSensor&lt;T&gt;](KaijuSolutions.Agents.Sensors.KaijuVisionSensor-1.md "KaijuVisionSensor<T>") for a specific [component](https://docs.unity.com/en-us/engine/latest/manual/working-with-gameobjects/unity-components/components "component") type you are interested in rather than using this.

##### Inheritance

System.Object

[KaijuBehaviour](KaijuSolutions.Agents.KaijuBehaviour.md "KaijuBehaviour")

[KaijuSensor](KaijuSolutions.Agents.Sensors.KaijuSensor.md "KaijuSensor")

[KaijuVisionSensor](KaijuSolutions.Agents.Sensors.KaijuVisionSensor-1.md "KaijuVisionSensor<T>")

&lt;

Transform

&gt;

KaijuEverythingVisionSensor

##### Inherited Members

[KaijuVisionSensor&lt;Transform&gt;.Distance](KaijuSolutions.Agents.Sensors.KaijuVisionSensor-1.md#KaijuSolutions_Agents_Sensors_KaijuVisionSensor_1_Distance "KaijuVisionSensor<T>.Distance")

[KaijuVisionSensor&lt;Transform&gt;.spatialVision](KaijuSolutions.Agents.Sensors.KaijuVisionSensor-1.md#KaijuSolutions_Agents_Sensors_KaijuVisionSensor_1_spatialVision "KaijuVisionSensor<T>.spatialVision")

[KaijuVisionSensor&lt;Transform&gt;.Angle](KaijuSolutions.Agents.Sensors.KaijuVisionSensor-1.md#KaijuSolutions_Agents_Sensors_KaijuVisionSensor_1_Angle "KaijuVisionSensor<T>.Angle")

[KaijuVisionSensor&lt;Transform&gt;.lineOfSight](KaijuSolutions.Agents.Sensors.KaijuVisionSensor-1.md#KaijuSolutions_Agents_Sensors_KaijuVisionSensor_1_lineOfSight "KaijuVisionSensor<T>.lineOfSight")

[KaijuVisionSensor&lt;Transform&gt;.Radius](KaijuSolutions.Agents.Sensors.KaijuVisionSensor-1.md#KaijuSolutions_Agents_Sensors_KaijuVisionSensor_1_Radius "KaijuVisionSensor<T>.Radius")

[KaijuVisionSensor&lt;Transform&gt;.offset](KaijuSolutions.Agents.Sensors.KaijuVisionSensor-1.md#KaijuSolutions_Agents_Sensors_KaijuVisionSensor_1_offset "KaijuVisionSensor<T>.offset")

[KaijuVisionSensor&lt;Transform&gt;.mask](KaijuSolutions.Agents.Sensors.KaijuVisionSensor-1.md#KaijuSolutions_Agents_Sensors_KaijuVisionSensor_1_mask "KaijuVisionSensor<T>.mask")

[KaijuVisionSensor&lt;Transform&gt;.triggers](KaijuSolutions.Agents.Sensors.KaijuVisionSensor-1.md#KaijuSolutions_Agents_Sensors_KaijuVisionSensor_1_triggers "KaijuVisionSensor<T>.triggers")

[KaijuVisionSensor&lt;Transform&gt;.observables](KaijuSolutions.Agents.Sensors.KaijuVisionSensor-1.md#KaijuSolutions_Agents_Sensors_KaijuVisionSensor_1_observables "KaijuVisionSensor<T>.observables")

[KaijuVisionSensor&lt;Transform&gt;.HasObserved](KaijuSolutions.Agents.Sensors.KaijuVisionSensor-1.md#KaijuSolutions_Agents_Sensors_KaijuVisionSensor_1_HasObserved "KaijuVisionSensor<T>.HasObserved")

[KaijuVisionSensor&lt;Transform&gt;.ObservedCount](KaijuSolutions.Agents.Sensors.KaijuVisionSensor-1.md#KaijuSolutions_Agents_Sensors_KaijuVisionSensor_1_ObservedCount "KaijuVisionSensor<T>.ObservedCount")

[KaijuVisionSensor&lt;Transform&gt;.Observed](KaijuSolutions.Agents.Sensors.KaijuVisionSensor-1.md#KaijuSolutions_Agents_Sensors_KaijuVisionSensor_1_Observed "KaijuVisionSensor<T>.Observed")

[KaijuVisionSensor&lt;Transform&gt;.Nearest(Single, Boolean)](KaijuSolutions.Agents.Sensors.KaijuVisionSensor-1.md#KaijuSolutions_Agents_Sensors_KaijuVisionSensor_1_Nearest_System_Single__System_Boolean_ "KaijuVisionSensor<T>.Nearest(out float, bool);")

[KaijuVisionSensor&lt;Transform&gt;.Nearest3(Single, Boolean)](KaijuSolutions.Agents.Sensors.KaijuVisionSensor-1.md#KaijuSolutions_Agents_Sensors_KaijuVisionSensor_1_Nearest3_System_Single__System_Boolean_ "KaijuVisionSensor<T>.Nearest3(out float, bool);")

[KaijuVisionSensor&lt;Transform&gt;.Farthest(Single, Boolean)](KaijuSolutions.Agents.Sensors.KaijuVisionSensor-1.md#KaijuSolutions_Agents_Sensors_KaijuVisionSensor_1_Farthest_System_Single__System_Boolean_ "KaijuVisionSensor<T>.Farthest(out float, bool);")

[KaijuVisionSensor&lt;Transform&gt;.Farthest3(Single, Boolean)](KaijuSolutions.Agents.Sensors.KaijuVisionSensor-1.md#KaijuSolutions_Agents_Sensors_KaijuVisionSensor_1_Farthest3_System_Single__System_Boolean_ "KaijuVisionSensor<T>.Farthest3(out float, bool);")

[KaijuVisionSensor&lt;Transform&gt;.NearestPosition(Boolean)](KaijuSolutions.Agents.Sensors.KaijuVisionSensor-1.md#KaijuSolutions_Agents_Sensors_KaijuVisionSensor_1_NearestPosition_System_Boolean_ "KaijuVisionSensor<T>.NearestPosition(bool);")

[KaijuVisionSensor&lt;Transform&gt;.NearestPosition3(Boolean)](KaijuSolutions.Agents.Sensors.KaijuVisionSensor-1.md#KaijuSolutions_Agents_Sensors_KaijuVisionSensor_1_NearestPosition3_System_Boolean_ "KaijuVisionSensor<T>.NearestPosition3(bool);")

[KaijuVisionSensor&lt;Transform&gt;.FarthestPosition(Boolean)](KaijuSolutions.Agents.Sensors.KaijuVisionSensor-1.md#KaijuSolutions_Agents_Sensors_KaijuVisionSensor_1_FarthestPosition_System_Boolean_ "KaijuVisionSensor<T>.FarthestPosition(bool);")

[KaijuVisionSensor&lt;Transform&gt;.FarthestPosition3(Boolean)](KaijuSolutions.Agents.Sensors.KaijuVisionSensor-1.md#KaijuSolutions_Agents_Sensors_KaijuVisionSensor_1_FarthestPosition3_System_Boolean_ "KaijuVisionSensor<T>.FarthestPosition3(bool);")

[KaijuVisionSensor&lt;Transform&gt;.SortDistance(Boolean, Nullable&lt;KaijuAngleSortMode&gt;)](KaijuSolutions.Agents.Sensors.KaijuVisionSensor-1.md#KaijuSolutions_Agents_Sensors_KaijuVisionSensor_1_SortDistance_System_Boolean_System_Nullable_KaijuSolutions_Agents_Extensions_KaijuAngleSortMode__ "KaijuVisionSensor<T>.SortDistance(bool, Nullable<KaijuAngleSortMode>);")

[KaijuVisionSensor&lt;Transform&gt;.SortDistance3(Boolean, Nullable&lt;KaijuAngleSortMode&gt;)](KaijuSolutions.Agents.Sensors.KaijuVisionSensor-1.md#KaijuSolutions_Agents_Sensors_KaijuVisionSensor_1_SortDistance3_System_Boolean_System_Nullable_KaijuSolutions_Agents_Extensions_KaijuAngleSortMode__ "KaijuVisionSensor<T>.SortDistance3(bool, Nullable<KaijuAngleSortMode>);")

[KaijuVisionSensor&lt;Transform&gt;.SortAngle(KaijuAngleSortMode, Nullable&lt;Boolean&gt;)](KaijuSolutions.Agents.Sensors.KaijuVisionSensor-1.md#KaijuSolutions_Agents_Sensors_KaijuVisionSensor_1_SortAngle_KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__ "KaijuVisionSensor<T>.SortAngle(KaijuAngleSortMode, Nullable<bool>);")

[KaijuVisionSensor&lt;Transform&gt;.SortDistance(Transform[], Boolean, Nullable&lt;KaijuAngleSortMode&gt;)](KaijuSolutions.Agents.Sensors.KaijuVisionSensor-1.md#KaijuSolutions_Agents_Sensors_KaijuVisionSensor_1_SortDistance__0___System_Boolean_System_Nullable_KaijuSolutions_Agents_Extensions_KaijuAngleSortMode__ "KaijuVisionSensor<T>.SortDistance(T[], bool, Nullable<KaijuAngleSortMode>);")

[KaijuVisionSensor&lt;Transform&gt;.SortDistance3(Transform[], Boolean, Nullable&lt;KaijuAngleSortMode&gt;)](KaijuSolutions.Agents.Sensors.KaijuVisionSensor-1.md#KaijuSolutions_Agents_Sensors_KaijuVisionSensor_1_SortDistance3__0___System_Boolean_System_Nullable_KaijuSolutions_Agents_Extensions_KaijuAngleSortMode__ "KaijuVisionSensor<T>.SortDistance3(T[], bool, Nullable<KaijuAngleSortMode>);")

[KaijuVisionSensor&lt;Transform&gt;.SortAngle(Transform[], KaijuAngleSortMode, Nullable&lt;Boolean&gt;)](KaijuSolutions.Agents.Sensors.KaijuVisionSensor-1.md#KaijuSolutions_Agents_Sensors_KaijuVisionSensor_1_SortAngle__0___KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__ "KaijuVisionSensor<T>.SortAngle(T[], KaijuAngleSortMode, Nullable<bool>);")

[KaijuVisionSensor&lt;Transform&gt;.SortDistancePosition(Boolean, Nullable&lt;KaijuAngleSortMode&gt;, Boolean)](KaijuSolutions.Agents.Sensors.KaijuVisionSensor-1.md#KaijuSolutions_Agents_Sensors_KaijuVisionSensor_1_SortDistancePosition_System_Boolean_System_Nullable_KaijuSolutions_Agents_Extensions_KaijuAngleSortMode__System_Boolean_ "KaijuVisionSensor<T>.SortDistancePosition(bool, Nullable<KaijuAngleSortMode>, bool);")

[KaijuVisionSensor&lt;Transform&gt;.SortDistancePosition3(Boolean, Nullable&lt;KaijuAngleSortMode&gt;, Boolean)](KaijuSolutions.Agents.Sensors.KaijuVisionSensor-1.md#KaijuSolutions_Agents_Sensors_KaijuVisionSensor_1_SortDistancePosition3_System_Boolean_System_Nullable_KaijuSolutions_Agents_Extensions_KaijuAngleSortMode__System_Boolean_ "KaijuVisionSensor<T>.SortDistancePosition3(bool, Nullable<KaijuAngleSortMode>, bool);")

[KaijuVisionSensor&lt;Transform&gt;.SortDistance3Position(Boolean, Nullable&lt;KaijuAngleSortMode&gt;, Boolean)](KaijuSolutions.Agents.Sensors.KaijuVisionSensor-1.md#KaijuSolutions_Agents_Sensors_KaijuVisionSensor_1_SortDistance3Position_System_Boolean_System_Nullable_KaijuSolutions_Agents_Extensions_KaijuAngleSortMode__System_Boolean_ "KaijuVisionSensor<T>.SortDistance3Position(bool, Nullable<KaijuAngleSortMode>, bool);")

[KaijuVisionSensor&lt;Transform&gt;.SortDistance3Position3(Boolean, Nullable&lt;KaijuAngleSortMode&gt;, Boolean)](KaijuSolutions.Agents.Sensors.KaijuVisionSensor-1.md#KaijuSolutions_Agents_Sensors_KaijuVisionSensor_1_SortDistance3Position3_System_Boolean_System_Nullable_KaijuSolutions_Agents_Extensions_KaijuAngleSortMode__System_Boolean_ "KaijuVisionSensor<T>.SortDistance3Position3(bool, Nullable<KaijuAngleSortMode>, bool);")

[KaijuVisionSensor&lt;Transform&gt;.SortAnglePosition(KaijuAngleSortMode, Nullable&lt;Boolean&gt;, Boolean)](KaijuSolutions.Agents.Sensors.KaijuVisionSensor-1.md#KaijuSolutions_Agents_Sensors_KaijuVisionSensor_1_SortAnglePosition_KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__System_Boolean_ "KaijuVisionSensor<T>.SortAnglePosition(KaijuAngleSortMode, Nullable<bool>, bool);")

[KaijuVisionSensor&lt;Transform&gt;.SortAnglePosition3(KaijuAngleSortMode, Nullable&lt;Boolean&gt;, Boolean)](KaijuSolutions.Agents.Sensors.KaijuVisionSensor-1.md#KaijuSolutions_Agents_Sensors_KaijuVisionSensor_1_SortAnglePosition3_KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__System_Boolean_ "KaijuVisionSensor<T>.SortAnglePosition3(KaijuAngleSortMode, Nullable<bool>, bool);")

[KaijuVisionSensor&lt;Transform&gt;.SortDistancePosition(Vector2[], Boolean, Nullable&lt;KaijuAngleSortMode&gt;, Boolean)](KaijuSolutions.Agents.Sensors.KaijuVisionSensor-1.md#KaijuSolutions_Agents_Sensors_KaijuVisionSensor_1_SortDistancePosition_Vector2___System_Boolean_System_Nullable_KaijuSolutions_Agents_Extensions_KaijuAngleSortMode__System_Boolean_ "KaijuVisionSensor<T>.SortDistancePosition(Vector2[], bool, Nullable<KaijuAngleSortMode>, bool);")

[KaijuVisionSensor&lt;Transform&gt;.SortDistancePosition(Vector3[], Boolean, Nullable&lt;KaijuAngleSortMode&gt;, Boolean)](KaijuSolutions.Agents.Sensors.KaijuVisionSensor-1.md#KaijuSolutions_Agents_Sensors_KaijuVisionSensor_1_SortDistancePosition_Vector3___System_Boolean_System_Nullable_KaijuSolutions_Agents_Extensions_KaijuAngleSortMode__System_Boolean_ "KaijuVisionSensor<T>.SortDistancePosition(Vector3[], bool, Nullable<KaijuAngleSortMode>, bool);")

[KaijuVisionSensor&lt;Transform&gt;.SortDistance3Position(Vector2[], Boolean, Nullable&lt;KaijuAngleSortMode&gt;, Boolean)](KaijuSolutions.Agents.Sensors.KaijuVisionSensor-1.md#KaijuSolutions_Agents_Sensors_KaijuVisionSensor_1_SortDistance3Position_Vector2___System_Boolean_System_Nullable_KaijuSolutions_Agents_Extensions_KaijuAngleSortMode__System_Boolean_ "KaijuVisionSensor<T>.SortDistance3Position(Vector2[], bool, Nullable<KaijuAngleSortMode>, bool);")

[KaijuVisionSensor&lt;Transform&gt;.SortDistance3Position(Vector3[], Boolean, Nullable&lt;KaijuAngleSortMode&gt;, Boolean)](KaijuSolutions.Agents.Sensors.KaijuVisionSensor-1.md#KaijuSolutions_Agents_Sensors_KaijuVisionSensor_1_SortDistance3Position_Vector3___System_Boolean_System_Nullable_KaijuSolutions_Agents_Extensions_KaijuAngleSortMode__System_Boolean_ "KaijuVisionSensor<T>.SortDistance3Position(Vector3[], bool, Nullable<KaijuAngleSortMode>, bool);")

[KaijuVisionSensor&lt;Transform&gt;.SortAnglePosition(Vector2[], KaijuAngleSortMode, Nullable&lt;Boolean&gt;, Boolean)](KaijuSolutions.Agents.Sensors.KaijuVisionSensor-1.md#KaijuSolutions_Agents_Sensors_KaijuVisionSensor_1_SortAnglePosition_Vector2___KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__System_Boolean_ "KaijuVisionSensor<T>.SortAnglePosition(Vector2[], KaijuAngleSortMode, Nullable<bool>, bool);")

[KaijuVisionSensor&lt;Transform&gt;.SortAnglePosition3(Vector3[], KaijuAngleSortMode, Nullable&lt;Boolean&gt;, Boolean)](KaijuSolutions.Agents.Sensors.KaijuVisionSensor-1.md#KaijuSolutions_Agents_Sensors_KaijuVisionSensor_1_SortAnglePosition3_Vector3___KaijuSolutions_Agents_Extensions_KaijuAngleSortMode_System_Nullable_System_Boolean__System_Boolean_ "KaijuVisionSensor<T>.SortAnglePosition3(Vector3[], KaijuAngleSortMode, Nullable<bool>, bool);")

[KaijuVisionSensor&lt;Transform&gt;.CandidatesExamined](KaijuSolutions.Agents.Sensors.KaijuVisionSensor-1.md#KaijuSolutions_Agents_Sensors_KaijuVisionSensor_1_CandidatesExamined "KaijuVisionSensor<T>.CandidatesExamined")

[KaijuVisionSensor&lt;Transform&gt;.SightQueries](KaijuSolutions.Agents.Sensors.KaijuVisionSensor-1.md#KaijuSolutions_Agents_Sensors_KaijuVisionSensor_1_SightQueries "KaijuVisionSensor<T>.SightQueries")

[KaijuVisionSensor&lt;Transform&gt;.TryGetNearest(Transform)](KaijuSolutions.Agents.Sensors.KaijuVisionSensor-1.md#KaijuSolutions_Agents_Sensors_KaijuVisionSensor_1_TryGetNearest__0__ "KaijuVisionSensor<T>.TryGetNearest(out T);")

[KaijuVisionSensor&lt;Transform&gt;.Run()](KaijuSolutions.Agents.Sensors.KaijuVisionSensor-1.md#KaijuSolutions_Agents_Sensors_KaijuVisionSensor_1_Run "KaijuVisionSensor<T>.Run();")

[KaijuVisionSensor&lt;Transform&gt;.Cleanup()](KaijuSolutions.Agents.Sensors.KaijuVisionSensor-1.md#KaijuSolutions_Agents_Sensors_KaijuVisionSensor_1_Cleanup "KaijuVisionSensor<T>.Cleanup();")

[KaijuSensor.OnSense](KaijuSolutions.Agents.Sensors.KaijuSensor.md#KaijuSolutions_Agents_Sensors_KaijuSensor_OnSense "KaijuSensor.OnSense")

[KaijuSensor.OnSenseGlobal](KaijuSolutions.Agents.Sensors.KaijuSensor.md#KaijuSolutions_Agents_Sensors_KaijuSensor_OnSenseGlobal "KaijuSensor.OnSenseGlobal")

[KaijuSensor.OnEnabled](KaijuSolutions.Agents.Sensors.KaijuSensor.md#KaijuSolutions_Agents_Sensors_KaijuSensor_OnEnabled "KaijuSensor.OnEnabled")

[KaijuSensor.OnEnabledGlobal](KaijuSolutions.Agents.Sensors.KaijuSensor.md#KaijuSolutions_Agents_Sensors_KaijuSensor_OnEnabledGlobal "KaijuSensor.OnEnabledGlobal")

[KaijuSensor.OnDisabled](KaijuSolutions.Agents.Sensors.KaijuSensor.md#KaijuSolutions_Agents_Sensors_KaijuSensor_OnDisabled "KaijuSensor.OnDisabled")

[KaijuSensor.OnDisabledGlobal](KaijuSolutions.Agents.Sensors.KaijuSensor.md#KaijuSolutions_Agents_Sensors_KaijuSensor_OnDisabledGlobal "KaijuSensor.OnDisabledGlobal")

[KaijuSensor.automatic](KaijuSolutions.Agents.Sensors.KaijuSensor.md#KaijuSolutions_Agents_Sensors_KaijuSensor_automatic "KaijuSensor.automatic")

[KaijuSensor.Agent](KaijuSolutions.Agents.Sensors.KaijuSensor.md#KaijuSolutions_Agents_Sensors_KaijuSensor_Agent "KaijuSensor.Agent")

[KaijuSensor.Sense()](KaijuSolutions.Agents.Sensors.KaijuSensor.md#KaijuSolutions_Agents_Sensors_KaijuSensor_Sense "KaijuSensor.Sense();")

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

###### **Namespace**: [KaijuSolutions.Agents.Sensors](KaijuSolutions.Agents.Sensors.md "KaijuSolutions.Agents.Sensors")

<a id="KaijuSolutions_Agents_Sensors_KaijuEverythingVisionSensor_syntax"></a>

##### Syntax

```csharp
public class KaijuEverythingVisionSensor : KaijuVisionSensor<Transform>
```

<a id="properties"></a>

### Properties

<a id="KaijuSolutions_Agents_Sensors_KaijuEverythingVisionSensor_Matcher_"></a>

<a id="KaijuSolutions_Agents_Sensors_KaijuEverythingVisionSensor_Matcher"></a>

#### Matcher

What to match names of the objects to provide extra filtering. Note this only applies to collecting default observables and not if you set any observables explicitly.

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

<a id="KaijuSolutions_Agents_Sensors_KaijuEverythingVisionSensor_DefaultObservables_"></a>

<a id="KaijuSolutions_Agents_Sensors_KaijuEverythingVisionSensor_DefaultObservables"></a>

#### DefaultObservables()

If there are no explicitly defined observable objects, define how to query for default observables.

##### Declaration

```csharp
protected override IEnumerable<Transform> DefaultObservables()
```

##### Returns

| Type | Description |
| --- | --- |
| System.Collections.Generic.IEnumerable&lt;Transform&gt; | All active instances. |

##### Overrides

KaijuSolutions.Agents.Sensors.KaijuVisionSensor&lt;Transform&gt;.DefaultObservables()

<a id="operators"></a>

### Operators

<a id="KaijuSolutions_Agents_Sensors_KaijuEverythingVisionSensor_op_Implicit_"></a>

<a id="KaijuSolutions_Agents_Sensors_KaijuEverythingVisionSensor_op_Implicit_GameObject__KaijuSolutions_Agents_Sensors_KaijuEverythingVisionSensor"></a>

#### Implicit(GameObject to KaijuEverythingVisionSensor)

Implicit conversion from a [GameObject](https://docs.unity.com/en-us/engine/latest/manual/working-with-gameobjects/gameobject-fundamentals/class-game-object "GameObject").

##### Declaration

```csharp
public static implicit operator KaijuEverythingVisionSensor(GameObject o)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| GameObject | o | The [GameObject](https://docs.unity.com/en-us/engine/latest/manual/working-with-gameobjects/gameobject-fundamentals/class-game-object "GameObject"). |

##### Returns

| Type | Description |
| --- | --- |
| [KaijuEverythingVisionSensor](KaijuSolutions.Agents.Sensors.KaijuEverythingVisionSensor.md "KaijuEverythingVisionSensor") | The [KaijuEverythingVisionSensor](KaijuSolutions.Agents.Sensors.KaijuEverythingVisionSensor.md "KaijuEverythingVisionSensor") attached to the [GameObject](https://docs.unity.com/en-us/engine/latest/manual/working-with-gameobjects/gameobject-fundamentals/class-game-object "GameObject") if there was one. |

<a id="KaijuSolutions_Agents_Sensors_KaijuEverythingVisionSensor_op_Implicit_"></a>

<a id="KaijuSolutions_Agents_Sensors_KaijuEverythingVisionSensor_op_Implicit_KaijuSolutions_Agents_Sensors_KaijuEverythingVisionSensor__KaijuSolutions_Agents_KaijuAgent"></a>

#### Implicit(KaijuEverythingVisionSensor to KaijuAgent)

Implicit conversion to a [KaijuAgent](KaijuSolutions.Agents.KaijuAgent.md "KaijuAgent").

##### Declaration

```csharp
public static implicit operator KaijuAgent(KaijuEverythingVisionSensor s)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| [KaijuEverythingVisionSensor](KaijuSolutions.Agents.Sensors.KaijuEverythingVisionSensor.md "KaijuEverythingVisionSensor") | s | The [KaijuEverythingVisionSensor](KaijuSolutions.Agents.Sensors.KaijuEverythingVisionSensor.md "KaijuEverythingVisionSensor"). |

##### Returns

| Type | Description |
| --- | --- |
| [KaijuAgent](KaijuSolutions.Agents.KaijuAgent.md "KaijuAgent") | The [KaijuAgent](KaijuSolutions.Agents.KaijuAgent.md "KaijuAgent") attached to the [KaijuEverythingVisionSensor](KaijuSolutions.Agents.Sensors.KaijuEverythingVisionSensor.md "KaijuEverythingVisionSensor") if there was one. |

<a id="KaijuSolutions_Agents_Sensors_KaijuEverythingVisionSensor_op_Implicit_"></a>

<a id="KaijuSolutions_Agents_Sensors_KaijuEverythingVisionSensor_op_Implicit_Transform__KaijuSolutions_Agents_Sensors_KaijuEverythingVisionSensor"></a>

#### Implicit(Transform to KaijuEverythingVisionSensor)

Implicit conversion from a [transform](https://docs.unity.com/en-us/engine/latest/manual/working-with-gameobjects/transforms/class-transform "transform").

##### Declaration

```csharp
public static implicit operator KaijuEverythingVisionSensor(Transform t)
```

##### Parameters

| Type | Name | Description |
| --- | --- | --- |
| Transform | t | The [transform](https://docs.unity.com/en-us/engine/latest/manual/working-with-gameobjects/transforms/class-transform "transform"). |

##### Returns

| Type | Description |
| --- | --- |
| [KaijuEverythingVisionSensor](KaijuSolutions.Agents.Sensors.KaijuEverythingVisionSensor.md "KaijuEverythingVisionSensor") | The [KaijuEverythingVisionSensor](KaijuSolutions.Agents.Sensors.KaijuEverythingVisionSensor.md "KaijuEverythingVisionSensor") attached to the [transform](https://docs.unity.com/en-us/engine/latest/manual/working-with-gameobjects/transforms/class-transform "transform") if there was one. |