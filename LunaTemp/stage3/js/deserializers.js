var Deserializers = {}
Deserializers["UnityEngine.JointSpring"] = function (request, data, root) {
  var i2790 = root || request.c( 'UnityEngine.JointSpring' )
  var i2791 = data
  i2790.spring = i2791[0]
  i2790.damper = i2791[1]
  i2790.targetPosition = i2791[2]
  return i2790
}

Deserializers["UnityEngine.JointMotor"] = function (request, data, root) {
  var i2792 = root || request.c( 'UnityEngine.JointMotor' )
  var i2793 = data
  i2792.m_TargetVelocity = i2793[0]
  i2792.m_Force = i2793[1]
  i2792.m_FreeSpin = i2793[2]
  return i2792
}

Deserializers["UnityEngine.JointLimits"] = function (request, data, root) {
  var i2794 = root || request.c( 'UnityEngine.JointLimits' )
  var i2795 = data
  i2794.m_Min = i2795[0]
  i2794.m_Max = i2795[1]
  i2794.m_Bounciness = i2795[2]
  i2794.m_BounceMinVelocity = i2795[3]
  i2794.m_ContactDistance = i2795[4]
  i2794.minBounce = i2795[5]
  i2794.maxBounce = i2795[6]
  return i2794
}

Deserializers["UnityEngine.JointDrive"] = function (request, data, root) {
  var i2796 = root || request.c( 'UnityEngine.JointDrive' )
  var i2797 = data
  i2796.m_PositionSpring = i2797[0]
  i2796.m_PositionDamper = i2797[1]
  i2796.m_MaximumForce = i2797[2]
  i2796.m_UseAcceleration = i2797[3]
  return i2796
}

Deserializers["UnityEngine.SoftJointLimitSpring"] = function (request, data, root) {
  var i2798 = root || request.c( 'UnityEngine.SoftJointLimitSpring' )
  var i2799 = data
  i2798.m_Spring = i2799[0]
  i2798.m_Damper = i2799[1]
  return i2798
}

Deserializers["UnityEngine.SoftJointLimit"] = function (request, data, root) {
  var i2800 = root || request.c( 'UnityEngine.SoftJointLimit' )
  var i2801 = data
  i2800.m_Limit = i2801[0]
  i2800.m_Bounciness = i2801[1]
  i2800.m_ContactDistance = i2801[2]
  return i2800
}

Deserializers["UnityEngine.WheelFrictionCurve"] = function (request, data, root) {
  var i2802 = root || request.c( 'UnityEngine.WheelFrictionCurve' )
  var i2803 = data
  i2802.m_ExtremumSlip = i2803[0]
  i2802.m_ExtremumValue = i2803[1]
  i2802.m_AsymptoteSlip = i2803[2]
  i2802.m_AsymptoteValue = i2803[3]
  i2802.m_Stiffness = i2803[4]
  return i2802
}

Deserializers["UnityEngine.JointAngleLimits2D"] = function (request, data, root) {
  var i2804 = root || request.c( 'UnityEngine.JointAngleLimits2D' )
  var i2805 = data
  i2804.m_LowerAngle = i2805[0]
  i2804.m_UpperAngle = i2805[1]
  return i2804
}

Deserializers["UnityEngine.JointMotor2D"] = function (request, data, root) {
  var i2806 = root || request.c( 'UnityEngine.JointMotor2D' )
  var i2807 = data
  i2806.m_MotorSpeed = i2807[0]
  i2806.m_MaximumMotorTorque = i2807[1]
  return i2806
}

Deserializers["UnityEngine.JointSuspension2D"] = function (request, data, root) {
  var i2808 = root || request.c( 'UnityEngine.JointSuspension2D' )
  var i2809 = data
  i2808.m_DampingRatio = i2809[0]
  i2808.m_Frequency = i2809[1]
  i2808.m_Angle = i2809[2]
  return i2808
}

Deserializers["UnityEngine.JointTranslationLimits2D"] = function (request, data, root) {
  var i2810 = root || request.c( 'UnityEngine.JointTranslationLimits2D' )
  var i2811 = data
  i2810.m_LowerTranslation = i2811[0]
  i2810.m_UpperTranslation = i2811[1]
  return i2810
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Mesh"] = function (request, data, root) {
  var i2812 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Mesh' )
  var i2813 = data
  i2812.name = i2813[0]
  i2812.halfPrecision = !!i2813[1]
  i2812.useSimplification = !!i2813[2]
  i2812.useUInt32IndexFormat = !!i2813[3]
  i2812.vertexCount = i2813[4]
  i2812.aabb = i2813[5]
  var i2815 = i2813[6]
  var i2814 = []
  for(var i = 0; i < i2815.length; i += 1) {
    i2814.push( !!i2815[i + 0] );
  }
  i2812.streams = i2814
  i2812.vertices = i2813[7]
  var i2817 = i2813[8]
  var i2816 = []
  for(var i = 0; i < i2817.length; i += 1) {
    i2816.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.Mesh+SubMesh', i2817[i + 0]) );
  }
  i2812.subMeshes = i2816
  var i2819 = i2813[9]
  var i2818 = []
  for(var i = 0; i < i2819.length; i += 16) {
    i2818.push( new pc.Mat4().setData(i2819[i + 0], i2819[i + 1], i2819[i + 2], i2819[i + 3],  i2819[i + 4], i2819[i + 5], i2819[i + 6], i2819[i + 7],  i2819[i + 8], i2819[i + 9], i2819[i + 10], i2819[i + 11],  i2819[i + 12], i2819[i + 13], i2819[i + 14], i2819[i + 15]) );
  }
  i2812.bindposes = i2818
  var i2821 = i2813[10]
  var i2820 = []
  for(var i = 0; i < i2821.length; i += 1) {
    i2820.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.Mesh+BlendShape', i2821[i + 0]) );
  }
  i2812.blendShapes = i2820
  return i2812
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Mesh+SubMesh"] = function (request, data, root) {
  var i2826 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Mesh+SubMesh' )
  var i2827 = data
  i2826.triangles = i2827[0]
  return i2826
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Mesh+BlendShape"] = function (request, data, root) {
  var i2832 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Mesh+BlendShape' )
  var i2833 = data
  i2832.name = i2833[0]
  var i2835 = i2833[1]
  var i2834 = []
  for(var i = 0; i < i2835.length; i += 1) {
    i2834.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.Mesh+BlendShapeFrame', i2835[i + 0]) );
  }
  i2832.frames = i2834
  return i2832
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Material"] = function (request, data, root) {
  var i2836 = root || new pc.UnityMaterial()
  var i2837 = data
  i2836.name = i2837[0]
  request.r(i2837[1], i2837[2], 0, i2836, 'shader')
  i2836.renderQueue = i2837[3]
  i2836.enableInstancing = !!i2837[4]
  var i2839 = i2837[5]
  var i2838 = []
  for(var i = 0; i < i2839.length; i += 1) {
    i2838.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.Material+FloatParameter', i2839[i + 0]) );
  }
  i2836.floatParameters = i2838
  var i2841 = i2837[6]
  var i2840 = []
  for(var i = 0; i < i2841.length; i += 1) {
    i2840.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.Material+ColorParameter', i2841[i + 0]) );
  }
  i2836.colorParameters = i2840
  var i2843 = i2837[7]
  var i2842 = []
  for(var i = 0; i < i2843.length; i += 1) {
    i2842.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.Material+VectorParameter', i2843[i + 0]) );
  }
  i2836.vectorParameters = i2842
  var i2845 = i2837[8]
  var i2844 = []
  for(var i = 0; i < i2845.length; i += 1) {
    i2844.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.Material+TextureParameter', i2845[i + 0]) );
  }
  i2836.textureParameters = i2844
  var i2847 = i2837[9]
  var i2846 = []
  for(var i = 0; i < i2847.length; i += 1) {
    i2846.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.Material+MaterialFlag', i2847[i + 0]) );
  }
  i2836.materialFlags = i2846
  return i2836
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Material+FloatParameter"] = function (request, data, root) {
  var i2850 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Material+FloatParameter' )
  var i2851 = data
  i2850.name = i2851[0]
  i2850.value = i2851[1]
  return i2850
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Material+ColorParameter"] = function (request, data, root) {
  var i2854 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Material+ColorParameter' )
  var i2855 = data
  i2854.name = i2855[0]
  i2854.value = new pc.Color(i2855[1], i2855[2], i2855[3], i2855[4])
  return i2854
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Material+VectorParameter"] = function (request, data, root) {
  var i2858 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Material+VectorParameter' )
  var i2859 = data
  i2858.name = i2859[0]
  i2858.value = new pc.Vec4( i2859[1], i2859[2], i2859[3], i2859[4] )
  return i2858
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Material+TextureParameter"] = function (request, data, root) {
  var i2862 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Material+TextureParameter' )
  var i2863 = data
  i2862.name = i2863[0]
  request.r(i2863[1], i2863[2], 0, i2862, 'value')
  return i2862
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Material+MaterialFlag"] = function (request, data, root) {
  var i2866 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Material+MaterialFlag' )
  var i2867 = data
  i2866.name = i2867[0]
  i2866.enabled = !!i2867[1]
  return i2866
}

Deserializers["Luna.Unity.DTO.UnityEngine.Textures.Texture2D"] = function (request, data, root) {
  var i2868 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Textures.Texture2D' )
  var i2869 = data
  i2868.name = i2869[0]
  i2868.width = i2869[1]
  i2868.height = i2869[2]
  i2868.mipmapCount = i2869[3]
  i2868.anisoLevel = i2869[4]
  i2868.filterMode = i2869[5]
  i2868.hdr = !!i2869[6]
  i2868.format = i2869[7]
  i2868.wrapMode = i2869[8]
  i2868.alphaIsTransparency = !!i2869[9]
  i2868.alphaSource = i2869[10]
  i2868.graphicsFormat = i2869[11]
  i2868.sRGBTexture = !!i2869[12]
  i2868.desiredColorSpace = i2869[13]
  i2868.wrapU = i2869[14]
  i2868.wrapV = i2869[15]
  return i2868
}

Deserializers["Luna.Unity.DTO.UnityEngine.Components.Transform"] = function (request, data, root) {
  var i2870 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Components.Transform' )
  var i2871 = data
  i2870.position = new pc.Vec3( i2871[0], i2871[1], i2871[2] )
  i2870.scale = new pc.Vec3( i2871[3], i2871[4], i2871[5] )
  i2870.rotation = new pc.Quat(i2871[6], i2871[7], i2871[8], i2871[9])
  return i2870
}

Deserializers["GamePlay.Roads.RoadSegment"] = function (request, data, root) {
  var i2872 = root || request.c( 'GamePlay.Roads.RoadSegment' )
  var i2873 = data
  request.r(i2873[0], i2873[1], 0, i2872, 'conveyorMeshRenderer')
  i2872.scrollSpeed = i2873[2]
  request.r(i2873[3], i2873[4], 0, i2872, 'meshRenderer')
  request.r(i2873[5], i2873[6], 0, i2872, 'content')
  request.r(i2873[7], i2873[8], 0, i2872, 'finish')
  request.r(i2873[9], i2873[10], 0, i2872, 'totalSegment')
  request.r(i2873[11], i2873[12], 0, i2872, 'middlePoint')
  i2872.autoUpdateOnValidate = !!i2873[13]
  request.r(i2873[14], i2873[15], 0, i2872, 'entryPoint')
  request.r(i2873[16], i2873[17], 0, i2872, 'exitPoint')
  i2872.contentLength = i2873[18]
  i2872.finishLength = i2873[19]
  request.r(i2873[20], i2873[21], 0, i2872, '_transform')
  i2872._entityType = i2873[22]
  return i2872
}

Deserializers["Luna.Unity.DTO.UnityEngine.Components.MeshFilter"] = function (request, data, root) {
  var i2874 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Components.MeshFilter' )
  var i2875 = data
  request.r(i2875[0], i2875[1], 0, i2874, 'sharedMesh')
  return i2874
}

Deserializers["Luna.Unity.DTO.UnityEngine.Components.MeshRenderer"] = function (request, data, root) {
  var i2876 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Components.MeshRenderer' )
  var i2877 = data
  request.r(i2877[0], i2877[1], 0, i2876, 'additionalVertexStreams')
  i2876.enabled = !!i2877[2]
  request.r(i2877[3], i2877[4], 0, i2876, 'sharedMaterial')
  var i2879 = i2877[5]
  var i2878 = []
  for(var i = 0; i < i2879.length; i += 2) {
  request.r(i2879[i + 0], i2879[i + 1], 2, i2878, '')
  }
  i2876.sharedMaterials = i2878
  i2876.receiveShadows = !!i2877[6]
  i2876.shadowCastingMode = i2877[7]
  i2876.sortingLayerID = i2877[8]
  i2876.sortingOrder = i2877[9]
  i2876.lightmapIndex = i2877[10]
  i2876.lightmapSceneIndex = i2877[11]
  i2876.lightmapScaleOffset = new pc.Vec4( i2877[12], i2877[13], i2877[14], i2877[15] )
  i2876.lightProbeUsage = i2877[16]
  i2876.reflectionProbeUsage = i2877[17]
  return i2876
}

Deserializers["Luna.Unity.DTO.UnityEngine.Scene.GameObject"] = function (request, data, root) {
  var i2882 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Scene.GameObject' )
  var i2883 = data
  i2882.name = i2883[0]
  i2882.tagId = i2883[1]
  i2882.enabled = !!i2883[2]
  i2882.isStatic = !!i2883[3]
  i2882.layer = i2883[4]
  return i2882
}

Deserializers["Luna.Unity.DTO.UnityEngine.Components.RectTransform"] = function (request, data, root) {
  var i2884 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Components.RectTransform' )
  var i2885 = data
  i2884.pivot = new pc.Vec2( i2885[0], i2885[1] )
  i2884.anchorMin = new pc.Vec2( i2885[2], i2885[3] )
  i2884.anchorMax = new pc.Vec2( i2885[4], i2885[5] )
  i2884.sizeDelta = new pc.Vec2( i2885[6], i2885[7] )
  i2884.anchoredPosition3D = new pc.Vec3( i2885[8], i2885[9], i2885[10] )
  i2884.rotation = new pc.Quat(i2885[11], i2885[12], i2885[13], i2885[14])
  i2884.scale = new pc.Vec3( i2885[15], i2885[16], i2885[17] )
  return i2884
}

Deserializers["TMPro.TextMeshPro"] = function (request, data, root) {
  var i2886 = root || request.c( 'TMPro.TextMeshPro' )
  var i2887 = data
  i2886._SortingLayer = i2887[0]
  i2886._SortingLayerID = i2887[1]
  i2886._SortingOrder = i2887[2]
  i2886.m_hasFontAssetChanged = !!i2887[3]
  request.r(i2887[4], i2887[5], 0, i2886, 'm_renderer')
  i2886.m_maskType = i2887[6]
  i2886.m_text = i2887[7]
  i2886.m_isRightToLeft = !!i2887[8]
  request.r(i2887[9], i2887[10], 0, i2886, 'm_fontAsset')
  request.r(i2887[11], i2887[12], 0, i2886, 'm_sharedMaterial')
  var i2889 = i2887[13]
  var i2888 = []
  for(var i = 0; i < i2889.length; i += 2) {
  request.r(i2889[i + 0], i2889[i + 1], 2, i2888, '')
  }
  i2886.m_fontSharedMaterials = i2888
  request.r(i2887[14], i2887[15], 0, i2886, 'm_fontMaterial')
  var i2891 = i2887[16]
  var i2890 = []
  for(var i = 0; i < i2891.length; i += 2) {
  request.r(i2891[i + 0], i2891[i + 1], 2, i2890, '')
  }
  i2886.m_fontMaterials = i2890
  i2886.m_fontColor32 = UnityEngine.Color32.ConstructColor(i2887[17], i2887[18], i2887[19], i2887[20])
  i2886.m_fontColor = new pc.Color(i2887[21], i2887[22], i2887[23], i2887[24])
  i2886.m_enableVertexGradient = !!i2887[25]
  i2886.m_colorMode = i2887[26]
  i2886.m_fontColorGradient = request.d('TMPro.VertexGradient', i2887[27], i2886.m_fontColorGradient)
  request.r(i2887[28], i2887[29], 0, i2886, 'm_fontColorGradientPreset')
  request.r(i2887[30], i2887[31], 0, i2886, 'm_spriteAsset')
  i2886.m_tintAllSprites = !!i2887[32]
  request.r(i2887[33], i2887[34], 0, i2886, 'm_StyleSheet')
  i2886.m_TextStyleHashCode = i2887[35]
  i2886.m_overrideHtmlColors = !!i2887[36]
  i2886.m_faceColor = UnityEngine.Color32.ConstructColor(i2887[37], i2887[38], i2887[39], i2887[40])
  i2886.m_fontSize = i2887[41]
  i2886.m_fontSizeBase = i2887[42]
  i2886.m_fontWeight = i2887[43]
  i2886.m_enableAutoSizing = !!i2887[44]
  i2886.m_fontSizeMin = i2887[45]
  i2886.m_fontSizeMax = i2887[46]
  i2886.m_fontStyle = i2887[47]
  i2886.m_HorizontalAlignment = i2887[48]
  i2886.m_VerticalAlignment = i2887[49]
  i2886.m_textAlignment = i2887[50]
  i2886.m_characterSpacing = i2887[51]
  i2886.m_wordSpacing = i2887[52]
  i2886.m_lineSpacing = i2887[53]
  i2886.m_lineSpacingMax = i2887[54]
  i2886.m_paragraphSpacing = i2887[55]
  i2886.m_charWidthMaxAdj = i2887[56]
  i2886.m_enableWordWrapping = !!i2887[57]
  i2886.m_wordWrappingRatios = i2887[58]
  i2886.m_overflowMode = i2887[59]
  request.r(i2887[60], i2887[61], 0, i2886, 'm_linkedTextComponent')
  request.r(i2887[62], i2887[63], 0, i2886, 'parentLinkedComponent')
  i2886.m_enableKerning = !!i2887[64]
  i2886.m_enableExtraPadding = !!i2887[65]
  i2886.checkPaddingRequired = !!i2887[66]
  i2886.m_isRichText = !!i2887[67]
  i2886.m_parseCtrlCharacters = !!i2887[68]
  i2886.m_isOrthographic = !!i2887[69]
  i2886.m_isCullingEnabled = !!i2887[70]
  i2886.m_horizontalMapping = i2887[71]
  i2886.m_verticalMapping = i2887[72]
  i2886.m_uvLineOffset = i2887[73]
  i2886.m_geometrySortingOrder = i2887[74]
  i2886.m_IsTextObjectScaleStatic = !!i2887[75]
  i2886.m_VertexBufferAutoSizeReduction = !!i2887[76]
  i2886.m_useMaxVisibleDescender = !!i2887[77]
  i2886.m_pageToDisplay = i2887[78]
  i2886.m_margin = new pc.Vec4( i2887[79], i2887[80], i2887[81], i2887[82] )
  i2886.m_isUsingLegacyAnimationComponent = !!i2887[83]
  i2886.m_isVolumetricText = !!i2887[84]
  request.r(i2887[85], i2887[86], 0, i2886, 'm_Material')
  i2886.m_Maskable = !!i2887[87]
  i2886.m_Color = new pc.Color(i2887[88], i2887[89], i2887[90], i2887[91])
  i2886.m_RaycastTarget = !!i2887[92]
  i2886.m_RaycastPadding = new pc.Vec4( i2887[93], i2887[94], i2887[95], i2887[96] )
  return i2886
}

Deserializers["TMPro.VertexGradient"] = function (request, data, root) {
  var i2892 = root || request.c( 'TMPro.VertexGradient' )
  var i2893 = data
  i2892.topLeft = new pc.Color(i2893[0], i2893[1], i2893[2], i2893[3])
  i2892.topRight = new pc.Color(i2893[4], i2893[5], i2893[6], i2893[7])
  i2892.bottomLeft = new pc.Color(i2893[8], i2893[9], i2893[10], i2893[11])
  i2892.bottomRight = new pc.Color(i2893[12], i2893[13], i2893[14], i2893[15])
  return i2892
}

Deserializers["Luna.Unity.DTO.UnityEngine.Components.ParticleSystem"] = function (request, data, root) {
  var i2894 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Components.ParticleSystem' )
  var i2895 = data
  i2894.main = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemModules.MainModule', i2895[0], i2894.main)
  i2894.colorBySpeed = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemModules.ColorBySpeedModule', i2895[1], i2894.colorBySpeed)
  i2894.colorOverLifetime = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemModules.ColorOverLifetimeModule', i2895[2], i2894.colorOverLifetime)
  i2894.emission = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemModules.EmissionModule', i2895[3], i2894.emission)
  i2894.rotationBySpeed = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemModules.RotationBySpeedModule', i2895[4], i2894.rotationBySpeed)
  i2894.rotationOverLifetime = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemModules.RotationOverLifetimeModule', i2895[5], i2894.rotationOverLifetime)
  i2894.shape = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemModules.ShapeModule', i2895[6], i2894.shape)
  i2894.sizeBySpeed = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemModules.SizeBySpeedModule', i2895[7], i2894.sizeBySpeed)
  i2894.sizeOverLifetime = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemModules.SizeOverLifetimeModule', i2895[8], i2894.sizeOverLifetime)
  i2894.textureSheetAnimation = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemModules.TextureSheetAnimationModule', i2895[9], i2894.textureSheetAnimation)
  i2894.velocityOverLifetime = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemModules.VelocityOverLifetimeModule', i2895[10], i2894.velocityOverLifetime)
  i2894.noise = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemModules.NoiseModule', i2895[11], i2894.noise)
  i2894.inheritVelocity = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemModules.InheritVelocityModule', i2895[12], i2894.inheritVelocity)
  i2894.forceOverLifetime = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemModules.ForceOverLifetimeModule', i2895[13], i2894.forceOverLifetime)
  i2894.limitVelocityOverLifetime = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemModules.LimitVelocityOverLifetimeModule', i2895[14], i2894.limitVelocityOverLifetime)
  i2894.useAutoRandomSeed = !!i2895[15]
  i2894.randomSeed = i2895[16]
  return i2894
}

Deserializers["Luna.Unity.DTO.UnityEngine.ParticleSystemModules.MainModule"] = function (request, data, root) {
  var i2896 = root || new pc.ParticleSystemMain()
  var i2897 = data
  i2896.duration = i2897[0]
  i2896.loop = !!i2897[1]
  i2896.prewarm = !!i2897[2]
  i2896.startDelay = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i2897[3], i2896.startDelay)
  i2896.startLifetime = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i2897[4], i2896.startLifetime)
  i2896.startSpeed = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i2897[5], i2896.startSpeed)
  i2896.startSize3D = !!i2897[6]
  i2896.startSizeX = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i2897[7], i2896.startSizeX)
  i2896.startSizeY = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i2897[8], i2896.startSizeY)
  i2896.startSizeZ = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i2897[9], i2896.startSizeZ)
  i2896.startRotation3D = !!i2897[10]
  i2896.startRotationX = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i2897[11], i2896.startRotationX)
  i2896.startRotationY = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i2897[12], i2896.startRotationY)
  i2896.startRotationZ = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i2897[13], i2896.startRotationZ)
  i2896.startColor = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxGradient', i2897[14], i2896.startColor)
  i2896.gravityModifier = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i2897[15], i2896.gravityModifier)
  i2896.simulationSpace = i2897[16]
  request.r(i2897[17], i2897[18], 0, i2896, 'customSimulationSpace')
  i2896.simulationSpeed = i2897[19]
  i2896.useUnscaledTime = !!i2897[20]
  i2896.scalingMode = i2897[21]
  i2896.playOnAwake = !!i2897[22]
  i2896.maxParticles = i2897[23]
  i2896.emitterVelocityMode = i2897[24]
  i2896.stopAction = i2897[25]
  return i2896
}

Deserializers["Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve"] = function (request, data, root) {
  var i2898 = root || new pc.MinMaxCurve()
  var i2899 = data
  i2898.mode = i2899[0]
  i2898.curveMin = new pc.AnimationCurve( { keys_flow: i2899[1] } )
  i2898.curveMax = new pc.AnimationCurve( { keys_flow: i2899[2] } )
  i2898.curveMultiplier = i2899[3]
  i2898.constantMin = i2899[4]
  i2898.constantMax = i2899[5]
  return i2898
}

Deserializers["Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxGradient"] = function (request, data, root) {
  var i2900 = root || new pc.MinMaxGradient()
  var i2901 = data
  i2900.mode = i2901[0]
  i2900.gradientMin = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.Gradient', i2901[1], i2900.gradientMin)
  i2900.gradientMax = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.Gradient', i2901[2], i2900.gradientMax)
  i2900.colorMin = new pc.Color(i2901[3], i2901[4], i2901[5], i2901[6])
  i2900.colorMax = new pc.Color(i2901[7], i2901[8], i2901[9], i2901[10])
  return i2900
}

