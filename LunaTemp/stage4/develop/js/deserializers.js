var Deserializers = {}
Deserializers["UnityEngine.JointSpring"] = function (request, data, root) {
  var i930 = root || request.c( 'UnityEngine.JointSpring' )
  var i931 = data
  i930.spring = i931[0]
  i930.damper = i931[1]
  i930.targetPosition = i931[2]
  return i930
}

Deserializers["UnityEngine.JointMotor"] = function (request, data, root) {
  var i932 = root || request.c( 'UnityEngine.JointMotor' )
  var i933 = data
  i932.m_TargetVelocity = i933[0]
  i932.m_Force = i933[1]
  i932.m_FreeSpin = i933[2]
  return i932
}

Deserializers["UnityEngine.JointLimits"] = function (request, data, root) {
  var i934 = root || request.c( 'UnityEngine.JointLimits' )
  var i935 = data
  i934.m_Min = i935[0]
  i934.m_Max = i935[1]
  i934.m_Bounciness = i935[2]
  i934.m_BounceMinVelocity = i935[3]
  i934.m_ContactDistance = i935[4]
  i934.minBounce = i935[5]
  i934.maxBounce = i935[6]
  return i934
}

Deserializers["UnityEngine.JointDrive"] = function (request, data, root) {
  var i936 = root || request.c( 'UnityEngine.JointDrive' )
  var i937 = data
  i936.m_PositionSpring = i937[0]
  i936.m_PositionDamper = i937[1]
  i936.m_MaximumForce = i937[2]
  i936.m_UseAcceleration = i937[3]
  return i936
}

Deserializers["UnityEngine.SoftJointLimitSpring"] = function (request, data, root) {
  var i938 = root || request.c( 'UnityEngine.SoftJointLimitSpring' )
  var i939 = data
  i938.m_Spring = i939[0]
  i938.m_Damper = i939[1]
  return i938
}

Deserializers["UnityEngine.SoftJointLimit"] = function (request, data, root) {
  var i940 = root || request.c( 'UnityEngine.SoftJointLimit' )
  var i941 = data
  i940.m_Limit = i941[0]
  i940.m_Bounciness = i941[1]
  i940.m_ContactDistance = i941[2]
  return i940
}

Deserializers["UnityEngine.WheelFrictionCurve"] = function (request, data, root) {
  var i942 = root || request.c( 'UnityEngine.WheelFrictionCurve' )
  var i943 = data
  i942.m_ExtremumSlip = i943[0]
  i942.m_ExtremumValue = i943[1]
  i942.m_AsymptoteSlip = i943[2]
  i942.m_AsymptoteValue = i943[3]
  i942.m_Stiffness = i943[4]
  return i942
}

Deserializers["UnityEngine.JointAngleLimits2D"] = function (request, data, root) {
  var i944 = root || request.c( 'UnityEngine.JointAngleLimits2D' )
  var i945 = data
  i944.m_LowerAngle = i945[0]
  i944.m_UpperAngle = i945[1]
  return i944
}

Deserializers["UnityEngine.JointMotor2D"] = function (request, data, root) {
  var i946 = root || request.c( 'UnityEngine.JointMotor2D' )
  var i947 = data
  i946.m_MotorSpeed = i947[0]
  i946.m_MaximumMotorTorque = i947[1]
  return i946
}

Deserializers["UnityEngine.JointSuspension2D"] = function (request, data, root) {
  var i948 = root || request.c( 'UnityEngine.JointSuspension2D' )
  var i949 = data
  i948.m_DampingRatio = i949[0]
  i948.m_Frequency = i949[1]
  i948.m_Angle = i949[2]
  return i948
}

Deserializers["UnityEngine.JointTranslationLimits2D"] = function (request, data, root) {
  var i950 = root || request.c( 'UnityEngine.JointTranslationLimits2D' )
  var i951 = data
  i950.m_LowerTranslation = i951[0]
  i950.m_UpperTranslation = i951[1]
  return i950
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Mesh"] = function (request, data, root) {
  var i952 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Mesh' )
  var i953 = data
  i952.name = i953[0]
  i952.halfPrecision = !!i953[1]
  i952.useSimplification = !!i953[2]
  i952.useUInt32IndexFormat = !!i953[3]
  i952.vertexCount = i953[4]
  i952.aabb = i953[5]
  var i955 = i953[6]
  var i954 = []
  for(var i = 0; i < i955.length; i += 1) {
    i954.push( !!i955[i + 0] );
  }
  i952.streams = i954
  i952.vertices = i953[7]
  var i957 = i953[8]
  var i956 = []
  for(var i = 0; i < i957.length; i += 1) {
    i956.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.Mesh+SubMesh', i957[i + 0]) );
  }
  i952.subMeshes = i956
  var i959 = i953[9]
  var i958 = []
  for(var i = 0; i < i959.length; i += 16) {
    i958.push( new pc.Mat4().setData(i959[i + 0], i959[i + 1], i959[i + 2], i959[i + 3],  i959[i + 4], i959[i + 5], i959[i + 6], i959[i + 7],  i959[i + 8], i959[i + 9], i959[i + 10], i959[i + 11],  i959[i + 12], i959[i + 13], i959[i + 14], i959[i + 15]) );
  }
  i952.bindposes = i958
  var i961 = i953[10]
  var i960 = []
  for(var i = 0; i < i961.length; i += 1) {
    i960.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.Mesh+BlendShape', i961[i + 0]) );
  }
  i952.blendShapes = i960
  return i952
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Mesh+SubMesh"] = function (request, data, root) {
  var i966 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Mesh+SubMesh' )
  var i967 = data
  i966.triangles = i967[0]
  return i966
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Mesh+BlendShape"] = function (request, data, root) {
  var i972 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Mesh+BlendShape' )
  var i973 = data
  i972.name = i973[0]
  var i975 = i973[1]
  var i974 = []
  for(var i = 0; i < i975.length; i += 1) {
    i974.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.Mesh+BlendShapeFrame', i975[i + 0]) );
  }
  i972.frames = i974
  return i972
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Material"] = function (request, data, root) {
  var i976 = root || new pc.UnityMaterial()
  var i977 = data
  i976.name = i977[0]
  request.r(i977[1], i977[2], 0, i976, 'shader')
  i976.renderQueue = i977[3]
  i976.enableInstancing = !!i977[4]
  var i979 = i977[5]
  var i978 = []
  for(var i = 0; i < i979.length; i += 1) {
    i978.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.Material+FloatParameter', i979[i + 0]) );
  }
  i976.floatParameters = i978
  var i981 = i977[6]
  var i980 = []
  for(var i = 0; i < i981.length; i += 1) {
    i980.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.Material+ColorParameter', i981[i + 0]) );
  }
  i976.colorParameters = i980
  var i983 = i977[7]
  var i982 = []
  for(var i = 0; i < i983.length; i += 1) {
    i982.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.Material+VectorParameter', i983[i + 0]) );
  }
  i976.vectorParameters = i982
  var i985 = i977[8]
  var i984 = []
  for(var i = 0; i < i985.length; i += 1) {
    i984.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.Material+TextureParameter', i985[i + 0]) );
  }
  i976.textureParameters = i984
  var i987 = i977[9]
  var i986 = []
  for(var i = 0; i < i987.length; i += 1) {
    i986.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.Material+MaterialFlag', i987[i + 0]) );
  }
  i976.materialFlags = i986
  return i976
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Material+FloatParameter"] = function (request, data, root) {
  var i990 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Material+FloatParameter' )
  var i991 = data
  i990.name = i991[0]
  i990.value = i991[1]
  return i990
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Material+ColorParameter"] = function (request, data, root) {
  var i994 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Material+ColorParameter' )
  var i995 = data
  i994.name = i995[0]
  i994.value = new pc.Color(i995[1], i995[2], i995[3], i995[4])
  return i994
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Material+VectorParameter"] = function (request, data, root) {
  var i998 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Material+VectorParameter' )
  var i999 = data
  i998.name = i999[0]
  i998.value = new pc.Vec4( i999[1], i999[2], i999[3], i999[4] )
  return i998
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Material+TextureParameter"] = function (request, data, root) {
  var i1002 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Material+TextureParameter' )
  var i1003 = data
  i1002.name = i1003[0]
  request.r(i1003[1], i1003[2], 0, i1002, 'value')
  return i1002
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Material+MaterialFlag"] = function (request, data, root) {
  var i1006 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Material+MaterialFlag' )
  var i1007 = data
  i1006.name = i1007[0]
  i1006.enabled = !!i1007[1]
  return i1006
}

Deserializers["Luna.Unity.DTO.UnityEngine.Textures.Texture2D"] = function (request, data, root) {
  var i1008 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Textures.Texture2D' )
  var i1009 = data
  i1008.name = i1009[0]
  i1008.width = i1009[1]
  i1008.height = i1009[2]
  i1008.mipmapCount = i1009[3]
  i1008.anisoLevel = i1009[4]
  i1008.filterMode = i1009[5]
  i1008.hdr = !!i1009[6]
  i1008.format = i1009[7]
  i1008.wrapMode = i1009[8]
  i1008.alphaIsTransparency = !!i1009[9]
  i1008.alphaSource = i1009[10]
  i1008.graphicsFormat = i1009[11]
  i1008.sRGBTexture = !!i1009[12]
  i1008.desiredColorSpace = i1009[13]
  i1008.wrapU = i1009[14]
  i1008.wrapV = i1009[15]
  return i1008
}

Deserializers["Luna.Unity.DTO.UnityEngine.Components.Transform"] = function (request, data, root) {
  var i1010 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Components.Transform' )
  var i1011 = data
  i1010.position = new pc.Vec3( i1011[0], i1011[1], i1011[2] )
  i1010.scale = new pc.Vec3( i1011[3], i1011[4], i1011[5] )
  i1010.rotation = new pc.Quat(i1011[6], i1011[7], i1011[8], i1011[9])
  return i1010
}

Deserializers["GamePlay.Roads.RoadSegment"] = function (request, data, root) {
  var i1012 = root || request.c( 'GamePlay.Roads.RoadSegment' )
  var i1013 = data
  request.r(i1013[0], i1013[1], 0, i1012, 'conveyorMeshRenderer')
  i1012.scrollSpeed = i1013[2]
  request.r(i1013[3], i1013[4], 0, i1012, 'meshRenderer')
  request.r(i1013[5], i1013[6], 0, i1012, 'content')
  request.r(i1013[7], i1013[8], 0, i1012, 'finish')
  request.r(i1013[9], i1013[10], 0, i1012, 'totalSegment')
  request.r(i1013[11], i1013[12], 0, i1012, 'middlePoint')
  i1012.autoUpdateOnValidate = !!i1013[13]
  request.r(i1013[14], i1013[15], 0, i1012, 'entryPoint')
  request.r(i1013[16], i1013[17], 0, i1012, 'exitPoint')
  i1012.contentLength = i1013[18]
  i1012.finishLength = i1013[19]
  request.r(i1013[20], i1013[21], 0, i1012, '_transform')
  i1012._entityType = i1013[22]
  return i1012
}

Deserializers["Luna.Unity.DTO.UnityEngine.Components.MeshFilter"] = function (request, data, root) {
  var i1014 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Components.MeshFilter' )
  var i1015 = data
  request.r(i1015[0], i1015[1], 0, i1014, 'sharedMesh')
  return i1014
}

Deserializers["Luna.Unity.DTO.UnityEngine.Components.MeshRenderer"] = function (request, data, root) {
  var i1016 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Components.MeshRenderer' )
  var i1017 = data
  request.r(i1017[0], i1017[1], 0, i1016, 'additionalVertexStreams')
  i1016.enabled = !!i1017[2]
  request.r(i1017[3], i1017[4], 0, i1016, 'sharedMaterial')
  var i1019 = i1017[5]
  var i1018 = []
  for(var i = 0; i < i1019.length; i += 2) {
  request.r(i1019[i + 0], i1019[i + 1], 2, i1018, '')
  }
  i1016.sharedMaterials = i1018
  i1016.receiveShadows = !!i1017[6]
  i1016.shadowCastingMode = i1017[7]
  i1016.sortingLayerID = i1017[8]
  i1016.sortingOrder = i1017[9]
  i1016.lightmapIndex = i1017[10]
  i1016.lightmapSceneIndex = i1017[11]
  i1016.lightmapScaleOffset = new pc.Vec4( i1017[12], i1017[13], i1017[14], i1017[15] )
  i1016.lightProbeUsage = i1017[16]
  i1016.reflectionProbeUsage = i1017[17]
  return i1016
}

Deserializers["Luna.Unity.DTO.UnityEngine.Scene.GameObject"] = function (request, data, root) {
  var i1022 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Scene.GameObject' )
  var i1023 = data
  i1022.name = i1023[0]
  i1022.tagId = i1023[1]
  i1022.enabled = !!i1023[2]
  i1022.isStatic = !!i1023[3]
  i1022.layer = i1023[4]
  return i1022
}

Deserializers["Luna.Unity.DTO.UnityEngine.Components.RectTransform"] = function (request, data, root) {
  var i1024 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Components.RectTransform' )
  var i1025 = data
  i1024.pivot = new pc.Vec2( i1025[0], i1025[1] )
  i1024.anchorMin = new pc.Vec2( i1025[2], i1025[3] )
  i1024.anchorMax = new pc.Vec2( i1025[4], i1025[5] )
  i1024.sizeDelta = new pc.Vec2( i1025[6], i1025[7] )
  i1024.anchoredPosition3D = new pc.Vec3( i1025[8], i1025[9], i1025[10] )
  i1024.rotation = new pc.Quat(i1025[11], i1025[12], i1025[13], i1025[14])
  i1024.scale = new pc.Vec3( i1025[15], i1025[16], i1025[17] )
  return i1024
}

Deserializers["TMPro.TextMeshPro"] = function (request, data, root) {
  var i1026 = root || request.c( 'TMPro.TextMeshPro' )
  var i1027 = data
  i1026._SortingLayer = i1027[0]
  i1026._SortingLayerID = i1027[1]
  i1026._SortingOrder = i1027[2]
  i1026.m_hasFontAssetChanged = !!i1027[3]
  request.r(i1027[4], i1027[5], 0, i1026, 'm_renderer')
  i1026.m_maskType = i1027[6]
  i1026.m_text = i1027[7]
  i1026.m_isRightToLeft = !!i1027[8]
  request.r(i1027[9], i1027[10], 0, i1026, 'm_fontAsset')
  request.r(i1027[11], i1027[12], 0, i1026, 'm_sharedMaterial')
  var i1029 = i1027[13]
  var i1028 = []
  for(var i = 0; i < i1029.length; i += 2) {
  request.r(i1029[i + 0], i1029[i + 1], 2, i1028, '')
  }
  i1026.m_fontSharedMaterials = i1028
  request.r(i1027[14], i1027[15], 0, i1026, 'm_fontMaterial')
  var i1031 = i1027[16]
  var i1030 = []
  for(var i = 0; i < i1031.length; i += 2) {
  request.r(i1031[i + 0], i1031[i + 1], 2, i1030, '')
  }
  i1026.m_fontMaterials = i1030
  i1026.m_fontColor32 = UnityEngine.Color32.ConstructColor(i1027[17], i1027[18], i1027[19], i1027[20])
  i1026.m_fontColor = new pc.Color(i1027[21], i1027[22], i1027[23], i1027[24])
  i1026.m_enableVertexGradient = !!i1027[25]
  i1026.m_colorMode = i1027[26]
  i1026.m_fontColorGradient = request.d('TMPro.VertexGradient', i1027[27], i1026.m_fontColorGradient)
  request.r(i1027[28], i1027[29], 0, i1026, 'm_fontColorGradientPreset')
  request.r(i1027[30], i1027[31], 0, i1026, 'm_spriteAsset')
  i1026.m_tintAllSprites = !!i1027[32]
  request.r(i1027[33], i1027[34], 0, i1026, 'm_StyleSheet')
  i1026.m_TextStyleHashCode = i1027[35]
  i1026.m_overrideHtmlColors = !!i1027[36]
  i1026.m_faceColor = UnityEngine.Color32.ConstructColor(i1027[37], i1027[38], i1027[39], i1027[40])
  i1026.m_fontSize = i1027[41]
  i1026.m_fontSizeBase = i1027[42]
  i1026.m_fontWeight = i1027[43]
  i1026.m_enableAutoSizing = !!i1027[44]
  i1026.m_fontSizeMin = i1027[45]
  i1026.m_fontSizeMax = i1027[46]
  i1026.m_fontStyle = i1027[47]
  i1026.m_HorizontalAlignment = i1027[48]
  i1026.m_VerticalAlignment = i1027[49]
  i1026.m_textAlignment = i1027[50]
  i1026.m_characterSpacing = i1027[51]
  i1026.m_wordSpacing = i1027[52]
  i1026.m_lineSpacing = i1027[53]
  i1026.m_lineSpacingMax = i1027[54]
  i1026.m_paragraphSpacing = i1027[55]
  i1026.m_charWidthMaxAdj = i1027[56]
  i1026.m_enableWordWrapping = !!i1027[57]
  i1026.m_wordWrappingRatios = i1027[58]
  i1026.m_overflowMode = i1027[59]
  request.r(i1027[60], i1027[61], 0, i1026, 'm_linkedTextComponent')
  request.r(i1027[62], i1027[63], 0, i1026, 'parentLinkedComponent')
  i1026.m_enableKerning = !!i1027[64]
  i1026.m_enableExtraPadding = !!i1027[65]
  i1026.checkPaddingRequired = !!i1027[66]
  i1026.m_isRichText = !!i1027[67]
  i1026.m_parseCtrlCharacters = !!i1027[68]
  i1026.m_isOrthographic = !!i1027[69]
  i1026.m_isCullingEnabled = !!i1027[70]
  i1026.m_horizontalMapping = i1027[71]
  i1026.m_verticalMapping = i1027[72]
  i1026.m_uvLineOffset = i1027[73]
  i1026.m_geometrySortingOrder = i1027[74]
  i1026.m_IsTextObjectScaleStatic = !!i1027[75]
  i1026.m_VertexBufferAutoSizeReduction = !!i1027[76]
  i1026.m_useMaxVisibleDescender = !!i1027[77]
  i1026.m_pageToDisplay = i1027[78]
  i1026.m_margin = new pc.Vec4( i1027[79], i1027[80], i1027[81], i1027[82] )
  i1026.m_isUsingLegacyAnimationComponent = !!i1027[83]
  i1026.m_isVolumetricText = !!i1027[84]
  request.r(i1027[85], i1027[86], 0, i1026, 'm_Material')
  i1026.m_Maskable = !!i1027[87]
  i1026.m_Color = new pc.Color(i1027[88], i1027[89], i1027[90], i1027[91])
  i1026.m_RaycastTarget = !!i1027[92]
  i1026.m_RaycastPadding = new pc.Vec4( i1027[93], i1027[94], i1027[95], i1027[96] )
  return i1026
}

Deserializers["TMPro.VertexGradient"] = function (request, data, root) {
  var i1032 = root || request.c( 'TMPro.VertexGradient' )
  var i1033 = data
  i1032.topLeft = new pc.Color(i1033[0], i1033[1], i1033[2], i1033[3])
  i1032.topRight = new pc.Color(i1033[4], i1033[5], i1033[6], i1033[7])
  i1032.bottomLeft = new pc.Color(i1033[8], i1033[9], i1033[10], i1033[11])
  i1032.bottomRight = new pc.Color(i1033[12], i1033[13], i1033[14], i1033[15])
  return i1032
}

Deserializers["Luna.Unity.DTO.UnityEngine.Components.ParticleSystem"] = function (request, data, root) {
  var i1034 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Components.ParticleSystem' )
  var i1035 = data
  i1034.main = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemModules.MainModule', i1035[0], i1034.main)
  i1034.colorBySpeed = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemModules.ColorBySpeedModule', i1035[1], i1034.colorBySpeed)
  i1034.colorOverLifetime = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemModules.ColorOverLifetimeModule', i1035[2], i1034.colorOverLifetime)
  i1034.emission = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemModules.EmissionModule', i1035[3], i1034.emission)
  i1034.rotationBySpeed = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemModules.RotationBySpeedModule', i1035[4], i1034.rotationBySpeed)
  i1034.rotationOverLifetime = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemModules.RotationOverLifetimeModule', i1035[5], i1034.rotationOverLifetime)
  i1034.shape = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemModules.ShapeModule', i1035[6], i1034.shape)
  i1034.sizeBySpeed = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemModules.SizeBySpeedModule', i1035[7], i1034.sizeBySpeed)
  i1034.sizeOverLifetime = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemModules.SizeOverLifetimeModule', i1035[8], i1034.sizeOverLifetime)
  i1034.textureSheetAnimation = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemModules.TextureSheetAnimationModule', i1035[9], i1034.textureSheetAnimation)
  i1034.velocityOverLifetime = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemModules.VelocityOverLifetimeModule', i1035[10], i1034.velocityOverLifetime)
  i1034.noise = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemModules.NoiseModule', i1035[11], i1034.noise)
  i1034.inheritVelocity = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemModules.InheritVelocityModule', i1035[12], i1034.inheritVelocity)
  i1034.forceOverLifetime = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemModules.ForceOverLifetimeModule', i1035[13], i1034.forceOverLifetime)
  i1034.limitVelocityOverLifetime = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemModules.LimitVelocityOverLifetimeModule', i1035[14], i1034.limitVelocityOverLifetime)
  i1034.useAutoRandomSeed = !!i1035[15]
  i1034.randomSeed = i1035[16]
  return i1034
}

Deserializers["Luna.Unity.DTO.UnityEngine.ParticleSystemModules.MainModule"] = function (request, data, root) {
  var i1036 = root || new pc.ParticleSystemMain()
  var i1037 = data
  i1036.duration = i1037[0]
  i1036.loop = !!i1037[1]
  i1036.prewarm = !!i1037[2]
  i1036.startDelay = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i1037[3], i1036.startDelay)
  i1036.startLifetime = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i1037[4], i1036.startLifetime)
  i1036.startSpeed = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i1037[5], i1036.startSpeed)
  i1036.startSize3D = !!i1037[6]
  i1036.startSizeX = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i1037[7], i1036.startSizeX)
  i1036.startSizeY = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i1037[8], i1036.startSizeY)
  i1036.startSizeZ = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i1037[9], i1036.startSizeZ)
  i1036.startRotation3D = !!i1037[10]
  i1036.startRotationX = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i1037[11], i1036.startRotationX)
  i1036.startRotationY = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i1037[12], i1036.startRotationY)
  i1036.startRotationZ = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i1037[13], i1036.startRotationZ)
  i1036.startColor = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxGradient', i1037[14], i1036.startColor)
  i1036.gravityModifier = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i1037[15], i1036.gravityModifier)
  i1036.simulationSpace = i1037[16]
  request.r(i1037[17], i1037[18], 0, i1036, 'customSimulationSpace')
  i1036.simulationSpeed = i1037[19]
  i1036.useUnscaledTime = !!i1037[20]
  i1036.scalingMode = i1037[21]
  i1036.playOnAwake = !!i1037[22]
  i1036.maxParticles = i1037[23]
  i1036.emitterVelocityMode = i1037[24]
  i1036.stopAction = i1037[25]
  return i1036
}

Deserializers["Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve"] = function (request, data, root) {
  var i1038 = root || new pc.MinMaxCurve()
  var i1039 = data
  i1038.mode = i1039[0]
  i1038.curveMin = new pc.AnimationCurve( { keys_flow: i1039[1] } )
  i1038.curveMax = new pc.AnimationCurve( { keys_flow: i1039[2] } )
  i1038.curveMultiplier = i1039[3]
  i1038.constantMin = i1039[4]
  i1038.constantMax = i1039[5]
  return i1038
}

Deserializers["Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxGradient"] = function (request, data, root) {
  var i1040 = root || new pc.MinMaxGradient()
  var i1041 = data
  i1040.mode = i1041[0]
  i1040.gradientMin = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.Gradient', i1041[1], i1040.gradientMin)
  i1040.gradientMax = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.Gradient', i1041[2], i1040.gradientMax)
  i1040.colorMin = new pc.Color(i1041[3], i1041[4], i1041[5], i1041[6])
  i1040.colorMax = new pc.Color(i1041[7], i1041[8], i1041[9], i1041[10])
  return i1040
}

Deserializers["Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.Gradient"] = function (request, data, root) {
  var i1042 = root || request.c( 'Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.Gradient' )
  var i1043 = data
  i1042.mode = i1043[0]
  var i1045 = i1043[1]
  var i1044 = []
  for(var i = 0; i < i1045.length; i += 1) {
    i1044.push( request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.Data.GradientColorKey', i1045[i + 0]) );
  }
  i1042.colorKeys = i1044
  var i1047 = i1043[2]
  var i1046 = []
  for(var i = 0; i < i1047.length; i += 1) {
    i1046.push( request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.Data.GradientAlphaKey', i1047[i + 0]) );
  }
  i1042.alphaKeys = i1046
  return i1042
}

Deserializers["Luna.Unity.DTO.UnityEngine.ParticleSystemModules.ColorBySpeedModule"] = function (request, data, root) {
  var i1048 = root || new pc.ParticleSystemColorBySpeed()
  var i1049 = data
  i1048.enabled = !!i1049[0]
  i1048.color = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxGradient', i1049[1], i1048.color)
  i1048.range = new pc.Vec2( i1049[2], i1049[3] )
  return i1048
}

Deserializers["Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.Data.GradientColorKey"] = function (request, data, root) {
  var i1052 = root || request.c( 'Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.Data.GradientColorKey' )
  var i1053 = data
  i1052.color = new pc.Color(i1053[0], i1053[1], i1053[2], i1053[3])
  i1052.time = i1053[4]
  return i1052
}

Deserializers["Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.Data.GradientAlphaKey"] = function (request, data, root) {
  var i1056 = root || request.c( 'Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.Data.GradientAlphaKey' )
  var i1057 = data
  i1056.alpha = i1057[0]
  i1056.time = i1057[1]
  return i1056
}

Deserializers["Luna.Unity.DTO.UnityEngine.ParticleSystemModules.ColorOverLifetimeModule"] = function (request, data, root) {
  var i1058 = root || new pc.ParticleSystemColorOverLifetime()
  var i1059 = data
  i1058.enabled = !!i1059[0]
  i1058.color = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxGradient', i1059[1], i1058.color)
  return i1058
}

Deserializers["Luna.Unity.DTO.UnityEngine.ParticleSystemModules.EmissionModule"] = function (request, data, root) {
  var i1060 = root || new pc.ParticleSystemEmitter()
  var i1061 = data
  i1060.enabled = !!i1061[0]
  i1060.rateOverTime = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i1061[1], i1060.rateOverTime)
  i1060.rateOverDistance = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i1061[2], i1060.rateOverDistance)
  var i1063 = i1061[3]
  var i1062 = []
  for(var i = 0; i < i1063.length; i += 1) {
    i1062.push( request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.Burst', i1063[i + 0]) );
  }
  i1060.bursts = i1062
  return i1060
}

Deserializers["Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.Burst"] = function (request, data, root) {
  var i1066 = root || new pc.ParticleSystemBurst()
  var i1067 = data
  i1066.count = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i1067[0], i1066.count)
  i1066.cycleCount = i1067[1]
  i1066.minCount = i1067[2]
  i1066.maxCount = i1067[3]
  i1066.repeatInterval = i1067[4]
  i1066.time = i1067[5]
  return i1066
}

Deserializers["Luna.Unity.DTO.UnityEngine.ParticleSystemModules.RotationBySpeedModule"] = function (request, data, root) {
  var i1068 = root || new pc.ParticleSystemRotationBySpeed()
  var i1069 = data
  i1068.enabled = !!i1069[0]
  i1068.x = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i1069[1], i1068.x)
  i1068.y = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i1069[2], i1068.y)
  i1068.z = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i1069[3], i1068.z)
  i1068.separateAxes = !!i1069[4]
  i1068.range = new pc.Vec2( i1069[5], i1069[6] )
  return i1068
}

Deserializers["Luna.Unity.DTO.UnityEngine.ParticleSystemModules.RotationOverLifetimeModule"] = function (request, data, root) {
  var i1070 = root || new pc.ParticleSystemRotationOverLifetime()
  var i1071 = data
  i1070.enabled = !!i1071[0]
  i1070.x = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i1071[1], i1070.x)
  i1070.y = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i1071[2], i1070.y)
  i1070.z = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i1071[3], i1070.z)
  i1070.separateAxes = !!i1071[4]
  return i1070
}

Deserializers["Luna.Unity.DTO.UnityEngine.ParticleSystemModules.ShapeModule"] = function (request, data, root) {
  var i1072 = root || new pc.ParticleSystemShape()
  var i1073 = data
  i1072.enabled = !!i1073[0]
  i1072.shapeType = i1073[1]
  i1072.randomDirectionAmount = i1073[2]
  i1072.sphericalDirectionAmount = i1073[3]
  i1072.randomPositionAmount = i1073[4]
  i1072.alignToDirection = !!i1073[5]
  i1072.radius = i1073[6]
  i1072.radiusMode = i1073[7]
  i1072.radiusSpread = i1073[8]
  i1072.radiusSpeed = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i1073[9], i1072.radiusSpeed)
  i1072.radiusThickness = i1073[10]
  i1072.angle = i1073[11]
  i1072.length = i1073[12]
  i1072.boxThickness = new pc.Vec3( i1073[13], i1073[14], i1073[15] )
  i1072.meshShapeType = i1073[16]
  request.r(i1073[17], i1073[18], 0, i1072, 'mesh')
  request.r(i1073[19], i1073[20], 0, i1072, 'meshRenderer')
  request.r(i1073[21], i1073[22], 0, i1072, 'skinnedMeshRenderer')
  i1072.useMeshMaterialIndex = !!i1073[23]
  i1072.meshMaterialIndex = i1073[24]
  i1072.useMeshColors = !!i1073[25]
  i1072.normalOffset = i1073[26]
  i1072.arc = i1073[27]
  i1072.arcMode = i1073[28]
  i1072.arcSpread = i1073[29]
  i1072.arcSpeed = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i1073[30], i1072.arcSpeed)
  i1072.donutRadius = i1073[31]
  i1072.position = new pc.Vec3( i1073[32], i1073[33], i1073[34] )
  i1072.rotation = new pc.Vec3( i1073[35], i1073[36], i1073[37] )
  i1072.scale = new pc.Vec3( i1073[38], i1073[39], i1073[40] )
  return i1072
}

