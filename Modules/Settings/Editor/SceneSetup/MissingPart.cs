using System;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace AbstractPixel.Settings.Editor
{
    /// <summary>
    /// One scene part a Setting needs and the open scene does not have yet: an Applier on a host object, or Post Processing
    /// switched on for a camera.
    /// </summary>
    internal class MissingPart
    {
        internal MissingPart(Type applierType, GameObject host)
        {
            ApplierType = applierType;
            Host = host;
        }

        /// <summary>The Applier to add. Null for the Post Processing part.</summary>
        internal Type ApplierType { get; }
        internal GameObject Host { get; }

        /// <summary>The camera Post Processing part: Brightness and Motion Blur change the picture through a Volume, which a camera ignores while its Post Processing is off.</summary>
        internal static MissingPart PostProcessingOn(GameObject camera)
        {
            return new MissingPart(null, camera);
        }

        /// <summary>For example "FOV Setting Applier on Main Camera".</summary>
        internal string Label => ApplierType == null
            ? "Post Processing on " + Host.name
            : ObjectNames.NicifyVariableName(ApplierType.Name) + " on " + Host.name;

        /// <summary>Adds the Applier, or switches Post Processing on, with Undo.</summary>
        internal void Apply()
        {
            if (ApplierType != null)
            {
                Undo.AddComponent(Host, ApplierType);
                return;
            }
            UniversalAdditionalCameraData cameraData = Host.GetComponent<UniversalAdditionalCameraData>();
            if (cameraData == null)
            {
                cameraData = Undo.AddComponent<UniversalAdditionalCameraData>(Host);
            }
            Undo.RecordObject(cameraData, "Turn on Post Processing");
            cameraData.renderPostProcessing = true;
            EditorUtility.SetDirty(cameraData);
        }
    }
}