Deserializers["Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.Gradient"] = function (request, data, root) {
  var i2902 = root || request.c( 'Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.Gradient' )
  var i2903 = data
  i2902.mode = i2903[0]
  var i2905 = i2903[1]
  var i2904 = []
  for(var i = 0; i < i2905.length; i += 1) {
    i2904.push( request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.Data.GradientColorKey', i2905[i + 0]) );
  }
  i2902.colorKeys = i2904
  var i2907 = i2903[2]
  var i2906 = []
  for(var i = 0; i < i2907.length; i += 1) {
    i2906.push( request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.Data.GradientAlphaKey', i2907[i + 0]) );
  }
  i2902.alphaKeys = i2906
  return i2902
}

Deserializers["Luna.Unity.DTO.UnityEngine.ParticleSystemModules.ColorBySpeedModule"] = function (request, data, root) {
  var i2908 = root || new pc.ParticleSystemColorBySpeed()
  var i2909 = data
  i2908.enabled = !!i2909[0]
  i2908.color = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxGradient', i2909[1], i2908.color)
  i2908.range = new pc.Vec2( i2909[2], i2909[3] )
  return i2908
}

Deserializers["Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.Data.GradientColorKey"] = function (request, data, root) {
  var i2912 = root || request.c( 'Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.Data.GradientColorKey' )
  var i2913 = data
  i2912.color = new pc.Color(i2913[0], i2913[1], i2913[2], i2913[3])
  i2912.time = i2913[4]
  return i2912
}

Deserializers["Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.Data.GradientAlphaKey"] = function (request, data, root) {
  var i2916 = root || request.c( 'Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.Data.GradientAlphaKey' )
  var i2917 = data
  i2916.alpha = i2917[0]
  i2916.time = i2917[1]
  return i2916
}

Deserializers["Luna.Unity.DTO.UnityEngine.ParticleSystemModules.ColorOverLifetimeModule"] = function (request, data, root) {
  var i2918 = root || new pc.ParticleSystemColorOverLifetime()
  var i2919 = data
  i2918.enabled = !!i2919[0]
  i2918.color = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxGradient', i2919[1], i2918.color)
  return i2918
}

Deserializers["Luna.Unity.DTO.UnityEngine.ParticleSystemModules.EmissionModule"] = function (request, data, root) {
  var i2920 = root || new pc.ParticleSystemEmitter()
  var i2921 = data
  i2920.enabled = !!i2921[0]
  i2920.rateOverTime = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i2921[1], i2920.rateOverTime)
  i2920.rateOverDistance = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i2921[2], i2920.rateOverDistance)
  var i2923 = i2921[3]
  var i2922 = []
  for(var i = 0; i < i2923.length; i += 1) {
    i2922.push( request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.Burst', i2923[i + 0]) );
  }
  i2920.bursts = i2922
  return i2920
}

Deserializers["Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.Burst"] = function (request, data, root) {
  var i2926 = root || new pc.ParticleSystemBurst()
  var i2927 = data
  i2926.count = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i2927[0], i2926.count)
  i2926.cycleCount = i2927[1]
  i2926.minCount = i2927[2]
  i2926.maxCount = i2927[3]
  i2926.repeatInterval = i2927[4]
  i2926.time = i2927[5]
  return i2926
}

Deserializers["Luna.Unity.DTO.UnityEngine.ParticleSystemModules.RotationBySpeedModule"] = function (request, data, root) {
  var i2928 = root || new pc.ParticleSystemRotationBySpeed()
  var i2929 = data
  i2928.enabled = !!i2929[0]
  i2928.x = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i2929[1], i2928.x)
  i2928.y = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i2929[2], i2928.y)
  i2928.z = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i2929[3], i2928.z)
  i2928.separateAxes = !!i2929[4]
  i2928.range = new pc.Vec2( i2929[5], i2929[6] )
  return i2928
}

Deserializers["Luna.Unity.DTO.UnityEngine.ParticleSystemModules.RotationOverLifetimeModule"] = function (request, data, root) {
  var i2930 = root || new pc.ParticleSystemRotationOverLifetime()
  var i2931 = data
  i2930.enabled = !!i2931[0]
  i2930.x = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i2931[1], i2930.x)
  i2930.y = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i2931[2], i2930.y)
  i2930.z = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i2931[3], i2930.z)
  i2930.separateAxes = !!i2931[4]
  return i2930
}

Deserializers["Luna.Unity.DTO.UnityEngine.ParticleSystemModules.ShapeModule"] = function (request, data, root) {
  var i2932 = root || new pc.ParticleSystemShape()
  var i2933 = data
  i2932.enabled = !!i2933[0]
  i2932.shapeType = i2933[1]
  i2932.randomDirectionAmount = i2933[2]
  i2932.sphericalDirectionAmount = i2933[3]
  i2932.randomPositionAmount = i2933[4]
  i2932.alignToDirection = !!i2933[5]
  i2932.radius = i2933[6]
  i2932.radiusMode = i2933[7]
  i2932.radiusSpread = i2933[8]
  i2932.radiusSpeed = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i2933[9], i2932.radiusSpeed)
  i2932.radiusThickness = i2933[10]
  i2932.angle = i2933[11]
  i2932.length = i2933[12]
  i2932.boxThickness = new pc.Vec3( i2933[13], i2933[14], i2933[15] )
  i2932.meshShapeType = i2933[16]
  request.r(i2933[17], i2933[18], 0, i2932, 'mesh')
  request.r(i2933[19], i2933[20], 0, i2932, 'meshRenderer')
  request.r(i2933[21], i2933[22], 0, i2932, 'skinnedMeshRenderer')
  i2932.useMeshMaterialIndex = !!i2933[23]
  i2932.meshMaterialIndex = i2933[24]
  i2932.useMeshColors = !!i2933[25]
  i2932.normalOffset = i2933[26]
  i2932.arc = i2933[27]
  i2932.arcMode = i2933[28]
  i2932.arcSpread = i2933[29]
  i2932.arcSpeed = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i2933[30], i2932.arcSpeed)
  i2932.donutRadius = i2933[31]
  i2932.position = new pc.Vec3( i2933[32], i2933[33], i2933[34] )
  i2932.rotation = new pc.Vec3( i2933[35], i2933[36], i2933[37] )
  i2932.scale = new pc.Vec3( i2933[38], i2933[39], i2933[40] )
  return i2932
}

Deserializers["Luna.Unity.DTO.UnityEngine.ParticleSystemModules.SizeBySpeedModule"] = function (request, data, root) {
  var i2934 = root || new pc.ParticleSystemSizeBySpeed()
  var i2935 = data
  i2934.enabled = !!i2935[0]
  i2934.x = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i2935[1], i2934.x)
  i2934.y = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i2935[2], i2934.y)
  i2934.z = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i2935[3], i2934.z)
  i2934.separateAxes = !!i2935[4]
  i2934.range = new pc.Vec2( i2935[5], i2935[6] )
  return i2934
}

Deserializers["Luna.Unity.DTO.UnityEngine.ParticleSystemModules.SizeOverLifetimeModule"] = function (request, data, root) {
  var i2936 = root || new pc.ParticleSystemSizeOverLifetime()
  var i2937 = data
  i2936.enabled = !!i2937[0]
  i2936.x = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i2937[1], i2936.x)
  i2936.y = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i2937[2], i2936.y)
  i2936.z = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i2937[3], i2936.z)
  i2936.separateAxes = !!i2937[4]
  return i2936
}

Deserializers["Luna.Unity.DTO.UnityEngine.ParticleSystemModules.TextureSheetAnimationModule"] = function (request, data, root) {
  var i2938 = root || new pc.ParticleSystemTextureSheetAnimation()
  var i2939 = data
  i2938.enabled = !!i2939[0]
  i2938.mode = i2939[1]
  i2938.animation = i2939[2]
  i2938.numTilesX = i2939[3]
  i2938.numTilesY = i2939[4]
  i2938.useRandomRow = !!i2939[5]
  i2938.frameOverTime = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i2939[6], i2938.frameOverTime)
  i2938.startFrame = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i2939[7], i2938.startFrame)
  i2938.cycleCount = i2939[8]
  i2938.rowIndex = i2939[9]
  i2938.flipU = i2939[10]
  i2938.flipV = i2939[11]
  i2938.spriteCount = i2939[12]
  var i2941 = i2939[13]
  var i2940 = []
  for(var i = 0; i < i2941.length; i += 2) {
  request.r(i2941[i + 0], i2941[i + 1], 2, i2940, '')
  }
  i2938.sprites = i2940
  return i2938
}

Deserializers["Luna.Unity.DTO.UnityEngine.ParticleSystemModules.VelocityOverLifetimeModule"] = function (request, data, root) {
  var i2944 = root || new pc.ParticleSystemVelocityOverLifetime()
  var i2945 = data
  i2944.enabled = !!i2945[0]
  i2944.x = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i2945[1], i2944.x)
  i2944.y = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i2945[2], i2944.y)
  i2944.z = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i2945[3], i2944.z)
  i2944.radial = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i2945[4], i2944.radial)
  i2944.speedModifier = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i2945[5], i2944.speedModifier)
  i2944.space = i2945[6]
  i2944.orbitalX = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i2945[7], i2944.orbitalX)
  i2944.orbitalY = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i2945[8], i2944.orbitalY)
  i2944.orbitalZ = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i2945[9], i2944.orbitalZ)
  i2944.orbitalOffsetX = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i2945[10], i2944.orbitalOffsetX)
  i2944.orbitalOffsetY = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i2945[11], i2944.orbitalOffsetY)
  i2944.orbitalOffsetZ = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i2945[12], i2944.orbitalOffsetZ)
  return i2944
}

Deserializers["Luna.Unity.DTO.UnityEngine.ParticleSystemModules.NoiseModule"] = function (request, data, root) {
  var i2946 = root || new pc.ParticleSystemNoise()
  var i2947 = data
  i2946.enabled = !!i2947[0]
  i2946.separateAxes = !!i2947[1]
  i2946.strengthX = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i2947[2], i2946.strengthX)
  i2946.strengthY = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i2947[3], i2946.strengthY)
  i2946.strengthZ = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i2947[4], i2946.strengthZ)
  i2946.frequency = i2947[5]
  i2946.damping = !!i2947[6]
  i2946.octaveCount = i2947[7]
  i2946.octaveMultiplier = i2947[8]
  i2946.octaveScale = i2947[9]
  i2946.quality = i2947[10]
  i2946.scrollSpeed = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i2947[11], i2946.scrollSpeed)
  i2946.scrollSpeedMultiplier = i2947[12]
  i2946.remapEnabled = !!i2947[13]
  i2946.remapX = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i2947[14], i2946.remapX)
  i2946.remapY = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i2947[15], i2946.remapY)
  i2946.remapZ = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i2947[16], i2946.remapZ)
  i2946.positionAmount = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i2947[17], i2946.positionAmount)
  i2946.rotationAmount = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i2947[18], i2946.rotationAmount)
  i2946.sizeAmount = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i2947[19], i2946.sizeAmount)
  return i2946
}

Deserializers["Luna.Unity.DTO.UnityEngine.ParticleSystemModules.InheritVelocityModule"] = function (request, data, root) {
  var i2948 = root || new pc.ParticleSystemInheritVelocity()
  var i2949 = data
  i2948.enabled = !!i2949[0]
  i2948.mode = i2949[1]
  i2948.curve = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i2949[2], i2948.curve)
  return i2948
}

Deserializers["Luna.Unity.DTO.UnityEngine.ParticleSystemModules.ForceOverLifetimeModule"] = function (request, data, root) {
  var i2950 = root || new pc.ParticleSystemForceOverLifetime()
  var i2951 = data
  i2950.enabled = !!i2951[0]
  i2950.x = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i2951[1], i2950.x)
  i2950.y = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i2951[2], i2950.y)
  i2950.z = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i2951[3], i2950.z)
  i2950.space = i2951[4]
  i2950.randomized = !!i2951[5]
  return i2950
}

Deserializers["Luna.Unity.DTO.UnityEngine.ParticleSystemModules.LimitVelocityOverLifetimeModule"] = function (request, data, root) {
  var i2952 = root || new pc.ParticleSystemLimitVelocityOverLifetime()
  var i2953 = data
  i2952.enabled = !!i2953[0]
  i2952.limit = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i2953[1], i2952.limit)
  i2952.limitX = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i2953[2], i2952.limitX)
  i2952.limitY = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i2953[3], i2952.limitY)
  i2952.limitZ = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i2953[4], i2952.limitZ)
  i2952.dampen = i2953[5]
  i2952.separateAxes = !!i2953[6]
  i2952.space = i2953[7]
  i2952.drag = request.d('Luna.Unity.DTO.UnityEngine.ParticleSystemTypes.MinMaxCurve', i2953[8], i2952.drag)
  i2952.multiplyDragByParticleSize = !!i2953[9]
  i2952.multiplyDragByParticleVelocity = !!i2953[10]
  return i2952
}

Deserializers["Luna.Unity.DTO.UnityEngine.Components.ParticleSystemRenderer"] = function (request, data, root) {
  var i2954 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Components.ParticleSystemRenderer' )
  var i2955 = data
  request.r(i2955[0], i2955[1], 0, i2954, 'mesh')
  i2954.meshCount = i2955[2]
  i2954.activeVertexStreamsCount = i2955[3]
  i2954.alignment = i2955[4]
  i2954.renderMode = i2955[5]
  i2954.sortMode = i2955[6]
  i2954.lengthScale = i2955[7]
  i2954.velocityScale = i2955[8]
  i2954.cameraVelocityScale = i2955[9]
  i2954.normalDirection = i2955[10]
  i2954.sortingFudge = i2955[11]
  i2954.minParticleSize = i2955[12]
  i2954.maxParticleSize = i2955[13]
  i2954.pivot = new pc.Vec3( i2955[14], i2955[15], i2955[16] )
  request.r(i2955[17], i2955[18], 0, i2954, 'trailMaterial')
  i2954.applyActiveColorSpace = !!i2955[19]
  i2954.enabled = !!i2955[20]
  request.r(i2955[21], i2955[22], 0, i2954, 'sharedMaterial')
  var i2957 = i2955[23]
  var i2956 = []
  for(var i = 0; i < i2957.length; i += 2) {
  request.r(i2957[i + 0], i2957[i + 1], 2, i2956, '')
  }
  i2954.sharedMaterials = i2956
  i2954.receiveShadows = !!i2955[24]
  i2954.shadowCastingMode = i2955[25]
  i2954.sortingLayerID = i2955[26]
  i2954.sortingOrder = i2955[27]
  i2954.lightmapIndex = i2955[28]
  i2954.lightmapSceneIndex = i2955[29]
  i2954.lightmapScaleOffset = new pc.Vec4( i2955[30], i2955[31], i2955[32], i2955[33] )
  i2954.lightProbeUsage = i2955[34]
  i2954.reflectionProbeUsage = i2955[35]
  return i2954
}

Deserializers["GamePlay.Weapons.WeaponUnit"] = function (request, data, root) {
  var i2958 = root || request.c( 'GamePlay.Weapons.WeaponUnit' )
  var i2959 = data
  i2958.ActiveFlags = i2959[0]
  var i2961 = i2959[1]
  var i2960 = new (System.Collections.Generic.List$1(Bridge.ns('UnityEngine.MonoBehaviour')))
  for(var i = 0; i < i2961.length; i += 2) {
  request.r(i2961[i + 0], i2961[i + 1], 1, i2960, '')
  }
  i2958.components = i2960
  request.r(i2959[2], i2959[3], 0, i2958, 'childrenRoot')
  i2958.renderPosition = new pc.Vec3( i2959[4], i2959[5], i2959[6] )
  i2958.renderEulerAngle = new pc.Vec3( i2959[7], i2959[8], i2959[9] )
  request.r(i2959[10], i2959[11], 0, i2958, '_transform')
  i2958._entityType = i2959[12]
  return i2958
}

Deserializers["GamePlay.ComponentSystems.MovementComponent"] = function (request, data, root) {
  var i2964 = root || request.c( 'GamePlay.ComponentSystems.MovementComponent' )
  var i2965 = data
  request.r(i2965[0], i2965[1], 0, i2964, 'CacheTransform')
  request.r(i2965[2], i2965[3], 0, i2964, 'moveVariable')
  request.r(i2965[4], i2965[5], 0, i2964, 'poolEntity')
  return i2964
}

Deserializers["GamePlay.ComponentSystems.AttackComponent"] = function (request, data, root) {
  var i2966 = root || request.c( 'GamePlay.ComponentSystems.AttackComponent' )
  var i2967 = data
  request.r(i2967[0], i2967[1], 0, i2966, 'CacheTransform')
  i2966.damage = i2967[2]
  i2966.size = new pc.Vec2( i2967[3], i2967[4] )
  i2966.attackTarget = i2967[5]
  i2966.targetPreset = i2967[6]
  i2966.targetMask = i2967[7]
  i2966.isCustomCaster = !!i2967[8]
  request.r(i2967[9], i2967[10], 0, i2966, 'casterTransform')
  request.r(i2967[11], i2967[12], 0, i2966, 'poolEntity')
  return i2966
}

Deserializers["CurrencyDropItem"] = function (request, data, root) {
  var i2968 = root || request.c( 'CurrencyDropItem' )
  var i2969 = data
  i2968.Type = i2969[0]
  i2968.Amount = i2969[1]
  i2968.canClaim = !!i2969[2]
  i2968.ActiveFlags = i2969[3]
  i2968.LeftOffset = i2969[4]
  i2968.RightOffset = i2969[5]
  request.r(i2969[6], i2969[7], 0, i2968, 'deathScaleEffect')
  i2968.autoClaimOnGround = !!i2969[8]
  i2968.randomBonusRange = new pc.Vec2( i2969[9], i2969[10] )
  request.r(i2969[11], i2969[12], 0, i2968, 'claimClip')
  i2968.claimSfx = i2969[13]
  request.r(i2969[14], i2969[15], 0, i2968, 'ownAudioSource')
  i2968.groundY = i2969[16]
  i2968.colliderOffsets = new pc.Vec3( i2969[17], i2969[18], i2969[19] )
  i2968.colliderSize = new pc.Vec3( i2969[20], i2969[21], i2969[22] )
  request.r(i2969[23], i2969[24], 0, i2968, '_tutElement')
  request.r(i2969[25], i2969[26], 0, i2968, '_transform')
  i2968._entityType = i2969[27]
  i2968.damage = i2969[28]
  i2968.targetMask = UnityEngine.LayerMask.FromIntegerValue( i2969[29] )
  i2968.size = new pc.Vec2( i2969[30], i2969[31] )
  i2968.shapeType = i2969[32]
  var i2971 = i2969[33]
  var i2970 = new (System.Collections.Generic.List$1(Bridge.ns('UnityEngine.MonoBehaviour')))
  for(var i = 0; i < i2971.length; i += 2) {
  request.r(i2971[i + 0], i2971[i + 1], 1, i2970, '')
  }
  i2968._components = i2970
  i2968.autoAddHitTextFlyEffectAtRuntime = !!i2969[34]
  return i2968
}

Deserializers["GamePlay.ComponentSystems.HitComponent"] = function (request, data, root) {
  var i2972 = root || request.c( 'GamePlay.ComponentSystems.HitComponent' )
  var i2973 = data
  i2972.shapeType = i2973[0]
  i2972.colliderSize = new pc.Vec3( i2973[1], i2973[2], i2973[3] )
  request.r(i2973[4], i2973[5], 0, i2972, 'CacheTransform')
  i2972.isActive = !!i2973[6]
  i2972.isCustomCaster = !!i2973[7]
  request.r(i2973[8], i2973[9], 0, i2972, 'hitTransform')
  request.r(i2973[10], i2973[11], 0, i2972, 'poolEntity')
  return i2972
}

Deserializers["Luna.Unity.DTO.UnityEngine.Components.AudioSource"] = function (request, data, root) {
  var i2974 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Components.AudioSource' )
  var i2975 = data
  request.r(i2975[0], i2975[1], 0, i2974, 'clip')
  request.r(i2975[2], i2975[3], 0, i2974, 'outputAudioMixerGroup')
  i2974.playOnAwake = !!i2975[4]
  i2974.loop = !!i2975[5]
  i2974.time = i2975[6]
  i2974.volume = i2975[7]
  i2974.pitch = i2975[8]
  i2974.enabled = !!i2975[9]
  return i2974
}

Deserializers["GamePlay.Effects.DebrisBlock"] = function (request, data, root) {
  var i2976 = root || request.c( 'GamePlay.Effects.DebrisBlock' )
  var i2977 = data
  request.r(i2977[0], i2977[1], 0, i2976, 'meshRenderer')
  return i2976
}

Deserializers["WeaponCraft.WeaponModifierGate"] = function (request, data, root) {
  var i2978 = root || request.c( 'WeaponCraft.WeaponModifierGate' )
  var i2979 = data
  i2978.Data = request.d('WeaponCraft.WeaponModifierGateData', i2979[0], i2978.Data)
  i2978.ActiveFlags = i2979[1]
  i2978.LeftOffset = i2979[2]
  i2978.RightOffset = i2979[3]
  request.r(i2979[4], i2979[5], 0, i2978, 'deathScaleEffect')
  request.r(i2979[6], i2979[7], 0, i2978, 'progressSprite')
  i2978.progressMinFill = i2979[8]
  i2978.progressMaxFill = i2979[9]
  request.r(i2979[10], i2979[11], 0, i2978, 'collectText')
  request.r(i2979[12], i2979[13], 0, i2978, 'hitComponent')
  request.r(i2979[14], i2979[15], 0, i2978, 'effectComponent')
  request.r(i2979[16], i2979[17], 0, i2978, 'healthComponent')
  i2978.scaleUp = i2979[18]
  i2978.scaleUpDuration = i2979[19]
  i2978.scaleDownDuration = i2979[20]
  i2978.colliderOffsets = new pc.Vec3( i2979[21], i2979[22], i2979[23] )
  i2978.colliderSize = new pc.Vec3( i2979[24], i2979[25], i2979[26] )
  request.r(i2979[27], i2979[28], 0, i2978, '_tutElement')
  request.r(i2979[29], i2979[30], 0, i2978, '_transform')
  i2978._entityType = i2979[31]
  i2978.damage = i2979[32]
  i2978.targetMask = UnityEngine.LayerMask.FromIntegerValue( i2979[33] )
  i2978.size = new pc.Vec2( i2979[34], i2979[35] )
  i2978.shapeType = i2979[36]
  var i2981 = i2979[37]
  var i2980 = new (System.Collections.Generic.List$1(Bridge.ns('UnityEngine.MonoBehaviour')))
  for(var i = 0; i < i2981.length; i += 2) {
  request.r(i2981[i + 0], i2981[i + 1], 1, i2980, '')
  }
  i2978._components = i2980
  i2978.autoAddHitTextFlyEffectAtRuntime = !!i2979[38]
  return i2978
}

Deserializers["WeaponCraft.WeaponModifierGateData"] = function (request, data, root) {
  var i2982 = root || request.c( 'WeaponCraft.WeaponModifierGateData' )
  var i2983 = data
  var i2985 = i2983[0]
  var i2984 = new (System.Collections.Generic.List$1(Bridge.ns('WeaponCraft.WeaponCraftTierRequest')))
  for(var i = 0; i < i2985.length; i += 1) {
    i2984.add(request.d('WeaponCraft.WeaponCraftTierRequest', i2985[i + 0]));
  }
  i2982.TierRequestList = i2984
  i2982.Type = i2983[1]
  i2982.Value = i2983[2]
  i2982.Armor = i2983[3]
  return i2982
}

Deserializers["WeaponCraft.WeaponCraftTierRequest"] = function (request, data, root) {
  var i2988 = root || request.c( 'WeaponCraft.WeaponCraftTierRequest' )
  var i2989 = data
  i2988.Tier = i2989[0]
  i2988.Amount = i2989[1]
  return i2988
}

Deserializers["GamePlay.HealthSystems.HealthComponent"] = function (request, data, root) {
  var i2990 = root || request.c( 'GamePlay.HealthSystems.HealthComponent' )
  var i2991 = data
  i2990.maxHealth = i2991[0]
  i2990.currentHealth = i2991[1]
  i2990.isImmortal = !!i2991[2]
  return i2990
}

Deserializers["GamePlay.ComponentSystems.EffectComponent"] = function (request, data, root) {
  var i2992 = root || request.c( 'GamePlay.ComponentSystems.EffectComponent' )
  var i2993 = data
  request.r(i2993[0], i2993[1], 0, i2992, 'CacheTransform')
  var i2995 = i2993[2]
  var i2994 = new (System.Collections.Generic.List$1(Bridge.ns('GamePlay.ComponentSystems.EffectComponent+EffectEntry')))
  for(var i = 0; i < i2995.length; i += 1) {
    i2994.add(request.d('GamePlay.ComponentSystems.EffectComponent+EffectEntry', i2995[i + 0]));
  }
  i2992.effects = i2994
  request.r(i2993[3], i2993[4], 0, i2992, 'audioSource')
  i2992.useGlobalSoundManagerFallback = !!i2993[5]
  i2992.warnIfNoAudioRouteInEditor = !!i2993[6]
  request.r(i2993[7], i2993[8], 0, i2992, 'poolEntity')
  return i2992
}

Deserializers["GamePlay.ComponentSystems.EffectComponent+EffectEntry"] = function (request, data, root) {
  var i2998 = root || request.c( 'GamePlay.ComponentSystems.EffectComponent+EffectEntry' )
  var i2999 = data
  i2998.Type = i2999[0]
  request.r(i2999[1], i2999[2], 0, i2998, 'VfxPrefab')
  i2998.ParentToTarget = !!i2999[3]
  request.r(i2999[4], i2999[5], 0, i2998, 'SfxClip')
  i2998.WaitForAction = i2999[6]
  return i2998
}

Deserializers["HitTextFlyEffect"] = function (request, data, root) {
  var i3000 = root || request.c( 'HitTextFlyEffect' )
  var i3001 = data
  request.r(i3001[0], i3001[1], 0, i3000, 'healthComponent')
  request.r(i3001[2], i3001[3], 0, i3000, 'healthTextPrefab')
  i3000.autoResolveHealthComponent = !!i3001[4]
  i3000.defaultTextPrefabResourcePath = i3001[5]
  i3000.flyUpDistance = i3001[6]
  i3000.flyUpDuration = i3001[7]
  i3000.fallDownDistance = i3001[8]
  i3000.fallDuration = i3001[9]
  i3000.horizontalRandomRange = i3001[10]
  i3000.heightOffset = i3001[11]
  i3000.zOffset = i3001[12]
  i3000.prewarmPoolCount = i3001[13]
  return i3000
}