Deserializers["Luna.Unity.DTO.UnityEngine.ParticleSystemModules.SizeBySpeedModule"] = function (request, data, root) {
  var i1074 = root || new pc.ParticleSystemSizeBySpeed()
  var i1075 = data
  i1074.enabled = !!i1075[0]
  i1074.x = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i1075[1], i1074.x)
  i1074.y = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i1075[2], i1074.y)
  i1074.z = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i1075[3], i1074.z)
  i1074.separateAxes = !!i1075[4]
  i1074.range = new pc.Vec2( i1075[5], i1075[6] )
  return i1074
}

Deserializers["Luna.Unity.DTO.UnityEngine.ParticleSystemModules.SizeOverLifetimeModule"] = function (request, data, root) {
  var i1076 = root || new pc.ParticleSystemSizeOverLifetime()
  var i1077 = data
  i1076.enabled = !!i1077[0]
  i1076.x = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i1077[1], i1076.x)
  i1076.y = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i1077[2], i1076.y)
  i1076.z = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i1077[3], i1076.z)
  i1076.separateAxes = !!i1077[4]
  return i1076
}

Deserializers["Luna.Unity.DTO.UnityEngine.ParticleSystemModules.TextureSheetAnimationModule"] = function (request, data, root) {
  var i1078 = root || new pc.ParticleSystemTextureSheetAnimation()
  var i1079 = data
  i1078.enabled = !!i1079[0]
  i1078.mode = i1079[1]
  i1078.animation = i1079[2]
  i1078.numTilesX = i1079[3]
  i1078.numTilesY = i1079[4]
  i1078.useRandomRow = !!i1079[5]
  i1078.frameOverTime = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i1079[6], i1078.frameOverTime)
  i1078.startFrame = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i1079[7], i1078.startFrame)
  i1078.cycleCount = i1079[8]
  i1078.rowIndex = i1079[9]
  i1078.flipU = i1079[10]
  i1078.flipV = i1079[11]
  i1078.spriteCount = i1079[12]
  var i1081 = i1079[13]
  var i1080 = []
  for(var i = 0; i < i1081.length; i += 2) {
  request.r(i1081[i + 0], i1081[i + 1], 2, i1080, '')
  }
  i1078.sprites = i1080
  return i1078
}

Deserializers["Luna.Unity.DTO.UnityEngine.ParticleSystemModules.VelocityOverLifetimeModule"] = function (request, data, root) {
  var i1084 = root || new pc.ParticleSystemVelocityOverLifetime()
  var i1085 = data
  i1084.enabled = !!i1085[0]
  i1084.x = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i1085[1], i1084.x)
  i1084.y = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i1085[2], i1084.y)
  i1084.z = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i1085[3], i1084.z)
  i1084.radial = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i1085[4], i1084.radial)
  i1084.speedModifier = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i1085[5], i1084.speedModifier)
  i1084.space = i1085[6]
  i1084.orbitalX = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i1085[7], i1084.orbitalX)
  i1084.orbitalY = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i1085[8], i1084.orbitalY)
  i1084.orbitalZ = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i1085[9], i1084.orbitalZ)
  i1084.orbitalOffsetX = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i1085[10], i1084.orbitalOffsetX)
  i1084.orbitalOffsetY = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i1085[11], i1084.orbitalOffsetY)
  i1084.orbitalOffsetZ = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i1085[12], i1084.orbitalOffsetZ)
  return i1084
}

Deserializers["Luna.Unity.DTO.UnityEngine.ParticleSystemModules.NoiseModule"] = function (request, data, root) {
  var i1086 = root || new pc.ParticleSystemNoise()
  var i1087 = data
  i1086.enabled = !!i1087[0]
  i1086.separateAxes = !!i1087[1]
  i1086.strengthX = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i1087[2], i1086.strengthX)
  i1086.strengthY = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i1087[3], i1086.strengthY)
  i1086.strengthZ = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i1087[4], i1086.strengthZ)
  i1086.frequency = i1087[5]
  i1086.damping = !!i1087[6]
  i1086.octaveCount = i1087[7]
  i1086.octaveMultiplier = i1087[8]
  i1086.octaveScale = i1087[9]
  i1086.quality = i1087[10]
  i1086.scrollSpeed = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i1087[11], i1086.scrollSpeed)
  i1086.scrollSpeedMultiplier = i1087[12]
  i1086.remapEnabled = !!i1087[13]
  i1086.remapX = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i1087[14], i1086.remapX)
  i1086.remapY = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i1087[15], i1086.remapY)
  i1086.remapZ = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i1087[16], i1086.remapZ)
  i1086.positionAmount = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i1087[17], i1086.positionAmount)
  i1086.rotationAmount = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i1087[18], i1086.rotationAmount)
  i1086.sizeAmount = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i1087[19], i1086.sizeAmount)
  return i1086
}

Deserializers["Luna.Unity.DTO.UnityEngine.ParticleSystemModules.InheritVelocityModule"] = function (request, data, root) {
  var i1088 = root || new pc.ParticleSystemInheritVelocity()
  var i1089 = data
  i1088.enabled = !!i1089[0]
  i1088.mode = i1089[1]
  i1088.curve = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i1089[2], i1088.curve)
  return i1088
}

Deserializers["Luna.Unity.DTO.UnityEngine.ParticleSystemModules.ForceOverLifetimeModule"] = function (request, data, root) {
  var i1090 = root || new pc.ParticleSystemForceOverLifetime()
  var i1091 = data
  i1090.enabled = !!i1091[0]
  i1090.x = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i1091[1], i1090.x)
  i1090.y = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i1091[2], i1090.y)
  i1090.z = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i1091[3], i1090.z)
  i1090.space = i1091[4]
  i1090.randomized = !!i1091[5]
  return i1090
}

Deserializers["Luna.Unity.DTO.UnityEngine.ParticleSystemModules.LimitVelocityOverLifetimeModule"] = function (request, data, root) {
  var i1092 = root || new pc.ParticleSystemLimitVelocityOverLifetime()
  var i1093 = data
  i1092.enabled = !!i1093[0]
  i1092.limit = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i1093[1], i1092.limit)
  i1092.limitX = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i1093[2], i1092.limitX)
  i1092.limitY = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i1093[3], i1092.limitY)
  i1092.limitZ = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i1093[4], i1092.limitZ)
  i1092.dampen = i1093[5]
  i1092.separateAxes = !!i1093[6]
  i1092.space = i1093[7]
  i1092.drag = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i1093[8], i1092.drag)
  i1092.multiplyDragByParticleSize = !!i1093[9]
  i1092.multiplyDragByParticleVelocity = !!i1093[10]
  return i1092
}

Deserializers["Luna.Unity.DTO.UnityEngine.Components.ParticleSystemRenderer"] = function (request, data, root) {
  var i1094 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Components.ParticleSystemRenderer' )
  var i1095 = data
  request.r(i1095[0], i1095[1], 0, i1094, 'mesh')
  i1094.meshCount = i1095[2]
  i1094.activeVertexStreamsCount = i1095[3]
  i1094.alignment = i1095[4]
  i1094.renderMode = i1095[5]
  i1094.sortMode = i1095[6]
  i1094.lengthScale = i1095[7]
  i1094.velocityScale = i1095[8]
  i1094.cameraVelocityScale = i1095[9]
  i1094.normalDirection = i1095[10]
  i1094.sortingFudge = i1095[11]
  i1094.minParticleSize = i1095[12]
  i1094.maxParticleSize = i1095[13]
  i1094.pivot = new pc.Vec3( i1095[14], i1095[15], i1095[16] )
  request.r(i1095[17], i1095[18], 0, i1094, 'trailMaterial')
  i1094.applyActiveColorSpace = !!i1095[19]
  i1094.enabled = !!i1095[20]
  request.r(i1095[21], i1095[22], 0, i1094, 'sharedMaterial')
  var i1097 = i1095[23]
  var i1096 = []
  for(var i = 0; i < i1097.length; i += 2) {
  request.r(i1097[i + 0], i1097[i + 1], 2, i1096, '')
  }
  i1094.sharedMaterials = i1096
  i1094.receiveShadows = !!i1095[24]
  i1094.shadowCastingMode = i1095[25]
  i1094.sortingLayerID = i1095[26]
  i1094.sortingOrder = i1095[27]
  i1094.lightmapIndex = i1095[28]
  i1094.lightmapSceneIndex = i1095[29]
  i1094.lightmapScaleOffset = new pc.Vec4( i1095[30], i1095[31], i1095[32], i1095[33] )
  i1094.lightProbeUsage = i1095[34]
  i1094.reflectionProbeUsage = i1095[35]
  return i1094
}

Deserializers["GamePlay.Weapons.WeaponUnit"] = function (request, data, root) {
  var i1098 = root || request.c( 'GamePlay.Weapons.WeaponUnit' )
  var i1099 = data
  i1098.ActiveFlags = i1099[0]
  var i1101 = i1099[1]
  var i1100 = new (System.Collections.Generic.List$1(Bridge.ns('UnityEngine.MonoBehaviour')))
  for(var i = 0; i < i1101.length; i += 2) {
  request.r(i1101[i + 0], i1101[i + 1], 1, i1100, '')
  }
  i1098.components = i1100
  request.r(i1099[2], i1099[3], 0, i1098, 'childrenRoot')
  i1098.renderPosition = new pc.Vec3( i1099[4], i1099[5], i1099[6] )
  i1098.renderEulerAngle = new pc.Vec3( i1099[7], i1099[8], i1099[9] )
  request.r(i1099[10], i1099[11], 0, i1098, '_transform')
  i1098._entityType = i1099[12]
  return i1098
}

Deserializers["GamePlay.ComponentSystems.MovementComponent"] = function (request, data, root) {
  var i1104 = root || request.c( 'GamePlay.ComponentSystems.MovementComponent' )
  var i1105 = data
  request.r(i1105[0], i1105[1], 0, i1104, 'CacheTransform')
  request.r(i1105[2], i1105[3], 0, i1104, 'moveVariable')
  request.r(i1105[4], i1105[5], 0, i1104, 'poolEntity')
  return i1104
}

Deserializers["GamePlay.ComponentSystems.AttackComponent"] = function (request, data, root) {
  var i1106 = root || request.c( 'GamePlay.ComponentSystems.AttackComponent' )
  var i1107 = data
  request.r(i1107[0], i1107[1], 0, i1106, 'CacheTransform')
  i1106.damage = i1107[2]
  i1106.size = new pc.Vec2( i1107[3], i1107[4] )
  i1106.attackTarget = i1107[5]
  i1106.targetPreset = i1107[6]
  i1106.targetMask = i1107[7]
  i1106.isCustomCaster = !!i1107[8]
  request.r(i1107[9], i1107[10], 0, i1106, 'casterTransform')
  request.r(i1107[11], i1107[12], 0, i1106, 'poolEntity')
  return i1106
}

Deserializers["CurrencyDropItem"] = function (request, data, root) {
  var i1108 = root || request.c( 'CurrencyDropItem' )
  var i1109 = data
  i1108.Type = i1109[0]
  i1108.Amount = i1109[1]
  i1108.canClaim = !!i1109[2]
  i1108.ActiveFlags = i1109[3]
  i1108.LeftOffset = i1109[4]
  i1108.RightOffset = i1109[5]
  request.r(i1109[6], i1109[7], 0, i1108, 'deathScaleEffect')
  i1108.autoClaimOnGround = !!i1109[8]
  i1108.randomBonusRange = new pc.Vec2( i1109[9], i1109[10] )
  request.r(i1109[11], i1109[12], 0, i1108, 'claimClip')
  i1108.claimSfx = i1109[13]
  request.r(i1109[14], i1109[15], 0, i1108, 'ownAudioSource')
  i1108.groundY = i1109[16]
  i1108.colliderOffsets = new pc.Vec3( i1109[17], i1109[18], i1109[19] )
  i1108.colliderSize = new pc.Vec3( i1109[20], i1109[21], i1109[22] )
  request.r(i1109[23], i1109[24], 0, i1108, '_tutElement')
  request.r(i1109[25], i1109[26], 0, i1108, '_transform')
  i1108._entityType = i1109[27]
  i1108.damage = i1109[28]
  i1108.targetMask = UnityEngine.LayerMask.FromIntegerValue( i1109[29] )
  i1108.size = new pc.Vec2( i1109[30], i1109[31] )
  i1108.shapeType = i1109[32]
  var i1111 = i1109[33]
  var i1110 = new (System.Collections.Generic.List$1(Bridge.ns('UnityEngine.MonoBehaviour')))
  for(var i = 0; i < i1111.length; i += 2) {
  request.r(i1111[i + 0], i1111[i + 1], 1, i1110, '')
  }
  i1108._components = i1110
  i1108.autoAddHitTextFlyEffectAtRuntime = !!i1109[34]
  return i1108
}

Deserializers["GamePlay.ComponentSystems.HitComponent"] = function (request, data, root) {
  var i1112 = root || request.c( 'GamePlay.ComponentSystems.HitComponent' )
  var i1113 = data
  i1112.shapeType = i1113[0]
  i1112.colliderSize = new pc.Vec3( i1113[1], i1113[2], i1113[3] )
  request.r(i1113[4], i1113[5], 0, i1112, 'CacheTransform')
  i1112.isActive = !!i1113[6]
  i1112.isCustomCaster = !!i1113[7]
  request.r(i1113[8], i1113[9], 0, i1112, 'hitTransform')
  request.r(i1113[10], i1113[11], 0, i1112, 'poolEntity')
  return i1112
}

Deserializers["Luna.Unity.DTO.UnityEngine.Components.AudioSource"] = function (request, data, root) {
  var i1114 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Components.AudioSource' )
  var i1115 = data
  request.r(i1115[0], i1115[1], 0, i1114, 'clip')
  request.r(i1115[2], i1115[3], 0, i1114, 'outputAudioMixerGroup')
  i1114.playOnAwake = !!i1115[4]
  i1114.loop = !!i1115[5]
  i1114.time = i1115[6]
  i1114.volume = i1115[7]
  i1114.pitch = i1115[8]
  i1114.enabled = !!i1115[9]
  return i1114
}

Deserializers["GamePlay.Effects.DebrisBlock"] = function (request, data, root) {
  var i1116 = root || request.c( 'GamePlay.Effects.DebrisBlock' )
  var i1117 = data
  request.r(i1117[0], i1117[1], 0, i1116, 'meshRenderer')
  return i1116
}

Deserializers["WeaponCraft.WeaponModifierGate"] = function (request, data, root) {
  var i1118 = root || request.c( 'WeaponCraft.WeaponModifierGate' )
  var i1119 = data
  i1118.Data = request.d('WeaponCraft.WeaponModifierGateData', i1119[0], i1118.Data)
  i1118.ActiveFlags = i1119[1]
  i1118.LeftOffset = i1119[2]
  i1118.RightOffset = i1119[3]
  request.r(i1119[4], i1119[5], 0, i1118, 'deathScaleEffect')
  request.r(i1119[6], i1119[7], 0, i1118, 'progressSprite')
  i1118.progressMinFill = i1119[8]
  i1118.progressMaxFill = i1119[9]
  request.r(i1119[10], i1119[11], 0, i1118, 'collectText')
  request.r(i1119[12], i1119[13], 0, i1118, 'hitComponent')
  request.r(i1119[14], i1119[15], 0, i1118, 'effectComponent')
  request.r(i1119[16], i1119[17], 0, i1118, 'healthComponent')
  i1118.scaleUp = i1119[18]
  i1118.scaleUpDuration = i1119[19]
  i1118.scaleDownDuration = i1119[20]
  i1118.colliderOffsets = new pc.Vec3( i1119[21], i1119[22], i1119[23] )
  i1118.colliderSize = new pc.Vec3( i1119[24], i1119[25], i1119[26] )
  request.r(i1119[27], i1119[28], 0, i1118, '_tutElement')
  request.r(i1119[29], i1119[30], 0, i1118, '_transform')
  i1118._entityType = i1119[31]
  i1118.damage = i1119[32]
  i1118.targetMask = UnityEngine.LayerMask.FromIntegerValue( i1119[33] )
  i1118.size = new pc.Vec2( i1119[34], i1119[35] )
  i1118.shapeType = i1119[36]
  var i1121 = i1119[37]
  var i1120 = new (System.Collections.Generic.List$1(Bridge.ns('UnityEngine.MonoBehaviour')))
  for(var i = 0; i < i1121.length; i += 2) {
  request.r(i1121[i + 0], i1121[i + 1], 1, i1120, '')
  }
  i1118._components = i1120
  i1118.autoAddHitTextFlyEffectAtRuntime = !!i1119[38]
  return i1118
}

Deserializers["WeaponCraft.WeaponModifierGateData"] = function (request, data, root) {
  var i1122 = root || request.c( 'WeaponCraft.WeaponModifierGateData' )
  var i1123 = data
  var i1125 = i1123[0]
  var i1124 = new (System.Collections.Generic.List$1(Bridge.ns('WeaponCraft.WeaponCraftTierRequest')))
  for(var i = 0; i < i1125.length; i += 1) {
    i1124.add(request.d('WeaponCraft.WeaponCraftTierRequest', i1125[i + 0]));
  }
  i1122.TierRequestList = i1124
  i1122.Type = i1123[1]
  i1122.Value = i1123[2]
  i1122.Armor = i1123[3]
  return i1122
}

Deserializers["WeaponCraft.WeaponCraftTierRequest"] = function (request, data, root) {
  var i1128 = root || request.c( 'WeaponCraft.WeaponCraftTierRequest' )
  var i1129 = data
  i1128.Tier = i1129[0]
  i1128.Amount = i1129[1]
  return i1128
}

Deserializers["GamePlay.HealthSystems.HealthComponent"] = function (request, data, root) {
  var i1130 = root || request.c( 'GamePlay.HealthSystems.HealthComponent' )
  var i1131 = data
  i1130.maxHealth = i1131[0]
  i1130.currentHealth = i1131[1]
  i1130.isImmortal = !!i1131[2]
  return i1130
}

Deserializers["GamePlay.ComponentSystems.EffectComponent"] = function (request, data, root) {
  var i1132 = root || request.c( 'GamePlay.ComponentSystems.EffectComponent' )
  var i1133 = data
  request.r(i1133[0], i1133[1], 0, i1132, 'CacheTransform')
  var i1135 = i1133[2]
  var i1134 = new (System.Collections.Generic.List$1(Bridge.ns('GamePlay.ComponentSystems.EffectComponent+EffectEntry')))
  for(var i = 0; i < i1135.length; i += 1) {
    i1134.add(request.d('GamePlay.ComponentSystems.EffectComponent+EffectEntry', i1135[i + 0]));
  }
  i1132.effects = i1134
  request.r(i1133[3], i1133[4], 0, i1132, 'audioSource')
  i1132.useGlobalSoundManagerFallback = !!i1133[5]
  i1132.warnIfNoAudioRouteInEditor = !!i1133[6]
  request.r(i1133[7], i1133[8], 0, i1132, 'poolEntity')
  return i1132
}

Deserializers["GamePlay.ComponentSystems.EffectComponent+EffectEntry"] = function (request, data, root) {
  var i1138 = root || request.c( 'GamePlay.ComponentSystems.EffectComponent+EffectEntry' )
  var i1139 = data
  i1138.Type = i1139[0]
  request.r(i1139[1], i1139[2], 0, i1138, 'VfxPrefab')
  i1138.ParentToTarget = !!i1139[3]
  request.r(i1139[4], i1139[5], 0, i1138, 'SfxClip')
  i1138.WaitForAction = i1139[6]
  return i1138
}

Deserializers["HitTextFlyEffect"] = function (request, data, root) {
  var i1140 = root || request.c( 'HitTextFlyEffect' )
  var i1141 = data
  request.r(i1141[0], i1141[1], 0, i1140, 'healthComponent')
  request.r(i1141[2], i1141[3], 0, i1140, 'healthTextPrefab')
  i1140.autoResolveHealthComponent = !!i1141[4]
  i1140.defaultTextPrefabResourcePath = i1141[5]
  i1140.flyUpDistance = i1141[6]
  i1140.flyUpDuration = i1141[7]
  i1140.fallDownDistance = i1141[8]
  i1140.fallDuration = i1141[9]
  i1140.horizontalRandomRange = i1141[10]
  i1140.heightOffset = i1141[11]
  i1140.zOffset = i1141[12]
  i1140.prewarmPoolCount = i1141[13]
  return i1140
}

Deserializers["Luna.Unity.DTO.UnityEngine.Components.SpriteRenderer"] = function (request, data, root) {
  var i1142 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Components.SpriteRenderer' )
  var i1143 = data
  i1142.color = new pc.Color(i1143[0], i1143[1], i1143[2], i1143[3])
  request.r(i1143[4], i1143[5], 0, i1142, 'sprite')
  i1142.flipX = !!i1143[6]
  i1142.flipY = !!i1143[7]
  i1142.drawMode = i1143[8]
  i1142.size = new pc.Vec2( i1143[9], i1143[10] )
  i1142.tileMode = i1143[11]
  i1142.adaptiveModeThreshold = i1143[12]
  i1142.maskInteraction = i1143[13]
  i1142.spriteSortPoint = i1143[14]
  i1142.enabled = !!i1143[15]
  request.r(i1143[16], i1143[17], 0, i1142, 'sharedMaterial')
  var i1145 = i1143[18]
  var i1144 = []
  for(var i = 0; i < i1145.length; i += 2) {
  request.r(i1145[i + 0], i1145[i + 1], 2, i1144, '')
  }
  i1142.sharedMaterials = i1144
  i1142.receiveShadows = !!i1143[19]
  i1142.shadowCastingMode = i1143[20]
  i1142.sortingLayerID = i1143[21]
  i1142.sortingOrder = i1143[22]
  i1142.lightmapIndex = i1143[23]
  i1142.lightmapSceneIndex = i1143[24]
  i1142.lightmapScaleOffset = new pc.Vec4( i1143[25], i1143[26], i1143[27], i1143[28] )
  i1142.lightProbeUsage = i1143[29]
  i1142.reflectionProbeUsage = i1143[30]
  return i1142
}

Deserializers["Luna.Unity.DTO.UnityEngine.Components.Canvas"] = function (request, data, root) {
  var i1146 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Components.Canvas' )
  var i1147 = data
  i1146.planeDistance = i1147[0]
  i1146.referencePixelsPerUnit = i1147[1]
  i1146.isFallbackOverlay = !!i1147[2]
  i1146.renderMode = i1147[3]
  i1146.renderOrder = i1147[4]
  i1146.sortingLayerName = i1147[5]
  i1146.sortingOrder = i1147[6]
  i1146.scaleFactor = i1147[7]
  request.r(i1147[8], i1147[9], 0, i1146, 'worldCamera')
  i1146.overrideSorting = !!i1147[10]
  i1146.pixelPerfect = !!i1147[11]
  i1146.targetDisplay = i1147[12]
  i1146.overridePixelPerfect = !!i1147[13]
  i1146.enabled = !!i1147[14]
  return i1146
}

Deserializers["UnityEngine.UI.CanvasScaler"] = function (request, data, root) {
  var i1148 = root || request.c( 'UnityEngine.UI.CanvasScaler' )
  var i1149 = data
  i1148.m_UiScaleMode = i1149[0]
  i1148.m_ReferencePixelsPerUnit = i1149[1]
  i1148.m_ScaleFactor = i1149[2]
  i1148.m_ReferenceResolution = new pc.Vec2( i1149[3], i1149[4] )
  i1148.m_ScreenMatchMode = i1149[5]
  i1148.m_MatchWidthOrHeight = i1149[6]
  i1148.m_PhysicalUnit = i1149[7]
  i1148.m_FallbackScreenDPI = i1149[8]
  i1148.m_DefaultSpriteDPI = i1149[9]
  i1148.m_DynamicPixelsPerUnit = i1149[10]
  i1148.m_PresetInfoIsWorld = !!i1149[11]
  return i1148
}

Deserializers["Luna.Unity.DTO.UnityEngine.Components.CanvasRenderer"] = function (request, data, root) {
  var i1150 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Components.CanvasRenderer' )
  var i1151 = data
  i1150.cullTransparentMesh = !!i1151[0]
  return i1150
}

Deserializers["UnityEngine.UI.Image"] = function (request, data, root) {
  var i1152 = root || request.c( 'UnityEngine.UI.Image' )
  var i1153 = data
  request.r(i1153[0], i1153[1], 0, i1152, 'm_Sprite')
  i1152.m_Type = i1153[2]
  i1152.m_PreserveAspect = !!i1153[3]
  i1152.m_FillCenter = !!i1153[4]
  i1152.m_FillMethod = i1153[5]
  i1152.m_FillAmount = i1153[6]
  i1152.m_FillClockwise = !!i1153[7]
  i1152.m_FillOrigin = i1153[8]
  i1152.m_UseSpriteMesh = !!i1153[9]
  i1152.m_PixelsPerUnitMultiplier = i1153[10]
  request.r(i1153[11], i1153[12], 0, i1152, 'm_Material')
  i1152.m_Maskable = !!i1153[13]
  i1152.m_Color = new pc.Color(i1153[14], i1153[15], i1153[16], i1153[17])
  i1152.m_RaycastTarget = !!i1153[18]
  i1152.m_RaycastPadding = new pc.Vec4( i1153[19], i1153[20], i1153[21], i1153[22] )
  return i1152
}

Deserializers["WeaponCraft.GoldModifierGate"] = function (request, data, root) {
  var i1154 = root || request.c( 'WeaponCraft.GoldModifierGate' )
  var i1155 = data
  i1154.Data = request.d('WeaponCraft.GoldModifierGateData', i1155[0], i1154.Data)
  i1154.ActiveFlags = i1155[1]
  i1154.LeftOffset = i1155[2]
  i1154.RightOffset = i1155[3]
  request.r(i1155[4], i1155[5], 0, i1154, 'deathScaleEffect')
  request.r(i1155[6], i1155[7], 0, i1154, 'progressSprite')
  i1154.progressMinFill = i1155[8]
  i1154.progressMaxFill = i1155[9]
  request.r(i1155[10], i1155[11], 0, i1154, 'collectText')
  request.r(i1155[12], i1155[13], 0, i1154, 'bonusCollectText')
  request.r(i1155[14], i1155[15], 0, i1154, 'hitComponent')
  request.r(i1155[16], i1155[17], 0, i1154, 'effectComponent')
  request.r(i1155[18], i1155[19], 0, i1154, 'healthComponent')
  i1154.scaleUp = i1155[20]
  i1154.scaleUpDuration = i1155[21]
  i1154.scaleDownDuration = i1155[22]
  i1154.colliderOffsets = new pc.Vec3( i1155[23], i1155[24], i1155[25] )
  i1154.colliderSize = new pc.Vec3( i1155[26], i1155[27], i1155[28] )
  request.r(i1155[29], i1155[30], 0, i1154, '_tutElement')
  request.r(i1155[31], i1155[32], 0, i1154, '_transform')
  i1154._entityType = i1155[33]
  i1154.damage = i1155[34]
  i1154.targetMask = UnityEngine.LayerMask.FromIntegerValue( i1155[35] )
  i1154.size = new pc.Vec2( i1155[36], i1155[37] )
  i1154.shapeType = i1155[38]
  var i1157 = i1155[39]
  var i1156 = new (System.Collections.Generic.List$1(Bridge.ns('UnityEngine.MonoBehaviour')))
  for(var i = 0; i < i1157.length; i += 2) {
  request.r(i1157[i + 0], i1157[i + 1], 1, i1156, '')
  }
  i1154._components = i1156
  i1154.autoAddHitTextFlyEffectAtRuntime = !!i1155[40]
  return i1154
}

Deserializers["WeaponCraft.GoldModifierGateData"] = function (request, data, root) {
  var i1158 = root || request.c( 'WeaponCraft.GoldModifierGateData' )
  var i1159 = data
  i1158.Type = i1159[0]
  i1158.Value = i1159[1]
  i1158.Armor = i1159[2]
  return i1158
}

Deserializers["GamePlay.Components.OscillatorComponent"] = function (request, data, root) {
  var i1160 = root || request.c( 'GamePlay.Components.OscillatorComponent' )
  var i1161 = data
  request.r(i1161[0], i1161[1], 0, i1160, 'CacheTransform')
  i1160.leftOffset = i1161[2]
  i1160.rightOffset = i1161[3]
  request.r(i1161[4], i1161[5], 0, i1160, 'poolEntity')
  return i1160
}

