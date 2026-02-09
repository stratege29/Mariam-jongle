using UnityEngine;
using UnityEditor;

namespace MariamJongle.Editor
{
    public static class MaterialSetup
    {
        private const string MaterialsFolder = "Assets/_Project/Materials";

        [MenuItem("Mariam Jongle/Setup Materials")]
        public static void SetupAllMaterials()
        {
            EnsureFolder(MaterialsFolder);
            EnsureFolder($"{MaterialsFolder}/Characters");
            EnsureFolder($"{MaterialsFolder}/Ball");

            SetupMariamMaterial();
            SetupBallMaterial();
            ConfigureBallFBXImport();
            ConfigureMariamFBXImport();

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            EditorUtility.DisplayDialog("Materials Setup!",
                "Materials created and assigned:\n\n" +
                "- Mariam_Mat (URP Lit)\n" +
                "- Ball_Mat (URP Lit)\n\n" +
                "Run 'Setup Gameplay Scene' to see the result.",
                "OK");
        }

        private static void SetupMariamMaterial()
        {
            string matPath = $"{MaterialsFolder}/Characters/Mariam_Mat.mat";
            var mat = AssetDatabase.LoadAssetAtPath<Material>(matPath);
            if (mat == null)
            {
                var shader = Shader.Find("Universal Render Pipeline/Lit");
                if (shader == null) shader = Shader.Find("Standard");
                mat = new Material(shader);
                AssetDatabase.CreateAsset(mat, matPath);
            }

            // Configure normal maps before loading
            ConfigureAsNormalMap("Assets/_Project/Textures/Characters/Mariam_Normal.png");

            // Assign textures
            var albedo = AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/_Project/Textures/Characters/Mariam_Albedo.png");
            var normal = AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/_Project/Textures/Characters/Mariam_Normal.png");
            var metallic = AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/_Project/Textures/Characters/Mariam_Metallic.png");
            var roughness = AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/_Project/Textures/Characters/Mariam_Roughness.png");

            if (albedo != null) mat.SetTexture("_BaseMap", albedo);
            if (normal != null)
            {
                mat.SetTexture("_BumpMap", normal);
                mat.SetFloat("_BumpScale", 1f);
                mat.EnableKeyword("_NORMALMAP");
            }
            if (metallic != null)
            {
                mat.SetTexture("_MetallicGlossMap", metallic);
                mat.EnableKeyword("_METALLICSPECGLOSSMAP");
            }
            if (roughness != null)
            {
                // URP Lit uses smoothness (inverse of roughness) in the metallic alpha
                // We set the smoothness low since we have a roughness map
                mat.SetFloat("_Smoothness", 0.0f);
            }

            EditorUtility.SetDirty(mat);
            Debug.Log($"[MaterialSetup] Mariam material created: albedo={albedo != null}, normal={normal != null}, metallic={metallic != null}");
        }

        private static void SetupBallMaterial()
        {
            string matPath = $"{MaterialsFolder}/Ball/Ball_Mat.mat";
            var mat = AssetDatabase.LoadAssetAtPath<Material>(matPath);
            if (mat == null)
            {
                var shader = Shader.Find("Universal Render Pipeline/Lit");
                if (shader == null) shader = Shader.Find("Standard");
                mat = new Material(shader);
                AssetDatabase.CreateAsset(mat, matPath);
            }

            string texPrefix = "Assets/_Project/Models/Ball/Meshy_AI_yellow_Soccer_Ball_0208210032_texture";

            // Configure normal map before loading
            ConfigureAsNormalMap($"{texPrefix}_normal.png");

            var albedo = AssetDatabase.LoadAssetAtPath<Texture2D>($"{texPrefix}.png");
            var normal = AssetDatabase.LoadAssetAtPath<Texture2D>($"{texPrefix}_normal.png");
            var metallic = AssetDatabase.LoadAssetAtPath<Texture2D>($"{texPrefix}_metallic.png");
            var roughness = AssetDatabase.LoadAssetAtPath<Texture2D>($"{texPrefix}_roughness.png");

            if (albedo != null) mat.SetTexture("_BaseMap", albedo);
            if (normal != null)
            {
                mat.SetTexture("_BumpMap", normal);
                mat.SetFloat("_BumpScale", 1f);
                mat.EnableKeyword("_NORMALMAP");
            }
            if (metallic != null)
            {
                mat.SetTexture("_MetallicGlossMap", metallic);
                mat.EnableKeyword("_METALLICSPECGLOSSMAP");
            }
            if (roughness != null)
            {
                mat.SetFloat("_Smoothness", 0.0f);
            }

            EditorUtility.SetDirty(mat);
            Debug.Log($"[MaterialSetup] Ball material created: albedo={albedo != null}, normal={normal != null}, metallic={metallic != null}");
        }

        /// <summary>
        /// Configure Ball.fbx to use external materials and remap to our Ball_Mat.
        /// </summary>
        private static void ConfigureBallFBXImport()
        {
            var importer = AssetImporter.GetAtPath("Assets/_Project/Models/Ball/Ball.fbx") as ModelImporter;
            if (importer == null) return;

            // Set material import to use external materials
            importer.materialImportMode = ModelImporterMaterialImportMode.ImportViaMaterialDescription;
            importer.materialLocation = ModelImporterMaterialLocation.External;

            // Remap all materials to our Ball_Mat
            var mat = AssetDatabase.LoadAssetAtPath<Material>($"{MaterialsFolder}/Ball/Ball_Mat.mat");
            if (mat != null)
            {
                var map = importer.GetExternalObjectMap();
                // Find material slots and remap them
                var sourceIds = importer.GetExternalObjectMap();

                // Use SearchAndRemapMaterial to find and remap
                importer.SearchAndRemapMaterials(ModelImporterMaterialName.BasedOnModelNameAndMaterialName, ModelImporterMaterialSearch.Everywhere);
            }

            importer.SaveAndReimport();
            Debug.Log("[MaterialSetup] Ball.fbx import settings configured.");
        }

        /// <summary>
        /// Configure Mariam.fbx to use external materials and remap to our Mariam_Mat.
        /// </summary>
        private static void ConfigureMariamFBXImport()
        {
            var importer = AssetImporter.GetAtPath("Assets/_Project/Models/Mariam/Mariam.fbx") as ModelImporter;
            if (importer == null) return;

            importer.materialImportMode = ModelImporterMaterialImportMode.ImportViaMaterialDescription;
            importer.materialLocation = ModelImporterMaterialLocation.External;

            importer.SearchAndRemapMaterials(ModelImporterMaterialName.BasedOnModelNameAndMaterialName, ModelImporterMaterialSearch.Everywhere);

            importer.SaveAndReimport();
            Debug.Log("[MaterialSetup] Mariam.fbx import settings configured.");
        }

        private static void ConfigureAsNormalMap(string texturePath)
        {
            var importer = AssetImporter.GetAtPath(texturePath) as TextureImporter;
            if (importer != null && importer.textureType != TextureImporterType.NormalMap)
            {
                importer.textureType = TextureImporterType.NormalMap;
                importer.SaveAndReimport();
            }
        }

        private static void EnsureFolder(string path)
        {
            if (AssetDatabase.IsValidFolder(path)) return;

            var parts = path.Split('/');
            string current = parts[0];
            for (int i = 1; i < parts.Length; i++)
            {
                string next = current + "/" + parts[i];
                if (!AssetDatabase.IsValidFolder(next))
                    AssetDatabase.CreateFolder(current, parts[i]);
                current = next;
            }
        }
    }
}