Deserializers["Luna.Unity.DTO.UnityEngine.Components.SpriteRenderer"] = function (request, data, root) {
  var i3002 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Components.SpriteRenderer' )
  var i3003 = data
  i3002.color = new pc.Color(i3003[0], i3003[1], i3003[2], i3003[3])
  request.r(i3003[4], i3003[5], 0, i3002, 'sprite')
  i3002.flipX = !!i3003[6]
  i3002.flipY = !!i3003[7]
  i3002.drawMode = i3003[8]
  i3002.size = new pc.Vec2( i3003[9], i3003[10] )
  i3002.tileMode = i3003[11]
  i3002.adaptiveModeThreshold = i3003[12]
  i3002.maskInteraction = i3003[13]
  i3002.spriteSortPoint = i3003[14]
  i3002.enabled = !!i3003[15]
  request.r(i3003[16], i3003[17], 0, i3002, 'sharedMaterial')
  var i3005 = i3003[18]
  var i3004 = []
  for(var i = 0; i < i3005.length; i += 2) {
  request.r(i3005[i + 0], i3005[i + 1], 2, i3004, '')
  }
  i3002.sharedMaterials = i3004
  i3002.receiveShadows = !!i3003[19]
  i3002.shadowCastingMode = i3003[20]
  i3002.sortingLayerID = i3003[21]
  i3002.sortingOrder = i3003[22]
  i3002.lightmapIndex = i3003[23]
  i3002.lightmapSceneIndex = i3003[24]
  i3002.lightmapScaleOffset = new pc.Vec4( i3003[25], i3003[26], i3003[27], i3003[28] )
  i3002.lightProbeUsage = i3003[29]
  i3002.reflectionProbeUsage = i3003[30]
  return i3002
}

Deserializers["Luna.Unity.DTO.UnityEngine.Components.Canvas"] = function (request, data, root) {
  var i3006 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Components.Canvas' )
  var i3007 = data
  i3006.planeDistance = i3007[0]
  i3006.referencePixelsPerUnit = i3007[1]
  i3006.isFallbackOverlay = !!i3007[2]
  i3006.renderMode = i3007[3]
  i3006.renderOrder = i3007[4]
  i3006.sortingLayerName = i3007[5]
  i3006.sortingOrder = i3007[6]
  i3006.scaleFactor = i3007[7]
  request.r(i3007[8], i3007[9], 0, i3006, 'worldCamera')
  i3006.overrideSorting = !!i3007[10]
  i3006.pixelPerfect = !!i3007[11]
  i3006.targetDisplay = i3007[12]
  i3006.overridePixelPerfect = !!i3007[13]
  i3006.enabled = !!i3007[14]
  return i3006
}

Deserializers["UnityEngine.UI.CanvasScaler"] = function (request, data, root) {
  var i3008 = root || request.c( 'UnityEngine.UI.CanvasScaler' )
  var i3009 = data
  i3008.m_UiScaleMode = i3009[0]
  i3008.m_ReferencePixelsPerUnit = i3009[1]
  i3008.m_ScaleFactor = i3009[2]
  i3008.m_ReferenceResolution = new pc.Vec2( i3009[3], i3009[4] )
  i3008.m_ScreenMatchMode = i3009[5]
  i3008.m_MatchWidthOrHeight = i3009[6]
  i3008.m_PhysicalUnit = i3009[7]
  i3008.m_FallbackScreenDPI = i3009[8]
  i3008.m_DefaultSpriteDPI = i3009[9]
  i3008.m_DynamicPixelsPerUnit = i3009[10]
  i3008.m_PresetInfoIsWorld = !!i3009[11]
  return i3008
}

Deserializers["Luna.Unity.DTO.UnityEngine.Components.CanvasRenderer"] = function (request, data, root) {
  var i3010 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Components.CanvasRenderer' )
  var i3011 = data
  i3010.cullTransparentMesh = !!i3011[0]
  return i3010
}

Deserializers["UnityEngine.UI.Image"] = function (request, data, root) {
  var i3012 = root || request.c( 'UnityEngine.UI.Image' )
  var i3013 = data
  request.r(i3013[0], i3013[1], 0, i3012, 'm_Sprite')
  i3012.m_Type = i3013[2]
  i3012.m_PreserveAspect = !!i3013[3]
  i3012.m_FillCenter = !!i3013[4]
  i3012.m_FillMethod = i3013[5]
  i3012.m_FillAmount = i3013[6]
  i3012.m_FillClockwise = !!i3013[7]
  i3012.m_FillOrigin = i3013[8]
  i3012.m_UseSpriteMesh = !!i3013[9]
  i3012.m_PixelsPerUnitMultiplier = i3013[10]
  request.r(i3013[11], i3013[12], 0, i3012, 'm_Material')
  i3012.m_Maskable = !!i3013[13]
  i3012.m_Color = new pc.Color(i3013[14], i3013[15], i3013[16], i3013[17])
  i3012.m_RaycastTarget = !!i3013[18]
  i3012.m_RaycastPadding = new pc.Vec4( i3013[19], i3013[20], i3013[21], i3013[22] )
  return i3012
}

Deserializers["WeaponCraft.GoldModifierGate"] = function (request, data, root) {
  var i3014 = root || request.c( 'WeaponCraft.GoldModifierGate' )
  var i3015 = data
  i3014.Data = request.d('WeaponCraft.GoldModifierGateData', i3015[0], i3014.Data)
  i3014.ActiveFlags = i3015[1]
  i3014.LeftOffset = i3015[2]
  i3014.RightOffset = i3015[3]
  request.r(i3015[4], i3015[5], 0, i3014, 'deathScaleEffect')
  request.r(i3015[6], i3015[7], 0, i3014, 'progressSprite')
  i3014.progressMinFill = i3015[8]
  i3014.progressMaxFill = i3015[9]
  request.r(i3015[10], i3015[11], 0, i3014, 'collectText')
  request.r(i3015[12], i3015[13], 0, i3014, 'bonusCollectText')
  request.r(i3015[14], i3015[15], 0, i3014, 'hitComponent')
  request.r(i3015[16], i3015[17], 0, i3014, 'effectComponent')
  request.r(i3015[18], i3015[19], 0, i3014, 'healthComponent')
  i3014.scaleUp = i3015[20]
  i3014.scaleUpDuration = i3015[21]
  i3014.scaleDownDuration = i3015[22]
  i3014.colliderOffsets = new pc.Vec3( i3015[23], i3015[24], i3015[25] )
  i3014.colliderSize = new pc.Vec3( i3015[26], i3015[27], i3015[28] )
  request.r(i3015[29], i3015[30], 0, i3014, '_tutElement')
  request.r(i3015[31], i3015[32], 0, i3014, '_transform')
  i3014._entityType = i3015[33]
  i3014.damage = i3015[34]
  i3014.targetMask = UnityEngine.LayerMask.FromIntegerValue( i3015[35] )
  i3014.size = new pc.Vec2( i3015[36], i3015[37] )
  i3014.shapeType = i3015[38]
  var i3017 = i3015[39]
  var i3016 = new (System.Collections.Generic.List$1(Bridge.ns('UnityEngine.MonoBehaviour')))
  for(var i = 0; i < i3017.length; i += 2) {
  request.r(i3017[i + 0], i3017[i + 1], 1, i3016, '')
  }
  i3014._components = i3016
  i3014.autoAddHitTextFlyEffectAtRuntime = !!i3015[40]
  return i3014
}

Deserializers["WeaponCraft.GoldModifierGateData"] = function (request, data, root) {
  var i3018 = root || request.c( 'WeaponCraft.GoldModifierGateData' )
  var i3019 = data
  i3018.Type = i3019[0]
  i3018.Value = i3019[1]
  i3018.Armor = i3019[2]
  return i3018
}

Deserializers["GamePlay.Components.OscillatorComponent"] = function (request, data, root) {
  var i3020 = root || request.c( 'GamePlay.Components.OscillatorComponent' )
  var i3021 = data
  request.r(i3021[0], i3021[1], 0, i3020, 'CacheTransform')
  i3020.leftOffset = i3021[2]
  i3020.rightOffset = i3021[3]
  request.r(i3021[4], i3021[5], 0, i3020, 'poolEntity')
  return i3020
}

Deserializers["GamePlay.Items.SwitchIncreaseGate"] = function (request, data, root) {
  var i3022 = root || request.c( 'GamePlay.Items.SwitchIncreaseGate' )
  var i3023 = data
  i3022.Data = request.d('GamePlay.Items.SwitchIncreaseGateData', i3023[0], i3022.Data)
  i3022.ActiveFlags = i3023[1]
  i3022.LeftOffset = i3023[2]
  i3022.RightOffset = i3023[3]
  request.r(i3023[4], i3023[5], 0, i3022, 'deathScaleEffect')
  var i3025 = i3023[6]
  var i3024 = new (System.Collections.Generic.List$1(Bridge.ns('TMPro.TMP_Text')))
  for(var i = 0; i < i3025.length; i += 2) {
  request.r(i3025[i + 0], i3025[i + 1], 1, i3024, '')
  }
  i3022.rewardTexts = i3024
  request.r(i3023[7], i3023[8], 0, i3022, 'rewardText')
  var i3027 = i3023[9]
  var i3026 = new (System.Collections.Generic.List$1(Bridge.ns('GamePlay.ComponentSystems.EffectComponent')))
  for(var i = 0; i < i3027.length; i += 2) {
  request.r(i3027[i + 0], i3027[i + 1], 1, i3026, '')
  }
  i3022.effectComponents = i3026
  request.r(i3023[10], i3023[11], 0, i3022, 'effectComponent')
  request.r(i3023[12], i3023[13], 0, i3022, 'hitComponent')
  request.r(i3023[14], i3023[15], 0, i3022, 'collapseTransform')
  i3022.collapseAngleX = i3023[16]
  i3022.collapseDuration = i3023[17]
  i3022.colliderOffsets = new pc.Vec3( i3023[18], i3023[19], i3023[20] )
  i3022.colliderSize = new pc.Vec3( i3023[21], i3023[22], i3023[23] )
  request.r(i3023[24], i3023[25], 0, i3022, '_tutElement')
  request.r(i3023[26], i3023[27], 0, i3022, '_transform')
  i3022._entityType = i3023[28]
  i3022.damage = i3023[29]
  i3022.targetMask = UnityEngine.LayerMask.FromIntegerValue( i3023[30] )
  i3022.size = new pc.Vec2( i3023[31], i3023[32] )
  i3022.shapeType = i3023[33]
  var i3029 = i3023[34]
  var i3028 = new (System.Collections.Generic.List$1(Bridge.ns('UnityEngine.MonoBehaviour')))
  for(var i = 0; i < i3029.length; i += 2) {
  request.r(i3029[i + 0], i3029[i + 1], 1, i3028, '')
  }
  i3022._components = i3028
  i3022.autoAddHitTextFlyEffectAtRuntime = !!i3023[35]
  return i3022
}

Deserializers["GamePlay.Items.SwitchIncreaseGateData"] = function (request, data, root) {
  var i3030 = root || request.c( 'GamePlay.Items.SwitchIncreaseGateData' )
  var i3031 = data
  var i3033 = i3031[0]
  var i3032 = new (System.Collections.Generic.List$1(Bridge.ns('GamePlay.Items.SwitchIncreaseGateRewardConfig')))
  for(var i = 0; i < i3033.length; i += 1) {
    i3032.add(request.d('GamePlay.Items.SwitchIncreaseGateRewardConfig', i3033[i + 0]));
  }
  i3030.RewardConfigs = i3032
  i3030.Type = i3031[1]
  i3030.Value = i3031[2]
  i3030.Armor = i3031[3]
  return i3030
}

Deserializers["GamePlay.Items.SwitchIncreaseGateRewardConfig"] = function (request, data, root) {
  var i3036 = root || request.c( 'GamePlay.Items.SwitchIncreaseGateRewardConfig' )
  var i3037 = data
  i3036.Cost = i3037[0]
  i3036.RewardType = i3037[1]
  i3036.StatModifierData = request.d('GamePlay.Items.StatModifierData', i3037[2], i3036.StatModifierData)
  i3036.UpgradeTargetLevel = i3037[3]
  var i3039 = i3037[4]
  var i3038 = new (System.Collections.Generic.List$1(Bridge.ns('GamePlay.Crushers.CardSpawnRequestData')))
  for(var i = 0; i < i3039.length; i += 1) {
    i3038.add(request.d('GamePlay.Crushers.CardSpawnRequestData', i3039[i + 0]));
  }
  i3036.RequestDataList = i3038
  return i3036
}

Deserializers["GamePlay.Items.StatModifierData"] = function (request, data, root) {
  var i3040 = root || request.c( 'GamePlay.Items.StatModifierData' )
  var i3041 = data
  i3040.Type = i3041[0]
  i3040.Value = i3041[1]
  i3040.Armor = i3041[2]
  return i3040
}

Deserializers["GamePlay.Crushers.CardSpawnRequestData"] = function (request, data, root) {
  var i3044 = root || request.c( 'GamePlay.Crushers.CardSpawnRequestData' )
  var i3045 = data
  i3044.Id = i3045[0]
  i3044.Level = i3045[1]
  i3044.Amount = i3045[2]
  i3044.CardType = i3045[3]
  return i3044
}

Deserializers["TMPro.TextMeshProUGUI"] = function (request, data, root) {
  var i3050 = root || request.c( 'TMPro.TextMeshProUGUI' )
  var i3051 = data
  i3050.m_hasFontAssetChanged = !!i3051[0]
  request.r(i3051[1], i3051[2], 0, i3050, 'm_baseMaterial')
  i3050.m_maskOffset = new pc.Vec4( i3051[3], i3051[4], i3051[5], i3051[6] )
  i3050.m_text = i3051[7]
  i3050.m_isRightToLeft = !!i3051[8]
  request.r(i3051[9], i3051[10], 0, i3050, 'm_fontAsset')
  request.r(i3051[11], i3051[12], 0, i3050, 'm_sharedMaterial')
  var i3053 = i3051[13]
  var i3052 = []
  for(var i = 0; i < i3053.length; i += 2) {
  request.r(i3053[i + 0], i3053[i + 1], 2, i3052, '')
  }
  i3050.m_fontSharedMaterials = i3052
  request.r(i3051[14], i3051[15], 0, i3050, 'm_fontMaterial')
  var i3055 = i3051[16]
  var i3054 = []
  for(var i = 0; i < i3055.length; i += 2) {
  request.r(i3055[i + 0], i3055[i + 1], 2, i3054, '')
  }
  i3050.m_fontMaterials = i3054
  i3050.m_fontColor32 = UnityEngine.Color32.ConstructColor(i3051[17], i3051[18], i3051[19], i3051[20])
  i3050.m_fontColor = new pc.Color(i3051[21], i3051[22], i3051[23], i3051[24])
  i3050.m_enableVertexGradient = !!i3051[25]
  i3050.m_colorMode = i3051[26]
  i3050.m_fontColorGradient = request.d('TMPro.VertexGradient', i3051[27], i3050.m_fontColorGradient)
  request.r(i3051[28], i3051[29], 0, i3050, 'm_fontColorGradientPreset')
  request.r(i3051[30], i3051[31], 0, i3050, 'm_spriteAsset')
  i3050.m_tintAllSprites = !!i3051[32]
  request.r(i3051[33], i3051[34], 0, i3050, 'm_StyleSheet')
  i3050.m_TextStyleHashCode = i3051[35]
  i3050.m_overrideHtmlColors = !!i3051[36]
  i3050.m_faceColor = UnityEngine.Color32.ConstructColor(i3051[37], i3051[38], i3051[39], i3051[40])
  i3050.m_fontSize = i3051[41]
  i3050.m_fontSizeBase = i3051[42]
  i3050.m_fontWeight = i3051[43]
  i3050.m_enableAutoSizing = !!i3051[44]
  i3050.m_fontSizeMin = i3051[45]
  i3050.m_fontSizeMax = i3051[46]
  i3050.m_fontStyle = i3051[47]
  i3050.m_HorizontalAlignment = i3051[48]
  i3050.m_VerticalAlignment = i3051[49]
  i3050.m_textAlignment = i3051[50]
  i3050.m_characterSpacing = i3051[51]
  i3050.m_wordSpacing = i3051[52]
  i3050.m_lineSpacing = i3051[53]
  i3050.m_lineSpacingMax = i3051[54]
  i3050.m_paragraphSpacing = i3051[55]
  i3050.m_charWidthMaxAdj = i3051[56]
  i3050.m_enableWordWrapping = !!i3051[57]
  i3050.m_wordWrappingRatios = i3051[58]
  i3050.m_overflowMode = i3051[59]
  request.r(i3051[60], i3051[61], 0, i3050, 'm_linkedTextComponent')
  request.r(i3051[62], i3051[63], 0, i3050, 'parentLinkedComponent')
  i3050.m_enableKerning = !!i3051[64]
  i3050.m_enableExtraPadding = !!i3051[65]
  i3050.checkPaddingRequired = !!i3051[66]
  i3050.m_isRichText = !!i3051[67]
  i3050.m_parseCtrlCharacters = !!i3051[68]
  i3050.m_isOrthographic = !!i3051[69]
  i3050.m_isCullingEnabled = !!i3051[70]
  i3050.m_horizontalMapping = i3051[71]
  i3050.m_verticalMapping = i3051[72]
  i3050.m_uvLineOffset = i3051[73]
  i3050.m_geometrySortingOrder = i3051[74]
  i3050.m_IsTextObjectScaleStatic = !!i3051[75]
  i3050.m_VertexBufferAutoSizeReduction = !!i3051[76]
  i3050.m_useMaxVisibleDescender = !!i3051[77]
  i3050.m_pageToDisplay = i3051[78]
  i3050.m_margin = new pc.Vec4( i3051[79], i3051[80], i3051[81], i3051[82] )
  i3050.m_isUsingLegacyAnimationComponent = !!i3051[83]
  i3050.m_isVolumetricText = !!i3051[84]
  request.r(i3051[85], i3051[86], 0, i3050, 'm_Material')
  i3050.m_Maskable = !!i3051[87]
  i3050.m_Color = new pc.Color(i3051[88], i3051[89], i3051[90], i3051[91])
  i3050.m_RaycastTarget = !!i3051[92]
  i3050.m_RaycastPadding = new pc.Vec4( i3051[93], i3051[94], i3051[95], i3051[96] )
  return i3050
}

Deserializers["UnityEngine.UI.Slider"] = function (request, data, root) {
  var i3056 = root || request.c( 'UnityEngine.UI.Slider' )
  var i3057 = data
  request.r(i3057[0], i3057[1], 0, i3056, 'm_FillRect')
  request.r(i3057[2], i3057[3], 0, i3056, 'm_HandleRect')
  i3056.m_Direction = i3057[4]
  i3056.m_MinValue = i3057[5]
  i3056.m_MaxValue = i3057[6]
  i3056.m_WholeNumbers = !!i3057[7]
  i3056.m_Value = i3057[8]
  i3056.m_OnValueChanged = request.d('UnityEngine.UI.Slider+SliderEvent', i3057[9], i3056.m_OnValueChanged)
  i3056.m_Navigation = request.d('UnityEngine.UI.Navigation', i3057[10], i3056.m_Navigation)
  i3056.m_Transition = i3057[11]
  i3056.m_Colors = request.d('UnityEngine.UI.ColorBlock', i3057[12], i3056.m_Colors)
  i3056.m_SpriteState = request.d('UnityEngine.UI.SpriteState', i3057[13], i3056.m_SpriteState)
  i3056.m_AnimationTriggers = request.d('UnityEngine.UI.AnimationTriggers', i3057[14], i3056.m_AnimationTriggers)
  i3056.m_Interactable = !!i3057[15]
  request.r(i3057[16], i3057[17], 0, i3056, 'm_TargetGraphic')
  return i3056
}

Deserializers["UnityEngine.UI.Slider+SliderEvent"] = function (request, data, root) {
  var i3058 = root || request.c( 'UnityEngine.UI.Slider+SliderEvent' )
  var i3059 = data
  i3058.m_PersistentCalls = request.d('UnityEngine.Events.PersistentCallGroup', i3059[0], i3058.m_PersistentCalls)
  return i3058
}

Deserializers["UnityEngine.Events.PersistentCallGroup"] = function (request, data, root) {
  var i3060 = root || request.c( 'UnityEngine.Events.PersistentCallGroup' )
  var i3061 = data
  var i3063 = i3061[0]
  var i3062 = new (System.Collections.Generic.List$1(Bridge.ns('UnityEngine.Events.PersistentCall')))
  for(var i = 0; i < i3063.length; i += 1) {
    i3062.add(request.d('UnityEngine.Events.PersistentCall', i3063[i + 0]));
  }
  i3060.m_Calls = i3062
  return i3060
}

Deserializers["UnityEngine.Events.PersistentCall"] = function (request, data, root) {
  var i3066 = root || request.c( 'UnityEngine.Events.PersistentCall' )
  var i3067 = data
  request.r(i3067[0], i3067[1], 0, i3066, 'm_Target')
  i3066.m_TargetAssemblyTypeName = i3067[2]
  i3066.m_MethodName = i3067[3]
  i3066.m_Mode = i3067[4]
  i3066.m_Arguments = request.d('UnityEngine.Events.ArgumentCache', i3067[5], i3066.m_Arguments)
  i3066.m_CallState = i3067[6]
  return i3066
}

Deserializers["UnityEngine.UI.Navigation"] = function (request, data, root) {
  var i3068 = root || request.c( 'UnityEngine.UI.Navigation' )
  var i3069 = data
  i3068.m_Mode = i3069[0]
  i3068.m_WrapAround = !!i3069[1]
  request.r(i3069[2], i3069[3], 0, i3068, 'm_SelectOnUp')
  request.r(i3069[4], i3069[5], 0, i3068, 'm_SelectOnDown')
  request.r(i3069[6], i3069[7], 0, i3068, 'm_SelectOnLeft')
  request.r(i3069[8], i3069[9], 0, i3068, 'm_SelectOnRight')
  return i3068
}

Deserializers["UnityEngine.UI.ColorBlock"] = function (request, data, root) {
  var i3070 = root || request.c( 'UnityEngine.UI.ColorBlock' )
  var i3071 = data
  i3070.m_NormalColor = new pc.Color(i3071[0], i3071[1], i3071[2], i3071[3])
  i3070.m_HighlightedColor = new pc.Color(i3071[4], i3071[5], i3071[6], i3071[7])
  i3070.m_PressedColor = new pc.Color(i3071[8], i3071[9], i3071[10], i3071[11])
  i3070.m_SelectedColor = new pc.Color(i3071[12], i3071[13], i3071[14], i3071[15])
  i3070.m_DisabledColor = new pc.Color(i3071[16], i3071[17], i3071[18], i3071[19])
  i3070.m_ColorMultiplier = i3071[20]
  i3070.m_FadeDuration = i3071[21]
  return i3070
}

Deserializers["UnityEngine.UI.SpriteState"] = function (request, data, root) {
  var i3072 = root || request.c( 'UnityEngine.UI.SpriteState' )
  var i3073 = data
  request.r(i3073[0], i3073[1], 0, i3072, 'm_HighlightedSprite')
  request.r(i3073[2], i3073[3], 0, i3072, 'm_PressedSprite')
  request.r(i3073[4], i3073[5], 0, i3072, 'm_SelectedSprite')
  request.r(i3073[6], i3073[7], 0, i3072, 'm_DisabledSprite')
  return i3072
}

Deserializers["UnityEngine.UI.AnimationTriggers"] = function (request, data, root) {
  var i3074 = root || request.c( 'UnityEngine.UI.AnimationTriggers' )
  var i3075 = data
  i3074.m_NormalTrigger = i3075[0]
  i3074.m_HighlightedTrigger = i3075[1]
  i3074.m_PressedTrigger = i3075[2]
  i3074.m_SelectedTrigger = i3075[3]
  i3074.m_DisabledTrigger = i3075[4]
  return i3074
}

Deserializers["GamePlay.Enemies.EnemyUnit"] = function (request, data, root) {
  var i3076 = root || request.c( 'GamePlay.Enemies.EnemyUnit' )
  var i3077 = data
  request.r(i3077[0], i3077[1], 0, i3076, 'WeaponPrefab')
  request.r(i3077[2], i3077[3], 0, i3076, 'HandTransform')
  i3076.ActiveFlags = i3077[4]
  i3076.LeftOffset = i3077[5]
  i3076.RightOffset = i3077[6]
  request.r(i3077[7], i3077[8], 0, i3076, 'deathScaleEffect')
  request.r(i3077[9], i3077[10], 0, i3076, 'hpBarRenderer')
  request.r(i3077[11], i3077[12], 0, i3076, 'hitTextFlyEffect')
  i3076.defaultMaxHealth = i3077[13]
  request.r(i3077[14], i3077[15], 0, i3076, 'dieVfxPrefab')
  i3076.dieVfxOffset = new pc.Vec3( i3077[16], i3077[17], i3077[18] )
  i3076.dieVfxLifetime = i3077[19]
  i3076.maxDeathVfxPerFrame = i3077[20]
  i3076._healthOverriddenFromContent = !!i3077[21]
  i3076.colliderOffsets = new pc.Vec3( i3077[22], i3077[23], i3077[24] )
  i3076.colliderSize = new pc.Vec3( i3077[25], i3077[26], i3077[27] )
  request.r(i3077[28], i3077[29], 0, i3076, '_tutElement')
  request.r(i3077[30], i3077[31], 0, i3076, '_transform')
  i3076._entityType = i3077[32]
  i3076.damage = i3077[33]
  i3076.targetMask = UnityEngine.LayerMask.FromIntegerValue( i3077[34] )
  i3076.size = new pc.Vec2( i3077[35], i3077[36] )
  i3076.shapeType = i3077[37]
  var i3079 = i3077[38]
  var i3078 = new (System.Collections.Generic.List$1(Bridge.ns('UnityEngine.MonoBehaviour')))
  for(var i = 0; i < i3079.length; i += 2) {
  request.r(i3079[i + 0], i3079[i + 1], 1, i3078, '')
  }
  i3076._components = i3078
  i3076.autoAddHitTextFlyEffectAtRuntime = !!i3077[39]
  return i3076
}