Deserializers["GamePlay.Items.SwitchIncreaseGate"] = function (request, data, root) {
  var i1162 = root || request.c( 'GamePlay.Items.SwitchIncreaseGate' )
  var i1163 = data
  i1162.Data = request.d('GamePlay.Items.SwitchIncreaseGateData', i1163[0], i1162.Data)
  i1162.ActiveFlags = i1163[1]
  i1162.LeftOffset = i1163[2]
  i1162.RightOffset = i1163[3]
  request.r(i1163[4], i1163[5], 0, i1162, 'deathScaleEffect')
  var i1165 = i1163[6]
  var i1164 = new (System.Collections.Generic.List$1(Bridge.ns('TMPro.TMP_Text')))
  for(var i = 0; i < i1165.length; i += 2) {
  request.r(i1165[i + 0], i1165[i + 1], 1, i1164, '')
  }
  i1162.rewardTexts = i1164
  request.r(i1163[7], i1163[8], 0, i1162, 'rewardText')
  var i1167 = i1163[9]
  var i1166 = new (System.Collections.Generic.List$1(Bridge.ns('GamePlay.ComponentSystems.EffectComponent')))
  for(var i = 0; i < i1167.length; i += 2) {
  request.r(i1167[i + 0], i1167[i + 1], 1, i1166, '')
  }
  i1162.effectComponents = i1166
  request.r(i1163[10], i1163[11], 0, i1162, 'effectComponent')
  request.r(i1163[12], i1163[13], 0, i1162, 'hitComponent')
  request.r(i1163[14], i1163[15], 0, i1162, 'collapseTransform')
  i1162.collapseAngleX = i1163[16]
  i1162.collapseDuration = i1163[17]
  i1162.colliderOffsets = new pc.Vec3( i1163[18], i1163[19], i1163[20] )
  i1162.colliderSize = new pc.Vec3( i1163[21], i1163[22], i1163[23] )
  request.r(i1163[24], i1163[25], 0, i1162, '_tutElement')
  request.r(i1163[26], i1163[27], 0, i1162, '_transform')
  i1162._entityType = i1163[28]
  i1162.damage = i1163[29]
  i1162.targetMask = UnityEngine.LayerMask.FromIntegerValue( i1163[30] )
  i1162.size = new pc.Vec2( i1163[31], i1163[32] )
  i1162.shapeType = i1163[33]
  var i1169 = i1163[34]
  var i1168 = new (System.Collections.Generic.List$1(Bridge.ns('UnityEngine.MonoBehaviour')))
  for(var i = 0; i < i1169.length; i += 2) {
  request.r(i1169[i + 0], i1169[i + 1], 1, i1168, '')
  }
  i1162._components = i1168
  i1162.autoAddHitTextFlyEffectAtRuntime = !!i1163[35]
  return i1162
}

Deserializers["GamePlay.Items.SwitchIncreaseGateData"] = function (request, data, root) {
  var i1170 = root || request.c( 'GamePlay.Items.SwitchIncreaseGateData' )
  var i1171 = data
  var i1173 = i1171[0]
  var i1172 = new (System.Collections.Generic.List$1(Bridge.ns('GamePlay.Items.SwitchIncreaseGateRewardConfig')))
  for(var i = 0; i < i1173.length; i += 1) {
    i1172.add(request.d('GamePlay.Items.SwitchIncreaseGateRewardConfig', i1173[i + 0]));
  }
  i1170.RewardConfigs = i1172
  i1170.Type = i1171[1]
  i1170.Value = i1171[2]
  i1170.Armor = i1171[3]
  return i1170
}

Deserializers["GamePlay.Items.SwitchIncreaseGateRewardConfig"] = function (request, data, root) {
  var i1176 = root || request.c( 'GamePlay.Items.SwitchIncreaseGateRewardConfig' )
  var i1177 = data
  i1176.Cost = i1177[0]
  i1176.RewardType = i1177[1]
  i1176.StatModifierData = request.d('GamePlay.Items.StatModifierData', i1177[2], i1176.StatModifierData)
  i1176.UpgradeTargetLevel = i1177[3]
  var i1179 = i1177[4]
  var i1178 = new (System.Collections.Generic.List$1(Bridge.ns('GamePlay.Crushers.CardSpawnRequestData')))
  for(var i = 0; i < i1179.length; i += 1) {
    i1178.add(request.d('GamePlay.Crushers.CardSpawnRequestData', i1179[i + 0]));
  }
  i1176.RequestDataList = i1178
  return i1176
}

Deserializers["GamePlay.Items.StatModifierData"] = function (request, data, root) {
  var i1180 = root || request.c( 'GamePlay.Items.StatModifierData' )
  var i1181 = data
  i1180.Type = i1181[0]
  i1180.Value = i1181[1]
  i1180.Armor = i1181[2]
  return i1180
}

Deserializers["GamePlay.Crushers.CardSpawnRequestData"] = function (request, data, root) {
  var i1184 = root || request.c( 'GamePlay.Crushers.CardSpawnRequestData' )
  var i1185 = data
  i1184.Id = i1185[0]
  i1184.Level = i1185[1]
  i1184.Amount = i1185[2]
  i1184.CardType = i1185[3]
  return i1184
}

Deserializers["TMPro.TextMeshProUGUI"] = function (request, data, root) {
  var i1190 = root || request.c( 'TMPro.TextMeshProUGUI' )
  var i1191 = data
  i1190.m_hasFontAssetChanged = !!i1191[0]
  request.r(i1191[1], i1191[2], 0, i1190, 'm_baseMaterial')
  i1190.m_maskOffset = new pc.Vec4( i1191[3], i1191[4], i1191[5], i1191[6] )
  i1190.m_text = i1191[7]
  i1190.m_isRightToLeft = !!i1191[8]
  request.r(i1191[9], i1191[10], 0, i1190, 'm_fontAsset')
  request.r(i1191[11], i1191[12], 0, i1190, 'm_sharedMaterial')
  var i1193 = i1191[13]
  var i1192 = []
  for(var i = 0; i < i1193.length; i += 2) {
  request.r(i1193[i + 0], i1193[i + 1], 2, i1192, '')
  }
  i1190.m_fontSharedMaterials = i1192
  request.r(i1191[14], i1191[15], 0, i1190, 'm_fontMaterial')
  var i1195 = i1191[16]
  var i1194 = []
  for(var i = 0; i < i1195.length; i += 2) {
  request.r(i1195[i + 0], i1195[i + 1], 2, i1194, '')
  }
  i1190.m_fontMaterials = i1194
  i1190.m_fontColor32 = UnityEngine.Color32.ConstructColor(i1191[17], i1191[18], i1191[19], i1191[20])
  i1190.m_fontColor = new pc.Color(i1191[21], i1191[22], i1191[23], i1191[24])
  i1190.m_enableVertexGradient = !!i1191[25]
  i1190.m_colorMode = i1191[26]
  i1190.m_fontColorGradient = request.d('TMPro.VertexGradient', i1191[27], i1190.m_fontColorGradient)
  request.r(i1191[28], i1191[29], 0, i1190, 'm_fontColorGradientPreset')
  request.r(i1191[30], i1191[31], 0, i1190, 'm_spriteAsset')
  i1190.m_tintAllSprites = !!i1191[32]
  request.r(i1191[33], i1191[34], 0, i1190, 'm_StyleSheet')
  i1190.m_TextStyleHashCode = i1191[35]
  i1190.m_overrideHtmlColors = !!i1191[36]
  i1190.m_faceColor = UnityEngine.Color32.ConstructColor(i1191[37], i1191[38], i1191[39], i1191[40])
  i1190.m_fontSize = i1191[41]
  i1190.m_fontSizeBase = i1191[42]
  i1190.m_fontWeight = i1191[43]
  i1190.m_enableAutoSizing = !!i1191[44]
  i1190.m_fontSizeMin = i1191[45]
  i1190.m_fontSizeMax = i1191[46]
  i1190.m_fontStyle = i1191[47]
  i1190.m_HorizontalAlignment = i1191[48]
  i1190.m_VerticalAlignment = i1191[49]
  i1190.m_textAlignment = i1191[50]
  i1190.m_characterSpacing = i1191[51]
  i1190.m_wordSpacing = i1191[52]
  i1190.m_lineSpacing = i1191[53]
  i1190.m_lineSpacingMax = i1191[54]
  i1190.m_paragraphSpacing = i1191[55]
  i1190.m_charWidthMaxAdj = i1191[56]
  i1190.m_enableWordWrapping = !!i1191[57]
  i1190.m_wordWrappingRatios = i1191[58]
  i1190.m_overflowMode = i1191[59]
  request.r(i1191[60], i1191[61], 0, i1190, 'm_linkedTextComponent')
  request.r(i1191[62], i1191[63], 0, i1190, 'parentLinkedComponent')
  i1190.m_enableKerning = !!i1191[64]
  i1190.m_enableExtraPadding = !!i1191[65]
  i1190.checkPaddingRequired = !!i1191[66]
  i1190.m_isRichText = !!i1191[67]
  i1190.m_parseCtrlCharacters = !!i1191[68]
  i1190.m_isOrthographic = !!i1191[69]
  i1190.m_isCullingEnabled = !!i1191[70]
  i1190.m_horizontalMapping = i1191[71]
  i1190.m_verticalMapping = i1191[72]
  i1190.m_uvLineOffset = i1191[73]
  i1190.m_geometrySortingOrder = i1191[74]
  i1190.m_IsTextObjectScaleStatic = !!i1191[75]
  i1190.m_VertexBufferAutoSizeReduction = !!i1191[76]
  i1190.m_useMaxVisibleDescender = !!i1191[77]
  i1190.m_pageToDisplay = i1191[78]
  i1190.m_margin = new pc.Vec4( i1191[79], i1191[80], i1191[81], i1191[82] )
  i1190.m_isUsingLegacyAnimationComponent = !!i1191[83]
  i1190.m_isVolumetricText = !!i1191[84]
  request.r(i1191[85], i1191[86], 0, i1190, 'm_Material')
  i1190.m_Maskable = !!i1191[87]
  i1190.m_Color = new pc.Color(i1191[88], i1191[89], i1191[90], i1191[91])
  i1190.m_RaycastTarget = !!i1191[92]
  i1190.m_RaycastPadding = new pc.Vec4( i1191[93], i1191[94], i1191[95], i1191[96] )
  return i1190
}

Deserializers["UnityEngine.UI.Slider"] = function (request, data, root) {
  var i1196 = root || request.c( 'UnityEngine.UI.Slider' )
  var i1197 = data
  request.r(i1197[0], i1197[1], 0, i1196, 'm_FillRect')
  request.r(i1197[2], i1197[3], 0, i1196, 'm_HandleRect')
  i1196.m_Direction = i1197[4]
  i1196.m_MinValue = i1197[5]
  i1196.m_MaxValue = i1197[6]
  i1196.m_WholeNumbers = !!i1197[7]
  i1196.m_Value = i1197[8]
  i1196.m_OnValueChanged = request.d('UnityEngine.UI.Slider+SliderEvent', i1197[9], i1196.m_OnValueChanged)
  i1196.m_Navigation = request.d('UnityEngine.UI.Navigation', i1197[10], i1196.m_Navigation)
  i1196.m_Transition = i1197[11]
  i1196.m_Colors = request.d('UnityEngine.UI.ColorBlock', i1197[12], i1196.m_Colors)
  i1196.m_SpriteState = request.d('UnityEngine.UI.SpriteState', i1197[13], i1196.m_SpriteState)
  i1196.m_AnimationTriggers = request.d('UnityEngine.UI.AnimationTriggers', i1197[14], i1196.m_AnimationTriggers)
  i1196.m_Interactable = !!i1197[15]
  request.r(i1197[16], i1197[17], 0, i1196, 'm_TargetGraphic')
  return i1196
}

Deserializers["UnityEngine.UI.Slider+SliderEvent"] = function (request, data, root) {
  var i1198 = root || request.c( 'UnityEngine.UI.Slider+SliderEvent' )
  var i1199 = data
  i1198.m_PersistentCalls = request.d('UnityEngine.Events.PersistentCallGroup', i1199[0], i1198.m_PersistentCalls)
  return i1198
}

Deserializers["UnityEngine.Events.PersistentCallGroup"] = function (request, data, root) {
  var i1200 = root || request.c( 'UnityEngine.Events.PersistentCallGroup' )
  var i1201 = data
  var i1203 = i1201[0]
  var i1202 = new (System.Collections.Generic.List$1(Bridge.ns('UnityEngine.Events.PersistentCall')))
  for(var i = 0; i < i1203.length; i += 1) {
    i1202.add(request.d('UnityEngine.Events.PersistentCall', i1203[i + 0]));
  }
  i1200.m_Calls = i1202
  return i1200
}

Deserializers["UnityEngine.Events.PersistentCall"] = function (request, data, root) {
  var i1206 = root || request.c( 'UnityEngine.Events.PersistentCall' )
  var i1207 = data
  request.r(i1207[0], i1207[1], 0, i1206, 'm_Target')
  i1206.m_TargetAssemblyTypeName = i1207[2]
  i1206.m_MethodName = i1207[3]
  i1206.m_Mode = i1207[4]
  i1206.m_Arguments = request.d('UnityEngine.Events.ArgumentCache', i1207[5], i1206.m_Arguments)
  i1206.m_CallState = i1207[6]
  return i1206
}

Deserializers["UnityEngine.UI.Navigation"] = function (request, data, root) {
  var i1208 = root || request.c( 'UnityEngine.UI.Navigation' )
  var i1209 = data
  i1208.m_Mode = i1209[0]
  i1208.m_WrapAround = !!i1209[1]
  request.r(i1209[2], i1209[3], 0, i1208, 'm_SelectOnUp')
  request.r(i1209[4], i1209[5], 0, i1208, 'm_SelectOnDown')
  request.r(i1209[6], i1209[7], 0, i1208, 'm_SelectOnLeft')
  request.r(i1209[8], i1209[9], 0, i1208, 'm_SelectOnRight')
  return i1208
}

Deserializers["UnityEngine.UI.ColorBlock"] = function (request, data, root) {
  var i1210 = root || request.c( 'UnityEngine.UI.ColorBlock' )
  var i1211 = data
  i1210.m_NormalColor = new pc.Color(i1211[0], i1211[1], i1211[2], i1211[3])
  i1210.m_HighlightedColor = new pc.Color(i1211[4], i1211[5], i1211[6], i1211[7])
  i1210.m_PressedColor = new pc.Color(i1211[8], i1211[9], i1211[10], i1211[11])
  i1210.m_SelectedColor = new pc.Color(i1211[12], i1211[13], i1211[14], i1211[15])
  i1210.m_DisabledColor = new pc.Color(i1211[16], i1211[17], i1211[18], i1211[19])
  i1210.m_ColorMultiplier = i1211[20]
  i1210.m_FadeDuration = i1211[21]
  return i1210
}

Deserializers["UnityEngine.UI.SpriteState"] = function (request, data, root) {
  var i1212 = root || request.c( 'UnityEngine.UI.SpriteState' )
  var i1213 = data
  request.r(i1213[0], i1213[1], 0, i1212, 'm_HighlightedSprite')
  request.r(i1213[2], i1213[3], 0, i1212, 'm_PressedSprite')
  request.r(i1213[4], i1213[5], 0, i1212, 'm_SelectedSprite')
  request.r(i1213[6], i1213[7], 0, i1212, 'm_DisabledSprite')
  return i1212
}

Deserializers["UnityEngine.UI.AnimationTriggers"] = function (request, data, root) {
  var i1214 = root || request.c( 'UnityEngine.UI.AnimationTriggers' )
  var i1215 = data
  i1214.m_NormalTrigger = i1215[0]
  i1214.m_HighlightedTrigger = i1215[1]
  i1214.m_PressedTrigger = i1215[2]
  i1214.m_SelectedTrigger = i1215[3]
  i1214.m_DisabledTrigger = i1215[4]
  return i1214
}

Deserializers["GamePlay.Enemies.EnemyUnit"] = function (request, data, root) {
  var i1216 = root || request.c( 'GamePlay.Enemies.EnemyUnit' )
  var i1217 = data
  request.r(i1217[0], i1217[1], 0, i1216, 'WeaponPrefab')
  request.r(i1217[2], i1217[3], 0, i1216, 'HandTransform')
  i1216.ActiveFlags = i1217[4]
  i1216.LeftOffset = i1217[5]
  i1216.RightOffset = i1217[6]
  request.r(i1217[7], i1217[8], 0, i1216, 'deathScaleEffect')
  request.r(i1217[9], i1217[10], 0, i1216, 'hpBarRenderer')
  request.r(i1217[11], i1217[12], 0, i1216, 'hitTextFlyEffect')
  i1216.defaultMaxHealth = i1217[13]
  request.r(i1217[14], i1217[15], 0, i1216, 'dieVfxPrefab')
  i1216.dieVfxOffset = new pc.Vec3( i1217[16], i1217[17], i1217[18] )
  i1216.dieVfxLifetime = i1217[19]
  i1216.maxDeathVfxPerFrame = i1217[20]
  i1216._healthOverriddenFromContent = !!i1217[21]
  i1216.colliderOffsets = new pc.Vec3( i1217[22], i1217[23], i1217[24] )
  i1216.colliderSize = new pc.Vec3( i1217[25], i1217[26], i1217[27] )
  request.r(i1217[28], i1217[29], 0, i1216, '_tutElement')
  request.r(i1217[30], i1217[31], 0, i1216, '_transform')
  i1216._entityType = i1217[32]
  i1216.damage = i1217[33]
  i1216.targetMask = UnityEngine.LayerMask.FromIntegerValue( i1217[34] )
  i1216.size = new pc.Vec2( i1217[35], i1217[36] )
  i1216.shapeType = i1217[37]
  var i1219 = i1217[38]
  var i1218 = new (System.Collections.Generic.List$1(Bridge.ns('UnityEngine.MonoBehaviour')))
  for(var i = 0; i < i1219.length; i += 2) {
  request.r(i1219[i + 0], i1219[i + 1], 1, i1218, '')
  }
  i1216._components = i1218
  i1216.autoAddHitTextFlyEffectAtRuntime = !!i1217[39]
  return i1216
}

Deserializers["GamePlay.AnimationSystems.AnimationComponent"] = function (request, data, root) {
  var i1220 = root || request.c( 'GamePlay.AnimationSystems.AnimationComponent' )
  var i1221 = data
  request.r(i1221[0], i1221[1], 0, i1220, 'CacheTransform')
  request.r(i1221[2], i1221[3], 0, i1220, 'animator')
  var i1223 = i1221[4]
  var i1222 = new (System.Collections.Generic.List$1(Bridge.ns('GamePlay.AnimationSystems.AnimationComponent+AnimationMapping')))
  for(var i = 0; i < i1223.length; i += 1) {
    i1222.add(request.d('GamePlay.AnimationSystems.AnimationComponent+AnimationMapping', i1223[i + 0]));
  }
  i1220.mappings = i1222
  i1220.defaultCrossFadeTime = i1221[5]
  request.r(i1221[6], i1221[7], 0, i1220, 'poolEntity')
  return i1220
}

Deserializers["GamePlay.AnimationSystems.AnimationComponent+AnimationMapping"] = function (request, data, root) {
  var i1226 = root || request.c( 'GamePlay.AnimationSystems.AnimationComponent+AnimationMapping' )
  var i1227 = data
  i1226.Type = i1227[0]
  i1226.StateName = i1227[1]
  i1226.CrossFadeTime = i1227[2]
  return i1226
}

Deserializers["GamePlay.Effects.DropCurrencyEffect"] = function (request, data, root) {
  var i1228 = root || request.c( 'GamePlay.Effects.DropCurrencyEffect' )
  var i1229 = data
  i1228.CurrencyValue = new pc.Vec2( i1229[0], i1229[1] )
  request.r(i1229[2], i1229[3], 0, i1228, 'currencyDropItemPrefab')
  i1228.minCurrencyItems = i1229[4]
  i1228.maxCurrencyItems = i1229[5]
  i1228.explosionForce = i1229[6]
  i1228.upwardForce = i1229[7]
  i1228.spawnRadius = i1229[8]
  i1228.flyUp = !!i1229[9]
  return i1228
}

Deserializers["Luna.Unity.DTO.UnityEngine.Components.Animator"] = function (request, data, root) {
  var i1230 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Components.Animator' )
  var i1231 = data
  request.r(i1231[0], i1231[1], 0, i1230, 'animatorController')
  request.r(i1231[2], i1231[3], 0, i1230, 'avatar')
  i1230.updateMode = i1231[4]
  i1230.hasTransformHierarchy = !!i1231[5]
  i1230.applyRootMotion = !!i1231[6]
  var i1233 = i1231[7]
  var i1232 = []
  for(var i = 0; i < i1233.length; i += 2) {
  request.r(i1233[i + 0], i1233[i + 1], 2, i1232, '')
  }
  i1230.humanBones = i1232
  i1230.enabled = !!i1231[8]
  return i1230
}

Deserializers["Luna.Unity.DTO.UnityEngine.Components.SkinnedMeshRenderer"] = function (request, data, root) {
  var i1236 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Components.SkinnedMeshRenderer' )
  var i1237 = data
  request.r(i1237[0], i1237[1], 0, i1236, 'sharedMesh')
  var i1239 = i1237[2]
  var i1238 = []
  for(var i = 0; i < i1239.length; i += 2) {
  request.r(i1239[i + 0], i1239[i + 1], 2, i1238, '')
  }
  i1236.bones = i1238
  i1236.updateWhenOffscreen = !!i1237[3]
  i1236.localBounds = i1237[4]
  request.r(i1237[5], i1237[6], 0, i1236, 'rootBone')
  var i1241 = i1237[7]
  var i1240 = []
  for(var i = 0; i < i1241.length; i += 1) {
    i1240.push( request.d('Luna.Unity.DTO.UnityEngine.Components.SkinnedMeshRenderer+BlendShapeWeight', i1241[i + 0]) );
  }
  i1236.blendShapesWeights = i1240
  i1236.enabled = !!i1237[8]
  request.r(i1237[9], i1237[10], 0, i1236, 'sharedMaterial')
  var i1243 = i1237[11]
  var i1242 = []
  for(var i = 0; i < i1243.length; i += 2) {
  request.r(i1243[i + 0], i1243[i + 1], 2, i1242, '')
  }
  i1236.sharedMaterials = i1242
  i1236.receiveShadows = !!i1237[12]
  i1236.shadowCastingMode = i1237[13]
  i1236.sortingLayerID = i1237[14]
  i1236.sortingOrder = i1237[15]
  i1236.lightmapIndex = i1237[16]
  i1236.lightmapSceneIndex = i1237[17]
  i1236.lightmapScaleOffset = new pc.Vec4( i1237[18], i1237[19], i1237[20], i1237[21] )
  i1236.lightProbeUsage = i1237[22]
  i1236.reflectionProbeUsage = i1237[23]
  return i1236
}

Deserializers["Luna.Unity.DTO.UnityEngine.Components.SkinnedMeshRenderer+BlendShapeWeight"] = function (request, data, root) {
  var i1246 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Components.SkinnedMeshRenderer+BlendShapeWeight' )
  var i1247 = data
  i1246.weight = i1247[0]
  return i1246
}

Deserializers["FinishRaceTrigger"] = function (request, data, root) {
  var i1248 = root || request.c( 'FinishRaceTrigger' )
  var i1249 = data
  i1248.ActiveFlags = i1249[0]
  i1248.LeftOffset = i1249[1]
  i1248.RightOffset = i1249[2]
  request.r(i1249[3], i1249[4], 0, i1248, 'deathScaleEffect')
  i1248.colliderOffsets = new pc.Vec3( i1249[5], i1249[6], i1249[7] )
  i1248.colliderSize = new pc.Vec3( i1249[8], i1249[9], i1249[10] )
  request.r(i1249[11], i1249[12], 0, i1248, '_tutElement')
  request.r(i1249[13], i1249[14], 0, i1248, '_transform')
  i1248._entityType = i1249[15]
  i1248.damage = i1249[16]
  i1248.targetMask = UnityEngine.LayerMask.FromIntegerValue( i1249[17] )
  i1248.size = new pc.Vec2( i1249[18], i1249[19] )
  i1248.shapeType = i1249[20]
  var i1251 = i1249[21]
  var i1250 = new (System.Collections.Generic.List$1(Bridge.ns('UnityEngine.MonoBehaviour')))
  for(var i = 0; i < i1251.length; i += 2) {
  request.r(i1251[i + 0], i1251[i + 1], 1, i1250, '')
  }
  i1248._components = i1250
  i1248.autoAddHitTextFlyEffectAtRuntime = !!i1249[22]
  return i1248
}

Deserializers["GamePlay.Items.CashTowerController"] = function (request, data, root) {
  var i1252 = root || request.c( 'GamePlay.Items.CashTowerController' )
  var i1253 = data
  i1252.ActiveFlags = i1253[0]
  i1252.LeftOffset = i1253[1]
  i1252.RightOffset = i1253[2]
  request.r(i1253[3], i1253[4], 0, i1252, 'deathScaleEffect')
  request.r(i1253[5], i1253[6], 0, i1252, 'healthComponent')
  request.r(i1253[7], i1253[8], 0, i1252, 'currentHpText')
  request.r(i1253[9], i1253[10], 0, i1252, 'maxHpText')
  request.r(i1253[11], i1253[12], 0, i1252, 'blockDebrisController')
  request.r(i1253[13], i1253[14], 0, i1252, 'hitTextFlyEffect')
  request.r(i1253[15], i1253[16], 0, i1252, 'baseMesh')
  i1252.baseColor = new pc.Color(i1253[17], i1253[18], i1253[19], i1253[20])
  request.r(i1253[21], i1253[22], 0, i1252, 'towerVisualRoot')
  var i1255 = i1253[23]
  var i1254 = []
  for(var i = 0; i < i1255.length; i += 1) {
    i1254.push( i1255[i + 0] );
  }
  i1252.colorPropertyNames = i1254
  i1252.destroySfx = i1253[24]
  i1252.hitByWheelSfx = i1253[25]
  request.r(i1253[26], i1253[27], 0, i1252, 'moneyRoot')
  i1252.moneyDropImpulse = i1253[28]
  i1252.moneyGroundY = i1253[29]
  i1252.dropMoneyOnWheelDestroy = !!i1253[30]
  i1252.scaleUp = i1253[31]
  i1252.scaleUpDuration = i1253[32]
  i1252.scaleDownDuration = i1253[33]
  i1252.onTowerDestroyedFallback = request.d('UnityEngine.Events.UnityEvent', i1253[34], i1252.onTowerDestroyedFallback)
  request.r(i1253[35], i1253[36], 0, i1252, 'flowProvider')
  request.r(i1253[37], i1253[38], 0, i1252, '_hitComponent')
  i1252.colliderOffsets = new pc.Vec3( i1253[39], i1253[40], i1253[41] )
  i1252.colliderSize = new pc.Vec3( i1253[42], i1253[43], i1253[44] )
  request.r(i1253[45], i1253[46], 0, i1252, '_tutElement')
  request.r(i1253[47], i1253[48], 0, i1252, '_transform')
  i1252._entityType = i1253[49]
  i1252.damage = i1253[50]
  i1252.targetMask = UnityEngine.LayerMask.FromIntegerValue( i1253[51] )
  i1252.size = new pc.Vec2( i1253[52], i1253[53] )
  i1252.shapeType = i1253[54]
  var i1257 = i1253[55]
  var i1256 = new (System.Collections.Generic.List$1(Bridge.ns('UnityEngine.MonoBehaviour')))
  for(var i = 0; i < i1257.length; i += 2) {
  request.r(i1257[i + 0], i1257[i + 1], 1, i1256, '')
  }
  i1252._components = i1256
  i1252.autoAddHitTextFlyEffectAtRuntime = !!i1253[56]
  return i1252
}

Deserializers["UnityEngine.Events.UnityEvent"] = function (request, data, root) {
  var i1260 = root || request.c( 'UnityEngine.Events.UnityEvent' )
  var i1261 = data
  i1260.m_PersistentCalls = request.d('UnityEngine.Events.PersistentCallGroup', i1261[0], i1260.m_PersistentCalls)
  return i1260
}

Deserializers["GamePlay.Effects.BlockDebrisController"] = function (request, data, root) {
  var i1262 = root || request.c( 'GamePlay.Effects.BlockDebrisController' )
  var i1263 = data
  i1262.BaseColor = new pc.Color(i1263[0], i1263[1], i1263[2], i1263[3])
  request.r(i1263[4], i1263[5], 0, i1262, 'hitComponent')
  request.r(i1263[6], i1263[7], 0, i1262, 'debrisPrefab')
  i1262.minBlocks = i1263[8]
  i1262.maxBlocks = i1263[9]
  i1262.explosionForce = i1263[10]
  i1262.upwardForce = i1263[11]
  i1262.lifetime = i1263[12]
  i1262.blockScaleRange = new pc.Vec2( i1263[13], i1263[14] )
  return i1262
}

Deserializers["NewEraTrigger"] = function (request, data, root) {
  var i1264 = root || request.c( 'NewEraTrigger' )
  var i1265 = data
  i1264.WaitForTrigger = !!i1265[0]
  i1264.OnTrigger = request.d('UnityEngine.Events.UnityEvent', i1265[1], i1264.OnTrigger)
  i1264.ActiveFlags = i1265[2]
  i1264.LeftOffset = i1265[3]
  i1264.RightOffset = i1265[4]
  request.r(i1265[5], i1265[6], 0, i1264, 'deathScaleEffect')
  i1264.hitByWheelSfx = i1265[7]
  i1264.endGameFallbackDelay = i1265[8]
  i1264.colliderOffsets = new pc.Vec3( i1265[9], i1265[10], i1265[11] )
  i1264.colliderSize = new pc.Vec3( i1265[12], i1265[13], i1265[14] )
  request.r(i1265[15], i1265[16], 0, i1264, '_tutElement')
  request.r(i1265[17], i1265[18], 0, i1264, '_transform')
  i1264._entityType = i1265[19]
  i1264.damage = i1265[20]
  i1264.targetMask = UnityEngine.LayerMask.FromIntegerValue( i1265[21] )
  i1264.size = new pc.Vec2( i1265[22], i1265[23] )
  i1264.shapeType = i1265[24]
  var i1267 = i1265[25]
  var i1266 = new (System.Collections.Generic.List$1(Bridge.ns('UnityEngine.MonoBehaviour')))
  for(var i = 0; i < i1267.length; i += 2) {
  request.r(i1267[i + 0], i1267[i + 1], 1, i1266, '')
  }
  i1264._components = i1266
  i1264.autoAddHitTextFlyEffectAtRuntime = !!i1265[26]
  return i1264
}