Deserializers["GamePlay.AnimationSystems.AnimationComponent"] = function (request, data, root) {
  var i3080 = root || request.c( 'GamePlay.AnimationSystems.AnimationComponent' )
  var i3081 = data
  request.r(i3081[0], i3081[1], 0, i3080, 'CacheTransform')
  request.r(i3081[2], i3081[3], 0, i3080, 'animator')
  var i3083 = i3081[4]
  var i3082 = new (System.Collections.Generic.List$1(Bridge.ns('GamePlay.AnimationSystems.AnimationComponent+AnimationMapping')))
  for(var i = 0; i < i3083.length; i += 1) {
    i3082.add(request.d('GamePlay.AnimationSystems.AnimationComponent+AnimationMapping', i3083[i + 0]));
  }
  i3080.mappings = i3082
  i3080.defaultCrossFadeTime = i3081[5]
  request.r(i3081[6], i3081[7], 0, i3080, 'poolEntity')
  return i3080
}

Deserializers["GamePlay.AnimationSystems.AnimationComponent+AnimationMapping"] = function (request, data, root) {
  var i3086 = root || request.c( 'GamePlay.AnimationSystems.AnimationComponent+AnimationMapping' )
  var i3087 = data
  i3086.Type = i3087[0]
  i3086.StateName = i3087[1]
  i3086.CrossFadeTime = i3087[2]
  return i3086
}

Deserializers["GamePlay.Effects.DropCurrencyEffect"] = function (request, data, root) {
  var i3088 = root || request.c( 'GamePlay.Effects.DropCurrencyEffect' )
  var i3089 = data
  i3088.CurrencyValue = new pc.Vec2( i3089[0], i3089[1] )
  request.r(i3089[2], i3089[3], 0, i3088, 'currencyDropItemPrefab')
  i3088.minCurrencyItems = i3089[4]
  i3088.maxCurrencyItems = i3089[5]
  i3088.explosionForce = i3089[6]
  i3088.upwardForce = i3089[7]
  i3088.spawnRadius = i3089[8]
  i3088.flyUp = !!i3089[9]
  return i3088
}

Deserializers["Luna.Unity.DTO.UnityEngine.Components.Animator"] = function (request, data, root) {
  var i3090 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Components.Animator' )
  var i3091 = data
  request.r(i3091[0], i3091[1], 0, i3090, 'animatorController')
  request.r(i3091[2], i3091[3], 0, i3090, 'avatar')
  i3090.updateMode = i3091[4]
  i3090.hasTransformHierarchy = !!i3091[5]
  i3090.applyRootMotion = !!i3091[6]
  var i3093 = i3091[7]
  var i3092 = []
  for(var i = 0; i < i3093.length; i += 2) {
  request.r(i3093[i + 0], i3093[i + 1], 2, i3092, '')
  }
  i3090.humanBones = i3092
  i3090.enabled = !!i3091[8]
  return i3090
}

Deserializers["Luna.Unity.DTO.UnityEngine.Components.SkinnedMeshRenderer"] = function (request, data, root) {
  var i3096 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Components.SkinnedMeshRenderer' )
  var i3097 = data
  request.r(i3097[0], i3097[1], 0, i3096, 'sharedMesh')
  var i3099 = i3097[2]
  var i3098 = []
  for(var i = 0; i < i3099.length; i += 2) {
  request.r(i3099[i + 0], i3099[i + 1], 2, i3098, '')
  }
  i3096.bones = i3098
  i3096.updateWhenOffscreen = !!i3097[3]
  i3096.localBounds = i3097[4]
  request.r(i3097[5], i3097[6], 0, i3096, 'rootBone')
  var i3101 = i3097[7]
  var i3100 = []
  for(var i = 0; i < i3101.length; i += 1) {
    i3100.push( request.d('Luna.Unity.DTO.UnityEngine.Components.SkinnedMeshRenderer+BlendShapeWeight', i3101[i + 0]) );
  }
  i3096.blendShapesWeights = i3100
  i3096.enabled = !!i3097[8]
  request.r(i3097[9], i3097[10], 0, i3096, 'sharedMaterial')
  var i3103 = i3097[11]
  var i3102 = []
  for(var i = 0; i < i3103.length; i += 2) {
  request.r(i3103[i + 0], i3103[i + 1], 2, i3102, '')
  }
  i3096.sharedMaterials = i3102
  i3096.receiveShadows = !!i3097[12]
  i3096.shadowCastingMode = i3097[13]
  i3096.sortingLayerID = i3097[14]
  i3096.sortingOrder = i3097[15]
  i3096.lightmapIndex = i3097[16]
  i3096.lightmapSceneIndex = i3097[17]
  i3096.lightmapScaleOffset = new pc.Vec4( i3097[18], i3097[19], i3097[20], i3097[21] )
  i3096.lightProbeUsage = i3097[22]
  i3096.reflectionProbeUsage = i3097[23]
  return i3096
}

Deserializers["Luna.Unity.DTO.UnityEngine.Components.SkinnedMeshRenderer+BlendShapeWeight"] = function (request, data, root) {
  var i3106 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Components.SkinnedMeshRenderer+BlendShapeWeight' )
  var i3107 = data
  i3106.weight = i3107[0]
  return i3106
}

Deserializers["FinishRaceTrigger"] = function (request, data, root) {
  var i3108 = root || request.c( 'FinishRaceTrigger' )
  var i3109 = data
  i3108.ActiveFlags = i3109[0]
  i3108.LeftOffset = i3109[1]
  i3108.RightOffset = i3109[2]
  request.r(i3109[3], i3109[4], 0, i3108, 'deathScaleEffect')
  i3108.colliderOffsets = new pc.Vec3( i3109[5], i3109[6], i3109[7] )
  i3108.colliderSize = new pc.Vec3( i3109[8], i3109[9], i3109[10] )
  request.r(i3109[11], i3109[12], 0, i3108, '_tutElement')
  request.r(i3109[13], i3109[14], 0, i3108, '_transform')
  i3108._entityType = i3109[15]
  i3108.damage = i3109[16]
  i3108.targetMask = UnityEngine.LayerMask.FromIntegerValue( i3109[17] )
  i3108.size = new pc.Vec2( i3109[18], i3109[19] )
  i3108.shapeType = i3109[20]
  var i3111 = i3109[21]
  var i3110 = new (System.Collections.Generic.List$1(Bridge.ns('UnityEngine.MonoBehaviour')))
  for(var i = 0; i < i3111.length; i += 2) {
  request.r(i3111[i + 0], i3111[i + 1], 1, i3110, '')
  }
  i3108._components = i3110
  i3108.autoAddHitTextFlyEffectAtRuntime = !!i3109[22]
  return i3108
}

Deserializers["GamePlay.Items.CashTowerController"] = function (request, data, root) {
  var i3112 = root || request.c( 'GamePlay.Items.CashTowerController' )
  var i3113 = data
  i3112.ActiveFlags = i3113[0]
  i3112.LeftOffset = i3113[1]
  i3112.RightOffset = i3113[2]
  request.r(i3113[3], i3113[4], 0, i3112, 'deathScaleEffect')
  request.r(i3113[5], i3113[6], 0, i3112, 'healthComponent')
  request.r(i3113[7], i3113[8], 0, i3112, 'currentHpText')
  request.r(i3113[9], i3113[10], 0, i3112, 'maxHpText')
  request.r(i3113[11], i3113[12], 0, i3112, 'blockDebrisController')
  request.r(i3113[13], i3113[14], 0, i3112, 'hitTextFlyEffect')
  request.r(i3113[15], i3113[16], 0, i3112, 'baseMesh')
  i3112.baseColor = new pc.Color(i3113[17], i3113[18], i3113[19], i3113[20])
  request.r(i3113[21], i3113[22], 0, i3112, 'towerVisualRoot')
  var i3115 = i3113[23]
  var i3114 = []
  for(var i = 0; i < i3115.length; i += 1) {
    i3114.push( i3115[i + 0] );
  }
  i3112.colorPropertyNames = i3114
  i3112.destroySfx = i3113[24]
  i3112.hitByWheelSfx = i3113[25]
  request.r(i3113[26], i3113[27], 0, i3112, 'moneyRoot')
  i3112.moneyDropImpulse = i3113[28]
  i3112.moneyGroundY = i3113[29]
  i3112.dropMoneyOnWheelDestroy = !!i3113[30]
  i3112.scaleUp = i3113[31]
  i3112.scaleUpDuration = i3113[32]
  i3112.scaleDownDuration = i3113[33]
  i3112.onTowerDestroyedFallback = request.d('UnityEngine.Events.UnityEvent', i3113[34], i3112.onTowerDestroyedFallback)
  request.r(i3113[35], i3113[36], 0, i3112, 'flowProvider')
  request.r(i3113[37], i3113[38], 0, i3112, '_hitComponent')
  i3112.colliderOffsets = new pc.Vec3( i3113[39], i3113[40], i3113[41] )
  i3112.colliderSize = new pc.Vec3( i3113[42], i3113[43], i3113[44] )
  request.r(i3113[45], i3113[46], 0, i3112, '_tutElement')
  request.r(i3113[47], i3113[48], 0, i3112, '_transform')
  i3112._entityType = i3113[49]
  i3112.damage = i3113[50]
  i3112.targetMask = UnityEngine.LayerMask.FromIntegerValue( i3113[51] )
  i3112.size = new pc.Vec2( i3113[52], i3113[53] )
  i3112.shapeType = i3113[54]
  var i3117 = i3113[55]
  var i3116 = new (System.Collections.Generic.List$1(Bridge.ns('UnityEngine.MonoBehaviour')))
  for(var i = 0; i < i3117.length; i += 2) {
  request.r(i3117[i + 0], i3117[i + 1], 1, i3116, '')
  }
  i3112._components = i3116
  i3112.autoAddHitTextFlyEffectAtRuntime = !!i3113[56]
  return i3112
}

Deserializers["UnityEngine.Events.UnityEvent"] = function (request, data, root) {
  var i3120 = root || request.c( 'UnityEngine.Events.UnityEvent' )
  var i3121 = data
  i3120.m_PersistentCalls = request.d('UnityEngine.Events.PersistentCallGroup', i3121[0], i3120.m_PersistentCalls)
  return i3120
}

Deserializers["GamePlay.Effects.BlockDebrisController"] = function (request, data, root) {
  var i3122 = root || request.c( 'GamePlay.Effects.BlockDebrisController' )
  var i3123 = data
  i3122.BaseColor = new pc.Color(i3123[0], i3123[1], i3123[2], i3123[3])
  request.r(i3123[4], i3123[5], 0, i3122, 'hitComponent')
  request.r(i3123[6], i3123[7], 0, i3122, 'debrisPrefab')
  i3122.minBlocks = i3123[8]
  i3122.maxBlocks = i3123[9]
  i3122.explosionForce = i3123[10]
  i3122.upwardForce = i3123[11]
  i3122.lifetime = i3123[12]
  i3122.blockScaleRange = new pc.Vec2( i3123[13], i3123[14] )
  return i3122
}

Deserializers["NewEraTrigger"] = function (request, data, root) {
  var i3124 = root || request.c( 'NewEraTrigger' )
  var i3125 = data
  i3124.WaitForTrigger = !!i3125[0]
  i3124.OnTrigger = request.d('UnityEngine.Events.UnityEvent', i3125[1], i3124.OnTrigger)
  i3124.ActiveFlags = i3125[2]
  i3124.LeftOffset = i3125[3]
  i3124.RightOffset = i3125[4]
  request.r(i3125[5], i3125[6], 0, i3124, 'deathScaleEffect')
  i3124.hitByWheelSfx = i3125[7]
  i3124.endGameFallbackDelay = i3125[8]
  i3124.colliderOffsets = new pc.Vec3( i3125[9], i3125[10], i3125[11] )
  i3124.colliderSize = new pc.Vec3( i3125[12], i3125[13], i3125[14] )
  request.r(i3125[15], i3125[16], 0, i3124, '_tutElement')
  request.r(i3125[17], i3125[18], 0, i3124, '_transform')
  i3124._entityType = i3125[19]
  i3124.damage = i3125[20]
  i3124.targetMask = UnityEngine.LayerMask.FromIntegerValue( i3125[21] )
  i3124.size = new pc.Vec2( i3125[22], i3125[23] )
  i3124.shapeType = i3125[24]
  var i3127 = i3125[25]
  var i3126 = new (System.Collections.Generic.List$1(Bridge.ns('UnityEngine.MonoBehaviour')))
  for(var i = 0; i < i3127.length; i += 2) {
  request.r(i3127[i + 0], i3127[i + 1], 1, i3126, '')
  }
  i3124._components = i3126
  i3124.autoAddHitTextFlyEffectAtRuntime = !!i3125[26]
  return i3124
}

Deserializers["GamePlay.Items.CapacityIncreaseFactory"] = function (request, data, root) {
  var i3128 = root || request.c( 'GamePlay.Items.CapacityIncreaseFactory' )
  var i3129 = data
  i3128.Data = request.d('GamePlay.Items.CapacityIncreaseFactoryData', i3129[0], i3128.Data)
  i3128.ActiveFlags = i3129[1]
  i3128.LeftOffset = i3129[2]
  i3128.RightOffset = i3129[3]
  request.r(i3129[4], i3129[5], 0, i3128, 'deathScaleEffect')
  request.r(i3129[6], i3129[7], 0, i3128, 'valueText')
  request.r(i3129[8], i3129[9], 0, i3128, 'progressSprite')
  var i3131 = i3129[10]
  var i3130 = []
  for(var i = 0; i < i3131.length; i += 1) {
    i3130.push( request.d('GamePlay.Items.CapacityIncreaseFactory+FormationConfig', i3131[i + 0]) );
  }
  i3128.formations = i3130
  i3128.beltScale = i3129[11]
  i3128.deferPreviewUnitsUntilGameStart = !!i3129[12]
  i3128.previewActivationRangeX = i3129[13]
  i3128.previewActivationRangeZ = i3129[14]
  request.r(i3129[15], i3129[16], 0, i3128, 'armorParent')
  request.r(i3129[17], i3129[18], 0, i3128, 'armorText')
  var i3133 = i3129[19]
  var i3132 = []
  for(var i = 0; i < i3133.length; i += 2) {
  request.r(i3133[i + 0], i3133[i + 1], 2, i3132, '')
  }
  i3128.arrows = i3132
  i3128.waveSpeed = i3129[20]
  i3128.flashDuration = i3129[21]
  i3128.baseBrightness = i3129[22]
  i3128.activeBrightness = i3129[23]
  i3128.sustainDuration = i3129[24]
  i3128.hitByWheelSound = i3129[25]
  i3128.levelUpSfx = i3129[26]
  request.r(i3129[27], i3129[28], 0, i3128, 'levelUpVfxPrefab')
  request.r(i3129[29], i3129[30], 0, i3128, 'levelUpVfxRoot')
  i3128.levelUpVfxCooldown = i3129[31]
  i3128.useSlotVfxChildren = !!i3129[32]
  i3128.disableSlotVfxAfterPlay = !!i3129[33]
  request.r(i3129[34], i3129[35], 0, i3128, 'hitTextFlyEffect')
  request.r(i3129[36], i3129[37], 0, i3128, 'hitComponent')
  request.r(i3129[38], i3129[39], 0, i3128, 'healthComponent')
  i3128.scaleUp = i3129[40]
  i3128.scaleUpDuration = i3129[41]
  i3128.scaleDownDuration = i3129[42]
  request.r(i3129[43], i3129[44], 0, i3128, 'brickFallSettings')
  i3128.onlyCenterOscillates = !!i3129[45]
  i3128.centerXThreshold = i3129[46]
  i3128.forceImmortal = !!i3129[47]
  i3128.colliderOffsets = new pc.Vec3( i3129[48], i3129[49], i3129[50] )
  i3128.colliderSize = new pc.Vec3( i3129[51], i3129[52], i3129[53] )
  request.r(i3129[54], i3129[55], 0, i3128, '_tutElement')
  request.r(i3129[56], i3129[57], 0, i3128, '_transform')
  i3128._entityType = i3129[58]
  i3128.damage = i3129[59]
  i3128.targetMask = UnityEngine.LayerMask.FromIntegerValue( i3129[60] )
  i3128.size = new pc.Vec2( i3129[61], i3129[62] )
  i3128.shapeType = i3129[63]
  var i3135 = i3129[64]
  var i3134 = new (System.Collections.Generic.List$1(Bridge.ns('UnityEngine.MonoBehaviour')))
  for(var i = 0; i < i3135.length; i += 2) {
  request.r(i3135[i + 0], i3135[i + 1], 1, i3134, '')
  }
  i3128._components = i3134
  i3128.autoAddHitTextFlyEffectAtRuntime = !!i3129[65]
  return i3128
}

Deserializers["GamePlay.Items.CapacityIncreaseFactoryData"] = function (request, data, root) {
  var i3136 = root || request.c( 'GamePlay.Items.CapacityIncreaseFactoryData' )
  var i3137 = data
  i3136.Level = i3137[0]
  i3136.Type = i3137[1]
  i3136.Value = i3137[2]
  i3136.Armor = i3137[3]
  return i3136
}

Deserializers["GamePlay.Items.CapacityIncreaseFactory+FormationConfig"] = function (request, data, root) {
  var i3140 = root || request.c( 'GamePlay.Items.CapacityIncreaseFactory+FormationConfig' )
  var i3141 = data
  i3140.Name = i3141[0]
  i3140.TargetCount = i3141[1]
  var i3143 = i3141[2]
  var i3142 = []
  for(var i = 0; i < i3143.length; i += 2) {
  request.r(i3143[i + 0], i3143[i + 1], 2, i3142, '')
  }
  i3140.Slots = i3142
  return i3140
}

Deserializers["CapacityIncreasePillar"] = function (request, data, root) {
  var i3146 = root || request.c( 'CapacityIncreasePillar' )
  var i3147 = data
  i3146.Data = request.d('StatModifierCapacityData', i3147[0], i3146.Data)
  i3146.ActiveFlags = i3147[1]
  i3146.LeftOffset = i3147[2]
  i3146.RightOffset = i3147[3]
  request.r(i3147[4], i3147[5], 0, i3146, 'deathScaleEffect')
  request.r(i3147[6], i3147[7], 0, i3146, 'bricksRoot')
  i3146.bricksPerDamage = i3147[8]
  i3146.reduceBricksPerDamage = !!i3147[9]
  i3146.maxVisualBricksPerHit = i3147[10]
  i3146.maxBricksInFlight = i3147[11]
  i3146.maxVisualBricksPerBurst = i3147[12]
  i3146.minVisualSpawnInterval = i3147[13]
  i3146.batchCapacityGainPerFrame = !!i3147[14]
  request.r(i3147[15], i3147[16], 0, i3146, 'brickLayer')
  request.r(i3147[17], i3147[18], 0, i3146, '_brickFallSettings')
  var i3149 = i3147[19]
  var i3148 = new (System.Collections.Generic.List$1(Bridge.ns('BrickLayer')))
  for(var i = 0; i < i3149.length; i += 2) {
  request.r(i3149[i + 0], i3149[i + 1], 1, i3148, '')
  }
  i3146.replacementLayerPrefabs = i3148
  i3146.layerReturnDelay = i3147[20]
  var i3151 = i3147[21]
  var i3150 = new (System.Collections.Generic.List$1(Bridge.ns('UnityEngine.Material')))
  for(var i = 0; i < i3151.length; i += 2) {
  request.r(i3151[i + 0], i3151[i + 1], 1, i3150, '')
  }
  i3146.brickMats = i3150
  request.r(i3147[22], i3147[23], 0, i3146, 'insideLayerRenderer')
  i3146.scaleUp = i3147[24]
  i3146.scaleUpDuration = i3147[25]
  i3146.scaleDownDuration = i3147[26]
  request.r(i3147[27], i3147[28], 0, i3146, 'hitTextFlyEffect')
  request.r(i3147[29], i3147[30], 0, i3146, 'hitComponent')
  i3146.isChainedPillar = !!i3147[31]
  request.r(i3147[32], i3147[33], 0, i3146, 'chain')
  i3146._currentLayerCount = i3147[34]
  i3146._currentBrickIndex = i3147[35]
  i3146.colliderOffsets = new pc.Vec3( i3147[36], i3147[37], i3147[38] )
  i3146.colliderSize = new pc.Vec3( i3147[39], i3147[40], i3147[41] )
  request.r(i3147[42], i3147[43], 0, i3146, '_tutElement')
  request.r(i3147[44], i3147[45], 0, i3146, '_transform')
  i3146._entityType = i3147[46]
  i3146.damage = i3147[47]
  i3146.targetMask = UnityEngine.LayerMask.FromIntegerValue( i3147[48] )
  i3146.size = new pc.Vec2( i3147[49], i3147[50] )
  i3146.shapeType = i3147[51]
  var i3153 = i3147[52]
  var i3152 = new (System.Collections.Generic.List$1(Bridge.ns('UnityEngine.MonoBehaviour')))
  for(var i = 0; i < i3153.length; i += 2) {
  request.r(i3153[i + 0], i3153[i + 1], 1, i3152, '')
  }
  i3146._components = i3152
  i3146.autoAddHitTextFlyEffectAtRuntime = !!i3147[53]
  return i3146
}

Deserializers["StatModifierCapacityData"] = function (request, data, root) {
  var i3154 = root || request.c( 'StatModifierCapacityData' )
  var i3155 = data
  i3154.Type = i3155[0]
  i3154.Value = i3155[1]
  i3154.Armor = i3155[2]
  return i3154
}

Deserializers["MilestoneOnMap"] = function (request, data, root) {
  var i3160 = root || request.c( 'MilestoneOnMap' )
  var i3161 = data
  i3160.duration = i3161[0]
  request.r(i3161[1], i3161[2], 0, i3160, 'mileStoneTrans')
  request.r(i3161[3], i3161[4], 0, i3160, '_transform')
  i3160._entityType = i3161[5]
  return i3160
}

Deserializers["GamePlay.Characters.CharacterUnit"] = function (request, data, root) {
  var i3162 = root || request.c( 'GamePlay.Characters.CharacterUnit' )
  var i3163 = data
  i3162.Level = i3163[0]
  var i3165 = i3163[1]
  var i3164 = new (System.Collections.Generic.List$1(Bridge.ns('UnityEngine.MonoBehaviour')))
  for(var i = 0; i < i3165.length; i += 2) {
  request.r(i3165[i + 0], i3165[i + 1], 1, i3164, '')
  }
  i3162.components = i3164
  request.r(i3163[2], i3163[3], 0, i3162, 'weaponHolder')
  request.r(i3163[4], i3163[5], 0, i3162, 'projectilePoint')
  request.r(i3163[6], i3163[7], 0, i3162, 'effectComponent')
  i3162.attackSfx = i3163[8]
  i3162.maxAttackSfxPerFrame = i3163[9]
  i3162.playAttackVfxOnObstacleHit = !!i3163[10]
  i3162.maxAttackVfxPerFrame = i3163[11]
  i3162.obstacleAttackDespawnDelay = i3163[12]
  i3162.enemyAttackDespawnDelay = i3163[13]
  request.r(i3163[14], i3163[15], 0, i3162, 'overrideCharacterList')
  i3162.moveSpeed = i3163[16]
  i3162.hitShapeType = i3163[17]
  i3162.hitColliderSize = new pc.Vec3( i3163[18], i3163[19], i3163[20] )
  request.r(i3163[21], i3163[22], 0, i3162, 'dieVfxPrefab')
  i3162.dieVfxOffset = new pc.Vec3( i3163[23], i3163[24], i3163[25] )
  i3162.dieVfxLifetime = i3163[26]
  i3162.maxDeathVfxPerFrame = i3163[27]
  i3162.playDeathVfxOnAttackDespawn = !!i3163[28]
  request.r(i3163[29], i3163[30], 0, i3162, '_mainRenderer')
  request.r(i3163[31], i3163[32], 0, i3162, '_transform')
  i3162._entityType = i3163[33]
  return i3162
}

Deserializers["PlayerArmy.PlayerArmyEffectSystem"] = function (request, data, root) {
  var i3166 = root || request.c( 'PlayerArmy.PlayerArmyEffectSystem' )
  var i3167 = data
  request.r(i3167[0], i3167[1], 0, i3166, 'effectComponent')
  return i3166
}

Deserializers["PlayerArmy.PlayerArmySystem"] = function (request, data, root) {
  var i3168 = root || request.c( 'PlayerArmy.PlayerArmySystem' )
  var i3169 = data
  request.r(i3169[0], i3169[1], 0, i3168, 'bodyRoot')
  i3168.fallbackForwardSpeed = i3169[2]
  i3168.fallbackSpeedChangeRate = i3169[3]
  i3168.inputSensitivity = i3169[4]
  i3168.strafeFollowMultiplier = i3169[5]
  i3168.xLimit = i3169[6]
  i3168.collisionCheckRangeX = i3169[7]
  i3168.collisionCheckRangeZ = i3169[8]
  i3168.collisionSize = new pc.Vec2( i3169[9], i3169[10] )
  request.r(i3169[11], i3169[12], 0, i3168, 'characterList')
  i3168.fallbackCharacterLevel = i3169[13]
  i3168.maxActiveSpawnedUnits = i3169[14]
  i3168.unitSpacing = i3169[15]
  i3168.attackMode = i3169[16]
  i3168.meleeAttackSize = new pc.Vec2( i3169[17], i3169[18] )
  i3168.rangedAttackSize = new pc.Vec2( i3169[19], i3169[20] )
  i3168.attackOriginOffset = i3169[21]
  i3168.attackInterval = i3169[22]
  i3168.attackDamage = i3169[23]
  i3168.projectileDistance = i3169[24]
  i3168.projectileDuration = i3169[25]
  i3168.projectileRotationSpeed = i3169[26]
  request.r(i3169[27], i3169[28], 0, i3168, 'weaponProjectilePrefab')
  request.r(i3169[29], i3169[30], 0, i3168, 'inputManager')
  request.r(i3169[31], i3169[32], 0, i3168, 'effectSystem')
  var i3171 = i3169[33]
  var i3170 = new (System.Collections.Generic.List$1(Bridge.ns('GamePlay.Characters.CharacterUnit')))
  for(var i = 0; i < i3171.length; i += 2) {
  request.r(i3171[i + 0], i3171[i + 1], 1, i3170, '')
  }
  i3168.characterUnits = i3170
  return i3168
}

Deserializers["Luna.Unity.DTO.UnityEngine.Scene.Scene"] = function (request, data, root) {
  var i3174 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Scene.Scene' )
  var i3175 = data
  i3174.name = i3175[0]
  i3174.index = i3175[1]
  i3174.startup = !!i3175[2]
  return i3174
}

Deserializers["GamePlay.CollisionSystems.CollisionSystem"] = function (request, data, root) {
  var i3176 = root || request.c( 'GamePlay.CollisionSystems.CollisionSystem' )
  var i3177 = data
  return i3176
}

Deserializers["GamePlay.CombatSystems.CombatSystem"] = function (request, data, root) {
  var i3178 = root || request.c( 'GamePlay.CombatSystems.CombatSystem' )
  var i3179 = data
  i3178.broadPhaseRangeX = i3179[0]
  i3178.broadPhaseRangeZ = i3179[1]
  i3178.broadPhasePadding = i3179[2]
  return i3178
}

Deserializers["GamePlay.OscillationSystems.OscillationSystem"] = function (request, data, root) {
  var i3180 = root || request.c( 'GamePlay.OscillationSystems.OscillationSystem' )
  var i3181 = data
  i3180._speed = i3181[0]
  return i3180
}

Deserializers["GamePlay.CombatSystems.EnemyProjectileSystem"] = function (request, data, root) {
  var i3182 = root || request.c( 'GamePlay.CombatSystems.EnemyProjectileSystem' )
  var i3183 = data
  request.r(i3183[0], i3183[1], 0, i3182, 'playerWheelRef')
  return i3182
}

Deserializers["GamePlay.Map.MapGenerator"] = function (request, data, root) {
  var i3184 = root || request.c( 'GamePlay.Map.MapGenerator' )
  var i3185 = data
  var i3187 = i3185[0]
  var i3186 = new (System.Collections.Generic.List$1(Bridge.ns('GamePlay.Roads.RoadSegment')))
  for(var i = 0; i < i3187.length; i += 2) {
  request.r(i3187[i + 0], i3187[i + 1], 1, i3186, '')
  }
  i3184.activeSegments = i3186
  request.r(i3185[1], i3185[2], 0, i3184, 'mapData')
  request.r(i3185[3], i3185[4], 0, i3184, 'backGroundParent')
  i3184.clearAllBackgroundChildren = !!i3185[5]
  i3184.enablePassedBackgroundCulling = !!i3185[6]
  i3184.cullCheckInterval = i3185[7]
  i3184.cullDistanceBehindWheel = i3185[8]
  i3184.cullDistanceAheadWheel = i3185[9]
  i3184.startupCullDistanceAheadWheel = i3185[10]
  i3184.cullVisibilityPadding = i3185[11]
  i3184.cullUpdateMoveThreshold = i3185[12]
  i3184.mapForwardAxis = i3185[13]
  i3184.forwardAxisPositive = !!i3185[14]
  i3184.disableWholeBackgroundChunk = !!i3185[15]
  return i3184
}

Deserializers["GamePlay.Map.MapContentGenerator"] = function (request, data, root) {
  var i3190 = root || request.c( 'GamePlay.Map.MapContentGenerator' )
  var i3191 = data
  var i3193 = i3191[0]
  var i3192 = new (System.Collections.Generic.List$1(Bridge.ns('GamePlay.Items.ItemUnit')))
  for(var i = 0; i < i3193.length; i += 2) {
  request.r(i3193[i + 0], i3193[i + 1], 1, i3192, '')
  }
  i3190.generatedObjects = i3192
  request.r(i3191[1], i3191[2], 0, i3190, 'contentData')
  request.r(i3191[3], i3191[4], 0, i3190, 'mapGenerator')
  i3190.spawnItemsPerFrame = i3191[5]
  var i3195 = i3191[6]
  var i3194 = new (System.Collections.Generic.List$1(Bridge.ns('UnityEngine.GameObject')))
  for(var i = 0; i < i3195.length; i += 2) {
  request.r(i3195[i + 0], i3195[i + 1], 1, i3194, '')
  }
  i3190.spawnablePrefabs = i3194
  i3190.laneWidth = i3191[7]
  i3190.spawnChance = i3191[8]
  i3190.minDistanceBetweenObjects = i3191[9]
  request.r(i3191[10], i3191[11], 0, i3190, 'gridPrefab')
  i3190.gridSpacingX = i3191[12]
  i3190.gridSpacingY = i3191[13]
  i3190.gridRows = i3191[14]
  return i3190
}

Deserializers["GameplayManager"] = function (request, data, root) {
  var i3200 = root || request.c( 'GameplayManager' )
  var i3201 = data
  request.r(i3201[0], i3201[1], 0, i3200, 'Turnable')
  i3200.TurnableSpawnOffset = i3201[2]
  i3200.followHorizontal = !!i3201[3]
  request.r(i3201[4], i3201[5], 0, i3200, 'gamePlayVariable')
  request.r(i3201[6], i3201[7], 0, i3200, 'playableEra')
  request.r(i3201[8], i3201[9], 0, i3200, 'playableContent')
  i3200.autoGenerateMapInEditor = !!i3201[10]
  i3200.autoGenerateContentInEditor = !!i3201[11]
  i3200.regenerateOnEraChangeOnly = !!i3201[12]
  i3200.usePrebakedMapInPlayMode = !!i3201[13]
  i3200.usePrebakedContentInPlayMode = !!i3201[14]
  i3200.activeTurnable = !!i3201[15]
  i3200.disableEndGameCameraSwitch = !!i3201[16]
  i3200.useCtaOnlyEndgameMode = !!i3201[17]
  var i3203 = i3201[18]
  var i3202 = new (System.Collections.Generic.List$1(Bridge.ns('GamePlay.Crushers.CardSpawnRequestData')))
  for(var i = 0; i < i3203.length; i += 1) {
    i3202.add(request.d('GamePlay.Crushers.CardSpawnRequestData', i3203[i + 0]));
  }
  i3200.initialCards = i3202
  i3200.winEndcardSfx = i3201[19]
  request.r(i3201[20], i3201[21], 0, i3200, 'mapGenerator')
  request.r(i3201[22], i3201[23], 0, i3200, 'contentGenerator')
  request.r(i3201[24], i3201[25], 0, i3200, 'playerArmyPrefab')
  i3200.initItemsPerFrame = i3201[26]
  i3200.spawnItemsPerFrame = i3201[27]
  i3200.waitForTapBeforeGameplay = !!i3201[28]
  i3200.autoStartIfTutorialMissing = !!i3201[29]
  i3200.showMilestoneOnWin = !!i3201[30]
  i3200.milestoneEndcardDelay = i3201[31]
  return i3200
}

Deserializers["GamePlay.Inputs.InputManager"] = function (request, data, root) {
  var i3204 = root || request.c( 'GamePlay.Inputs.InputManager' )
  var i3205 = data
  i3204.sensitivity = i3205[0]
  return i3204
}

Deserializers["PoolManager"] = function (request, data, root) {
  var i3206 = root || request.c( 'PoolManager' )
  var i3207 = data
  i3206.maxInactivePerPrefab = i3207[0]
  return i3206
}

Deserializers["GamePlay.Enemies.EnemyManager"] = function (request, data, root) {
  var i3208 = root || request.c( 'GamePlay.Enemies.EnemyManager' )
  var i3209 = data
  request.r(i3209[0], i3209[1], 0, i3208, 'enemyVariable')
  return i3208
}

Deserializers["GamePlay.Managers.ConveyorManager"] = function (request, data, root) {
  var i3210 = root || request.c( 'GamePlay.Managers.ConveyorManager' )
  var i3211 = data
  var i3213 = i3211[0]
  var i3212 = new (System.Collections.Generic.List$1(Bridge.ns('GamePlay.Managers.ConveyorManager+LaneData')))
  for(var i = 0; i < i3213.length; i += 1) {
    i3212.add(request.d('GamePlay.Managers.ConveyorManager+LaneData', i3213[i + 0]));
  }
  i3210.lanes = i3212
  i3210.beltSpeed = i3211[1]
  i3210.minSpacing = i3211[2]
  i3210.beltYOffset = i3211[3]
  i3210.jumpHeight = i3211[4]
  i3210.entryJumpDuration = i3211[5]
  i3210.exitJumpDuration = i3211[6]
  i3210.jumpForwardOffset = i3211[7]
  i3210.rotationSpeed = i3211[8]
  i3210.legacyBeltXOffset = i3211[9]
  return i3210
}

Deserializers["GamePlay.Managers.ConveyorManager+LaneData"] = function (request, data, root) {
  var i3216 = root || request.c( 'GamePlay.Managers.ConveyorManager+LaneData' )
  var i3217 = data
  i3216.laneName = i3217[0]
  i3216.beltXOffset = i3217[1]
  var i3219 = i3217[2]
  var i3218 = new (System.Collections.Generic.List$1(Bridge.ns('GamePlay.Items.CapacityIncreaseGate')))
  for(var i = 0; i < i3219.length; i += 2) {
  request.r(i3219[i + 0], i3219[i + 1], 1, i3218, '')
  }
  i3216.soldierIncreaseGates = i3218
  var i3221 = i3217[3]
  var i3220 = new (System.Collections.Generic.List$1(Bridge.ns('System.Single')))
  for(var i = 0; i < i3221.length; i += 1) {
    i3220.add(i3221[i + 0]);
  }
  i3216.gatePositions = i3220
  i3216.Count = i3217[4]
  return i3216
}

Deserializers["SoundManager"] = function (request, data, root) {
  var i3226 = root || request.c( 'SoundManager' )
  var i3227 = data
  request.r(i3227[0], i3227[1], 0, i3226, 'soundDataSO')
  var i3229 = i3227[2]
  var i3228 = new (System.Collections.Generic.List$1(Bridge.ns('UnityEngine.AudioClip')))
  for(var i = 0; i < i3229.length; i += 2) {
  request.r(i3229[i + 0], i3229[i + 1], 1, i3228, '')
  }
  i3226.backgroundMusics = i3228
  request.r(i3227[3], i3227[4], 0, i3226, 'audioMixer')
  request.r(i3227[5], i3227[6], 0, i3226, 'bgMusicSource')
  request.r(i3227[7], i3227[8], 0, i3226, 'fxMusicSource')
  request.r(i3227[9], i3227[10], 0, i3226, 'fallbackAudioAnchor')
  var i3231 = i3227[11]
  var i3230 = []
  for(var i = 0; i < i3231.length; i += 1) {
    i3230.push( i3231[i + 0] );
  }
  i3226.prewarmSfxClips = i3230
  return i3226
}

Deserializers["Luna.Unity.DTO.UnityEngine.Components.Light"] = function (request, data, root) {
  var i3236 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Components.Light' )
  var i3237 = data
  i3236.type = i3237[0]
  i3236.color = new pc.Color(i3237[1], i3237[2], i3237[3], i3237[4])
  i3236.cullingMask = i3237[5]
  i3236.intensity = i3237[6]
  i3236.range = i3237[7]
  i3236.spotAngle = i3237[8]
  i3236.shadows = i3237[9]
  i3236.shadowNormalBias = i3237[10]
  i3236.shadowBias = i3237[11]
  i3236.shadowStrength = i3237[12]
  i3236.shadowResolution = i3237[13]
  i3236.lightmapBakeType = i3237[14]
  i3236.renderMode = i3237[15]
  request.r(i3237[16], i3237[17], 0, i3236, 'cookie')
  i3236.cookieSize = i3237[18]
  i3236.shadowNearPlane = i3237[19]
  i3236.occlusionMaskChannel = i3237[20]
  i3236.isBaked = !!i3237[21]
  i3236.mixedLightingMode = i3237[22]
  i3236.enabled = !!i3237[23]
  return i3236
}

Deserializers["CameraManager"] = function (request, data, root) {
  var i3238 = root || request.c( 'CameraManager' )
  var i3239 = data
  i3238.OnCameraStateChanged = request.d('UnityEngine.Events.UnityEvent`1[[CameraFollow+CameraStateName, Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null]]', i3239[0], i3238.OnCameraStateChanged)
  i3238.OnTrackPreviewComplete = request.d('UnityEngine.Events.UnityEvent', i3239[1], i3238.OnTrackPreviewComplete)
  request.r(i3239[2], i3239[3], 0, i3238, 'cameraFollow')
  i3238.autoTransitionAfterPreview = !!i3239[4]
  i3238.stateAfterTrackPreview = i3239[5]
  return i3238
}

Deserializers["UnityEngine.Events.UnityEvent`1[[CameraFollow+CameraStateName, Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null]]"] = function (request, data, root) {
  var i3240 = root || new (UnityEngine.Events.UnityEvent$1( Bridge.ns( 'CameraStateName' ) ))
  var i3241 = data
  i3240.m_PersistentCalls = request.d('UnityEngine.Events.PersistentCallGroup', i3241[0], i3240.m_PersistentCalls)
  return i3240
}

Deserializers["CameraFollow"] = function (request, data, root) {
  var i3242 = root || request.c( 'CameraFollow' )
  var i3243 = data
  request.r(i3243[0], i3243[1], 0, i3242, 'mainCamera')
  i3242.transitionMode = i3243[2]
  i3242.transitionDuration = i3243[3]
  var i3245 = i3243[4]
  var i3244 = new (System.Collections.Generic.List$1(Bridge.ns('CameraState')))
  for(var i = 0; i < i3245.length; i += 2) {
  request.r(i3245[i + 0], i3245[i + 1], 1, i3244, '')
  }
  i3242.cameraStates = i3244
  i3242.defaultStateName = i3243[5]
  request.r(i3243[6], i3243[7], 0, i3242, 'currentState')
  i3242.capacityBarPlaneY = i3243[8]
  request.r(i3243[9], i3243[10], 0, i3242, 'trackPreviewStartPoint')
  request.r(i3243[11], i3243[12], 0, i3242, 'trackPreviewEndPoint')
  i3242.showCameraPath = !!i3243[13]
  i3242.showAllCameraPaths = !!i3243[14]
  return i3242
}

Deserializers["Luna.Unity.DTO.UnityEngine.Components.Camera"] = function (request, data, root) {
  var i3248 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Components.Camera' )
  var i3249 = data
  i3248.aspect = i3249[0]
  i3248.orthographic = !!i3249[1]
  i3248.orthographicSize = i3249[2]
  i3248.backgroundColor = new pc.Color(i3249[3], i3249[4], i3249[5], i3249[6])
  i3248.nearClipPlane = i3249[7]
  i3248.farClipPlane = i3249[8]
  i3248.fieldOfView = i3249[9]
  i3248.depth = i3249[10]
  i3248.clearFlags = i3249[11]
  i3248.cullingMask = i3249[12]
  i3248.rect = i3249[13]
  request.r(i3249[14], i3249[15], 0, i3248, 'targetTexture')
  i3248.usePhysicalProperties = !!i3249[16]
  i3248.focalLength = i3249[17]
  i3248.sensorSize = new pc.Vec2( i3249[18], i3249[19] )
  i3248.lensShift = new pc.Vec2( i3249[20], i3249[21] )
  i3248.gateFit = i3249[22]
  i3248.commandBufferCount = i3249[23]
  i3248.cameraType = i3249[24]
  i3248.enabled = !!i3249[25]
  return i3248
}

Deserializers["UnityEngine.UI.GraphicRaycaster"] = function (request, data, root) {
  var i3250 = root || request.c( 'UnityEngine.UI.GraphicRaycaster' )
  var i3251 = data
  i3250.m_IgnoreReversedGraphics = !!i3251[0]
  i3250.m_BlockingObjects = i3251[1]
  i3250.m_BlockingMask = UnityEngine.LayerMask.FromIntegerValue( i3251[2] )
  return i3250
}

Deserializers["LunaUIManager"] = function (request, data, root) {
  var i3252 = root || request.c( 'LunaUIManager' )
  var i3253 = data
  request.r(i3253[0], i3253[1], 0, i3252, 'tutorialLayer')
  request.r(i3253[2], i3253[3], 0, i3252, 'tutorialHand')
  request.r(i3253[4], i3253[5], 0, i3252, 'tutorialHandTrack')
  request.r(i3253[6], i3253[7], 0, i3252, 'tutorialTMPText')
  request.r(i3253[8], i3253[9], 0, i3252, 'tutorialTextLegacy')
  i3252.handMoveDistance = i3253[10]
  i3252.handMoveDuration = i3253[11]
  i3252.handOffset = new pc.Vec2( i3253[12], i3253[13] )
  i3252.textScaleUp = i3253[14]
  i3252.textScaleDuration = i3253[15]
  request.r(i3253[16], i3253[17], 0, i3252, 'endcardRoot')
  request.r(i3253[18], i3253[19], 0, i3252, 'endcardSingle')
  i3252.endcardDelay = i3253[20]
  i3252.endcardFadeDuration = i3253[21]
  request.r(i3253[22], i3253[23], 0, i3252, 'endcardCanvasGroup')
  var i3255 = i3253[24]
  var i3254 = new (System.Collections.Generic.List$1(Bridge.ns('UnityEngine.UI.Button')))
  for(var i = 0; i < i3255.length; i += 2) {
  request.r(i3255[i + 0], i3255[i + 1], 1, i3254, '')
  }
  i3252.ctaButtons = i3254
  i3252.buttonPulseScale = i3253[25]
  i3252.buttonPulseDuration = i3253[26]
  i3252.ctaOnlyPulseScale = i3253[27]
  i3252.ctaOnlyStartScale = i3253[28]
  i3252.ctaImpactStartScale = i3253[29]
  i3252.ctaImpactStartAngle = i3253[30]
  i3252.ctaImpactDuration = i3253[31]
  i3252.pauseOnTutorial = !!i3253[32]
  i3252.pauseOnEndcard = !!i3253[33]
  i3252.pauseTimeScaleOnEndcard = !!i3253[34]
  i3252.autoOpenStoreOnEndcard = !!i3253[35]
  return i3252
}

Deserializers["GoldAmountText"] = function (request, data, root) {
  var i3258 = root || request.c( 'GoldAmountText' )
  var i3259 = data
  request.r(i3259[0], i3259[1], 0, i3258, 'goldText')
  i3258.format = i3259[2]
  i3258.useThousandsSeparator = !!i3259[3]
  i3258.currencyKind = i3259[4]
  return i3258
}

Deserializers["Luna.Unity.DTO.UnityEngine.Components.CanvasGroup"] = function (request, data, root) {
  var i3260 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Components.CanvasGroup' )
  var i3261 = data
  i3260.m_Alpha = i3261[0]
  i3260.m_Interactable = !!i3261[1]
  i3260.m_BlocksRaycasts = !!i3261[2]
  i3260.m_IgnoreParentGroups = !!i3261[3]
  i3260.enabled = !!i3261[4]
  return i3260
}

Deserializers["WeaponCraft.WeaponCraftVisualSystem"] = function (request, data, root) {
  var i3262 = root || request.c( 'WeaponCraft.WeaponCraftVisualSystem' )
  var i3263 = data
  var i3265 = i3263[0]
  var i3264 = new (System.Collections.Generic.List$1(Bridge.ns('UnityEngine.RectTransform')))
  for(var i = 0; i < i3265.length; i += 2) {
  request.r(i3265[i + 0], i3265[i + 1], 1, i3264, '')
  }
  i3262.slots = i3264
  request.r(i3263[1], i3263[2], 0, i3262, 'itemRoot')
  return i3262
}

Deserializers["WeaponCraft.WeaponCraftSystem"] = function (request, data, root) {
  var i3268 = root || request.c( 'WeaponCraft.WeaponCraftSystem' )
  var i3269 = data
  request.r(i3269[0], i3269[1], 0, i3268, 'config')
  request.r(i3269[2], i3269[3], 0, i3268, 'visualSystem')
  return i3268
}

Deserializers["UIParticle"] = function (request, data, root) {
  var i3270 = root || request.c( 'UIParticle' )
  var i3271 = data
  return i3270
}

Deserializers["UnityEngine.UI.Button"] = function (request, data, root) {
  var i3272 = root || request.c( 'UnityEngine.UI.Button' )
  var i3273 = data
  i3272.m_OnClick = request.d('UnityEngine.UI.Button+ButtonClickedEvent', i3273[0], i3272.m_OnClick)
  i3272.m_Navigation = request.d('UnityEngine.UI.Navigation', i3273[1], i3272.m_Navigation)
  i3272.m_Transition = i3273[2]
  i3272.m_Colors = request.d('UnityEngine.UI.ColorBlock', i3273[3], i3272.m_Colors)
  i3272.m_SpriteState = request.d('UnityEngine.UI.SpriteState', i3273[4], i3272.m_SpriteState)
  i3272.m_AnimationTriggers = request.d('UnityEngine.UI.AnimationTriggers', i3273[5], i3272.m_AnimationTriggers)
  i3272.m_Interactable = !!i3273[6]
  request.r(i3273[7], i3273[8], 0, i3272, 'm_TargetGraphic')
  return i3272
}

Deserializers["UnityEngine.UI.Button+ButtonClickedEvent"] = function (request, data, root) {
  var i3274 = root || request.c( 'UnityEngine.UI.Button+ButtonClickedEvent' )
  var i3275 = data
  i3274.m_PersistentCalls = request.d('UnityEngine.Events.PersistentCallGroup', i3275[0], i3274.m_PersistentCalls)
  return i3274
}

Deserializers["UnityEngine.UI.Text"] = function (request, data, root) {
  var i3276 = root || request.c( 'UnityEngine.UI.Text' )
  var i3277 = data
  i3276.m_FontData = request.d('UnityEngine.UI.FontData', i3277[0], i3276.m_FontData)
  i3276.m_Text = i3277[1]
  request.r(i3277[2], i3277[3], 0, i3276, 'm_Material')
  i3276.m_Maskable = !!i3277[4]
  i3276.m_Color = new pc.Color(i3277[5], i3277[6], i3277[7], i3277[8])
  i3276.m_RaycastTarget = !!i3277[9]
  i3276.m_RaycastPadding = new pc.Vec4( i3277[10], i3277[11], i3277[12], i3277[13] )
  return i3276
}

Deserializers["UnityEngine.UI.FontData"] = function (request, data, root) {
  var i3278 = root || request.c( 'UnityEngine.UI.FontData' )
  var i3279 = data
  request.r(i3279[0], i3279[1], 0, i3278, 'm_Font')
  i3278.m_FontSize = i3279[2]
  i3278.m_FontStyle = i3279[3]
  i3278.m_BestFit = !!i3279[4]
  i3278.m_MinSize = i3279[5]
  i3278.m_MaxSize = i3279[6]
  i3278.m_Alignment = i3279[7]
  i3278.m_AlignByGeometry = !!i3279[8]
  i3278.m_RichText = !!i3279[9]
  i3278.m_HorizontalOverflow = i3279[10]
  i3278.m_VerticalOverflow = i3279[11]
  i3278.m_LineSpacing = i3279[12]
  return i3278
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.RenderSettings"] = function (request, data, root) {
  var i3280 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.RenderSettings' )
  var i3281 = data
  i3280.ambientIntensity = i3281[0]
  i3280.reflectionIntensity = i3281[1]
  i3280.ambientMode = i3281[2]
  i3280.ambientLight = new pc.Color(i3281[3], i3281[4], i3281[5], i3281[6])
  i3280.ambientSkyColor = new pc.Color(i3281[7], i3281[8], i3281[9], i3281[10])
  i3280.ambientGroundColor = new pc.Color(i3281[11], i3281[12], i3281[13], i3281[14])
  i3280.ambientEquatorColor = new pc.Color(i3281[15], i3281[16], i3281[17], i3281[18])
  i3280.fogColor = new pc.Color(i3281[19], i3281[20], i3281[21], i3281[22])
  i3280.fogEndDistance = i3281[23]
  i3280.fogStartDistance = i3281[24]
  i3280.fogDensity = i3281[25]
  i3280.fog = !!i3281[26]
  request.r(i3281[27], i3281[28], 0, i3280, 'skybox')
  i3280.fogMode = i3281[29]
  var i3283 = i3281[30]
  var i3282 = []
  for(var i = 0; i < i3283.length; i += 1) {
    i3282.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.RenderSettings+Lightmap', i3283[i + 0]) );
  }
  i3280.lightmaps = i3282
  i3280.lightProbes = request.d('Luna.Unity.DTO.UnityEngine.Assets.RenderSettings+LightProbes', i3281[31], i3280.lightProbes)
  i3280.lightmapsMode = i3281[32]
  i3280.mixedBakeMode = i3281[33]
  i3280.environmentLightingMode = i3281[34]
  i3280.ambientProbe = new pc.SphericalHarmonicsL2(i3281[35])
  request.r(i3281[36], i3281[37], 0, i3280, 'customReflection')
  request.r(i3281[38], i3281[39], 0, i3280, 'defaultReflection')
  i3280.defaultReflectionMode = i3281[40]
  i3280.defaultReflectionResolution = i3281[41]
  i3280.sunLightObjectId = i3281[42]
  i3280.pixelLightCount = i3281[43]
  i3280.defaultReflectionHDR = !!i3281[44]
  i3280.hasLightDataAsset = !!i3281[45]
  i3280.hasManualGenerate = !!i3281[46]
  return i3280
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.RenderSettings+Lightmap"] = function (request, data, root) {
  var i3286 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.RenderSettings+Lightmap' )
  var i3287 = data
  request.r(i3287[0], i3287[1], 0, i3286, 'lightmapColor')
  request.r(i3287[2], i3287[3], 0, i3286, 'lightmapDirection')
  request.r(i3287[4], i3287[5], 0, i3286, 'shadowMask')
  return i3286
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.RenderSettings+LightProbes"] = function (request, data, root) {
  var i3288 = root || new UnityEngine.LightProbes()
  var i3289 = data
  return i3288
}