Deserializers["GamePlay.Items.CapacityIncreaseFactory"] = function (request, data, root) {
  var i1268 = root || request.c( 'GamePlay.Items.CapacityIncreaseFactory' )
  var i1269 = data
  i1268.Data = request.d('GamePlay.Items.CapacityIncreaseFactoryData', i1269[0], i1268.Data)
  i1268.ActiveFlags = i1269[1]
  i1268.LeftOffset = i1269[2]
  i1268.RightOffset = i1269[3]
  request.r(i1269[4], i1269[5], 0, i1268, 'deathScaleEffect')
  request.r(i1269[6], i1269[7], 0, i1268, 'valueText')
  request.r(i1269[8], i1269[9], 0, i1268, 'progressSprite')
  var i1271 = i1269[10]
  var i1270 = []
  for(var i = 0; i < i1271.length; i += 1) {
    i1270.push( request.d('GamePlay.Items.CapacityIncreaseFactory+FormationConfig', i1271[i + 0]) );
  }
  i1268.formations = i1270
  i1268.beltScale = i1269[11]
  i1268.deferPreviewUnitsUntilGameStart = !!i1269[12]
  i1268.previewActivationRangeX = i1269[13]
  i1268.previewActivationRangeZ = i1269[14]
  request.r(i1269[15], i1269[16], 0, i1268, 'armorParent')
  request.r(i1269[17], i1269[18], 0, i1268, 'armorText')
  var i1273 = i1269[19]
  var i1272 = []
  for(var i = 0; i < i1273.length; i += 2) {
  request.r(i1273[i + 0], i1273[i + 1], 2, i1272, '')
  }
  i1268.arrows = i1272
  i1268.waveSpeed = i1269[20]
  i1268.flashDuration = i1269[21]
  i1268.baseBrightness = i1269[22]
  i1268.activeBrightness = i1269[23]
  i1268.sustainDuration = i1269[24]
  i1268.hitByWheelSound = i1269[25]
  i1268.levelUpSfx = i1269[26]
  request.r(i1269[27], i1269[28], 0, i1268, 'levelUpVfxPrefab')
  request.r(i1269[29], i1269[30], 0, i1268, 'levelUpVfxRoot')
  i1268.levelUpVfxCooldown = i1269[31]
  i1268.useSlotVfxChildren = !!i1269[32]
  i1268.disableSlotVfxAfterPlay = !!i1269[33]
  request.r(i1269[34], i1269[35], 0, i1268, 'hitTextFlyEffect')
  request.r(i1269[36], i1269[37], 0, i1268, 'hitComponent')
  request.r(i1269[38], i1269[39], 0, i1268, 'healthComponent')
  i1268.scaleUp = i1269[40]
  i1268.scaleUpDuration = i1269[41]
  i1268.scaleDownDuration = i1269[42]
  request.r(i1269[43], i1269[44], 0, i1268, 'brickFallSettings')
  i1268.onlyCenterOscillates = !!i1269[45]
  i1268.centerXThreshold = i1269[46]
  i1268.forceImmortal = !!i1269[47]
  i1268.colliderOffsets = new pc.Vec3( i1269[48], i1269[49], i1269[50] )
  i1268.colliderSize = new pc.Vec3( i1269[51], i1269[52], i1269[53] )
  request.r(i1269[54], i1269[55], 0, i1268, '_tutElement')
  request.r(i1269[56], i1269[57], 0, i1268, '_transform')
  i1268._entityType = i1269[58]
  i1268.damage = i1269[59]
  i1268.targetMask = UnityEngine.LayerMask.FromIntegerValue( i1269[60] )
  i1268.size = new pc.Vec2( i1269[61], i1269[62] )
  i1268.shapeType = i1269[63]
  var i1275 = i1269[64]
  var i1274 = new (System.Collections.Generic.List$1(Bridge.ns('UnityEngine.MonoBehaviour')))
  for(var i = 0; i < i1275.length; i += 2) {
  request.r(i1275[i + 0], i1275[i + 1], 1, i1274, '')
  }
  i1268._components = i1274
  i1268.autoAddHitTextFlyEffectAtRuntime = !!i1269[65]
  return i1268
}

Deserializers["GamePlay.Items.CapacityIncreaseFactoryData"] = function (request, data, root) {
  var i1276 = root || request.c( 'GamePlay.Items.CapacityIncreaseFactoryData' )
  var i1277 = data
  i1276.Level = i1277[0]
  i1276.Type = i1277[1]
  i1276.Value = i1277[2]
  i1276.Armor = i1277[3]
  return i1276
}

Deserializers["GamePlay.Items.CapacityIncreaseFactory+FormationConfig"] = function (request, data, root) {
  var i1280 = root || request.c( 'GamePlay.Items.CapacityIncreaseFactory+FormationConfig' )
  var i1281 = data
  i1280.Name = i1281[0]
  i1280.TargetCount = i1281[1]
  var i1283 = i1281[2]
  var i1282 = []
  for(var i = 0; i < i1283.length; i += 2) {
  request.r(i1283[i + 0], i1283[i + 1], 2, i1282, '')
  }
  i1280.Slots = i1282
  return i1280
}

Deserializers["CapacityIncreasePillar"] = function (request, data, root) {
  var i1286 = root || request.c( 'CapacityIncreasePillar' )
  var i1287 = data
  i1286.Data = request.d('StatModifierCapacityData', i1287[0], i1286.Data)
  i1286.ActiveFlags = i1287[1]
  i1286.LeftOffset = i1287[2]
  i1286.RightOffset = i1287[3]
  request.r(i1287[4], i1287[5], 0, i1286, 'deathScaleEffect')
  request.r(i1287[6], i1287[7], 0, i1286, 'bricksRoot')
  i1286.bricksPerDamage = i1287[8]
  i1286.reduceBricksPerDamage = !!i1287[9]
  i1286.maxVisualBricksPerHit = i1287[10]
  i1286.maxBricksInFlight = i1287[11]
  i1286.maxVisualBricksPerBurst = i1287[12]
  i1286.minVisualSpawnInterval = i1287[13]
  i1286.batchCapacityGainPerFrame = !!i1287[14]
  request.r(i1287[15], i1287[16], 0, i1286, 'brickLayer')
  request.r(i1287[17], i1287[18], 0, i1286, '_brickFallSettings')
  var i1289 = i1287[19]
  var i1288 = new (System.Collections.Generic.List$1(Bridge.ns('BrickLayer')))
  for(var i = 0; i < i1289.length; i += 2) {
  request.r(i1289[i + 0], i1289[i + 1], 1, i1288, '')
  }
  i1286.replacementLayerPrefabs = i1288
  i1286.layerReturnDelay = i1287[20]
  var i1291 = i1287[21]
  var i1290 = new (System.Collections.Generic.List$1(Bridge.ns('UnityEngine.Material')))
  for(var i = 0; i < i1291.length; i += 2) {
  request.r(i1291[i + 0], i1291[i + 1], 1, i1290, '')
  }
  i1286.brickMats = i1290
  request.r(i1287[22], i1287[23], 0, i1286, 'insideLayerRenderer')
  i1286.scaleUp = i1287[24]
  i1286.scaleUpDuration = i1287[25]
  i1286.scaleDownDuration = i1287[26]
  request.r(i1287[27], i1287[28], 0, i1286, 'hitTextFlyEffect')
  request.r(i1287[29], i1287[30], 0, i1286, 'hitComponent')
  i1286.isChainedPillar = !!i1287[31]
  request.r(i1287[32], i1287[33], 0, i1286, 'chain')
  i1286._currentLayerCount = i1287[34]
  i1286._currentBrickIndex = i1287[35]
  i1286.colliderOffsets = new pc.Vec3( i1287[36], i1287[37], i1287[38] )
  i1286.colliderSize = new pc.Vec3( i1287[39], i1287[40], i1287[41] )
  request.r(i1287[42], i1287[43], 0, i1286, '_tutElement')
  request.r(i1287[44], i1287[45], 0, i1286, '_transform')
  i1286._entityType = i1287[46]
  i1286.damage = i1287[47]
  i1286.targetMask = UnityEngine.LayerMask.FromIntegerValue( i1287[48] )
  i1286.size = new pc.Vec2( i1287[49], i1287[50] )
  i1286.shapeType = i1287[51]
  var i1293 = i1287[52]
  var i1292 = new (System.Collections.Generic.List$1(Bridge.ns('UnityEngine.MonoBehaviour')))
  for(var i = 0; i < i1293.length; i += 2) {
  request.r(i1293[i + 0], i1293[i + 1], 1, i1292, '')
  }
  i1286._components = i1292
  i1286.autoAddHitTextFlyEffectAtRuntime = !!i1287[53]
  return i1286
}

Deserializers["StatModifierCapacityData"] = function (request, data, root) {
  var i1294 = root || request.c( 'StatModifierCapacityData' )
  var i1295 = data
  i1294.Type = i1295[0]
  i1294.Value = i1295[1]
  i1294.Armor = i1295[2]
  return i1294
}

Deserializers["MilestoneOnMap"] = function (request, data, root) {
  var i1300 = root || request.c( 'MilestoneOnMap' )
  var i1301 = data
  i1300.duration = i1301[0]
  request.r(i1301[1], i1301[2], 0, i1300, 'mileStoneTrans')
  request.r(i1301[3], i1301[4], 0, i1300, '_transform')
  i1300._entityType = i1301[5]
  return i1300
}

Deserializers["GamePlay.Characters.CharacterUnit"] = function (request, data, root) {
  var i1302 = root || request.c( 'GamePlay.Characters.CharacterUnit' )
  var i1303 = data
  i1302.Level = i1303[0]
  var i1305 = i1303[1]
  var i1304 = new (System.Collections.Generic.List$1(Bridge.ns('UnityEngine.MonoBehaviour')))
  for(var i = 0; i < i1305.length; i += 2) {
  request.r(i1305[i + 0], i1305[i + 1], 1, i1304, '')
  }
  i1302.components = i1304
  request.r(i1303[2], i1303[3], 0, i1302, 'weaponHolder')
  request.r(i1303[4], i1303[5], 0, i1302, 'projectilePoint')
  request.r(i1303[6], i1303[7], 0, i1302, 'effectComponent')
  i1302.attackSfx = i1303[8]
  i1302.maxAttackSfxPerFrame = i1303[9]
  i1302.playAttackVfxOnObstacleHit = !!i1303[10]
  i1302.maxAttackVfxPerFrame = i1303[11]
  i1302.obstacleAttackDespawnDelay = i1303[12]
  i1302.enemyAttackDespawnDelay = i1303[13]
  request.r(i1303[14], i1303[15], 0, i1302, 'overrideCharacterList')
  i1302.moveSpeed = i1303[16]
  i1302.hitShapeType = i1303[17]
  i1302.hitColliderSize = new pc.Vec3( i1303[18], i1303[19], i1303[20] )
  request.r(i1303[21], i1303[22], 0, i1302, 'dieVfxPrefab')
  i1302.dieVfxOffset = new pc.Vec3( i1303[23], i1303[24], i1303[25] )
  i1302.dieVfxLifetime = i1303[26]
  i1302.maxDeathVfxPerFrame = i1303[27]
  i1302.playDeathVfxOnAttackDespawn = !!i1303[28]
  request.r(i1303[29], i1303[30], 0, i1302, '_mainRenderer')
  request.r(i1303[31], i1303[32], 0, i1302, '_transform')
  i1302._entityType = i1303[33]
  return i1302
}

Deserializers["PlayerArmy.PlayerArmyEffectSystem"] = function (request, data, root) {
  var i1306 = root || request.c( 'PlayerArmy.PlayerArmyEffectSystem' )
  var i1307 = data
  request.r(i1307[0], i1307[1], 0, i1306, 'effectComponent')
  return i1306
}

Deserializers["PlayerArmy.PlayerArmySystem"] = function (request, data, root) {
  var i1308 = root || request.c( 'PlayerArmy.PlayerArmySystem' )
  var i1309 = data
  request.r(i1309[0], i1309[1], 0, i1308, 'bodyRoot')
  i1308.fallbackForwardSpeed = i1309[2]
  i1308.fallbackSpeedChangeRate = i1309[3]
  i1308.inputSensitivity = i1309[4]
  i1308.strafeFollowMultiplier = i1309[5]
  i1308.xLimit = i1309[6]
  i1308.collisionCheckRangeX = i1309[7]
  i1308.collisionCheckRangeZ = i1309[8]
  i1308.collisionSize = new pc.Vec2( i1309[9], i1309[10] )
  request.r(i1309[11], i1309[12], 0, i1308, 'characterList')
  i1308.fallbackCharacterLevel = i1309[13]
  i1308.maxActiveSpawnedUnits = i1309[14]
  i1308.unitSpacing = i1309[15]
  i1308.attackMode = i1309[16]
  i1308.meleeAttackSize = new pc.Vec2( i1309[17], i1309[18] )
  i1308.rangedAttackSize = new pc.Vec2( i1309[19], i1309[20] )
  i1308.attackOriginOffset = i1309[21]
  i1308.attackInterval = i1309[22]
  i1308.attackDamage = i1309[23]
  i1308.projectileDistance = i1309[24]
  i1308.projectileDuration = i1309[25]
  i1308.projectileRotationSpeed = i1309[26]
  request.r(i1309[27], i1309[28], 0, i1308, 'weaponProjectilePrefab')
  request.r(i1309[29], i1309[30], 0, i1308, 'inputManager')
  request.r(i1309[31], i1309[32], 0, i1308, 'effectSystem')
  var i1311 = i1309[33]
  var i1310 = new (System.Collections.Generic.List$1(Bridge.ns('GamePlay.Characters.CharacterUnit')))
  for(var i = 0; i < i1311.length; i += 2) {
  request.r(i1311[i + 0], i1311[i + 1], 1, i1310, '')
  }
  i1308.characterUnits = i1310
  return i1308
}

Deserializers["Luna.Unity.DTO.UnityEngine.Scene.Scene"] = function (request, data, root) {
  var i1314 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Scene.Scene' )
  var i1315 = data
  i1314.name = i1315[0]
  i1314.index = i1315[1]
  i1314.startup = !!i1315[2]
  return i1314
}

Deserializers["GamePlay.CollisionSystems.CollisionSystem"] = function (request, data, root) {
  var i1316 = root || request.c( 'GamePlay.CollisionSystems.CollisionSystem' )
  var i1317 = data
  return i1316
}

Deserializers["GamePlay.CombatSystems.CombatSystem"] = function (request, data, root) {
  var i1318 = root || request.c( 'GamePlay.CombatSystems.CombatSystem' )
  var i1319 = data
  i1318.broadPhaseRangeX = i1319[0]
  i1318.broadPhaseRangeZ = i1319[1]
  i1318.broadPhasePadding = i1319[2]
  return i1318
}

Deserializers["GamePlay.OscillationSystems.OscillationSystem"] = function (request, data, root) {
  var i1320 = root || request.c( 'GamePlay.OscillationSystems.OscillationSystem' )
  var i1321 = data
  i1320._speed = i1321[0]
  return i1320
}

Deserializers["GamePlay.CombatSystems.EnemyProjectileSystem"] = function (request, data, root) {
  var i1322 = root || request.c( 'GamePlay.CombatSystems.EnemyProjectileSystem' )
  var i1323 = data
  request.r(i1323[0], i1323[1], 0, i1322, 'playerWheelRef')
  return i1322
}

Deserializers["GamePlay.Map.MapGenerator"] = function (request, data, root) {
  var i1324 = root || request.c( 'GamePlay.Map.MapGenerator' )
  var i1325 = data
  var i1327 = i1325[0]
  var i1326 = new (System.Collections.Generic.List$1(Bridge.ns('GamePlay.Roads.RoadSegment')))
  for(var i = 0; i < i1327.length; i += 2) {
  request.r(i1327[i + 0], i1327[i + 1], 1, i1326, '')
  }
  i1324.activeSegments = i1326
  request.r(i1325[1], i1325[2], 0, i1324, 'mapData')
  request.r(i1325[3], i1325[4], 0, i1324, 'backGroundParent')
  i1324.clearAllBackgroundChildren = !!i1325[5]
  i1324.enablePassedBackgroundCulling = !!i1325[6]
  i1324.cullCheckInterval = i1325[7]
  i1324.cullDistanceBehindWheel = i1325[8]
  i1324.cullDistanceAheadWheel = i1325[9]
  i1324.startupCullDistanceAheadWheel = i1325[10]
  i1324.cullVisibilityPadding = i1325[11]
  i1324.cullUpdateMoveThreshold = i1325[12]
  i1324.mapForwardAxis = i1325[13]
  i1324.forwardAxisPositive = !!i1325[14]
  i1324.disableWholeBackgroundChunk = !!i1325[15]
  return i1324
}

Deserializers["GamePlay.Map.MapContentGenerator"] = function (request, data, root) {
  var i1330 = root || request.c( 'GamePlay.Map.MapContentGenerator' )
  var i1331 = data
  var i1333 = i1331[0]
  var i1332 = new (System.Collections.Generic.List$1(Bridge.ns('GamePlay.Items.ItemUnit')))
  for(var i = 0; i < i1333.length; i += 2) {
  request.r(i1333[i + 0], i1333[i + 1], 1, i1332, '')
  }
  i1330.generatedObjects = i1332
  request.r(i1331[1], i1331[2], 0, i1330, 'contentData')
  request.r(i1331[3], i1331[4], 0, i1330, 'mapGenerator')
  i1330.spawnItemsPerFrame = i1331[5]
  var i1335 = i1331[6]
  var i1334 = new (System.Collections.Generic.List$1(Bridge.ns('UnityEngine.GameObject')))
  for(var i = 0; i < i1335.length; i += 2) {
  request.r(i1335[i + 0], i1335[i + 1], 1, i1334, '')
  }
  i1330.spawnablePrefabs = i1334
  i1330.laneWidth = i1331[7]
  i1330.spawnChance = i1331[8]
  i1330.minDistanceBetweenObjects = i1331[9]
  request.r(i1331[10], i1331[11], 0, i1330, 'gridPrefab')
  i1330.gridSpacingX = i1331[12]
  i1330.gridSpacingY = i1331[13]
  i1330.gridRows = i1331[14]
  return i1330
}

Deserializers["GameplayManager"] = function (request, data, root) {
  var i1340 = root || request.c( 'GameplayManager' )
  var i1341 = data
  request.r(i1341[0], i1341[1], 0, i1340, 'Turnable')
  i1340.TurnableSpawnOffset = i1341[2]
  i1340.followHorizontal = !!i1341[3]
  request.r(i1341[4], i1341[5], 0, i1340, 'gamePlayVariable')
  request.r(i1341[6], i1341[7], 0, i1340, 'playableEra')
  request.r(i1341[8], i1341[9], 0, i1340, 'playableContent')
  i1340.autoGenerateMapInEditor = !!i1341[10]
  i1340.autoGenerateContentInEditor = !!i1341[11]
  i1340.regenerateOnEraChangeOnly = !!i1341[12]
  i1340.usePrebakedMapInPlayMode = !!i1341[13]
  i1340.usePrebakedContentInPlayMode = !!i1341[14]
  i1340.activeTurnable = !!i1341[15]
  i1340.disableEndGameCameraSwitch = !!i1341[16]
  i1340.useCtaOnlyEndgameMode = !!i1341[17]
  var i1343 = i1341[18]
  var i1342 = new (System.Collections.Generic.List$1(Bridge.ns('GamePlay.Crushers.CardSpawnRequestData')))
  for(var i = 0; i < i1343.length; i += 1) {
    i1342.add(request.d('GamePlay.Crushers.CardSpawnRequestData', i1343[i + 0]));
  }
  i1340.initialCards = i1342
  i1340.winEndcardSfx = i1341[19]
  request.r(i1341[20], i1341[21], 0, i1340, 'mapGenerator')
  request.r(i1341[22], i1341[23], 0, i1340, 'contentGenerator')
  request.r(i1341[24], i1341[25], 0, i1340, 'playerArmyPrefab')
  i1340.initItemsPerFrame = i1341[26]
  i1340.spawnItemsPerFrame = i1341[27]
  i1340.waitForTapBeforeGameplay = !!i1341[28]
  i1340.autoStartIfTutorialMissing = !!i1341[29]
  i1340.showMilestoneOnWin = !!i1341[30]
  i1340.milestoneEndcardDelay = i1341[31]
  return i1340
}

Deserializers["GamePlay.Inputs.InputManager"] = function (request, data, root) {
  var i1344 = root || request.c( 'GamePlay.Inputs.InputManager' )
  var i1345 = data
  i1344.sensitivity = i1345[0]
  return i1344
}

Deserializers["PoolManager"] = function (request, data, root) {
  var i1346 = root || request.c( 'PoolManager' )
  var i1347 = data
  i1346.maxInactivePerPrefab = i1347[0]
  return i1346
}

Deserializers["GamePlay.Enemies.EnemyManager"] = function (request, data, root) {
  var i1348 = root || request.c( 'GamePlay.Enemies.EnemyManager' )
  var i1349 = data
  request.r(i1349[0], i1349[1], 0, i1348, 'enemyVariable')
  return i1348
}

Deserializers["GamePlay.Managers.ConveyorManager"] = function (request, data, root) {
  var i1350 = root || request.c( 'GamePlay.Managers.ConveyorManager' )
  var i1351 = data
  var i1353 = i1351[0]
  var i1352 = new (System.Collections.Generic.List$1(Bridge.ns('GamePlay.Managers.ConveyorManager+LaneData')))
  for(var i = 0; i < i1353.length; i += 1) {
    i1352.add(request.d('GamePlay.Managers.ConveyorManager+LaneData', i1353[i + 0]));
  }
  i1350.lanes = i1352
  i1350.beltSpeed = i1351[1]
  i1350.minSpacing = i1351[2]
  i1350.beltYOffset = i1351[3]
  i1350.jumpHeight = i1351[4]
  i1350.entryJumpDuration = i1351[5]
  i1350.exitJumpDuration = i1351[6]
  i1350.jumpForwardOffset = i1351[7]
  i1350.rotationSpeed = i1351[8]
  i1350.legacyBeltXOffset = i1351[9]
  return i1350
}

Deserializers["GamePlay.Managers.ConveyorManager+LaneData"] = function (request, data, root) {
  var i1356 = root || request.c( 'GamePlay.Managers.ConveyorManager+LaneData' )
  var i1357 = data
  i1356.laneName = i1357[0]
  i1356.beltXOffset = i1357[1]
  var i1359 = i1357[2]
  var i1358 = new (System.Collections.Generic.List$1(Bridge.ns('GamePlay.Items.CapacityIncreaseGate')))
  for(var i = 0; i < i1359.length; i += 2) {
  request.r(i1359[i + 0], i1359[i + 1], 1, i1358, '')
  }
  i1356.soldierIncreaseGates = i1358
  var i1361 = i1357[3]
  var i1360 = new (System.Collections.Generic.List$1(Bridge.ns('System.Single')))
  for(var i = 0; i < i1361.length; i += 1) {
    i1360.add(i1361[i + 0]);
  }
  i1356.gatePositions = i1360
  i1356.Count = i1357[4]
  return i1356
}

Deserializers["SoundManager"] = function (request, data, root) {
  var i1366 = root || request.c( 'SoundManager' )
  var i1367 = data
  request.r(i1367[0], i1367[1], 0, i1366, 'soundDataSO')
  var i1369 = i1367[2]
  var i1368 = new (System.Collections.Generic.List$1(Bridge.ns('UnityEngine.AudioClip')))
  for(var i = 0; i < i1369.length; i += 2) {
  request.r(i1369[i + 0], i1369[i + 1], 1, i1368, '')
  }
  i1366.backgroundMusics = i1368
  request.r(i1367[3], i1367[4], 0, i1366, 'audioMixer')
  request.r(i1367[5], i1367[6], 0, i1366, 'bgMusicSource')
  request.r(i1367[7], i1367[8], 0, i1366, 'fxMusicSource')
  request.r(i1367[9], i1367[10], 0, i1366, 'fallbackAudioAnchor')
  var i1371 = i1367[11]
  var i1370 = []
  for(var i = 0; i < i1371.length; i += 1) {
    i1370.push( i1371[i + 0] );
  }
  i1366.prewarmSfxClips = i1370
  return i1366
}

Deserializers["Luna.Unity.DTO.UnityEngine.Components.Light"] = function (request, data, root) {
  var i1376 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Components.Light' )
  var i1377 = data
  i1376.type = i1377[0]
  i1376.color = new pc.Color(i1377[1], i1377[2], i1377[3], i1377[4])
  i1376.cullingMask = i1377[5]
  i1376.intensity = i1377[6]
  i1376.range = i1377[7]
  i1376.spotAngle = i1377[8]
  i1376.shadows = i1377[9]
  i1376.shadowNormalBias = i1377[10]
  i1376.shadowBias = i1377[11]
  i1376.shadowStrength = i1377[12]
  i1376.shadowResolution = i1377[13]
  i1376.lightmapBakeType = i1377[14]
  i1376.renderMode = i1377[15]
  request.r(i1377[16], i1377[17], 0, i1376, 'cookie')
  i1376.cookieSize = i1377[18]
  i1376.shadowNearPlane = i1377[19]
  i1376.occlusionMaskChannel = i1377[20]
  i1376.isBaked = !!i1377[21]
  i1376.mixedLightingMode = i1377[22]
  i1376.enabled = !!i1377[23]
  return i1376
}

Deserializers["CameraManager"] = function (request, data, root) {
  var i1378 = root || request.c( 'CameraManager' )
  var i1379 = data
  i1378.OnCameraStateChanged = request.d('UnityEngine.Events.UnityEvent`1[[CameraFollow+CameraStateName, Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null]]', i1379[0], i1378.OnCameraStateChanged)
  i1378.OnTrackPreviewComplete = request.d('UnityEngine.Events.UnityEvent', i1379[1], i1378.OnTrackPreviewComplete)
  request.r(i1379[2], i1379[3], 0, i1378, 'cameraFollow')
  i1378.autoTransitionAfterPreview = !!i1379[4]
  i1378.stateAfterTrackPreview = i1379[5]
  return i1378
}

Deserializers["UnityEngine.Events.UnityEvent`1[[CameraFollow+CameraStateName, Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null]]"] = function (request, data, root) {
  var i1380 = root || new (UnityEngine.Events.UnityEvent$1( Bridge.ns( 'CameraStateName' ) ))
  var i1381 = data
  i1380.m_PersistentCalls = request.d('UnityEngine.Events.PersistentCallGroup', i1381[0], i1380.m_PersistentCalls)
  return i1380
}

Deserializers["CameraFollow"] = function (request, data, root) {
  var i1382 = root || request.c( 'CameraFollow' )
  var i1383 = data
  request.r(i1383[0], i1383[1], 0, i1382, 'mainCamera')
  i1382.transitionMode = i1383[2]
  i1382.transitionDuration = i1383[3]
  var i1385 = i1383[4]
  var i1384 = new (System.Collections.Generic.List$1(Bridge.ns('CameraState')))
  for(var i = 0; i < i1385.length; i += 2) {
  request.r(i1385[i + 0], i1385[i + 1], 1, i1384, '')
  }
  i1382.cameraStates = i1384
  i1382.defaultStateName = i1383[5]
  request.r(i1383[6], i1383[7], 0, i1382, 'currentState')
  i1382.capacityBarPlaneY = i1383[8]
  request.r(i1383[9], i1383[10], 0, i1382, 'trackPreviewStartPoint')
  request.r(i1383[11], i1383[12], 0, i1382, 'trackPreviewEndPoint')
  i1382.showCameraPath = !!i1383[13]
  i1382.showAllCameraPaths = !!i1383[14]
  return i1382
}

Deserializers["Luna.Unity.DTO.UnityEngine.Components.Camera"] = function (request, data, root) {
  var i1388 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Components.Camera' )
  var i1389 = data
  i1388.aspect = i1389[0]
  i1388.orthographic = !!i1389[1]
  i1388.orthographicSize = i1389[2]
  i1388.backgroundColor = new pc.Color(i1389[3], i1389[4], i1389[5], i1389[6])
  i1388.nearClipPlane = i1389[7]
  i1388.farClipPlane = i1389[8]
  i1388.fieldOfView = i1389[9]
  i1388.depth = i1389[10]
  i1388.clearFlags = i1389[11]
  i1388.cullingMask = i1389[12]
  i1388.rect = i1389[13]
  request.r(i1389[14], i1389[15], 0, i1388, 'targetTexture')
  i1388.usePhysicalProperties = !!i1389[16]
  i1388.focalLength = i1389[17]
  i1388.sensorSize = new pc.Vec2( i1389[18], i1389[19] )
  i1388.lensShift = new pc.Vec2( i1389[20], i1389[21] )
  i1388.gateFit = i1389[22]
  i1388.commandBufferCount = i1389[23]
  i1388.cameraType = i1389[24]
  i1388.enabled = !!i1389[25]
  return i1388
}

Deserializers["UnityEngine.UI.GraphicRaycaster"] = function (request, data, root) {
  var i1390 = root || request.c( 'UnityEngine.UI.GraphicRaycaster' )
  var i1391 = data
  i1390.m_IgnoreReversedGraphics = !!i1391[0]
  i1390.m_BlockingObjects = i1391[1]
  i1390.m_BlockingMask = UnityEngine.LayerMask.FromIntegerValue( i1391[2] )
  return i1390
}

Deserializers["LunaUIManager"] = function (request, data, root) {
  var i1392 = root || request.c( 'LunaUIManager' )
  var i1393 = data
  request.r(i1393[0], i1393[1], 0, i1392, 'tutorialLayer')
  request.r(i1393[2], i1393[3], 0, i1392, 'tutorialHand')
  request.r(i1393[4], i1393[5], 0, i1392, 'tutorialHandTrack')
  request.r(i1393[6], i1393[7], 0, i1392, 'tutorialTMPText')
  request.r(i1393[8], i1393[9], 0, i1392, 'tutorialTextLegacy')
  i1392.handMoveDistance = i1393[10]
  i1392.handMoveDuration = i1393[11]
  i1392.handOffset = new pc.Vec2( i1393[12], i1393[13] )
  i1392.textScaleUp = i1393[14]
  i1392.textScaleDuration = i1393[15]
  request.r(i1393[16], i1393[17], 0, i1392, 'endcardRoot')
  request.r(i1393[18], i1393[19], 0, i1392, 'endcardSingle')
  i1392.endcardDelay = i1393[20]
  i1392.endcardFadeDuration = i1393[21]
  request.r(i1393[22], i1393[23], 0, i1392, 'endcardCanvasGroup')
  var i1395 = i1393[24]
  var i1394 = new (System.Collections.Generic.List$1(Bridge.ns('UnityEngine.UI.Button')))
  for(var i = 0; i < i1395.length; i += 2) {
  request.r(i1395[i + 0], i1395[i + 1], 1, i1394, '')
  }
  i1392.ctaButtons = i1394
  i1392.buttonPulseScale = i1393[25]
  i1392.buttonPulseDuration = i1393[26]
  i1392.ctaOnlyPulseScale = i1393[27]
  i1392.ctaOnlyStartScale = i1393[28]
  i1392.ctaImpactStartScale = i1393[29]
  i1392.ctaImpactStartAngle = i1393[30]
  i1392.ctaImpactDuration = i1393[31]
  i1392.pauseOnTutorial = !!i1393[32]
  i1392.pauseOnEndcard = !!i1393[33]
  i1392.pauseTimeScaleOnEndcard = !!i1393[34]
  i1392.autoOpenStoreOnEndcard = !!i1393[35]
  return i1392
}

Deserializers["GoldAmountText"] = function (request, data, root) {
  var i1398 = root || request.c( 'GoldAmountText' )
  var i1399 = data
  request.r(i1399[0], i1399[1], 0, i1398, 'goldText')
  i1398.format = i1399[2]
  i1398.useThousandsSeparator = !!i1399[3]
  i1398.currencyKind = i1399[4]
  return i1398
}

Deserializers["Luna.Unity.DTO.UnityEngine.Components.CanvasGroup"] = function (request, data, root) {
  var i1400 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Components.CanvasGroup' )
  var i1401 = data
  i1400.m_Alpha = i1401[0]
  i1400.m_Interactable = !!i1401[1]
  i1400.m_BlocksRaycasts = !!i1401[2]
  i1400.m_IgnoreParentGroups = !!i1401[3]
  i1400.enabled = !!i1401[4]
  return i1400
}

Deserializers["WeaponCraft.WeaponCraftVisualSystem"] = function (request, data, root) {
  var i1402 = root || request.c( 'WeaponCraft.WeaponCraftVisualSystem' )
  var i1403 = data
  var i1405 = i1403[0]
  var i1404 = new (System.Collections.Generic.List$1(Bridge.ns('UnityEngine.RectTransform')))
  for(var i = 0; i < i1405.length; i += 2) {
  request.r(i1405[i + 0], i1405[i + 1], 1, i1404, '')
  }
  i1402.slots = i1404
  request.r(i1403[1], i1403[2], 0, i1402, 'itemRoot')
  return i1402
}

Deserializers["WeaponCraft.WeaponCraftSystem"] = function (request, data, root) {
  var i1408 = root || request.c( 'WeaponCraft.WeaponCraftSystem' )
  var i1409 = data
  request.r(i1409[0], i1409[1], 0, i1408, 'config')
  request.r(i1409[2], i1409[3], 0, i1408, 'visualSystem')
  return i1408
}

Deserializers["UIParticle"] = function (request, data, root) {
  var i1410 = root || request.c( 'UIParticle' )
  var i1411 = data
  return i1410
}

Deserializers["UnityEngine.UI.Button"] = function (request, data, root) {
  var i1412 = root || request.c( 'UnityEngine.UI.Button' )
  var i1413 = data
  i1412.m_OnClick = request.d('UnityEngine.UI.Button+ButtonClickedEvent', i1413[0], i1412.m_OnClick)
  i1412.m_Navigation = request.d('UnityEngine.UI.Navigation', i1413[1], i1412.m_Navigation)
  i1412.m_Transition = i1413[2]
  i1412.m_Colors = request.d('UnityEngine.UI.ColorBlock', i1413[3], i1412.m_Colors)
  i1412.m_SpriteState = request.d('UnityEngine.UI.SpriteState', i1413[4], i1412.m_SpriteState)
  i1412.m_AnimationTriggers = request.d('UnityEngine.UI.AnimationTriggers', i1413[5], i1412.m_AnimationTriggers)
  i1412.m_Interactable = !!i1413[6]
  request.r(i1413[7], i1413[8], 0, i1412, 'm_TargetGraphic')
  return i1412
}

Deserializers["UnityEngine.UI.Button+ButtonClickedEvent"] = function (request, data, root) {
  var i1414 = root || request.c( 'UnityEngine.UI.Button+ButtonClickedEvent' )
  var i1415 = data
  i1414.m_PersistentCalls = request.d('UnityEngine.Events.PersistentCallGroup', i1415[0], i1414.m_PersistentCalls)
  return i1414
}

Deserializers["UnityEngine.UI.Text"] = function (request, data, root) {
  var i1416 = root || request.c( 'UnityEngine.UI.Text' )
  var i1417 = data
  i1416.m_FontData = request.d('UnityEngine.UI.FontData', i1417[0], i1416.m_FontData)
  i1416.m_Text = i1417[1]
  request.r(i1417[2], i1417[3], 0, i1416, 'm_Material')
  i1416.m_Maskable = !!i1417[4]
  i1416.m_Color = new pc.Color(i1417[5], i1417[6], i1417[7], i1417[8])
  i1416.m_RaycastTarget = !!i1417[9]
  i1416.m_RaycastPadding = new pc.Vec4( i1417[10], i1417[11], i1417[12], i1417[13] )
  return i1416
}

Deserializers["UnityEngine.UI.FontData"] = function (request, data, root) {
  var i1418 = root || request.c( 'UnityEngine.UI.FontData' )
  var i1419 = data
  request.r(i1419[0], i1419[1], 0, i1418, 'm_Font')
  i1418.m_FontSize = i1419[2]
  i1418.m_FontStyle = i1419[3]
  i1418.m_BestFit = !!i1419[4]
  i1418.m_MinSize = i1419[5]
  i1418.m_MaxSize = i1419[6]
  i1418.m_Alignment = i1419[7]
  i1418.m_AlignByGeometry = !!i1419[8]
  i1418.m_RichText = !!i1419[9]
  i1418.m_HorizontalOverflow = i1419[10]
  i1418.m_VerticalOverflow = i1419[11]
  i1418.m_LineSpacing = i1419[12]
  return i1418
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.RenderSettings"] = function (request, data, root) {
  var i1420 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.RenderSettings' )
  var i1421 = data
  i1420.ambientIntensity = i1421[0]
  i1420.reflectionIntensity = i1421[1]
  i1420.ambientMode = i1421[2]
  i1420.ambientLight = new pc.Color(i1421[3], i1421[4], i1421[5], i1421[6])
  i1420.ambientSkyColor = new pc.Color(i1421[7], i1421[8], i1421[9], i1421[10])
  i1420.ambientGroundColor = new pc.Color(i1421[11], i1421[12], i1421[13], i1421[14])
  i1420.ambientEquatorColor = new pc.Color(i1421[15], i1421[16], i1421[17], i1421[18])
  i1420.fogColor = new pc.Color(i1421[19], i1421[20], i1421[21], i1421[22])
  i1420.fogEndDistance = i1421[23]
  i1420.fogStartDistance = i1421[24]
  i1420.fogDensity = i1421[25]
  i1420.fog = !!i1421[26]
  request.r(i1421[27], i1421[28], 0, i1420, 'skybox')
  i1420.fogMode = i1421[29]
  var i1423 = i1421[30]
  var i1422 = []
  for(var i = 0; i < i1423.length; i += 1) {
    i1422.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.RenderSettings+Lightmap', i1423[i + 0]) );
  }
  i1420.lightmaps = i1422
  i1420.lightProbes = request.d('Luna.Unity.DTO.UnityEngine.Assets.RenderSettings+LightProbes', i1421[31], i1420.lightProbes)
  i1420.lightmapsMode = i1421[32]
  i1420.mixedBakeMode = i1421[33]
  i1420.environmentLightingMode = i1421[34]
  i1420.ambientProbe = new pc.SphericalHarmonicsL2(i1421[35])
  request.r(i1421[36], i1421[37], 0, i1420, 'customReflection')
  request.r(i1421[38], i1421[39], 0, i1420, 'defaultReflection')
  i1420.defaultReflectionMode = i1421[40]
  i1420.defaultReflectionResolution = i1421[41]
  i1420.sunLightObjectId = i1421[42]
  i1420.pixelLightCount = i1421[43]
  i1420.defaultReflectionHDR = !!i1421[44]
  i1420.hasLightDataAsset = !!i1421[45]
  i1420.hasManualGenerate = !!i1421[46]
  return i1420
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.RenderSettings+Lightmap"] = function (request, data, root) {
  var i1426 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.RenderSettings+Lightmap' )
  var i1427 = data
  request.r(i1427[0], i1427[1], 0, i1426, 'lightmapColor')
  request.r(i1427[2], i1427[3], 0, i1426, 'lightmapDirection')
  request.r(i1427[4], i1427[5], 0, i1426, 'shadowMask')
  return i1426
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.RenderSettings+LightProbes"] = function (request, data, root) {
  var i1428 = root || new UnityEngine.LightProbes()
  var i1429 = data
  return i1428
}

Deserializers["UICapacityBar"] = function (request, data, root) {
  var i1436 = root || request.c( 'UICapacityBar' )
  var i1437 = data
  request.r(i1437[0], i1437[1], 0, i1436, 'canvas')
  request.r(i1437[2], i1437[3], 0, i1436, 'capacityBarTransform')
  request.r(i1437[4], i1437[5], 0, i1436, 'slider')
  request.r(i1437[6], i1437[7], 0, i1436, 'currentLevel')
  request.r(i1437[8], i1437[9], 0, i1436, 'nextLevel')
  request.r(i1437[10], i1437[11], 0, i1436, 'vfxSprite')
  i1436.vfxSpriteResourcesPath = i1437[12]
  i1436.vfxSpriteColor = new pc.Color(i1437[13], i1437[14], i1437[15], i1437[16])
  i1436.vfxSpriteScaleRange = new pc.Vec2( i1437[17], i1437[18] )
  i1436.vfxSpriteScaleUp = i1437[19]
  i1436.xOffsetRange = new pc.Vec2( i1437[20], i1437[21] )
  i1436.yOffsetRange = new pc.Vec2( i1437[22], i1437[23] )
  i1436.vfxLifetime = i1437[24]
  i1436.smoothDuration = i1437[25]
  i1436.maxVFXCount = i1437[26]
  i1436.maxVFXPerBurst = i1437[27]
  i1436.vfxBatchWindow = i1437[28]
  i1436.enableVfx = !!i1437[29]
  i1436.levelUpSfx = i1437[30]
  return i1436
}