Deserializers["UICapacityBar"] = function (request, data, root) {
  var i3296 = root || request.c( 'UICapacityBar' )
  var i3297 = data
  request.r(i3297[0], i3297[1], 0, i3296, 'canvas')
  request.r(i3297[2], i3297[3], 0, i3296, 'capacityBarTransform')
  request.r(i3297[4], i3297[5], 0, i3296, 'slider')
  request.r(i3297[6], i3297[7], 0, i3296, 'currentLevel')
  request.r(i3297[8], i3297[9], 0, i3296, 'nextLevel')
  request.r(i3297[10], i3297[11], 0, i3296, 'vfxSprite')
  i3296.vfxSpriteResourcesPath = i3297[12]
  i3296.vfxSpriteColor = new pc.Color(i3297[13], i3297[14], i3297[15], i3297[16])
  i3296.vfxSpriteScaleRange = new pc.Vec2( i3297[17], i3297[18] )
  i3296.vfxSpriteScaleUp = i3297[19]
  i3296.xOffsetRange = new pc.Vec2( i3297[20], i3297[21] )
  i3296.yOffsetRange = new pc.Vec2( i3297[22], i3297[23] )
  i3296.vfxLifetime = i3297[24]
  i3296.smoothDuration = i3297[25]
  i3296.maxVFXCount = i3297[26]
  i3296.maxVFXPerBurst = i3297[27]
  i3296.vfxBatchWindow = i3297[28]
  i3296.enableVfx = !!i3297[29]
  i3296.levelUpSfx = i3297[30]
  return i3296
}