Deserializers["ImageSlider"] = function (request, data, root) {
  var i1438 = root || request.c( 'ImageSlider' )
  var i1439 = data
  i1438._progress = i1439[0]
  request.r(i1439[1], i1439[2], 0, i1438, 'filterImg')
  return i1438
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Shader"] = function (request, data, root) {
  var i1440 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Shader' )
  var i1441 = data
  var i1443 = i1441[0]
  var i1442 = new (System.Collections.Generic.List$1(Bridge.ns('Luna.Unity.DTO.UnityEngine.Assets.Shader+ShaderCompilationError')))
  for(var i = 0; i < i1443.length; i += 1) {
    i1442.add(request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+ShaderCompilationError', i1443[i + 0]));
  }
  i1440.ShaderCompilationErrors = i1442
  i1440.name = i1441[1]
  i1440.guid = i1441[2]
  var i1445 = i1441[3]
  var i1444 = []
  for(var i = 0; i < i1445.length; i += 1) {
    i1444.push( i1445[i + 0] );
  }
  i1440.shaderDefinedKeywords = i1444
  var i1447 = i1441[4]
  var i1446 = []
  for(var i = 0; i < i1447.length; i += 1) {
    i1446.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass', i1447[i + 0]) );
  }
  i1440.passes = i1446
  var i1449 = i1441[5]
  var i1448 = []
  for(var i = 0; i < i1449.length; i += 1) {
    i1448.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+UsePass', i1449[i + 0]) );
  }
  i1440.usePasses = i1448
  var i1451 = i1441[6]
  var i1450 = []
  for(var i = 0; i < i1451.length; i += 1) {
    i1450.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+DefaultParameterValue', i1451[i + 0]) );
  }
  i1440.defaultParameterValues = i1450
  request.r(i1441[7], i1441[8], 0, i1440, 'unityFallbackShader')
  i1440.readDepth = !!i1441[9]
  i1440.hasDepthOnlyPass = !!i1441[10]
  i1440.isCreatedByShaderGraph = !!i1441[11]
  i1440.disableBatching = !!i1441[12]
  i1440.compiled = !!i1441[13]
  return i1440
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Shader+ShaderCompilationError"] = function (request, data, root) {
  var i1454 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Shader+ShaderCompilationError' )
  var i1455 = data
  i1454.shaderName = i1455[0]
  i1454.errorMessage = i1455[1]
  return i1454
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass"] = function (request, data, root) {
  var i1458 = root || new pc.UnityShaderPass()
  var i1459 = data
  i1458.id = i1459[0]
  i1458.subShaderIndex = i1459[1]
  i1458.name = i1459[2]
  i1458.passType = i1459[3]
  i1458.grabPassTextureName = i1459[4]
  i1458.usePass = !!i1459[5]
  i1458.zTest = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Value', i1459[6], i1458.zTest)
  i1458.zWrite = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Value', i1459[7], i1458.zWrite)
  i1458.culling = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Value', i1459[8], i1458.culling)
  i1458.blending = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Blending', i1459[9], i1458.blending)
  i1458.alphaBlending = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Blending', i1459[10], i1458.alphaBlending)
  i1458.colorWriteMask = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Value', i1459[11], i1458.colorWriteMask)
  i1458.offsetUnits = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Value', i1459[12], i1458.offsetUnits)
  i1458.offsetFactor = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Value', i1459[13], i1458.offsetFactor)
  i1458.stencilRef = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Value', i1459[14], i1458.stencilRef)
  i1458.stencilReadMask = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Value', i1459[15], i1458.stencilReadMask)
  i1458.stencilWriteMask = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Value', i1459[16], i1458.stencilWriteMask)
  i1458.stencilOp = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+StencilOp', i1459[17], i1458.stencilOp)
  i1458.stencilOpFront = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+StencilOp', i1459[18], i1458.stencilOpFront)
  i1458.stencilOpBack = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+StencilOp', i1459[19], i1458.stencilOpBack)
  var i1461 = i1459[20]
  var i1460 = []
  for(var i = 0; i < i1461.length; i += 1) {
    i1460.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Tag', i1461[i + 0]) );
  }
  i1458.tags = i1460
  var i1463 = i1459[21]
  var i1462 = []
  for(var i = 0; i < i1463.length; i += 1) {
    i1462.push( i1463[i + 0] );
  }
  i1458.passDefinedKeywords = i1462
  var i1465 = i1459[22]
  var i1464 = []
  for(var i = 0; i < i1465.length; i += 1) {
    i1464.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+KeywordGroup', i1465[i + 0]) );
  }
  i1458.passDefinedKeywordGroups = i1464
  var i1467 = i1459[23]
  var i1466 = []
  for(var i = 0; i < i1467.length; i += 1) {
    i1466.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Variant', i1467[i + 0]) );
  }
  i1458.variants = i1466
  var i1469 = i1459[24]
  var i1468 = []
  for(var i = 0; i < i1469.length; i += 1) {
    i1468.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Variant', i1469[i + 0]) );
  }
  i1458.excludedVariants = i1468
  i1458.hasDepthReader = !!i1459[25]
  return i1458
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Value"] = function (request, data, root) {
  var i1470 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Value' )
  var i1471 = data
  i1470.val = i1471[0]
  i1470.name = i1471[1]
  return i1470
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Blending"] = function (request, data, root) {
  var i1472 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Blending' )
  var i1473 = data
  i1472.src = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Value', i1473[0], i1472.src)
  i1472.dst = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Value', i1473[1], i1472.dst)
  i1472.op = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Value', i1473[2], i1472.op)
  return i1472
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+StencilOp"] = function (request, data, root) {
  var i1474 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+StencilOp' )
  var i1475 = data
  i1474.pass = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Value', i1475[0], i1474.pass)
  i1474.fail = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Value', i1475[1], i1474.fail)
  i1474.zFail = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Value', i1475[2], i1474.zFail)
  i1474.comp = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Value', i1475[3], i1474.comp)
  return i1474
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Tag"] = function (request, data, root) {
  var i1478 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Tag' )
  var i1479 = data
  i1478.name = i1479[0]
  i1478.value = i1479[1]
  return i1478
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+KeywordGroup"] = function (request, data, root) {
  var i1482 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+KeywordGroup' )
  var i1483 = data
  var i1485 = i1483[0]
  var i1484 = []
  for(var i = 0; i < i1485.length; i += 1) {
    i1484.push( i1485[i + 0] );
  }
  i1482.keywords = i1484
  i1482.hasDiscard = !!i1483[1]
  return i1482
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Variant"] = function (request, data, root) {
  var i1488 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Variant' )
  var i1489 = data
  i1488.passId = i1489[0]
  i1488.subShaderIndex = i1489[1]
  var i1491 = i1489[2]
  var i1490 = []
  for(var i = 0; i < i1491.length; i += 1) {
    i1490.push( i1491[i + 0] );
  }
  i1488.keywords = i1490
  i1488.vertexProgram = i1489[3]
  i1488.fragmentProgram = i1489[4]
  i1488.exportedForWebGl2 = !!i1489[5]
  i1488.readDepth = !!i1489[6]
  return i1488
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Shader+UsePass"] = function (request, data, root) {
  var i1494 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Shader+UsePass' )
  var i1495 = data
  request.r(i1495[0], i1495[1], 0, i1494, 'shader')
  i1494.pass = i1495[2]
  return i1494
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Shader+DefaultParameterValue"] = function (request, data, root) {
  var i1498 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Shader+DefaultParameterValue' )
  var i1499 = data
  i1498.name = i1499[0]
  i1498.type = i1499[1]
  i1498.value = new pc.Vec4( i1499[2], i1499[3], i1499[4], i1499[5] )
  i1498.textureValue = i1499[6]
  i1498.shaderPropertyFlag = i1499[7]
  return i1498
}

Deserializers["Luna.Unity.DTO.UnityEngine.Textures.Sprite"] = function (request, data, root) {
  var i1500 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Textures.Sprite' )
  var i1501 = data
  i1500.name = i1501[0]
  request.r(i1501[1], i1501[2], 0, i1500, 'texture')
  i1500.aabb = i1501[3]
  i1500.vertices = i1501[4]
  i1500.triangles = i1501[5]
  i1500.textureRect = UnityEngine.Rect.MinMaxRect(i1501[6], i1501[7], i1501[8], i1501[9])
  i1500.packedRect = UnityEngine.Rect.MinMaxRect(i1501[10], i1501[11], i1501[12], i1501[13])
  i1500.border = new pc.Vec4( i1501[14], i1501[15], i1501[16], i1501[17] )
  i1500.transparency = i1501[18]
  i1500.bounds = i1501[19]
  i1500.pixelsPerUnit = i1501[20]
  i1500.textureWidth = i1501[21]
  i1500.textureHeight = i1501[22]
  i1500.nativeSize = new pc.Vec2( i1501[23], i1501[24] )
  i1500.pivot = new pc.Vec2( i1501[25], i1501[26] )
  i1500.textureRectOffset = new pc.Vec2( i1501[27], i1501[28] )
  return i1500
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.AudioClip"] = function (request, data, root) {
  var i1502 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.AudioClip' )
  var i1503 = data
  i1502.name = i1503[0]
  return i1502
}

Deserializers["Luna.Unity.DTO.UnityEngine.Animation.Data.AnimationClip"] = function (request, data, root) {
  var i1504 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Animation.Data.AnimationClip' )
  var i1505 = data
  i1504.name = i1505[0]
  i1504.wrapMode = i1505[1]
  i1504.isLooping = !!i1505[2]
  i1504.length = i1505[3]
  var i1507 = i1505[4]
  var i1506 = []
  for(var i = 0; i < i1507.length; i += 1) {
    i1506.push( request.d('Luna.Unity.DTO.UnityEngine.Animation.Data.AnimationCurve', i1507[i + 0]) );
  }
  i1504.curves = i1506
  var i1509 = i1505[5]
  var i1508 = []
  for(var i = 0; i < i1509.length; i += 1) {
    i1508.push( request.d('Luna.Unity.DTO.UnityEngine.Animation.Data.AnimationEvent', i1509[i + 0]) );
  }
  i1504.events = i1508
  i1504.halfPrecision = !!i1505[6]
  i1504._frameRate = i1505[7]
  i1504.localBounds = request.d('Luna.Unity.DTO.UnityEngine.Animation.Data.Bounds', i1505[8], i1504.localBounds)
  i1504.hasMuscleCurves = !!i1505[9]
  var i1511 = i1505[10]
  var i1510 = []
  for(var i = 0; i < i1511.length; i += 1) {
    i1510.push( i1511[i + 0] );
  }
  i1504.clipMuscleConstant = i1510
  i1504.clipBindingConstant = request.d('Luna.Unity.DTO.UnityEngine.Animation.Data.AnimationClip+AnimationClipBindingConstant', i1505[11], i1504.clipBindingConstant)
  return i1504
}

Deserializers["Luna.Unity.DTO.UnityEngine.Animation.Data.AnimationCurve"] = function (request, data, root) {
  var i1514 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Animation.Data.AnimationCurve' )
  var i1515 = data
  i1514.path = i1515[0]
  i1514.hash = i1515[1]
  i1514.componentType = i1515[2]
  i1514.property = i1515[3]
  i1514.keys = i1515[4]
  var i1517 = i1515[5]
  var i1516 = []
  for(var i = 0; i < i1517.length; i += 1) {
    i1516.push( request.d('Luna.Unity.DTO.UnityEngine.Animation.Data.AnimationCurve+ObjectReferenceKey', i1517[i + 0]) );
  }
  i1514.objectReferenceKeys = i1516
  return i1514
}

Deserializers["Luna.Unity.DTO.UnityEngine.Animation.Data.AnimationCurve+ObjectReferenceKey"] = function (request, data, root) {
  var i1520 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Animation.Data.AnimationCurve+ObjectReferenceKey' )
  var i1521 = data
  i1520.time = i1521[0]
  request.r(i1521[1], i1521[2], 0, i1520, 'value')
  return i1520
}

Deserializers["Luna.Unity.DTO.UnityEngine.Animation.Data.AnimationEvent"] = function (request, data, root) {
  var i1524 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Animation.Data.AnimationEvent' )
  var i1525 = data
  i1524.functionName = i1525[0]
  i1524.floatParameter = i1525[1]
  i1524.intParameter = i1525[2]
  i1524.stringParameter = i1525[3]
  request.r(i1525[4], i1525[5], 0, i1524, 'objectReferenceParameter')
  i1524.time = i1525[6]
  return i1524
}

Deserializers["Luna.Unity.DTO.UnityEngine.Animation.Data.Bounds"] = function (request, data, root) {
  var i1526 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Animation.Data.Bounds' )
  var i1527 = data
  i1526.center = new pc.Vec3( i1527[0], i1527[1], i1527[2] )
  i1526.extends = new pc.Vec3( i1527[3], i1527[4], i1527[5] )
  return i1526
}

Deserializers["Luna.Unity.DTO.UnityEngine.Animation.Data.AnimationClip+AnimationClipBindingConstant"] = function (request, data, root) {
  var i1530 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Animation.Data.AnimationClip+AnimationClipBindingConstant' )
  var i1531 = data
  var i1533 = i1531[0]
  var i1532 = []
  for(var i = 0; i < i1533.length; i += 1) {
    i1532.push( i1533[i + 0] );
  }
  i1530.genericBindings = i1532
  var i1535 = i1531[1]
  var i1534 = []
  for(var i = 0; i < i1535.length; i += 1) {
    i1534.push( i1535[i + 0] );
  }
  i1530.pptrCurveMapping = i1534
  return i1530
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Font"] = function (request, data, root) {
  var i1536 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Font' )
  var i1537 = data
  i1536.name = i1537[0]
  i1536.ascent = i1537[1]
  i1536.originalLineHeight = i1537[2]
  i1536.fontSize = i1537[3]
  var i1539 = i1537[4]
  var i1538 = []
  for(var i = 0; i < i1539.length; i += 1) {
    i1538.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.Font+CharacterInfo', i1539[i + 0]) );
  }
  i1536.characterInfo = i1538
  request.r(i1537[5], i1537[6], 0, i1536, 'texture')
  i1536.originalFontSize = i1537[7]
  return i1536
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Font+CharacterInfo"] = function (request, data, root) {
  var i1542 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Font+CharacterInfo' )
  var i1543 = data
  i1542.index = i1543[0]
  i1542.advance = i1543[1]
  i1542.bearing = i1543[2]
  i1542.glyphWidth = i1543[3]
  i1542.glyphHeight = i1543[4]
  i1542.minX = i1543[5]
  i1542.maxX = i1543[6]
  i1542.minY = i1543[7]
  i1542.maxY = i1543[8]
  i1542.uvBottomLeftX = i1543[9]
  i1542.uvBottomLeftY = i1543[10]
  i1542.uvBottomRightX = i1543[11]
  i1542.uvBottomRightY = i1543[12]
  i1542.uvTopLeftX = i1543[13]
  i1542.uvTopLeftY = i1543[14]
  i1542.uvTopRightX = i1543[15]
  i1542.uvTopRightY = i1543[16]
  return i1542
}

Deserializers["Luna.Unity.DTO.UnityEngine.Animation.Mecanim.AnimatorController"] = function (request, data, root) {
  var i1544 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Animation.Mecanim.AnimatorController' )
  var i1545 = data
  i1544.name = i1545[0]
  var i1547 = i1545[1]
  var i1546 = []
  for(var i = 0; i < i1547.length; i += 1) {
    i1546.push( request.d('Luna.Unity.DTO.UnityEngine.Animation.Mecanim.AnimatorControllerLayer', i1547[i + 0]) );
  }
  i1544.layers = i1546
  var i1549 = i1545[2]
  var i1548 = []
  for(var i = 0; i < i1549.length; i += 1) {
    i1548.push( request.d('Luna.Unity.DTO.UnityEngine.Animation.Mecanim.AnimatorControllerParameter', i1549[i + 0]) );
  }
  i1544.parameters = i1548
  i1544.animationClips = i1545[3]
  i1544.avatarUnsupported = i1545[4]
  return i1544
}

Deserializers["Luna.Unity.DTO.UnityEngine.Animation.Mecanim.AnimatorControllerLayer"] = function (request, data, root) {
  var i1552 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Animation.Mecanim.AnimatorControllerLayer' )
  var i1553 = data
  i1552.name = i1553[0]
  i1552.defaultWeight = i1553[1]
  i1552.blendingMode = i1553[2]
  i1552.avatarMask = i1553[3]
  i1552.syncedLayerIndex = i1553[4]
  i1552.syncedLayerAffectsTiming = !!i1553[5]
  i1552.syncedLayers = i1553[6]
  i1552.stateMachine = request.d('Luna.Unity.DTO.UnityEngine.Animation.Mecanim.AnimatorStateMachine', i1553[7], i1552.stateMachine)
  return i1552
}

Deserializers["Luna.Unity.DTO.UnityEngine.Animation.Mecanim.AnimatorStateMachine"] = function (request, data, root) {
  var i1554 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Animation.Mecanim.AnimatorStateMachine' )
  var i1555 = data
  i1554.id = i1555[0]
  i1554.name = i1555[1]
  i1554.path = i1555[2]
  var i1557 = i1555[3]
  var i1556 = []
  for(var i = 0; i < i1557.length; i += 1) {
    i1556.push( request.d('Luna.Unity.DTO.UnityEngine.Animation.Mecanim.AnimatorState', i1557[i + 0]) );
  }
  i1554.states = i1556
  var i1559 = i1555[4]
  var i1558 = []
  for(var i = 0; i < i1559.length; i += 1) {
    i1558.push( request.d('Luna.Unity.DTO.UnityEngine.Animation.Mecanim.AnimatorStateMachine', i1559[i + 0]) );
  }
  i1554.machines = i1558
  var i1561 = i1555[5]
  var i1560 = []
  for(var i = 0; i < i1561.length; i += 1) {
    i1560.push( request.d('Luna.Unity.DTO.UnityEngine.Animation.Mecanim.AnimatorTransition', i1561[i + 0]) );
  }
  i1554.entryStateTransitions = i1560
  var i1563 = i1555[6]
  var i1562 = []
  for(var i = 0; i < i1563.length; i += 1) {
    i1562.push( request.d('Luna.Unity.DTO.UnityEngine.Animation.Mecanim.AnimatorTransition', i1563[i + 0]) );
  }
  i1554.exitStateTransitions = i1562
  var i1565 = i1555[7]
  var i1564 = []
  for(var i = 0; i < i1565.length; i += 1) {
    i1564.push( request.d('Luna.Unity.DTO.UnityEngine.Animation.Mecanim.AnimatorStateTransition', i1565[i + 0]) );
  }
  i1554.anyStateTransitions = i1564
  i1554.defaultStateId = i1555[8]
  return i1554
}

Deserializers["Luna.Unity.DTO.UnityEngine.Animation.Mecanim.AnimatorState"] = function (request, data, root) {
  var i1568 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Animation.Mecanim.AnimatorState' )
  var i1569 = data
  i1568.id = i1569[0]
  i1568.name = i1569[1]
  i1568.cycleOffset = i1569[2]
  i1568.cycleOffsetParameter = i1569[3]
  i1568.cycleOffsetParameterActive = !!i1569[4]
  i1568.mirror = !!i1569[5]
  i1568.mirrorParameter = i1569[6]
  i1568.mirrorParameterActive = !!i1569[7]
  i1568.motionId = i1569[8]
  i1568.nameHash = i1569[9]
  i1568.fullPathHash = i1569[10]
  i1568.speed = i1569[11]
  i1568.speedParameter = i1569[12]
  i1568.speedParameterActive = !!i1569[13]
  i1568.tag = i1569[14]
  i1568.tagHash = i1569[15]
  i1568.writeDefaultValues = !!i1569[16]
  var i1571 = i1569[17]
  var i1570 = []
  for(var i = 0; i < i1571.length; i += 2) {
  request.r(i1571[i + 0], i1571[i + 1], 2, i1570, '')
  }
  i1568.behaviours = i1570
  var i1573 = i1569[18]
  var i1572 = []
  for(var i = 0; i < i1573.length; i += 1) {
    i1572.push( request.d('Luna.Unity.DTO.UnityEngine.Animation.Mecanim.AnimatorStateTransition', i1573[i + 0]) );
  }
  i1568.transitions = i1572
  return i1568
}

Deserializers["Luna.Unity.DTO.UnityEngine.Animation.Mecanim.AnimatorStateTransition"] = function (request, data, root) {
  var i1578 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Animation.Mecanim.AnimatorStateTransition' )
  var i1579 = data
  i1578.fullPath = i1579[0]
  i1578.canTransitionToSelf = !!i1579[1]
  i1578.duration = i1579[2]
  i1578.exitTime = i1579[3]
  i1578.hasExitTime = !!i1579[4]
  i1578.hasFixedDuration = !!i1579[5]
  i1578.interruptionSource = i1579[6]
  i1578.offset = i1579[7]
  i1578.orderedInterruption = !!i1579[8]
  i1578.destinationStateId = i1579[9]
  i1578.isExit = !!i1579[10]
  i1578.mute = !!i1579[11]
  i1578.solo = !!i1579[12]
  var i1581 = i1579[13]
  var i1580 = []
  for(var i = 0; i < i1581.length; i += 1) {
    i1580.push( request.d('Luna.Unity.DTO.UnityEngine.Animation.Mecanim.AnimatorCondition', i1581[i + 0]) );
  }
  i1578.conditions = i1580
  return i1578
}

Deserializers["Luna.Unity.DTO.UnityEngine.Animation.Mecanim.AnimatorCondition"] = function (request, data, root) {
  var i1584 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Animation.Mecanim.AnimatorCondition' )
  var i1585 = data
  i1584.mode = i1585[0]
  i1584.parameter = i1585[1]
  i1584.threshold = i1585[2]
  return i1584
}

Deserializers["Luna.Unity.DTO.UnityEngine.Animation.Mecanim.AnimatorTransition"] = function (request, data, root) {
  var i1590 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Animation.Mecanim.AnimatorTransition' )
  var i1591 = data
  i1590.destinationStateId = i1591[0]
  i1590.isExit = !!i1591[1]
  i1590.mute = !!i1591[2]
  i1590.solo = !!i1591[3]
  var i1593 = i1591[4]
  var i1592 = []
  for(var i = 0; i < i1593.length; i += 1) {
    i1592.push( request.d('Luna.Unity.DTO.UnityEngine.Animation.Mecanim.AnimatorCondition', i1593[i + 0]) );
  }
  i1590.conditions = i1592
  return i1590
}

Deserializers["Luna.Unity.DTO.UnityEngine.Animation.Mecanim.AnimatorControllerParameter"] = function (request, data, root) {
  var i1596 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Animation.Mecanim.AnimatorControllerParameter' )
  var i1597 = data
  i1596.defaultBool = !!i1597[0]
  i1596.defaultFloat = i1597[1]
  i1596.defaultInt = i1597[2]
  i1596.name = i1597[3]
  i1596.nameHash = i1597[4]
  i1596.type = i1597[5]
  return i1596
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.TextAsset"] = function (request, data, root) {
  var i1598 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.TextAsset' )
  var i1599 = data
  i1598.name = i1599[0]
  i1598.bytes64 = i1599[1]
  i1598.data = i1599[2]
  return i1598
}

Deserializers["MapDataSO"] = function (request, data, root) {
  var i1600 = root || request.c( 'MapDataSO' )
  var i1601 = data
  i1600.MapName = i1601[0]
  i1600.Description = i1601[1]
  request.r(i1601[2], i1601[3], 0, i1600, 'RoadSegment')
  i1600.ContentLength = i1601[4]
  i1600.FinishLength = i1601[5]
  request.r(i1601[6], i1601[7], 0, i1600, 'BackGround')
  return i1600
}

Deserializers["TMPro.TMP_FontAsset"] = function (request, data, root) {
  var i1602 = root || request.c( 'TMPro.TMP_FontAsset' )
  var i1603 = data
  request.r(i1603[0], i1603[1], 0, i1602, 'atlas')
  i1602.normalStyle = i1603[2]
  i1602.normalSpacingOffset = i1603[3]
  i1602.boldStyle = i1603[4]
  i1602.boldSpacing = i1603[5]
  i1602.italicStyle = i1603[6]
  i1602.tabSize = i1603[7]
  i1602.hashCode = i1603[8]
  request.r(i1603[9], i1603[10], 0, i1602, 'material')
  i1602.materialHashCode = i1603[11]
  i1602.m_Version = i1603[12]
  i1602.m_SourceFontFileGUID = i1603[13]
  request.r(i1603[14], i1603[15], 0, i1602, 'm_SourceFontFile_EditorRef')
  request.r(i1603[16], i1603[17], 0, i1602, 'm_SourceFontFile')
  i1602.m_AtlasPopulationMode = i1603[18]
  i1602.m_FaceInfo = request.d('UnityEngine.TextCore.FaceInfo', i1603[19], i1602.m_FaceInfo)
  var i1605 = i1603[20]
  var i1604 = new (System.Collections.Generic.List$1(Bridge.ns('UnityEngine.TextCore.Glyph')))
  for(var i = 0; i < i1605.length; i += 1) {
    i1604.add(request.d('UnityEngine.TextCore.Glyph', i1605[i + 0]));
  }
  i1602.m_GlyphTable = i1604
  var i1607 = i1603[21]
  var i1606 = new (System.Collections.Generic.List$1(Bridge.ns('TMPro.TMP_Character')))
  for(var i = 0; i < i1607.length; i += 1) {
    i1606.add(request.d('TMPro.TMP_Character', i1607[i + 0]));
  }
  i1602.m_CharacterTable = i1606
  var i1609 = i1603[22]
  var i1608 = []
  for(var i = 0; i < i1609.length; i += 2) {
  request.r(i1609[i + 0], i1609[i + 1], 2, i1608, '')
  }
  i1602.m_AtlasTextures = i1608
  i1602.m_AtlasTextureIndex = i1603[23]
  i1602.m_IsMultiAtlasTexturesEnabled = !!i1603[24]
  i1602.m_ClearDynamicDataOnBuild = !!i1603[25]
  var i1611 = i1603[26]
  var i1610 = new (System.Collections.Generic.List$1(Bridge.ns('UnityEngine.TextCore.GlyphRect')))
  for(var i = 0; i < i1611.length; i += 1) {
    i1610.add(request.d('UnityEngine.TextCore.GlyphRect', i1611[i + 0]));
  }
  i1602.m_UsedGlyphRects = i1610
  var i1613 = i1603[27]
  var i1612 = new (System.Collections.Generic.List$1(Bridge.ns('UnityEngine.TextCore.GlyphRect')))
  for(var i = 0; i < i1613.length; i += 1) {
    i1612.add(request.d('UnityEngine.TextCore.GlyphRect', i1613[i + 0]));
  }
  i1602.m_FreeGlyphRects = i1612
  i1602.m_fontInfo = request.d('TMPro.FaceInfo_Legacy', i1603[28], i1602.m_fontInfo)
  i1602.m_AtlasWidth = i1603[29]
  i1602.m_AtlasHeight = i1603[30]
  i1602.m_AtlasPadding = i1603[31]
  i1602.m_AtlasRenderMode = i1603[32]
  var i1615 = i1603[33]
  var i1614 = new (System.Collections.Generic.List$1(Bridge.ns('TMPro.TMP_Glyph')))
  for(var i = 0; i < i1615.length; i += 1) {
    i1614.add(request.d('TMPro.TMP_Glyph', i1615[i + 0]));
  }
  i1602.m_glyphInfoList = i1614
  i1602.m_KerningTable = request.d('TMPro.KerningTable', i1603[34], i1602.m_KerningTable)
  i1602.m_FontFeatureTable = request.d('TMPro.TMP_FontFeatureTable', i1603[35], i1602.m_FontFeatureTable)
  var i1617 = i1603[36]
  var i1616 = new (System.Collections.Generic.List$1(Bridge.ns('TMPro.TMP_FontAsset')))
  for(var i = 0; i < i1617.length; i += 2) {
  request.r(i1617[i + 0], i1617[i + 1], 1, i1616, '')
  }
  i1602.fallbackFontAssets = i1616
  var i1619 = i1603[37]
  var i1618 = new (System.Collections.Generic.List$1(Bridge.ns('TMPro.TMP_FontAsset')))
  for(var i = 0; i < i1619.length; i += 2) {
  request.r(i1619[i + 0], i1619[i + 1], 1, i1618, '')
  }
  i1602.m_FallbackFontAssetTable = i1618
  i1602.m_CreationSettings = request.d('TMPro.FontAssetCreationSettings', i1603[38], i1602.m_CreationSettings)
  var i1621 = i1603[39]
  var i1620 = []
  for(var i = 0; i < i1621.length; i += 1) {
    i1620.push( request.d('TMPro.TMP_FontWeightPair', i1621[i + 0]) );
  }
  i1602.m_FontWeightTable = i1620
  var i1623 = i1603[40]
  var i1622 = []
  for(var i = 0; i < i1623.length; i += 1) {
    i1622.push( request.d('TMPro.TMP_FontWeightPair', i1623[i + 0]) );
  }
  i1602.fontWeights = i1622
  return i1602
}

Deserializers["UnityEngine.TextCore.FaceInfo"] = function (request, data, root) {
  var i1624 = root || request.c( 'UnityEngine.TextCore.FaceInfo' )
  var i1625 = data
  i1624.m_FaceIndex = i1625[0]
  i1624.m_FamilyName = i1625[1]
  i1624.m_StyleName = i1625[2]
  i1624.m_PointSize = i1625[3]
  i1624.m_Scale = i1625[4]
  i1624.m_UnitsPerEM = i1625[5]
  i1624.m_LineHeight = i1625[6]
  i1624.m_AscentLine = i1625[7]
  i1624.m_CapLine = i1625[8]
  i1624.m_MeanLine = i1625[9]
  i1624.m_Baseline = i1625[10]
  i1624.m_DescentLine = i1625[11]
  i1624.m_SuperscriptOffset = i1625[12]
  i1624.m_SuperscriptSize = i1625[13]
  i1624.m_SubscriptOffset = i1625[14]
  i1624.m_SubscriptSize = i1625[15]
  i1624.m_UnderlineOffset = i1625[16]
  i1624.m_UnderlineThickness = i1625[17]
  i1624.m_StrikethroughOffset = i1625[18]
  i1624.m_StrikethroughThickness = i1625[19]
  i1624.m_TabWidth = i1625[20]
  return i1624
}

Deserializers["UnityEngine.TextCore.Glyph"] = function (request, data, root) {
  var i1628 = root || request.c( 'UnityEngine.TextCore.Glyph' )
  var i1629 = data
  i1628.m_Index = i1629[0]
  i1628.m_Metrics = request.d('UnityEngine.TextCore.GlyphMetrics', i1629[1], i1628.m_Metrics)
  i1628.m_GlyphRect = request.d('UnityEngine.TextCore.GlyphRect', i1629[2], i1628.m_GlyphRect)
  i1628.m_Scale = i1629[3]
  i1628.m_AtlasIndex = i1629[4]
  i1628.m_ClassDefinitionType = i1629[5]
  return i1628
}

Deserializers["UnityEngine.TextCore.GlyphMetrics"] = function (request, data, root) {
  var i1630 = root || request.c( 'UnityEngine.TextCore.GlyphMetrics' )
  var i1631 = data
  i1630.m_Width = i1631[0]
  i1630.m_Height = i1631[1]
  i1630.m_HorizontalBearingX = i1631[2]
  i1630.m_HorizontalBearingY = i1631[3]
  i1630.m_HorizontalAdvance = i1631[4]
  return i1630
}

Deserializers["UnityEngine.TextCore.GlyphRect"] = function (request, data, root) {
  var i1632 = root || request.c( 'UnityEngine.TextCore.GlyphRect' )
  var i1633 = data
  i1632.m_X = i1633[0]
  i1632.m_Y = i1633[1]
  i1632.m_Width = i1633[2]
  i1632.m_Height = i1633[3]
  return i1632
}

Deserializers["TMPro.TMP_Character"] = function (request, data, root) {
  var i1636 = root || request.c( 'TMPro.TMP_Character' )
  var i1637 = data
  i1636.m_ElementType = i1637[0]
  i1636.m_Unicode = i1637[1]
  i1636.m_GlyphIndex = i1637[2]
  i1636.m_Scale = i1637[3]
  return i1636
}

Deserializers["TMPro.FaceInfo_Legacy"] = function (request, data, root) {
  var i1642 = root || request.c( 'TMPro.FaceInfo_Legacy' )
  var i1643 = data
  i1642.Name = i1643[0]
  i1642.PointSize = i1643[1]
  i1642.Scale = i1643[2]
  i1642.CharacterCount = i1643[3]
  i1642.LineHeight = i1643[4]
  i1642.Baseline = i1643[5]
  i1642.Ascender = i1643[6]
  i1642.CapHeight = i1643[7]
  i1642.Descender = i1643[8]
  i1642.CenterLine = i1643[9]
  i1642.SuperscriptOffset = i1643[10]
  i1642.SubscriptOffset = i1643[11]
  i1642.SubSize = i1643[12]
  i1642.Underline = i1643[13]
  i1642.UnderlineThickness = i1643[14]
  i1642.strikethrough = i1643[15]
  i1642.strikethroughThickness = i1643[16]
  i1642.TabWidth = i1643[17]
  i1642.Padding = i1643[18]
  i1642.AtlasWidth = i1643[19]
  i1642.AtlasHeight = i1643[20]
  return i1642
}

Deserializers["TMPro.TMP_Glyph"] = function (request, data, root) {
  var i1646 = root || request.c( 'TMPro.TMP_Glyph' )
  var i1647 = data
  i1646.id = i1647[0]
  i1646.x = i1647[1]
  i1646.y = i1647[2]
  i1646.width = i1647[3]
  i1646.height = i1647[4]
  i1646.xOffset = i1647[5]
  i1646.yOffset = i1647[6]
  i1646.xAdvance = i1647[7]
  i1646.scale = i1647[8]
  return i1646
}

Deserializers["TMPro.KerningTable"] = function (request, data, root) {
  var i1648 = root || request.c( 'TMPro.KerningTable' )
  var i1649 = data
  var i1651 = i1649[0]
  var i1650 = new (System.Collections.Generic.List$1(Bridge.ns('TMPro.KerningPair')))
  for(var i = 0; i < i1651.length; i += 1) {
    i1650.add(request.d('TMPro.KerningPair', i1651[i + 0]));
  }
  i1648.kerningPairs = i1650
  return i1648
}

Deserializers["TMPro.KerningPair"] = function (request, data, root) {
  var i1654 = root || request.c( 'TMPro.KerningPair' )
  var i1655 = data
  i1654.xOffset = i1655[0]
  i1654.m_FirstGlyph = i1655[1]
  i1654.m_FirstGlyphAdjustments = request.d('TMPro.GlyphValueRecord_Legacy', i1655[2], i1654.m_FirstGlyphAdjustments)
  i1654.m_SecondGlyph = i1655[3]
  i1654.m_SecondGlyphAdjustments = request.d('TMPro.GlyphValueRecord_Legacy', i1655[4], i1654.m_SecondGlyphAdjustments)
  i1654.m_IgnoreSpacingAdjustments = !!i1655[5]
  return i1654
}

Deserializers["TMPro.TMP_FontFeatureTable"] = function (request, data, root) {
  var i1656 = root || request.c( 'TMPro.TMP_FontFeatureTable' )
  var i1657 = data
  var i1659 = i1657[0]
  var i1658 = new (System.Collections.Generic.List$1(Bridge.ns('TMPro.TMP_GlyphPairAdjustmentRecord')))
  for(var i = 0; i < i1659.length; i += 1) {
    i1658.add(request.d('TMPro.TMP_GlyphPairAdjustmentRecord', i1659[i + 0]));
  }
  i1656.m_GlyphPairAdjustmentRecords = i1658
  return i1656
}

Deserializers["TMPro.TMP_GlyphPairAdjustmentRecord"] = function (request, data, root) {
  var i1662 = root || request.c( 'TMPro.TMP_GlyphPairAdjustmentRecord' )
  var i1663 = data
  i1662.m_FirstAdjustmentRecord = request.d('TMPro.TMP_GlyphAdjustmentRecord', i1663[0], i1662.m_FirstAdjustmentRecord)
  i1662.m_SecondAdjustmentRecord = request.d('TMPro.TMP_GlyphAdjustmentRecord', i1663[1], i1662.m_SecondAdjustmentRecord)
  i1662.m_FeatureLookupFlags = i1663[2]
  return i1662
}

Deserializers["TMPro.FontAssetCreationSettings"] = function (request, data, root) {
  var i1666 = root || request.c( 'TMPro.FontAssetCreationSettings' )
  var i1667 = data
  i1666.sourceFontFileName = i1667[0]
  i1666.sourceFontFileGUID = i1667[1]
  i1666.pointSizeSamplingMode = i1667[2]
  i1666.pointSize = i1667[3]
  i1666.padding = i1667[4]
  i1666.packingMode = i1667[5]
  i1666.atlasWidth = i1667[6]
  i1666.atlasHeight = i1667[7]
  i1666.characterSetSelectionMode = i1667[8]
  i1666.characterSequence = i1667[9]
  i1666.referencedFontAssetGUID = i1667[10]
  i1666.referencedTextAssetGUID = i1667[11]
  i1666.fontStyle = i1667[12]
  i1666.fontStyleModifier = i1667[13]
  i1666.renderMode = i1667[14]
  i1666.includeFontFeatures = !!i1667[15]
  return i1666
}

Deserializers["TMPro.TMP_FontWeightPair"] = function (request, data, root) {
  var i1670 = root || request.c( 'TMPro.TMP_FontWeightPair' )
  var i1671 = data
  request.r(i1671[0], i1671[1], 0, i1670, 'regularTypeface')
  request.r(i1671[2], i1671[3], 0, i1670, 'italicTypeface')
  return i1670
}

Deserializers["TMPro.TMP_SpriteAsset"] = function (request, data, root) {
  var i1672 = root || request.c( 'TMPro.TMP_SpriteAsset' )
  var i1673 = data
  request.r(i1673[0], i1673[1], 0, i1672, 'spriteSheet')
  var i1675 = i1673[2]
  var i1674 = new (System.Collections.Generic.List$1(Bridge.ns('TMPro.TMP_Sprite')))
  for(var i = 0; i < i1675.length; i += 1) {
    i1674.add(request.d('TMPro.TMP_Sprite', i1675[i + 0]));
  }
  i1672.spriteInfoList = i1674
  var i1677 = i1673[3]
  var i1676 = new (System.Collections.Generic.List$1(Bridge.ns('TMPro.TMP_SpriteAsset')))
  for(var i = 0; i < i1677.length; i += 2) {
  request.r(i1677[i + 0], i1677[i + 1], 1, i1676, '')
  }
  i1672.fallbackSpriteAssets = i1676
  i1672.hashCode = i1673[4]
  request.r(i1673[5], i1673[6], 0, i1672, 'material')
  i1672.materialHashCode = i1673[7]
  i1672.m_Version = i1673[8]
  i1672.m_FaceInfo = request.d('UnityEngine.TextCore.FaceInfo', i1673[9], i1672.m_FaceInfo)
  var i1679 = i1673[10]
  var i1678 = new (System.Collections.Generic.List$1(Bridge.ns('TMPro.TMP_SpriteCharacter')))
  for(var i = 0; i < i1679.length; i += 1) {
    i1678.add(request.d('TMPro.TMP_SpriteCharacter', i1679[i + 0]));
  }
  i1672.m_SpriteCharacterTable = i1678
  var i1681 = i1673[11]
  var i1680 = new (System.Collections.Generic.List$1(Bridge.ns('TMPro.TMP_SpriteGlyph')))
  for(var i = 0; i < i1681.length; i += 1) {
    i1680.add(request.d('TMPro.TMP_SpriteGlyph', i1681[i + 0]));
  }
  i1672.m_SpriteGlyphTable = i1680
  return i1672
}

Deserializers["TMPro.TMP_Sprite"] = function (request, data, root) {
  var i1684 = root || request.c( 'TMPro.TMP_Sprite' )
  var i1685 = data
  i1684.name = i1685[0]
  i1684.hashCode = i1685[1]
  i1684.unicode = i1685[2]
  i1684.pivot = new pc.Vec2( i1685[3], i1685[4] )
  request.r(i1685[5], i1685[6], 0, i1684, 'sprite')
  i1684.id = i1685[7]
  i1684.x = i1685[8]
  i1684.y = i1685[9]
  i1684.width = i1685[10]
  i1684.height = i1685[11]
  i1684.xOffset = i1685[12]
  i1684.yOffset = i1685[13]
  i1684.xAdvance = i1685[14]
  i1684.scale = i1685[15]
  return i1684
}

Deserializers["TMPro.TMP_SpriteCharacter"] = function (request, data, root) {
  var i1690 = root || request.c( 'TMPro.TMP_SpriteCharacter' )
  var i1691 = data
  i1690.m_Name = i1691[0]
  i1690.m_HashCode = i1691[1]
  i1690.m_ElementType = i1691[2]
  i1690.m_Unicode = i1691[3]
  i1690.m_GlyphIndex = i1691[4]
  i1690.m_Scale = i1691[5]
  return i1690
}

Deserializers["TMPro.TMP_SpriteGlyph"] = function (request, data, root) {
  var i1694 = root || request.c( 'TMPro.TMP_SpriteGlyph' )
  var i1695 = data
  request.r(i1695[0], i1695[1], 0, i1694, 'sprite')
  i1694.m_Index = i1695[2]
  i1694.m_Metrics = request.d('UnityEngine.TextCore.GlyphMetrics', i1695[3], i1694.m_Metrics)
  i1694.m_GlyphRect = request.d('UnityEngine.TextCore.GlyphRect', i1695[4], i1694.m_GlyphRect)
  i1694.m_Scale = i1695[5]
  i1694.m_AtlasIndex = i1695[6]
  i1694.m_ClassDefinitionType = i1695[7]
  return i1694
}

Deserializers["GamePlay.ComponentSystems.MoveVariable"] = function (request, data, root) {
  var i1696 = root || request.c( 'GamePlay.ComponentSystems.MoveVariable' )
  var i1697 = data
  i1696.Duration = i1697[0]
  i1696.MaxDistance = i1697[1]
  i1696.DefaultDuration = i1697[2]
  i1696.DefaultMaxDistance = i1697[3]
  return i1696
}

Deserializers["ContentDataSO"] = function (request, data, root) {
  var i1698 = root || request.c( 'ContentDataSO' )
  var i1699 = data
  i1698.ContentId = i1699[0]
  i1698.ContentName = i1699[1]
  i1698.Description = i1699[2]
  var i1701 = i1699[3]
  var i1700 = new (System.Collections.Generic.List$1(Bridge.ns('SpawnableObject')))
  for(var i = 0; i < i1701.length; i += 1) {
    i1700.add(request.d('SpawnableObject', i1701[i + 0]));
  }
  i1698.SpawnableObjects = i1700
  return i1698
}

Deserializers["SpawnableObject"] = function (request, data, root) {
  var i1704 = root || request.c( 'SpawnableObject' )
  var i1705 = data
  request.r(i1705[0], i1705[1], 0, i1704, 'Prefab')
  i1704.PositionOnMap = i1705[2]
  i1704.PositionOffset = new pc.Vec3( i1705[3], i1705[4], i1705[5] )
  i1704.Rotation = new pc.Vec3( i1705[6], i1705[7], i1705[8] )
  i1704.Scale = new pc.Vec3( i1705[9], i1705[10], i1705[11] )
  var i1707 = i1705[12]
  var i1706 = new (System.Collections.Generic.List$1(Bridge.ns('ItemUnitPropertyOverride')))
  for(var i = 0; i < i1707.length; i += 1) {
    i1706.add(request.d('ItemUnitPropertyOverride', i1707[i + 0]));
  }
  i1704.propertyOverrides = i1706
  i1704.overrideMaxHp = !!i1705[13]
  i1704.maxHp = i1705[14]
  return i1704
}

Deserializers["ItemUnitPropertyOverride"] = function (request, data, root) {
  var i1710 = root || request.c( 'ItemUnitPropertyOverride' )
  var i1711 = data
  return i1710
}

Deserializers["BrickFallSettings"] = function (request, data, root) {
  var i1712 = root || request.c( 'BrickFallSettings' )
  var i1713 = data
  i1712.bounceOnGroundDuration = i1713[0]
  i1712.bounceCount = i1713[1]
  i1712.bounceHeight = i1713[2]
  i1712.bounceDamping = i1713[3]
  i1712.horizontalDistance = i1713[4]
  i1712.fallArcHeight = i1713[5]
  i1712.groundY = i1713[6]
  i1712.launchDistanceMultiplier = i1713[7]
  i1712.maxPillarHeight = i1713[8]
  i1712.minDistanceRatio = i1713[9]
  i1712.maxDistanceRatio = i1713[10]
  i1712.bounceOutwardRatio = i1713[11]
  i1712.tiltSpeedRange = new pc.Vec2( i1713[12], i1713[13] )
  i1712.spinSpeedRange = new pc.Vec2( i1713[14], i1713[15] )
  i1712.randomizeTiltDirection = !!i1713[16]
  i1712.flyDuration = i1713[17]
  i1712.flyArcHeight = i1713[18]
  i1712.flyScaleDownDuration = i1713[19]
  i1712.flyDurationOffset = i1713[20]
  i1712.capacityPerBrick = i1713[21]
  i1712.capacityData = request.d('StatModifierCapacityData', i1713[22], i1712.capacityData)
  i1712.totalMotionDuration = i1713[23]
  return i1712
}

Deserializers["WheelVariable"] = function (request, data, root) {
  var i1714 = root || request.c( 'WheelVariable' )
  var i1715 = data
  i1714.ForwardSpeed = i1715[0]
  i1714.XLimit = i1715[1]
  i1714.StrafeMultiplier = i1715[2]
  i1714.MoveSmoothness = i1715[3]
  i1714.TurnDuration = i1715[4]
  i1714.TotalSlots = i1715[5]
  i1714.Radius = i1715[6]
  i1714.LayerHeight = i1715[7]
  i1714.UnitHorizontalSpace = i1715[8]
  i1714.ArrowAngleOffset = i1715[9]
  i1714.KnockbackDistance = i1715[10]
  i1714.KnockbackDuration = i1715[11]
  i1714.ArrowKickForce = i1715[12]
  i1714.ArrowMaxAngle = i1715[13]
  i1714.KickDuration = i1715[14]
  i1714.ReturnDuration = i1715[15]
  i1714.DropHeight = i1715[16]
  i1714.DropDuration = i1715[17]
  i1714.DelayPerCard = i1715[18]
  i1714.DropEase = i1715[19]
  i1714.SlowMotionSpeedMultiplier = i1715[20]
  i1714.TargetGroundY = i1715[21]
  i1714.RemoveThrowDistance = i1715[22]
  i1714.RemoveJumpHeight = i1715[23]
  i1714.RemoveDuration = i1715[24]
  i1714.BounceHeight = i1715[25]
  i1714.BounceDuration = i1715[26]
  i1714.BounceSlideDist = i1715[27]
  i1714.DefaultForwardSpeed = i1715[28]
  i1714.DefaultXLimit = i1715[29]
  i1714.DefaultStrafeMultiplier = i1715[30]
  i1714.DefaultMoveSmoothness = i1715[31]
  i1714.DefaultTurnDuration = i1715[32]
  i1714.DefaultTotalSlots = i1715[33]
  i1714.DefaultRadius = i1715[34]
  i1714.DefaultLayerHeight = i1715[35]
  i1714.DefaultUnitHorizontalSpace = i1715[36]
  i1714.DefaultArrowAngleOffset = i1715[37]
  i1714.DefaultKnockbackDistance = i1715[38]
  i1714.DefaultKnockbackDuration = i1715[39]
  return i1714
}

Deserializers["EraDataSO"] = function (request, data, root) {
  var i1716 = root || request.c( 'EraDataSO' )
  var i1717 = data
  i1716.EraIndex = i1717[0]
  i1716.EraName = i1717[1]
  request.r(i1717[2], i1717[3], 0, i1716, 'BackgroundSprite')
  i1716.CashOnStartEra = i1717[4]
  request.r(i1717[5], i1717[6], 0, i1716, 'MapData')
  request.r(i1717[7], i1717[8], 0, i1716, 'Milestone')
  var i1719 = i1717[9]
  var i1718 = new (System.Collections.Generic.List$1(Bridge.ns('ContentDataSO')))
  for(var i = 0; i < i1719.length; i += 2) {
  request.r(i1719[i + 0], i1719[i + 1], 1, i1718, '')
  }
  i1716.Contents = i1718
  request.r(i1717[10], i1717[11], 0, i1716, 'CharacterList')
  request.r(i1717[12], i1717[13], 0, i1716, 'Turntable')
  request.r(i1717[14], i1717[15], 0, i1716, 'EvolutionConfig')
  request.r(i1717[16], i1717[17], 0, i1716, 'CharacterFactoryUpgradeConfig')
  request.r(i1717[18], i1717[19], 0, i1716, 'ItemConfig')
  return i1716
}

Deserializers["CharacterListDataSO"] = function (request, data, root) {
  var i1722 = root || request.c( 'CharacterListDataSO' )
  var i1723 = data
  request.r(i1723[0], i1723[1], 0, i1722, 'CardPrefab')
  var i1725 = i1723[2]
  var i1724 = new (System.Collections.Generic.List$1(Bridge.ns('CharacterListDataSO+CharacterEntry')))
  for(var i = 0; i < i1725.length; i += 1) {
    i1724.add(request.d('CharacterListDataSO+CharacterEntry', i1725[i + 0]));
  }
  i1722.Characters = i1724
  return i1722
}

Deserializers["CharacterListDataSO+CharacterEntry"] = function (request, data, root) {
  var i1728 = root || request.c( 'CharacterListDataSO+CharacterEntry' )
  var i1729 = data
  request.r(i1729[0], i1729[1], 0, i1728, 'CharacterPrefab')
  i1728.CardData = request.d('CharacterListDataSO+CardData', i1729[2], i1728.CardData)
  request.r(i1729[3], i1729[4], 0, i1728, 'WeaponPrefab')
  i1728.UnitDamage = i1729[5]
  i1728.WeaponDamage = i1729[6]
  i1728.FireRange = i1729[7]
  i1728.characterLevel = i1729[8]
  return i1728
}

Deserializers["CharacterListDataSO+CardData"] = function (request, data, root) {
  var i1730 = root || request.c( 'CharacterListDataSO+CardData' )
  var i1731 = data
  request.r(i1731[0], i1731[1], 0, i1730, 'Material')
  request.r(i1731[2], i1731[3], 0, i1730, 'Sprite')
  return i1730
}

Deserializers["GamePlayVariable"] = function (request, data, root) {
  var i1732 = root || request.c( 'GamePlayVariable' )
  var i1733 = data
  request.r(i1733[0], i1733[1], 0, i1732, 'WheelVariable')
  request.r(i1733[2], i1733[3], 0, i1732, 'CharacterVariable')
  request.r(i1733[4], i1733[5], 0, i1732, 'EvolutionVariable')
  i1732.fireRateDurationStep = i1733[6]
  i1732.minFireRateDuration = i1733[7]
  i1732.fireRangeDistanceStep = i1733[8]
  i1732.moveSpeedStep = i1733[9]
  return i1732
}

Deserializers["GamePlay.Characters.CharacterVariable"] = function (request, data, root) {
  var i1734 = root || request.c( 'GamePlay.Characters.CharacterVariable' )
  var i1735 = data
  request.r(i1735[0], i1735[1], 0, i1734, 'MoveVariable')
  return i1734
}

Deserializers["EvolutionVariable"] = function (request, data, root) {
  var i1736 = root || request.c( 'EvolutionVariable' )
  var i1737 = data
  i1736.Capacity = i1737[0]
  i1736.ProgressPoint = i1737[1]
  i1736.DefaultCapacity = i1737[2]
  i1736.DefaultProgressPoint = i1737[3]
  return i1736
}

Deserializers["GamePlay.Enemies.EnemyVariable"] = function (request, data, root) {
  var i1738 = root || request.c( 'GamePlay.Enemies.EnemyVariable' )
  var i1739 = data
  request.r(i1739[0], i1739[1], 0, i1738, 'AttackVariable')
  return i1738
}

Deserializers["GamePlay.ComponentSystems.AttackVariable"] = function (request, data, root) {
  var i1740 = root || request.c( 'GamePlay.ComponentSystems.AttackVariable' )
  var i1741 = data
  i1740.ThrowDistance = i1741[0]
  i1740.AttackCooldown = i1741[1]
  i1740.ThrowDuration = i1741[2]
  i1740.ArcHeight = i1741[3]
  i1740.OffsetY = i1741[4]
  i1740.RotationSpeed = i1741[5]
  i1740.AnimDelaySeconds = i1741[6]
  i1740.WeaponReloadDelay = i1741[7]
  return i1740
}

Deserializers["SoundDataSO"] = function (request, data, root) {
  var i1742 = root || request.c( 'SoundDataSO' )
  var i1743 = data
  var i1745 = i1743[0]
  var i1744 = new (System.Collections.Generic.List$1(Bridge.ns('SoundData')))
  for(var i = 0; i < i1745.length; i += 1) {
    i1744.add(request.d('SoundData', i1745[i + 0]));
  }
  i1742.soundDataList = i1744
  return i1742
}

Deserializers["SoundData"] = function (request, data, root) {
  var i1748 = root || request.c( 'SoundData' )
  var i1749 = data
  i1748.Name = i1749[0]
  request.r(i1749[1], i1749[2], 0, i1748, 'Clip')
  i1748.VolumeDefault = i1749[3]
  return i1748
}

Deserializers["StaticCameraState"] = function (request, data, root) {
  var i1750 = root || request.c( 'StaticCameraState' )
  var i1751 = data
  i1750.position = new pc.Vec3( i1751[0], i1751[1], i1751[2] )
  i1750.rotation = new pc.Vec3( i1751[3], i1751[4], i1751[5] )
  i1750.useCustomLookAt = !!i1751[6]
  request.r(i1751[7], i1751[8], 0, i1750, 'lookAtTarget')
  i1750.lookAtOffset = new pc.Vec3( i1751[9], i1751[10], i1751[11] )
  i1750.CameraStateName = i1751[12]
  i1750.fieldOfView = i1751[13]
  return i1750
}

Deserializers["TrackPreviewCameraState"] = function (request, data, root) {
  var i1752 = root || request.c( 'TrackPreviewCameraState' )
  var i1753 = data
  request.r(i1753[0], i1753[1], 0, i1752, 'startPoint')
  request.r(i1753[2], i1753[3], 0, i1752, 'endPoint')
  i1752.previewSpeed = i1753[4]
  i1752.previewCurve = new pc.AnimationCurve( { keys_flow: i1753[5] } )
  i1752.offsetFromPath = new pc.Vec3( i1753[6], i1753[7], i1753[8] )
  i1752.useRotationOffset = !!i1753[9]
  i1752.rotationOffset = new pc.Vec3( i1753[10], i1753[11], i1753[12] )
  i1752.useFOVTransition = !!i1753[13]
  i1752.fovStart = i1753[14]
  i1752.fovEnd = i1753[15]
  i1752.fovCurve = new pc.AnimationCurve( { keys_flow: i1753[16] } )
  i1752.progress = i1753[17]
  i1752.isRunning = !!i1753[18]
  i1752.OffsetBegin = i1753[19]
  i1752.OffsetEnd = i1753[20]
  var i1755 = i1753[21]
  var i1754 = []
  for(var i = 0; i < i1755.length; i += 1) {
    i1754.push( request.d('TrackPreviewWaypoint', i1755[i + 0]) );
  }
  i1752.waypoints = i1754
  i1752.CameraStateName = i1753[22]
  i1752.fieldOfView = i1753[23]
  return i1752
}

Deserializers["TrackPreviewWaypoint"] = function (request, data, root) {
  var i1758 = root || request.c( 'TrackPreviewWaypoint' )
  var i1759 = data
  i1758.pathProgress = i1759[0]
  i1758.positionOffset = new pc.Vec3( i1759[1], i1759[2], i1759[3] )
  i1758.useCustomRotation = !!i1759[4]
  i1758.rotation = new pc.Vec3( i1759[5], i1759[6], i1759[7] )
  i1758.useCustomFOV = !!i1759[8]
  i1758.fieldOfView = i1759[9]
  i1758.transitionCurve = new pc.AnimationCurve( { keys_flow: i1759[10] } )
  return i1758
}

Deserializers["FollowPlayerCameraState"] = function (request, data, root) {
  var i1760 = root || request.c( 'FollowPlayerCameraState' )
  var i1761 = data
  request.r(i1761[0], i1761[1], 0, i1760, 'playerTransform')
  i1760.offset = new pc.Vec3( i1761[2], i1761[3], i1761[4] )
  i1760.rotationOffset = new pc.Vec3( i1761[5], i1761[6], i1761[7] )
  i1760.followSpeedX = i1761[8]
  i1760.followSpeed = i1761[9]
  i1760.rotationSpeed = i1761[10]
  i1760.CameraStateName = i1761[11]
  i1760.fieldOfView = i1761[12]
  return i1760
}

Deserializers["WeaponCraftConfigSO"] = function (request, data, root) {
  var i1762 = root || request.c( 'WeaponCraftConfigSO' )
  var i1763 = data
  i1762.mergeCount = i1763[0]
  i1762.maxTier = i1763[1]
  i1762.slotStartLocalPosition = new pc.Vec3( i1763[2], i1763[3], i1763[4] )
  i1762.slotSpacing = i1763[5]
  i1762.addMoveDuration = i1763[6]
  i1762.mergeMoveDuration = i1763[7]
  i1762.layoutReflowDuration = i1763[8]
  i1762.mergeSpawnDelay = i1763[9]
  request.r(i1763[10], i1763[11], 0, i1762, 'fallbackPrefab')
  var i1765 = i1763[12]
  var i1764 = new (System.Collections.Generic.List$1(Bridge.ns('WeaponCraftConfigSO+TierVisualEntry')))
  for(var i = 0; i < i1765.length; i += 1) {
    i1764.add(request.d('WeaponCraftConfigSO+TierVisualEntry', i1765[i + 0]));
  }
  i1762.tierVisuals = i1764
  return i1762
}

Deserializers["WeaponCraftConfigSO+TierVisualEntry"] = function (request, data, root) {
  var i1768 = root || request.c( 'WeaponCraftConfigSO+TierVisualEntry' )
  var i1769 = data
  i1768.Tier = i1769[0]
  i1768.TypeId = i1769[1]
  request.r(i1769[2], i1769[3], 0, i1768, 'Prefab')
  return i1768
}

Deserializers["TMPro.TMP_Settings"] = function (request, data, root) {
  var i1770 = root || request.c( 'TMPro.TMP_Settings' )
  var i1771 = data
  i1770.m_enableWordWrapping = !!i1771[0]
  i1770.m_enableKerning = !!i1771[1]
  i1770.m_enableExtraPadding = !!i1771[2]
  i1770.m_enableTintAllSprites = !!i1771[3]
  i1770.m_enableParseEscapeCharacters = !!i1771[4]
  i1770.m_EnableRaycastTarget = !!i1771[5]
  i1770.m_GetFontFeaturesAtRuntime = !!i1771[6]
  i1770.m_missingGlyphCharacter = i1771[7]
  i1770.m_warningsDisabled = !!i1771[8]
  request.r(i1771[9], i1771[10], 0, i1770, 'm_defaultFontAsset')
  i1770.m_defaultFontAssetPath = i1771[11]
  i1770.m_defaultFontSize = i1771[12]
  i1770.m_defaultAutoSizeMinRatio = i1771[13]
  i1770.m_defaultAutoSizeMaxRatio = i1771[14]
  i1770.m_defaultTextMeshProTextContainerSize = new pc.Vec2( i1771[15], i1771[16] )
  i1770.m_defaultTextMeshProUITextContainerSize = new pc.Vec2( i1771[17], i1771[18] )
  i1770.m_autoSizeTextContainer = !!i1771[19]
  i1770.m_IsTextObjectScaleStatic = !!i1771[20]
  var i1773 = i1771[21]
  var i1772 = new (System.Collections.Generic.List$1(Bridge.ns('TMPro.TMP_FontAsset')))
  for(var i = 0; i < i1773.length; i += 2) {
  request.r(i1773[i + 0], i1773[i + 1], 1, i1772, '')
  }
  i1770.m_fallbackFontAssets = i1772
  i1770.m_matchMaterialPreset = !!i1771[22]
  request.r(i1771[23], i1771[24], 0, i1770, 'm_defaultSpriteAsset')
  i1770.m_defaultSpriteAssetPath = i1771[25]
  i1770.m_enableEmojiSupport = !!i1771[26]
  i1770.m_MissingCharacterSpriteUnicode = i1771[27]
  i1770.m_defaultColorGradientPresetsPath = i1771[28]
  request.r(i1771[29], i1771[30], 0, i1770, 'm_defaultStyleSheet')
  i1770.m_StyleSheetsResourcePath = i1771[31]
  request.r(i1771[32], i1771[33], 0, i1770, 'm_leadingCharacters')
  request.r(i1771[34], i1771[35], 0, i1770, 'm_followingCharacters')
  i1770.m_UseModernHangulLineBreakingRules = !!i1771[36]
  return i1770
}

Deserializers["TMPro.TMP_StyleSheet"] = function (request, data, root) {
  var i1774 = root || request.c( 'TMPro.TMP_StyleSheet' )
  var i1775 = data
  var i1777 = i1775[0]
  var i1776 = new (System.Collections.Generic.List$1(Bridge.ns('TMPro.TMP_Style')))
  for(var i = 0; i < i1777.length; i += 1) {
    i1776.add(request.d('TMPro.TMP_Style', i1777[i + 0]));
  }
  i1774.m_StyleList = i1776
  return i1774
}

Deserializers["TMPro.TMP_Style"] = function (request, data, root) {
  var i1780 = root || request.c( 'TMPro.TMP_Style' )
  var i1781 = data
  i1780.m_Name = i1781[0]
  i1780.m_HashCode = i1781[1]
  i1780.m_OpeningDefinition = i1781[2]
  i1780.m_ClosingDefinition = i1781[3]
  i1780.m_OpeningTagArray = i1781[4]
  i1780.m_ClosingTagArray = i1781[5]
  i1780.m_OpeningTagUnicodeArray = i1781[6]
  i1780.m_ClosingTagUnicodeArray = i1781[7]
  return i1780
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Resources"] = function (request, data, root) {
  var i1782 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Resources' )
  var i1783 = data
  var i1785 = i1783[0]
  var i1784 = []
  for(var i = 0; i < i1785.length; i += 1) {
    i1784.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.Resources+File', i1785[i + 0]) );
  }
  i1782.files = i1784
  i1782.componentToPrefabIds = i1783[1]
  return i1782
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Resources+File"] = function (request, data, root) {
  var i1788 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Resources+File' )
  var i1789 = data
  i1788.path = i1789[0]
  request.r(i1789[1], i1789[2], 0, i1788, 'unityObject')
  return i1788
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings"] = function (request, data, root) {
  var i1790 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings' )
  var i1791 = data
  var i1793 = i1791[0]
  var i1792 = []
  for(var i = 0; i < i1793.length; i += 1) {
    i1792.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+ScriptsExecutionOrder', i1793[i + 0]) );
  }
  i1790.scriptsExecutionOrder = i1792
  var i1795 = i1791[1]
  var i1794 = []
  for(var i = 0; i < i1795.length; i += 1) {
    i1794.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+SortingLayer', i1795[i + 0]) );
  }
  i1790.sortingLayers = i1794
  var i1797 = i1791[2]
  var i1796 = []
  for(var i = 0; i < i1797.length; i += 1) {
    i1796.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+CullingLayer', i1797[i + 0]) );
  }
  i1790.cullingLayers = i1796
  i1790.timeSettings = request.d('Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+TimeSettings', i1791[3], i1790.timeSettings)
  i1790.physicsSettings = request.d('Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+PhysicsSettings', i1791[4], i1790.physicsSettings)
  i1790.physics2DSettings = request.d('Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+Physics2DSettings', i1791[5], i1790.physics2DSettings)
  i1790.qualitySettings = request.d('Luna.Unity.DTO.UnityEngine.Assets.QualitySettings', i1791[6], i1790.qualitySettings)
  i1790.enableRealtimeShadows = !!i1791[7]
  i1790.enableAutoInstancing = !!i1791[8]
  i1790.enableStaticBatching = !!i1791[9]
  i1790.enableDynamicBatching = !!i1791[10]
  i1790.usePreservativeDynamicBatching = !!i1791[11]
  i1790.lightmapEncodingQuality = i1791[12]
  i1790.desiredColorSpace = i1791[13]
  var i1799 = i1791[14]
  var i1798 = []
  for(var i = 0; i < i1799.length; i += 1) {
    i1798.push( i1799[i + 0] );
  }
  i1790.allTags = i1798
  return i1790
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+ScriptsExecutionOrder"] = function (request, data, root) {
  var i1802 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+ScriptsExecutionOrder' )
  var i1803 = data
  i1802.name = i1803[0]
  i1802.value = i1803[1]
  return i1802
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+SortingLayer"] = function (request, data, root) {
  var i1806 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+SortingLayer' )
  var i1807 = data
  i1806.id = i1807[0]
  i1806.name = i1807[1]
  i1806.value = i1807[2]
  return i1806
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+CullingLayer"] = function (request, data, root) {
  var i1810 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+CullingLayer' )
  var i1811 = data
  i1810.id = i1811[0]
  i1810.name = i1811[1]
  return i1810
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+TimeSettings"] = function (request, data, root) {
  var i1812 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+TimeSettings' )
  var i1813 = data
  i1812.fixedDeltaTime = i1813[0]
  i1812.maximumDeltaTime = i1813[1]
  i1812.timeScale = i1813[2]
  i1812.maximumParticleTimestep = i1813[3]
  return i1812
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+PhysicsSettings"] = function (request, data, root) {
  var i1814 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+PhysicsSettings' )
  var i1815 = data
  i1814.gravity = new pc.Vec3( i1815[0], i1815[1], i1815[2] )
  i1814.defaultSolverIterations = i1815[3]
  i1814.bounceThreshold = i1815[4]
  i1814.autoSyncTransforms = !!i1815[5]
  i1814.autoSimulation = !!i1815[6]
  var i1817 = i1815[7]
  var i1816 = []
  for(var i = 0; i < i1817.length; i += 1) {
    i1816.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+PhysicsSettings+CollisionMask', i1817[i + 0]) );
  }
  i1814.collisionMatrix = i1816
  return i1814
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+PhysicsSettings+CollisionMask"] = function (request, data, root) {
  var i1820 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+PhysicsSettings+CollisionMask' )
  var i1821 = data
  i1820.enabled = !!i1821[0]
  i1820.layerId = i1821[1]
  i1820.otherLayerId = i1821[2]
  return i1820
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+Physics2DSettings"] = function (request, data, root) {
  var i1822 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+Physics2DSettings' )
  var i1823 = data
  request.r(i1823[0], i1823[1], 0, i1822, 'material')
  i1822.gravity = new pc.Vec2( i1823[2], i1823[3] )
  i1822.positionIterations = i1823[4]
  i1822.velocityIterations = i1823[5]
  i1822.velocityThreshold = i1823[6]
  i1822.maxLinearCorrection = i1823[7]
  i1822.maxAngularCorrection = i1823[8]
  i1822.maxTranslationSpeed = i1823[9]
  i1822.maxRotationSpeed = i1823[10]
  i1822.baumgarteScale = i1823[11]
  i1822.baumgarteTOIScale = i1823[12]
  i1822.timeToSleep = i1823[13]
  i1822.linearSleepTolerance = i1823[14]
  i1822.angularSleepTolerance = i1823[15]
  i1822.defaultContactOffset = i1823[16]
  i1822.autoSimulation = !!i1823[17]
  i1822.queriesHitTriggers = !!i1823[18]
  i1822.queriesStartInColliders = !!i1823[19]
  i1822.callbacksOnDisable = !!i1823[20]
  i1822.reuseCollisionCallbacks = !!i1823[21]
  i1822.autoSyncTransforms = !!i1823[22]
  var i1825 = i1823[23]
  var i1824 = []
  for(var i = 0; i < i1825.length; i += 1) {
    i1824.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+Physics2DSettings+CollisionMask', i1825[i + 0]) );
  }
  i1822.collisionMatrix = i1824
  return i1822
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+Physics2DSettings+CollisionMask"] = function (request, data, root) {
  var i1828 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+Physics2DSettings+CollisionMask' )
  var i1829 = data
  i1828.enabled = !!i1829[0]
  i1828.layerId = i1829[1]
  i1828.otherLayerId = i1829[2]
  return i1828
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.QualitySettings"] = function (request, data, root) {
  var i1830 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.QualitySettings' )
  var i1831 = data
  var i1833 = i1831[0]
  var i1832 = []
  for(var i = 0; i < i1833.length; i += 1) {
    i1832.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.QualitySettings', i1833[i + 0]) );
  }
  i1830.qualityLevels = i1832
  var i1835 = i1831[1]
  var i1834 = []
  for(var i = 0; i < i1835.length; i += 1) {
    i1834.push( i1835[i + 0] );
  }
  i1830.names = i1834
  i1830.shadows = i1831[2]
  i1830.anisotropicFiltering = i1831[3]
  i1830.antiAliasing = i1831[4]
  i1830.lodBias = i1831[5]
  i1830.shadowCascades = i1831[6]
  i1830.shadowDistance = i1831[7]
  i1830.shadowmaskMode = i1831[8]
  i1830.shadowProjection = i1831[9]
  i1830.shadowResolution = i1831[10]
  i1830.softParticles = !!i1831[11]
  i1830.softVegetation = !!i1831[12]
  i1830.activeColorSpace = i1831[13]
  i1830.desiredColorSpace = i1831[14]
  i1830.masterTextureLimit = i1831[15]
  i1830.maxQueuedFrames = i1831[16]
  i1830.particleRaycastBudget = i1831[17]
  i1830.pixelLightCount = i1831[18]
  i1830.realtimeReflectionProbes = !!i1831[19]
  i1830.shadowCascade2Split = i1831[20]
  i1830.shadowCascade4Split = new pc.Vec3( i1831[21], i1831[22], i1831[23] )
  i1830.streamingMipmapsActive = !!i1831[24]
  i1830.vSyncCount = i1831[25]
  i1830.asyncUploadBufferSize = i1831[26]
  i1830.asyncUploadTimeSlice = i1831[27]
  i1830.billboardsFaceCameraPosition = !!i1831[28]
  i1830.shadowNearPlaneOffset = i1831[29]
  i1830.streamingMipmapsMemoryBudget = i1831[30]
  i1830.maximumLODLevel = i1831[31]
  i1830.streamingMipmapsAddAllCameras = !!i1831[32]
  i1830.streamingMipmapsMaxLevelReduction = i1831[33]
  i1830.streamingMipmapsRenderersPerFrame = i1831[34]
  i1830.resolutionScalingFixedDPIFactor = i1831[35]
  i1830.streamingMipmapsMaxFileIORequests = i1831[36]
  i1830.currentQualityLevel = i1831[37]
  return i1830
}

Deserializers["Luna.Unity.DTO.UnityEngine.Animation.Mecanim.Avatar"] = function (request, data, root) {
  var i1838 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Animation.Mecanim.Avatar' )
  var i1839 = data
  i1838.name = i1839[0]
  var i1841 = i1839[1]
  var i1840 = []
  for(var i = 0; i < i1841.length; i += 1) {
    i1840.push( request.d('Luna.Unity.DTO.UnityEngine.Animation.Mecanim.Avatar+TOSPair', i1841[i + 0]) );
  }
  i1838.tos = i1840
  var i1843 = i1839[2]
  var i1842 = []
  for(var i = 0; i < i1843.length; i += 1) {
    i1842.push( i1843[i + 0] );
  }
  i1838.constant = i1842
  i1838.isValid = !!i1839[3]
  i1838.isHuman = !!i1839[4]
  i1838.hasRootMotion = !!i1839[5]
  return i1838
}

Deserializers["Luna.Unity.DTO.UnityEngine.Animation.Mecanim.Avatar+TOSPair"] = function (request, data, root) {
  var i1846 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Animation.Mecanim.Avatar+TOSPair' )
  var i1847 = data
  i1846.hash = i1847[0]
  i1846.path = i1847[1]
  return i1846
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Mesh+BlendShapeFrame"] = function (request, data, root) {
  var i1850 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Mesh+BlendShapeFrame' )
  var i1851 = data
  i1850.weight = i1851[0]
  i1850.vertices = i1851[1]
  i1850.normals = i1851[2]
  i1850.tangents = i1851[3]
  return i1850
}

Deserializers["UnityEngine.Events.ArgumentCache"] = function (request, data, root) {
  var i1852 = root || request.c( 'UnityEngine.Events.ArgumentCache' )
  var i1853 = data
  request.r(i1853[0], i1853[1], 0, i1852, 'm_ObjectArgument')
  i1852.m_ObjectArgumentAssemblyTypeName = i1853[2]
  i1852.m_IntArgument = i1853[3]
  i1852.m_FloatArgument = i1853[4]
  i1852.m_StringArgument = i1853[5]
  i1852.m_BoolArgument = !!i1853[6]
  return i1852
}

Deserializers["TMPro.GlyphValueRecord_Legacy"] = function (request, data, root) {
  var i1854 = root || request.c( 'TMPro.GlyphValueRecord_Legacy' )
  var i1855 = data
  i1854.xPlacement = i1855[0]
  i1854.yPlacement = i1855[1]
  i1854.xAdvance = i1855[2]
  i1854.yAdvance = i1855[3]
  return i1854
}

Deserializers["TMPro.TMP_GlyphAdjustmentRecord"] = function (request, data, root) {
  var i1856 = root || request.c( 'TMPro.TMP_GlyphAdjustmentRecord' )
  var i1857 = data
  i1856.m_GlyphIndex = i1857[0]
  i1856.m_GlyphValueRecord = request.d('TMPro.TMP_GlyphValueRecord', i1857[1], i1856.m_GlyphValueRecord)
  return i1856
}

Deserializers["TMPro.TMP_GlyphValueRecord"] = function (request, data, root) {
  var i1858 = root || request.c( 'TMPro.TMP_GlyphValueRecord' )
  var i1859 = data
  i1858.m_XPlacement = i1859[0]
  i1858.m_YPlacement = i1859[1]
  i1858.m_XAdvance = i1859[2]
  i1858.m_YAdvance = i1859[3]
  return i1858
}

Deserializers.fields = {"Luna.Unity.DTO.UnityEngine.Assets.Mesh":{"name":0,"halfPrecision":1,"useSimplification":2,"useUInt32IndexFormat":3,"vertexCount":4,"aabb":5,"streams":6,"vertices":7,"subMeshes":8,"bindposes":9,"blendShapes":10},"Luna.Unity.DTO.UnityEngine.Assets.Mesh+SubMesh":{"triangles":0},"Luna.Unity.DTO.UnityEngine.Assets.Mesh+BlendShape":{"name":0,"frames":1},"Luna.Unity.DTO.UnityEngine.Assets.Material":{"name":0,"shader":1,"renderQueue":3,"enableInstancing":4,"floatParameters":5,"colorParameters":6,"vectorParameters":7,"textureParameters":8,"materialFlags":9},"Luna.Unity.DTO.UnityEngine.Assets.Material+FloatParameter":{"name":0,"value":1},"Luna.Unity.DTO.UnityEngine.Assets.Material+ColorParameter":{"name":0,"value":1},"Luna.Unity.DTO.UnityEngine.Assets.Material+VectorParameter":{"name":0,"value":1},"Luna.Unity.DTO.UnityEngine.Assets.Material+TextureParameter":{"name":0,"value":1},"Luna.Unity.DTO.UnityEngine.Assets.Material+MaterialFlag":{"name":0,"enabled":1},"Luna.Unity.DTO.UnityEngine.Textures.Texture2D":{"name":0,"width":1,"height":2,"mipmapCount":3,"anisoLevel":4,"filterMode":5,"hdr":6,"format":7,"wrapMode":8,"alphaIsTransparency":9,"alphaSource":10,"graphicsFormat":11,"sRGBTexture":12,"desiredColorSpace":13,"wrapU":14,"wrapV":15},"Luna.Unity.DTO.UnityEngine.Components.Transform":{"position":0,"scale":3,"rotation":6},"Luna.Unity.DTO.UnityEngine.Components.MeshFilter":{"sharedMesh":0},"Luna.Unity.DTO.UnityEngine.Components.MeshRenderer":{"additionalVertexStreams":0,"enabled":2,"sharedMaterial":3,"sharedMaterials":5,"receiveShadows":6,"shadowCastingMode":7,"sortingLayerID":8,"sortingOrder":9,"lightmapIndex":10,"lightmapSceneIndex":11,"lightmapScaleOffset":12,"lightProbeUsage":16,"reflectionProbeUsage":17},"Luna.Unity.DTO.UnityEngine.Scene.GameObject":{"name":0,"tagId":1,"enabled":2,"isStatic":3,"layer":4},"Luna.Unity.DTO.UnityEngine.Components.RectTransform":{"pivot":0,"anchorMin":2,"anchorMax":4,"sizeDelta":6,"anchoredPosition3D":8,"rotation":11,"scale":15},"Luna.Unity.DTO.UnityEngine.Components.ParticleSystem":{"main":0,"colorBySpeed":1,"colorOverLifetime":2,"emission":3,"rotationBySpeed":4,"rotationOverLifetime":5,"shape":6,"sizeBySpeed":7,"sizeOverLifetime":8,"textureSheetAnimation":9,"velocityOverLifetime":10,"noise":11,"inheritVelocity":12,"forceOverLifetime":13,"limitVelocityOverLifetime":14,"useAutoRandomSeed":15,"randomSeed":16},"Luna.Unity.DTO.UnityEngine.ParticleSystemModules.MainModule":{"duration":0,"loop":1,"prewarm":2,"startDelay":3,"startLifetime":4,"startSpeed":5,"startSize3D":6,"startSizeX":7,"startSizeY":8,"startSizeZ":9,"startRotation3D":10,"startRotationX":11,"startRotationY":12,"startRotationZ":13,"startColor":14,"gravityModifier":15,"simulationSpace":16,"customSimulationSpace":17,"simulationSpeed":19,"useUnscaledTime":20,"scalingMode":21,"playOnAwake":22,"maxParticles":23,"emitterVelocityMode":24,"stopAction":25},"Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve":{"mode":0,"curveMin":1,"curveMax":2,"curveMultiplier":3,"constantMin":4,"constantMax":5},"Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxGradient":{"mode":0,"gradientMin":1,"gradientMax":2,"colorMin":3,"colorMax":7},"Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.Gradient":{"mode":0,"colorKeys":1,"alphaKeys":2},"Luna.Unity.DTO.UnityEngine.ParticleSystemModules.ColorBySpeedModule":{"enabled":0,"color":1,"range":2},"Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.Data.GradientColorKey":{"color":0,"time":4},"Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.Data.GradientAlphaKey":{"alpha":0,"time":1},"Luna.Unity.DTO.UnityEngine.ParticleSystemModules.ColorOverLifetimeModule":{"enabled":0,"color":1},"Luna.Unity.DTO.UnityEngine.ParticleSystemModules.EmissionModule":{"enabled":0,"rateOverTime":1,"rateOverDistance":2,"bursts":3},"Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.Burst":{"count":0,"cycleCount":1,"minCount":2,"maxCount":3,"repeatInterval":4,"time":5},"Luna.Unity.DTO.UnityEngine.ParticleSystemModules.RotationBySpeedModule":{"enabled":0,"x":1,"y":2,"z":3,"separateAxes":4,"range":5},"Luna.Unity.DTO.UnityEngine.ParticleSystemModules.RotationOverLifetimeModule":{"enabled":0,"x":1,"y":2,"z":3,"separateAxes":4},"Luna.Unity.DTO.UnityEngine.ParticleSystemModules.ShapeModule":{"enabled":0,"shapeType":1,"randomDirectionAmount":2,"sphericalDirectionAmount":3,"randomPositionAmount":4,"alignToDirection":5,"radius":6,"radiusMode":7,"radiusSpread":8,"radiusSpeed":9,"radiusThickness":10,"angle":11,"length":12,"boxThickness":13,"meshShapeType":16,"mesh":17,"meshRenderer":19,"skinnedMeshRenderer":21,"useMeshMaterialIndex":23,"meshMaterialIndex":24,"useMeshColors":25,"normalOffset":26,"arc":27,"arcMode":28,"arcSpread":29,"arcSpeed":30,"donutRadius":31,"position":32,"rotation":35,"scale":38},"Luna.Unity.DTO.UnityEngine.ParticleSystemModules.SizeBySpeedModule":{"enabled":0,"x":1,"y":2,"z":3,"separateAxes":4,"range":5},"Luna.Unity.DTO.UnityEngine.ParticleSystemModules.SizeOverLifetimeModule":{"enabled":0,"x":1,"y":2,"z":3,"separateAxes":4},"Luna.Unity.DTO.UnityEngine.ParticleSystemModules.TextureSheetAnimationModule":{"enabled":0,"mode":1,"animation":2,"numTilesX":3,"numTilesY":4,"useRandomRow":5,"frameOverTime":6,"startFrame":7,"cycleCount":8,"rowIndex":9,"flipU":10,"flipV":11,"spriteCount":12,"sprites":13},"Luna.Unity.DTO.UnityEngine.ParticleSystemModules.VelocityOverLifetimeModule":{"enabled":0,"x":1,"y":2,"z":3,"radial":4,"speedModifier":5,"space":6,"orbitalX":7,"orbitalY":8,"orbitalZ":9,"orbitalOffsetX":10,"orbitalOffsetY":11,"orbitalOffsetZ":12},"Luna.Unity.DTO.UnityEngine.ParticleSystemModules.NoiseModule":{"enabled":0,"separateAxes":1,"strengthX":2,"strengthY":3,"strengthZ":4,"frequency":5,"damping":6,"octaveCount":7,"octaveMultiplier":8,"octaveScale":9,"quality":10,"scrollSpeed":11,"scrollSpeedMultiplier":12,"remapEnabled":13,"remapX":14,"remapY":15,"remapZ":16,"positionAmount":17,"rotationAmount":18,"sizeAmount":19},"Luna.Unity.DTO.UnityEngine.ParticleSystemModules.InheritVelocityModule":{"enabled":0,"mode":1,"curve":2},"Luna.Unity.DTO.UnityEngine.ParticleSystemModules.ForceOverLifetimeModule":{"enabled":0,"x":1,"y":2,"z":3,"space":4,"randomized":5},"Luna.Unity.DTO.UnityEngine.ParticleSystemModules.LimitVelocityOverLifetimeModule":{"enabled":0,"limit":1,"limitX":2,"limitY":3,"limitZ":4,"dampen":5,"separateAxes":6,"space":7,"drag":8,"multiplyDragByParticleSize":9,"multiplyDragByParticleVelocity":10},"Luna.Unity.DTO.UnityEngine.Components.ParticleSystemRenderer":{"mesh":0,"meshCount":2,"activeVertexStreamsCount":3,"alignment":4,"renderMode":5,"sortMode":6,"lengthScale":7,"velocityScale":8,"cameraVelocityScale":9,"normalDirection":10,"sortingFudge":11,"minParticleSize":12,"maxParticleSize":13,"pivot":14,"trailMaterial":17,"applyActiveColorSpace":19,"enabled":20,"sharedMaterial":21,"sharedMaterials":23,"receiveShadows":24,"shadowCastingMode":25,"sortingLayerID":26,"sortingOrder":27,"lightmapIndex":28,"lightmapSceneIndex":29,"lightmapScaleOffset":30,"lightProbeUsage":34,"reflectionProbeUsage":35},"Luna.Unity.DTO.UnityEngine.Components.AudioSource":{"clip":0,"outputAudioMixerGroup":2,"playOnAwake":4,"loop":5,"time":6,"volume":7,"pitch":8,"enabled":9},"Luna.Unity.DTO.UnityEngine.Components.SpriteRenderer":{"color":0,"sprite":4,"flipX":6,"flipY":7,"drawMode":8,"size":9,"tileMode":11,"adaptiveModeThreshold":12,"maskInteraction":13,"spriteSortPoint":14,"enabled":15,"sharedMaterial":16,"sharedMaterials":18,"receiveShadows":19,"shadowCastingMode":20,"sortingLayerID":21,"sortingOrder":22,"lightmapIndex":23,"lightmapSceneIndex":24,"lightmapScaleOffset":25,"lightProbeUsage":29,"reflectionProbeUsage":30},"Luna.Unity.DTO.UnityEngine.Components.Canvas":{"planeDistance":0,"referencePixelsPerUnit":1,"isFallbackOverlay":2,"renderMode":3,"renderOrder":4,"sortingLayerName":5,"sortingOrder":6,"scaleFactor":7,"worldCamera":8,"overrideSorting":10,"pixelPerfect":11,"targetDisplay":12,"overridePixelPerfect":13,"enabled":14},"Luna.Unity.DTO.UnityEngine.Components.CanvasRenderer":{"cullTransparentMesh":0},"Luna.Unity.DTO.UnityEngine.Components.Animator":{"animatorController":0,"avatar":2,"updateMode":4,"hasTransformHierarchy":5,"applyRootMotion":6,"humanBones":7,"enabled":8},"Luna.Unity.DTO.UnityEngine.Components.SkinnedMeshRenderer":{"sharedMesh":0,"bones":2,"updateWhenOffscreen":3,"localBounds":4,"rootBone":5,"blendShapesWeights":7,"enabled":8,"sharedMaterial":9,"sharedMaterials":11,"receiveShadows":12,"shadowCastingMode":13,"sortingLayerID":14,"sortingOrder":15,"lightmapIndex":16,"lightmapSceneIndex":17,"lightmapScaleOffset":18,"lightProbeUsage":22,"reflectionProbeUsage":23},"Luna.Unity.DTO.UnityEngine.Components.SkinnedMeshRenderer+BlendShapeWeight":{"weight":0},"Luna.Unity.DTO.UnityEngine.Scene.Scene":{"name":0,"index":1,"startup":2},"Luna.Unity.DTO.UnityEngine.Components.Light":{"type":0,"color":1,"cullingMask":5,"intensity":6,"range":7,"spotAngle":8,"shadows":9,"shadowNormalBias":10,"shadowBias":11,"shadowStrength":12,"shadowResolution":13,"lightmapBakeType":14,"renderMode":15,"cookie":16,"cookieSize":18,"shadowNearPlane":19,"occlusionMaskChannel":20,"isBaked":21,"mixedLightingMode":22,"enabled":23},"Luna.Unity.DTO.UnityEngine.Components.Camera":{"aspect":0,"orthographic":1,"orthographicSize":2,"backgroundColor":3,"nearClipPlane":7,"farClipPlane":8,"fieldOfView":9,"depth":10,"clearFlags":11,"cullingMask":12,"rect":13,"targetTexture":14,"usePhysicalProperties":16,"focalLength":17,"sensorSize":18,"lensShift":20,"gateFit":22,"commandBufferCount":23,"cameraType":24,"enabled":25},"Luna.Unity.DTO.UnityEngine.Components.CanvasGroup":{"m_Alpha":0,"m_Interactable":1,"m_BlocksRaycasts":2,"m_IgnoreParentGroups":3,"enabled":4},"Luna.Unity.DTO.UnityEngine.Assets.RenderSettings":{"ambientIntensity":0,"reflectionIntensity":1,"ambientMode":2,"ambientLight":3,"ambientSkyColor":7,"ambientGroundColor":11,"ambientEquatorColor":15,"fogColor":19,"fogEndDistance":23,"fogStartDistance":24,"fogDensity":25,"fog":26,"skybox":27,"fogMode":29,"lightmaps":30,"lightProbes":31,"lightmapsMode":32,"mixedBakeMode":33,"environmentLightingMode":34,"ambientProbe":35,"customReflection":36,"defaultReflection":38,"defaultReflectionMode":40,"defaultReflectionResolution":41,"sunLightObjectId":42,"pixelLightCount":43,"defaultReflectionHDR":44,"hasLightDataAsset":45,"hasManualGenerate":46},"Luna.Unity.DTO.UnityEngine.Assets.RenderSettings+Lightmap":{"lightmapColor":0,"lightmapDirection":2,"shadowMask":4},"Luna.Unity.DTO.UnityEngine.Assets.RenderSettings+LightProbes":{"bakedProbes":0,"positions":1,"hullRays":2,"tetrahedra":3,"neighbours":4,"matrices":5},"Luna.Unity.DTO.UnityEngine.Assets.Shader":{"ShaderCompilationErrors":0,"name":1,"guid":2,"shaderDefinedKeywords":3,"passes":4,"usePasses":5,"defaultParameterValues":6,"unityFallbackShader":7,"readDepth":9,"hasDepthOnlyPass":10,"isCreatedByShaderGraph":11,"disableBatching":12,"compiled":13},"Luna.Unity.DTO.UnityEngine.Assets.Shader+ShaderCompilationError":{"shaderName":0,"errorMessage":1},"Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass":{"id":0,"subShaderIndex":1,"name":2,"passType":3,"grabPassTextureName":4,"usePass":5,"zTest":6,"zWrite":7,"culling":8,"blending":9,"alphaBlending":10,"colorWriteMask":11,"offsetUnits":12,"offsetFactor":13,"stencilRef":14,"stencilReadMask":15,"stencilWriteMask":16,"stencilOp":17,"stencilOpFront":18,"stencilOpBack":19,"tags":20,"passDefinedKeywords":21,"passDefinedKeywordGroups":22,"variants":23,"excludedVariants":24,"hasDepthReader":25},"Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Value":{"val":0,"name":1},"Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Blending":{"src":0,"dst":1,"op":2},"Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+StencilOp":{"pass":0,"fail":1,"zFail":2,"comp":3},"Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Tag":{"name":0,"value":1},"Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+KeywordGroup":{"keywords":0,"hasDiscard":1},"Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Variant":{"passId":0,"subShaderIndex":1,"keywords":2,"vertexProgram":3,"fragmentProgram":4,"exportedForWebGl2":5,"readDepth":6},"Luna.Unity.DTO.UnityEngine.Assets.Shader+UsePass":{"shader":0,"pass":2},"Luna.Unity.DTO.UnityEngine.Assets.Shader+DefaultParameterValue":{"name":0,"type":1,"value":2,"textureValue":6,"shaderPropertyFlag":7},"Luna.Unity.DTO.UnityEngine.Textures.Sprite":{"name":0,"texture":1,"aabb":3,"vertices":4,"triangles":5,"textureRect":6,"packedRect":10,"border":14,"transparency":18,"bounds":19,"pixelsPerUnit":20,"textureWidth":21,"textureHeight":22,"nativeSize":23,"pivot":25,"textureRectOffset":27},"Luna.Unity.DTO.UnityEngine.Assets.AudioClip":{"name":0},"Luna.Unity.DTO.UnityEngine.Animation.Data.AnimationClip":{"name":0,"wrapMode":1,"isLooping":2,"length":3,"curves":4,"events":5,"halfPrecision":6,"_frameRate":7,"localBounds":8,"hasMuscleCurves":9,"clipMuscleConstant":10,"clipBindingConstant":11},"Luna.Unity.DTO.UnityEngine.Animation.Data.AnimationCurve":{"path":0,"hash":1,"componentType":2,"property":3,"keys":4,"objectReferenceKeys":5},"Luna.Unity.DTO.UnityEngine.Animation.Data.AnimationCurve+ObjectReferenceKey":{"time":0,"value":1},"Luna.Unity.DTO.UnityEngine.Animation.Data.AnimationEvent":{"functionName":0,"floatParameter":1,"intParameter":2,"stringParameter":3,"objectReferenceParameter":4,"time":6},"Luna.Unity.DTO.UnityEngine.Animation.Data.Bounds":{"center":0,"extends":3},"Luna.Unity.DTO.UnityEngine.Animation.Data.AnimationClip+AnimationClipBindingConstant":{"genericBindings":0,"pptrCurveMapping":1},"Luna.Unity.DTO.UnityEngine.Assets.Font":{"name":0,"ascent":1,"originalLineHeight":2,"fontSize":3,"characterInfo":4,"texture":5,"originalFontSize":7},"Luna.Unity.DTO.UnityEngine.Assets.Font+CharacterInfo":{"index":0,"advance":1,"bearing":2,"glyphWidth":3,"glyphHeight":4,"minX":5,"maxX":6,"minY":7,"maxY":8,"uvBottomLeftX":9,"uvBottomLeftY":10,"uvBottomRightX":11,"uvBottomRightY":12,"uvTopLeftX":13,"uvTopLeftY":14,"uvTopRightX":15,"uvTopRightY":16},"Luna.Unity.DTO.UnityEngine.Animation.Mecanim.AnimatorController":{"name":0,"layers":1,"parameters":2,"animationClips":3,"avatarUnsupported":4},"Luna.Unity.DTO.UnityEngine.Animation.Mecanim.AnimatorControllerLayer":{"name":0,"defaultWeight":1,"blendingMode":2,"avatarMask":3,"syncedLayerIndex":4,"syncedLayerAffectsTiming":5,"syncedLayers":6,"stateMachine":7},"Luna.Unity.DTO.UnityEngine.Animation.Mecanim.AnimatorStateMachine":{"id":0,"name":1,"path":2,"states":3,"machines":4,"entryStateTransitions":5,"exitStateTransitions":6,"anyStateTransitions":7,"defaultStateId":8},"Luna.Unity.DTO.UnityEngine.Animation.Mecanim.AnimatorState":{"id":0,"name":1,"cycleOffset":2,"cycleOffsetParameter":3,"cycleOffsetParameterActive":4,"mirror":5,"mirrorParameter":6,"mirrorParameterActive":7,"motionId":8,"nameHash":9,"fullPathHash":10,"speed":11,"speedParameter":12,"speedParameterActive":13,"tag":14,"tagHash":15,"writeDefaultValues":16,"behaviours":17,"transitions":18},"Luna.Unity.DTO.UnityEngine.Animation.Mecanim.AnimatorStateTransition":{"fullPath":0,"canTransitionToSelf":1,"duration":2,"exitTime":3,"hasExitTime":4,"hasFixedDuration":5,"interruptionSource":6,"offset":7,"orderedInterruption":8,"destinationStateId":9,"isExit":10,"mute":11,"solo":12,"conditions":13},"Luna.Unity.DTO.UnityEngine.Animation.Mecanim.AnimatorCondition":{"mode":0,"parameter":1,"threshold":2},"Luna.Unity.DTO.UnityEngine.Animation.Mecanim.AnimatorTransition":{"destinationStateId":0,"isExit":1,"mute":2,"solo":3,"conditions":4},"Luna.Unity.DTO.UnityEngine.Animation.Mecanim.AnimatorControllerParameter":{"defaultBool":0,"defaultFloat":1,"defaultInt":2,"name":3,"nameHash":4,"type":5},"Luna.Unity.DTO.UnityEngine.Assets.TextAsset":{"name":0,"bytes64":1,"data":2},"Luna.Unity.DTO.UnityEngine.Assets.Resources":{"files":0,"componentToPrefabIds":1},"Luna.Unity.DTO.UnityEngine.Assets.Resources+File":{"path":0,"unityObject":1},"Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings":{"scriptsExecutionOrder":0,"sortingLayers":1,"cullingLayers":2,"timeSettings":3,"physicsSettings":4,"physics2DSettings":5,"qualitySettings":6,"enableRealtimeShadows":7,"enableAutoInstancing":8,"enableStaticBatching":9,"enableDynamicBatching":10,"usePreservativeDynamicBatching":11,"lightmapEncodingQuality":12,"desiredColorSpace":13,"allTags":14},"Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+ScriptsExecutionOrder":{"name":0,"value":1},"Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+SortingLayer":{"id":0,"name":1,"value":2},"Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+CullingLayer":{"id":0,"name":1},"Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+TimeSettings":{"fixedDeltaTime":0,"maximumDeltaTime":1,"timeScale":2,"maximumParticleTimestep":3},"Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+PhysicsSettings":{"gravity":0,"defaultSolverIterations":3,"bounceThreshold":4,"autoSyncTransforms":5,"autoSimulation":6,"collisionMatrix":7},"Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+PhysicsSettings+CollisionMask":{"enabled":0,"layerId":1,"otherLayerId":2},"Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+Physics2DSettings":{"material":0,"gravity":2,"positionIterations":4,"velocityIterations":5,"velocityThreshold":6,"maxLinearCorrection":7,"maxAngularCorrection":8,"maxTranslationSpeed":9,"maxRotationSpeed":10,"baumgarteScale":11,"baumgarteTOIScale":12,"timeToSleep":13,"linearSleepTolerance":14,"angularSleepTolerance":15,"defaultContactOffset":16,"autoSimulation":17,"queriesHitTriggers":18,"queriesStartInColliders":19,"callbacksOnDisable":20,"reuseCollisionCallbacks":21,"autoSyncTransforms":22,"collisionMatrix":23},"Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+Physics2DSettings+CollisionMask":{"enabled":0,"layerId":1,"otherLayerId":2},"Luna.Unity.DTO.UnityEngine.Assets.QualitySettings":{"qualityLevels":0,"names":1,"shadows":2,"anisotropicFiltering":3,"antiAliasing":4,"lodBias":5,"shadowCascades":6,"shadowDistance":7,"shadowmaskMode":8,"shadowProjection":9,"shadowResolution":10,"softParticles":11,"softVegetation":12,"activeColorSpace":13,"desiredColorSpace":14,"masterTextureLimit":15,"maxQueuedFrames":16,"particleRaycastBudget":17,"pixelLightCount":18,"realtimeReflectionProbes":19,"shadowCascade2Split":20,"shadowCascade4Split":21,"streamingMipmapsActive":24,"vSyncCount":25,"asyncUploadBufferSize":26,"asyncUploadTimeSlice":27,"billboardsFaceCameraPosition":28,"shadowNearPlaneOffset":29,"streamingMipmapsMemoryBudget":30,"maximumLODLevel":31,"streamingMipmapsAddAllCameras":32,"streamingMipmapsMaxLevelReduction":33,"streamingMipmapsRenderersPerFrame":34,"resolutionScalingFixedDPIFactor":35,"streamingMipmapsMaxFileIORequests":36,"currentQualityLevel":37},"Luna.Unity.DTO.UnityEngine.Animation.Mecanim.Avatar":{"name":0,"tos":1,"constant":2,"isValid":3,"isHuman":4,"hasRootMotion":5},"Luna.Unity.DTO.UnityEngine.Animation.Mecanim.Avatar+TOSPair":{"hash":0,"path":1},"Luna.Unity.DTO.UnityEngine.Assets.Mesh+BlendShapeFrame":{"weight":0,"vertices":1,"normals":2,"tangents":3}}

Deserializers.requiredComponents = {"108":[109],"110":[109],"111":[109],"112":[109],"113":[109],"114":[109],"115":[47],"116":[82],"117":[118],"119":[118],"120":[118],"121":[118],"122":[118],"123":[118],"124":[118],"125":[126],"127":[126],"128":[126],"129":[126],"130":[126],"131":[126],"132":[126],"133":[126],"134":[126],"135":[126],"136":[126],"137":[126],"138":[126],"139":[82],"140":[5],"141":[142],"143":[142],"30":[9],"144":[9],"11":[5,9],"38":[9,32],"145":[9],"146":[32,9],"147":[5],"148":[32,9],"149":[9],"150":[9],"151":[9],"87":[30],"33":[32,9],"152":[9],"31":[30],"153":[9],"154":[9],"155":[9],"156":[9],"157":[9],"158":[9],"159":[9],"160":[9],"161":[9],"162":[32,9],"163":[9],"164":[9],"165":[9],"40":[9],"96":[32,9],"166":[9],"167":[168],"169":[168],"170":[168],"171":[168],"172":[82],"173":[82]}

Deserializers.types = ["UnityEngine.Shader","UnityEngine.Texture2D","UnityEngine.Transform","UnityEngine.MonoBehaviour","GamePlay.Roads.RoadSegment","UnityEngine.MeshRenderer","UnityEngine.MeshFilter","UnityEngine.Mesh","UnityEngine.Material","UnityEngine.RectTransform","UnityEngine.EventSystems.UIBehaviour","TMPro.TextMeshPro","TMPro.TMP_FontAsset","UnityEngine.ParticleSystem","UnityEngine.ParticleSystemRenderer","GamePlay.Weapons.WeaponUnit","GamePlay.ComponentSystems.MovementComponent","GamePlay.ComponentSystems.MoveVariable","GamePlay.ComponentSystems.AttackComponent","CurrencyDropItem","UnityEngine.AudioClip","UnityEngine.AudioSource","GamePlay.ComponentSystems.HitComponent","GamePlay.Effects.DebrisBlock","WeaponCraft.WeaponModifierGate","UnityEngine.SpriteRenderer","GamePlay.ComponentSystems.EffectComponent","GamePlay.HealthSystems.HealthComponent","HitTextFlyEffect","UnityEngine.Sprite","UnityEngine.Canvas","UnityEngine.UI.CanvasScaler","UnityEngine.CanvasRenderer","UnityEngine.UI.Image","WeaponCraft.GoldModifierGate","GamePlay.Components.OscillatorComponent","TMPro.TMP_SpriteAsset","GamePlay.Items.SwitchIncreaseGate","TMPro.TextMeshProUGUI","UnityEngine.GameObject","UnityEngine.UI.Slider","GamePlay.Enemies.EnemyUnit","GamePlay.AnimationSystems.AnimationComponent","UnityEngine.Animator","GamePlay.Effects.DropCurrencyEffect","UnityEditor.Animations.AnimatorController","UnityEngine.Avatar","UnityEngine.SkinnedMeshRenderer","FinishRaceTrigger","GamePlay.Items.CashTowerController","GamePlay.Effects.BlockDebrisController","NewEraTrigger","GamePlay.Items.CapacityIncreaseFactory","CapacityIncreasePillar","BrickFallSettings","BrickLayer","MilestoneOnMap","GamePlay.Characters.CharacterUnit","PlayerArmy.PlayerArmyEffectSystem","PlayerArmy.PlayerArmySystem","CharacterListDataSO","GamePlay.CollisionSystems.CollisionSystem","GamePlay.CombatSystems.CombatSystem","GamePlay.OscillationSystems.OscillationSystem","GamePlay.CombatSystems.EnemyProjectileSystem","GamePlay.Map.MapGenerator","MapDataSO","GamePlay.Map.MapContentGenerator","ContentDataSO","GameplayManager","GamePlayVariable","EraDataSO","GamePlay.Inputs.InputManager","PoolManager","GamePlay.Enemies.EnemyManager","GamePlay.Enemies.EnemyVariable","GamePlay.Managers.ConveyorManager","SoundManager","SoundDataSO","UnityEngine.Light","CameraManager","CameraFollow","UnityEngine.Camera","StaticCameraState","TrackPreviewCameraState","FollowPlayerCameraState","UnityEngine.AudioListener","UnityEngine.UI.GraphicRaycaster","LunaUIManager","UnityEngine.CanvasGroup","UnityEngine.UI.Button","GoldAmountText","WeaponCraft.WeaponCraftVisualSystem","WeaponCraft.WeaponCraftSystem","WeaponCraftConfigSO","UIParticle","UnityEngine.UI.Text","UnityEngine.Font","UICapacityBar","ImageSlider","WheelVariable","GamePlay.Characters.CharacterVariable","EvolutionVariable","GamePlay.ComponentSystems.AttackVariable","TMPro.TMP_Settings","TMPro.TMP_StyleSheet","UnityEngine.TextAsset","UnityEngine.AnimationClip","UnityEngine.AudioLowPassFilter","UnityEngine.AudioBehaviour","UnityEngine.AudioHighPassFilter","UnityEngine.AudioReverbFilter","UnityEngine.AudioDistortionFilter","UnityEngine.AudioEchoFilter","UnityEngine.AudioChorusFilter","UnityEngine.Cloth","UnityEngine.FlareLayer","UnityEngine.ConstantForce","UnityEngine.Rigidbody","UnityEngine.Joint","UnityEngine.HingeJoint","UnityEngine.SpringJoint","UnityEngine.FixedJoint","UnityEngine.CharacterJoint","UnityEngine.ConfigurableJoint","UnityEngine.CompositeCollider2D","UnityEngine.Rigidbody2D","UnityEngine.Joint2D","UnityEngine.AnchoredJoint2D","UnityEngine.SpringJoint2D","UnityEngine.DistanceJoint2D","UnityEngine.FrictionJoint2D","UnityEngine.HingeJoint2D","UnityEngine.RelativeJoint2D","UnityEngine.SliderJoint2D","UnityEngine.TargetJoint2D","UnityEngine.FixedJoint2D","UnityEngine.WheelJoint2D","UnityEngine.ConstantForce2D","UnityEngine.StreamingController","UnityEngine.TextMesh","UnityEngine.Tilemaps.TilemapRenderer","UnityEngine.Tilemaps.Tilemap","UnityEngine.Tilemaps.TilemapCollider2D","TMPro.TextContainer","TMPro.TMP_Dropdown","TMPro.TMP_SelectionCaret","TMPro.TMP_SubMesh","TMPro.TMP_SubMeshUI","TMPro.TMP_Text","UnityEngine.UI.Dropdown","UnityEngine.UI.Graphic","UnityEngine.UI.AspectRatioFitter","UnityEngine.UI.ContentSizeFitter","UnityEngine.UI.GridLayoutGroup","UnityEngine.UI.HorizontalLayoutGroup","UnityEngine.UI.HorizontalOrVerticalLayoutGroup","UnityEngine.UI.LayoutElement","UnityEngine.UI.LayoutGroup","UnityEngine.UI.VerticalLayoutGroup","UnityEngine.UI.Mask","UnityEngine.UI.MaskableGraphic","UnityEngine.UI.RawImage","UnityEngine.UI.RectMask2D","UnityEngine.UI.Scrollbar","UnityEngine.UI.ScrollRect","UnityEngine.UI.Toggle","UnityEngine.EventSystems.BaseInputModule","UnityEngine.EventSystems.EventSystem","UnityEngine.EventSystems.PointerInputModule","UnityEngine.EventSystems.StandaloneInputModule","UnityEngine.EventSystems.TouchInputModule","UnityEngine.EventSystems.Physics2DRaycaster","UnityEngine.EventSystems.PhysicsRaycaster"]

Deserializers.unityVersion = "2022.3.62f2";

Deserializers.productName = "PlayableBase";

Deserializers.lunaInitializationTime = "05/12/2026 01:47:19";

Deserializers.lunaDaysRunning = "1.3";

Deserializers.lunaVersion = "7.2.0";

Deserializers.lunaSHA = "ea08d29afe2968efcb8d91d5624f033c6485cc68";

Deserializers.creativeName = "Age_Evolution";

Deserializers.lunaAppID = "39342";

Deserializers.projectId = "63ccf8777b0e90446b06eab6c8eae0c6";

Deserializers.packagesInfo = "com.unity.textmeshpro: 3.0.6\ncom.unity.timeline: 1.7.7\ncom.unity.ugui: 1.0.0";

Deserializers.externalJsLibraries = "";

Deserializers.androidLink = ( typeof window !== "undefined")&&window.$environment.packageConfig.androidLink?window.$environment.packageConfig.androidLink:'Empty';

Deserializers.iosLink = ( typeof window !== "undefined")&&window.$environment.packageConfig.iosLink?window.$environment.packageConfig.iosLink:'Empty';

Deserializers.base64Enabled = "False";

Deserializers.minifyEnabled = "True";

Deserializers.isForceUncompressed = "False";

Deserializers.isAntiAliasingEnabled = "False";

Deserializers.isRuntimeAnalysisEnabledForCode = "False";

Deserializers.runtimeAnalysisExcludedClassesCount = "1757";

Deserializers.runtimeAnalysisExcludedMethodsCount = "4785";

Deserializers.runtimeAnalysisExcludedModules = "physics3d, physics2d, reflection";

Deserializers.isRuntimeAnalysisEnabledForShaders = "True";

Deserializers.isRealtimeShadowsEnabled = "False";

Deserializers.isLunaCompilerV2Used = "True";

Deserializers.companyName = "DefaultCompany";

Deserializers.buildPlatform = "StandaloneWindows64";

Deserializers.applicationIdentifier = "com.DefaultCompany.PlayableBase";

Deserializers.disableAntiAliasing = true;

Deserializers.graphicsConstraint = 24;

Deserializers.linearColorSpace = true;

Deserializers.buildID = "c856a6a9-40fd-4230-9216-249a82e988ed";

Deserializers.runtimeInitializeOnLoadInfos = [[["UnityEngine","Experimental","Rendering","ScriptableRuntimeReflectionSystemSettings","ScriptingDirtyReflectionSystemInstance"]],[["DG","Tweening","DOTween","RuntimeOnLoad"]],[],[],[]];

Deserializers.typeNameToIdMap = function(){ var i = 0; return Deserializers.types.reduce( function( res, item ) { res[ item ] = i++; return res; }, {} ) }()