Deserializers["ImageSlider"] = function (request, data, root) {
  var i3298 = root || request.c( 'ImageSlider' )
  var i3299 = data
  i3298._progress = i3299[0]
  request.r(i3299[1], i3299[2], 0, i3298, 'filterImg')
  return i3298
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Shader"] = function (request, data, root) {
  var i3300 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Shader' )
  var i3301 = data
  var i3303 = i3301[0]
  var i3302 = new (System.Collections.Generic.List$1(Bridge.ns('Luna.Unity.DTO.UnityEngine.Assets.Shader+ShaderCompilationError')))
  for(var i = 0; i < i3303.length; i += 1) {
    i3302.add(request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+ShaderCompilationError', i3303[i + 0]));
  }
  i3300.ShaderCompilationErrors = i3302
  i3300.name = i3301[1]
  i3300.guid = i3301[2]
  var i3305 = i3301[3]
  var i3304 = []
  for(var i = 0; i < i3305.length; i += 1) {
    i3304.push( i3305[i + 0] );
  }
  i3300.shaderDefinedKeywords = i3304
  var i3307 = i3301[4]
  var i3306 = []
  for(var i = 0; i < i3307.length; i += 1) {
    i3306.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass', i3307[i + 0]) );
  }
  i3300.passes = i3306
  var i3309 = i3301[5]
  var i3308 = []
  for(var i = 0; i < i3309.length; i += 1) {
    i3308.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+UsePass', i3309[i + 0]) );
  }
  i3300.usePasses = i3308
  var i3311 = i3301[6]
  var i3310 = []
  for(var i = 0; i < i3311.length; i += 1) {
    i3310.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+DefaultParameterValue', i3311[i + 0]) );
  }
  i3300.defaultParameterValues = i3310
  request.r(i3301[7], i3301[8], 0, i3300, 'unityFallbackShader')
  i3300.readDepth = !!i3301[9]
  i3300.hasDepthOnlyPass = !!i3301[10]
  i3300.isCreatedByShaderGraph = !!i3301[11]
  i3300.disableBatching = !!i3301[12]
  i3300.compiled = !!i3301[13]
  return i3300
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Shader+ShaderCompilationError"] = function (request, data, root) {
  var i3314 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Shader+ShaderCompilationError' )
  var i3315 = data
  i3314.shaderName = i3315[0]
  i3314.errorMessage = i3315[1]
  return i3314
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass"] = function (request, data, root) {
  var i3318 = root || new pc.UnityShaderPass()
  var i3319 = data
  i3318.id = i3319[0]
  i3318.subShaderIndex = i3319[1]
  i3318.name = i3319[2]
  i3318.passType = i3319[3]
  i3318.grabPassTextureName = i3319[4]
  i3318.usePass = !!i3319[5]
  i3318.zTest = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Value', i3319[6], i3318.zTest)
  i3318.zWrite = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Value', i3319[7], i3318.zWrite)
  i3318.culling = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Value', i3319[8], i3318.culling)
  i3318.blending = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Blending', i3319[9], i3318.blending)
  i3318.alphaBlending = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Blending', i3319[10], i3318.alphaBlending)
  i3318.colorWriteMask = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Value', i3319[11], i3318.colorWriteMask)
  i3318.offsetUnits = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Value', i3319[12], i3318.offsetUnits)
  i3318.offsetFactor = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Value', i3319[13], i3318.offsetFactor)
  i3318.stencilRef = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Value', i3319[14], i3318.stencilRef)
  i3318.stencilReadMask = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Value', i3319[15], i3318.stencilReadMask)
  i3318.stencilWriteMask = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Value', i3319[16], i3318.stencilWriteMask)
  i3318.stencilOp = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+StencilOp', i3319[17], i3318.stencilOp)
  i3318.stencilOpFront = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+StencilOp', i3319[18], i3318.stencilOpFront)
  i3318.stencilOpBack = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+StencilOp', i3319[19], i3318.stencilOpBack)
  var i3321 = i3319[20]
  var i3320 = []
  for(var i = 0; i < i3321.length; i += 1) {
    i3320.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Tag', i3321[i + 0]) );
  }
  i3318.tags = i3320
  var i3323 = i3319[21]
  var i3322 = []
  for(var i = 0; i < i3323.length; i += 1) {
    i3322.push( i3323[i + 0] );
  }
  i3318.passDefinedKeywords = i3322
  var i3325 = i3319[22]
  var i3324 = []
  for(var i = 0; i < i3325.length; i += 1) {
    i3324.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+KeywordGroup', i3325[i + 0]) );
  }
  i3318.passDefinedKeywordGroups = i3324
  var i3327 = i3319[23]
  var i3326 = []
  for(var i = 0; i < i3327.length; i += 1) {
    i3326.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Variant', i3327[i + 0]) );
  }
  i3318.variants = i3326
  var i3329 = i3319[24]
  var i3328 = []
  for(var i = 0; i < i3329.length; i += 1) {
    i3328.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Variant', i3329[i + 0]) );
  }
  i3318.excludedVariants = i3328
  i3318.hasDepthReader = !!i3319[25]
  return i3318
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Value"] = function (request, data, root) {
  var i3330 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Value' )
  var i3331 = data
  i3330.val = i3331[0]
  i3330.name = i3331[1]
  return i3330
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Blending"] = function (request, data, root) {
  var i3332 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Blending' )
  var i3333 = data
  i3332.src = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Value', i3333[0], i3332.src)
  i3332.dst = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Value', i3333[1], i3332.dst)
  i3332.op = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Value', i3333[2], i3332.op)
  return i3332
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+StencilOp"] = function (request, data, root) {
  var i3334 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+StencilOp' )
  var i3335 = data
  i3334.pass = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Value', i3335[0], i3334.pass)
  i3334.fail = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Value', i3335[1], i3334.fail)
  i3334.zFail = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Value', i3335[2], i3334.zFail)
  i3334.comp = request.d('Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Value', i3335[3], i3334.comp)
  return i3334
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Tag"] = function (request, data, root) {
  var i3338 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Tag' )
  var i3339 = data
  i3338.name = i3339[0]
  i3338.value = i3339[1]
  return i3338
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+KeywordGroup"] = function (request, data, root) {
  var i3342 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+KeywordGroup' )
  var i3343 = data
  var i3345 = i3343[0]
  var i3344 = []
  for(var i = 0; i < i3345.length; i += 1) {
    i3344.push( i3345[i + 0] );
  }
  i3342.keywords = i3344
  i3342.hasDiscard = !!i3343[1]
  return i3342
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Variant"] = function (request, data, root) {
  var i3348 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Shader+Pass+Variant' )
  var i3349 = data
  i3348.passId = i3349[0]
  i3348.subShaderIndex = i3349[1]
  var i3351 = i3349[2]
  var i3350 = []
  for(var i = 0; i < i3351.length; i += 1) {
    i3350.push( i3351[i + 0] );
  }
  i3348.keywords = i3350
  i3348.vertexProgram = i3349[3]
  i3348.fragmentProgram = i3349[4]
  i3348.exportedForWebGl2 = !!i3349[5]
  i3348.readDepth = !!i3349[6]
  return i3348
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Shader+UsePass"] = function (request, data, root) {
  var i3354 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Shader+UsePass' )
  var i3355 = data
  request.r(i3355[0], i3355[1], 0, i3354, 'shader')
  i3354.pass = i3355[2]
  return i3354
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Shader+DefaultParameterValue"] = function (request, data, root) {
  var i3358 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Shader+DefaultParameterValue' )
  var i3359 = data
  i3358.name = i3359[0]
  i3358.type = i3359[1]
  i3358.value = new pc.Vec4( i3359[2], i3359[3], i3359[4], i3359[5] )
  i3358.textureValue = i3359[6]
  i3358.shaderPropertyFlag = i3359[7]
  return i3358
}

Deserializers["Luna.Unity.DTO.UnityEngine.Textures.Sprite"] = function (request, data, root) {
  var i3360 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Textures.Sprite' )
  var i3361 = data
  i3360.name = i3361[0]
  request.r(i3361[1], i3361[2], 0, i3360, 'texture')
  i3360.aabb = i3361[3]
  i3360.vertices = i3361[4]
  i3360.triangles = i3361[5]
  i3360.textureRect = UnityEngine.Rect.MinMaxRect(i3361[6], i3361[7], i3361[8], i3361[9])
  i3360.packedRect = UnityEngine.Rect.MinMaxRect(i3361[10], i3361[11], i3361[12], i3361[13])
  i3360.border = new pc.Vec4( i3361[14], i3361[15], i3361[16], i3361[17] )
  i3360.transparency = i3361[18]
  i3360.bounds = i3361[19]
  i3360.pixelsPerUnit = i3361[20]
  i3360.textureWidth = i3361[21]
  i3360.textureHeight = i3361[22]
  i3360.nativeSize = new pc.Vec2( i3361[23], i3361[24] )
  i3360.pivot = new pc.Vec2( i3361[25], i3361[26] )
  i3360.textureRectOffset = new pc.Vec2( i3361[27], i3361[28] )
  return i3360
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.AudioClip"] = function (request, data, root) {
  var i3362 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.AudioClip' )
  var i3363 = data
  i3362.name = i3363[0]
  return i3362
}

Deserializers["Luna.Unity.DTO.UnityEngine.Animation.Data.AnimationClip"] = function (request, data, root) {
  var i3364 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Animation.Data.AnimationClip' )
  var i3365 = data
  i3364.name = i3365[0]
  i3364.wrapMode = i3365[1]
  i3364.isLooping = !!i3365[2]
  i3364.length = i3365[3]
  var i3367 = i3365[4]
  var i3366 = []
  for(var i = 0; i < i3367.length; i += 1) {
    i3366.push( request.d('Luna.Unity.DTO.UnityEngine.Animation.Data.AnimationCurve', i3367[i + 0]) );
  }
  i3364.curves = i3366
  var i3369 = i3365[5]
  var i3368 = []
  for(var i = 0; i < i3369.length; i += 1) {
    i3368.push( request.d('Luna.Unity.DTO.UnityEngine.Animation.Data.AnimationEvent', i3369[i + 0]) );
  }
  i3364.events = i3368
  i3364.halfPrecision = !!i3365[6]
  i3364._frameRate = i3365[7]
  i3364.localBounds = request.d('Luna.Unity.DTO.UnityEngine.Animation.Data.Bounds', i3365[8], i3364.localBounds)
  i3364.hasMuscleCurves = !!i3365[9]
  var i3371 = i3365[10]
  var i3370 = []
  for(var i = 0; i < i3371.length; i += 1) {
    i3370.push( i3371[i + 0] );
  }
  i3364.clipMuscleConstant = i3370
  i3364.clipBindingConstant = request.d('Luna.Unity.DTO.UnityEngine.Animation.Data.AnimationClip+AnimationClipBindingConstant', i3365[11], i3364.clipBindingConstant)
  return i3364
}

Deserializers["Luna.Unity.DTO.UnityEngine.Animation.Data.AnimationCurve"] = function (request, data, root) {
  var i3374 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Animation.Data.AnimationCurve' )
  var i3375 = data
  i3374.path = i3375[0]
  i3374.hash = i3375[1]
  i3374.componentType = i3375[2]
  i3374.property = i3375[3]
  i3374.keys = i3375[4]
  var i3377 = i3375[5]
  var i3376 = []
  for(var i = 0; i < i3377.length; i += 1) {
    i3376.push( request.d('Luna.Unity.DTO.UnityEngine.Animation.Data.AnimationCurve+ObjectReferenceKey', i3377[i + 0]) );
  }
  i3374.objectReferenceKeys = i3376
  return i3374
}

Deserializers["Luna.Unity.DTO.UnityEngine.Animation.Data.AnimationCurve+ObjectReferenceKey"] = function (request, data, root) {
  var i3380 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Animation.Data.AnimationCurve+ObjectReferenceKey' )
  var i3381 = data
  i3380.time = i3381[0]
  request.r(i3381[1], i3381[2], 0, i3380, 'value')
  return i3380
}

Deserializers["Luna.Unity.DTO.UnityEngine.Animation.Data.AnimationEvent"] = function (request, data, root) {
  var i3384 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Animation.Data.AnimationEvent' )
  var i3385 = data
  i3384.functionName = i3385[0]
  i3384.floatParameter = i3385[1]
  i3384.intParameter = i3385[2]
  i3384.stringParameter = i3385[3]
  request.r(i3385[4], i3385[5], 0, i3384, 'objectReferenceParameter')
  i3384.time = i3385[6]
  return i3384
}

Deserializers["Luna.Unity.DTO.UnityEngine.Animation.Data.Bounds"] = function (request, data, root) {
  var i3386 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Animation.Data.Bounds' )
  var i3387 = data
  i3386.center = new pc.Vec3( i3387[0], i3387[1], i3387[2] )
  i3386.extends = new pc.Vec3( i3387[3], i3387[4], i3387[5] )
  return i3386
}

Deserializers["Luna.Unity.DTO.UnityEngine.Animation.Data.AnimationClip+AnimationClipBindingConstant"] = function (request, data, root) {
  var i3390 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Animation.Data.AnimationClip+AnimationClipBindingConstant' )
  var i3391 = data
  var i3393 = i3391[0]
  var i3392 = []
  for(var i = 0; i < i3393.length; i += 1) {
    i3392.push( i3393[i + 0] );
  }
  i3390.genericBindings = i3392
  var i3395 = i3391[1]
  var i3394 = []
  for(var i = 0; i < i3395.length; i += 1) {
    i3394.push( i3395[i + 0] );
  }
  i3390.pptrCurveMapping = i3394
  return i3390
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Font"] = function (request, data, root) {
  var i3396 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Font' )
  var i3397 = data
  i3396.name = i3397[0]
  i3396.ascent = i3397[1]
  i3396.originalLineHeight = i3397[2]
  i3396.fontSize = i3397[3]
  var i3399 = i3397[4]
  var i3398 = []
  for(var i = 0; i < i3399.length; i += 1) {
    i3398.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.Font+CharacterInfo', i3399[i + 0]) );
  }
  i3396.characterInfo = i3398
  request.r(i3397[5], i3397[6], 0, i3396, 'texture')
  i3396.originalFontSize = i3397[7]
  return i3396
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Font+CharacterInfo"] = function (request, data, root) {
  var i3402 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Font+CharacterInfo' )
  var i3403 = data
  i3402.index = i3403[0]
  i3402.advance = i3403[1]
  i3402.bearing = i3403[2]
  i3402.glyphWidth = i3403[3]
  i3402.glyphHeight = i3403[4]
  i3402.minX = i3403[5]
  i3402.maxX = i3403[6]
  i3402.minY = i3403[7]
  i3402.maxY = i3403[8]
  i3402.uvBottomLeftX = i3403[9]
  i3402.uvBottomLeftY = i3403[10]
  i3402.uvBottomRightX = i3403[11]
  i3402.uvBottomRightY = i3403[12]
  i3402.uvTopLeftX = i3403[13]
  i3402.uvTopLeftY = i3403[14]
  i3402.uvTopRightX = i3403[15]
  i3402.uvTopRightY = i3403[16]
  return i3402
}

Deserializers["Luna.Unity.DTO.UnityEngine.Animation.Mecanim.AnimatorController"] = function (request, data, root) {
  var i3404 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Animation.Mecanim.AnimatorController' )
  var i3405 = data
  i3404.name = i3405[0]
  var i3407 = i3405[1]
  var i3406 = []
  for(var i = 0; i < i3407.length; i += 1) {
    i3406.push( request.d('Luna.Unity.DTO.UnityEngine.Animation.Mecanim.AnimatorControllerLayer', i3407[i + 0]) );
  }
  i3404.layers = i3406
  var i3409 = i3405[2]
  var i3408 = []
  for(var i = 0; i < i3409.length; i += 1) {
    i3408.push( request.d('Luna.Unity.DTO.UnityEngine.Animation.Mecanim.AnimatorControllerParameter', i3409[i + 0]) );
  }
  i3404.parameters = i3408
  i3404.animationClips = i3405[3]
  i3404.avatarUnsupported = i3405[4]
  return i3404
}

Deserializers["Luna.Unity.DTO.UnityEngine.Animation.Mecanim.AnimatorControllerLayer"] = function (request, data, root) {
  var i3412 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Animation.Mecanim.AnimatorControllerLayer' )
  var i3413 = data
  i3412.name = i3413[0]
  i3412.defaultWeight = i3413[1]
  i3412.blendingMode = i3413[2]
  i3412.avatarMask = i3413[3]
  i3412.syncedLayerIndex = i3413[4]
  i3412.syncedLayerAffectsTiming = !!i3413[5]
  i3412.syncedLayers = i3413[6]
  i3412.stateMachine = request.d('Luna.Unity.DTO.UnityEngine.Animation.Mecanim.AnimatorStateMachine', i3413[7], i3412.stateMachine)
  return i3412
}

Deserializers["Luna.Unity.DTO.UnityEngine.Animation.Mecanim.AnimatorStateMachine"] = function (request, data, root) {
  var i3414 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Animation.Mecanim.AnimatorStateMachine' )
  var i3415 = data
  i3414.id = i3415[0]
  i3414.name = i3415[1]
  i3414.path = i3415[2]
  var i3417 = i3415[3]
  var i3416 = []
  for(var i = 0; i < i3417.length; i += 1) {
    i3416.push( request.d('Luna.Unity.DTO.UnityEngine.Animation.Mecanim.AnimatorState', i3417[i + 0]) );
  }
  i3414.states = i3416
  var i3419 = i3415[4]
  var i3418 = []
  for(var i = 0; i < i3419.length; i += 1) {
    i3418.push( request.d('Luna.Unity.DTO.UnityEngine.Animation.Mecanim.AnimatorStateMachine', i3419[i + 0]) );
  }
  i3414.machines = i3418
  var i3421 = i3415[5]
  var i3420 = []
  for(var i = 0; i < i3421.length; i += 1) {
    i3420.push( request.d('Luna.Unity.DTO.UnityEngine.Animation.Mecanim.AnimatorTransition', i3421[i + 0]) );
  }
  i3414.entryStateTransitions = i3420
  var i3423 = i3415[6]
  var i3422 = []
  for(var i = 0; i < i3423.length; i += 1) {
    i3422.push( request.d('Luna.Unity.DTO.UnityEngine.Animation.Mecanim.AnimatorTransition', i3423[i + 0]) );
  }
  i3414.exitStateTransitions = i3422
  var i3425 = i3415[7]
  var i3424 = []
  for(var i = 0; i < i3425.length; i += 1) {
    i3424.push( request.d('Luna.Unity.DTO.UnityEngine.Animation.Mecanim.AnimatorStateTransition', i3425[i + 0]) );
  }
  i3414.anyStateTransitions = i3424
  i3414.defaultStateId = i3415[8]
  return i3414
}

Deserializers["Luna.Unity.DTO.UnityEngine.Animation.Mecanim.AnimatorState"] = function (request, data, root) {
  var i3428 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Animation.Mecanim.AnimatorState' )
  var i3429 = data
  i3428.id = i3429[0]
  i3428.name = i3429[1]
  i3428.cycleOffset = i3429[2]
  i3428.cycleOffsetParameter = i3429[3]
  i3428.cycleOffsetParameterActive = !!i3429[4]
  i3428.mirror = !!i3429[5]
  i3428.mirrorParameter = i3429[6]
  i3428.mirrorParameterActive = !!i3429[7]
  i3428.motionId = i3429[8]
  i3428.nameHash = i3429[9]
  i3428.fullPathHash = i3429[10]
  i3428.speed = i3429[11]
  i3428.speedParameter = i3429[12]
  i3428.speedParameterActive = !!i3429[13]
  i3428.tag = i3429[14]
  i3428.tagHash = i3429[15]
  i3428.writeDefaultValues = !!i3429[16]
  var i3431 = i3429[17]
  var i3430 = []
  for(var i = 0; i < i3431.length; i += 2) {
  request.r(i3431[i + 0], i3431[i + 1], 2, i3430, '')
  }
  i3428.behaviours = i3430
  var i3433 = i3429[18]
  var i3432 = []
  for(var i = 0; i < i3433.length; i += 1) {
    i3432.push( request.d('Luna.Unity.DTO.UnityEngine.Animation.Mecanim.AnimatorStateTransition', i3433[i + 0]) );
  }
  i3428.transitions = i3432
  return i3428
}

Deserializers["Luna.Unity.DTO.UnityEngine.Animation.Mecanim.AnimatorStateTransition"] = function (request, data, root) {
  var i3438 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Animation.Mecanim.AnimatorStateTransition' )
  var i3439 = data
  i3438.fullPath = i3439[0]
  i3438.canTransitionToSelf = !!i3439[1]
  i3438.duration = i3439[2]
  i3438.exitTime = i3439[3]
  i3438.hasExitTime = !!i3439[4]
  i3438.hasFixedDuration = !!i3439[5]
  i3438.interruptionSource = i3439[6]
  i3438.offset = i3439[7]
  i3438.orderedInterruption = !!i3439[8]
  i3438.destinationStateId = i3439[9]
  i3438.isExit = !!i3439[10]
  i3438.mute = !!i3439[11]
  i3438.solo = !!i3439[12]
  var i3441 = i3439[13]
  var i3440 = []
  for(var i = 0; i < i3441.length; i += 1) {
    i3440.push( request.d('Luna.Unity.DTO.UnityEngine.Animation.Mecanim.AnimatorCondition', i3441[i + 0]) );
  }
  i3438.conditions = i3440
  return i3438
}

Deserializers["Luna.Unity.DTO.UnityEngine.Animation.Mecanim.AnimatorCondition"] = function (request, data, root) {
  var i3444 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Animation.Mecanim.AnimatorCondition' )
  var i3445 = data
  i3444.mode = i3445[0]
  i3444.parameter = i3445[1]
  i3444.threshold = i3445[2]
  return i3444
}

Deserializers["Luna.Unity.DTO.UnityEngine.Animation.Mecanim.AnimatorTransition"] = function (request, data, root) {
  var i3450 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Animation.Mecanim.AnimatorTransition' )
  var i3451 = data
  i3450.destinationStateId = i3451[0]
  i3450.isExit = !!i3451[1]
  i3450.mute = !!i3451[2]
  i3450.solo = !!i3451[3]
  var i3453 = i3451[4]
  var i3452 = []
  for(var i = 0; i < i3453.length; i += 1) {
    i3452.push( request.d('Luna.Unity.DTO.UnityEngine.Animation.Mecanim.AnimatorCondition', i3453[i + 0]) );
  }
  i3450.conditions = i3452
  return i3450
}

Deserializers["Luna.Unity.DTO.UnityEngine.Animation.Mecanim.AnimatorControllerParameter"] = function (request, data, root) {
  var i3456 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Animation.Mecanim.AnimatorControllerParameter' )
  var i3457 = data
  i3456.defaultBool = !!i3457[0]
  i3456.defaultFloat = i3457[1]
  i3456.defaultInt = i3457[2]
  i3456.name = i3457[3]
  i3456.nameHash = i3457[4]
  i3456.type = i3457[5]
  return i3456
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.TextAsset"] = function (request, data, root) {
  var i3458 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.TextAsset' )
  var i3459 = data
  i3458.name = i3459[0]
  i3458.bytes64 = i3459[1]
  i3458.data = i3459[2]
  return i3458
}

Deserializers["MapDataSO"] = function (request, data, root) {
  var i3460 = root || request.c( 'MapDataSO' )
  var i3461 = data
  i3460.MapName = i3461[0]
  i3460.Description = i3461[1]
  request.r(i3461[2], i3461[3], 0, i3460, 'RoadSegment')
  i3460.ContentLength = i3461[4]
  i3460.FinishLength = i3461[5]
  request.r(i3461[6], i3461[7], 0, i3460, 'BackGround')
  return i3460
}

Deserializers["TMPro.TMP_FontAsset"] = function (request, data, root) {
  var i3462 = root || request.c( 'TMPro.TMP_FontAsset' )
  var i3463 = data
  request.r(i3463[0], i3463[1], 0, i3462, 'atlas')
  i3462.normalStyle = i3463[2]
  i3462.normalSpacingOffset = i3463[3]
  i3462.boldStyle = i3463[4]
  i3462.boldSpacing = i3463[5]
  i3462.italicStyle = i3463[6]
  i3462.tabSize = i3463[7]
  i3462.hashCode = i3463[8]
  request.r(i3463[9], i3463[10], 0, i3462, 'material')
  i3462.materialHashCode = i3463[11]
  i3462.m_Version = i3463[12]
  i3462.m_SourceFontFileGUID = i3463[13]
  request.r(i3463[14], i3463[15], 0, i3462, 'm_SourceFontFile_EditorRef')
  request.r(i3463[16], i3463[17], 0, i3462, 'm_SourceFontFile')
  i3462.m_AtlasPopulationMode = i3463[18]
  i3462.m_FaceInfo = request.d('UnityEngine.TextCore.FaceInfo', i3463[19], i3462.m_FaceInfo)
  var i3465 = i3463[20]
  var i3464 = new (System.Collections.Generic.List$1(Bridge.ns('UnityEngine.TextCore.Glyph')))
  for(var i = 0; i < i3465.length; i += 1) {
    i3464.add(request.d('UnityEngine.TextCore.Glyph', i3465[i + 0]));
  }
  i3462.m_GlyphTable = i3464
  var i3467 = i3463[21]
  var i3466 = new (System.Collections.Generic.List$1(Bridge.ns('TMPro.TMP_Character')))
  for(var i = 0; i < i3467.length; i += 1) {
    i3466.add(request.d('TMPro.TMP_Character', i3467[i + 0]));
  }
  i3462.m_CharacterTable = i3466
  var i3469 = i3463[22]
  var i3468 = []
  for(var i = 0; i < i3469.length; i += 2) {
  request.r(i3469[i + 0], i3469[i + 1], 2, i3468, '')
  }
  i3462.m_AtlasTextures = i3468
  i3462.m_AtlasTextureIndex = i3463[23]
  i3462.m_IsMultiAtlasTexturesEnabled = !!i3463[24]
  i3462.m_ClearDynamicDataOnBuild = !!i3463[25]
  var i3471 = i3463[26]
  var i3470 = new (System.Collections.Generic.List$1(Bridge.ns('UnityEngine.TextCore.GlyphRect')))
  for(var i = 0; i < i3471.length; i += 1) {
    i3470.add(request.d('UnityEngine.TextCore.GlyphRect', i3471[i + 0]));
  }
  i3462.m_UsedGlyphRects = i3470
  var i3473 = i3463[27]
  var i3472 = new (System.Collections.Generic.List$1(Bridge.ns('UnityEngine.TextCore.GlyphRect')))
  for(var i = 0; i < i3473.length; i += 1) {
    i3472.add(request.d('UnityEngine.TextCore.GlyphRect', i3473[i + 0]));
  }
  i3462.m_FreeGlyphRects = i3472
  i3462.m_fontInfo = request.d('TMPro.FaceInfo_Legacy', i3463[28], i3462.m_fontInfo)
  i3462.m_AtlasWidth = i3463[29]
  i3462.m_AtlasHeight = i3463[30]
  i3462.m_AtlasPadding = i3463[31]
  i3462.m_AtlasRenderMode = i3463[32]
  var i3475 = i3463[33]
  var i3474 = new (System.Collections.Generic.List$1(Bridge.ns('TMPro.TMP_Glyph')))
  for(var i = 0; i < i3475.length; i += 1) {
    i3474.add(request.d('TMPro.TMP_Glyph', i3475[i + 0]));
  }
  i3462.m_glyphInfoList = i3474
  i3462.m_KerningTable = request.d('TMPro.KerningTable', i3463[34], i3462.m_KerningTable)
  i3462.m_FontFeatureTable = request.d('TMPro.TMP_FontFeatureTable', i3463[35], i3462.m_FontFeatureTable)
  var i3477 = i3463[36]
  var i3476 = new (System.Collections.Generic.List$1(Bridge.ns('TMPro.TMP_FontAsset')))
  for(var i = 0; i < i3477.length; i += 2) {
  request.r(i3477[i + 0], i3477[i + 1], 1, i3476, '')
  }
  i3462.fallbackFontAssets = i3476
  var i3479 = i3463[37]
  var i3478 = new (System.Collections.Generic.List$1(Bridge.ns('TMPro.TMP_FontAsset')))
  for(var i = 0; i < i3479.length; i += 2) {
  request.r(i3479[i + 0], i3479[i + 1], 1, i3478, '')
  }
  i3462.m_FallbackFontAssetTable = i3478
  i3462.m_CreationSettings = request.d('TMPro.FontAssetCreationSettings', i3463[38], i3462.m_CreationSettings)
  var i3481 = i3463[39]
  var i3480 = []
  for(var i = 0; i < i3481.length; i += 1) {
    i3480.push( request.d('TMPro.TMP_FontWeightPair', i3481[i + 0]) );
  }
  i3462.m_FontWeightTable = i3480
  var i3483 = i3463[40]
  var i3482 = []
  for(var i = 0; i < i3483.length; i += 1) {
    i3482.push( request.d('TMPro.TMP_FontWeightPair', i3483[i + 0]) );
  }
  i3462.fontWeights = i3482
  return i3462
}

Deserializers["UnityEngine.TextCore.FaceInfo"] = function (request, data, root) {
  var i3484 = root || request.c( 'UnityEngine.TextCore.FaceInfo' )
  var i3485 = data
  i3484.m_FaceIndex = i3485[0]
  i3484.m_FamilyName = i3485[1]
  i3484.m_StyleName = i3485[2]
  i3484.m_PointSize = i3485[3]
  i3484.m_Scale = i3485[4]
  i3484.m_UnitsPerEM = i3485[5]
  i3484.m_LineHeight = i3485[6]
  i3484.m_AscentLine = i3485[7]
  i3484.m_CapLine = i3485[8]
  i3484.m_MeanLine = i3485[9]
  i3484.m_Baseline = i3485[10]
  i3484.m_DescentLine = i3485[11]
  i3484.m_SuperscriptOffset = i3485[12]
  i3484.m_SuperscriptSize = i3485[13]
  i3484.m_SubscriptOffset = i3485[14]
  i3484.m_SubscriptSize = i3485[15]
  i3484.m_UnderlineOffset = i3485[16]
  i3484.m_UnderlineThickness = i3485[17]
  i3484.m_StrikethroughOffset = i3485[18]
  i3484.m_StrikethroughThickness = i3485[19]
  i3484.m_TabWidth = i3485[20]
  return i3484
}

Deserializers["UnityEngine.TextCore.Glyph"] = function (request, data, root) {
  var i3488 = root || request.c( 'UnityEngine.TextCore.Glyph' )
  var i3489 = data
  i3488.m_Index = i3489[0]
  i3488.m_Metrics = request.d('UnityEngine.TextCore.GlyphMetrics', i3489[1], i3488.m_Metrics)
  i3488.m_GlyphRect = request.d('UnityEngine.TextCore.GlyphRect', i3489[2], i3488.m_GlyphRect)
  i3488.m_Scale = i3489[3]
  i3488.m_AtlasIndex = i3489[4]
  i3488.m_ClassDefinitionType = i3489[5]
  return i3488
}

Deserializers["UnityEngine.TextCore.GlyphMetrics"] = function (request, data, root) {
  var i3490 = root || request.c( 'UnityEngine.TextCore.GlyphMetrics' )
  var i3491 = data
  i3490.m_Width = i3491[0]
  i3490.m_Height = i3491[1]
  i3490.m_HorizontalBearingX = i3491[2]
  i3490.m_HorizontalBearingY = i3491[3]
  i3490.m_HorizontalAdvance = i3491[4]
  return i3490
}

Deserializers["UnityEngine.TextCore.GlyphRect"] = function (request, data, root) {
  var i3492 = root || request.c( 'UnityEngine.TextCore.GlyphRect' )
  var i3493 = data
  i3492.m_X = i3493[0]
  i3492.m_Y = i3493[1]
  i3492.m_Width = i3493[2]
  i3492.m_Height = i3493[3]
  return i3492
}

Deserializers["TMPro.TMP_Character"] = function (request, data, root) {
  var i3496 = root || request.c( 'TMPro.TMP_Character' )
  var i3497 = data
  i3496.m_ElementType = i3497[0]
  i3496.m_Unicode = i3497[1]
  i3496.m_GlyphIndex = i3497[2]
  i3496.m_Scale = i3497[3]
  return i3496
}

Deserializers["TMPro.FaceInfo_Legacy"] = function (request, data, root) {
  var i3502 = root || request.c( 'TMPro.FaceInfo_Legacy' )
  var i3503 = data
  i3502.Name = i3503[0]
  i3502.PointSize = i3503[1]
  i3502.Scale = i3503[2]
  i3502.CharacterCount = i3503[3]
  i3502.LineHeight = i3503[4]
  i3502.Baseline = i3503[5]
  i3502.Ascender = i3503[6]
  i3502.CapHeight = i3503[7]
  i3502.Descender = i3503[8]
  i3502.CenterLine = i3503[9]
  i3502.SuperscriptOffset = i3503[10]
  i3502.SubscriptOffset = i3503[11]
  i3502.SubSize = i3503[12]
  i3502.Underline = i3503[13]
  i3502.UnderlineThickness = i3503[14]
  i3502.strikethrough = i3503[15]
  i3502.strikethroughThickness = i3503[16]
  i3502.TabWidth = i3503[17]
  i3502.Padding = i3503[18]
  i3502.AtlasWidth = i3503[19]
  i3502.AtlasHeight = i3503[20]
  return i3502
}

Deserializers["TMPro.TMP_Glyph"] = function (request, data, root) {
  var i3506 = root || request.c( 'TMPro.TMP_Glyph' )
  var i3507 = data
  i3506.id = i3507[0]
  i3506.x = i3507[1]
  i3506.y = i3507[2]
  i3506.width = i3507[3]
  i3506.height = i3507[4]
  i3506.xOffset = i3507[5]
  i3506.yOffset = i3507[6]
  i3506.xAdvance = i3507[7]
  i3506.scale = i3507[8]
  return i3506
}

Deserializers["TMPro.KerningTable"] = function (request, data, root) {
  var i3508 = root || request.c( 'TMPro.KerningTable' )
  var i3509 = data
  var i3511 = i3509[0]
  var i3510 = new (System.Collections.Generic.List$1(Bridge.ns('TMPro.KerningPair')))
  for(var i = 0; i < i3511.length; i += 1) {
    i3510.add(request.d('TMPro.KerningPair', i3511[i + 0]));
  }
  i3508.kerningPairs = i3510
  return i3508
}

Deserializers["TMPro.KerningPair"] = function (request, data, root) {
  var i3514 = root || request.c( 'TMPro.KerningPair' )
  var i3515 = data
  i3514.xOffset = i3515[0]
  i3514.m_FirstGlyph = i3515[1]
  i3514.m_FirstGlyphAdjustments = request.d('TMPro.GlyphValueRecord_Legacy', i3515[2], i3514.m_FirstGlyphAdjustments)
  i3514.m_SecondGlyph = i3515[3]
  i3514.m_SecondGlyphAdjustments = request.d('TMPro.GlyphValueRecord_Legacy', i3515[4], i3514.m_SecondGlyphAdjustments)
  i3514.m_IgnoreSpacingAdjustments = !!i3515[5]
  return i3514
}

Deserializers["TMPro.TMP_FontFeatureTable"] = function (request, data, root) {
  var i3516 = root || request.c( 'TMPro.TMP_FontFeatureTable' )
  var i3517 = data
  var i3519 = i3517[0]
  var i3518 = new (System.Collections.Generic.List$1(Bridge.ns('TMPro.TMP_GlyphPairAdjustmentRecord')))
  for(var i = 0; i < i3519.length; i += 1) {
    i3518.add(request.d('TMPro.TMP_GlyphPairAdjustmentRecord', i3519[i + 0]));
  }
  i3516.m_GlyphPairAdjustmentRecords = i3518
  return i3516
}

Deserializers["TMPro.TMP_GlyphPairAdjustmentRecord"] = function (request, data, root) {
  var i3522 = root || request.c( 'TMPro.TMP_GlyphPairAdjustmentRecord' )
  var i3523 = data
  i3522.m_FirstAdjustmentRecord = request.d('TMPro.TMP_GlyphAdjustmentRecord', i3523[0], i3522.m_FirstAdjustmentRecord)
  i3522.m_SecondAdjustmentRecord = request.d('TMPro.TMP_GlyphAdjustmentRecord', i3523[1], i3522.m_SecondAdjustmentRecord)
  i3522.m_FeatureLookupFlags = i3523[2]
  return i3522
}

Deserializers["TMPro.FontAssetCreationSettings"] = function (request, data, root) {
  var i3526 = root || request.c( 'TMPro.FontAssetCreationSettings' )
  var i3527 = data
  i3526.sourceFontFileName = i3527[0]
  i3526.sourceFontFileGUID = i3527[1]
  i3526.pointSizeSamplingMode = i3527[2]
  i3526.pointSize = i3527[3]
  i3526.padding = i3527[4]
  i3526.packingMode = i3527[5]
  i3526.atlasWidth = i3527[6]
  i3526.atlasHeight = i3527[7]
  i3526.characterSetSelectionMode = i3527[8]
  i3526.characterSequence = i3527[9]
  i3526.referencedFontAssetGUID = i3527[10]
  i3526.referencedTextAssetGUID = i3527[11]
  i3526.fontStyle = i3527[12]
  i3526.fontStyleModifier = i3527[13]
  i3526.renderMode = i3527[14]
  i3526.includeFontFeatures = !!i3527[15]
  return i3526
}

Deserializers["TMPro.TMP_FontWeightPair"] = function (request, data, root) {
  var i3530 = root || request.c( 'TMPro.TMP_FontWeightPair' )
  var i3531 = data
  request.r(i3531[0], i3531[1], 0, i3530, 'regularTypeface')
  request.r(i3531[2], i3531[3], 0, i3530, 'italicTypeface')
  return i3530
}

Deserializers["TMPro.TMP_SpriteAsset"] = function (request, data, root) {
  var i3532 = root || request.c( 'TMPro.TMP_SpriteAsset' )
  var i3533 = data
  request.r(i3533[0], i3533[1], 0, i3532, 'spriteSheet')
  var i3535 = i3533[2]
  var i3534 = new (System.Collections.Generic.List$1(Bridge.ns('TMPro.TMP_Sprite')))
  for(var i = 0; i < i3535.length; i += 1) {
    i3534.add(request.d('TMPro.TMP_Sprite', i3535[i + 0]));
  }
  i3532.spriteInfoList = i3534
  var i3537 = i3533[3]
  var i3536 = new (System.Collections.Generic.List$1(Bridge.ns('TMPro.TMP_SpriteAsset')))
  for(var i = 0; i < i3537.length; i += 2) {
  request.r(i3537[i + 0], i3537[i + 1], 1, i3536, '')
  }
  i3532.fallbackSpriteAssets = i3536
  i3532.hashCode = i3533[4]
  request.r(i3533[5], i3533[6], 0, i3532, 'material')
  i3532.materialHashCode = i3533[7]
  i3532.m_Version = i3533[8]
  i3532.m_FaceInfo = request.d('UnityEngine.TextCore.FaceInfo', i3533[9], i3532.m_FaceInfo)
  var i3539 = i3533[10]
  var i3538 = new (System.Collections.Generic.List$1(Bridge.ns('TMPro.TMP_SpriteCharacter')))
  for(var i = 0; i < i3539.length; i += 1) {
    i3538.add(request.d('TMPro.TMP_SpriteCharacter', i3539[i + 0]));
  }
  i3532.m_SpriteCharacterTable = i3538
  var i3541 = i3533[11]
  var i3540 = new (System.Collections.Generic.List$1(Bridge.ns('TMPro.TMP_SpriteGlyph')))
  for(var i = 0; i < i3541.length; i += 1) {
    i3540.add(request.d('TMPro.TMP_SpriteGlyph', i3541[i + 0]));
  }
  i3532.m_SpriteGlyphTable = i3540
  return i3532
}

Deserializers["TMPro.TMP_Sprite"] = function (request, data, root) {
  var i3544 = root || request.c( 'TMPro.TMP_Sprite' )
  var i3545 = data
  i3544.name = i3545[0]
  i3544.hashCode = i3545[1]
  i3544.unicode = i3545[2]
  i3544.pivot = new pc.Vec2( i3545[3], i3545[4] )
  request.r(i3545[5], i3545[6], 0, i3544, 'sprite')
  i3544.id = i3545[7]
  i3544.x = i3545[8]
  i3544.y = i3545[9]
  i3544.width = i3545[10]
  i3544.height = i3545[11]
  i3544.xOffset = i3545[12]
  i3544.yOffset = i3545[13]
  i3544.xAdvance = i3545[14]
  i3544.scale = i3545[15]
  return i3544
}

Deserializers["TMPro.TMP_SpriteCharacter"] = function (request, data, root) {
  var i3550 = root || request.c( 'TMPro.TMP_SpriteCharacter' )
  var i3551 = data
  i3550.m_Name = i3551[0]
  i3550.m_HashCode = i3551[1]
  i3550.m_ElementType = i3551[2]
  i3550.m_Unicode = i3551[3]
  i3550.m_GlyphIndex = i3551[4]
  i3550.m_Scale = i3551[5]
  return i3550
}

Deserializers["TMPro.TMP_SpriteGlyph"] = function (request, data, root) {
  var i3554 = root || request.c( 'TMPro.TMP_SpriteGlyph' )
  var i3555 = data
  request.r(i3555[0], i3555[1], 0, i3554, 'sprite')
  i3554.m_Index = i3555[2]
  i3554.m_Metrics = request.d('UnityEngine.TextCore.GlyphMetrics', i3555[3], i3554.m_Metrics)
  i3554.m_GlyphRect = request.d('UnityEngine.TextCore.GlyphRect', i3555[4], i3554.m_GlyphRect)
  i3554.m_Scale = i3555[5]
  i3554.m_AtlasIndex = i3555[6]
  i3554.m_ClassDefinitionType = i3555[7]
  return i3554
}

Deserializers["GamePlay.ComponentSystems.MoveVariable"] = function (request, data, root) {
  var i3556 = root || request.c( 'GamePlay.ComponentSystems.MoveVariable' )
  var i3557 = data
  i3556.Duration = i3557[0]
  i3556.MaxDistance = i3557[1]
  i3556.DefaultDuration = i3557[2]
  i3556.DefaultMaxDistance = i3557[3]
  return i3556
}

Deserializers["ContentDataSO"] = function (request, data, root) {
  var i3558 = root || request.c( 'ContentDataSO' )
  var i3559 = data
  i3558.ContentId = i3559[0]
  i3558.ContentName = i3559[1]
  i3558.Description = i3559[2]
  var i3561 = i3559[3]
  var i3560 = new (System.Collections.Generic.List$1(Bridge.ns('SpawnableObject')))
  for(var i = 0; i < i3561.length; i += 1) {
    i3560.add(request.d('SpawnableObject', i3561[i + 0]));
  }
  i3558.SpawnableObjects = i3560
  return i3558
}

Deserializers["SpawnableObject"] = function (request, data, root) {
  var i3564 = root || request.c( 'SpawnableObject' )
  var i3565 = data
  request.r(i3565[0], i3565[1], 0, i3564, 'Prefab')
  i3564.PositionOnMap = i3565[2]
  i3564.PositionOffset = new pc.Vec3( i3565[3], i3565[4], i3565[5] )
  i3564.Rotation = new pc.Vec3( i3565[6], i3565[7], i3565[8] )
  i3564.Scale = new pc.Vec3( i3565[9], i3565[10], i3565[11] )
  var i3567 = i3565[12]
  var i3566 = new (System.Collections.Generic.List$1(Bridge.ns('ItemUnitPropertyOverride')))
  for(var i = 0; i < i3567.length; i += 1) {
    i3566.add(request.d('ItemUnitPropertyOverride', i3567[i + 0]));
  }
  i3564.propertyOverrides = i3566
  i3564.overrideMaxHp = !!i3565[13]
  i3564.maxHp = i3565[14]
  return i3564
}

Deserializers["ItemUnitPropertyOverride"] = function (request, data, root) {
  var i3570 = root || request.c( 'ItemUnitPropertyOverride' )
  var i3571 = data
  return i3570
}

Deserializers["BrickFallSettings"] = function (request, data, root) {
  var i3572 = root || request.c( 'BrickFallSettings' )
  var i3573 = data
  i3572.bounceOnGroundDuration = i3573[0]
  i3572.bounceCount = i3573[1]
  i3572.bounceHeight = i3573[2]
  i3572.bounceDamping = i3573[3]
  i3572.horizontalDistance = i3573[4]
  i3572.fallArcHeight = i3573[5]
  i3572.groundY = i3573[6]
  i3572.launchDistanceMultiplier = i3573[7]
  i3572.maxPillarHeight = i3573[8]
  i3572.minDistanceRatio = i3573[9]
  i3572.maxDistanceRatio = i3573[10]
  i3572.bounceOutwardRatio = i3573[11]
  i3572.tiltSpeedRange = new pc.Vec2( i3573[12], i3573[13] )
  i3572.spinSpeedRange = new pc.Vec2( i3573[14], i3573[15] )
  i3572.randomizeTiltDirection = !!i3573[16]
  i3572.flyDuration = i3573[17]
  i3572.flyArcHeight = i3573[18]
  i3572.flyScaleDownDuration = i3573[19]
  i3572.flyDurationOffset = i3573[20]
  i3572.capacityPerBrick = i3573[21]
  i3572.capacityData = request.d('StatModifierCapacityData', i3573[22], i3572.capacityData)
  i3572.totalMotionDuration = i3573[23]
  return i3572
}

Deserializers["WheelVariable"] = function (request, data, root) {
  var i3574 = root || request.c( 'WheelVariable' )
  var i3575 = data
  i3574.ForwardSpeed = i3575[0]
  i3574.XLimit = i3575[1]
  i3574.StrafeMultiplier = i3575[2]
  i3574.MoveSmoothness = i3575[3]
  i3574.TurnDuration = i3575[4]
  i3574.TotalSlots = i3575[5]
  i3574.Radius = i3575[6]
  i3574.LayerHeight = i3575[7]
  i3574.UnitHorizontalSpace = i3575[8]
  i3574.ArrowAngleOffset = i3575[9]
  i3574.KnockbackDistance = i3575[10]
  i3574.KnockbackDuration = i3575[11]
  i3574.ArrowKickForce = i3575[12]
  i3574.ArrowMaxAngle = i3575[13]
  i3574.KickDuration = i3575[14]
  i3574.ReturnDuration = i3575[15]
  i3574.DropHeight = i3575[16]
  i3574.DropDuration = i3575[17]
  i3574.DelayPerCard = i3575[18]
  i3574.DropEase = i3575[19]
  i3574.SlowMotionSpeedMultiplier = i3575[20]
  i3574.TargetGroundY = i3575[21]
  i3574.RemoveThrowDistance = i3575[22]
  i3574.RemoveJumpHeight = i3575[23]
  i3574.RemoveDuration = i3575[24]
  i3574.BounceHeight = i3575[25]
  i3574.BounceDuration = i3575[26]
  i3574.BounceSlideDist = i3575[27]
  i3574.DefaultForwardSpeed = i3575[28]
  i3574.DefaultXLimit = i3575[29]
  i3574.DefaultStrafeMultiplier = i3575[30]
  i3574.DefaultMoveSmoothness = i3575[31]
  i3574.DefaultTurnDuration = i3575[32]
  i3574.DefaultTotalSlots = i3575[33]
  i3574.DefaultRadius = i3575[34]
  i3574.DefaultLayerHeight = i3575[35]
  i3574.DefaultUnitHorizontalSpace = i3575[36]
  i3574.DefaultArrowAngleOffset = i3575[37]
  i3574.DefaultKnockbackDistance = i3575[38]
  i3574.DefaultKnockbackDuration = i3575[39]
  return i3574
}

Deserializers["EraDataSO"] = function (request, data, root) {
  var i3576 = root || request.c( 'EraDataSO' )
  var i3577 = data
  i3576.EraIndex = i3577[0]
  i3576.EraName = i3577[1]
  request.r(i3577[2], i3577[3], 0, i3576, 'BackgroundSprite')
  i3576.CashOnStartEra = i3577[4]
  request.r(i3577[5], i3577[6], 0, i3576, 'MapData')
  request.r(i3577[7], i3577[8], 0, i3576, 'Milestone')
  var i3579 = i3577[9]
  var i3578 = new (System.Collections.Generic.List$1(Bridge.ns('ContentDataSO')))
  for(var i = 0; i < i3579.length; i += 2) {
  request.r(i3579[i + 0], i3579[i + 1], 1, i3578, '')
  }
  i3576.Contents = i3578
  request.r(i3577[10], i3577[11], 0, i3576, 'CharacterList')
  request.r(i3577[12], i3577[13], 0, i3576, 'Turntable')
  request.r(i3577[14], i3577[15], 0, i3576, 'EvolutionConfig')
  request.r(i3577[16], i3577[17], 0, i3576, 'CharacterFactoryUpgradeConfig')
  request.r(i3577[18], i3577[19], 0, i3576, 'ItemConfig')
  return i3576
}

Deserializers["CharacterListDataSO"] = function (request, data, root) {
  var i3582 = root || request.c( 'CharacterListDataSO' )
  var i3583 = data
  request.r(i3583[0], i3583[1], 0, i3582, 'CardPrefab')
  var i3585 = i3583[2]
  var i3584 = new (System.Collections.Generic.List$1(Bridge.ns('CharacterListDataSO+CharacterEntry')))
  for(var i = 0; i < i3585.length; i += 1) {
    i3584.add(request.d('CharacterListDataSO+CharacterEntry', i3585[i + 0]));
  }
  i3582.Characters = i3584
  return i3582
}

Deserializers["CharacterListDataSO+CharacterEntry"] = function (request, data, root) {
  var i3588 = root || request.c( 'CharacterListDataSO+CharacterEntry' )
  var i3589 = data
  request.r(i3589[0], i3589[1], 0, i3588, 'CharacterPrefab')
  i3588.CardData = request.d('CharacterListDataSO+CardData', i3589[2], i3588.CardData)
  request.r(i3589[3], i3589[4], 0, i3588, 'WeaponPrefab')
  i3588.UnitDamage = i3589[5]
  i3588.WeaponDamage = i3589[6]
  i3588.FireRange = i3589[7]
  i3588.characterLevel = i3589[8]
  return i3588
}

Deserializers["CharacterListDataSO+CardData"] = function (request, data, root) {
  var i3590 = root || request.c( 'CharacterListDataSO+CardData' )
  var i3591 = data
  request.r(i3591[0], i3591[1], 0, i3590, 'Material')
  request.r(i3591[2], i3591[3], 0, i3590, 'Sprite')
  return i3590
}

Deserializers["GamePlayVariable"] = function (request, data, root) {
  var i3592 = root || request.c( 'GamePlayVariable' )
  var i3593 = data
  request.r(i3593[0], i3593[1], 0, i3592, 'WheelVariable')
  request.r(i3593[2], i3593[3], 0, i3592, 'CharacterVariable')
  request.r(i3593[4], i3593[5], 0, i3592, 'EvolutionVariable')
  i3592.fireRateDurationStep = i3593[6]
  i3592.minFireRateDuration = i3593[7]
  i3592.fireRangeDistanceStep = i3593[8]
  i3592.moveSpeedStep = i3593[9]
  return i3592
}

Deserializers["GamePlay.Characters.CharacterVariable"] = function (request, data, root) {
  var i3594 = root || request.c( 'GamePlay.Characters.CharacterVariable' )
  var i3595 = data
  request.r(i3595[0], i3595[1], 0, i3594, 'MoveVariable')
  return i3594
}

Deserializers["EvolutionVariable"] = function (request, data, root) {
  var i3596 = root || request.c( 'EvolutionVariable' )
  var i3597 = data
  i3596.Capacity = i3597[0]
  i3596.ProgressPoint = i3597[1]
  i3596.DefaultCapacity = i3597[2]
  i3596.DefaultProgressPoint = i3597[3]
  return i3596
}

Deserializers["GamePlay.Enemies.EnemyVariable"] = function (request, data, root) {
  var i3598 = root || request.c( 'GamePlay.Enemies.EnemyVariable' )
  var i3599 = data
  request.r(i3599[0], i3599[1], 0, i3598, 'AttackVariable')
  return i3598
}

Deserializers["GamePlay.ComponentSystems.AttackVariable"] = function (request, data, root) {
  var i3600 = root || request.c( 'GamePlay.ComponentSystems.AttackVariable' )
  var i3601 = data
  i3600.ThrowDistance = i3601[0]
  i3600.AttackCooldown = i3601[1]
  i3600.ThrowDuration = i3601[2]
  i3600.ArcHeight = i3601[3]
  i3600.OffsetY = i3601[4]
  i3600.RotationSpeed = i3601[5]
  i3600.AnimDelaySeconds = i3601[6]
  i3600.WeaponReloadDelay = i3601[7]
  return i3600
}

Deserializers["SoundDataSO"] = function (request, data, root) {
  var i3602 = root || request.c( 'SoundDataSO' )
  var i3603 = data
  var i3605 = i3603[0]
  var i3604 = new (System.Collections.Generic.List$1(Bridge.ns('SoundData')))
  for(var i = 0; i < i3605.length; i += 1) {
    i3604.add(request.d('SoundData', i3605[i + 0]));
  }
  i3602.soundDataList = i3604
  return i3602
}

Deserializers["SoundData"] = function (request, data, root) {
  var i3608 = root || request.c( 'SoundData' )
  var i3609 = data
  i3608.Name = i3609[0]
  request.r(i3609[1], i3609[2], 0, i3608, 'Clip')
  i3608.VolumeDefault = i3609[3]
  return i3608
}

Deserializers["StaticCameraState"] = function (request, data, root) {
  var i3610 = root || request.c( 'StaticCameraState' )
  var i3611 = data
  i3610.position = new pc.Vec3( i3611[0], i3611[1], i3611[2] )
  i3610.rotation = new pc.Vec3( i3611[3], i3611[4], i3611[5] )
  i3610.useCustomLookAt = !!i3611[6]
  request.r(i3611[7], i3611[8], 0, i3610, 'lookAtTarget')
  i3610.lookAtOffset = new pc.Vec3( i3611[9], i3611[10], i3611[11] )
  i3610.CameraStateName = i3611[12]
  i3610.fieldOfView = i3611[13]
  return i3610
}

Deserializers["TrackPreviewCameraState"] = function (request, data, root) {
  var i3612 = root || request.c( 'TrackPreviewCameraState' )
  var i3613 = data
  request.r(i3613[0], i3613[1], 0, i3612, 'startPoint')
  request.r(i3613[2], i3613[3], 0, i3612, 'endPoint')
  i3612.previewSpeed = i3613[4]
  i3612.previewCurve = new pc.AnimationCurve( { keys_flow: i3613[5] } )
  i3612.offsetFromPath = new pc.Vec3( i3613[6], i3613[7], i3613[8] )
  i3612.useRotationOffset = !!i3613[9]
  i3612.rotationOffset = new pc.Vec3( i3613[10], i3613[11], i3613[12] )
  i3612.useFOVTransition = !!i3613[13]
  i3612.fovStart = i3613[14]
  i3612.fovEnd = i3613[15]
  i3612.fovCurve = new pc.AnimationCurve( { keys_flow: i3613[16] } )
  i3612.progress = i3613[17]
  i3612.isRunning = !!i3613[18]
  i3612.OffsetBegin = i3613[19]
  i3612.OffsetEnd = i3613[20]
  var i3615 = i3613[21]
  var i3614 = []
  for(var i = 0; i < i3615.length; i += 1) {
    i3614.push( request.d('TrackPreviewWaypoint', i3615[i + 0]) );
  }
  i3612.waypoints = i3614
  i3612.CameraStateName = i3613[22]
  i3612.fieldOfView = i3613[23]
  return i3612
}

Deserializers["TrackPreviewWaypoint"] = function (request, data, root) {
  var i3618 = root || request.c( 'TrackPreviewWaypoint' )
  var i3619 = data
  i3618.pathProgress = i3619[0]
  i3618.positionOffset = new pc.Vec3( i3619[1], i3619[2], i3619[3] )
  i3618.useCustomRotation = !!i3619[4]
  i3618.rotation = new pc.Vec3( i3619[5], i3619[6], i3619[7] )
  i3618.useCustomFOV = !!i3619[8]
  i3618.fieldOfView = i3619[9]
  i3618.transitionCurve = new pc.AnimationCurve( { keys_flow: i3619[10] } )
  return i3618
}

Deserializers["FollowPlayerCameraState"] = function (request, data, root) {
  var i3620 = root || request.c( 'FollowPlayerCameraState' )
  var i3621 = data
  request.r(i3621[0], i3621[1], 0, i3620, 'playerTransform')
  i3620.offset = new pc.Vec3( i3621[2], i3621[3], i3621[4] )
  i3620.rotationOffset = new pc.Vec3( i3621[5], i3621[6], i3621[7] )
  i3620.followSpeedX = i3621[8]
  i3620.followSpeed = i3621[9]
  i3620.rotationSpeed = i3621[10]
  i3620.CameraStateName = i3621[11]
  i3620.fieldOfView = i3621[12]
  return i3620
}

Deserializers["WeaponCraftConfigSO"] = function (request, data, root) {
  var i3622 = root || request.c( 'WeaponCraftConfigSO' )
  var i3623 = data
  i3622.mergeCount = i3623[0]
  i3622.maxTier = i3623[1]
  i3622.slotStartLocalPosition = new pc.Vec3( i3623[2], i3623[3], i3623[4] )
  i3622.slotSpacing = i3623[5]
  i3622.addMoveDuration = i3623[6]
  i3622.mergeMoveDuration = i3623[7]
  i3622.layoutReflowDuration = i3623[8]
  i3622.mergeSpawnDelay = i3623[9]
  request.r(i3623[10], i3623[11], 0, i3622, 'fallbackPrefab')
  var i3625 = i3623[12]
  var i3624 = new (System.Collections.Generic.List$1(Bridge.ns('WeaponCraftConfigSO+TierVisualEntry')))
  for(var i = 0; i < i3625.length; i += 1) {
    i3624.add(request.d('WeaponCraftConfigSO+TierVisualEntry', i3625[i + 0]));
  }
  i3622.tierVisuals = i3624
  return i3622
}

Deserializers["WeaponCraftConfigSO+TierVisualEntry"] = function (request, data, root) {
  var i3628 = root || request.c( 'WeaponCraftConfigSO+TierVisualEntry' )
  var i3629 = data
  i3628.Tier = i3629[0]
  i3628.TypeId = i3629[1]
  request.r(i3629[2], i3629[3], 0, i3628, 'Prefab')
  return i3628
}

Deserializers["TMPro.TMP_Settings"] = function (request, data, root) {
  var i3630 = root || request.c( 'TMPro.TMP_Settings' )
  var i3631 = data
  i3630.m_enableWordWrapping = !!i3631[0]
  i3630.m_enableKerning = !!i3631[1]
  i3630.m_enableExtraPadding = !!i3631[2]
  i3630.m_enableTintAllSprites = !!i3631[3]
  i3630.m_enableParseEscapeCharacters = !!i3631[4]
  i3630.m_EnableRaycastTarget = !!i3631[5]
  i3630.m_GetFontFeaturesAtRuntime = !!i3631[6]
  i3630.m_missingGlyphCharacter = i3631[7]
  i3630.m_warningsDisabled = !!i3631[8]
  request.r(i3631[9], i3631[10], 0, i3630, 'm_defaultFontAsset')
  i3630.m_defaultFontAssetPath = i3631[11]
  i3630.m_defaultFontSize = i3631[12]
  i3630.m_defaultAutoSizeMinRatio = i3631[13]
  i3630.m_defaultAutoSizeMaxRatio = i3631[14]
  i3630.m_defaultTextMeshProTextContainerSize = new pc.Vec2( i3631[15], i3631[16] )
  i3630.m_defaultTextMeshProUITextContainerSize = new pc.Vec2( i3631[17], i3631[18] )
  i3630.m_autoSizeTextContainer = !!i3631[19]
  i3630.m_IsTextObjectScaleStatic = !!i3631[20]
  var i3633 = i3631[21]
  var i3632 = new (System.Collections.Generic.List$1(Bridge.ns('TMPro.TMP_FontAsset')))
  for(var i = 0; i < i3633.length; i += 2) {
  request.r(i3633[i + 0], i3633[i + 1], 1, i3632, '')
  }
  i3630.m_fallbackFontAssets = i3632
  i3630.m_matchMaterialPreset = !!i3631[22]
  request.r(i3631[23], i3631[24], 0, i3630, 'm_defaultSpriteAsset')
  i3630.m_defaultSpriteAssetPath = i3631[25]
  i3630.m_enableEmojiSupport = !!i3631[26]
  i3630.m_MissingCharacterSpriteUnicode = i3631[27]
  i3630.m_defaultColorGradientPresetsPath = i3631[28]
  request.r(i3631[29], i3631[30], 0, i3630, 'm_defaultStyleSheet')
  i3630.m_StyleSheetsResourcePath = i3631[31]
  request.r(i3631[32], i3631[33], 0, i3630, 'm_leadingCharacters')
  request.r(i3631[34], i3631[35], 0, i3630, 'm_followingCharacters')
  i3630.m_UseModernHangulLineBreakingRules = !!i3631[36]
  return i3630
}

Deserializers["TMPro.TMP_StyleSheet"] = function (request, data, root) {
  var i3634 = root || request.c( 'TMPro.TMP_StyleSheet' )
  var i3635 = data
  var i3637 = i3635[0]
  var i3636 = new (System.Collections.Generic.List$1(Bridge.ns('TMPro.TMP_Style')))
  for(var i = 0; i < i3637.length; i += 1) {
    i3636.add(request.d('TMPro.TMP_Style', i3637[i + 0]));
  }
  i3634.m_StyleList = i3636
  return i3634
}

Deserializers["TMPro.TMP_Style"] = function (request, data, root) {
  var i3640 = root || request.c( 'TMPro.TMP_Style' )
  var i3641 = data
  i3640.m_Name = i3641[0]
  i3640.m_HashCode = i3641[1]
  i3640.m_OpeningDefinition = i3641[2]
  i3640.m_ClosingDefinition = i3641[3]
  i3640.m_OpeningTagArray = i3641[4]
  i3640.m_ClosingTagArray = i3641[5]
  i3640.m_OpeningTagUnicodeArray = i3641[6]
  i3640.m_ClosingTagUnicodeArray = i3641[7]
  return i3640
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Resources"] = function (request, data, root) {
  var i3642 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Resources' )
  var i3643 = data
  var i3645 = i3643[0]
  var i3644 = []
  for(var i = 0; i < i3645.length; i += 1) {
    i3644.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.Resources+File', i3645[i + 0]) );
  }
  i3642.files = i3644
  i3642.componentToPrefabIds = i3643[1]
  return i3642
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Resources+File"] = function (request, data, root) {
  var i3648 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Resources+File' )
  var i3649 = data
  i3648.path = i3649[0]
  request.r(i3649[1], i3649[2], 0, i3648, 'unityObject')
  return i3648
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings"] = function (request, data, root) {
  var i3650 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings' )
  var i3651 = data
  var i3653 = i3651[0]
  var i3652 = []
  for(var i = 0; i < i3653.length; i += 1) {
    i3652.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+ScriptsExecutionOrder', i3653[i + 0]) );
  }
  i3650.scriptsExecutionOrder = i3652
  var i3655 = i3651[1]
  var i3654 = []
  for(var i = 0; i < i3655.length; i += 1) {
    i3654.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+SortingLayer', i3655[i + 0]) );
  }
  i3650.sortingLayers = i3654
  var i3657 = i3651[2]
  var i3656 = []
  for(var i = 0; i < i3657.length; i += 1) {
    i3656.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+CullingLayer', i3657[i + 0]) );
  }
  i3650.cullingLayers = i3656
  i3650.timeSettings = request.d('Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+TimeSettings', i3651[3], i3650.timeSettings)
  i3650.physicsSettings = request.d('Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+PhysicsSettings', i3651[4], i3650.physicsSettings)
  i3650.physics2DSettings = request.d('Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+Physics2DSettings', i3651[5], i3650.physics2DSettings)
  i3650.qualitySettings = request.d('Luna.Unity.DTO.UnityEngine.Assets.QualitySettings', i3651[6], i3650.qualitySettings)
  i3650.enableRealtimeShadows = !!i3651[7]
  i3650.enableAutoInstancing = !!i3651[8]
  i3650.enableStaticBatching = !!i3651[9]
  i3650.enableDynamicBatching = !!i3651[10]
  i3650.usePreservativeDynamicBatching = !!i3651[11]
  i3650.lightmapEncodingQuality = i3651[12]
  i3650.desiredColorSpace = i3651[13]
  var i3659 = i3651[14]
  var i3658 = []
  for(var i = 0; i < i3659.length; i += 1) {
    i3658.push( i3659[i + 0] );
  }
  i3650.allTags = i3658
  return i3650
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+ScriptsExecutionOrder"] = function (request, data, root) {
  var i3662 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+ScriptsExecutionOrder' )
  var i3663 = data
  i3662.name = i3663[0]
  i3662.value = i3663[1]
  return i3662
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+SortingLayer"] = function (request, data, root) {
  var i3666 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+SortingLayer' )
  var i3667 = data
  i3666.id = i3667[0]
  i3666.name = i3667[1]
  i3666.value = i3667[2]
  return i3666
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+CullingLayer"] = function (request, data, root) {
  var i3670 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+CullingLayer' )
  var i3671 = data
  i3670.id = i3671[0]
  i3670.name = i3671[1]
  return i3670
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+TimeSettings"] = function (request, data, root) {
  var i3672 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+TimeSettings' )
  var i3673 = data
  i3672.fixedDeltaTime = i3673[0]
  i3672.maximumDeltaTime = i3673[1]
  i3672.timeScale = i3673[2]
  i3672.maximumParticleTimestep = i3673[3]
  return i3672
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+PhysicsSettings"] = function (request, data, root) {
  var i3674 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+PhysicsSettings' )
  var i3675 = data
  i3674.gravity = new pc.Vec3( i3675[0], i3675[1], i3675[2] )
  i3674.defaultSolverIterations = i3675[3]
  i3674.bounceThreshold = i3675[4]
  i3674.autoSyncTransforms = !!i3675[5]
  i3674.autoSimulation = !!i3675[6]
  var i3677 = i3675[7]
  var i3676 = []
  for(var i = 0; i < i3677.length; i += 1) {
    i3676.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+PhysicsSettings+CollisionMask', i3677[i + 0]) );
  }
  i3674.collisionMatrix = i3676
  return i3674
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+PhysicsSettings+CollisionMask"] = function (request, data, root) {
  var i3680 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+PhysicsSettings+CollisionMask' )
  var i3681 = data
  i3680.enabled = !!i3681[0]
  i3680.layerId = i3681[1]
  i3680.otherLayerId = i3681[2]
  return i3680
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+Physics2DSettings"] = function (request, data, root) {
  var i3682 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+Physics2DSettings' )
  var i3683 = data
  request.r(i3683[0], i3683[1], 0, i3682, 'material')
  i3682.gravity = new pc.Vec2( i3683[2], i3683[3] )
  i3682.positionIterations = i3683[4]
  i3682.velocityIterations = i3683[5]
  i3682.velocityThreshold = i3683[6]
  i3682.maxLinearCorrection = i3683[7]
  i3682.maxAngularCorrection = i3683[8]
  i3682.maxTranslationSpeed = i3683[9]
  i3682.maxRotationSpeed = i3683[10]
  i3682.baumgarteScale = i3683[11]
  i3682.baumgarteTOIScale = i3683[12]
  i3682.timeToSleep = i3683[13]
  i3682.linearSleepTolerance = i3683[14]
  i3682.angularSleepTolerance = i3683[15]
  i3682.defaultContactOffset = i3683[16]
  i3682.autoSimulation = !!i3683[17]
  i3682.queriesHitTriggers = !!i3683[18]
  i3682.queriesStartInColliders = !!i3683[19]
  i3682.callbacksOnDisable = !!i3683[20]
  i3682.reuseCollisionCallbacks = !!i3683[21]
  i3682.autoSyncTransforms = !!i3683[22]
  var i3685 = i3683[23]
  var i3684 = []
  for(var i = 0; i < i3685.length; i += 1) {
    i3684.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+Physics2DSettings+CollisionMask', i3685[i + 0]) );
  }
  i3682.collisionMatrix = i3684
  return i3682
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+Physics2DSettings+CollisionMask"] = function (request, data, root) {
  var i3688 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.ProjectSettings+Physics2DSettings+CollisionMask' )
  var i3689 = data
  i3688.enabled = !!i3689[0]
  i3688.layerId = i3689[1]
  i3688.otherLayerId = i3689[2]
  return i3688
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.QualitySettings"] = function (request, data, root) {
  var i3690 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.QualitySettings' )
  var i3691 = data
  var i3693 = i3691[0]
  var i3692 = []
  for(var i = 0; i < i3693.length; i += 1) {
    i3692.push( request.d('Luna.Unity.DTO.UnityEngine.Assets.QualitySettings', i3693[i + 0]) );
  }
  i3690.qualityLevels = i3692
  var i3695 = i3691[1]
  var i3694 = []
  for(var i = 0; i < i3695.length; i += 1) {
    i3694.push( i3695[i + 0] );
  }
  i3690.names = i3694
  i3690.shadows = i3691[2]
  i3690.anisotropicFiltering = i3691[3]
  i3690.antiAliasing = i3691[4]
  i3690.lodBias = i3691[5]
  i3690.shadowCascades = i3691[6]
  i3690.shadowDistance = i3691[7]
  i3690.shadowmaskMode = i3691[8]
  i3690.shadowProjection = i3691[9]
  i3690.shadowResolution = i3691[10]
  i3690.softParticles = !!i3691[11]
  i3690.softVegetation = !!i3691[12]
  i3690.activeColorSpace = i3691[13]
  i3690.desiredColorSpace = i3691[14]
  i3690.masterTextureLimit = i3691[15]
  i3690.maxQueuedFrames = i3691[16]
  i3690.particleRaycastBudget = i3691[17]
  i3690.pixelLightCount = i3691[18]
  i3690.realtimeReflectionProbes = !!i3691[19]
  i3690.shadowCascade2Split = i3691[20]
  i3690.shadowCascade4Split = new pc.Vec3( i3691[21], i3691[22], i3691[23] )
  i3690.streamingMipmapsActive = !!i3691[24]
  i3690.vSyncCount = i3691[25]
  i3690.asyncUploadBufferSize = i3691[26]
  i3690.asyncUploadTimeSlice = i3691[27]
  i3690.billboardsFaceCameraPosition = !!i3691[28]
  i3690.shadowNearPlaneOffset = i3691[29]
  i3690.streamingMipmapsMemoryBudget = i3691[30]
  i3690.maximumLODLevel = i3691[31]
  i3690.streamingMipmapsAddAllCameras = !!i3691[32]
  i3690.streamingMipmapsMaxLevelReduction = i3691[33]
  i3690.streamingMipmapsRenderersPerFrame = i3691[34]
  i3690.resolutionScalingFixedDPIFactor = i3691[35]
  i3690.streamingMipmapsMaxFileIORequests = i3691[36]
  i3690.currentQualityLevel = i3691[37]
  return i3690
}

Deserializers["Luna.Unity.DTO.UnityEngine.Animation.Mecanim.Avatar"] = function (request, data, root) {
  var i3698 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Animation.Mecanim.Avatar' )
  var i3699 = data
  i3698.name = i3699[0]
  var i3701 = i3699[1]
  var i3700 = []
  for(var i = 0; i < i3701.length; i += 1) {
    i3700.push( request.d('Luna.Unity.DTO.UnityEngine.Animation.Mecanim.Avatar+TOSPair', i3701[i + 0]) );
  }
  i3698.tos = i3700
  var i3703 = i3699[2]
  var i3702 = []
  for(var i = 0; i < i3703.length; i += 1) {
    i3702.push( i3703[i + 0] );
  }
  i3698.constant = i3702
  i3698.isValid = !!i3699[3]
  i3698.isHuman = !!i3699[4]
  i3698.hasRootMotion = !!i3699[5]
  return i3698
}

Deserializers["Luna.Unity.DTO.UnityEngine.Animation.Mecanim.Avatar+TOSPair"] = function (request, data, root) {
  var i3706 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Animation.Mecanim.Avatar+TOSPair' )
  var i3707 = data
  i3706.hash = i3707[0]
  i3706.path = i3707[1]
  return i3706
}

Deserializers["Luna.Unity.DTO.UnityEngine.Assets.Mesh+BlendShapeFrame"] = function (request, data, root) {
  var i3710 = root || request.c( 'Luna.Unity.DTO.UnityEngine.Assets.Mesh+BlendShapeFrame' )
  var i3711 = data
  i3710.weight = i3711[0]
  i3710.vertices = i3711[1]
  i3710.normals = i3711[2]
  i3710.tangents = i3711[3]
  return i3710
}

Deserializers["UnityEngine.Events.ArgumentCache"] = function (request, data, root) {
  var i3712 = root || request.c( 'UnityEngine.Events.ArgumentCache' )
  var i3713 = data
  request.r(i3713[0], i3713[1], 0, i3712, 'm_ObjectArgument')
  i3712.m_ObjectArgumentAssemblyTypeName = i3713[2]
  i3712.m_IntArgument = i3713[3]
  i3712.m_FloatArgument = i3713[4]
  i3712.m_StringArgument = i3713[5]
  i3712.m_BoolArgument = !!i3713[6]
  return i3712
}

Deserializers["TMPro.GlyphValueRecord_Legacy"] = function (request, data, root) {
  var i3714 = root || request.c( 'TMPro.GlyphValueRecord_Legacy' )
  var i3715 = data
  i3714.xPlacement = i3715[0]
  i3714.yPlacement = i3715[1]
  i3714.xAdvance = i3715[2]
  i3714.yAdvance = i3715[3]
  return i3714
}

Deserializers["TMPro.TMP_GlyphAdjustmentRecord"] = function (request, data, root) {
  var i3716 = root || request.c( 'TMPro.TMP_GlyphAdjustmentRecord' )
  var i3717 = data
  i3716.m_GlyphIndex = i3717[0]
  i3716.m_GlyphValueRecord = request.d('TMPro.TMP_GlyphValueRecord', i3717[1], i3716.m_GlyphValueRecord)
  return i3716
}

Deserializers["TMPro.TMP_GlyphValueRecord"] = function (request, data, root) {
  var i3718 = root || request.c( 'TMPro.TMP_GlyphValueRecord' )
  var i3719 = data
  i3718.m_XPlacement = i3719[0]
  i3718.m_YPlacement = i3719[1]
  i3718.m_XAdvance = i3719[2]
  i3718.m_YAdvance = i3719[3]
  return i3718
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

Deserializers.runtimeAnalysisExcludedMethodsCount = "4784";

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

Deserializers.buildID = "c0979b47-bdbf-4ea0-ba2e-26e21f21d5e3";

Deserializers.runtimeInitializeOnLoadInfos = [[["UnityEngine","Experimental","Rendering","ScriptableRuntimeReflectionSystemSettings","ScriptingDirtyReflectionSystemInstance"]],[["DG","Tweening","DOTween","RuntimeOnLoad"]],[],[],[]];

Deserializers.typeNameToIdMap = function(){ var i = 0; return Deserializers.types.reduce( function( res, item ) { res[ item ] = i++; return res; }, {} ) }()

